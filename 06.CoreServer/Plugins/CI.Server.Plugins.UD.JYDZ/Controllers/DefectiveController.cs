using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Infrastructure.Domain.Services.Storage;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Spire.Doc.Documents;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试品质日报表
    /// </summary>
    [Route("api/JYDZ/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class DefectiveController : BaseRepository<TBL_QC_DEFECTIVE_APPLY_DTL>
    {

        public DefectiveController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            // PluginCode = PluginConsts.PluginCode;
        }


        /// <summary>
        /// 查询主表信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDefectiveData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                endTime = Convert.ToDateTime(endTime.AddDays(1).ToString("D").ToString()).AddSeconds(-1);

                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<TBL_QC_DEFECTIVE_APPLY_DTL>()
                .Where(a => (SqlFunc.IsNull(a.UN_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition) && a.CAPPLICANT_TIME >= startTime && a.CAPPLICANT_TIME <= endTime)
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Desc)
                .Select(a => new TBL_QC_DEFECTIVE_APPLY_DTL
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).ToPageListAsync(pageIndex, pageSize, totalCount);
                //var datas = await DBProvider.MainDB.Queryable<TBL_QC_DEFECTIVE_APPLY_DTL>()
                //      .Where((a) => (SqlFunc.IsNull(a.UN_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition))
                //       .OrderBy((a) => a.CID, OrderByType.Asc)
                //       .Select((a) => new
                //       {
                //           a.CID,
                //           a.UN_NO,
                //           a.CITEM_NO,
                //           a.CCUST_CODE,
                //           a.CDEFAULT_TYPE,
                //           a.UN_QTY,
                //           a.CPROCESS_NO,
                //           a.CPROCESS_NAME,
                //           a.CAPPLICANT_TIME,
                //           a.CSHIFT_NO,
                //           a.CAPPLICANT_MAN,
                //           a.CSTATUS,
                //           a.Flow_NO
                //       }).ToPageListAsync(pageIndex, pageSize, totalCount);



                rst.TotalRows = totalCount;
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
        /// 不合格品新增
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddDefectiveData(TBL_QC_DEFECTIVE_APPLY_DTL Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var Un_No = await GetCodeByRule("UN_No", 1);

                if (Un_No.Count <= 0)
                {
                    rst.Success = false;
                    rst.Content = "单号条码失败！";
                    return rst;
                }

                Model.UN_NO = Un_No[0];

                var result = await DBProvider.MainDB.Insertable<TBL_QC_DEFECTIVE_APPLY_DTL>(Model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 不合格品审核通过
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateDefectiveData(TBL_QC_DEFECTIVE_APPLY_DTL Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_QC_DEFECTIVE_APPLY_DTL>(Model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取用户有哪些不合格品的权限
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUserRole(string userName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                //var datas = await DBProvider.MainDB.Ado.GetDataTableAsync
                //    ($@" SELECT a.CUSER_NAME,c.CROLE_CODE,c.CROLE_NAME FROM dbo.TBL_SYS_USER a INNER JOIN TBL_SYS_USER_ROLE_MAP b ON a.CID=b.CUSER_ID
                //        INNER JOIN dbo.TBL_SYS_ROLE c ON b.CROLE_ID=c.CID
                //        WHERE a.CUSER_NAME='{userName}' AND c.CROLE_DESC LIKE '%不合格品%'");
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync
                    ($@" SELECT a.CUSER_NAME,c.CROLE_CODE,c.CROLE_NAME FROM dbo.TBL_SYS_USER a INNER JOIN TBL_SYS_USER_ROLE_MAP b ON a.CID=b.CUSER_ID
                        INNER JOIN dbo.TBL_SYS_ROLE c ON b.CROLE_ID=c.CID
                        WHERE a.CUSER_NAME='{userName}' AND c.CROLE_CODE LIKE 'UN-%';");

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
        /// 选择产品型号
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemInfo(string condition, int pageIndex, int pageSize)
        {
            RefAsync<int> TotalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM, TBL_MO>((a, b) => new object[] {
                    JoinType.Left, a.CID == b.CITEM_ID})
                  .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(b.CORDER_NO, "") + SqlFunc.IsNull(b.CUST_CODE, "")).Contains(condition))
                   .OrderBy((a, b) => b.CUST_CODE, OrderByType.Asc)
                   .Select((a, b) => new
                   {
                       a.CID,
                       b.CORDER_NO,
                       a.CITEM_NO,
                       b.CUST_CODE
                   }).ToPageListAsync(pageIndex, pageSize, TotalCount);

                //RefAsync<int> TotalCount = 0;
                //var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM, TBL_MO>((a, b) => new object[] { JoinType.Inner, a.CID == b.CITEM_ID })
                //    .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(b.CORDER_NO, "") + SqlFunc.IsNull(b.CUST_CODE, "")).Contains(condition))
                //    .OrderBy((a, b) => b.CORDER_NO, OrderByType.Asc)
                //    .Select((a, b) => new
                //    {
                //        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                //        b.CORDER_NO,
                //        a.CITEM_NO,
                //        b.CUST_CODE
                //    }).ToPageListAsync(pageIndex, pageSize, TotalCount);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = TotalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 新WIP查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllWipQueryData(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<VIEW_QUERY_WIP>()
                .Where(a => (SqlFunc.IsNull(a.客户简称, "") + SqlFunc.IsNull(a.销售订单, "") + SqlFunc.IsNull(a.公司型号, "") + SqlFunc.IsNull(a.客户物料号, "")).Contains(condition))
                .OrderBy(a => a.客户简称, SqlSugar.OrderByType.Desc)
                .Select(a => new VIEW_QUERY_WIP
                {
                    //CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).ToPageListAsync(pageIndex, pageSize, totalCount);

                rst.TotalRows = totalCount;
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
        /// 获取MI参数Value
        /// </summary>
        /// <param name="CORDER_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMI_GLOBAL_VALUE(string CORDER_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT TOP 1 * FROM MI_GLOBAL_PARAMS_VALUE WHERE CORDER_NO='{CORDER_NO}'");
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
        /// 信息中心-包装管理
        /// </summary>
        /// <param name="CORDER_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPackageInfoData(string CORDER_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var data = await DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(a => a.CSCAN_BARCODE == CORDER_NO).FirstAsync();

                long itemId = 0;
                string filter = "";

                if (data != null)
                {
                    // pnl码
                    CORDER_NO = data.CORDER_NO;
                    itemId = data.CITEM_ID;
                    filter = $" or a.CITEM_ID ={itemId}";
                }
                else
                {
                    // 是否是Set码
                    var setData = await DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().Where(a => a.CBARCODE == CORDER_NO).FirstAsync();
                    if (setData != null)
                    {
                        CORDER_NO = setData.CLOT_ID;
                        filter = $" or c.CITEM_NO ='{setData.CITEM_NO}'";
                    }
                    else
                    {
                        // 工单
                        var moData = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == CORDER_NO).FirstAsync();

                        if (moData != null)
                        {
                            filter = $" or a.CITEM_ID ={moData.CITEM_ID}";
                        }
                        else
                        {
                            throw new Exception($"查询的关键字{CORDER_NO}不存在");
                        }
                    }
                }

                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT  a.CID,ISNULL(b.CBARCODE,'') CBARCODE_Parent,a.CBARCODE,a.CORDER_NO,CASE WHEN a.CLEVEL=2 THEN '外箱' ELSE '内箱' END CLEVEL
                    ,c.CITEM_NO,a.CQTY,a.CCYCLE,a.CBATCH_NUMBER,a.CUSER_CREATED,a.CPACKING_TIME
                    FROM dbo.TBL_SFC_PACKAGE a LEFT JOIN dbo.TBL_SFC_PACKAGE b ON a.CPARENT_ID=b.CID
                    LEFT JOIN dbo.TBL_BD_ITEM c ON a.CITEM_ID=c.CID

                    WHERE a.CORDER_NO='{CORDER_NO}' {filter}");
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
        /// 信息中心-打码记录
        /// </summary>
        /// <param name="CORDER_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPrintCodeInfoData(string CORDER_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                CORDER_NO = GetOrderInfoNoByPrint(CORDER_NO);

                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT  CID,CDATETIME_CREATED,CORDER_NO,CSCAN_BARCODE,CMACHINE_NAME,CIS_USED,CPRINT_TYPE,CUST_CODE,
                        CITEM_NO+CITEM_VERSION as CITEM_NO,CIS_VERIFY,CVERIFY_TIME,CWORK_DAY,CSHIFT_NO,FORMAT(CDATETIME_CREATED,'HH:mm:ss') as CPRINT_TIME,
	                    CASE WHEN CPRINT_TYPE IN(1,4) THEN '内转外' WHEN CPRINT_TYPE=2 THEN '开料' ELSE '内层' END CTYPE,
	                    CMACHINE_NAME,CASE WHEN CPRINT_TYPE =1  THEN '补码' WHEN CPRINT_TYPE=4 THEN '转码' ELSE '/' END CTRANSFER_MODE,CVERIFY_TIME,
                        CFROM_ORDER_NO,CFROM_ITEM_NO from VM_PCB_PNLS

	                    WHERE CORDER_NO='{CORDER_NO}' OR CSCAN_BARCODE='{CORDER_NO}'");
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
        /// 信息中心-读码记录
        /// </summary>
        /// <param name="CORDER_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetReadCodeInfoData(string CORDER_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                CORDER_NO = GetOrderInfoNo(CORDER_NO);
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"
	                        SELECT  CID,CDATETIME_CREATED,CCONTENT,CUST_CODE,CORDER_NO,CITEM_NO,CMACHINE_NAME FROM TBL_SFC_PCB_PNL_LOG  
	                        WHERE CORDER_NO='{CORDER_NO}' OR CCONTENT='{CORDER_NO}'");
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
        /// 信息中心-转码记录
        /// </summary>
        /// <param name="CORDER_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTransferCodeInfoData_OLD(string CORDER_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                CORDER_NO = GetOrderInfoNo(CORDER_NO);

                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"	select CID,CWORK_DAY,FORMAT(CDATETIME_CREATED,'HH:mm:ss') as CPRINT_TIME,CSHIFT_NO,CSCAN_BARCODE,CUST_CODE,CORDER_NO, CITEM_NO+CITEM_VERSION as CITEM_NO,
	                                CASE WHEN CPRINT_TYPE IN(1,4) THEN '内转外' WHEN CPRINT_TYPE=2 THEN '开料' ELSE '内层' END CTYPE,
	                                CMACHINE_NAME,CASE WHEN CPRINT_TYPE =1  THEN '补码' WHEN CPRINT_TYPE=4 THEN '转码' ELSE '/' END CTRANSFER_MODE,
	                                CFROM_ORDER_NO,CFROM_ITEM_NO,CIS_VERIFY,CVERIFY_TIME from VM_PCB_PNLS
                                   WHERE CORDER_NO='{CORDER_NO}'");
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
        /// 信息中心-转码记录
        /// </summary>
        /// <param name="CORDER_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTransferCodeInfoData(string CORDER_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"	select
		a.CID,a.CUSER_CREATED,a.CUSER_MODIFIED,a.CDATETIME_CREATED,a.CDATETIME_MODIFIED,a.CLOT_ID,a.CBARCODE,
		a.CPARENT_BARCODE,a.CIS_PRINT,a.CIS_PICK,a.CTYPE,a.CITEM_NO+a.CITEM_VERSION as CITEM_NO
		,a.CCYCLE_CODE,a.CNEED_CLEAR_CODE,a.CFACE_TYPE,a.CMACHINE_NO,a.CIS_PRINT_BOTH
		,a.CREQ_TIME,a.CWORK_DAY,a.CSHIFT_NO,a.CTRANSFER_MODE,CCUST_CODE,CPNL_CODE,CCLEAR_CODE,CIS_MAKE_UP
	FROM TBL_BD_LOT_BARCODE(nolock) a WHERE a.CLOT_ID='{CORDER_NO}' OR a.CBARCODE='{CORDER_NO}' OR a.CPNL_CODE='{CORDER_NO}' order by a.CID desc");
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
        /// 信息中心-MI工艺流程
        /// </summary>
        /// <param name="WipNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRouteProcessMI(string WipNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //RefAsync<int> totalCount = new RefAsync<int>();
                var model = await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_ITEM>((a, b) => new object[] {
                    JoinType.Left,a.CITEM_ID==b.CID}).With(SqlWith.NoLock)
                    .Where((a, b) => a.CSCAN_BARCODE == WipNo)
                    .Select((a, b) => new { b.CITEM_NO, b.CITEM_VERSION }).FirstAsync();


                if (model == null)
                {
                    rst.Success = true;
                    //rst.Content = "无数据";
                    return rst;
                }

                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PROCESS, TBL_MI_JOB_INFO>((a, b) => new object[] {
                    JoinType.Left,a.CJOB_RKEY==b.CJOB_RKEY}).With(SqlWith.NoLock)
                    .Where((a, b) => b.CJOB_NAME == model.CITEM_NO && b.CCP_REV == model.CITEM_VERSION)
                    .Select((a, b) => new
                    {
                        CPROCESS_NO = a.CPROCESS_CODE,
                        a.CPROCESS_NAME,
                        a.CSTEP_NUMBER,
                        EXIST=SqlFunc.IIF(a.CPROCESS_CODE== "PTH12",1,0)
                    }).OrderBy(a => a.CSTEP_NUMBER).ToListAsync();

                rst.Datas = datas;
                rst.Content = datas.Any(x => x.EXIST == 1)?"1":"0";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 信息中心-MI工艺流程
        /// </summary>
        /// <param name="WipNo"></param>
        /// <param name="ProcessNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRouteProcessMI_Dtl(string WipNo,string ProcessNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //var model = await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_ITEM>((a, b) => new object[] {
                //    JoinType.Left,a.CITEM_ID==b.CID}).With(SqlWith.NoLock)
                //    .Where((a, b) => a.CSCAN_BARCODE == WipNo)
                //    .Select((a, b) => new { b.CITEM_NO, b.CITEM_VERSION }).FirstAsync();

                //由于panel码查不出数据，所以这里先查下工单号码
                var orderNo = GetOrderInfoNo(WipNo);
                if (!string.IsNullOrWhiteSpace(orderNo))
                {
                    WipNo = orderNo;
                }

                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC,TBL_BD_PROCESS, TBL_BD_ITEM,TBL_SYS_USER>((a, b,c,d,e) => new object[] {
                    JoinType.Left,a.CWC_ID==b.CID,JoinType.Left,a.CPROCESS_ID==c.CID,JoinType.Left,a.CITEM_ID==d.CID,JoinType.Left,a.CUSER_CREATED==e.CUSER_NAME}).With(SqlWith.NoLock)
                    .Where((a, b,c,d,e) => a.CSCAN_BARCODE==WipNo && c.CPROCESS_NO==ProcessNo)
                    .Select((a, b,c,d,e) => new
                    {
                        a.CDATETIME_CREATED,
                        c.CPROCESS_NAME,
                        b.CWC_NAME,
                        CUSER_NAME= e.CDISPLAY_NAME,
                        a.CWORK_NUMBER,
                        a.CUNIT
                    }).OrderBy(a => a.CDATETIME_CREATED).ToListAsync();

                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        public class TBL_MI_PROCESS
        {
            public long CJOB_RKEY { get; set; }

            public string CPROCESS_CODE { get; set; }
            public string CPROCESS_NAME { get; set; }
            public string CSTEP_NUMBER { get; set; }
        }

        public class TBL_MI_JOB_INFO
        {
            public long CJOB_RKEY { get; set; }

            public string CJOB_NAME { get; set; }
            public string CCP_REV { get; set; }
        }

        /// <summary>
        /// 设备状态查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="DEVICETYPE"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetStatusData(string condition, DateTime startTime, DateTime endTime, string DEVICETYPE, int pageIndex, int pageSize)
        {
            RefAsync<int> TotalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_DC_STATUS, TBL_SYS_USER>((a, b) => new object[] {
                    JoinType.Left, a.CUSER == b.CUSER_NAME})
                  .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CMACHINE_CODE, "") + SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)
                  && a.DEVICETYPE == DEVICETYPE && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime.AddDays(1))
                   .OrderBy((a, b) => a.CMACHINE_CODE, OrderByType.Asc)
                   .Select((a, b) => new
                   {
                       a.CID,
                       a.CMACHINE_CODE,
                       a.CORDER_NO,
                       a.CITEM_NO,
                       a.CVERSION,
                       a.CSTATUS,
                       CUSER_NAME = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CUSER)

                   }).ToPageListAsync(pageIndex, pageSize, TotalCount);

                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = TotalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }



        /// <summary>
        /// 设备报警查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="DEVICETYPE"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAlertData(string condition, DateTime startTime, DateTime endTime, string DEVICETYPE, int pageIndex, int pageSize)
        {
            RefAsync<int> TotalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_DC_ALARM, TBL_SYS_USER>((a, b) => new object[] {
                    JoinType.Left, a.CUSER == b.CUSER_NAME})
                  .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CMACHINE_CODE, "") + SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)
                  && a.DEVICETYPE == DEVICETYPE && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime.AddDays(1))
                   .OrderBy((a, b) => a.CMACHINE_CODE, OrderByType.Asc)
                   .Select((a, b) => new
                   {
                       a.CID,
                       a.CMACHINE_CODE,
                       a.CORDER_NO,
                       a.CITEM_NO,
                       a.ITEMVERSION,
                       a.CERROR_NO,
                       a.CLOT_NO,
                       a.CERROR_MESSAGE,
                       a.CSTART_TIME,
                       a.CEND_TIME,
                       a.CTIME,
                       CUSER_NAME = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CUSER)

                   }).ToPageListAsync(pageIndex, pageSize, TotalCount);

                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = TotalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 电测检验结果查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_TEST_UPLOAD_Data(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            RefAsync<int> TotalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_DC_TEST_UPLOAD, TBL_SYS_USER>((a, b) => new object[] {
                    JoinType.Left, a.CUSER == b.CUSER_NAME})
                  .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CMACHINE_CODE, "") + SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)
                   && a.CTEST_TIME >= startTime && a.CTEST_TIME <= endTime)
                   .OrderBy((a, b) => a.CMACHINE_CODE, OrderByType.Asc)
                   .Select((a, b) => new
                   {
                       a.CID,
                       a.CMACHINE_CODE,
                       a.CORDER_NO,
                       a.CITEM_NO,
                       a.CLOT_NO,
                       a.CBARCODE,
                       a.COPEN_QTY,
                       a.CSHORT_QTY,
                       a.CMICRO_OPEN_QTY,
                       a.CMICRO_SHORT_QTY,
                       a.COK_QTY,
                       a.CNG_QTY,
                       a.CUNCERTAINTY_QTY,
                       a.CTHROUGH_RATE,
                       a.CTEST_TIME,
                       a.CRESULT,
                       a.CINSULATION_VOLT,
                       a.CINSULATION_TH,
                       CUSER_NAME = b.CDISPLAY_NAME

                   }).ToPageListAsync(pageIndex, pageSize, TotalCount);

                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = TotalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 电测结果查询-明细
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_TEST_UPLOAD_Data_Dtl(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT * FROM TBL_EAP_DC_TEST_UPLOAD_ITEM WHERE CTEST_UPLOAD_ID='{CID}'");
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
        /// 四线检测数据查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_Point_UPLOAD_Data(string condition, int pageIndex, int pageSize)
        {
            RefAsync<int> TotalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_DC_POINT_UPLOAD, TBL_SYS_USER>((a, b) => new object[] {
                    JoinType.Left, a.CUSER == b.CUSER_NAME})
                  .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CMACHINE_CODE, "") + SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition))
                   .OrderBy((a, b) => a.CMACHINE_CODE, OrderByType.Asc)
                   .Select((a, b) => new
                   {
                       a.CID,
                       a.CMACHINE_CODE,
                       a.CORDER_NO,
                       a.CITEM_NO,
                       a.CLOT_NO,
                       a.CBARCODE,
                       a.COPEN_QTY,
                       a.CSHORT_QTY,
                       a.CMICRO_OPEN_QTY,
                       a.CMICRO_SHORT_QTY,
                       a.COK_QTY,
                       a.CNG_QTY,
                       a.CUNCERTAINTY_QTY,
                       a.CTHROUGH_RATE,
                       a.CTEST_TIME,
                       a.CRESULT,
                       a.CINSULATION_VOLT,
                       a.CINSULATION_TH,
                       CUSER_NAME = b.CDISPLAY_NAME

                   }).ToPageListAsync(pageIndex, pageSize, TotalCount);

                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = TotalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 电测结果查询-明细
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_Point_UPLOAD_Data_Dtl(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT * FROM TBL_EAP_DC_POINT_UPLOAD_ITEM WHERE CPOINT_UPLOAD_ID='{CID}'");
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
        /// 炬森检查信息查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_Overhaul_Data(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            RefAsync<int> TotalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_OVERHAUL_UPLOAD, TBL_SYS_USER>((a, b) => new object[] {
                    JoinType.Left, a.CUSER == b.CUSER_NAME})
                  .Where((a, b) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CMACHINE_CODE, "") + SqlFunc.IsNull(a.CMACHINE_AOI, "") + SqlFunc.IsNull(a.CMACHINE_CODE, "")).Contains(condition)
                   && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime.AddDays(1))
                   .OrderBy((a, b) => a.CMACHINE_CODE, OrderByType.Asc)
                   .Select((a, b) => new
                   {
                       a.CID,
                       a.CMACHINE_AOI,
                       a.CMACHINE_CODE,
                       a.CITEM_NO,
                       a.CSTAGE,
                       a.CLOT,
                       a.CLAYER,
                       a.CLAYERS,
                       a.CBARCODE,
                       a.CBOARDCOUNT,
                       a.CBOARDIDX,
                       a.CSTARTTIME,
                       a.CENDTIME,
                       a.SETCOUNT,
                       a.PCSCOUNT,
                       a.ISLAYERA,
                       a.ISSCRAP,
                       a.DUAL,
                       CUSER_NAME = b.CDISPLAY_NAME

                   }).ToPageListAsync(pageIndex, pageSize, TotalCount);

                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = TotalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 炬森缺陷明细查询
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_Verhaul_Data_Dtl(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT * FROM dbo.TBL_EAP_OVERHAUL_UPLOAD_ITEM WHERE OverhaulId={CID}");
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
        /// 根据条件逐级查询 工单、PNL表、SET表 对应的工单号
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public string GetOrderInfoNo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            string OrderNo = "";
            var moInfo = DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).First();

            if (moInfo == null)//如果工单为空 则查PNL表
            {

                var moInfo2 = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(a => a.CSCAN_BARCODE == condition).First();
                if (moInfo2 != null)
                {
                    OrderNo = moInfo2.CORDER_NO;
                }
                else//如果PNL为空 则查SET码
                {
                    var moInfo3 = DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().Where(a => a.CBARCODE == condition).First();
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
        /// 打码记录根据条件逐级查询 工单、PNL表、SET表
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public string GetOrderInfoNoByPrint(string condition)
        {
            FunctionResult rst = new FunctionResult();
            string OrderNo = "";
            var moInfo = DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CORDER_NO == condition)).First();

            if (moInfo == null)//如果工单为空 则查PNL表
            {

                var moInfo2 = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(a => a.CSCAN_BARCODE == condition).First();
                if (moInfo2 != null)
                {
                    OrderNo = moInfo2.CSCAN_BARCODE;//获取PNL码
                }
                else//如果PNL为空 则查SET码
                {
                    var moInfo3 = DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().Where(a => a.CBARCODE == condition).First();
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















        async Task<List<string>> GetCodeByRule(string RuleCode, int qty)
        {
            List<string> lists = new List<string>();
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst1 != null && rst1.Data.Datas != null)
                {
                    for (int i = 0; i < qty; i++)
                    {
                        var test2 = rst1.Data.Datas[i];
                        if (test2 != null)
                        {
                            lists.Add(test2.ToString());
                        }
                        else
                        {
                            lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < qty; i++)
                    {
                        lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                    }
                }
            }
            catch (Exception ex)
            {
                for (int i = 0; i < qty; i++)
                {
                    lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                }
            }
            return lists;
        }

        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }

        /// <summary>
        /// 查询不合格品处理单表信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                endTime = Convert.ToDateTime(endTime.AddDays(1).ToString("D").ToString()).AddSeconds(-1);

                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                .Where(a => (SqlFunc.IsNull(a.CNG_NO, "") + SqlFunc.IsNull(a.CLOT, "") + SqlFunc.IsNull(a.CLOT_NO, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                .Select(a => new TBL_QC_DEFECTIVE_APPLY_DATA
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    TBL_QC_SPECIAL_BUY_APPLICATION_DATA = SqlFunc.Subqueryable<TBL_QC_SPECIAL_BUY_APPLICATION_DATA>().Where(s => s.CID == a.SBA_ID).First()
                }).ToPageListAsync(pageIndex, pageSize, totalCount);

                rst.TotalRows = totalCount;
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
        /// 不合格品处理单新增  
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddDefectiveEntity(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                model.CID = YitIdHelper.NextId();
                model.CUSER_CREATED = CurrentUserName;

                var result = await DBProvider.MainDB.Insertable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 不合格品处理单审核通过
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateDefectiveEntity(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 删除不合格品处理单数据
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteData(long cid)
        {
            FunctionResult rst = new FunctionResult();
            var data = await DBProvider.MainDB.Deleteable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(x => x.CID == cid).ExecuteCommandAsync();
            if (data < 1)
            {
                rst.Success = false;
                rst.Content = "删除失败";
                return rst;
            }
            rst.Content = "删除成功";
            return rst;
        }





    }
}
