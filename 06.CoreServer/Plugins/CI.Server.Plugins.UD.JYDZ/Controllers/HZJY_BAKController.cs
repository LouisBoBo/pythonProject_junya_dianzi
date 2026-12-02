using CI.Base.StringUtils;
using CI.Server.Api.Plugins;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Dto;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json;
using SqlSugar;
using System.Collections.Generic;
using System.Data;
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
    public class HZJY_BAKController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public HZJY_BAKController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        private readonly long _out_workstation_id = 4359581078300001;//雪龙2#外层打码工站
        private readonly long _transfer_workstation_id = 4359579646000001;//雪龙2#转码打码工站

        private readonly long _out_workstation_id1 = 4359580180600001;//雪龙1#外层打码工站
        private readonly long _transfer_workstation_id1 = 4359580652300001;//雪龙1#转码打码工站




        [HttpGet]
        public async Task<dynamic> GetXLProductInfo(string LotNO, string MachineCode)
        {
            //FunctionResult rst = new FunctionResult();
            Root result = new Root();
            //result.data.ErrMsg = "NO";


            Data result2 = new Data();
            result2.ErrCode = "0";
            result2.ErrMsg = "NO";
            result2.Result = "";

            Message result3 = new Message();
            result3.code = "10020";
            result3.content = "";

            SqlSugarClient db = null;

            double maxLen = 0;
            double pot_x = 0, pot_y = 0;
            try
            {
                db = DBProvider.MainDB;
                var mo = db.Queryable<TBL_MO>().Where(x => x.CORDER_NO == LotNO).First();
                if (mo == null)
                {
                    //Thread thread = new Thread(IFSLot);
                    //thread.Start();
                    //rst.Success = false;
                    result.success = false;
                    result3.code = "10100";
                    result3.content = "";
                    result2.ErrCode = "0";
                    result2.ErrMsg = "NO";
                    result2.Result = "该LOT卡正在同步,请过一分钟后重试!";
                    result.data = result2;
                    result.message = result3;
                    //throw new Exception(rst.Content);
                }
                var Item = db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(x => x.CID == mo.CITEM_ID).First();
                if (Item == null)
                {
                    //rst.Success = false;
                    result.success = false;
                    result3.code = "10100";
                    result3.content = "";
                    result2.ErrCode = "0";
                    result2.ErrMsg = "NO";
                    result2.Result = "物料未同步到MES，请先同步物料到MES!";
                    result.data = result2;
                    result.message = result3;
                    //throw new Exception(rst.Content);
                }

                //var flag = Common.CheckHasConfigFlow(Item.CITEM_NO, Item.CITEM_VERSION, db);
                //if (!flag)
                //{
                //    rst.Success = false;
                //    rst.Content = $"该产品：{Item.CITEM_NO}{Item.CITEM_VERSION}未配置外层工艺!";
                //    return rst;
                //}


                //判断是否打了内码来确定打码工单的过板模式和区分是外层打码还是转码
                var str = Item.CITEM_NO.Substring(2, 1);
                var is_cross = "";
                long workstationId = 0;
                //var wip_1 =db.Queryable<TBL_SFC_WIP_LOG>().Where(x => x.CORDER_ID == mo.CID && x.CWORKSTATION_ID == "FDA5BCF440A14F01BD7A88254FBA1F61" && x.CSCAN_BARCODE.Length==10).First();
                workstationId = Common.GetWorkstationId(MachineCode);

                if (workstationId == 0)
                {
                    if (Convert.ToInt32(str) < 4)
                    {
                        is_cross = "PASS";
                        //外层打码工站
                        workstationId = _out_workstation_id1;
                    }
                    else
                    {
                        //转码工站
                        workstationId = _transfer_workstation_id1;
                    }
                }

                // var list = new List<XLGDXF>();
                var data = new XLGDXF();
                var data1 = new TBL_BD_PCB_BARCODE_PARAMS();
                var param = await DBProvider.MainDB.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(x => x.CITEM_ID == Item.CID && x.CWORK_STATION_ID == workstationId).FirstAsync();
                DataTable rs = null;
                if (is_cross == "PASS")
                {
                    // 外层打码
                    rs = DBProvider.MainDB.Ado.GetDataTable($@" exec [SP_XRAY_PARAM] '{mo.CITEM_ID}','OUTSIDE','{LotNO}'");
                }
                else
                {
                    // 转码
                    rs = DBProvider.MainDB.Ado.GetDataTable($@" exec [SP_XRAY_PARAM] '{mo.CITEM_ID}','INSIDE_TO_OUTSIDE','{LotNO}'");

                }

                if (rs.Rows.Count < 1)
                {
                    //Thread thread = new Thread(IFSLot);
                    //thread.Start();
                    //rst.Success = false;
                    result.success = false;
                    result3.code = "10100";
                    result3.content = "";
                    result2.ErrCode = "0";
                    result2.ErrMsg = "NO";
                    result2.Result = "该LOT卡正在同步,请过一分钟后重试!";
                    result.data = result2;
                    result.message = result3;
                    //  throw new Exception(rst.Content);
                }

                var DeviceWorkcenter = db.Queryable<TBL_BD_PC_BARCODE_MACHINE, TBL_BD_PC_BARCODE_MACHINE>((a, b) => new object[] { JoinType.Left, a.CASSOCIATED_MACHINE == b.CMACHINE_CODE })
                  .Where((a, b) => a.CMACHINE_CODE == MachineCode)
                  .Select((a, b) => new TBL_BD_PC_BARCODE_MACHINE
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                  }).First();

                if (DeviceWorkcenter == null)
                {
                    // rst.Content = "系统中不存在关联的打码设备！";
                    result2.Result = "系统中不存在关联的打码设备";
                    //  rst.Success = false;
                    //throw new Exception(rst.Content);
                }
                if (string.IsNullOrEmpty(DeviceWorkcenter.CSERVER_IP))
                {
                    // rst.Content = "关联的打码设备未维护IP！";
                    result2.Result = "关联的打码设备未维护IP";
                    //  rst.Success = false;
                    // throw new Exception(rst.Content);
                }


                data1.CBARCODE_LENGTH = 0;
                if (rs.Rows[0]["CODE_LEN"].ToString().Length > 0)
                {
                    data1.CBARCODE_LENGTH = Convert.ToDecimal(rs.Rows[0]["CODE_LEN"] ?? 0);
                }

                data1.CBARCODE_TYPE = Convert.ToString(rs.Rows[0]["CodeType"]);

                data1.CBARCODE_WIDTH = 0;
                if (rs.Rows[0]["CODE_WIDTH"].ToString().Length > 0)
                {
                    data1.CBARCODE_WIDTH = Convert.ToDecimal(rs.Rows[0]["CODE_WIDTH"] ?? 0);
                }

                data1.CBARCODE_X = 0;
                if (rs.Rows[0]["CODE_X"].ToString().Length > 0)
                {
                    data1.CBARCODE_X = Convert.ToDecimal(rs.Rows[0]["CODE_X"] ?? 0);
                }


                data1.CBARCODE_Y = 0;
                if (rs.Rows[0]["CODE_Y"].ToString().Length > 0)
                {
                    data1.CBARCODE_Y = Convert.ToDecimal(rs.Rows[0]["CODE_Y"]);
                }

                if (rs.Rows[0]["PanelThicknessCopper"] != "" && rs.Rows[0]["PanelThicknessCopper"] != null)
                {
                    data1.CCOPPER_THICK = Convert.ToDecimal(rs.Rows[0]["PanelThicknessCopper"]);   //雪龙钻机要的是板材铜厚
                }
                else
                {
                    data1.CCOPPER_THICK = 0;
                }
                data1.CITEM_ID = Item.CID;
                data1.CJOB_RKEY = Convert.ToInt32(Item.CSOURCE_ID);
                data1.CLAYER = str;
                data1.CORDER_NO = LotNO;


                if (rs.Rows[0]["PanelLength"] == null || Convert.ToString(rs.Rows[0]["PanelLength"]) == ""
                    || rs.Rows[0]["PanelWidth"] == null || Convert.ToString(rs.Rows[0]["PanelWidth"]) == "")
                {
                    //Thread thread = new Thread(IFSLotMI);
                    //thread.Start();
                    IFSLotMI();
                    result.success = false;
                    result3.code = "10100";
                    result3.content = "";
                    result2.ErrCode = "0";
                    result2.ErrMsg = "NO";
                    result2.Result = "板材长度或宽度为空，正在同步,请稍后重试!";

                    result.data = result2;
                    result.message = result3;

                    return result;
                    //  rst.Success = false;
                    // throw new Exception(rst.Content);
                }


                data1.CPANELA_LENGTH = 0;
                if (rs.Rows[0]["PanelLength"].ToString().Length > 0)
                {
                    data1.CPANELA_LENGTH = Convert.ToDecimal(rs.Rows[0]["PanelLength"]);
                }

                data1.CPANELA_WIDTH = 0;
                if (rs.Rows[0]["PanelWidth"].ToString().Length > 0)
                {
                    data1.CPANELA_WIDTH = Convert.ToDecimal(rs.Rows[0]["PanelWidth"]);
                }


                data1.CTYPE = Convert.ToString(rs.Rows[0]["PAR_TYPE"]);
                data1.CTHICK = Convert.ToDecimal(rs.Rows[0]["PanelThickness"]);
                data1.CWORK_STATION_ID = workstationId;

                maxLen = Convert.ToDouble(data1.CPANELA_LENGTH);
                // x-ray读码坐标
                if (maxLen > 622.5)
                {
                    pot_x = 65;
                    pot_y = Convert.ToDouble(data1.CBARCODE_WIDTH) / 2;
                }
                else
                {
                    pot_x = 65;
                    pot_y = Convert.ToDouble(data1.CPANELA_LENGTH) / 2;
                }

                if (data1.CTHICK == 0 || data1.CTHICK == null)
                {
                    data1.CTHICK = 0;
                }

                if (data1.CCOPPER_THICK == 0 || data1.CCOPPER_THICK == null)
                {
                    data1.CCOPPER_THICK = 0;
                }

                data.GDXX = new ORDER_INFO()
                {
                    GDH = mo.CORDER_NO,
                    BSL = (int)mo.CPLAN_QTY,
                    BC = data1.CPANELA_LENGTH,
                    BK = data1.CPANELA_WIDTH,

                    BH = Convert.ToDecimal(data1.CTHICK),
                    TH = Convert.ToDecimal(data1.CCOPPER_THICK),

                    ZMWZX = Convert.ToDecimal(pot_x),
                    ZMWZY = Convert.ToDecimal(pot_y)
                };
                data.ZJBH = "";
                data.SJC = DateTime.Now.ToString();
                data.SBBH = DeviceWorkcenter.CMACHINE_CODE;

                data.SFGB = is_cross == "PASS" ? "1" : "2";
                data.Extend1 = "FILL";
                data.Extend2 = "";

                //list.Add(data);

                if (param == null)
                {
                    var res = db.Insertable<TBL_BD_PCB_BARCODE_PARAMS>(data1).ExecuteCommand();
                }
                var mo_qu = db.Queryable<TBL_MO_QUEUE>().Where(x => x.CORDER_ID == LotNO && x.CWC_ID == workstationId).First();
                if (mo_qu != null)
                {
                    if (mo_qu.CSCHEDULE_QTY == 0)
                    {
                        result.success = false;
                        result3.code = "10100";
                        result3.content = "";
                        result2.ErrCode = "0";
                        result2.ErrMsg = "NO";
                        result2.Result = "工单重复录入";
                        result.data = result2;
                        result.message = result3;
                        return result;
                        // throw new Exception(rst.Content);
                    }
                }
                else
                {
                    FunctionResult rstCode = QueueIn(mo.CORDER_NO, Convert.ToDouble(mo.CPLAN_QTY), workstationId, false);
                    if (rstCode.Success == false)
                    {
                        result.success = false;
                        result3.code = "10100";
                        result3.content = "";
                        result2.ErrCode = "0";
                        result2.ErrMsg = "NO";
                        result2.Result = rstCode.Content;
                        result.data = result2;
                        result.message = result3;
                        return result;
                    }
                }
                // var param =db.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(x => x.CWORK_STATION_ID == workstationId && x.CITEM_ID == mo.CITEM_ID).First();

                XLGDXF_NEW thisLotXF = new XLGDXF_NEW();
                thisLotXF.GDXX = new XLORDER_INFO()
                {
                    GDH = mo.CORDER_NO,
                    BSL = (int)mo.CPLAN_QTY,
                    BC = Convert.ToDouble(data1.CPANELA_LENGTH),
                    BK = Convert.ToDouble(data1.CPANELA_WIDTH),
                    BH = Convert.ToDouble(data1.CTHICK),
                    TH = Convert.ToDouble(data1.CCOPPER_THICK),
                    ZMWZX = Convert.ToDouble(data1.CBARCODE_X),
                    ZMWZY = Convert.ToDouble(data1.CBARCODE_Y),
                    WZBM = "",
                    GXM = "",
                    CB = data1.CLAYER,
                    JGMSL = 0
                };

                thisLotXF.SJC = DateTime.Now.ToString();
                thisLotXF.SBBH = DeviceWorkcenter.CMACHINE_CODE;
                thisLotXF.SFGB = is_cross == "PASS" ? "1" : "2";
                //thisLotXF.Extend1 = is_cross;
                //thisLotXF.Extend2 = "FILL";
                result2.ErrMsg = "OK";
                result2.ErrCode = "0";

                var XF_result = Common.UseXLService(thisLotXF, DeviceWorkcenter.CSERVER_IP);//要建打码设备表
                if (XF_result.ErrMsg != "OK")
                {
                    // rst.Success = false;
                    //  rst.Content = $"调用钻机下发工单参数接口错误！错误编码：{XF_result.ErrCode},错误：{XF_result.ErrMsg},{XF_result.Result}";
                    result2.ErrMsg = $"调用钻机下发工单参数接口错误！错误编码：{XF_result.ErrCode},错误：{XF_result.ErrMsg},{XF_result.Result}";
                    result.success = false;
                    result.data = result2;
                    result.message = result3;
                    return result;
                    //throw new Exception(rst.Content);
                }
                else
                {
                    result2.ErrMsg = "OK";
                    result2.ErrCode = "0";
                }

                //rst.Datas = data;
                //rst.Success = true;


                result2.Result = JsonConvert.SerializeObject(data);

                result.success = true;
                result.data = result2;
                result.message = result3;



            }
            catch (Exception ex)
            {
                result.success = false;
                result3.code = "10100";
                result3.content = "";
                result2.ErrCode = "0";
                result2.ErrMsg = "NO";
                result2.Result = ex.Message;

                result.data = result2;
                result.message = result3;
            }
            finally
            {
                if (db != null)
                {
                    db.Close();
                }
            }
            return result;
        }

        [HttpPost]
        public async Task<dynamic> CheckXLBarcode(CHECK_BARCODE model)
        {
            XL_Result rst = new XL_Result();
            SqlSugarClient db = null;
            try
            {
                //Context.Begin();
                db = DBProvider.MainDB;
                var mo = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == model.LotNo).First();
                if (mo == null)
                {
                    rst.ErrCode = "1";
                    rst.ErrMsg = "NO";
                    rst.Result = $"请检查当前LOT({model.LotNo})是否有误！";
                    return rst;
                }
                var DeviceWorkcenter = db.Queryable<TBL_BD_PC_BARCODE_MACHINE, TBL_BD_PC_BARCODE_MACHINE>((a, b) => new object[] { JoinType.Left, a.CASSOCIATED_MACHINE == b.CMACHINE_CODE })
                    .Where((a, b) => a.CMACHINE_CODE == model.MachineCode)
                    .Select((a, b) => new TBL_BD_PC_BARCODE_MACHINE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).First();
                if (string.IsNullOrEmpty(DeviceWorkcenter.CSERVER_IP))
                {
                    rst.ErrCode = "1";
                    rst.ErrMsg = "NO";
                    rst.Result = $"关联的打码设备未维护IP！";
                    return rst;
                }
                var workstationId = Common.GetWorkstationId(model.MachineCode);
                var processid = 0;//Common.PROCESSID(model.MachineCode, db);

                string MSGResult = "";
                //非过板模式，转码使用
                if (model.IsCross != "PASS")
                {
                    if (!string.IsNullOrEmpty(model.Barcode))
                    {
                        //XRAY读码成功
                        //查找外层工单对应的产品ID
                        var OutOrder = db.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Left, a.CITEM_ID == b.CID }).With(SqlWith.NoLock)
                            .Where(a => a.CORDER_NO == model.LotNo)
                            .Select((a, b) => new { a, b.CITEM_NO }).First();

                        //查找码对应的产品ID
                        var InCode = db.Queryable<TBL_SFC_PCB_PNL, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Left, a.CITEM_ID == b.CID }).With(SqlWith.NoLock)
                            .Where(a => a.CSCAN_BARCODE == model.Barcode)
                            .Select((a, b) => new { a, b.CITEM_NO }).First();

                        if (OutOrder == null)
                        {

                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = $"请检查当前LOT({model.LotNo})是否有误！";

                            return rst;
                        }
                        if (InCode == null)
                        {

                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = $"请检查当前条码({model.Barcode})是否有误！";

                            return rst;
                        }
                        var aa = InCode.CITEM_NO.Substring(0, 9);
                        var bb = OutOrder.CITEM_NO.Substring(0, 9);
                        //if (OutOrder.a.CITEM_ID != InCode.a.CITEM_ID)
                        if (aa != bb)
                        {
                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = $"当前条码({model.Barcode})代表的产品型号和当前工单({model.LotNo})代表的产品型号不一致！";

                            return rst;
                        }


                        var wip = InCode.a;



                        //wip.CPROCESS_ID = processid;
                        wip.CWORK_STATION_ID = workstationId;
                        wip.CDATETIME_MODIFIED = DateTime.Now;

                        TBL_BD_ITEM itemEntity = db.Queryable<TBL_BD_ITEM>().Where(p => p.CID == mo.CITEM_ID).First();

                        TBL_SFC_PCB_PNL selPnl = db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == model.LotNo && p.CIS_USED == "N").First();
                        if (selPnl == null)
                        {
                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = $"当前批次{model.LotNo}没有获取到可用的条码！";
                            return rst;
                        }
                        // 更新打码时间
                        selPnl.CDATETIME_CREATED = DateTime.Now;
                        selPnl.CUSER_MODIFIED = "AutoComplement";
                        selPnl.CIS_USED = "Y";
                        selPnl.printType = 1;
                        db.Updateable(selPnl).ExecuteCommand();
                        modelBarcode barcode2 = new modelBarcode();
                        barcode2.Barcode = selPnl.CSCAN_BARCODE;
                        barcode2.ShowBarcode = selPnl.CSCAN_BARCODE;

                        TBL_SFC_PCB_XRAY_BINDING modelXray = new TBL_SFC_PCB_XRAY_BINDING();
                        modelXray.CIN_BARCODE = model.Barcode;
                        modelXray.COUT_BARCODE = barcode2.Barcode;
                        db.Insertable(modelXray).ExecuteCommand();




                        var result = db.Updateable<TBL_SFC_PCB_PNL>(wip).ExecuteCommand();
                        if (result < 1)
                        {
                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = "更新TBL_SFC_PCB_PNL表失败";

                            return rst;
                        }

                        DRLCODE dRLCODE = new DRLCODE();
                        dRLCODE.SBBH = DeviceWorkcenter.CMACHINE_CODE;
                        dRLCODE.SJC = DateTime.Now.ToString();
                        dRLCODE.ZJBH = "";
                        dRLCODE.JGM = new DRL_CODE { DrlCode = model.Barcode, InCode = model.Barcode };

                        var XFJGM_result = Common.UseXLService1(dRLCODE, DeviceWorkcenter.CSERVER_IP);
                        MSGResult = XFJGM_result.Result;
                        if (XFJGM_result.ErrMsg != "OK")
                        {

                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = $"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}";

                            return rst;
                        }
                    }
                    else
                    {
                        //XRAY读码失败
                        //非自动补码模式
                        if (model.IsComplement != "FILL")
                        {
                            rst.ErrCode = "1";
                            rst.ErrMsg = "NO";
                            rst.Result = "未上传有效码，且此产品为非自动补码产品，打码失败！";

                            return rst;
                        }
                        else               //自动补码模式
                        {
                            List<TBL_SFC_PCB_PNL> list = new List<TBL_SFC_PCB_PNL>();
                            List<TBL_SFC_PCB_BARCODE_PARAM> listParm = new List<TBL_SFC_PCB_BARCODE_PARAM>();
                            TBL_BD_ITEM itemEntity = db.Queryable<TBL_BD_ITEM>().Where(p => p.CID == mo.CITEM_ID).First();

                            //如果没有打码删除以前的资料(防止参数有变化,删除后可以重新获取参数)
                            TBL_SFC_PCB_PNL PNL = db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == model.LotNo && p.CPRINT_QTY > 0).First();
                            if (PNL == null)
                            {
                                db.Deleteable<TBL_SFC_PCB_BARCODE_PARAM>().Where(p => p.CORDER_NO == model.LotNo).ExecuteCommand();
                                db.Deleteable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == model.LotNo).ExecuteCommand();
                            }

                            //判断是否存在
                            TBL_SFC_PCB_BARCODE_PARAM selParam = db.Queryable<TBL_SFC_PCB_BARCODE_PARAM>().Where(p => p.CORDER_NO == model.LotNo).First();

                            int sum = db.Queryable<TBL_SFC_PCB_PNL>().Where(p=>p.CORDER_NO==model.LotNo && p.CIS_USED =="Y").Count();

                            string mo_CPLAN_QTY = Convert.ToInt32(mo.CPLAN_QTY).ToString();
                            if (selParam != null)
                            {

                                if (sum >= mo.CPLAN_QTY)
                                {
                                    rst.ErrCode = "1";
                                    rst.ErrMsg = "NO";
                                    rst.Result = "此工单"+ model.LotNo + "打码数量已达到" + mo_CPLAN_QTY + "块，达到该工单计划打码数，不能继续打码，请切换工单！";
                                    return rst;
                                }
                            }


                            // 生成一条PNL条码
                            TBL_SFC_PCB_PNL log = new TBL_SFC_PCB_PNL();
                            log.CID = YitIdHelper.NextId();
                            log.CDATETIME_CREATED = DateTime.Now;
                            log.CDATETIME_MODIFIED = DateTime.Now;
                            log.CUSER_CREATED = "xluser";
                            log.CUSER_MODIFIED = "xluser";
                            log.CSCAN_BARCODE = await GetCodeByRule("WMS_CSCAN_BARCODE");
                            log.CORDER_ID = mo.CID;
                            log.CORDER_NO = model.LotNo;
                            log.CITEM_ID = mo.CITEM_ID;
                            log.CITEM_NO = itemEntity.CITEM_NO;
                            log.CORDER_ID = mo.CID;
                            log.CORDER_NO = model.LotNo;
                            log.CWORK_STATION_ID = workstationId;
                            log.CPRINT_QTY = 1;
                            log.printType = 0;
                            list.Add(log);

                           
                            if (selParam == null)
                            {
                                selParam = new TBL_SFC_PCB_BARCODE_PARAM();

                                selParam.CID = YitIdHelper.NextId();
                                selParam.CSCAN_BARCODE = model.LotNo;
                                selParam.CORDER_NO = model.LotNo;
                                selParam.CBARCODE_PARAM = "CheckXLBarcode;{\"LotNo\":\"" + model.LotNo + "\",\"MachineCode\":\"" + model.MachineCode + "\",\"Barcode\":" + model.Barcode + ",\"IsComplement\":\"FILL\",\"IsCross\":" + model.IsCross + "\"\"}";//JsonConvert.SerializeObject(tmpRst.data);
                                selParam.CUSER_CREATED = "xluser";
                                selParam.CROWREMARK = "";
                                selParam.CITEM_NO = itemEntity.CITEM_NO; ;
                                selParam.CQTY =Convert.ToInt32(mo.CPLAN_QTY);

                                db.Insertable(selParam).ExecuteCommand();
                            }
                            else
                            {
                                TBL_SFC_PCB_BARCODE_PARAM selParam2 = new TBL_SFC_PCB_BARCODE_PARAM();
                                selParam2.CID = selParam.CID;
                                selParam2.CSCAN_BARCODE = model.LotNo;
                                selParam2.CORDER_NO = model.LotNo;
                                selParam2.CBARCODE_PARAM = "CheckXLBarcode;{\"LotNo\":\"" + model.LotNo + "\",\"MachineCode\":\"" + model.MachineCode + "\",\"Barcode\":" + model.Barcode + ",\"IsComplement\":\"FILL\",\"IsCross\":" + model.IsCross + "\"\"}";//JsonConvert.SerializeObject(tmpRst.data);
                                selParam2.CUSER_CREATED = "xluser";
                                selParam2.CROWREMARK = "";
                                selParam2.CITEM_NO = itemEntity.CITEM_NO;
                                selParam2.CQTY = Convert.ToInt32(mo.CPLAN_QTY);
                                selParam2.COK_QTY = selParam.COK_QTY+1; //打码OK数量+1

                                db.Updateable(selParam2).ExecuteCommand();
                            }


                            db.Ado.BeginTran();

                            if (list.Count > 0)
                            {
                                var result1 = db.Insertable<TBL_SFC_PCB_PNL>(list).ExecuteCommand();
                                if (result1 < 1)
                                {
                                    db.Ado.RollbackTran();


                                    rst.ErrCode = "1";
                                    rst.ErrMsg = "NO";
                                    rst.Result = "插入在制品日志表失败！";
                                    return rst;
                                }
                            }


                            db.Ado.CommitTran();


                            if (list.Count > 0)
                            {
                                    DRLCODE dRLCODE = new DRLCODE();
                                    dRLCODE.SBBH = DeviceWorkcenter.CMACHINE_CODE;
                                    dRLCODE.SJC = DateTime.Now.ToString();
                                    dRLCODE.ZJBH = "";
                                    dRLCODE.JGM = new DRL_CODE { DrlCode = list[0].CSCAN_BARCODE, InCode = list[0].CSCAN_BARCODE };

                                    var XFJGM_result = Common.UseXLService1(dRLCODE, DeviceWorkcenter.CSERVER_IP);
                                    if (XFJGM_result.ErrMsg != "OK")
                                    {
                                        rst.ErrCode = "1";
                                        rst.ErrMsg = "NO";
                                        rst.Result = $"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}";

                                        return rst;
                                    }
                              
                            }
                            else
                            {
                                TBL_SFC_PCB_PNL PNLModel = db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == model.LotNo && p.CPRINT_QTY > 0).First();

                                    DRLCODE dRLCODE = new DRLCODE();
                                    dRLCODE.SBBH = DeviceWorkcenter.CMACHINE_CODE;
                                    dRLCODE.SJC = DateTime.Now.ToString();
                                    dRLCODE.ZJBH = "";
                                    dRLCODE.JGM = new DRL_CODE { DrlCode = PNLModel.CSCAN_BARCODE, InCode = PNLModel.CSCAN_BARCODE };

                                    var XFJGM_result = Common.UseXLService1(dRLCODE, DeviceWorkcenter.CSERVER_IP);
                                    if (XFJGM_result.ErrMsg != "OK")
                                    {
                                        rst.ErrCode = "1";
                                        rst.ErrMsg = "NO";
                                        rst.Result = $"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}";

                                        return rst;
                                    }
                               
                            }


                        }
                    }
                }
                else
                {
                    //过板模式，外层打码使用，不用做任何校验，直接下发码
                    TBL_SFC_PCB_PNL ListselPnl = db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == model.LotNo && p.CIS_USED == "N").First();
                    if (ListselPnl == null)
                    {
                        rst.ErrCode = "1";
                        rst.ErrMsg = "NO";
                        rst.Result = $"当前批次{model.LotNo}没有获取到可用的条码！";
                        return rst;
                    }

                    List<TBL_SFC_PCB_PNL> ListPnl = new List<TBL_SFC_PCB_PNL>();
                    TBL_SFC_PCB_PNL selPnl = new TBL_SFC_PCB_PNL();
                    //foreach (var item in ListselPnl)
                    //{
                    // 更新打码时间
                    selPnl.CID = ListselPnl.CID;
                    selPnl.CDATETIME_CREATED = DateTime.Now;
                    selPnl.CUSER_MODIFIED = "AutoComplement";
                    selPnl.CIS_USED = "Y";
                    selPnl.printType = 2;
                    ListPnl.Add(selPnl);
                    // }

                    db.Updateable<TBL_SFC_PCB_PNL>(ListPnl).ExecuteCommand();

                    DRLCODE dRLCODE = new DRLCODE();
                    dRLCODE.SBBH = DeviceWorkcenter.CMACHINE_CODE;
                    dRLCODE.SJC = DateTime.Now.ToString();
                    dRLCODE.ZJBH = "";
                    dRLCODE.JGM = new DRL_CODE { DrlCode = ListselPnl.CSCAN_BARCODE, InCode = ListselPnl.CSCAN_BARCODE };

                    var XFJGM_result = Common.UseXLService1(dRLCODE, DeviceWorkcenter.CSERVER_IP);
                    MSGResult = XFJGM_result.Result;
                    if (XFJGM_result.ErrMsg != "OK")
                    {
                        rst.ErrCode = "1";
                        rst.ErrMsg = "NO";
                        rst.Result = $"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}";
                        return rst;
                    }
                   



                }

                rst.ErrCode = "0";
                rst.ErrMsg = "OK";
                rst.Result = MSGResult;
            }
            catch (Exception ex)
            {

                rst.ErrCode = "1";
                rst.ErrMsg = "NO";
                rst.Result = ex.Message.ToString();

            }
            finally
            {
                if (db != null)
                {
                    db.Close();
                }
            }
            return rst;
        }

        [HttpPost]
        public async Task<FunctionResult> XLCallBackData(SBJGMINFO PrintRst)
        {
            FunctionResult rst = new FunctionResult();

            StringBuilder sb = new StringBuilder();
            try
            {
                DateTime sDate = DateTime.Now;
                DateTime eDate = DateTime.Now;



                if (PrintRst.SBBZ == 0)
                {
                    //查找设备工站

                    var DeviceWorkcenter = await DBProvider.MainDB.Queryable<TBL_BD_PC_BARCODE_MACHINE>().With(SqlWith.NoLock).Where(it => it.CMACHINE_CODE == PrintRst.SBBH).FirstAsync();
                    if (DeviceWorkcenter == null)
                    {
                        throw new Exception("系统中不存在此打码设备！");
                    }

                    eDate = DateTime.Now;
                    sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "TBL_BD_PC_BARCODE_MACHINE 842"));


                    sDate = DateTime.Now;
                    var wip = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(x => x.CSCAN_BARCODE == PrintRst.NM).First();
                    eDate = DateTime.Now;
                    sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "TBL_SFC_WIP 848"));

                    if (wip == null)
                    {

                        throw new Exception("MES系统中不存在此条码！");
                    }

                    DateTime pretime2 = wip.CDATETIME_MODIFIED;
                    sDate = DateTime.Now;
                    var Items = DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Inner, a.CITEM_ID == b.CID })
                        .With(SqlWith.NoLock).Where((a, b) => a.CORDER_NO == PrintRst.GDH)
                        .Select((a, b) => new TBL_BD_ITEM
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(b.CID),
                            CORDER_ID = a.CID
                        }).First();

                    eDate = DateTime.Now;
                    sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "TBL_MO, TBL_BD_ITEM 868"));

                    if (Items == null)
                    {

                        throw new Exception("该工单产品不存在！");
                    }

                    var str = Items.CITEM_NO.Substring(2, 1);
                    long workstationId = 0;
                    workstationId = Common.GetWorkstationId(PrintRst.SBBH);
                    //var wip_1 = Context.GetDB().Queryable<TBL_SFC_WIP_LOG>().Where(x => x.CORDER_ID == Items.CORDER_ID && x.CWORKSTATION_ID == "FDA5BCF440A14F01BD7A88254FBA1F61" && x.CSCAN_BARCODE.Length == 10).First();

                    if (workstationId == 0)
                    {
                        if (Convert.ToInt32(str) < 4)
                        {
                            //外层打码工站
                            workstationId = _out_workstation_id1;
                        }
                        else
                        {
                            //转码工站
                            workstationId = _transfer_workstation_id1;
                        }
                    }

                    sDate = DateTime.Now;
                    FunctionResult rstCode = QueuePutting(workstationId, PrintRst.GDH, 1);
                    eDate = DateTime.Now;
                    sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "QueuePutting接口 894"));

                    if (rstCode.Success == false)
                    {

                        throw new Exception(rstCode.Content);
                    }

                    var rstdata = rstCode.Datas;
                    if (rstdata != null)
                    {
                        wip.CIS_USED = "Y";

                        if (workstationId == _out_workstation_id1)
                        {
                            wip.MESAGE = "Outside";
                        }
                        else
                        {
                            wip.MESAGE = "InsideToOutside";
                        }


                        TBL_MO_QUEUE workingdata = JsonConvert.DeserializeObject<TBL_MO_QUEUE>(JsonConvert.SerializeObject(rstdata));
                        if (workingdata.CSCHEDULE_QTY <= 0)
                        {
                            FunctionResult nextorder = GetWorkOrder(workstationId);
                            if (nextorder.Success == false)
                            {
                                rst.Content = "加工码上传成功，此工单已完成打码，暂无其他工单打码";
                            }
                            else
                            {
                                //var nextorderdata =Convert.ToString(JsonConvert.SerializeObject(nextorder.Datas));
                                //var NextWorkOrder = JsonConvert.DeserializeObject<TBL_MO_QUEUE>(nextorderdata);

                                TBL_MO_QUEUE nextorderdata = JsonConvert.DeserializeObject<TBL_MO_QUEUE>(JsonConvert.SerializeObject(nextorder.Datas));

                                sDate = DateTime.Now;
                                var order = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == nextorderdata.CORDER_ID).With(SqlWith.NoLock).First();
                                eDate = DateTime.Now;
                                sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "tbl_mo 945"));

                                sDate = DateTime.Now;
                                var param = DBProvider.MainDB.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(x => x.CWORK_STATION_ID == workstationId && x.CITEM_ID == order.CITEM_ID).First();
                                eDate = DateTime.Now;
                                sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "TBL_BD_PCB_BARCODE_PARAMS 950"));

                                XLGDXF thisLotXF = new XLGDXF();
                                thisLotXF.GDXX = new ORDER_INFO()
                                {
                                    BC = param.CPANELA_LENGTH,
                                    BK = param.CPANELA_WIDTH
                                        ,
                                    BH = param.CTHICK
                                        ,
                                    TH = Convert.ToDecimal(param.CCOPPER_THICK)
                                        ,
                                    BSL = (int)order.CPLAN_QTY// (int)param.CLOT_QTY
                                        ,
                                    GDH = order.CORDER_NO//.Replace("-", "")
                                        ,
                                    CB = param.CLAYER
                                        ,
                                    ZMWZX = param.CBARCODE_X
                                        ,
                                    ZMWZY = param.CBARCODE_Y
                                };

                                thisLotXF.SJC = DateTime.Now.ToString();
                                thisLotXF.SBBH = DeviceWorkcenter.CMACHINE_CODE;

                                sDate = DateTime.Now;
                                var XF_result = UseXLService(thisLotXF, DeviceWorkcenter.CSERVER_IP);//要建打码设备表
                                eDate = DateTime.Now;
                                sb.AppendFormat("{0},", Common.CalcutelateRunTime(sDate, eDate, "UseXLService接口 979"));

                                if (XF_result.ErrMsg != "OK")
                                {
                                    rst.Success = false;
                                    rst.Content = $"调用钻机下发工单参数接口错误！错误编码：{XF_result.ErrCode},错误：{XF_result.ErrMsg},{XF_result.Result}";
                                    return rst;
                                }
                                rst.Content = "加工码上传成功！";
                            }
                        }
                    }
                }
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
                //Context.SystemLog.WriteError("CallBackData 异常" + ex.Message);
            }
            finally
            {
                //Context.SystemLog.WriteError("CallBack sql执行时长：" + sb.ToString());
            }



            return rst;
        }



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

                if (sum >= mo.CPLAN_QTY)
                {
                    rst.Success = false;
                    rst.Content = $"该LOT({LotNO})已经获取了{ mo.CPLAN_QTY}块板的条码，不能再使用此Lot卡号进行打码";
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
                wipLog.CPRINT_QTY = 0;
                wipLog.printType = 3;
                wipLog.CCLEAR_CODE = Layer.Length > 1 ? Layer.Substring(0, 1) : "2";
                wipLog.MESAGE = "升达康内层打码";
                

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

                string itemNo = rs.Rows[0]["ItemNO"].ToString();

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

                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    orderNo = await db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CSCAN_BARCODE.Equals(firstPnl))
                        .Select(p=>p.CORDER_NO)
                        .FirstAsync();
                    foreach (var item in printResult)
                    {
                        item.Grade = string.IsNullOrEmpty(item.Grade) ? "" : item.Grade;

                        sqlList.Add($"update TBL_SFC_PCB_PNL set CPRINT_QTY=CPRINT_QTY+1,CGRADE='{item.Grade}',CDATETIME_MODIFIED=getdate(),CIS_USED='Y' where CSCAN_BARCODE='{item.BarCode}'");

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

                   await  db.Ado.ExecuteCommandAsync(string.Join(";", sqlList));
                }

                rst.Content = "条码打印上传成功!";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "上传打码结果失败!"), rst);
            }
            return rst;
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
