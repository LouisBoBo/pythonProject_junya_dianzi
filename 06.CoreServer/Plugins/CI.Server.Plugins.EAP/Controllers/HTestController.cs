using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.EAP
{
    /// <summary>
    /// 电测试数据接口
    /// </summary>
    [Route("api/eap/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EAP")]
    public class HTestController : BaseRepository<TBL_SYS_USER>
    {
        public HTestController(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory) : base(unitOfWork, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 电测试机数据采集
        /// </summary>
        /// <param name="HtestData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveData(EapHTest HtestData)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                int result = 0;
                if (string.IsNullOrEmpty(HtestData.MachineCode))
                {
                    rst.Success = false;
                    rst.Content = "设备编码不能为空!";
                    return rst;
                }
                if (!int.TryParse(HtestData.PassQty, out int passQty))
                {
                    rst.Content = "数据插入失败：[PassQty]数据格式不对，只能传整数";
                    rst.Success = false;
                    return rst;
                }
                int.TryParse(HtestData.PoorFourthLineQty, out int poorFourthLineQty);
                int.TryParse(HtestData.TestQty, out int testQty);
                int.TryParse(HtestData.OpenQty, out int openQty);
                int.TryParse(HtestData.ShortQty, out int shortQty);
                int.TryParse(HtestData.OpenShortQty, out int openShortQty);
                int.TryParse(HtestData.MiciroOpenQty, out int miciroOpenQty);
                int.TryParse(HtestData.MiciroShortQty, out int miciroShortQty);
                string yieltRate = "";
                if (!string.IsNullOrEmpty(HtestData.YieldRate))
                {
                    yieltRate = HtestData.YieldRate;
                }
                if (string.IsNullOrEmpty(yieltRate))
                {
                    yieltRate = HtestData.YieldRete;
                }
                TBL_EAP_HTEST ht = new TBL_EAP_HTEST
                {
                    CID = YitIdHelper.NextId(),
                    CMACHINE_CODE = HtestData.MachineCode,
                    CORDER_NO = HtestData.OrderNo,
                    CITEM_NO = HtestData.ItemNo,
                    CBARCODE = HtestData.BarCode,
                    CTEST_MODEL = HtestData.TestModel,
                    CTEST_QTY = testQty,
                    COPEN_QTY = openQty,
                    CSHORT_QTY = shortQty,
                    COPEN_SHORT_QTY = openShortQty,
                    CMICIRO_OPEN_QTY = miciroOpenQty,
                    CMICRO_SHORT_QTY = miciroShortQty,
                    CPOOR_FOURTH_LINE_QTY = poorFourthLineQty,
                    CPASS_QTY = passQty,
                    CYIELD_RETE = yieltRate,
                    CTEST_VOLT = HtestData.TestVolt,
                    CINSULATION_RESIST = HtestData.InsulationResist,
                    CCONDUCTION_RESIST = HtestData.ConductionResist,
                    CSTART_TIME = HtestData.StartTime,
                    CEND_TIME = HtestData.EndTime,
                    CRESULT = HtestData.Result,
                    CDATETIME_CREATED = DateTime.Now
                };
                result += db.Insertable(ht).ExecuteCommand();

                if (HtestData.Detailed != null && HtestData.Detailed.Count > 0)
                {
                    List<TBL_EAP_HTEST_DATA> DetaileList = new List<TBL_EAP_HTEST_DATA>();

                    foreach (var to in HtestData.Detailed)
                    {
                        DetaileList.Add(new TBL_EAP_HTEST_DATA
                        {
                            CID = YitIdHelper.NextId(),
                            CMACHINE_CODE = ht.CMACHINE_CODE,
                            CHID = ht.CID,
                            CCOORDINATE = to.Coordinate,
                            CTARGET = to.Target,
                            CVALUE = to.Value,
                            CRESULT = to.Result,
                            CUNIT = to.Unit
                        });
                    }

                    result += db.Insertable(DetaileList).ExecuteCommand();
                }

                if (result == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据插入失败";
                    return rst;
                }
                rst.Content = "数据插入成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "服务器内部错误：" + ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取电测数据接口
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetResultData(string condition, DateTime? sDate, DateTime? eDate, int pageIndex = 1, int pageSize = 20)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> total = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_HTEST>()
                .WhereIF(!string.IsNullOrEmpty(condition), a =>
                    SqlFunc.IsNull(a.CMACHINE_CODE, "").Contains(condition) ||
                    SqlFunc.IsNull(a.CITEM_NO, "").Contains(condition) ||
                    SqlFunc.IsNull(a.CORDER_NO, "").Contains(condition) ||
                    SqlFunc.IsNull(a.CBARCODE, "").Contains(condition))
                .WhereIF(sDate.HasValue, a => a.CSTART_TIME >= sDate)
                .WhereIF(eDate.HasValue, a => a.CSTART_TIME < eDate!.Value.AddDays(1))
                .OrderBy(a => a.CSTART_TIME, OrderByType.Desc)
                .ToPageListAsync(pageIndex, pageSize, total);
                rst.Datas = datas;
                rst.TotalRows = total;
            }
            catch (Exception ex)
            {
                rst.Content = ex.Message;
                rst.Success = false;
            }
            return rst;
        }

        /// <summary>
        /// 获取电测明细数据接口
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetResultLogData(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_HTEST_DATA>().Where(a => a.CHID == cid).ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Content = ex.Message;
                rst.Success = false;
            }
            return rst;
        }
    }
}