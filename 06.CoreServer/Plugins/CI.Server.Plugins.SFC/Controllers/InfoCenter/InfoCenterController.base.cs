using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NetTaste;
using SharpYaml;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.SFC.Controllers
{
    /// <summary>
    /// 信息中心  基础信息
    /// </summary>
    [Route("api/sfc/infocenter")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "SFC")]
    public partial class InfoCenterController : BaseRepository<TBL_MO>
    {
        private readonly ISqlSugarClient db;
        public InfoCenterController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            db = DBProvider.MainDB;
        }

        /// <summary>
        /// 获取信息中心参数
        /// </summary>
        /// <param name="parentCode"></param>
        /// <returns></returns>
        [HttpGet("basic/Config")]
        public dynamic GetByParentCode(string parentCode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var list = DBProvider.ConfigDB.Queryable<TBL_SYS_SYSTEM_INIT>().Where(it => it.CPARENT == parentCode).OrderBy(it => it.CSEQ).ToList();
                rst.Datas = list;
                rst.TotalRows = list.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("basic/info")]
        public async Task<FunctionResult> GetBasicsInfoAsync(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号不能为空";
                    return rst;
                }

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }

                var itemInfo = await db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && a.CID == moInfo.CITEM_ID).FirstAsync();
                if (itemInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}对应产品在系统不存在";
                    return rst;
                }

                var datas = new
                {
                    CMO_LOT = moInfo.CMO_LOT,
                    CORDER_NO = moInfo.CORDER_NO,
                    moInfo.CPLAN_QTY,
                    CORDER_DATETIME = moInfo.CORDER_DATETIME,
                    CITEM_NO = itemInfo.CITEM_NO,
                    CUSTOMER_CODE = itemInfo.CUSTOMER_CODE
                };
                rst.Success = true;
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
        /// 获取工艺流程
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("processflow/info")]
        public async Task<FunctionResult> GetProcessFlowInfoAsync(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号不能为空";
                    return rst;
                }

                TBL_BD_ITEM entity = await db.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Inner, a.CITEM_ID == b.CID }).With(SqlWith.NoLock)
                    .Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition))
                    .Select((a, b) => new TBL_BD_ITEM { CITEM_NO = b.CITEM_NO })
                    .FirstAsync();


                if (entity != null)
                {
                    var datas = await db.Queryable<VW_MI_PROCESS_FLOW, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Left, a.ProcessID == b.CPROCESS_NO })
                        .Select((a, b) => new
                        {
                            a.ProductID,
                            a.ProcessID,
                            a.FlowIndex,
                            a.Remark,
                            b.CPROCESS_NAME
                        }).Where(a => a.ProductID == entity.CITEM_NO).OrderBy(a => a.FlowIndex).ToListAsync();

                    rst.Success = true;
                    rst.Datas = datas;
                }

                //专用于华远
                //var datas = await DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ROUTE, TBL_BD_ROUTE_PROCESS, TBL_BD_PROCESS>((a, c, d, e) => new object[] { JoinType.Inner, a.CROUTE_ID == c.CID, JoinType.Inner, c.CID == d.CROUTE_ID, JoinType.Inner, d.CPROCESS_ID == e.CID })
                //    .Where((a, c, d, e) => a.CORDER_NO == condition || a.CMO_LOT == condition)
                //    .OrderBy((a, c, d, e) => d.CSEQ, OrderByType.Asc)
                //    .Select((a, c, d, e) => new
                //    {
                //        ProductID = c.CROUTE_NAME,
                //        ProcessID = e.CPROCESS_NO,
                //        e.CPROCESS_NAME,
                //        FlowIndex = d.CSEQ,
                //        Remark = ""
                //    }).ToListAsync();
                //rst.Success = true;
                //rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取工单信息
        /// </summary>
        /// <param name="customerCode"></param>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet("mo/datas")]
        public async Task<FunctionResult> GetMoDatasAsync(string customerCode, string condition, DateTime? startTime, DateTime? endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await db.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] {
                        JoinType.Inner, a.CITEM_ID == b.CID }).With(SqlWith.NoLock)
                    .WhereIF(customerCode != "", (a, b) => SqlFunc.IsNull(b.CUSTOMER_CODE, "").Contains(customerCode))
                    .WhereIF(condition != "", (a, b) => (a.CMO_LOT + a.CORDER_NO + SqlFunc.IsNull(b.CITEM_NO, "") + SqlFunc.IsNull(b.CUSTOMER_CODE, "")).Contains(condition))
                    .WhereIF(startTime.HasValue, (a, b) => a.CORDER_DATETIME >= startTime)
                    .WhereIF(endTime.HasValue, (a, b) => a.CORDER_DATETIME <= endTime)
                    .Select((a, b) => new
                    {
                        a.CORDER_DATETIME,
                        a.CORDER_NO,
                        a.CMO_LOT,
                        a.CPLAN_QTY,
                        b.CITEM_NO,
                        b.CUSTOMER_CODE
                    })
                    .MergeTable()
                    .GroupBy(a => a.CORDER_DATETIME).GroupBy(a => a.CORDER_NO).GroupBy(a => a.CMO_LOT).GroupBy(a => a.CITEM_NO).GroupBy(a => a.CUSTOMER_CODE).GroupBy(a => a.CPLAN_QTY)
                    .Take(200).ToListAsync();

                rst.Datas = datas;
                rst.Success = true;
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
        /// 获取化学实验室记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("assay/inspect/record")]
        public async Task<FunctionResult> GetAssayInspectRecordAsync(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Content = $"流程卡号不能为空";
                    rst.Success = false;
                    return rst;
                }

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }
                DataTable dt = await sp.QueryData(3, condition, db);
                if (dt != null)
                {
                    //返回存储过程数据
                    rst.Success = true;
                    rst.Datas = dt;
                    return rst;
                }

                List<TBL_SFC_WS_LOG> wsLog = await db.Queryable<TBL_SFC_WS_LOG>()
                    .Where(a => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO).With(SqlWith.NoLock)
                    .OrderBy(a => a.CSTART_TIME, OrderByType.Asc)
                    .Select(a => new TBL_SFC_WS_LOG
                    {
                        CWC_ID = a.CWC_ID,
                        CSTART_TIME = a.CSTART_TIME
                    }).ToListAsync();

                List<ASSAY_OBJ> datas = new List<ASSAY_OBJ>();
                foreach (var item in wsLog)
                {
                    //获取化学实验室数据
                    List<ASSAY_OBJ> list = await db.Queryable<TBL_QM_ASSAY_LOG, TBL_QM_ASSAY_LOG_ITEM, TBL_BD_WC, TBL_QM_MEDICINE_TANK, VM_ALL_USER>((a, b, c, d, e) => new object[] {
                                JoinType.Inner, a.CID == b.CASSAY_LOG_ID,
                                JoinType.Left, a.CWC_ID == c.CID,
                                JoinType.Left, a.CMEDICINE_TANK_ID == d.CID,
                                JoinType.Left, a.CASSAY_USER == e.CUSER_NAME })
                                .With(SqlWith.NoLock)
                         .Where((a, b) => a.CWC_ID == item.CWC_ID && a.CTASK_STATUS == 1 && a.CTASK_STAND_TIME_S <= item.CSTART_TIME && a.CTASK_STAND_TIME_E >= item.CSTART_TIME)
                         .Select((a, b, c, d, e) => new ASSAY_OBJ
                         {
                             CID = b.CID,
                             CWC_NO = c.CWC_NO,
                             CWC_NAME = c.CWC_NAME,
                             CMEDICINE_TANK_NO = d.CMEDICINE_TANK_NO,
                             CMEDICINE_TANK_NAME = d.CMEDICINE_TANK_NAME,
                             CASSAY_TIME = a.CASSAY_TIME,
                             CSHIFT = a.CSHIFT,
                             CASSAY_USER_NAME = e.CDISPLAY_NAME,
                             CTEMPLATE_ITEM_NAME = b.CTEMPLATE_ITEM_NAME,
                             CSTART_VALUE = b.CSTART_VALUE,
                             CEND_VALUE = b.CEND_VALUE,
                             CINPUT_VALUE = b.CINPUT_VALUE,
                             CRETEST_VALUE = b.CRETEST_VALUE,
                             CSTANDARD_VALUE = b.CSTANDARD_VALUE,
                             CSTANDARD_MIN_VALUE = b.CSTANDARD_MIN_VALUE,
                             CSTANDARD_MAX_VALUE = b.CSTANDARD_MAX_VALUE,
                             CALARM_MIN_VALUE = b.CALARM_MIN_VALUE,
                             CALARM_MAX_VALUE = b.CALARM_MAX_VALUE,
                             CRESULT = b.CRESULT,
                             CREPLENISHMENT = b.CREPLENISHMENT,
                             CREMARK = a.CREMARK
                         }).ToListAsync();

                    datas.AddRange(list);
                }
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 获取物料数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("material/info")]
        public async Task<FunctionResult> GetMaterialInfoAsync(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                condition = condition.Trim();
                DataTable dt = await sp.QueryData(4, condition, db);
                if (dt != null)
                {
                    //返回存储过程数据
                    rst.Success = true;
                    rst.Datas = dt;
                    return rst;
                }

                var datas = await db.Queryable<VW_MEP_PROOF_RECORD>()
                    .Where(a => a.CWO == condition || a.CMO_LOT == condition)
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Asc)
                    .Select(a => new
                    {
                        a.CDATETIME_CREATED,
                        a.CDISPLAY_NAME,
                        a.CBARCODE,
                        a.CACTUAL_CODE,
                        a.CSERIAL_NO,
                        a.CPROOF_TYPE,
                        a.CRESULT,
                        a.CMATERIAL_NAME,
                        a.CVENDOR_NO,
                        a.CSUPPLIER_NAME
                    }).ToListAsync();

                rst.Success = true;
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
        /// 获取基础信息
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("basic/infoJYDZ")]
        public async Task<FunctionResult> GetBasicsInfoAsync_JYDZ(string condition)
        {

            string OrderInfo = GetOrderInfoNo(condition);

            if (!string.IsNullOrEmpty(OrderInfo))
            {
                condition = OrderInfo;
            }


            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号不能为空";
                    return rst;
                }

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }

                var itemInfo = await db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && a.CID == moInfo.CITEM_ID).FirstAsync();
                if (itemInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}对应产品在系统不存在";
                    return rst;
                }

                string ProcessName = "";

                var WIPInfo = await db.Queryable<WIP_CenterInfo>().With(SqlWith.NoLock).Where(a => a.FlowCardNo == condition).FirstAsync();
                if (WIPInfo == null)
                {
                    ProcessName = "";
                }
                else
                {
                    ProcessName = WIPInfo.CPROCESS_NAME;
                }

                var datas = new
                {
                    CMO_LOT = moInfo.CMO_LOT,
                    CORDER_NO = moInfo.CORDER_NO,
                    moInfo.CPLAN_QTY,
                    CORDER_DATETIME = moInfo.CDATETIME_CREATED,
                    CITEM_NO = itemInfo.CITEM_NO,
                    CUSTOMER_CODE = moInfo.CUST_CODE,
                    PROCESSNAME = ProcessName
                };
                rst.Success = true;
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
        /// 获取工艺流程
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("processflow/infoJYDZ")]
        public async Task<FunctionResult> GetProcessFlowInfoAsyncJYDZ(string condition)
        {
            string OrderInfo = GetOrderInfoNo(condition);

            if (!string.IsNullOrEmpty(OrderInfo))
            {
                condition = OrderInfo;
            }
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号不能为空";
                    return rst;
                }

                TBL_BD_ITEM entity = await db.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Inner, a.CITEM_ID == b.CID }).With(SqlWith.NoLock)
                    .Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition))
                    .Select((a, b) => new TBL_BD_ITEM { CITEM_NO = b.CITEM_NO })
                    .FirstAsync();


                if (entity != null)
                {
                    var datas = await db.Queryable<VW_MI_PROCESS_FLOW, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Left, a.ProcessID == b.CPROCESS_NO })
                        .Select((a, b) => new
                        {
                            a.ProductID,
                            a.ProcessID,
                            a.FlowIndex,
                            a.Remark,
                            b.CPROCESS_NAME
                        }).Where(a => a.ProductID == entity.CITEM_NO).OrderBy(a => a.FlowIndex).ToListAsync();

                    rst.Success = true;
                    rst.Datas = datas;
                }

                //专用于华远
                //var datas = await DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ROUTE, TBL_BD_ROUTE_PROCESS, TBL_BD_PROCESS>((a, c, d, e) => new object[] { JoinType.Inner, a.CROUTE_ID == c.CID, JoinType.Inner, c.CID == d.CROUTE_ID, JoinType.Inner, d.CPROCESS_ID == e.CID })
                //    .Where((a, c, d, e) => a.CORDER_NO == condition || a.CMO_LOT == condition)
                //    .OrderBy((a, c, d, e) => d.CSEQ, OrderByType.Asc)
                //    .Select((a, c, d, e) => new
                //    {
                //        ProductID = c.CROUTE_NAME,
                //        ProcessID = e.CPROCESS_NO,
                //        e.CPROCESS_NAME,
                //        FlowIndex = d.CSEQ,
                //        Remark = ""
                //    }).ToListAsync();
                //rst.Success = true;
                //rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取工单信息
        /// </summary>
        /// <param name="customerCode"></param>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet("mo/datasJYDZ")]
        public async Task<FunctionResult> GetMoDatasAsyncJYDZ(string customerCode, string condition, DateTime? startTime, DateTime? endTime)
        {

            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await db.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] {
                        JoinType.Inner, a.CITEM_ID == b.CID }).With(SqlWith.NoLock)
                    .WhereIF(customerCode != "", (a, b) => SqlFunc.IsNull(b.CUSTOMER_CODE, "").Contains(customerCode))
                    .WhereIF(condition != "", (a, b) => (a.CMO_LOT + a.CORDER_NO + SqlFunc.IsNull(b.CITEM_NO, "") + SqlFunc.IsNull(b.CUSTOMER_CODE, "")).Contains(condition))
                    .WhereIF(startTime.HasValue, (a, b) => a.CORDER_DATETIME >= startTime)
                    .WhereIF(endTime.HasValue, (a, b) => a.CORDER_DATETIME <= endTime)
                    .Select((a, b) => new
                    {
                        a.CORDER_DATETIME,
                        a.CORDER_NO,
                        a.CMO_LOT,
                        a.CPLAN_QTY,
                        b.CITEM_NO,
                        b.CUSTOMER_CODE
                    })
                    .MergeTable()
                    .GroupBy(a => a.CORDER_DATETIME).GroupBy(a => a.CORDER_NO).GroupBy(a => a.CMO_LOT).GroupBy(a => a.CITEM_NO).GroupBy(a => a.CUSTOMER_CODE).GroupBy(a => a.CPLAN_QTY)
                    .Take(200).ToListAsync();

                rst.Datas = datas;
                rst.Success = true;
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
        /// 获取化学实验室记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("assay/inspect/recordJYDZ")]
        public async Task<FunctionResult> GetAssayInspectRecordAsyncJYDZ(string condition)
        {
            string OrderInfo = GetOrderInfoNo(condition);

            if (!string.IsNullOrEmpty(OrderInfo))
            {
                condition = OrderInfo;
            }
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Content = $"流程卡号不能为空";
                    rst.Success = false;
                    return rst;
                }

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }

                List<TBL_SFC_WS_LOG> wsLog = await db.Queryable<TBL_SFC_WS_LOG>()
                    .Where(a => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO).With(SqlWith.NoLock)
                    .OrderBy(a => a.CSTART_TIME, OrderByType.Asc)
                    .Select(a => new TBL_SFC_WS_LOG
                    {
                        CWC_ID = a.CWC_ID,
                        CSTART_TIME = a.CSTART_TIME
                    }).ToListAsync();

                List<ASSAY_OBJ> datas = new List<ASSAY_OBJ>();
                foreach (var item in wsLog)
                {
                    //获取化学实验室数据
                    List<ASSAY_OBJ> list = await db.Queryable<TBL_QM_ASSAY_LOG, TBL_QM_ASSAY_LOG_ITEM, TBL_BD_WC, TBL_QM_MEDICINE_TANK, VM_ALL_USER>((a, b, c, d, e) => new object[] {
                                JoinType.Inner, a.CID == b.CASSAY_LOG_ID,
                                JoinType.Left, a.CWC_ID == c.CID,
                                JoinType.Left, a.CMEDICINE_TANK_ID == d.CID,
                                JoinType.Left, a.CASSAY_USER == e.CUSER_NAME })
                                .With(SqlWith.NoLock)
       .Where((a, b) => a.CWC_ID == item.CWC_ID && a.CTASK_STATUS == 1 && a.CASSAY_TIME <= Convert.ToDateTime(item.CSTART_TIME).AddHours(8) && a.CASSAY_TIME >= Convert.ToDateTime(item.CSTART_TIME).AddHours(-8))
                         .Select((a, b, c, d, e) => new ASSAY_OBJ
                         {
                             CID = b.CID,
                             CWC_NO = c.CWC_NO,
                             CWC_NAME = c.CWC_NAME,
                             CMEDICINE_TANK_NO = d.CMEDICINE_TANK_NO,
                             CMEDICINE_TANK_NAME = d.CMEDICINE_TANK_NAME,
                             CASSAY_TIME = a.CASSAY_TIME,
                             CSHIFT = a.CSHIFT,
                             CASSAY_USER_NAME = e.CDISPLAY_NAME,
                             CTEMPLATE_ITEM_NAME = b.CTEMPLATE_ITEM_NAME,
                             CSTART_VALUE = b.CSTART_VALUE,
                             CEND_VALUE = b.CEND_VALUE,
                             CINPUT_VALUE = b.CINPUT_VALUE,
                             CRETEST_VALUE = b.CRETEST_VALUE,
                             CSTANDARD_VALUE = b.CSTANDARD_VALUE,
                             CSTANDARD_MIN_VALUE = b.CSTANDARD_MIN_VALUE,
                             CSTANDARD_MAX_VALUE = b.CSTANDARD_MAX_VALUE,
                             CALARM_MIN_VALUE = b.CALARM_MIN_VALUE,
                             CALARM_MAX_VALUE = b.CALARM_MAX_VALUE,
                             CRESULT = b.CRESULT,
                             CREPLENISHMENT = b.CREPLENISHMENT,
                             CREMARK = a.CREMARK
                         }).ToListAsync();

                    datas.AddRange(list);
                }
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 获取物料数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("material/infoJYDZ")]
        public async Task<FunctionResult> GetMaterialInfoAsyncJYDZ(string condition)
        {
            string OrderInfo = GetOrderInfoNo(condition);

            if (!string.IsNullOrEmpty(OrderInfo))
            {
                condition = OrderInfo;
            }
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await db.Queryable<VW_MEP_PROOF_RECORD>()
                    .Where(a => a.CWO == condition || a.CMO_LOT == condition)
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Asc)
                    .Select(a => new
                    {
                        a.CDATETIME_CREATED,
                        a.CDISPLAY_NAME,
                        a.CBARCODE,
                        a.CACTUAL_CODE,
                        a.CSERIAL_NO,
                        a.CPROOF_TYPE,
                        a.CRESULT,
                        a.CMATERIAL_NAME,
                        a.CVENDOR_NO,
                        a.CSUPPLIER_NAME
                    }).ToListAsync();

                rst.Success = true;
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
        /// 获取包装数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("package/datas")]
        public async Task<FunctionResult> GetPackage(string condition)
        {
            string OrderInfo = GetOrderInfoNo(condition);

            if (!string.IsNullOrEmpty(OrderInfo))
            {
                condition = OrderInfo;
            }
            FunctionResult rst = new FunctionResult();

            DataTable dt = await sp.QueryData(7, condition, db);
            if (dt != null)
            {
                //返回存储过程数据
                rst.Success = true;
                rst.Datas = dt;
                return rst;
            }
            try
            {
                var datas = await db.Queryable<TBL_SFC_PACKAGE, TBL_SFC_PACKAGE, TBL_BD_ITEM, TBL_SYS_USER>((a,b,c,d)=>new object[] { 
                JoinType.Left, a.CPARENT_ID==b.CID,JoinType.Left, a.CITEM_ID==c.CID,JoinType.Left, a.CUSER_CREATED==d.CUSER_NAME})
                    .Where((a, b, c, d) => a.CORDER_NO == condition)
                    .OrderBy((a, b, c, d) => a.CBARCODE, OrderByType.Asc)
                    .Select((a, b, c, d) => new
                    {
                        a.CDATETIME_CREATED,
                        a.CBARCODE ,
                        COUT_BARCODE=b.CBARCODE,
                        c.CITEM_NAME,
                        a.CQTY,
                        a.CORDER_NO,
                        d.CDISPLAY_NAME,
                        a.CCYCLE,
                        a.CCUSTOMER_CODE,
                        a.CSALES_ORDER,
                        a.CCUSTOMER_ITEM_NO,
                        a.CCUSTOMER_ITEM_NAME,
                        a.CREMARK,
                        a.EXPAND1
                    }).ToListAsync();

                rst.Success = true;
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
        /// 根据条件逐级查询 工单、PNL表、SET表 对应的工单号
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public string GetOrderInfoNo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            string OrderNo = "";
            var moInfo = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).First();

            if (moInfo == null)//如果工单为空 则查PNL表
            {

                var moInfo2 = db.Queryable<TBL_SFC_PCB_PNL>().Where(a => a.CSCAN_BARCODE == condition).First();
                if (moInfo2 != null)
                {
                    OrderNo = moInfo2.CORDER_NO;
                }
                else//如果PNL为空 则查SET码
                {
                    var moInfo3 = db.Queryable<TBL_BD_LOT_BARCODE>().Where(a => a.CBARCODE == condition).First();
                    if (moInfo3 != null)
                    {
                        OrderNo = moInfo3.CLOT_ID;
                    }
                    else
                    {
                        OrderNo = "";
                    }
                }
            }
            else
            {
                OrderNo = moInfo.CORDER_NO;

            }




            return OrderNo;


        }


        /// <summary>
        /// 根据条件逐级查询工单、PNL表、SET表 对应的产品型号
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public string GetOrderInfoNoByAssay(string condition)
        {
            FunctionResult rst = new FunctionResult();
            string OrderNo = "";
            var moInfo = db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).First();

            if (moInfo != null)
            {
                var ItemInfo = db.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(a => a.CID == moInfo.CITEM_ID).First();

                if (ItemInfo != null)
                {

                    OrderNo = ItemInfo.CITEM_NO;
                }
                else
                {
                    OrderNo = "";
                }
            }
            else //如果工单没有,去找打码表
            {
                var moInfo2 = db.Queryable<TBL_SFC_PCB_PNL>().Where(a => a.CSCAN_BARCODE == condition).First();
                if (moInfo2 != null)
                {
                    OrderNo = moInfo2.CITEM_NO;
                }
                else//如果打码表没有 去找Set表
                {
                    var moInfo3 = db.Queryable<TBL_BD_LOT_BARCODE>().Where(a => a.CBARCODE == condition).First();
                    if (moInfo3 != null)
                    {
                        OrderNo = moInfo3.CITEM_NO;
                    }
                }


            }
            return OrderNo;
        }

        public class TBL_SFC_PCB_PNL
        {
            public string CSCAN_BARCODE { get; set; }

            public string CORDER_NO { get; set; }

            public string CITEM_NO { get; set; }
        }


        public class WIP_CenterInfo
        {
            public string FlowCardNo { get; set; }
            public string CPROCESS_NAME { get; set; }
           
        }
    }
}
