using CI.Base.StringUtils;
using CI.Server.Api.Plugins;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.UD.JYDZ.Bll;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Yitter.IdGenerator;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 雪龙打码服务 2024年6月14日08:45:25
    /// </summary>
    [Route("api/UD/MO/HZJY/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class XueLongPrintCodeController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public XueLongPrintCodeController(IUnitOfWork unitOfWork,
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
                    throw new Exception($"该工单({LotNO})不存在，请确认工单号!");
                }
                var Item = db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(x => x.CID == mo.CITEM_ID).First();
                if (Item == null)
                {
                    throw new Exception("物料未同步到MES，请先同步物料到MES!");
                }

                //var flag = Common.CheckHasConfigFlow(Item.CITEM_NO, Item.CITEM_VERSION, db);
                //if (!flag)
                //{
                //    rst.Success = false;
                //    rst.Content = $"该产品：{Item.CITEM_NO}{Item.CITEM_VERSION}未配置外层工艺!";
                //    return rst;
                //}


                //判断是否打了内码来确定打码工单的过板模式和区分是外层打码还是转码
                var layer = Item.CITEM_NO.Substring(2, 1);
                var is_cross = "";
                long workstationId = 0;
                //var wip_1 =db.Queryable<TBL_SFC_WIP_LOG>().Where(x => x.CORDER_ID == mo.CID && x.CWORKSTATION_ID == "FDA5BCF440A14F01BD7A88254FBA1F61" && x.CSCAN_BARCODE.Length==10).First();
                workstationId = Common.GetWorkstationId(MachineCode);


                // 电子没有过板模式

                //if (workstationId == 0)
                //{
                //    if (Convert.ToInt32(str) < 4)
                //    {
                //        is_cross = "PASS";
                //        //外层打码工站
                //        workstationId = _out_workstation_id1;
                //    }
                //    else
                //    {
                //        //转码工站
                //        workstationId = _transfer_workstation_id1;
                //    }
                //}

                // var list = new List<XLGDXF>();
                var data = new XLGDXF();
                var data1 = new TBL_BD_PCB_BARCODE_PARAMS();
                var param = await DBProvider.MainDB.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(x => x.CITEM_ID == Item.CID && x.CTYPE == "INSIDE_TO_OUTSIDE").FirstAsync();



                DataTable rs = null;
                if (is_cross == "PASS")
                {
                    // 外层打码
                    rs = db.Ado.GetDataTable($@" exec [SP_XRAY_PARAM] '{mo.CITEM_ID}','OUTSIDE','{LotNO}'");
                }
                else
                {
                    // 转码
                    rs = db.Ado.GetDataTable($@" exec [SP_XRAY_PARAM] '{mo.CITEM_ID}','INSIDE_TO_OUTSIDE','{LotNO}'");
                }

                if (rs.Rows.Count < 1)
                {
                    //Thread thread = new Thread(IFSLot);
                    //thread.Start();
                    //rst.Success = false;
                    //result.success = false;
                    //result3.code = "10100";
                    //result3.content = "";
                    //result2.ErrCode = "0";
                    //result2.ErrMsg = "NO";
                    //result2.Result = "该LOT卡正在同步,请过一分钟后重试!";
                    //result.data = result2;
                    //result.message = result3;
                    //  throw new Exception(rst.Content);

                    throw new Exception("未获取到MI参数!");
                }
              
                // 6层小板重新设置坐标
                ResetPosition(rs, layer,MachineCode,out int transferAngle);

                var DeviceWorkcenter = db.Queryable<TBL_BD_PC_BARCODE_MACHINE, TBL_BD_PC_BARCODE_MACHINE>((a, b) => new object[] { JoinType.Left, a.CASSOCIATED_MACHINE == b.CMACHINE_CODE })
                  .Where((a, b) => a.CMACHINE_CODE == MachineCode)
                  .Select((a, b) => new TBL_BD_PC_BARCODE_MACHINE
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                  }).First();

                if (DeviceWorkcenter == null)
                {
                    throw new Exception("系统中不存在关联的打码设备!");
                }
                if (string.IsNullOrEmpty(DeviceWorkcenter.CSERVER_IP))
                {
                    throw new Exception("关联的打码设备未维护IP!");
                }

                data1 = CreateBarcodeParams(rs, Item, LotNO, layer, workstationId);

                //maxLen = Convert.ToDouble(data1.CPANELA_LENGTH);

                // x-ray读码坐标
                //if (maxLen > 622.5)
                //{
                //    pot_x = 65;
                //    pot_y = Convert.ToDouble(data1.CBARCODE_WIDTH) / 2;

                //}
                //else
                //{
                //    pot_x = 65;
                //    pot_y = Convert.ToDouble(data1.CPANELA_LENGTH) / 2;
                //}
                // 2024-06-27修改
                //pot_x =60;
                //pot_y -= 11;

                //  decimal[] potArr = GetXrayReadCodePosition((double)data1.CPANELA_LENGTH, (double)data1.CPANELA_WIDTH, (int)data1.CBARCODE_X, (int)data1.CBARCODE_Y, layer);

                var CBARCODE_X = data1.CBARCODE_X;
                if (MachineCode== "LNDZ-PRE-DM-002")
                {
                    CBARCODE_X = data1.CBARCODE_X - 20;
                }

                data.GDXX = new ORDER_INFO()
                {
                    GDH = mo.CORDER_NO,
                    BSL = (int)mo.CPLAN_QTY,
                    BC = data1.CPANELA_LENGTH,
                    BK = data1.CPANELA_WIDTH,

                    BH = Convert.ToDecimal(data1.CTHICK),
                    TH = Convert.ToDecimal(data1.CCOPPER_THICK),

                   ZMWZX = CBARCODE_X,
                    ZMWZY = data1.CBARCODE_Y
                    // ZMWZX = potArr[0],
                    //ZMWZY = potArr[1]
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

                // 保存扫描的工单信息
                await SaveLotInfo(LotNO, "03", DeviceWorkcenter.CMACHINE_CODE, Item.CITEM_NO, Item.CITEM_VERSION, (int)mo.CPLAN_QTY,mo.CUST_CODE, db);
             
                XLGDXF_NEW thisLotXF = new XLGDXF_NEW();
                thisLotXF.GDXX = new XLORDER_INFO()
                {
                    GDH = mo.CORDER_NO,
                    BSL = (int)mo.CPLAN_QTY,
                    BC = Convert.ToDouble(data1.CPANELA_LENGTH),
                    BK = Convert.ToDouble(data1.CPANELA_WIDTH),
                    BH = Convert.ToDouble(data1.CTHICK),
                    TH = Convert.ToDouble(data1.CCOPPER_THICK),
                    ZMWZX = Convert.ToDouble(CBARCODE_X),
                    ZMWZY = Convert.ToDouble(data1.CBARCODE_Y),
                    WZBM = "",
                    GXM = "",
                    CB = data1.CLAYER,
                    JGMSL = 0
                };

                thisLotXF.GDXX.ZMWZX = (double) data1.CBARCODE_X;
                thisLotXF.GDXX.ZMWZY = (double)data1.CBARCODE_Y;

                thisLotXF.SJC = DateTime.Now.ToString();
                thisLotXF.SBBH = DeviceWorkcenter.CMACHINE_CODE;
                thisLotXF.SFGB = is_cross == "PASS" ? "1" : "2";
                //thisLotXF.Extend1 = is_cross;
                //thisLotXF.Extend2 = "FILL";
                result2.ErrMsg = "OK";
                result2.ErrCode = "0";

				// 自动转向
				bool transfer = SendTreatment(MachineCode, LotNO, transferAngle, out string sendMsg);
				if (!transfer)
				{
					if (!sendMsg.Contains("手动模式"))
					{
						result2.ErrMsg = $"转向机转向异常：{sendMsg}";
						Logger.LogInformation(result2.ErrMsg);
						result.success = false;
						result.data = result2;
						result.message = result3;

						return result;
					}
					else
					{
						result3.content = "当前转向机处于手动模式，请手动调整转向机角度";
					}
				}

				var XF_result = Common.UseXLService(thisLotXF, DeviceWorkcenter.CSERVER_IP);//要建打码设备表
                if (XF_result.ErrMsg != "OK")
                {
                    // rst.Success = false;
                    //  rst.Content = $"调用钻机下发工单参数接口错误！错误编码：{XF_result.ErrCode},错误：{XF_result.ErrMsg},{XF_result.Result}";
                    result2.ErrMsg = $"调用钻机下发工单参数接口错误！错误编码：{XF_result.ErrCode},错误：{XF_result.ErrMsg},{XF_result.Result}";
                    result.success = false;
                    result.data = result2;
                    result.message = result3;

                    Logger.LogInformation($"调用钻机下发工单参数接口错误！错误编码：{XF_result.ErrCode},错误：{XF_result.ErrMsg},{XF_result.Result}");

                    return result;
                    //throw new Exception(rst.Content);
                }
                else
                {
                    result2.ErrMsg = "OK";
                    result2.ErrCode = "0";
                }

                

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

        [HttpGet]
        public async Task<dynamic> GetXLKLProductInfo(string LotNO, string MachineCode)
        {
            FunctionResult rst = new FunctionResult();
            XL_Result result = new XL_Result
            {
                ErrCode = "1",
                ErrMsg = "NO"
            };
            SqlSugarClient db = null;

            double maxLen = 0;
            //double pot_x = 0, pot_y = 0;
            try
            {

                db = DBProvider.MainDB;
                var mo = db.Queryable<TBL_MO>().Where(x => x.CORDER_NO == LotNO).First();
                if (mo == null)
                {
                    throw new Exception($"该工单({LotNO})不存在，请确认工单号!");
                }
                var Item = db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(x => x.CID == mo.CITEM_ID).First();
                if (Item == null)
                {
                    throw new Exception("物料未同步到MES，请先同步物料到MES!");
                }


                //判断是否打了内码来确定打码工单的过板模式和区分是外层打码还是转码
                var str = Item.CITEM_NO.Substring(2, 1);
                var is_cross = "";
                //var wip_1 =db.Queryable<TBL_SFC_WIP_LOG>().Where(x => x.CORDER_ID == mo.CID && x.CWORKSTATION_ID == "FDA5BCF440A14F01BD7A88254FBA1F61" && x.CSCAN_BARCODE.Length==10).First();
                var workstationId = Common.GetWorkstationId(MachineCode);



                // var list = new List<XLGDXF>();
                var data = new XLGDXF();
                var data1 = new TBL_BD_PCB_BARCODE_PARAMS();
                var param = db.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(x => x.CITEM_ID == Item.CID && x.CTYPE == "OUTSIDE").First();

                // 外层打码
                DataTable rs = db.Ado.GetDataTable($@" exec [SP_XRAY_PARAM_KL] '{mo.CITEM_ID}','OUTSIDE','{LotNO}'");

                if (rs.Rows.Count < 1)
                {
                    throw new Exception("未获取到MI参数!");
                }

                //var DeviceWorkcenter = db.Queryable<TBL_BD_PC_BARCODE_MACHINE, TBL_BD_PC_BARCODE_MACHINE>((a, b) => new object[] { JoinType.Left, a.CASSOCIATED_MACHINE == b.CMACHINE_CODE })
                //  .Where((a, b) => a.CMACHINE_CODE == MachineCode)
                //  .Select((a, b) => new TBL_BD_PC_BARCODE_MACHINE
                //  {
                //      CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                //  }).First();

                //if (DeviceWorkcenter == null)
                //{
                //    rst.Content = "系统中不存在关联的打码设备！";
                //    rst.Success = false;
                //    throw new Exception(rst.Content);
                //}
                //if (string.IsNullOrEmpty(DeviceWorkcenter.CSERVER_IP))
                //{
                //    rst.Content = "关联的打码设备未维护IP！";
                //    rst.Success = false;
                //    throw new Exception(rst.Content);
                //}


                data1 = CreateBarcodeParams(rs, Item, LotNO, str, workstationId);


                //data.GDXX = new ORDER_INFO()
                //{
                //    GDH = mo.CORDER_NO,
                //    BSL = (int)mo.CPLAN_QTY,
                //    BC = data1.CPANELA_LENGTH,
                //    BK = data1.CPANELA_WIDTH,

                //    BH = Convert.ToDecimal(data1.CTHICK),
                //    TH = Convert.ToDecimal(data1.CCOPPER_THICK),

                //    ZMWZX = Convert.ToDecimal(pot_x),
                //    ZMWZY = Convert.ToDecimal(pot_y)
                //};
                //data.ZJBH = "";
                //data.SJC = DateTime.Now.ToString();
                //data.SBBH = MachineCode;

                //data.SFGB = is_cross == "PASS" ? "1" : "2";
                //data.Extend1 = "FILL";
                //data.Extend2 = "";

                //list.Add(data);

                if (param == null)
                {
                    var res = db.Insertable<TBL_BD_PCB_BARCODE_PARAMS>(data1).ExecuteCommand();
                }

                // 保存扫描的工单信息
                await SaveLotInfo(LotNO, "02", MachineCode, Item.CITEM_NO, Item.CITEM_VERSION, (int)mo.CPLAN_QTY,mo.CUST_CODE, db);

                //var mo_qu = db.Queryable<TBL_MO_QUEUE>().Where(x => x.CORDER_ID == LotNO && x.CWC_ID == workstationId).First();
                //if (mo_qu != null)
                //{
                //    if (mo_qu.CSCHEDULE_QTY == 0)
                //    {
                //        rst.Success = false;
                //        rst.Content = "工单重复录入！";
                //        throw new Exception(rst.Content);
                //    }
                //}
                //else
                //{
                //    FunctionResult rstCode = QueueIn(mo.CORDER_NO, mo.CPLAN_QTY, workstationId, false);
                //    if (rstCode.Success == false)
                //    {
                //        rst.Success = false;
                //        rst.Content = rstCode.Content;
                //        return rst;
                //    }
                //}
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
                thisLotXF.SBBH = MachineCode;
                thisLotXF.SFGB = is_cross == "PASS" ? "1" : "2";

                result.ErrMsg = "OK";
                result.ErrCode = "0";
                result.Result = JsonConvert.SerializeObject(thisLotXF);

            }
            catch (Exception ex)
            {

                result.Result = ex.Message;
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

            Logger.LogInformation("CheckXLBarcode请求参数:" + JsonConvert.SerializeObject(model));

            DateTime sDate1 = DateTime.Now;
            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;

            StringBuilder sb = new StringBuilder();

            try
            {
                //Context.Begin();
                db = DBProvider.MainDB;
                var mo = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == model.LotNo).First();

                sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "获取工单信息"));

                if (mo == null)
                {
                    rst.ErrCode = "1";
                    rst.ErrMsg = "NO";
                    rst.Result = $"请检查当前LOT({model.LotNo})是否有误！";
                    return rst;
                }

                //4360807633600001 钻码机1#
                //4360807065000001 钻码机2#

                sDate = DateTime.Now;
                var DeviceWorkcenter = db.Queryable<TBL_BD_PC_BARCODE_MACHINE, TBL_BD_PC_BARCODE_MACHINE>((a, b) => new object[] { JoinType.Left, a.CASSOCIATED_MACHINE == b.CMACHINE_CODE })
                    .Where((a, b) => a.CMACHINE_CODE == model.MachineCode)
                    .Select((a, b) => new TBL_BD_PC_BARCODE_MACHINE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).First();

                eDate = DateTime.Now;
                sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "获取打码机ip地址"));

                if (string.IsNullOrEmpty(DeviceWorkcenter.CSERVER_IP))
                {
                    rst.ErrCode = "1";
                    rst.ErrMsg = "NO";
                    rst.Result = $"关联的打码设备未维护IP！";
                    return rst;
                }
                var workstationId = DeviceWorkcenter.CWORKSTATION_ID;
                //var workstationId = Common.WORKSTATION(model.MachineCode, db);
                var processid = 0;//Common.PROCESSID(model.MachineCode, db);

                int hasPrintPnlCount = 0;

                string MSGResult = "";

                TBL_SFC_PCB_PNL newPnlInfo = null;
                TBL_SFC_PCB_PNL InCode = null;

                bool createNewCode = false;

                //非过板模式，转码使用
                if (model.IsCross != "PASS")
                {
                    if (!string.IsNullOrEmpty(model.Barcode))
                    {
                        // 判断内层码是否是为有效内层码
                        InCode = db.Queryable<TBL_SFC_PCB_PNL>().With(SqlWith.NoLock)
                       .Where(a => a.CSCAN_BARCODE == model.Barcode)
                       .First();

                        if (InCode == null)
                        {
                            // 读到内层为无效内层码，需要重新创建新的外层码
                            createNewCode = true;
                        }
                    }
                    else
                    {
                        createNewCode = true;
                    }
                    if (!createNewCode)
                    {
                        //XRAY读码成功,转码
                        TBL_SFC_PCB_PNL_TRANSFER pnlTransfer = TansferBarcodeToOutSide(model, mo, InCode, DeviceWorkcenter.CMACHINE_CODE, workstationId, db, sb);

                        //modelBarcode barcode2 = new modelBarcode();
                        //barcode2.Barcode = selPnl.CSCAN_BARCODE;
                        //barcode2.ShowBarcode = selPnl.CSCAN_BARCODE;

                        //TBL_SFC_PCB_XRAY_BINDING modelXray = new TBL_SFC_PCB_XRAY_BINDING();
                        //modelXray.CIN_BARCODE = model.Barcode;
                        //modelXray.COUT_BARCODE = barcode2.Barcode;
                        //db.Insertable(modelXray).ExecuteCommand();

                        sDate = DateTime.Now;
                        db.Insertable<TBL_SFC_PCB_PNL_TRANSFER>(pnlTransfer).ExecuteCommand();

                        eDate = DateTime.Now;
                        sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "保存转码信息"));

                        sDate = DateTime.Now;
                        //发送pnl码到打码机(内层码为TransferCode，为转码，用于CallBack接口回写打印状态)
                        SendPnlCodeToPrinter(pnlTransfer.CSCAN_BARCODE, "TransferCode", DeviceWorkcenter.CMACHINE_CODE, DeviceWorkcenter.CSERVER_IP);
                        eDate = DateTime.Now;
                        sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "发送打码数据到打码机"));
                    }
                    else
                    {
                        //XRAY读码失败
                        //非自动补码模式
                        if (model.IsComplement != "FILL")
                        {
                            throw new Exception("未上传有效码，且此产品为非自动补码产品，打码失败！");
                        }
                        //自动补码模式

                        sDate = DateTime.Now;
                        hasPrintPnlCount = GetPrintPnlCount(model.LotNo, db);

                        eDate = DateTime.Now;
                        sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "验证该工单是否打码完成"));

                        if (hasPrintPnlCount >= mo.CPLAN_QTY)
                        {
                            throw new Exception($"此工单({model.LotNo})打码数量已达到{mo.CPLAN_QTY}块，不能继续打码，请切换工单！");
                        }


                        newPnlInfo = await CreatePcbPnlInfo(DeviceWorkcenter.CMACHINE_CODE, mo, 1, "补码", workstationId, db, sb);

                        sDate = DateTime.Now;
                        await db.Insertable<TBL_SFC_PCB_PNL>(newPnlInfo).ExecuteCommandAsync();
                        eDate = DateTime.Now;
                        sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "保存pnl码"));
                        //发送pnl码到打码机
                        sDate = DateTime.Now;
                        SendPnlCodeToPrinter(newPnlInfo.CSCAN_BARCODE, newPnlInfo.CSCAN_BARCODE, DeviceWorkcenter.CMACHINE_CODE, DeviceWorkcenter.CSERVER_IP);

                        eDate = DateTime.Now;
                        sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "发送打码数据到打码机"));
                    }
                }
                else
                {
                    //过板模式，外层打码使用，不用做任何校验，直接下发码
                    // 电子有一台开料打码机，这里不存在过板模式，以下代码可以删除
                    hasPrintPnlCount = GetPrintPnlCount(model.LotNo, db);
                    if (hasPrintPnlCount >= mo.CPLAN_QTY)
                    {
                        throw new Exception($"此工单({model.LotNo})打码数量已达到{mo.CPLAN_QTY}块，不能继续打码，请切换工单！");
                    }

                    newPnlInfo = await CreatePcbPnlInfo(DeviceWorkcenter.CMACHINE_CODE, mo, 2, "开料打码（过板模式）", workstationId, db, sb);
                    await db.Insertable<TBL_SFC_PCB_PNL>(newPnlInfo).ExecuteCommandAsync();
                    //发送pnl码到打码机
                    SendPnlCodeToPrinter(newPnlInfo.CSCAN_BARCODE, newPnlInfo.CSCAN_BARCODE, DeviceWorkcenter.CMACHINE_CODE, DeviceWorkcenter.CSERVER_IP);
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

            eDate = DateTime.Now;
            sb.AppendFormat("{0},", CalcutelateRunTime(sDate1, eDate, "总时长"));
            Logger.LogInformation($"{model.MachineCode}：CheckXLBarcode执行时长数:" + sb.ToString());
            return rst;
        }

        private string CalcutelateRunTime(DateTime sDate, DateTime eDate, string sql)
        {
            TimeSpan tp = eDate - sDate;
            string runTimes = $"{sql}:{tp.TotalMilliseconds}";
            return runTimes;
        }

        [HttpPost]
        public async Task<dynamic> CheckXLKLBarcode(CHECK_BARCODE model)
        {
            XL_Result rst = new XL_Result();
            SqlSugarClient db = null;
            StringBuilder sb = new StringBuilder(); 
            try
            {
                //CHECK_KL_BARCODE model = new CHECK_KL_BARCODE();

                Logger.LogInformation($"CheckXLKLBarcode参数：{JsonConvert.SerializeObject(model)}");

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

                //4360807633600001 钻码机1#
                //4360807065000001 钻码机2#


                var workstationId = Common.GetWorkstationId(model.MachineCode);
                int hasPrintPnlCount = GetPrintPnlCount(model.LotNo, db);
                if (hasPrintPnlCount >= mo.CPLAN_QTY)
                {
                    throw new Exception($"此工单({model.LotNo})打码数量已达到{mo.CPLAN_QTY}块，不能继续打码，请切换工单！");
                }

                var newPnlInfo = await CreatePcbPnlInfo(model.MachineCode, mo, 2, "开料打码（过板模式）", workstationId, db, sb);
                await db.Insertable<TBL_SFC_PCB_PNL>(newPnlInfo).ExecuteCommandAsync();

                DRLCODE dRLCODE = new DRLCODE();
                dRLCODE.SBBH = model.MachineCode;
                dRLCODE.SJC = DateTime.Now.ToString();
                dRLCODE.ZJBH = "";
                dRLCODE.JGM = new DRL_CODE { DrlCode = newPnlInfo.CSCAN_BARCODE, InCode = newPnlInfo.CSCAN_BARCODE };


                rst.ErrCode = "0";
                rst.ErrMsg = "OK";
                rst.Result = JsonConvert.SerializeObject(dRLCODE.JGM);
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
        public async Task<FunctionResult> XLKLCallBackData(SBJGMINFO PrintRst)
        {
            FunctionResult rst = new FunctionResult();

            StringBuilder sb = new StringBuilder();
            try
            {
                DateTime sDate = DateTime.Now;
                DateTime eDate = DateTime.Now;

                Logger.LogInformation($"XLKLCallBackData：{JsonConvert.SerializeObject(PrintRst)}");

                await UpdatePrintStatus(PrintRst,"02");
                rst.Content = "加工码上传成功";
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
                Logger.LogInformation($"XLKLCallBackData：{ex.Message}");
            }
            finally
            {
                //Context.SystemLog.WriteError("CallBack sql执行时长：" + sb.ToString());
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
                string kind = string.IsNullOrEmpty(PrintRst.NM) ? "02" : "03";

                Logger.LogInformation($"XLCallBackData参数：{JsonConvert.SerializeObject(PrintRst)}");
                await UpdatePrintStatus(PrintRst, kind);

                rst.Content = "加工码上传成功";
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
                Logger.LogInformation($"XLCallBackData异常：{ex.Message}");
            }
            finally
            {
                //Context.SystemLog.WriteError("CallBack sql执行时长：" + sb.ToString());
            }



            return rst;
        }

        private async Task<bool> UpdatePrintStatus(SBJGMINFO PrintRst,string kind)
        {
            if (PrintRst.SBBZ == 0)
            {
                //查找设备工站
                List<string> sqlList = new List<string>();
                string sql = "";
                if (PrintRst.NM == "TransferCode")
                {
                    sql = $"update TBL_SFC_PCB_PNL_TRANSFER set cis_used='Y' where CSCAN_BARCODE='{PrintRst.WM}' and CORDER_NO='{PrintRst.GDH}'";
                }
                else
                {
                    sql = $"update TBL_SFC_PCB_PNL set CDATETIME_MODIFIED=getdate(),CIS_USED='Y' where CSCAN_BARCODE='{PrintRst.NM}'";
                }
                sqlList.Add(sql);

                sqlList.Add($"update TBL_SFC_PCB_BARCODE_PARAM set COK_QTY=COK_QTY+1 where CORDER_NO='{PrintRst.GDH}' and CTYPE='{kind}'");

                await DBProvider.MainDB.Ado.ExecuteCommandAsync(string.Join(";",sqlList));

               
                
            }

            return true;
        }

       


        private async Task<bool> SaveLotInfo(string lotNo,string kind,string machineCode,string itemNo,string itemVersion,int planQty,string custCode,SqlSugarClient db)
        {
            var selParam = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_BARCODE_PARAM>().Where(p => p.CORDER_NO == lotNo && p.CTYPE == kind).FirstAsync();
            if (selParam == null)
            {
                selParam = new TBL_SFC_PCB_BARCODE_PARAM();
                selParam.CID = YitIdHelper.NextId();
                selParam.CSCAN_BARCODE = lotNo;
                selParam.CORDER_NO = lotNo;
                selParam.CBARCODE_PARAM = "";//JsonConvert.SerializeObject(tmpRst.data);
                selParam.CUSER_CREATED = "XLUser";
                selParam.CUSER_MODIFIED = "XLUser";
                selParam.CROWREMARK = "";
                selParam.CITEM_NO = itemNo;
                selParam.CITEM_VERSION = itemVersion;
                selParam.CQTY = planQty;
                selParam.CTYPE = kind;
                selParam.CUST_CODE = string.IsNullOrEmpty(custCode) ? "" : custCode;
                await db.Insertable(selParam).ExecuteCommandAsync();
            }

            return true;
        }

        /// <summary>
        /// 取xr-ray的读码坐标位置
        /// </summary>
        /// <param name="plateLength"></param>
        /// <param name="plateWidth"></param>
        /// <param name="layer"></param>
        /// <returns></returns>
        private decimal[] GetXrayReadCodePositionBak(double plateLength, double plateWidth,string layer)
        {
            // 目前工程资料，默认4层以上板，二维码在短边，雪龙打码，需要横向进板
            double maxLen = Math.Max(plateWidth, plateLength);
            double minLen = Math.Min(plateWidth, plateLength);
            decimal[] pot = new decimal[2] { 0, 0 };

            pot[0] = (int)maxLen / 2;// 居中
            pot[1] = (int)minLen / 2;

            //if (layer == "4" || maxLen > 622.5)
            //{
            //    // 4层板或板长大于622.5，短边进雪龙钻机
            //    pot[0] = 65;
            //    pot[1] = (int) minLen/2 ;
            //}
            //else
            //{
            //    // 6层板，横向进板,而且坐标位置为70
            //    pot[0] = 70;
            //    pot[1] = (int)maxLen/2 ;
            //}

            //pot[1] -= 20;

            return pot; 
        }

        private decimal[] GetXrayReadCodePosition(double plateLength, double plateWidth, string layer,int potX,int potY)
        {
            // 目前工程资料，默认4层以上板，二维码在短边，雪龙打码，需要横向进板
            double maxLen = Math.Max(plateWidth, plateLength);
            double minLen = Math.Min(plateWidth, plateLength);
            decimal[] pot = new decimal[2] { 0, 0 };
            if (layer == "4" || maxLen > 620.5)
            {
                // 4层板或板长大于622.5，短边进雪龙钻机
                pot[0] = 65;
                pot[1] = (int)minLen / 2;
            }
            else
            {
                // 6层板，横向进板,而且坐标位置为70
                pot[0] = 70;
                pot[1] = (int)maxLen / 2;
            }

            pot[1] -= 20;

            return pot;
        }

        private TBL_BD_PCB_BARCODE_PARAMS CreateBarcodeParams(DataTable rs,TBL_BD_ITEM Item,string lotNo,string layer,long workstationId)
        {
            TBL_BD_PCB_BARCODE_PARAMS data1 = new TBL_BD_PCB_BARCODE_PARAMS();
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
            data1.CLAYER = layer;
            data1.CORDER_NO = lotNo ;


            if (rs.Rows[0]["PanelLength"] == null || Convert.ToString(rs.Rows[0]["PanelLength"]) == ""
                || rs.Rows[0]["PanelWidth"] == null || Convert.ToString(rs.Rows[0]["PanelWidth"]) == "")
            {
                throw new Exception("板材长度或宽度为空，请联系工程部!");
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

         
            

            if (data1.CTHICK == 0 || data1.CTHICK == null)
            {
                data1.CTHICK = 0;
            }

            if (data1.CCOPPER_THICK == 0 || data1.CCOPPER_THICK == null)
            {
                data1.CCOPPER_THICK = 0;
            }


            return data1 ;
        }

        /// <summary>
        /// 取该工单已打印的pnl，含CIS_USED为N的pnl数，防止已正常打码，但未正常回写CIS_USED
        /// </summary>
        /// <param name="lotNo"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        private int GetPrintPnlCount(string lotNo, SqlSugarClient db)
        {
            //int sum = await db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CORDER_NO == lotNo ).CountAsync();
            //return sum;

            string sql = $"select count(cid) from vm_pcb_outside_pnl where corder_no='{lotNo}'";

           DataTable  dt = db.Ado.GetDataTable(sql);
            return int.Parse(dt.Rows[0][0].ToString());
        }

        private async Task<TBL_SFC_PCB_PNL> CreatePcbPnlInfo(string machineCode,TBL_MO mo,int pnlType, string msg , long workstationId,SqlSugarClient db,StringBuilder sb)
        {
            //var workstationId = Common.WORKSTATION(model.MachineCode, db);
            DateTime sDate = DateTime.Now;
            var itemInfo = await db.Queryable<TBL_BD_ITEM>().Where(p => p.CID == mo.CITEM_ID).FirstAsync();
            DateTime eDate = DateTime.Now;
            sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "CreatePcbPnlInfo：获取产品信息"));

            string pnlTypeStr = pnlType == 2 ? "Barcode_Outset" : "Barcode_Complement";
            //string msg = pnlType == 1 ? "外层打码" : "转码";
            TBL_SFC_PCB_PNL pnlInfo  = new TBL_SFC_PCB_PNL();
            pnlInfo.CID = YitIdHelper.NextId();
            pnlInfo.CUSER_CREATED = pnlTypeStr;
            sDate = DateTime.Now;
            pnlInfo.CSCAN_BARCODE = await GetCodeByRule("WMS_CSCAN_BARCODE");
            eDate = DateTime.Now;
            sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "CreatePcbPnlInfo：产生条码"));

            pnlInfo.CORDER_ID = mo.CID;
            pnlInfo.CORDER_NO = mo.CORDER_NO;
            pnlInfo.CITEM_ID = mo.CITEM_ID;
            pnlInfo.CITEM_NO = itemInfo.CITEM_NO;
            pnlInfo.CITEM_VERSION = itemInfo.CITEM_VERSION ;
            pnlInfo.MachineName = machineCode;
            pnlInfo.CWORK_STATION_ID = workstationId;
            pnlInfo.CPRINT_QTY = 1;
            pnlInfo.printType = pnlType;
            pnlInfo.CCLEAR_CODE = "";
            pnlInfo.MESAGE = msg;
            pnlInfo.CUST_CODE = string.IsNullOrEmpty(mo.CUST_CODE) ? "" : mo.CUST_CODE;

            pnlInfo.CDATETIME_CREATED = DateTime.Now;
            pnlInfo.CDATETIME_MODIFIED = DateTime.Now;
            pnlInfo.CWORK_DAY = Common.GetWorkDate(pnlInfo.CDATETIME_CREATED);
            pnlInfo.CSHIFT_NO = Common.GetShiftNo(pnlInfo.CDATETIME_CREATED);

            return pnlInfo;
        }

        private TBL_SFC_PCB_PNL_TRANSFER TansferBarcodeToOutSide(CHECK_BARCODE model, TBL_MO mo, TBL_SFC_PCB_PNL InCode,string printerCode, long workstationId, SqlSugarClient db,StringBuilder sb)
        {
            DateTime sDate =DateTime.Now;
            string sql = $"select count(cid) from vm_pcb_outside_pnl where corder_no='{mo.CORDER_NO}'";

            DataTable dt = db.Ado.GetDataTable(sql);
            DateTime eDate = DateTime.Now;
            sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "TansferBarcodeToOutSide 获取工单已打码数量"));

            int hasPrintCount = int.Parse(dt.Rows[0][0].ToString());
            if (hasPrintCount >= mo.CPLAN_QTY)
            {
               throw new Exception($"此工单({model.LotNo})打码数量已达到{ mo.CPLAN_QTY}块，不能继续打码，请切换工单！");
            }

            // 验证该码是否已转过码

            sDate = DateTime.Now;
            sql = $"select count(cid) from vm_pcb_outside_pnl where corder_no='{mo.CORDER_NO}' and CSCAN_BARCODE='{model.Barcode}'";

            dt = db.Ado.GetDataTable(sql);

            eDate = DateTime.Now;
            sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "TansferBarcodeToOutSide 判断当前条码是否已转码"));
            hasPrintCount = int.Parse(dt.Rows[0][0].ToString());

            if (hasPrintCount>0)
            {
                throw new Exception($"PNL码({model.Barcode})已转过码，不能重复转码！");
            }

            // 1.验证内外层是否属于同一产品型号

            //1.1取当前工单的产品型号
            sDate = DateTime.Now;
            var OutOrder = db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock)
                .Where(a => a.CID == mo.CITEM_ID)
                .Select(a => new { a.CITEM_NO,a.CITEM_VERSION,a.CID }).First();

            eDate = DateTime.Now;
            sb.AppendFormat("{0},", CalcutelateRunTime(sDate, eDate, "TansferBarcodeToOutSide 获取产品型号"));

            if (OutOrder == null)
            {
                throw new Exception($"当前LOT({model.LotNo})不存在，请核对");
            }
          
            // 验证内外层产品是否属于同一种产品型号
         
            var aa = InCode.CITEM_NO.Substring(0, 9);
            var bb = OutOrder.CITEM_NO.Substring(0, 9);
          
            if (aa != bb)
            {
                throw new Exception($"当前PNL码({model.Barcode})的产品型号为（{bb}）和当前工单({model.LotNo})产品型号({aa})不一致！");
            }

            TBL_SFC_PCB_PNL_TRANSFER pnlInfo = new TBL_SFC_PCB_PNL_TRANSFER
            {
                CCLEAR_CODE = "",
                CFROM_ITEM_ID = InCode.CITEM_ID,
                CFROM_ITEM_NO = InCode.CITEM_NO,
                CFROM_ITEM_VERSION = InCode.CITEM_VERSION,
                CFROM_ORDER_ID = InCode.CORDER_ID,
                CFROM_ORDER_NO = InCode.CORDER_NO,
                CIS_USED = "N",
                CITEM_ID = OutOrder.CID,
                CITEM_NO = OutOrder.CITEM_NO,
                CITEM_VERSION = OutOrder.CITEM_VERSION,
                CORDER_ID = mo.CID,
                CMACHINE_NAME = printerCode,
                CORDER_NO = mo.CORDER_NO,
                CPNL_ID = InCode.CID,
                CSCAN_BARCODE = InCode.CSCAN_BARCODE,
                CGRADE = "",
                CUSER_CREATED = "Transfer",
                CUSER_MODIFIED = "Transfer",
                CWORK_STATION_ID = workstationId,
                CUST_CODE = string.IsNullOrEmpty(mo.CUST_CODE) ? "" : mo.CUST_CODE,
                CID = YitIdHelper.NextId()
            };

            pnlInfo.CDATETIME_CREATED = DateTime.Now;
            pnlInfo.CDATETIME_MODIFIED = DateTime.Now;
            pnlInfo.CWORK_DAY = Common.GetWorkDate(pnlInfo.CDATETIME_CREATED);
            pnlInfo.CSHIFT_NO = Common.GetShiftNo(pnlInfo.CDATETIME_CREATED);

            return pnlInfo;
        }

        private void SendPnlCodeToPrinter(string outSideCode,string insideCode,string printerCode,string printerIp)
        {
            DRLCODE dRLCODE = new DRLCODE();
            dRLCODE.SBBH = printerCode;
            dRLCODE.SJC = DateTime.Now.ToString();
            dRLCODE.ZJBH = "";
            dRLCODE.JGM = new DRL_CODE { DrlCode = outSideCode, InCode = insideCode };

            var XFJGM_result = Common.UseXLService1(dRLCODE, printerIp);
            if (XFJGM_result.ErrMsg != "OK")
            {
                //rst.ErrCode = "1";
                //rst.ErrMsg = "NO";
                //rst.Result = $"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}";

                //return rst;
                Logger.LogInformation($"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}");

                throw new Exception($"调用钻机下发加工码接口错误！错误编码：{XFJGM_result.ErrCode},错误：{XFJGM_result.ErrMsg},{XFJGM_result.Result}");
            }
        }

        private void IFSLot()
        {
            //同步工单
            // var GenLot1 = DBProvider.MainDB.Ado.GetDataTable($@"EXEC SP_IFS_SYNC_FROM_ERP '工单'");
            //var GenLot = DBProvider.MainDB.Ado.GetDataTable($@"EXEC SP_IFS_SYNC_FROM_MES '工单'");
        }

        private void IFSLotMI()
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



        private XL_Result UseXLService1(DRLCODE LotXfItem, string IP)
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

        private void ResetPosition(DataTable dt, string layer,string machineCode,out int transferAngle)
        {
            string layerStr = "0123456789ABCDEF" ; 
            double pWidth = double.Parse(dt.Rows[0]["PanelWidth"].ToString());
            double pLength = double.Parse(dt.Rows[0]["PanelLength"].ToString());

            transferAngle = 0;
            
            int layerCount = layerStr.IndexOf(layer);

            // 取最长边
            if (pLength < pWidth)
            { 
                pLength = pWidth;
            }

            int halfLength = 0;

            if (machineCode == "LNDZ-PRE-DM-001")
            {
                // 英拓线
                // 如果是大板，不需要重新设置坐标，返回
                if (pLength > 620.5) return;

                halfLength = (int)pLength / 2 - 200;

				// 多层小尺寸板，需要动态设置X坐标
				if (layerCount >= 6)
				{
					dt.Rows[0]["CODE_X"] = halfLength + 8;// 8是微调位置
				}
			}
            else
            {
                // 捷惠线
                if (pLength > 620.5)
                {
                    // 大板x坐标：板宽-(原坐标位置+流铜5mm)
                    dt.Rows[0]["CODE_X"] = pWidth - int.Parse(dt.Rows[0]["CODE_X"].ToString()) - 5;
                    transferAngle = 3;// 左旋90°
                }
                else
                {
					
					if (layerCount >= 6)
					{
						// 小板(4层以上)x坐标：板长/2+200-8（微调）
						dt.Rows[0]["CODE_X"] = (int)(pLength/2) + 200 - 15;
					}
					else
					{
						// 小板(4层)x坐标：板长-(原坐标位置+流铜5mm)
						dt.Rows[0]["CODE_X"] = pLength - (int.Parse(dt.Rows[0]["CODE_X"].ToString()) + 5) ;
						
					}

					
				}

            }
          
           
        }

        private bool SendTreatment(string machineCode,string lotNo,int angle,out string sendMsg)
        {
			sendMsg = "";

			if (machineCode == "LNDZ-PRE-DM-001")
            {
                return true;
            }

			Logger.LogInformation($"工单：{lotNo},装向：{angle}");

			string apiUrl = "http://192.168.64.87:16688/api/EAP/EquipmentConnect/TrasnferAngle";

			//string apiUrl = "http://localhost:6683/api/EAP/EquipmentConnect/TrasnferAngle";
           

			dynamic sendData = new
            {
                  LotNo = lotNo,
                  Angle=angle
            };

            string postData = JsonConvert.SerializeObject(sendData);

			//CI.Server.Plugins.UD.JYDZ.Bll.ResponseMessage<string> result = HttpWebRequestHelper.Post<CI.Server.Plugins.UD.JYDZ.Bll.ResponseMessage<string>>(apiUrl, postData);

			//bool success = result.data.Success;

			Task<FunctionResult> t = PostApiDataAsync<FunctionResult>(apiUrl, sendData);//调用推送接口
            
            t.Wait();

            var rst1 = t.Result;

            bool success  = false;

			if (rst1 != null && rst1.Success == true)
			{
				//rst.Success = false;
				//rst.Content = "推送指派消息失败！";
				//return rst;
				success = true;
			}
            sendMsg = rst1.Content;
            return success ;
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
