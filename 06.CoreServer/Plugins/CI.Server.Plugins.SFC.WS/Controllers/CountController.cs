using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using NPOI.SS.Formula.Functions;
//using Spire.Xls;
using SqlSugar;
using System.Diagnostics;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class CountController : BaseRepository<TBL_SFC_WS_LOG>
    {
        public CountController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 工序下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string user = CurrentUserName;
                if (user.ToLower() == "lj" || user.ToLower() == "xxc")
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CIS_COUNT == "Y")
                    .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition))
                     .OrderBy(a => a.CPROCESS_NO, OrderByType.Asc)
                    .Select(a => new
                    {
                        a.CPROCESS_NO,
                        CPROCESS_NAME = a.CPROCESS_NO + "-" + a.CPROCESS_NAME
                    }).ToListAsync();
                    rst.Datas = datas;
                }
                else
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS, VW_PROCESS_USER>((a, b) => new object[] {
                        JoinType.Inner, a.CID==b.CPROCESS_ID })
                        .Where((a, b) => b.CUSER_NAME == user && a.CIS_COUNT == "Y")
                    .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition))
                     .OrderBy((a, b) => a.CPROCESS_NO, OrderByType.Asc)
                    .Select((a, b) => new
                    {
                        a.CPROCESS_NO,
                        CPROCESS_NAME = a.CPROCESS_NO + "-" + a.CPROCESS_NAME
                    }).ToListAsync();
                    rst.Datas = datas;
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
        /// 生产过数：获取WIP在制数据
        /// </summary>
        /// <param name="processNo"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWipDatas(string processNo, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<VW_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] {
                        JoinType.Inner,  a.CPROCESS_NO==b.CPROCESS_NO})
                .With(SqlWith.NoLock)
                .Where((a, b) => a.CWIP_PCS > 0)
               .WhereIF(processNo != "", (a, b) => a.CPROCESS_NO == processNo)
                .WhereIF(condition != "", (a, b) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition))
                 .OrderBy((a, b) => a.CWO_DATE, OrderByType.Desc)
                .Select((a, b) => new
                {
                    a.CORDER_NO,
                    a.CITEM_NO,
                    a.CPROCESS_NO,
                    a.CUNIT,
                    a.CWIP_PNL,
                    a.CWIP_PCS,
                    a.CWO_DATE,
                    b.CPROCESS_NAME,
                    a.CROUTE_ID,
                    a.CERP_ORDER_ID,
                    a.CROUTE_SEQ,
                    CPROCESS_ID = b.CID,
                    a.CZCPCS,
                    a.CZCPNL,
                    a.CNEXT_PROCESS_NO,
                    a.CNEXT_PROCESS_NAME
                })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 生产过数撤回查询
        /// </summary>
        /// <param name="processNo"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWithdrawDatas(string processNo, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<VW_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] {
                        JoinType.Inner,  a.CPROCESS_NO==b.CPROCESS_NO})
                .With(SqlWith.NoLock)
                .Where((a, b) => a.CWIP_PCS > 0 && a.CZCPCS > 0)
               .WhereIF(processNo != "", (a, b) => a.CPROCESS_NO == processNo)
                .WhereIF(condition != "", (a, b) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition))
                 .OrderBy((a, b) => a.CWO_DATE, OrderByType.Desc)
                .Select((a, b) => new
                {
                    a.CORDER_NO,
                    a.CITEM_NO,
                    a.CPROCESS_NO,
                    a.CUNIT,
                    a.CWIP_PNL,
                    a.CWIP_PCS,
                    a.CWO_DATE,
                    b.CPROCESS_NAME,
                    a.CROUTE_ID,
                    a.CERP_ORDER_ID,
                    a.CROUTE_SEQ,
                    CPROCESS_ID = b.CID,
                    a.CZCPCS,
                    a.CZCPNL,
                    a.CNEXT_PROCESS_NAME
                })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 扫描工单获取数据
        /// </summary>
        /// <param name="processNo"></param>
        /// <param name="orderNo"></param>
        /// <param name="isFinish">接收N、完工Y</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMoInfo(string processNo, string orderNo, string isFinish)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                orderNo = orderNo.Trim();
                TBL_BD_PROCESS bdProcess = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CPROCESS_NO == processNo).FirstAsync();
                if (bdProcess == null)
                {
                    rst.Success = false;
                    rst.Content = $"工艺{processNo}在系统不存在";
                    return rst;
                }
                VW_SFC_WIP datas = await DBProvider.MainDB.Queryable<VW_SFC_WIP>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == orderNo && a.CWIP_PNL > 0)
                    .Select(a => new VW_SFC_WIP
                    {
                        CORDER_NO = a.CORDER_NO,
                        CSCAN_BARCODE = a.CORDER_NO,
                        CITEM_NO = a.CITEM_NO,
                        CPROCESS_NO = a.CPROCESS_NO,
                        CUNIT = a.CUNIT,
                        CWIP_PNL = a.CWIP_PNL,
                        CWIP_PCS = a.CWIP_PCS,
                        CPNL_PCS = a.CPNL_PCS,
                        CSET_PCS = a.CSET_PCS,
                        CROUTE_ID = a.CROUTE_ID,
                        CORDER_ID = 0
                    }).FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单不在此工艺，请核实：{orderNo}";
                    return rst;
                }
                datas.CPROCESS_ID = bdProcess.CID;
                datas.CPROCESS_NO = bdProcess.CPROCESS_NO;
                datas.CPROCESS_NAME = bdProcess.CPROCESS_NAME;
                TBL_MO mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                .With(SqlWith.NoLock)
                .Where(a => a.CORDER_NO == orderNo).FirstAsync();
                if (mo == null)
                {
                    var p1 = new SugarParameter("@orderNo", orderNo);
                    var msg = new SugarParameter("@msg", null, true);//设置为output
                    var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                    if (!string.IsNullOrEmpty(msg.Value.ToString()))
                    {
                        rst.Success = false;
                        rst.Content = $"工单{orderNo}还未同步到MES系统";
                        return rst;
                    }
                    mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == orderNo).FirstAsync();
                }
                datas.CORDER_ID = mo.CID;
                datas.CITEM_ID = mo.CITEM_ID;
                var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .With(SqlWith.NoLock)
                .Where(a => a.CID == mo.CITEM_ID)
                .Select(a => new
                {
                    a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_SPEC
                }).FirstAsync();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}对应的产品还未同步到MES系统";
                    return rst;
                }
                datas.CITEM_NO = item.CITEM_NO;
                datas.CITEM_NAME = item.CITEM_NAME;
                datas.CITEM_SPEC = item.CITEM_SPEC;
                //需要过数，验证过数逻辑
                ProductionCount route = new ProductionCount();
                TBL_SFC_WS_LOG model = new TBL_SFC_WS_LOG();
                model.CSCAN_BARCODE = orderNo;
                model.CPROCESS_NO = processNo;
                model.CIS_FINISH = isFinish;
                model.CPROCESS_ID = datas.CPROCESS_ID;
                model.CPROCESS_NAME = datas.CPROCESS_NAME;
                string checkMsg = route.RouteOrderCheck(model, DBProvider.MainDB);
                if (checkMsg != "")
                {
                    //验证不通过
                    rst.Success = false;
                    rst.Content = $"验证失败:{checkMsg}";
                    return rst;
                }
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 过数提交
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddCount(List<TBL_SFC_WS_LOG> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "过数失败，数据为空";
                    return rst;
                }
                foreach (var item in list)
                {
                    item.CUSER_CREATED = CurrentUserName;
                    //验证过数逻辑
                    TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                    log.CDATETIME_CREATED= DateTime.Now;
                    log.CUSER_CREATED= CurrentUserName;
                    log.CPROCESS_ID = item.CPROCESS_ID;
                    log.CPNL_QTY = item.CWIP_PNL;
                    log.CPCS_QTY = item.CWIP_PCS;
                    log.CORDER_ID = item.CORDER_ID;
                    log.CORDER_NO = item.CSCAN_BARCODE;
                    log.CITEM_ID = item.CITEM_ID;
                    log.CITEM_NO = item.CITEM_NO;
                    log.CITEM_NAME = item.CITEM_NAME;
                    log.CITEM_SPEC = item.CITEM_SPEC;
                    log.CCOUNT_TYPE = item.CIS_FINISH == "Y" ? "转出" : "接收";
                    log.CMES_STATUS = 0;
                    log.CERP_STATUS = 0;
                    item.CWIP_PCS = item.CWIP_PCS;
                    item.CWIP_PNL = item.CWIP_PNL;

                    ProductionCount route = new ProductionCount();
                    string checkMsg = route.CheckCount(item, DBProvider.MainDB);
                    if (checkMsg == "")
                    {
                        //验证通过，保存MES过数
                        checkMsg = route.SaveMes(item, DBProvider.MainDB);
                        if (checkMsg == "")
                        {
                            //验证通过，调ERP接口过数
                            string erpCount = "OK";

                            if (erpCount.ToUpper() != "OK")
                            {
                                //ERP过数失败
                                log.CMES_STATUS = 1;
                                log.CERP_STATUS = 0;
                                log.CREMARK = $"MES过数成功，ERP过数失败:{checkMsg}";
                                rst.Success = false;
                                rst.Content = log.CREMARK;
                                return rst;
                            }
                        }
                        else
                        {
                            //MES过数失败
                            log.CREMARK = $"MES过数失败:{checkMsg}";
                            rst.Success = false;
                            rst.Content = log.CREMARK;
                            return rst;
                        }
                    }
                    else
                    {
                        //验证不通过
                        log.CREMARK = $"过数验证失败:{checkMsg}";
                        rst.Success = false;
                        rst.Content = log.CREMARK;
                        return rst;
                    }
                    log.CMES_STATUS = 1;
                    log.CERP_STATUS = 1;
                    log.CREMARK = "OK";
                    DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(log).ExecuteCommand();
                }
                rst.Success = true;
                rst.Content = $"过数成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 扫描工单过数
        /// </summary>
        /// <param name="processNo"></param>
        /// <param name="orderNo"></param>
        /// <param name="isFinish">接收N、完工Y</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> SacnMoCount(string processNo, string orderNo, string isFinish)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                orderNo = orderNo.Trim();
                TBL_BD_PROCESS bdProcess = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CPROCESS_NO == processNo).FirstAsync();
                if (bdProcess == null)
                {
                    rst.Success = false;
                    rst.Content = $"工艺{processNo}在系统不存在";
                    return rst;
                }
                VW_SFC_WIP datas = await DBProvider.MainDB.Queryable<VW_SFC_WIP>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == orderNo && a.CWIP_PCS > 0)
                    .Select(a => new VW_SFC_WIP
                    {
                        CORDER_NO = a.CORDER_NO,
                        CSCAN_BARCODE = a.CORDER_NO,
                        CITEM_NO = a.CITEM_NO,
                        CPROCESS_NO = a.CPROCESS_NO,
                        CUNIT = a.CUNIT,
                        CWIP_PNL = a.CWIP_PNL,
                        CWIP_PCS = a.CWIP_PCS,
                        CPNL_PCS = a.CPNL_PCS,
                        CSET_PCS = a.CSET_PCS,
                        CZCPCS = a.CZCPCS,
                        CZCPNL = a.CZCPNL,
                        CERP_ORDER_ID = a.CERP_ORDER_ID,
                        CROUTE_ID = a.CROUTE_ID,
                        CMO_ID = a.CMO_ID,
                        CPARENT_ID = a.CPARENT_ID,
                        CORDER_ID = 0,
                        CNEXT_PROCESS_NO = a.CNEXT_PROCESS_NO
                    }).FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单不在此工艺，请核实：{orderNo}";
                    return rst;
                }
                if (isFinish == "N" && datas.CNEXT_PROCESS_NO != processNo)
                {
                    rst.Success = false;
                    rst.Content = $"此工单已接收：{orderNo}";
                    return rst;
                }
                datas.CWO_DATE = DateTime.Now;
                datas.CPROCESS_ID = bdProcess.CID;
                datas.CPROCESS_NO = bdProcess.CPROCESS_NO;
                datas.CPROCESS_NAME = bdProcess.CPROCESS_NAME;
                TBL_MO mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                .With(SqlWith.NoLock)
                .Where(a => a.CORDER_NO == orderNo).FirstAsync();
                if (mo == null)
                {
                    var p1 = new SugarParameter("@orderNo", orderNo);
                    var msg = new SugarParameter("@msg", null, true);//设置为output
                    var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                    if (!string.IsNullOrEmpty(msg.Value.ToString()))
                    {
                        rst.Success = false;
                        rst.Content = $"工单{orderNo}还未同步到MES系统";
                        return rst;
                    }
                    mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == orderNo).FirstAsync();
                }
                if (string.IsNullOrEmpty(mo.CORDER_NO))
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}还未同步到MES系统";
                    return rst;
                }
                datas.CORDER_ID = mo.CID;
                datas.CITEM_ID = mo.CITEM_ID;
                var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .With(SqlWith.NoLock)
                .Where(a => a.CID == mo.CITEM_ID)
                .Select(a => new
                {
                    a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_SPEC
                }).FirstAsync();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}对应的产品还未同步到MES系统";
                    return rst;
                }
                datas.CITEM_NO = item.CITEM_NO;
                datas.CITEM_NAME = item.CITEM_NAME;
                datas.CITEM_SPEC = item.CITEM_SPEC;
                //需要过数，验证过数逻辑
                ProductionCount route = new ProductionCount();
                TBL_SFC_WS_LOG model = new TBL_SFC_WS_LOG();
                model.CSCAN_BARCODE = orderNo;
                model.CPROCESS_NO = processNo;
                model.CIS_FINISH = isFinish;
                model.CPROCESS_ID = datas.CPROCESS_ID;
                model.CPROCESS_NAME = datas.CPROCESS_NAME;
                model.CORDER_ID = datas.CORDER_ID;
                model.CITEM_ID = datas.CITEM_ID;
                model.CWIP_PNL = datas.CWIP_PNL;
                model.CWIP_PCS = datas.CWIP_PCS;
                model.CUSER_CREATED = CurrentUserName;
                model.CITEM_NO = datas.CITEM_NO;
                model.CITEM_NAME = datas.CITEM_NAME;
                model.CITEM_SPEC = datas.CITEM_SPEC;
                model.CDATETIME_CREATED = DateTime.Now;

                TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                log.CDATETIME_CREATED = DateTime.Now;
                log.CUSER_CREATED = CurrentUserName;
                log.CPROCESS_ID = datas.CPROCESS_ID;
                log.CPNL_QTY = datas.CWIP_PNL;
                log.CPCS_QTY = datas.CWIP_PCS;
                log.CORDER_ID = datas.CORDER_ID;
                log.CORDER_NO = datas.CORDER_NO;
                log.CITEM_ID = datas.CITEM_ID;
                log.CITEM_NO = datas.CITEM_NO;
                log.CITEM_NAME = datas.CITEM_NAME;
                log.CITEM_SPEC = datas.CITEM_SPEC;
                if (isFinish == "Y")
                {
                    log.CCOUNT_TYPE = "转出";
                    datas.CCOUNT_TYPE = "转出";
                    if (datas.CZCPNL > 0 || datas.CZCPCS > 0)
                    {
                        rst.Success = false;
                        rst.Content = $"工单{orderNo}已经转出，不能重复转出";
                        return rst;
                    }
                }
                else if (isFinish == "N")
                {
                    log.CCOUNT_TYPE = "接收";
                    datas.CCOUNT_TYPE = "接收";
                }
                log.CMES_STATUS = 1;
                log.CERP_STATUS = 1;
                log.CREMARK = "OK";
                rst.Success = true;
                string checkMsg = route.CheckCount(model, DBProvider.MainDB);
                if (checkMsg == "")
                {
                    try
                    {
                        await DBProvider.MainDB.BeginTranAsync();
                        //验证通过，保存MES过数
                        checkMsg = route.SaveMes(model, DBProvider.MainDB);
                        if (checkMsg == "")
                        {
                            //MES验证通过，调ERP接口过数
                            string erpMsg = route.SaveErp(model, datas.CERP_ORDER_ID, datas.CROUTE_ID, datas.CMO_ID, datas.CPARENT_ID);
                            if (erpMsg != "")
                            {
                                //ERP过数失败
                                log.CMES_STATUS = 1;
                                log.CERP_STATUS = 0;
                                log.CWO_ID = datas.CERP_ORDER_ID;
                                log.CROUTE_ID = datas.CROUTE_ID;
                                log.CREMARK = $"MES过数成功，ERP过数失败:{erpMsg}";
                                rst.Success = false;
                                rst.Content = log.CREMARK;
                                await DBProvider.MainDB.RollbackTranAsync();
                            }
                        }
                        else
                        {
                            //MES过数失败
                            log.CMES_STATUS = 0;
                            log.CERP_STATUS = 0;
                            log.CREMARK = $"MES过数失败:{checkMsg}";
                            rst.Success = false;
                            rst.Content = log.CREMARK;
                            await DBProvider.MainDB.RollbackTranAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        log.CMES_STATUS = 0;
                        log.CERP_STATUS = 0;
                        rst.Success = false;
                        rst.Content = ex.Message;
                        await DBProvider.MainDB.RollbackTranAsync();
                    }
                    if (rst.Success)
                    {
                        log.CWO_ID = datas.CERP_ORDER_ID;
                        log.CROUTE_ID = datas.CROUTE_ID;
                        await DBProvider.MainDB.CommitTranAsync();
                    }
                }
                else
                {
                    //验证不通过
                    log.CMES_STATUS = 0;
                    log.CERP_STATUS = 0;
                    log.CREMARK = $"过数验证失败:{checkMsg}";
                    rst.Success = false;
                    rst.Content = log.CREMARK;
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(log).ExecuteCommand();
                datas.CREMARK = log.CREMARK;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// FQC工序：部分转出
        /// </summary>
        /// <param name="processNo"></param>
        /// <param name="orderNo"></param>
        /// <param name="qty"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> QtyCount(string processNo, string orderNo, int qty)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                orderNo = orderNo.Trim();
                TBL_BD_PROCESS bdProcess = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CPROCESS_NO == processNo).FirstAsync();
                if (bdProcess == null)
                {
                    rst.Success = false;
                    rst.Content = $"工艺{processNo}在系统不存在";
                    return rst;
                }
                VW_SFC_WIP datas = await DBProvider.MainDB.Queryable<VW_SFC_WIP>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == orderNo && a.CWIP_PCS > 0)
                    .Select(a => new VW_SFC_WIP
                    {
                        CORDER_NO = a.CORDER_NO,
                        CSCAN_BARCODE = a.CORDER_NO,
                        CITEM_NO = a.CITEM_NO,
                        CPROCESS_NO = a.CPROCESS_NO,
                        CUNIT = a.CUNIT,
                        CWIP_PNL = a.CWIP_PNL,
                        CWIP_PCS = a.CWIP_PCS,
                        CPNL_PCS = a.CPNL_PCS,
                        CSET_PCS = a.CSET_PCS,
                        CZCPCS = a.CZCPCS,
                        CZCPNL = a.CZCPNL,
                        CERP_ORDER_ID = a.CERP_ORDER_ID,
                        CROUTE_ID = a.CROUTE_ID,
                        CMO_ID = a.CMO_ID,
                        CPARENT_ID = a.CPARENT_ID,
                        CORDER_ID = 0,
                        CNEXT_PROCESS_NO = a.CNEXT_PROCESS_NO
                    }).FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单不在此工艺，请核实：{orderNo}";
                    return rst;
                }
                if (qty > datas.CWIP_PCS)
                {
                    rst.Success = false;
                    rst.Content = $"转出数量不能大于工单数量：{datas.CWIP_PCS}";
                    return rst;
                }
                datas.CWO_DATE = DateTime.Now;
                datas.CPROCESS_ID = bdProcess.CID;
                datas.CPROCESS_NO = bdProcess.CPROCESS_NO;
                datas.CPROCESS_NAME = bdProcess.CPROCESS_NAME;
                TBL_MO mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                .With(SqlWith.NoLock)
                .Where(a => a.CORDER_NO == orderNo).FirstAsync();
                if (mo == null)
                {
                    var p1 = new SugarParameter("@orderNo", orderNo);
                    var msg = new SugarParameter("@msg", null, true);//设置为output
                    var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                    if (!string.IsNullOrEmpty(msg.Value.ToString()))
                    {
                        rst.Success = false;
                        rst.Content = $"工单{orderNo}还未同步到MES系统";
                        return rst;
                    }
                    mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == orderNo).FirstAsync();
                }
                if (string.IsNullOrEmpty(mo.CORDER_NO))
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}还未同步到MES系统";
                    return rst;
                }
                datas.CORDER_ID = mo.CID;
                datas.CITEM_ID = mo.CITEM_ID;
                var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .With(SqlWith.NoLock)
                .Where(a => a.CID == mo.CITEM_ID)
                .Select(a => new
                {
                    a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_SPEC
                }).FirstAsync();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}对应的产品还未同步到MES系统";
                    return rst;
                }
                datas.CITEM_NO = item.CITEM_NO;
                datas.CITEM_NAME = item.CITEM_NAME;
                datas.CITEM_SPEC = item.CITEM_SPEC;
                //需要过数，验证过数逻辑
                ProductionCount route = new ProductionCount();
                TBL_SFC_WS_LOG model = new TBL_SFC_WS_LOG();
                model.CSCAN_BARCODE = orderNo;
                model.CPROCESS_NO = processNo;
                model.CIS_FINISH = "Y";
                model.CPROCESS_ID = datas.CPROCESS_ID;
                model.CPROCESS_NAME = datas.CPROCESS_NAME;
                model.CORDER_ID = datas.CORDER_ID;
                model.CITEM_ID = datas.CITEM_ID;
                model.CWIP_PNL = 0;
                model.CWIP_PCS = qty;
                model.CUSER_CREATED = CurrentUserName;
                model.CITEM_NO = datas.CITEM_NO;
                model.CITEM_NAME = datas.CITEM_NAME;
                model.CITEM_SPEC = datas.CITEM_SPEC;
                model.CDATETIME_CREATED = DateTime.Now;

                TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                log.CDATETIME_CREATED = DateTime.Now;
                log.CUSER_CREATED = CurrentUserName;
                log.CPROCESS_ID = datas.CPROCESS_ID;
                log.CPNL_QTY = 0;
                log.CPCS_QTY = qty;
                log.CORDER_ID = datas.CORDER_ID;
                log.CORDER_NO = datas.CORDER_NO;
                log.CITEM_ID = datas.CITEM_ID;
                log.CITEM_NO = datas.CITEM_NO;
                log.CITEM_NAME = datas.CITEM_NAME;
                log.CITEM_SPEC = datas.CITEM_SPEC;
                log.CCOUNT_TYPE = "转出";
                datas.CCOUNT_TYPE = "转出";
                if (datas.CZCPNL > 0 || datas.CZCPCS > 0)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}已经转出，不能重复转出";
                    return rst;
                }                
                log.CMES_STATUS = 1;
                log.CERP_STATUS = 1;
                log.CREMARK = "OK";
                rst.Success = true;
                string checkMsg = route.CheckCount(model, DBProvider.MainDB);
                if (checkMsg == "")
                {
                    try
                    {
                        await DBProvider.MainDB.BeginTranAsync();
                        //验证通过，保存MES过数
                        checkMsg = route.SaveMes(model, DBProvider.MainDB);
                        if (checkMsg == "")
                        {
                            //MES验证通过，调ERP接口过数
                            string erpMsg = route.SaveErp(model, datas.CERP_ORDER_ID, datas.CROUTE_ID, datas.CMO_ID, datas.CPARENT_ID);
                            if (erpMsg != "")
                            {
                                //ERP过数失败
                                log.CMES_STATUS = 1;
                                log.CERP_STATUS = 0;
                                log.CWO_ID = datas.CERP_ORDER_ID;
                                log.CROUTE_ID = datas.CROUTE_ID;
                                log.CREMARK = $"MES过数成功，ERP过数失败:{erpMsg}";
                                rst.Success = false;
                                rst.Content = log.CREMARK;
                                await DBProvider.MainDB.RollbackTranAsync();
                            }
                        }
                        else
                        {
                            //MES过数失败
                            log.CMES_STATUS = 0;
                            log.CERP_STATUS = 0;
                            log.CREMARK = $"MES过数失败:{checkMsg}";
                            rst.Success = false;
                            rst.Content = log.CREMARK;
                            await DBProvider.MainDB.RollbackTranAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        log.CMES_STATUS = 0;
                        log.CERP_STATUS = 0;
                        rst.Success = false;
                        rst.Content = ex.Message;
                        await DBProvider.MainDB.RollbackTranAsync();
                    }
                    if (rst.Success)
                    {
                        log.CWO_ID = datas.CERP_ORDER_ID;
                        log.CROUTE_ID = datas.CROUTE_ID;
                        await DBProvider.MainDB.CommitTranAsync();
                    }
                }
                else
                {
                    //验证不通过
                    log.CMES_STATUS = 0;
                    log.CERP_STATUS = 0;
                    log.CREMARK = $"过数验证失败:{checkMsg}";
                    rst.Success = false;
                    rst.Content = log.CREMARK;
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(log).ExecuteCommand();
                datas.CREMARK = log.CREMARK;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 批量接收
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveBatchReceive(List<VW_SFC_WIP> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count <= 0)
                {
                    rst.Success = false;
                    rst.Content = $"数据为空保存失败";
                    return rst;
                }
                TBL_BD_PROCESS bdProcess = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CPROCESS_NO == list[0].CNEXT_PROCESS_NO).FirstAsync();
                if (bdProcess == null)
                {
                    rst.Success = false;
                    rst.Content = $"工艺{list[0].CPROCESS_NO}在系统不存在";
                    return rst;
                }
                ProductionCount route = new ProductionCount();
                List<TBL_SFC_COUNT_LOG> listLog = new List<TBL_SFC_COUNT_LOG>();
                List<COUNT_MODEL> listCount = new List<COUNT_MODEL>();
                foreach (var datas in list)
                {
                    datas.CWO_DATE = DateTime.Now;
                    datas.CPROCESS_ID = bdProcess.CID;
                    datas.CPROCESS_NO = bdProcess.CPROCESS_NO;
                    datas.CPROCESS_NAME = bdProcess.CPROCESS_NAME;
                    TBL_MO mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == datas.CORDER_NO).FirstAsync();
                    if (mo == null)
                    {
                        var p1 = new SugarParameter("@orderNo", datas.CORDER_NO);
                        var msg = new SugarParameter("@msg", null, true);//设置为output
                        var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                        if (!string.IsNullOrEmpty(msg.Value.ToString()))
                        {
                            rst.Success = false;
                            rst.Content = $"工单{datas.CORDER_NO}还未同步到MES系统";
                            return rst;
                        }
                        mo = await DBProvider.MainDB.Queryable<TBL_MO>()
                        .With(SqlWith.NoLock)
                        .Where(a => a.CORDER_NO == datas.CORDER_NO).FirstAsync();
                    }
                    if (string.IsNullOrEmpty(mo.CORDER_NO))
                    {
                        rst.Success = false;
                        rst.Content = $"工单{datas.CORDER_NO}还未同步到MES系统";
                        return rst;
                    }
                    datas.CORDER_ID = mo.CID;
                    datas.CITEM_ID = mo.CITEM_ID;
                    var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CID == mo.CITEM_ID)
                    .Select(a => new
                    {
                        a.CID,
                        a.CITEM_NO,
                        a.CITEM_NAME,
                        a.CITEM_SPEC
                    }).FirstAsync();
                    if (item == null)
                    {
                        rst.Success = false;
                        rst.Content = $"工单{datas.CORDER_NO}对应的产品还未同步到MES系统";
                        return rst;
                    }
                    datas.CITEM_NO = item.CITEM_NO;
                    datas.CITEM_NAME = item.CITEM_NAME;
                    datas.CITEM_SPEC = item.CITEM_SPEC;

                    //需要过数，验证过数逻辑
                    TBL_SFC_WS_LOG model = new TBL_SFC_WS_LOG();
                    model.CSCAN_BARCODE = datas.CORDER_NO;
                    model.CPROCESS_NO = datas.CNEXT_PROCESS_NO;
                    model.CIS_FINISH = "N";
                    model.CPROCESS_ID = datas.CPROCESS_ID;
                    model.CPROCESS_NAME = datas.CPROCESS_NAME;
                    model.CORDER_ID = datas.CORDER_ID;
                    model.CITEM_ID = datas.CITEM_ID;
                    model.CWIP_PNL = datas.CWIP_PNL;
                    model.CWIP_PCS = datas.CWIP_PCS;
                    model.CUSER_CREATED = CurrentUserName;
                    model.CITEM_NO = datas.CITEM_NO;
                    model.CITEM_NAME = datas.CITEM_NAME;
                    model.CITEM_SPEC = datas.CITEM_SPEC;
                    model.CDATETIME_CREATED = DateTime.Now;

                    TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                    log.CDATETIME_CREATED = DateTime.Now;
                    log.CUSER_CREATED = CurrentUserName;
                    log.CPROCESS_ID = datas.CPROCESS_ID;
                    log.CPNL_QTY = datas.CWIP_PNL;
                    log.CPCS_QTY = datas.CWIP_PCS;
                    log.CORDER_ID = datas.CORDER_ID;
                    log.CORDER_NO = datas.CORDER_NO;
                    log.CITEM_ID = datas.CITEM_ID;
                    log.CITEM_NO = datas.CITEM_NO;
                    log.CITEM_NAME = datas.CITEM_NAME;
                    log.CITEM_SPEC = datas.CITEM_SPEC;
                    log.CWO_ID = datas.CERP_ORDER_ID;
                    log.CROUTE_ID = datas.CROUTE_ID;
                    log.CCOUNT_TYPE = "批量接收";
                    datas.CCOUNT_TYPE = "批量接收";
                    log.CMES_STATUS = 1;
                    log.CERP_STATUS = 1;
                    log.CREMARK = "OK";
                    rst.Success = true;
                    listLog.Add(log);

                    route.SaveMes(model, DBProvider.MainDB);
                    COUNT_MODEL countModel= new COUNT_MODEL();
                    countModel.woId = datas.CERP_ORDER_ID;
                    countModel.moRouteId = datas.CROUTE_ID;
                    countModel.moId = datas.CMO_ID;
                    countModel.userCode = CurrentUserName;
                    countModel.qtyPnlIntransit = datas.CWIP_PNL;
                    countModel.qtyPcsIntransit = datas.CWIP_PCS;
                    countModel.parentId = datas.CPARENT_ID;
                    listCount.Add(countModel);
                }
                //调ERP接口过数
                string erpMsg = route.ReceiveErp(listCount);
                if (erpMsg != "")
                {
                    //ERP过数失败
                    foreach (var log in listLog)
                    {
                        log.CMES_STATUS = 1;
                        log.CERP_STATUS = 0;
                        log.CREMARK = $"MES过数成功，ERP过数失败:{erpMsg}";
                    }
                    rst.Success = false;
                    rst.Content = $"MES过数成功，ERP过数失败:{erpMsg}";
                }
                DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(listLog).ExecuteCommand();
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 批量接收查询
        /// </summary>
        /// <param name="processNo"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBatchReceive(string processNo, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<VW_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] {
                        JoinType.Inner,  a.CPROCESS_NO==b.CPROCESS_NO})
                .With(SqlWith.NoLock)
                .Where((a, b) => a.CSTATUS == 0 && a.CWIP_PCS > 0)
               .WhereIF(processNo != "", (a, b) => a.CNEXT_PROCESS_NO == processNo)
                .WhereIF(condition != "", (a, b) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition))
                 .OrderBy((a, b) => a.CWO_DATE, OrderByType.Desc)
                .Select((a, b) => new
                {
                    a.CORDER_NO,
                    a.CITEM_NO,
                    a.CPROCESS_NO,
                    a.CUNIT,
                    a.CWIP_PNL,
                    a.CWIP_PCS,
                    a.CPNL_PCS,
                    a.CSET_PCS,
                    a.CMO_ID,
                    a.CPARENT_ID,
                    a.CWO_DATE,
                    a.CROUTE_ID,
                    b.CPROCESS_NAME,
                    a.CERP_ORDER_ID,
                    a.CROUTE_SEQ,
                    CPROCESS_ID = b.CID,
                    a.CZCPCS,
                    a.CZCPNL,
                    a.CNEXT_PROCESS_NO,
                    a.CNEXT_PROCESS_NAME
                })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 过数撤回
        /// </summary>
        /// <param name="datas"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> WithdrawMoCount(VW_SFC_WIP datas)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                datas.CWO_DATE = DateTime.Now;
                TBL_MO mo = DBProvider.MainDB.Queryable<TBL_MO>()
                .With(SqlWith.NoLock)
                .Where(a => a.CORDER_NO == datas.CORDER_NO).First();
                if (mo == null)
                {
                    var p1 = new SugarParameter("@orderNo", datas.CORDER_NO);
                    var msg = new SugarParameter("@msg", null, true);//设置为output
                    var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                    if (!string.IsNullOrEmpty(msg.Value.ToString()))
                    {
                        rst.Success = false;
                        rst.Content = $"工单{datas.CORDER_NO}还未同步到MES系统";
                        return rst;
                    }
                    mo = DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == datas.CORDER_NO).First();
                }
                if (mo == null || string.IsNullOrEmpty(mo.CORDER_NO))
                {
                    rst.Success = false;
                    rst.Content = $"工单{datas.CORDER_NO}还未同步到MES系统";
                    return rst;
                }
                datas.CORDER_ID = mo.CID;
                datas.CITEM_ID = mo.CITEM_ID;
                var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .With(SqlWith.NoLock)
                .Where(a => a.CID == mo.CITEM_ID)
                .Select(a => new
                {
                    a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_SPEC
                }).FirstAsync();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{datas.CORDER_NO}对应的产品还未同步到MES系统";
                    return rst;
                }
                datas.CITEM_NO = item.CITEM_NO;
                datas.CITEM_NAME = item.CITEM_NAME;
                datas.CITEM_SPEC = item.CITEM_SPEC;
                //需要过数，验证过数逻辑
                ProductionCount route = new ProductionCount();
                TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                log.CDATETIME_CREATED = DateTime.Now;
                log.CUSER_CREATED = CurrentUserName;
                log.CPROCESS_ID = datas.CPROCESS_ID;
                log.CPNL_QTY = datas.CWIP_PNL;
                log.CPCS_QTY = datas.CWIP_PCS;
                log.CORDER_ID = datas.CORDER_ID;
                log.CORDER_NO = datas.CORDER_NO;
                log.CITEM_ID = datas.CITEM_ID;
                log.CITEM_NO = datas.CITEM_NO;
                log.CITEM_NAME = datas.CITEM_NAME;
                log.CITEM_SPEC = datas.CITEM_SPEC;
                log.CNEXT_PROCESS_NAME = datas.CNEXT_PROCESS_NAME;
                log.CCOUNT_TYPE = "撤回";
                log.CMES_STATUS = 1;
                log.CERP_STATUS = 1;
                log.CREMARK = "OK";
                rst.Success = true;
                try
                {
                    await DBProvider.MainDB.BeginTranAsync();
                    //验证通过，保存MES过数
                    string checkMsg = route.SaveMesWithdraw(datas, DBProvider.MainDB, log.CUSER_CREATED);
                    if (checkMsg == "")
                    {
                        //MES验证通过，调ERP接口过数
                        string erpMsg = route.SaveErpWithdraw(log.CUSER_CREATED, datas.CERP_ORDER_ID, datas.CROUTE_ID, DBProvider.MainDB.CopyNew());
                        if (erpMsg != "")
                        {
                            //ERP过数失败
                            log.CMES_STATUS = 1;
                            log.CERP_STATUS = 0;
                            log.CWO_ID = datas.CERP_ORDER_ID;
                            log.CROUTE_ID = datas.CROUTE_ID;
                            log.CREMARK = $"MES撤回成功，ERP撤回失败:{erpMsg}";
                            rst.Success = false;
                            rst.Content = log.CREMARK;
                            await DBProvider.MainDB.RollbackTranAsync();
                        }
                    }
                    else
                    {
                        //MES过数失败
                        log.CMES_STATUS = 0;
                        log.CERP_STATUS = 0;
                        log.CREMARK = $"MES撤回失败:{checkMsg}";
                        rst.Success = false;
                        rst.Content = log.CREMARK;
                        await DBProvider.MainDB.RollbackTranAsync();
                    }
                }
                catch (Exception ex)
                {
                    log.CMES_STATUS = 0;
                    log.CERP_STATUS = 0;
                    rst.Success = false;
                    rst.Content = ex.Message;
                    await DBProvider.MainDB.RollbackTranAsync();
                }
                if (rst.Success)
                {
                    log.CWO_ID = datas.CERP_ORDER_ID;
                    log.CROUTE_ID = datas.CROUTE_ID;
                    await DBProvider.MainDB.CommitTranAsync();
                }
                DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(log).ExecuteCommand();
                datas.CREMARK = log.CREMARK;
                rst.Datas = datas;
                rst.Content = "撤销成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 批量转出
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> BatchTransfer(List<VW_SFC_WIP> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.Success = false;
                rst.Content = $"正在开发中";
                return rst;

                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"请先选择记录";
                    return rst;
                }
                VW_SFC_WIP entity = list.Where(a => a.CZCPCS > 0 || a.CZCPNL > 0).First();
                if (entity != null && !string.IsNullOrEmpty(entity.CORDER_NO))
                {
                    rst.Success = false;
                    rst.Content = $"{entity.CORDER_NO}转出数量大于0，不能转出";
                    return rst;
                }
                int index = 0;
                foreach (var datas in list)
                {
                    datas.CWO_DATE = DateTime.Now;
                    TBL_MO mo = DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == datas.CORDER_NO).First();
                    if (mo == null)
                    {
                        var p1 = new SugarParameter("@orderNo", datas.CORDER_NO);
                        var msg = new SugarParameter("@msg", null, true);//设置为output
                        var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                        if (!string.IsNullOrEmpty(msg.Value.ToString()))
                        {
                            rst.Success = false;
                            rst.Content = $"{index}个工单转出成功，工单{datas.CORDER_NO}还未同步到MES系统";
                            return rst;
                        }
                        mo = DBProvider.MainDB.Queryable<TBL_MO>()
                        .With(SqlWith.NoLock)
                        .Where(a => a.CORDER_NO == datas.CORDER_NO).First();
                    }
                    if (mo == null || string.IsNullOrEmpty(mo.CORDER_NO))
                    {
                        rst.Success = false;
                        rst.Content = $"{index}个工单转出成功，工单{datas.CORDER_NO}还未同步到MES系统";
                        return rst;
                    }
                    datas.CORDER_ID = mo.CID;
                    datas.CITEM_ID = mo.CITEM_ID;
                    var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CID == mo.CITEM_ID)
                    .Select(a => new
                    {
                        a.CID,
                        a.CITEM_NO,
                        a.CITEM_NAME,
                        a.CITEM_SPEC
                    }).FirstAsync();
                    if (item == null)
                    {
                        rst.Success = false;
                        rst.Content = $"{index}个工单转出成功，工单{datas.CORDER_NO}对应的产品还未同步到MES系统";
                        return rst;
                    }
                    datas.CITEM_NO = item.CITEM_NO;
                    datas.CITEM_NAME = item.CITEM_NAME;
                    datas.CITEM_SPEC = item.CITEM_SPEC;
                    //需要过数，验证过数逻辑
                    ProductionCount route = new ProductionCount();
                    TBL_SFC_WS_LOG model = new TBL_SFC_WS_LOG();
                    model.CSCAN_BARCODE = datas.CORDER_NO;
                    model.CPROCESS_NO = datas.CPROCESS_NO;
                    model.CIS_FINISH = "Y";
                    model.CPROCESS_ID = datas.CPROCESS_ID;
                    model.CPROCESS_NAME = datas.CPROCESS_NAME;
                    model.CORDER_ID = datas.CORDER_ID;
                    model.CITEM_ID = datas.CITEM_ID;
                    model.CWIP_PNL = datas.CWIP_PNL;
                    model.CWIP_PCS = datas.CWIP_PCS;
                    model.CUSER_CREATED = CurrentUserName;
                    model.CITEM_NO = datas.CITEM_NO;
                    model.CITEM_NAME = datas.CITEM_NAME;
                    model.CITEM_SPEC = datas.CITEM_SPEC;
                    model.CDATETIME_CREATED = DateTime.Now;

                    TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                    log.CDATETIME_CREATED = DateTime.Now;
                    log.CUSER_CREATED = CurrentUserName;
                    log.CPROCESS_ID = datas.CPROCESS_ID;
                    log.CPNL_QTY = datas.CWIP_PNL;
                    log.CPCS_QTY = datas.CWIP_PCS;
                    log.CORDER_ID = datas.CORDER_ID;
                    log.CORDER_NO = datas.CORDER_NO;
                    log.CITEM_ID = datas.CITEM_ID;
                    log.CITEM_NO = datas.CITEM_NO;
                    log.CITEM_NAME = datas.CITEM_NAME;
                    log.CITEM_SPEC = datas.CITEM_SPEC;
                    log.CCOUNT_TYPE = datas.CCOUNT_TYPE;
                    log.CMES_STATUS = 1;
                    log.CERP_STATUS = 1;
                    log.CREMARK = "OK";
                    rst.Success = true;

                    string checkMsg = route.CheckCount(model, DBProvider.MainDB);
                    if (checkMsg == "")
                    {
                        try
                        {
                            await DBProvider.MainDB.BeginTranAsync();
                            //验证通过，保存MES过数
                            checkMsg = route.SaveMes(model, DBProvider.MainDB);
                            if (checkMsg == "")
                            {
                                //MES验证通过，调ERP接口过数
                                //string erpMsg = route.SaveErp(model, datas.CERP_ORDER_ID, datas.CROUTE_ID, DBProvider.MainDB.CopyNew());
                                //if (erpMsg != "")
                                //{
                                //    //ERP过数失败
                                //    log.CMES_STATUS = 1;
                                //    log.CERP_STATUS = 0;
                                //    log.CWO_ID = datas.CERP_ORDER_ID;
                                //    log.CROUTE_ID = datas.CROUTE_ID;
                                //    log.CREMARK = $"{index}个工单转出成功，{datas.CORDER_NO}MES过数成功，ERP转出失败:{erpMsg}";
                                //    rst.Success = false;
                                //    rst.Content = log.CREMARK;
                                //    await DBProvider.MainDB.RollbackTranAsync();
                                //}
                            }
                            else
                            {
                                //MES过数失败
                                log.CMES_STATUS = 0;
                                log.CERP_STATUS = 0;
                                log.CREMARK = $"{index}个工单转出成功，{datas.CORDER_NO}MES转出失败:{checkMsg}";
                                rst.Success = false;
                                rst.Content = log.CREMARK;
                                await DBProvider.MainDB.RollbackTranAsync();
                            }
                        }
                        catch (Exception ex)
                        {
                            log.CMES_STATUS = 0;
                            log.CERP_STATUS = 0;
                            rst.Success = false;
                            rst.Content = ex.Message;
                            await DBProvider.MainDB.RollbackTranAsync();
                        }
                        if (rst.Success)
                        {
                            index++;
                            log.CWO_ID = datas.CERP_ORDER_ID;
                            log.CROUTE_ID = datas.CROUTE_ID;
                            await DBProvider.MainDB.CommitTranAsync();
                        }
                    }
                    else
                    {
                        //验证不通过
                        log.CMES_STATUS = 0;
                        log.CERP_STATUS = 0;
                        log.CREMARK = $"{index}个工单转出成功，{datas.CORDER_NO}过数验证失败:{checkMsg}";
                        rst.Success = false;
                        rst.Content = log.CREMARK;
                        return rst;
                    }
                    DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(log).ExecuteCommand();
                }
                rst.Content = $"{index}个工单转出成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 批量接收
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> BatchReceive(List<VW_SFC_WIP> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                rst.Success = false;
                rst.Content = $"正在开发中";
                return rst;

                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"请先选择记录";
                    return rst;
                }
                VW_SFC_WIP entity = list.Where(a => a.CZCPCS == 0 || a.CZCPNL == 0).First();
                if (entity != null && !string.IsNullOrEmpty(entity.CORDER_NO))
                {
                    rst.Success = false;
                    rst.Content = $"{entity.CORDER_NO}转出数量等于0，不能接收";
                    return rst;
                }
                int index = 0;
                foreach (var datas in list)
                {
                    datas.CWO_DATE = DateTime.Now;
                    TBL_MO mo = DBProvider.MainDB.Queryable<TBL_MO>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CORDER_NO == datas.CORDER_NO).First();
                    if (mo == null)
                    {
                        var p1 = new SugarParameter("@orderNo", datas.CORDER_NO);
                        var msg = new SugarParameter("@msg", null, true);//设置为output
                        var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IFS_MO_SINGLE", p1, msg);
                        if (!string.IsNullOrEmpty(msg.Value.ToString()))
                        {
                            rst.Success = false;
                            rst.Content = $"{index}个工单接收成功，工单{datas.CORDER_NO}还未同步到MES系统";
                            return rst;
                        }
                        mo = DBProvider.MainDB.Queryable<TBL_MO>()
                        .With(SqlWith.NoLock)
                        .Where(a => a.CORDER_NO == datas.CORDER_NO).First();
                    }
                    if (mo == null || string.IsNullOrEmpty(mo.CORDER_NO))
                    {
                        rst.Success = false;
                        rst.Content = $"{index}个工单接收成功，工单{datas.CORDER_NO}还未同步到MES系统";
                        return rst;
                    }
                    datas.CORDER_ID = mo.CID;
                    datas.CITEM_ID = mo.CITEM_ID;
                    var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .With(SqlWith.NoLock)
                    .Where(a => a.CID == mo.CITEM_ID)
                    .Select(a => new
                    {
                        a.CID,
                        a.CITEM_NO,
                        a.CITEM_NAME,
                        a.CITEM_SPEC
                    }).FirstAsync();
                    if (item == null)
                    {
                        rst.Success = false;
                        rst.Content = $"{index}个工单接收成功，工单{datas.CORDER_NO}对应的产品还未同步到MES系统";
                        return rst;
                    }
                    datas.CITEM_NO = item.CITEM_NO;
                    datas.CITEM_NAME = item.CITEM_NAME;
                    datas.CITEM_SPEC = item.CITEM_SPEC;
                    //需要过数，验证过数逻辑
                    ProductionCount route = new ProductionCount();
                    TBL_SFC_WS_LOG model = new TBL_SFC_WS_LOG();
                    model.CSCAN_BARCODE = datas.CORDER_NO;
                    model.CPROCESS_NO = datas.CPROCESS_NO;
                    model.CIS_FINISH = "N";
                    model.CPROCESS_ID = datas.CPROCESS_ID;
                    model.CPROCESS_NAME = datas.CPROCESS_NAME;
                    model.CORDER_ID = datas.CORDER_ID;
                    model.CITEM_ID = datas.CITEM_ID;
                    model.CWIP_PNL = datas.CWIP_PNL;
                    model.CWIP_PCS = datas.CWIP_PCS;
                    model.CUSER_CREATED = CurrentUserName;
                    model.CITEM_NO = datas.CITEM_NO;
                    model.CITEM_NAME = datas.CITEM_NAME;
                    model.CITEM_SPEC = datas.CITEM_SPEC;
                    model.CDATETIME_CREATED = DateTime.Now;

                    TBL_SFC_COUNT_LOG log = new TBL_SFC_COUNT_LOG();
                    log.CDATETIME_CREATED = DateTime.Now;
                    log.CUSER_CREATED = CurrentUserName;
                    log.CPROCESS_ID = datas.CPROCESS_ID;
                    log.CPNL_QTY = datas.CWIP_PNL;
                    log.CPCS_QTY = datas.CWIP_PCS;
                    log.CORDER_ID = datas.CORDER_ID;
                    log.CORDER_NO = datas.CORDER_NO;
                    log.CITEM_ID = datas.CITEM_ID;
                    log.CITEM_NO = datas.CITEM_NO;
                    log.CITEM_NAME = datas.CITEM_NAME;
                    log.CITEM_SPEC = datas.CITEM_SPEC;
                    log.CCOUNT_TYPE = datas.CCOUNT_TYPE;
                    log.CMES_STATUS = 1;
                    log.CERP_STATUS = 1;
                    log.CREMARK = "OK";
                    rst.Success = true;

                    string checkMsg = route.CheckCount(model, DBProvider.MainDB);
                    if (checkMsg == "")
                    {
                        try
                        {
                            await DBProvider.MainDB.BeginTranAsync();
                            //验证通过，保存MES过数
                            checkMsg = route.SaveMes(model, DBProvider.MainDB);
                            if (checkMsg == "")
                            {
                                //MES验证通过，调ERP接口过数
                                //string erpMsg = route.SaveErp(model, datas.CERP_ORDER_ID, datas.CROUTE_ID, DBProvider.MainDB.CopyNew());
                                //if (erpMsg != "")
                                //{
                                //    //ERP过数失败
                                //    log.CMES_STATUS = 1;
                                //    log.CERP_STATUS = 0;
                                //    log.CWO_ID = datas.CERP_ORDER_ID;
                                //    log.CROUTE_ID = datas.CROUTE_ID;
                                //    log.CREMARK = $"{index}个工单接收成功，{datas.CORDER_NO}MES接收成功，ERP接收失败:{erpMsg}";
                                //    rst.Success = false;
                                //    rst.Content = log.CREMARK;
                                //    await DBProvider.MainDB.RollbackTranAsync();
                                //}
                            }
                            else
                            {
                                //MES过数失败
                                log.CMES_STATUS = 0;
                                log.CERP_STATUS = 0;
                                log.CREMARK = $"{index}个工单接收成功，{datas.CORDER_NO}MES接收失败:{checkMsg}";
                                rst.Success = false;
                                rst.Content = log.CREMARK;
                                await DBProvider.MainDB.RollbackTranAsync();
                            }
                        }
                        catch (Exception ex)
                        {
                            log.CMES_STATUS = 0;
                            log.CERP_STATUS = 0;
                            rst.Success = false;
                            rst.Content = ex.Message;
                            await DBProvider.MainDB.RollbackTranAsync();
                        }
                        if (rst.Success)
                        {
                            index++;
                            log.CWO_ID = datas.CERP_ORDER_ID;
                            log.CROUTE_ID = datas.CROUTE_ID;
                            await DBProvider.MainDB.CommitTranAsync();
                        }
                    }
                    else
                    {
                        //验证不通过
                        log.CMES_STATUS = 0;
                        log.CERP_STATUS = 0;
                        log.CREMARK = $"{index}个工单接收成功，{datas.CORDER_NO}过数验证失败:{checkMsg}";
                        rst.Success = false;
                        rst.Content = log.CREMARK;
                        return rst;
                    }
                    DBProvider.MainDB.Insertable<TBL_SFC_COUNT_LOG>(log).ExecuteCommand();
                }
                rst.Content = $"{index}个工单接收成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
