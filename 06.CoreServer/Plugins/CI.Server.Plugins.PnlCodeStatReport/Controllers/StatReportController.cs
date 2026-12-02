using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.PCB.SPC;
using CI.Server.Plugins.PnlCodeStatReport.Bll;
using CI.Server.Plugins.SPC;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NPOI.POIFS.Crypt.Dsig;
using Polly.Caching;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PnlCodeStatReport.Controllers
{
    [Route("api/PnlCode/[controller]/[action]")]

    [ApiExplorerSettings(GroupName = "PnlCodeStatReport")]
    public class StatReportController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public StatReportController(IUnitOfWork unitOfWork,
          IHttpContextAccessor httpContext,
          IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            //PluginCode = PluginConsts.PluginCode;

        }


        /// <summary>
        /// 查询打码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SearchPrintCodeList(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.MainDB)
                {
                    StatReport stat = new StatReport(db);
                    rst = await stat.SearchPrintCodeList(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 查询转码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SearchTransferCodeList(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CodeType = "03";
                using (var db = DBProvider.MainDB)
                {
                    StatReport stat = new StatReport(db);
                    rst = await stat.SearchTransferCodeList(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 打码机打码统计
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> StatPrintCodeByPrinter(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StatReport stat = new StatReport(db);
                    rst.Datas = await stat.StatPrintCodeByPrinter(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 工单打码统计
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> StatPrintCodeByLot(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StatReport stat = new StatReport(db);
                    rst.Datas = await stat.StatPrintCodeByLot(dto);
                    rst.TotalRows = dto.TotalRowCount;
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 查看pnl信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="printType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPnlCodeDetail(long id, int printType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StatReport stat = new StatReport(db);
                    rst.Datas = await stat.GetPnlCodeDetail(id, printType);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 查看工单的打码记录
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="codeType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPrintCodeListByLot(string orderNo, string codeType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StatReport stat = new StatReport(db);
                    rst.Datas = await stat.GetPrintCodeListByLot(orderNo, codeType);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 查询读码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SearchReadCodeList(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.ShowBar = true;
                using (var db = DBProvider.MainDB)
                {
                    ReadCodeStatReport stat = new ReadCodeStatReport(db);
                    rst = await stat.SearchReadCodeList(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 查询读码器的读码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetReadCodeListByReader(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.ShowBar = false;
                using (var db = DBProvider.MainDB)
                {
                    ReadCodeStatReport stat = new ReadCodeStatReport(db);
                    rst.Datas = await stat.GetReadCodeList(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 统计读码器读码率
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> StatReaderReadRate(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.MainDB)
                {
                    ReadCodeStatReport stat = new ReadCodeStatReport(db);
                    rst.Datas = await stat.StatReaderReadRate(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// pnl码读码追溯
        /// </summary>
        /// <param name="pnlCodeOrLotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> PnlCodeTraceBack(string pnlCodeOrLotNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.MainDB)
                {
                    ReadCodeStatReport stat = new ReadCodeStatReport(db);
                    rst.Datas = await stat.PnlCodeTraceBack(pnlCodeOrLotNo);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 取工单在某个读码器上的读码记录
        /// </summary>
        /// <param name="lotNo"></param>
        /// <param name="readerNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPnlListByLotNoInReader(string lotNo, string readerNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.MainDB)
                {
                    ReadCodeStatReport stat = new ReadCodeStatReport(db);
                    rst.Datas = await stat.GetPnlListByLotNoInReader(lotNo, readerNo);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 修改打码记录和读码记录生成一个转码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdatePanelCodeRecords(ProductionScanRecord dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                await DBProvider.MainDB.Ado.BeginTranAsync();
                try
                {
                    var modata = await DBProvider.MainDB.Queryable<TBL_MO>()
                        .Where(x => x.CORDER_NO == dto.CORDER_NO)
                        .Select(x => new
                        {
                            x.CID,
                            x.CITEM_ID,
                        })
                        .FirstAsync();
                    #region 修改打码记录

                    //获取设备型号
                    //var machineInfo = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>()
                    //     .Where(x => x.CSCAN_BARCODE == dto.CSCAN_BARCODE)
                    //     .Select(x => new { CMACHINE_NAME = x.MachineName }).FirstAsync();
                    //if (machineInfo == null)
                    //{
                    //    throw new Exception("当前pnl码的打码记录不存在");
                    //}
                    //string cmachineName = machineInfo.CMACHINE_NAME;
                    ////根据设备型号查找设备名
                    //var CdeviceName = await DBProvider.MainDB.Queryable<TBL_EAP_DEVICE_PRINTER>()
                    //    .Where(x => x.CDEVICE_NO == cmachineName).Select(x => x.CDEVICE_NAME)
                    //    .FirstAsync();
                    //if (string.IsNullOrEmpty(CdeviceName) || !CdeviceName.Contains("内层打码机"))
                    //{
                    //    throw new Exception("当前设备不是内层打码机");
                    //}
                    // 3. 修改内层前处理打码记录
                    await UpdateInnerMarkingRecord(dto, modata.CITEM_ID, modata.CID);

                    #endregion

                    #region 修改读码记录

                    string cmachineNo = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL_LOG>()
                    .Where(x => x.CCONTENT == dto.CSCAN_BARCODE)
                    .Select(x => x.CMACHINE_NO)
                    .FirstAsync();

                    if (cmachineNo == null)
                    {
                        rst.Content = "当前pnl码的读码记录不存在";
                    }
                    var cdeviceName = await DBProvider.MainDB.Queryable<TBL_EAP_CODE_READER>()
                        .Where(x => x.CREADER_NO == cmachineNo).Select(x => x.CREADER_NAME)
                        .FirstAsync();
                    if (!string.IsNullOrEmpty(cdeviceName) || cdeviceName == "内层前处理A线-下板位" || cdeviceName == "内层前处理B线-下板位")
                    {
                        await UpdateReadingRecord(dto, cmachineNo, modata.CITEM_ID);
                    }
                    rst.Content = "当前读码设备不是内层前处理线";
                    await DBProvider.MainDB.Ado.CommitTranAsync();

                    #endregion

                    //#region 生成转码记录
                    //// 4. 生成转码记录
                    //await CreateTranscodeRecord(dto, modata.CID);
                    //await DBProvider.MainDB.Ado.CommitTranAsync();
                    //#endregion
                    rst.Success = true;
                    rst.Content = "打码记录生成完成，读码记录已修改";
                }
                catch (Exception ex)
                {
                    await DBProvider.MainDB.Ado.RollbackTranAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 修改内层前处理打码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cdeviceName"></param>
        /// <param name="itemid"></param>
        /// <returns></returns>
        private async Task UpdateInnerMarkingRecord(ProductionScanRecord dto,long itemid,long CID)
        {
            try
            {

                //var affectedRows = await DBProvider.MainDB.Updateable<TBL_SFC_PCB_PNL>()
                //    .SetColumns(x => x.CORDER_NO == dto.CORDER_NO)
                //    .SetColumns(x => x.CITEM_NO == dto.CITEM_NO)
                //    .SetColumns(x => x.CITEM_VERSION == dto.CITEM_VERSION)
                //    .SetColumns(x => x.CUST_CODE == dto.CUST_CODE)
                //    .SetColumns(x=>x.CITEM_ID==itemid)

                //    .Where(x => x.CSCAN_BARCODE == dto.CSCAN_BARCODE)
                //    .ExecuteCommandAsync();
                //if (affectedRows == 0)
                //{
                    var CWORK_STATION_ID=await DBProvider.MainDB.Queryable<TBL_EAP_DEVICE_PRINTER>().Where(x => x.CDEVICE_NO == dto.CMACHINE_NAME)
                        .Select(x => x.CID).FirstAsync();
                    var creatday = DateTime.Now;
                    //生成打码记录
                    var data = new TBL_SFC_PCB_PNL
                    {
                        CORDER_NO = dto.CORDER_NO,
                        CITEM_NO = dto.CITEM_NO.ToUpper(),
                        CITEM_VERSION = dto.CITEM_VERSION.ToUpper(),
                        CUST_CODE = dto.CUST_CODE,
                        CITEM_ID = itemid,
                        CSCAN_BARCODE = dto.CSCAN_BARCODE,
                        CWORK_DAY = Convert.ToDateTime(creatday.ToString("yyyy-MM-dd")),
                        CVERIFY_TIME =null ,
                        CIS_USED = "N",
                        CSHIFT_NO = (creatday.TimeOfDay >= new TimeSpan(8, 0, 0) && creatday.TimeOfDay < new TimeSpan(20, 0, 0)) ? "A" : "B",
                        CPRINT_QTY = 1,
                        CORDER_ID = CID,
                        CWORK_STATION_ID = CWORK_STATION_ID,
                        MachineName = dto.CMACHINE_NAME,
                        MESAGE = "\\",
                        CUSER_CREATED = "BarCode_Inside",
                        printType = 3,
                        CIS_VERIFY = "N",
                    };
                  var t=  await DBProvider.MainDB.Insertable<TBL_SFC_PCB_PNL>(data).ExecuteCommandAsync();
                if (t <= 0)
                {
                    throw new Exception("生成打码记录失败");
                }
                //}
            }
            catch (Exception ex)
            {
                // 重新抛出异常，让事务回滚
                throw new Exception($"更新内层前处理打码记录失败: {ex.Message}", ex);
            }

        }

        /// <summary>
        /// 修改读码记录
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cmachineNo"></param>
        /// <param name="itemid"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task UpdateReadingRecord(ProductionScanRecord dto, string cmachineNo,long itemid)
        {
            try
            {
                var affectedRows = await DBProvider.MainDB.Updateable<TBL_SFC_PCB_PNL_LOG>()
                    .SetColumns(x => x.CORDER_NO == dto.CORDER_NO)
                    .SetColumns(x => x.CITEM_NO == dto.CITEM_NO)
                    .SetColumns(x => x.CITEM_VERSION == dto.CITEM_VERSION)
                    .SetColumns(x => x.CUST_CODE == dto.CUST_CODE)
                    .SetColumns(x=> x.CITEM_ID == itemid)
                    .Where(x => x.CCONTENT == dto.CSCAN_BARCODE && x.CMACHINE_NO == cmachineNo)
                    .ExecuteCommandAsync();
                if (affectedRows == 0)
                {
                    throw new Exception("更新读码记录失败，未找到对应的记录");
                }
            }

            catch (Exception ex)
            {
                throw new Exception($"更新读码记录失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 创建转码记录
        /// </summary>
        //private async Task CreateTranscodeRecord(ProductionScanRecord dto,long orederid)
        //{
        //    try
        //    {
        //        // 1. 检查记录是否存在
        //        var existingRecord = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>()
        //            .InnerJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
        //            .Where((a, b) => a.CSCAN_BARCODE == dto.CSCAN_BARCODE)
        //            .FirstAsync();



        //        if (existingRecord == null)
        //        {
        //            throw new Exception("该PNL码不存在，无法创建转码记录");
        //        }

        //        var data = new TBL_SFC_PCB_PNL_TRANSFER
        //        {

        //            CORDER_ID = existingRecord.CORDER_ID,
        //            CORDER_NO = dto.CORDER_NO,
        //            CSCAN_BARCODE = existingRecord.CSCAN_BARCODE,
        //            CIS_USED = existingRecord.CIS_USED,
        //            CITEM_NO = dto.CITEM_NO,
        //            CITEM_ID = existingRecord.CITEM_ID,
        //            CWORK_STATION_ID = existingRecord.CWORK_STATION_ID,
        //            CMACHINE_NAME = dto.CMACHINE_NAME,
        //            CITEM_VERSION = dto.CITEM_VERSION,
        //            CCLEAR_CODE = existingRecord.CCLEAR_CODE,
        //            CFROM_ORDER_ID = orederid,
        //            CFROM_ORDER_NO = existingRecord.CORDER_NO,
        //            CFROM_ITEM_ID = existingRecord.CITEM_ID,
        //            CFROM_ITEM_NO = dto.CITEM_NO,
        //            CFROM_ITEM_VERSION = existingRecord.CITEM_VERSION,
        //            CPNL_ID = existingRecord.CID,
        //            CIS_VERIFY = existingRecord.CIS_VERIFY,
        //            CVERIFY_TIME = null,
        //            CWORK_DAY = existingRecord.CWORK_DAY,
        //            CSHIFT_NO = existingRecord.CSHIFT_NO,
        //            CUST_CODE = dto.CUST_CODE
        //        };
        //        int d = await DBProvider.MainDB.Insertable<TBL_SFC_PCB_PNL_TRANSFER>(data).ExecuteCommandAsync();
        //        if (d == 0)
        //        {
        //            throw new Exception("添加失败");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"创建转码记录失败: {ex.Message}", ex);
        //    }
        //}
    }
}
