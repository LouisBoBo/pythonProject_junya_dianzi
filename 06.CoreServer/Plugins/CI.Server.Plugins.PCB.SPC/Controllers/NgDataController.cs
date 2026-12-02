using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;

namespace CI.Server.Plugins.PCB.SPC
{
    /// <summary>
    /// 异常点一览服务
    /// </summary>
    [Route("api/spc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class NgDataController : BaseRepository<TBL_BD_ITEM>
    {
        public NgDataController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 单值异常点一览
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="processName"></param>
        /// <param name="wcName"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSpcNgDatas(string condition, string processName, string wcName, DateTime startDate, DateTime endDate, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var endDate1 = endDate.AddDays(1);
                int[] array = new int[] { 1, 2 };
                var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>(
                    (a, s, b, c, d, e, g, h) => new object[] {
                    JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, 
                        JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == h.CID })
                    .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, h) => h.CWC_NAME == processName)
                    .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, h) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, h) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                    .Where((a, s, b, c, d, e, g, h) => a.CIS_NG == "Y" && array.Contains(a.CTYPE) && a.CINPUT_TIME >= startDate && a.CINPUT_TIME < endDate1)
                    .Select((a, s, b, c, d, e, g, h) => new TBL_SPC_DATA_REAL
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CINPUT_VALUE = a.CVALUE,
                        CVALUE_NG_REASON = a.CNG_REASON,
                        CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                        CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                        CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                        CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                        //CPROCESS_NAME = SqlFunc.IIF(f.CPROCESS_NAME == null, "/", f.CPROCESS_NAME),
                        CWC_NAME = g.CWC_NAME,
                        CWORKSHOP = h.CWC_NAME,
                    }).OrderBy(a => a.CINPUT_TIME, OrderByType.Desc).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 单值原因分析
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateNgDatas(TBL_SPC_DATA_REAL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SPC_DATA_REAL entity = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(a => a.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = true;
                    rst.Content = "记录不存在，请刷新后重试！";
                    return rst;
                }
                entity.CUSER_MODIFIED = CurrentUserName;
                entity.CDATETIME_MODIFIED = DateTime.Now;
                entity.CREASON_ANALYSIS = model.CREASON_ANALYSIS;
                entity.CREDRESS_MEASURE = model.CREDRESS_MEASURE;
                entity.CCRAFT_AUDIT_TIME = null;
                entity.CCRAFT_AUDIT_MAN = null;
                entity.CCRAFT_AUDIT_STATUS = null;
                entity.CIPQA_AUDIT_TIME = null;
                entity.CIPQA_AUDIT_MAN = null;
                entity.CIPQA_AUDIT_STATUS = null;
                entity.CQA_AUDIT_TIME = null;
                entity.CQA_AUDIT_MAN = null;
                entity.CQA_AUDIT_STATUS = null;
                entity.CQUALITY_AUDIT_TIME = null;
                entity.CQUALITY_AUDIT_MAN = null;
                entity.CQUALITY_AUDIT_STATUS = null;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_REAL>(entity).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = true;
                    rst.Content = "更新数据到数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 单值异常点审核数据查询
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dataType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="processName"></param>
        /// <param name="wcName"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSpcNgDatasUnAudit(int type, int dataType, int pageIndex, int pageSize, string processName, string wcName, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //工艺经理待审核数据
                if (type == 1)
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC_FAKE, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                         .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CCRAFT_AUDIT_TIME) && !SqlFunc.IsNullOrEmpty(a.CREASON_ANALYSIS))
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                         .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CCRAFT_AUDIT_TIME) && !SqlFunc.IsNullOrEmpty(a.CREASON_ANALYSIS))
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                //IPQA待审核数据
                else if (type == 2)
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC_FAKE, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                        JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                            .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CIPQA_AUDIT_TIME) && a.CCRAFT_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                        JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                            .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CIPQA_AUDIT_TIME) && a.CCRAFT_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                //品保待审核数据
                else if (type == 3)
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC_FAKE, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CQA_AUDIT_TIME) && a.CIPQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CQA_AUDIT_TIME) && a.CIPQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                //品质待审核数据
                else
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC_FAKE, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                              .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CQUALITY_AUDIT_TIME) && a.CQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                              .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "IMR_CHART" && SqlFunc.IsNullOrEmpty(a.CQUALITY_AUDIT_TIME) && a.CQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                rst.TotalRows = totalCount;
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
        /// 单值异常点审核数据提交
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AuditNgDatas(AuditData model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string userName = CurrentUserName;
                DateTime dt = DateTime.Now;
                if (model.dataType == 2)
                {
                    //假数据
                    var datas = DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE>().Where(x => model.ids.Contains(x.CID)).ToList();
                    if (datas.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "系统中找不到数据！";
                        return rst;
                    }
                    if (model.type == 1)
                    {
                        foreach (var data in datas)
                        {
                            data.CCRAFT_AUDIT_MAN = userName;
                            data.CCRAFT_AUDIT_STATUS = model.status;
                            data.CCRAFT_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 2)
                    {
                        foreach (var data in datas)
                        {
                            data.CIPQA_AUDIT_MAN = userName;
                            data.CIPQA_AUDIT_STATUS = model.status;
                            data.CIPQA_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 3)
                    {
                        foreach (var data in datas)
                        {
                            data.CQA_AUDIT_MAN = userName;
                            data.CQA_AUDIT_STATUS = model.status;
                            data.CQA_AUDIT_TIME = dt;
                        }
                    }
                    else
                    {
                        foreach (var data in datas)
                        {
                            data.CQUALITY_AUDIT_MAN = userName;
                            data.CQUALITY_AUDIT_STATUS = model.status;
                            data.CQUALITY_AUDIT_TIME = dt;
                        }
                    }
                    var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_FAKE>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "更新数据库数据，审核失败！";
                        return rst;
                    }
                }
                else
                {
                    //真数据
                    var datas = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(x => model.ids.Contains(x.CID)).ToList();
                    if (datas.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "系统中找不到数据！";
                        return rst;
                    }
                    if (model.type == 1)
                    {
                        foreach (var data in datas)
                        {
                            data.CCRAFT_AUDIT_MAN = userName;
                            data.CCRAFT_AUDIT_STATUS = model.status;
                            data.CCRAFT_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 2)
                    {
                        foreach (var data in datas)
                        {
                            data.CIPQA_AUDIT_MAN = userName;
                            data.CIPQA_AUDIT_STATUS = model.status;
                            data.CIPQA_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 3)
                    {
                        foreach (var data in datas)
                        {
                            data.CQA_AUDIT_MAN = userName;
                            data.CQA_AUDIT_STATUS = model.status;
                            data.CQA_AUDIT_TIME = dt;
                        }
                    }
                    else
                    {
                        foreach (var data in datas)
                        {
                            data.CQUALITY_AUDIT_MAN = userName;
                            data.CQUALITY_AUDIT_STATUS = model.status;
                            data.CQUALITY_AUDIT_TIME = dt;
                        }
                    }
                    var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_REAL>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "更新数据库数据，审核失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = $"审核成功！审核人:{userName}";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 均值异常点一览
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="processName"></param>
        /// <param name="wcName"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSpcNgDatas1(string condition, string processName, string wcName, DateTime startDate, DateTime endDate, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var endDate1 = endDate.AddDays(1);
                int[] array = new int[] { 3, 4 };
                var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_WC>(
                    (a, s, b, c, d, e, f, g, h) => new object[] {
                    JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CPROCESS_ID == f.CID,
                        JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == h.CID })
                    .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, f, g, h) => h.CWC_NAME == processName)
                    .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, f, g, h) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, f, g, h) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                    .Where((a, s, b, c, d, e, f, g, h) => a.CIS_NG == "Y" && array.Contains(a.CTYPE) && a.CINPUT_TIME >= startDate && a.CINPUT_TIME < endDate1)
                    .Select((a, s, b, c, d, e, f, g, h) => new TBL_SPC_DATA_REAL
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CINPUT_VALUE = a.CVALUE,
                        CVALUE_NG_REASON = a.CNG_REASON,
                        CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                        CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                        CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                        CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                        CPROCESS_NAME = SqlFunc.IIF(f.CPROCESS_NAME == null, "/", f.CPROCESS_NAME),
                        CWC_NAME = g.CWC_NAME,
                        CWORKSHOP = h.CWC_NAME
                    }).OrderBy(a => a.CINPUT_TIME, OrderByType.Desc).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 均值原因分析
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateNgDatas1(TBL_SPC_DATA_REAL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SPC_DATA_REAL entity = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(a => a.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = true;
                    rst.Content = "记录不存在，请刷新后重试！";
                    return rst;
                }
                entity.CUSER_MODIFIED = CurrentUserName;
                entity.CDATETIME_MODIFIED = DateTime.Now;
                entity.CREASON_ANALYSIS = model.CREASON_ANALYSIS;
                entity.CREDRESS_MEASURE = model.CREDRESS_MEASURE;
                entity.CCRAFT_AUDIT_TIME = null;
                entity.CCRAFT_AUDIT_MAN = null;
                entity.CCRAFT_AUDIT_STATUS = null;
                entity.CIPQA_AUDIT_TIME = null;
                entity.CIPQA_AUDIT_MAN = null;
                entity.CIPQA_AUDIT_STATUS = null;
                entity.CQA_AUDIT_TIME = null;
                entity.CQA_AUDIT_MAN = null;
                entity.CQA_AUDIT_STATUS = null;
                entity.CQUALITY_AUDIT_TIME = null;
                entity.CQUALITY_AUDIT_MAN = null;
                entity.CQUALITY_AUDIT_STATUS = null;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_REAL>(entity).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = true;
                    rst.Content = "更新数据到数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 均值异常点审核数据查询
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dataType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="processName"></param>
        /// <param name="wcName"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSpcNgDatasUnAudit1(int type, int dataType, int pageIndex, int pageSize, string processName, string wcName, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //工艺经理待审核数据
                if (type == 1)
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CCRAFT_AUDIT_TIME) && !SqlFunc.IsNullOrEmpty(a.CREASON_ANALYSIS))
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME=s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CCRAFT_AUDIT_TIME) && !SqlFunc.IsNullOrEmpty(a.CREASON_ANALYSIS))
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                //IPQA待审核数据
                else if (type == 2)
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CIPQA_AUDIT_TIME) && a.CCRAFT_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CIPQA_AUDIT_TIME) && a.CCRAFT_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                //品保待审核数据
                else if (type == 3)
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CQA_AUDIT_TIME) && a.CIPQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                       JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                             .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CQA_AUDIT_TIME) && a.CIPQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                      .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                      {
                          CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                          CVARIABLE_NAME = s.CVARIABLE_NAME,
                          CINPUT_VALUE = a.CVALUE,
                          CVALUE_NG_REASON = a.CNG_REASON,
                          CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                          CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                          CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                          CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                          CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                          CWC_NAME = g.CWC_NAME
                      }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                //品质待审核数据
                else
                {
                    if (dataType == 2)
                    {
                        //假数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                      JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                               .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CQUALITY_AUDIT_TIME) && a.CQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_FAKE
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                    else
                    {
                        //真数据
                        var datas = await DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, j) => new object[] {
                      JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, 
                            JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == j.CID })
                               .Where((a, s, b, c, d, e, g, j) => a.CIS_NG == "Y" && s.CCHART_TYPE == "Xbar_R_CHART" && SqlFunc.IsNullOrEmpty(a.CQUALITY_AUDIT_TIME) && a.CQA_AUDIT_STATUS == 1)
                               .WhereIF(!string.IsNullOrEmpty(processName), (a, s, b, c, d, e, g, j) => j.CWC_NAME == processName)
                         .WhereIF(!string.IsNullOrEmpty(wcName), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                         .WhereIF(!string.IsNullOrEmpty(condition), (a, s, b, c, d, e, g, j) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                       .Select((a, s, b, c, d, e, g, j) => new TBL_SPC_DATA_REAL
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CVARIABLE_NAME = s.CVARIABLE_NAME,
                           CINPUT_VALUE = a.CVALUE,
                           CVALUE_NG_REASON = a.CNG_REASON,
                           CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                           CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                           CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                           CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                           CPROCESS_NAME = SqlFunc.IIF(j.CWC_NAME == null, "/", j.CWC_NAME),
                           CWC_NAME = g.CWC_NAME
                       }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = datas;
                    }
                }
                rst.TotalRows = totalCount;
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
        /// 均值异常点审核数据提交
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AuditNgDatas1(AuditData model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string userName = CurrentUserName;
                DateTime dt = DateTime.Now;
                if (model.dataType == 2)
                {
                    //假数据
                    var datas = DBProvider.MainDB.Queryable<TBL_SPC_DATA_FAKE>().Where(x => model.ids.Contains(x.CID)).ToList();
                    if (datas.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "系统中找不到数据！";
                        return rst;
                    }
                    if (model.type == 1)
                    {
                        foreach (var data in datas)
                        {
                            data.CCRAFT_AUDIT_MAN = userName;
                            data.CCRAFT_AUDIT_STATUS = model.status;
                            data.CCRAFT_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 2)
                    {
                        foreach (var data in datas)
                        {
                            data.CIPQA_AUDIT_MAN = userName;
                            data.CIPQA_AUDIT_STATUS = model.status;
                            data.CIPQA_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 3)
                    {
                        foreach (var data in datas)
                        {
                            data.CQA_AUDIT_MAN = userName;
                            data.CQA_AUDIT_STATUS = model.status;
                            data.CQA_AUDIT_TIME = dt;
                        }
                    }
                    else
                    {
                        foreach (var data in datas)
                        {
                            data.CQUALITY_AUDIT_MAN = userName;
                            data.CQUALITY_AUDIT_STATUS = model.status;
                            data.CQUALITY_AUDIT_TIME = dt;
                        }
                    }
                    var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_FAKE>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "更新数据库数据，审核失败！";
                        return rst;
                    }
                }
                else
                {
                    //真数据
                    var datas = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(x => model.ids.Contains(x.CID)).ToList();
                    if (datas.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "系统中找不到数据！";
                        return rst;
                    }
                    if (model.type == 1)
                    {
                        foreach (var data in datas)
                        {
                            data.CCRAFT_AUDIT_MAN = userName;
                            data.CCRAFT_AUDIT_STATUS = model.status;
                            data.CCRAFT_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 2)
                    {
                        foreach (var data in datas)
                        {
                            data.CIPQA_AUDIT_MAN = userName;
                            data.CIPQA_AUDIT_STATUS = model.status;
                            data.CIPQA_AUDIT_TIME = dt;
                        }
                    }
                    else if (model.type == 3)
                    {
                        foreach (var data in datas)
                        {
                            data.CQA_AUDIT_MAN = userName;
                            data.CQA_AUDIT_STATUS = model.status;
                            data.CQA_AUDIT_TIME = dt;
                        }
                    }
                    else
                    {
                        foreach (var data in datas)
                        {
                            data.CQUALITY_AUDIT_MAN = userName;
                            data.CQUALITY_AUDIT_STATUS = model.status;
                            data.CQUALITY_AUDIT_TIME = dt;
                        }
                    }
                    var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_REAL>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "更新数据库数据，审核失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = $"审核成功！审核人:{userName}";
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
