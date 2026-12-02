using CI.Base.StringUtils;
using CI.Server.Api.Plugins;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.UD.JYDZ.Bll;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Nest;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Spreadsheet;
using Org.BouncyCastle.Cms;

using SqlSugar;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 打码服务 2024年6月14日08:45:25
    /// </summary>
    [Route("api/UD/MO/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class HZJYController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public HZJYController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        private readonly long _out_workstation_id = 4359581078300001;//雪龙2#外层打码工站
        private readonly long _transfer_workstation_id = 4359579646000001;//雪龙2#转码打码工站

        private readonly long _out_workstation_id1 = 4359580180600001;//雪龙1#外层打码工站
        private readonly long _transfer_workstation_id1 = 4359580652300001;//雪龙1#转码打码工站


        public void IFSLot()
        {
            //同步工单
            // var GenLot1 = DBProvider.MainDB.Ado.GetDataTable($@"EXEC SP_IFS_SYNC_FROM_ERP '工单'");
            //var GenLot = DBProvider.MainDB.Ado.GetDataTable($@"EXEC SP_IFS_SYNC_FROM_MES '工单'");
        }

        public void IFSLotMI()
        {
            //同步MI信息
            //var GenLot1 = DBProvider.MainDB.Ado.GetDataTable($@"EXEC PROC_SYNC_MI_FROM_ERP");
        }

        public FunctionResult QueueIn(string ORDER_ID, double QTY, long CWC_ID, bool DefItem)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var QueneList = db.Queryable<TBL_MO_QUEUE>().With(SqlWith.NoLock).Where(it => it.CWC_ID == CWC_ID && it.CIS_HOLD == "N" && it.CSTATUS == 0).OrderBy(it => it.CSEQ, SqlSugar.OrderByType.Asc).ToList();
                //查询该工单在该工站是否存在
                var existOrder = db.Queryable<TBL_MO_QUEUE>().With(SqlWith.NoLock).Where(it => it.CWC_ID == CWC_ID && it.CORDER_ID == ORDER_ID).First();
                if (existOrder != null)
                {//当前工单在该工站中存在，判断状态是否是已锁定，还是已完成的工单，如果是锁定，则将其解锁
                    if (QueneList.Count() > 0)
                    {//当前工站中的队列中存在数据
                        if (DefItem)//判断是否需要限制相同产品
                        {
                            var lastOD = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == QueneList.Last().CORDER_ID).First();
                            var thisOD = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == ORDER_ID).First();
                            if (lastOD.CITEM_ID != thisOD.CITEM_ID)
                            {//判断工单是否与队列中工单是同一个产品的
                                fr.Success = false;
                                fr.Content = "当前工单产品与队列中产品不一致！";
                                return fr;
                            }
                        }

                        if (QueneList.Where(x => x.CQUEUE_NO == existOrder.CQUEUE_NO).Any())
                        {
                            fr.Success = false;
                            fr.Content = "工单重复录入！";
                            return fr;
                        }

                    }
                    //当前工站队列中无数据
                    if (existOrder.CIS_HOLD == "Y")
                    {//该工单是已锁定工单，解锁该工单
                        existOrder.CIS_HOLD = "N";
                        existOrder.CIS_ACTIVE = "N";
                        existOrder.CSTATUS = 0;
                        existOrder.CDATETIME_MODIFIED = DateTime.Now;
                        existOrder.CUSER_MODIFIED = CurrentUserName;
                        existOrder.CSEQ = QueneList.Count() < 1 ? 0 : QueneList.Last().CSEQ + 1;
                    }
                    else
                    {
                        fr.Success = false;
                        fr.Content = "当前工单在此工站已完工！";
                        return fr;
                    }
                    var excepthold = db.Updateable<TBL_MO_QUEUE>(existOrder).ExecuteCommand();
                    fr.Success = true;
                    fr.Content = "入队成功！";
                    return fr;
                }
                else
                {//当前工单在该工站中不存在
                    if (QueneList.Count() > 0)
                    {//当前工站队列不为空
                        var lastOD = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == QueneList.Last().CORDER_ID).First();
                        var thisOD = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == ORDER_ID).First();
                        if (thisOD == null)
                        {
                            fr.Success = false;
                            fr.Content = $"当前工单{ORDER_ID}不存在！";
                            return fr;
                        }
                        if (DefItem)//判断是否需要限制相同产品
                        {
                            if (lastOD.CITEM_ID != thisOD.CITEM_ID)
                            {//判断工单是否与队列中工单是同一个产品的
                                fr.Success = false;
                                fr.Content = "当前工单产品与队列中产品不一致！";
                                return fr;
                            }
                        }
                        TBL_MO_QUEUE NewODQuene = new TBL_MO_QUEUE();
                        NewODQuene.CQUEUE_NO = Guid.NewGuid().ToString().Replace("-", "");
                        NewODQuene.CUSER_CREATED = NewODQuene.CUSER_MODIFIED = CurrentUserName;
                        NewODQuene.CQUEUE_NAME = "";
                        NewODQuene.CORDER_ID = ORDER_ID;
                        NewODQuene.CWC_ID = CWC_ID;
                        NewODQuene.CLEVEL = 0;
                        NewODQuene.CIS_ACTIVE = "N";
                        NewODQuene.CIS_HOLD = "N";
                        NewODQuene.CSCHEDULE_DATE = DateTime.Now;
                        NewODQuene.CSCHEDULE_QTY = Convert.ToDecimal(QTY);
                        NewODQuene.CCOMPLETED_QTY = 0;
                        NewODQuene.CSEQ = QueneList.Last().CSEQ + 1;
                        db.Insertable<TBL_MO_QUEUE>(NewODQuene).ExecuteCommand();
                    }
                    else
                    {//当前工站队列为空
                        var thisOD = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == ORDER_ID).First();
                        if (thisOD == null)
                        {
                            fr.Success = false;
                            fr.Content = $"当前工单{ORDER_ID}不存在！";
                            return fr;
                        }
                        TBL_MO_QUEUE NewODQuene = new TBL_MO_QUEUE();
                        NewODQuene.CQUEUE_NO = Guid.NewGuid().ToString().Replace("-", "");
                        NewODQuene.CUSER_CREATED = NewODQuene.CUSER_MODIFIED = CurrentUserName;
                        NewODQuene.CQUEUE_NAME = "";
                        NewODQuene.CORDER_ID = ORDER_ID;
                        NewODQuene.CWC_ID = CWC_ID;
                        NewODQuene.CLEVEL = 0;
                        NewODQuene.CIS_ACTIVE = "N";
                        NewODQuene.CIS_HOLD = "N";
                        NewODQuene.CSCHEDULE_DATE = DateTime.Now;
                        NewODQuene.CSCHEDULE_QTY = Convert.ToDecimal(QTY);
                        NewODQuene.CCOMPLETED_QTY = 0;
                        NewODQuene.CSEQ = 0;
                        db.Insertable<TBL_MO_QUEUE>(NewODQuene).ExecuteCommand();
                    }
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }


        /// <summary>
        /// LDI曝光机获取PNL码
        /// </summary>
        /// <param name="LotNo"></param>
        /// <param name="CurDate"></param>
        /// <param name="MachineName"></param>
        /// <param name="BarcodeType"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetLDIPNL(string LotNo, string CurDate, string MachineName, string BarcodeType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var mo = await DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == LotNo).FirstAsync();
                if (mo == null)
                {
                    rst.Success = false;
                    rst.Content = $"请检查当前LOT({LotNo})是否有误！";
                    return rst;
                }

                // 验证该工单的pnl码是否已打印完成
                int sum = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().With(SqlWith.NoLock).Where(p => p.CORDER_NO == LotNo && p.CIS_USED == "Y").Count();

                if (sum >= mo.CPLAN_QTY + 5)// 一个工单允许多打5个pnl
                {
                    rst.Success = false;
                    rst.Content = $"该LOT({LotNo})已经获取了{mo.CPLAN_QTY + 5}块板的条码，不能再使用此Lot卡号进行打码";
                    return rst;
                }
                TBL_BD_ITEM item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(p => p.CID == mo.CITEM_ID).First();
                long workstationId = Common.GetWorkstationId(MachineName);
                string Layer = item.CITEM_NO.Substring(2, 1);
                if (Layer == "4")
                {
                    Layer = "";
                }

                List<PNLBarCode> listPnl = new List<PNLBarCode>();


                // 生成pnl码

                TBL_SFC_PCB_PNL wipLog = new TBL_SFC_PCB_PNL();
                wipLog.CID = YitIdHelper.NextId();
                wipLog.CUSER_CREATED = "BarCode_Inside";
                wipLog.CSCAN_BARCODE = await GetCodeByRule("WMS_CSCAN_BARCODE");

                wipLog.CORDER_ID = mo.CID;
                wipLog.CORDER_NO = LotNo;
                wipLog.CITEM_ID = mo.CITEM_ID;
                wipLog.CITEM_NO = item.CITEM_NO;
                wipLog.CITEM_VERSION = item.CITEM_VERSION;
                wipLog.MachineName = MachineName;
                wipLog.CWORK_STATION_ID = workstationId;
                wipLog.CPRINT_QTY = 1;
                wipLog.printType = 3;
                wipLog.CCLEAR_CODE = Layer.Length > 1 ? Layer.Substring(0, 1) : "2";
                wipLog.MESAGE = "升达康内层打码";

                wipLog.CUST_CODE = string.IsNullOrEmpty(mo.CUST_CODE) ? "" : mo.CUST_CODE;

                wipLog.CDATETIME_CREATED = DateTime.Now;
                wipLog.CDATETIME_MODIFIED = DateTime.Now;
                wipLog.CWORK_DAY = Common.GetWorkDate(wipLog.CDATETIME_CREATED);
                wipLog.CSHIFT_NO = Common.GetShiftNo(wipLog.CDATETIME_CREATED);


                PNLBarCode tmpModel = new PNLBarCode();
                tmpModel.BarCode = wipLog.CSCAN_BARCODE;
                tmpModel.ClearCode = wipLog.CCLEAR_CODE;
                listPnl.Add(tmpModel);

                rst.code = "10100";
                rst.Success = true;
                rst.Datas = listPnl;
                rst.TotalRows = listPnl.Count;
                rst.Content = "条码获取成功!";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
                Log.LogError($"获取条码异常：{ex.Message}");
                Log.LogError($"获取条码异常：{ex.StackTrace}");
            }

            return rst;
        }

        /// <summary>
        ///判断PNL码在打码记录中的是否属于内层打码机1#/2#
        /// </summary>
        /// <param name="pnl"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetInnerPrinterMachineNo(string pnl)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(pnl))
                {
                    rst.Success = false;
                    rst.Content = "PNL码不能为空！";
                    return rst;
                }

                var cdeviceName = await DBProvider.MainDB.Queryable<TBL_EAP_DEVICE_PRINTER>()
                    .Where(x => x.CDEVICE_NAME == "内层打码机1#" || x.CDEVICE_NAME == "内层打码机2#")
                    .Select(x => x.CDEVICE_NO).ToListAsync();

                var innerLayerRecords = new List<PNLBarCode2>();
                var transfer= await DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL_TRANSFER>()
                    .Where(x=>x.CSCAN_BARCODE==pnl)
                     .Select(x => new PNLBarCode2
                     {
                         pnl = x.CSCAN_BARCODE,
                         CORDER_NO = x.CORDER_NO,
                         CITEM_NO = x.CITEM_NO,
                         MachineName = x.CMACHINE_NAME
                     }).ToListAsync();
                //是否在转码记录里面，有就取转码记录，没有就取打码记录
                if (transfer!=null && transfer.Any())
                {
                    foreach (var item in transfer)
                    {
                        if (cdeviceName.Contains(item.MachineName))
                        {
                            innerLayerRecords.Add(item);
                        }
                    }
                    if (innerLayerRecords.Any())
                    {
                        rst.Success = true;
                        rst.Datas = innerLayerRecords;
                        rst.Content = $"找到 {innerLayerRecords.Count} 条内层打码记录";
                        return rst;
                    }
                }

                var result = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>()
                      .Where(x => x.CSCAN_BARCODE == pnl)
                      .Select(x => new PNLBarCode2
                      {
                          pnl = x.CSCAN_BARCODE,
                          CORDER_NO = x.CORDER_NO,
                          CITEM_NO = x.CITEM_NO,
                          MachineName = x.MachineName
                      }).ToListAsync();
                if (result == null || !result.Any())
                {
                    rst.Success = false;
                    rst.Content = "该PNL码不存在打码记录中！";
                    return rst;
                }
               
                foreach (var item in result)
                {
                    if (cdeviceName.Contains(item.MachineName))
                    {
                        innerLayerRecords.Add(item);
                    }
                }
                if (innerLayerRecords.Any())
                {
                    rst.Success = true;
                    rst.Datas = innerLayerRecords;
                    rst.Content = $"找到 {innerLayerRecords.Count} 条内层打码记录";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "该PNL码不属于内层打码机！";
                }

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();

            }
            return rst;
        }
        private class PNLBarCode2
        {
            public string pnl { get; set; }
            public string CORDER_NO { get; set; }
            public string CITEM_NO { get; set; }
            public string MachineName { get; set; }
        }

        #region 内层打码
        [HttpGet]
        public async Task<FunctionResult> GetScanBarcode(string LotNO, string CurDate, string MachineName, string BarcodeType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var mo = await DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == LotNO).FirstAsync();
                if (mo == null)
                {
                    rst.Success = false;
                    rst.Content = $"请检查当前LOT({LotNO})是否有误！";
                    return rst;
                }

                // 验证该工单的pnl码是否已打印完成
                int sum = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == LotNO && p.CIS_USED == "Y").Count();

                if (sum >= mo.CPLAN_QTY + 5)// 一个工单允许多打5个pnl
                {
                    rst.Success = false;
                    rst.Content = $"该LOT({LotNO})已经获取了{mo.CPLAN_QTY + 5}块板的条码，不能再使用此Lot卡号进行打码";
                    return rst;
                }


                TBL_BD_ITEM item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(p => p.CID == mo.CITEM_ID).First();

                long workstationId = Common.GetWorkstationId(MachineName);

                //long workstationId = Common.WORKSTATION(MachineName, DBProvider.MainDB);

                // 2024-06-14 注释

                //var lalist = item.CITEM_NO.Split('.');

                //string Layer = lalist.Count() > 1 ? lalist.Last().ToUpper().Replace("L", "") : "";

                //if (item.CITEM_NO.Substring(2, 1) == "4")
                //{
                //    Layer = "";
                //}

                // 2024-06-14 修改如下，料号的第三位表示层数
                // 4层板明码为空
                string Layer = item.CITEM_NO.Substring(2, 1);
                if (Layer == "4")
                {
                    Layer = "";
                }

                List<PNLBarCode> listPnl = new List<PNLBarCode>();


                // 生成pnl码

                TBL_SFC_PCB_PNL wipLog = new TBL_SFC_PCB_PNL();
                wipLog.CID = YitIdHelper.NextId();
                wipLog.CUSER_CREATED = "BarCode_Inside";
                wipLog.CSCAN_BARCODE = await GetCodeByRule("WMS_CSCAN_BARCODE");

                wipLog.CORDER_ID = mo.CID;
                wipLog.CORDER_NO = LotNO;
                wipLog.CITEM_ID = mo.CITEM_ID;
                wipLog.CITEM_NO = item.CITEM_NO;
                wipLog.CITEM_VERSION = item.CITEM_VERSION;
                wipLog.MachineName = MachineName;
                wipLog.CWORK_STATION_ID = workstationId;
                wipLog.CPRINT_QTY = 1;
                wipLog.printType = 3;
                wipLog.CCLEAR_CODE = Layer.Length > 1 ? Layer.Substring(0, 1) : "2";
                wipLog.MESAGE = "升达康内层打码";

                wipLog.CUST_CODE = string.IsNullOrEmpty(mo.CUST_CODE) ? "" : mo.CUST_CODE;

                wipLog.CDATETIME_CREATED = DateTime.Now;
                wipLog.CDATETIME_MODIFIED = DateTime.Now;
                wipLog.CWORK_DAY = Common.GetWorkDate(wipLog.CDATETIME_CREATED);
                wipLog.CSHIFT_NO = Common.GetShiftNo(wipLog.CDATETIME_CREATED);


                PNLBarCode tmpModel = new PNLBarCode();
                tmpModel.BarCode = wipLog.CSCAN_BARCODE;
                tmpModel.ClearCode = wipLog.CCLEAR_CODE;
                listPnl.Add(tmpModel);

                await DBProvider.MainDB.Insertable<TBL_SFC_PCB_PNL>(wipLog).ExecuteCommandAsync();

                rst.code = "10100";
                rst.Success = true;
                rst.Datas = listPnl;
                rst.TotalRows = listPnl.Count;
                rst.Content = "条码获取成功!";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();

                Log.LogError($"获取条码异常：{ex.Message}");
                Log.LogError($"获取条码异常：{ex.StackTrace}");
            }
            return rst;
        }



        [HttpGet]
        public async Task<FunctionResult> GetScanBarcode_BAK(string LotNO, string CurDate, string MachineName, string BarcodeType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var mo = await DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == LotNO).FirstAsync();
                if (mo == null)
                {
                    rst.Success = false;
                    rst.Content = $"请检查当前LOT({LotNO})是否有误！";
                    return rst;
                }

                List<TBL_MO_SCHEDULE> list = await DBProvider.MainDB.Queryable<TBL_MO_SCHEDULE, TBL_MO>((T1, T2) => new object[] {
                JoinType.Left,T1.CORDER_ID==T2.CID}).Where((T1, T2) => T2.CORDER_NO == LotNO).With(SqlWith.NoLock).Select((T1, T2) => new TBL_MO_SCHEDULE
                {
                    CORDER_ID = T2.CID,
                    CID = SqlFunc.GetSelfAndAutoFill(T1.CID)
                }).ToListAsync();


                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "请检查LOT是否存在或者是否排产!";
                    return rst;
                }

                TBL_BD_ITEM itemEntity = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(p => p.CID == mo.CITEM_ID).First();
                TBL_MO_SCHEDULE ms = list[0];
                var barcode = "";
                //lot数量管控
                //var counts = DBProvider.MainDB.Queryable<TBL_SFC_WIP>().With(SqlWith.NoLock).Where(x => x.CORDER_ID == ms.CORDER_ID && x.CTYPE == "PANEL" && SqlFunc.IsNullOrEmpty(x.CIS_SCRAP) && x.CIS_PRINT == "Y").ToList().Count();
                //if (counts == (ms.CSCHEDULE_QTY))
                //{
                //    rst.Success = false;
                //    rst.Content = "该LOT已经获取了" + (ms.CSCHEDULE_QTY) + "块板的条码，不能再使用此Lot卡号进行开料打码";
                //    return rst;
                //}

                long workstationId = Common.GetWorkstationId(MachineName);

                var item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(x => x.CID == ms.CITEM_ID).First();

                var lalist = item.CITEM_NO.Split('.');

                string Layer = lalist.Count() > 1 ? lalist.Last().ToUpper().Replace("L", "") : "";

                if (item.CITEM_NO.Substring(2, 1) == "4")
                {
                    Layer = "";
                }
                List<PNLBarCode> listPnl = new List<PNLBarCode>();
                //查找是否有没打的码
                var data = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == LotNO).First();
                if (data != null)
                {
                    PNLBarCode tmpModel = new PNLBarCode();
                    tmpModel.BarCode = data.CSCAN_BARCODE;
                    tmpModel.ClearCode = Layer.Length > 1 ? Layer.Substring(0, 1) : "2";
                    listPnl.Add(tmpModel);

                }
                else
                {

                    TBL_SFC_PCB_BARCODE_PARAM selParam = DBProvider.MainDB.Queryable<TBL_SFC_PCB_BARCODE_PARAM>().Where(p => p.CORDER_NO == LotNO).First();

                    string mo_CPLAN_QTY = Convert.ToInt32(mo.CPLAN_QTY).ToString();

                    int sum = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == LotNO).Sum(s => s.CPRINT_QTY);

                    if (selParam != null)
                    {

                        if (sum >= mo.CPLAN_QTY)
                        {
                            rst.Success = false;
                            rst.Content = "该LOT已经获取了" + mo_CPLAN_QTY + "块板的条码，不能再使用此Lot卡号进行打码";
                            return rst;
                        }
                    }

                    List<TBL_SFC_PCB_PNL> listAll = new List<TBL_SFC_PCB_PNL>();
                    TBL_SFC_PCB_PNL wipLog = new TBL_SFC_PCB_PNL();
                    wipLog.CID = YitIdHelper.NextId();
                    wipLog.CUSER_CREATED = "BarCode_Inside";
                    wipLog.CSCAN_BARCODE = await GetCodeByRule("WMS_CSCAN_BARCODE");
                    wipLog.CORDER_ID = ms.CORDER_ID;
                    wipLog.CORDER_NO = LotNO;
                    wipLog.CITEM_ID = ms.CITEM_ID;
                    wipLog.CITEM_NO = itemEntity.CITEM_NO;
                    wipLog.MachineName = MachineName;
                    wipLog.CWORK_STATION_ID = workstationId;
                    wipLog.CPRINT_QTY = 1;
                    wipLog.printType = 3;
                    wipLog.MESAGE = "升达康内层打码";
                    listAll.Add(wipLog);

                    PNLBarCode tmpModel = new PNLBarCode();
                    tmpModel.BarCode = wipLog.CSCAN_BARCODE;
                    tmpModel.ClearCode = Layer.Length > 1 ? Layer.Substring(0, 1) : "2";
                    listPnl.Add(tmpModel);

                    await DBProvider.MainDB.Insertable<TBL_SFC_PCB_PNL>(listAll).ExecuteCommandAsync();


                    if (selParam == null)
                    {
                        selParam = new TBL_SFC_PCB_BARCODE_PARAM();
                        selParam.CID = YitIdHelper.NextId();
                        selParam.CSCAN_BARCODE = LotNO;
                        selParam.CORDER_NO = LotNO;
                        selParam.CBARCODE_PARAM = "/api/UD/MO/HZJY/GetScanBarcode?LotNO=" + LotNO + "&CurDate=" + CurDate + "&MachineName=" + MachineName + "&BarcodeType=" + BarcodeType + "";//JsonConvert.SerializeObject(tmpRst.data);
                        selParam.CUSER_CREATED = "AutoComplement";
                        selParam.CROWREMARK = "";
                        selParam.CITEM_NO = itemEntity.CITEM_NO; ;
                        selParam.CQTY = Convert.ToInt32(mo.CPLAN_QTY);
                        await DBProvider.MainDB.Insertable(selParam).ExecuteCommandAsync();
                    }
                    else
                    {
                        TBL_SFC_PCB_BARCODE_PARAM selParam2 = new TBL_SFC_PCB_BARCODE_PARAM();
                        selParam2.CID = selParam.CID;
                        selParam2.CSCAN_BARCODE = LotNO;
                        selParam2.CORDER_NO = LotNO;
                        selParam2.CBARCODE_PARAM = "/api/UD/MO/HZJY/GetScanBarcode?LotNO=" + LotNO + "&CurDate=" + CurDate + "&MachineName=" + MachineName + "&BarcodeType=" + BarcodeType + "";//JsonConvert.SerializeObject(tmpRst.data);
                        selParam2.CUSER_CREATED = "xluser";
                        selParam2.CROWREMARK = "";
                        selParam2.CITEM_NO = itemEntity.CITEM_NO;
                        selParam2.CQTY = Convert.ToInt32(mo.CPLAN_QTY);
                        selParam2.COK_QTY = selParam.COK_QTY + 1;//数量+1

                        await DBProvider.MainDB.Updateable(selParam2).ExecuteCommandAsync();
                    }


                }

                rst.code = "10100";
                rst.Success = true;
                rst.Datas = listPnl;
                rst.TotalRows = listPnl.Count;
                rst.Content = "条码获取成功!";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        [HttpGet]
        public async Task<FunctionResult> GetProduct(string LotNO, string CurDate, string MachineName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var mo = await DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == LotNO).FirstAsync();
                if (mo == null)
                {
                    rst.Success = false;
                    rst.Content = $"请检查当前LOT({LotNO})是否有误！";
                    return rst;
                }

                // 判断是否已全部打印
                int sum = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == LotNO && p.CIS_USED == "Y").Count();

                if (sum >= mo.CPLAN_QTY)
                {
                    rst.Success = false;
                    rst.Content = $"该LOT({LotNO})已打印了{mo.CPLAN_QTY}个pnl码，不能再打印";
                    return rst;
                }

                // 测试打码位置用
                //  var rs = await DBProvider.MainDB.Ado.GetDataTableAsync($@"exec SP_Coding_INFO_20240606_test_10 '{LotNO}'");

                var rs = await DBProvider.MainDB.Ado.GetDataTableAsync($@"exec SP_Coding_INFO_20240606 '{LotNO}'");


                if (rs.Rows.Count < 1)
                {
                    //Thread thread = new Thread(IFSLot);
                    //thread.Start();
                    rst.Success = false;
                    rst.Content = "工单正在同步,请一分钟后重试!";
                    return rst;
                }



                if (Convert.ToString(rs.Rows[0]["PanelThicknessCopper"]) == null || Convert.ToString(rs.Rows[0]["PanelThicknessCopper"]) == "" || Convert.ToString(rs.Rows[0]["PanelThicknessCopper"]) == "缺少铜厚信息")
                {
                    //Thread thread = new Thread(IFSLotMI);
                    //thread.Start();

                    rst.Success = false;
                    rst.Content = "ERP铜厚信息正在同步,请一分钟后重试!";
                    IFSLotMI();
                    return rst;
                }

                long workstationId = Common.GetWorkstationId(MachineName);

                var param = DBProvider.MainDB.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(x => x.CITEM_ID == mo.CITEM_ID && x.CTYPE == "INSIDE").First();

                string itemNo = rs.Rows[0]["ItemNO"].ToString();
                string layer = "";
                var layerLetter = itemNo.Substring(2, 1);

                if (rs.Rows[0]["Layer"] != DBNull.Value && rs.Rows[0]["Layer"].ToString() != "")
                {
                    layer = rs.Rows[0]["Layer"].ToString();
                }

                // 6层小板重新设置坐标
                ResetPosition(rs, layer);

                if (param == null)
                {
                    var data1 = CreateBarcodeParams(rs, mo.CITEM_ID, LotNO, layerLetter, workstationId);
                    var res = DBProvider.MainDB.Insertable<TBL_BD_PCB_BARCODE_PARAMS>(data1).ExecuteCommand();
                }

                // 格式化铜厚
                rs.Rows[0]["PanelThicknessCopper"] = StringHelper.GetNumericFromString(rs.Rows[0]["PanelThicknessCopper"].ToString());



                string[] tmpArr = itemNo.Split('-');

                var selParam = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_BARCODE_PARAM>().Where(p => p.CORDER_NO == LotNO && p.CTYPE == "01").FirstAsync();
                if (selParam == null)
                {
                    selParam = new TBL_SFC_PCB_BARCODE_PARAM();
                    selParam.CID = YitIdHelper.NextId();
                    selParam.CSCAN_BARCODE = LotNO;
                    selParam.CORDER_NO = LotNO;
                    selParam.CBARCODE_PARAM = "/api/UD/MO/HZJY/GetProduct?LotNO=" + LotNO + "&CurDate=" + CurDate + "&MachineName=" + MachineName + "&BarcodeType=PNL";//JsonConvert.SerializeObject(tmpRst.data);
                    selParam.CUSER_CREATED = "BarCode_Inside";
                    selParam.CUSER_MODIFIED = "BarCode_Inside";
                    selParam.CROWREMARK = "";
                    selParam.CITEM_NO = tmpArr[0];
                    selParam.CITEM_VERSION = tmpArr.Length > 1 ? tmpArr[1] : "";
                    selParam.CQTY = Convert.ToInt32(mo.CPLAN_QTY);
                    selParam.CTYPE = "01";
                    selParam.CUST_CODE = string.IsNullOrEmpty(mo.CUST_CODE) ? "" : mo.CUST_CODE;
                    await DBProvider.MainDB.Insertable(selParam).ExecuteCommandAsync();
                }
                rst.Datas = rs;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public async Task<FunctionResult> PrintResult(List<PrintResult> printResult)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (printResult == null || printResult.Count == 0)
                {
                    throw new Exception("PrintResult参数不能为空");
                }
                Logger.LogInformation(JsonConvert.SerializeObject(printResult));
                List<string> sqlList = new List<string>();

                string firstPnl = printResult[0].BarCode;
                string orderNo = "";

                // 更新该工单的已打码数量
                //string sql = $"update TBL_SFC_PCB_BARCODE_PARAM set COK_QTY=COK_QTY+1 where CORDER_NO='{mo.CORDER_NO}'";
                //await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
                DateTime sDate = DateTime.Now;

                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    orderNo = await db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CSCAN_BARCODE.Equals(firstPnl))
                        .Select(p => p.CORDER_NO)
                        .FirstAsync();
                    foreach (var item in printResult)
                    {
                        item.Grade = string.IsNullOrEmpty(item.Grade) ? "" : item.Grade;

                        sqlList.Add($"update TBL_SFC_PCB_PNL set CGRADE='{item.Grade}',CDATETIME_MODIFIED=getdate(),CIS_USED='Y' where CSCAN_BARCODE='{item.BarCode}'");

                        #region 2024-06-14注释
                        //判断LOT是否存在
                        //TBL_SFC_PCB_PNL selPnl = db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CSCAN_BARCODE == item.BarCode).OrderBy(p => p.CSCAN_BARCODE).First();
                        //if (selPnl != null)
                        //{

                        //    var mo = await DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == selPnl.CORDER_NO).FirstAsync();

                        //    string mo_CPLAN_QTY = Convert.ToInt32(mo.CPLAN_QTY).ToString();
                        //    if (mo != null)
                        //    {
                        //        if (selPnl.CPRINT_QTY == mo.CPLAN_QTY)
                        //        {
                        //            rst.Success = false;
                        //            rst.Content = "该LOT已经获取了" + mo_CPLAN_QTY + "块板的条码，不能再使用此Lot卡号进行打码";
                        //            return rst;

                        //        }
                        //    }


                        //    selPnl.CPRINT_QTY = selPnl.CPRINT_QTY + 1;
                        //    selPnl.CGRADE = item.Grade;
                        //    selPnl.CROWREMARK = selPnl.CROWREMARK + selPnl.CGRADE;
                        //    selPnl.CDATETIME_MODIFIED = DateTime.Now;
                        //    selPnl.CIS_USED = "Y";
                        //    selPnl.MESAGE = "升达康打码记录";
                        //    db.Updateable(selPnl).ExecuteCommand();

                        //}
                        #endregion
                    }

                    if (!string.IsNullOrEmpty(orderNo))
                    {
                        sqlList.Add($"update TBL_SFC_PCB_BARCODE_PARAM set COK_QTY=COK_QTY+{printResult.Count} where CORDER_NO='{orderNo}'");
                    }

                    await db.Ado.ExecuteCommandAsync(string.Join(";", sqlList));
                }

                DateTime eDate = DateTime.Now;
                Logger.LogInformation($"PrintResult-sql执行时长：{(eDate - sDate).TotalMilliseconds}");

                rst.Content = "条码打印上传成功!";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "上传打码结果失败!"), rst);
            }
            return rst;
        }

        private TBL_BD_PCB_BARCODE_PARAMS CreateBarcodeParams(DataTable rs, long itemId, string lotNo, string layer, long workstationId)
        {
            TBL_BD_PCB_BARCODE_PARAMS data1 = new TBL_BD_PCB_BARCODE_PARAMS();

            data1.CBARCODE_LENGTH = 4;
            data1.CBARCODE_WIDTH = 4;

            data1.CBARCODE_TYPE = "DataMatrix";


            data1.CBARCODE_X = 0;
            if (rs.Rows[0]["QRCodeAxisX"].ToString().Length > 0)
            {
                data1.CBARCODE_X = Convert.ToDecimal(rs.Rows[0]["QRCodeAxisX"] ?? 0);
            }


            data1.CBARCODE_Y = 0;
            if (rs.Rows[0]["QRCodeAxisY"].ToString().Length > 0)
            {
                data1.CBARCODE_Y = Convert.ToDecimal(rs.Rows[0]["QRCodeAxisY"]);
            }

            if (rs.Rows[0]["PanelThicknessCopper"] != "" && rs.Rows[0]["PanelThicknessCopper"] != null)
            {
                string tmp = StringHelper.GetNumericFromString(rs.Rows[0]["PanelThicknessCopper"].ToString());
                data1.CCOPPER_THICK = Convert.ToDecimal(tmp);
            }
            else
            {
                data1.CCOPPER_THICK = 0;
            }


            data1.CITEM_ID = itemId;
            data1.CJOB_RKEY = Convert.ToInt32(rs.Rows[0]["sourceId"].ToString());
            data1.CLAYER = layer;
            data1.CORDER_NO = lotNo;


            //if (rs.Rows[0]["PanelLength"] == null || Convert.ToString(rs.Rows[0]["PanelLength"]) == ""
            //    || rs.Rows[0]["PanelWidth"] == null || Convert.ToString(rs.Rows[0]["PanelWidth"]) == "")
            //{
            //    throw new Exception("板材长度或宽度为空，请联系工程部!");
            //}


            data1.CPANELA_LENGTH = 0;
            if (rs.Rows[0]["pLenth"].ToString().Length > 0)
            {
                data1.CPANELA_LENGTH = Convert.ToDecimal(rs.Rows[0]["pLenth"]);
            }

            data1.CPANELA_WIDTH = 0;
            if (rs.Rows[0]["pWidth"].ToString().Length > 0)
            {
                data1.CPANELA_WIDTH = Convert.ToDecimal(rs.Rows[0]["pWidth"]);
            }


            data1.CTYPE = "INSIDE";
            if (rs.Rows[0]["PanelThickness"] != "" && rs.Rows[0]["PanelThickness"] != null)
            {
                string tmp = StringHelper.GetNumericFromString(rs.Rows[0]["PanelThickness"].ToString());
                data1.CTHICK = Convert.ToDecimal(tmp);
            }
            else
            {
                data1.CTHICK = 0;
            }

            data1.CWORK_STATION_ID = workstationId;


            return data1;
        }

        //[HttpPost]
        //public async Task<FunctionResult> PrintResult(List<PrintResult> Rst)//修改PermissionRight
        //{
        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {
        //       // StringBuilder sql = new StringBuilder();
        //        foreach (var item in Rst)
        //        {
        //            if (item.Result.ToUpper() == "TRUE")
        //            {
        //               string sql = $"UPDATE dbo.TBL_SFC_WIP SET CUSER_MODIFIED='BarCode_Inside',CIS_PRINT='Y',CGRADE='{item.Grade}',CDATETIME_MODIFIED='{DateTime.Now}' WHERE CSCAN_BARCODE='{item.BarCode}'";
        //               await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
        //            }

        //        }

        //        //Context.SystemLog.WriteDebug(Rst[0].BarCode.ToString());
        //        //Context.SystemLog.WriteError("上传结果:" + Rst.Count.ToString());
        //        //foreach (var item in Rst)
        //        //{
        //        //    Context.SystemLog.WriteError("上传结果:" + item.BarCode.ToString() + "  " + item.Result.ToString());
        //        //}

        //        rst.Content = "条码打印上传成功!";
        //        rst.Success = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message.ToString();
        //    }
        //    return rst;
        //}

        #endregion



        /// <summary>
        /// 调用雪龙WebService接口，下发加工码
        /// </summary>
        /// <param name="LotXfItem"></param>
        /// <returns></returns>
        //public static XL_Result UseXLService1(DRLCODE LotXfItem, string IP)
        //{
        //    string rst = "";
        //    try
        //    {
        //        string body = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <soap:Body>\r\n    <MesToXLZSMZKXFJGM xmlns=\"http://tl.com.org/\">\r\n      <S_DRLCODE>{JsonConvert.SerializeObject(LotXfItem)}</S_DRLCODE>\r\n    </MesToXLZSMZKXFJGM>\r\n  </soap:Body>\r\n</soap:Envelope>";
        //        rst = XLWebRequest.POSTRequest(IP, "/WService/TLWebservice.asmx?MesToXLZSMZKXFJGM=", body);
        //        if (!rst.Contains("<msg>"))
        //        {
        //            return JsonConvert.DeserializeObject<XL_Result>(rst);
        //        }
        //        else
        //        {
        //            string[] msg = Regex.Split(rst, "<msg>");
        //            string[] msg2 = Regex.Split(msg[1], "</msg>");
        //            string rstmsgstr = msg2[0];
        //            var rstmsg = JsonConvert.DeserializeObject<XL_Result>(rstmsgstr);
        //            //XmlDocument rststr = JsonConvert.DeserializeXmlNode(rst);
        //            return rstmsg;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //log.WriteError($"调用钻机UseXLService1接口异常：{ex.Message}");
        //        //log.WriteError($"调用钻机UseXLService1接口参数：{JsonConvert.SerializeObject(LotXfItem)}");

        //        //log.WriteError($"=======钻机ip:{IP}=========");
        //        //log.WriteError("返回值：" + rst);
        //        //log.WriteError("================");

        //        throw new Exception($"调用钻机UseXLService1接口异常：{ex.Message}");
        //    }


        //}

        public static XL_Result UseXLService1(DRLCODE LotXfItem, string IP)
        {
            try
            {
                string body = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <soap:Body>\r\n    <MesToXLZSMZKXFGD xmlns=\"http://tl.com.org/\">\r\n      <S_ORDERINFO>{JsonConvert.SerializeObject(LotXfItem)}</S_ORDERINFO>\r\n    </MesToXLZSMZKXFGD>\r\n  </soap:Body>\r\n</soap:Envelope>";
                var rst = XLWebRequest.POSTRequest(IP, "/WService/TLWebservice.asmx?MesToXLZSMZKXFGDGB=", body);
                string[] msg = System.Text.RegularExpressions.Regex.Split(rst, "<msg>");
                string rstmsgstr = "";
                XL_Result rstmsg = new XL_Result()
                {
                    ErrCode = "1",
                    ErrMsg = "NO",
                    Result = ""
                };
                if (msg.Length == 1)
                {
                    rstmsgstr = msg[0];
                    rstmsg.Result = msg[0];
                }
                else
                {
                    string[] msg2 = Regex.Split(msg[1], "</msg>");
                    rstmsgstr = msg2[0];
                    rstmsg = JsonConvert.DeserializeObject<XL_Result>(rstmsgstr);
                }

                //XmlDocument rststr = JsonConvert.DeserializeXmlNode(rst);
                return rstmsg;
            }
            catch (Exception ex)
            {
                throw new Exception($"调用钻机UseXLService接口异常：{ex.Message}");
            }
        }



        /// <summary>
        /// 队列扣数,输入工站ID和工单编号和扣数数量
        /// </summary>
        /// <param name="CWC_ID"></param>
        /// <param name="OrderID"></param>
        /// <param name="Ccount"></param>
        /// <returns></returns>
        public FunctionResult QueuePutting(long CWC_ID, string OrderID, int Ccount)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                TBL_MO_QUEUE ThisQueue = new TBL_MO_QUEUE();
                var db = DBProvider.MainDB;

                var OrderQuene = db.Queryable<TBL_MO_QUEUE>().With(SqlWith.NoLock).Where(it => it.CWC_ID == CWC_ID && it.CORDER_ID == OrderID)
                    .First();
                if (OrderQuene == null)
                {
                    fr.Success = false;
                    fr.Content = "当前工站工单不存在！";
                    return fr;
                }
                ThisQueue = OrderQuene;

                if (ThisQueue.CSCHEDULE_QTY <= 0)
                {
                    fr.Success = false;
                    fr.Datas = ThisQueue;
                    fr.Content = $"扣数失败，当前工单待做数量{ThisQueue.CSCHEDULE_QTY}！完工数量{ThisQueue.CCOMPLETED_QTY}";
                    return fr;
                }
                //获取到当前工作的工单后做扣数操作
                if (ThisQueue.CCOMPLETED_QTY == 0)
                {//扣数前完工数量等于0，说明当前工单刚开始做
                    ThisQueue.CACTULA_START_TIME = DateTime.Now;
                }
                if (ThisQueue.CIS_HOLD == "Y")
                {
                    ThisQueue.CIS_ACTIVE = "N";
                }
                else
                {
                    ThisQueue.CIS_ACTIVE = "Y";
                }
                ThisQueue.CDATETIME_MODIFIED = DateTime.Now;

                ThisQueue.CSCHEDULE_QTY = ThisQueue.CSCHEDULE_QTY - Ccount;
                ThisQueue.CCOMPLETED_QTY = ThisQueue.CCOMPLETED_QTY + Ccount;
                if (ThisQueue.CSCHEDULE_QTY <= 0)
                {//扣数后排产数量等于0，说明当前工单已经结束
                    ThisQueue.CACTULA_END_TIME = DateTime.Now;
                    ThisQueue.CIS_ACTIVE = "N";
                    ThisQueue.CSTATUS = 60;
                }
                var rst = db.Updateable<TBL_MO_QUEUE>(ThisQueue).ExecuteCommand();
                fr.Datas = ThisQueue;
                fr.Content = "扣数成功！";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }

        /// <summary>
        /// 输入工站ID，返回队列中应该返回的工单
        /// </summary>
        /// <param name="CWC_ID"></param>
        /// <returns></returns>
        public FunctionResult GetWorkOrder(long CWC_ID)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var ActiveOrder = DBProvider.MainDB.Queryable<TBL_MO_QUEUE, TBL_MO, TBL_BD_ITEM>((a, b, c) => new object[] { JoinType.Left, a.CORDER_ID == b.CORDER_NO, JoinType.Left, b.CITEM_ID == c.CID }).Where((a, b, c) => a.CWC_ID == CWC_ID && a.CIS_ACTIVE == "Y").With(SqlWith.NoLock)
                        .OrderBy((a, b, c) => a.CLEVEL, SqlSugar.OrderByType.Desc).OrderBy((a, b, c) => a.CSEQ, SqlSugar.OrderByType.Asc)
                        .Select((a, b, c) => new TBL_MO_QUEUE
                        {
                            CID = a.CID
                    ,
                            CDATETIME_CREATED = a.CDATETIME_CREATED
                    ,
                            CUSER_CREATED = a.CUSER_CREATED
                    ,
                            CDATETIME_MODIFIED = a.CDATETIME_MODIFIED
                    ,
                            CUSER_MODIFIED = a.CUSER_MODIFIED
                    ,
                            CSTATE = a.CSTATE
                    ,
                            CINSTANCE_ID = a.CINSTANCE_ID
                    ,
                            CROWREMARK = a.CROWREMARK
                    ,
                            CENTERPRISE_CODE = a.CENTERPRISE_CODE
                    ,
                            CORG_CODE = a.CORG_CODE
                            ,
                            CQUEUE_NO = a.CQUEUE_NO
                            ,
                            CQUEUE_NAME = a.CQUEUE_NAME
                            ,
                            CORDER_ID = a.CORDER_ID
                            ,
                            CROUTE_ID = a.CROUTE_ID
                            ,
                            CWC_ID = a.CWC_ID
                            ,
                            CSEQ = a.CSEQ
                            ,
                            CLEVEL = a.CLEVEL
                            ,
                            CIS_ACTIVE = a.CIS_ACTIVE
                            ,
                            CIS_HOLD = a.CIS_HOLD
                            ,
                            CSTATUS = a.CSTATUS
                            ,
                            CSCHEDULE_DATE = a.CSCHEDULE_DATE
                            ,
                            CSCHEDULE_QTY = a.CSCHEDULE_QTY
                            ,
                            CCOMPLETED_QTY = a.CCOMPLETED_QTY
                            ,
                            CPLAN_START_TIME = a.CPLAN_START_TIME
                            ,
                            CPLAN_END_TIME = a.CPLAN_END_TIME
                            ,
                            CACTULA_START_TIME = a.CACTULA_START_TIME
                            ,
                            CACTULA_END_TIME = a.CACTULA_END_TIME
                            ,
                            CIS_MANUAL = a.CIS_MANUAL
                            ,
                            CREMARK = a.CREMARK
                            ,
                            CITEM_NO = c.CITEM_NO
                            ,
                            CITEM_VERSION = c.CITEM_VERSION

                        }).First();
                if (ActiveOrder == null)
                {

                    var QueneList = db.Queryable<TBL_MO_QUEUE, TBL_MO, TBL_BD_ITEM>((a, b, c) => new object[] { JoinType.Left, a.CORDER_ID == b.CORDER_NO, JoinType.Left, b.CITEM_ID == c.CID }).Where((a, b, c) => a.CWC_ID == CWC_ID && a.CIS_HOLD == "N" && a.CSTATUS == 0).With(SqlWith.NoLock)
                        .OrderBy((a, b, c) => a.CLEVEL, SqlSugar.OrderByType.Desc).OrderBy((a, b, c) => a.CSEQ, SqlSugar.OrderByType.Asc)
                        .Select((a, b, c) => new TBL_MO_QUEUE
                        {
                            CID = a.CID
                    ,
                            CDATETIME_CREATED = a.CDATETIME_CREATED
                    ,
                            CUSER_CREATED = a.CUSER_CREATED
                    ,
                            CDATETIME_MODIFIED = a.CDATETIME_MODIFIED
                    ,
                            CUSER_MODIFIED = a.CUSER_MODIFIED
                    ,
                            CSTATE = a.CSTATE
                    ,
                            CINSTANCE_ID = a.CINSTANCE_ID
                    ,
                            CROWREMARK = a.CROWREMARK
                    ,
                            CENTERPRISE_CODE = a.CENTERPRISE_CODE
                    ,
                            CORG_CODE = a.CORG_CODE
                            ,
                            CQUEUE_NO = a.CQUEUE_NO
                            ,
                            CQUEUE_NAME = a.CQUEUE_NAME
                            ,
                            CORDER_ID = a.CORDER_ID
                            ,
                            CROUTE_ID = a.CROUTE_ID
                            ,
                            CWC_ID = a.CWC_ID
                            ,
                            CSEQ = a.CSEQ
                            ,
                            CLEVEL = a.CLEVEL
                            ,
                            CIS_ACTIVE = a.CIS_ACTIVE
                            ,
                            CIS_HOLD = a.CIS_HOLD
                            ,
                            CSTATUS = a.CSTATUS
                            ,
                            CSCHEDULE_DATE = a.CSCHEDULE_DATE
                            ,
                            CSCHEDULE_QTY = a.CSCHEDULE_QTY
                            ,
                            CCOMPLETED_QTY = a.CCOMPLETED_QTY
                            ,
                            CPLAN_START_TIME = a.CPLAN_START_TIME
                            ,
                            CPLAN_END_TIME = a.CPLAN_END_TIME
                            ,
                            CACTULA_START_TIME = a.CACTULA_START_TIME
                            ,
                            CACTULA_END_TIME = a.CACTULA_END_TIME
                            ,
                            CIS_MANUAL = a.CIS_MANUAL
                            ,
                            CREMARK = a.CREMARK
                            ,
                            CITEM_NO = c.CITEM_NO
                            ,
                            CITEM_VERSION = c.CITEM_VERSION
                        }).ToList();
                    if (QueneList.Count < 1)
                    {
                        fr.Success = false;
                        fr.Content = "当前工站队列为空！";
                        return fr;
                    }
                    fr.Datas = QueneList.First();
                    fr.Success = true;

                }
                else
                {
                    fr.Datas = ActiveOrder;
                    fr.Success = true;
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }



        public static XL_Result UseXLService(XLGDXF LotXfItem, string IP)
        {
            try
            {
                string body = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <soap:Body>\r\n    <MesToXLZSMZKXFGD xmlns=\"http://tl.com.org/\">\r\n      <S_ORDERINFO>{JsonConvert.SerializeObject(LotXfItem)}</S_ORDERINFO>\r\n    </MesToXLZSMZKXFGD>\r\n  </soap:Body>\r\n</soap:Envelope>";
                var rst = XLWebRequest.POSTRequest(IP, ":8012/WService/TLWebservice.asmx?MesToXLZSMZKXFGDGB=", body);
                string[] msg = System.Text.RegularExpressions.Regex.Split(rst, "<msg>");
                string rstmsgstr = "";
                XL_Result rstmsg = new XL_Result()
                {
                    ErrCode = "1",
                    ErrMsg = "NO",
                    Result = ""
                };
                if (msg.Length == 1)
                {
                    rstmsgstr = msg[0];
                    rstmsg.Result = msg[0];
                }
                else
                {
                    string[] msg2 = Regex.Split(msg[1], "</msg>");
                    rstmsgstr = msg2[0];
                    rstmsg = JsonConvert.DeserializeObject<XL_Result>(rstmsgstr);
                }

                //XmlDocument rststr = JsonConvert.DeserializeXmlNode(rst);
                return rstmsg;
            }
            catch (Exception ex)
            {
                throw new Exception($"调用钻机UseXLService接口异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 获取工站ID
        /// </summary>
        /// <param name="MachineCode"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public static string WORKSTATION(string MachineCode, SqlSugarClient db)
        {
            string sql = $"select b.CID from TBL_EAP_DEVICE a LEFT JOIN TBL_BD_WORKSTATION b on a.CWC_ID=b.CID where a.CDEVICE_NO='{MachineCode}'";
            DataTable dt = db.Ado.GetDataTable(sql);
            if (dt.Rows[0][0].ToString() != "0")
            {
                return dt.Rows[0][0].ToString();
            }

            return "";
        }

        private void ResetPosition(DataTable dt, string layer)
        {
            // 如果不是多层板，不需要重新设置坐标，返回
            if (string.IsNullOrEmpty(layer)) return;

            double pLength = double.Parse(dt.Rows[0]["PanelWidth"].ToString());

            // 如果是大板，不需要重新设置坐标，返回
            if (pLength > 620.5) return;

            int halfLength = (int)pLength / 2 - 200;
            // 多层小尺寸板，需要动态设置y坐标
            if (layer.StartsWith("L2"))
            {
                dt.Rows[0]["QRCodeAxisY"] = halfLength + 5;// 往流铜区内移5mm
            }
            else
            {
                // 第4层与第2层再错开4mm（二维码尺寸4*4）
                dt.Rows[0]["QRCodeAxisY"] = halfLength + 13;
            }
        }

        /// <summary>
        /// 获取工序ID
        /// </summary>
        /// <param name="MachineCode"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public static string PROCESSID(string MachineCode, SqlSugarClient db)
        {
            string sql = $"  select c.CPROCESS_ID from TBL_EAP_DEVICE a  LEFT JOIN TBL_BD_WORKSTATION b on a.CWC_ID = b.CID  LEFT JOIN TBL_BD_WORKSTATION_PROCESS c on b.CID = c.CWORK_STATION_ID where a.CDEVICE_NO = '{MachineCode}' and c.CSEQ = 1";
            DataTable dt = db.Ado.GetDataTable(sql);
            if (dt.Rows[0][0].ToString() != "0")
            {
                return dt.Rows[0][0].ToString();
            }

            return "";
        }


        [SugarTable("TBL_SFC_PCB_BARCODE_PARAM")]
        public class TBL_SFC_PCB_BARCODE_PARAM : ModelBase
        {
            public string CSCAN_BARCODE { get; set; }
            public long? CORDER_ID { get; set; }
            public string CORDER_NO { get; set; }
            public string CBARCODE_PARAM { get; set; }
            public string CITEM_NO { get; set; }
            public int CQTY { get; set; }
            public int COK_QTY { get; set; } = 0;
            public int CNG_QTY { get; set; } = 0;

            /// <summary>
            /// 01：内层 02：外层
            /// </summary>
            public string CTYPE { get; set; } = "01";
            public string CITEM_VERSION { get; set; }

            public string CUST_CODE { get; set; }
        }

        public class CWXXINFO
        {
            public string GDH { get; set; } //工单号
            public string SBBH { get; set; } //设备编号.
            public string CZYH { get; set; } //当前操作的用户名
            public string SJC { get; set; } //时间戳
            public string CWDM { get; set; } //错误代码
            public int CWLX { get; set; } //错误类型
            public string CWNR { get; set; } //错误内容
        }


        async Task<string> GetCodeByRule(string RuleCode)
        {
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top 1 CID from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = 1 };
                //var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                //var rst1 = await PostApiDataAsync<FunctionResult>($@"http://8.135.117.94:6682/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);

                string apiUrl = "http://192.168.64.84:6683/api/bd/RuleGenerator/GetCodeByRuleID";
                string data = JSONHelper.SerializeJSON<Auto_Rule_Model>(wwmodel);
                var rst1 = HttpWebRequestHelper.Post<FunctionResult>(apiUrl, data);

                if (rst1 != null && rst1.Data.Datas != null)
                {

                    var test2 = rst1.Data.Datas[0];
                    if (test2 != null)
                    {
                        return test2.ToString();
                    }
                    else
                    {
                        throw new Exception("生产PNL码错误");
                    }

                }
                else
                {

                    throw new Exception("生产PNL码错误");
                }
            }
            catch (Exception ex)
            {

                throw new Exception($"生产PNL码错误:{ex.Message}");
            }

        }



        async Task<string> GetCodeByRuleBAK(string RuleCode)
        {
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top 1 CID from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = 1 };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                //var rst1 = await PostApiDataAsync<FunctionResult>($@"http://8.135.117.94:6682/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst1 != null && rst1.Data.Datas != null)
                {

                    var test2 = rst1.Data.Datas[0];
                    if (test2 != null)
                    {
                        return test2.ToString();
                    }
                    else
                    {
                        throw new Exception("生产PNL码错误");
                    }

                }
                else
                {

                    throw new Exception("生产PNL码错误");
                }
            }
            catch (Exception ex)
            {

                throw new Exception($"生产PNL码错误:{ex.Message}");
            }

        }

        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }



    }
}
