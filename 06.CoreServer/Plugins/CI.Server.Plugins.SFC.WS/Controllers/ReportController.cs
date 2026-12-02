using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Spire.Doc.Documents;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class ReportController : BaseRepository<TBL_SFC_WS_LOG>
    {
        public ReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// APP生产记录查询报表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLog(long parentWcNo, long wcId, string itemNo, string moNo, string cmoLot, long templateId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, view_UserInfo, TBL_BD_WC, TBL_NP_TEMPLATE, TBL_MO
                    >((a, b, c, d, f, g, h, i, j) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID, JoinType.Left,  a.CEND_USER_NAME==g.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID, JoinType.Left,a.CSCAN_BARCODE == j.CORDER_NO})
                .With(SqlWith.NoLock)
                .Where((a, b, c, d, f, g, h) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, g, h) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, g, h) => a.CTEMPLATE_ID == templateId)
                .WhereIF(wcId != 0, (a, b, c, d, f, g, h) => a.CWC_ID == wcId)
                .WhereIF(itemNo != "", (a, b, c, d, f, g, h) => (SqlFunc.IsNull(d.CITEM_NO, "")).Contains(itemNo))
                .WhereIF(moNo != "", (a, b, c, d, f, g, h) => a.CSCAN_BARCODE.Contains(moNo))
                .WhereIF(cmoLot != "", (a, b, c, d, f, g, h, i, j) => (SqlFunc.IsNull(j.CMO_LOT, "")).Contains(cmoLot))
                .OrderBy((a, b, c, d, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, d, f, g, h, i, j) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    a.CSTART_USER_NAME,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CEND_DISPLAY_NAME = g.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = j.CMO_LOT,
                    a.CWC_ID
                })
                .ToOffsetPage(pageIndex, pageSize, ref totalCount);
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
        /// APP生产记录查询报表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLogJYDZ(long parentWcNo, long wcId, string itemNo, string moNo, string cmoLot, long templateId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, view_UserInfo, TBL_BD_WC, TBL_NP_TEMPLATE, TBL_MO
                    >((a, b, c, d, f, g, h, i, j) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID, JoinType.Left,  a.CEND_USER_NAME==g.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID, JoinType.Left,a.CSCAN_BARCODE == j.CORDER_NO})
                .With(SqlWith.NoLock)
                .Where((a, b, c, d, f, g, h) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, g, h) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, g, h) => a.CTEMPLATE_ID == templateId)
                .WhereIF(wcId != 0, (a, b, c, d, f, g, h) => a.CWC_ID == wcId)
                .WhereIF(itemNo != "", (a, b, c, d, f, g, h) => (SqlFunc.IsNull(d.CITEM_NO, "")).Contains(itemNo))
                .WhereIF(moNo != "", (a, b, c, d, f, g, h) => a.CSCAN_BARCODE.Contains(moNo))
                .WhereIF(cmoLot != "", (a, b, c, d, f, g, h, i, j) => (SqlFunc.IsNull(j.CMO_LOT, "")).Contains(cmoLot))
                .OrderBy((a, b, c, d, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, d, f, g, h, i, j) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    a.CSTART_USER_NAME,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CEND_DISPLAY_NAME = g.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = j.CMO_LOT,
                    a.CWC_ID,
                    a.BOARD_TYPE,
                    j.CUST_CODE
                })
                .ToOffsetPage(pageIndex, pageSize, ref totalCount);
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

        [HttpGet]
        public dynamic GetWsLogNoOrderNo(long parentWcNo, long wcId, string itemNo, string moNo, string cmoLot, long templateId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, view_UserInfo, TBL_BD_WC, TBL_NP_TEMPLATE, TBL_MO
                    >((a, b, c, d, f, g, h, i, j) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID, JoinType.Left,  a.CEND_USER_NAME==g.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID, JoinType.Left,a.CSCAN_BARCODE == j.CORDER_NO})
                .With(SqlWith.NoLock)
                .Where((a, b, c, d, f, g, h) => a.CSTATE == "A" && (a.CMO_LOT == null || a.CMO_LOT == "") && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, g, h) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, g, h) => a.CTEMPLATE_ID == templateId)
                .WhereIF(wcId != 0, (a, b, c, d, f, g, h) => a.CWC_ID == wcId)
                .WhereIF(itemNo != "", (a, b, c, d, f, g, h) => (SqlFunc.IsNull(d.CITEM_NO, "")).Contains(itemNo))
                .WhereIF(moNo != "", (a, b, c, d, f, g, h) => a.CSCAN_BARCODE.Contains(moNo))
                .WhereIF(cmoLot != "", (a, b, c, d, f, g, h, i, j) => (SqlFunc.IsNull(j.CMO_LOT, "")).Contains(cmoLot))
                .OrderBy((a, b, c, d, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, d, f, g, h, i, j) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    a.CSTART_USER_NAME,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CEND_DISPLAY_NAME = g.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = j.CMO_LOT,
                    a.CWC_ID
                })
                .ToOffsetPage(pageIndex, pageSize, ref totalCount);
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
        /// web生产记录查询
        /// </summary>
        /// <param name="parentWcNo"></param>
        /// <param name="templateId"></param>
        /// <param name="itemNo"></param>
        /// <param name="moNo"></param>
        /// <param name="cmoLot"></param>
        /// <param name="wcNo"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLog_web(long parentWcNo, long templateId, long itemNo, string moNo, string cmoLot, long wcNo, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, TBL_BD_WC,
                    TBL_NP_TEMPLATE, view_UserInfo, view_UserInfo
                    >((a, b, c, d, f, h, i, m, n) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  (a.CSTART_USER_NAME==f.UserID && a.CSTART_USER_NAME!=null),JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                     JoinType.Left, (a.CCHECK_USER_NAME==m.UserID && a.CCHECK_USER_NAME!=null),JoinType.Left,a.CEND_USER_NAME==n.UserID})
                .Where((a, b, c, d, f, h, i, m, n) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, h, i, m, n) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, h, i, m, n) => a.CTEMPLATE_ID == templateId)
                .WhereIF(moNo != "", (a, b, c, d, f, h, i, m, n) => a.CSCAN_BARCODE == moNo)
                .WhereIF(itemNo != 0, (a, b, c, d, f, h, i, m, n) => a.CITEM_ID == itemNo)
                .WhereIF(cmoLot != "", (a, b, c, d, f, h, i, m, n) => a.CMO_LOT == cmoLot)
                .WhereIF(wcNo != 0, (a, b, c, d, f, h, i, m, n) => a.CWC_ID == wcNo)
                 .OrderBy((a, b, c, d, f, h, i, m, n) => a.CSTART_TIME, OrderByType.Desc)
                .Select((a, b, c, d, f, h, i, m, n) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.UserName,
                    CEND_DISPLAY_NAME = n.UserName,
                    a.CEND_TIME,
                    CUNIT = SqlFunc.IsNull(a.CUNIT, "")
                })
                .ToPageList(pageIndex, pageSize, ref totalCount);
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
        [HttpGet]
        public dynamic GetWsLogExport(long parentWcNo, long templateId, long itemNo, string moNo, string cmoLot, long wcNo, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, TBL_BD_WC,
                    TBL_NP_TEMPLATE, view_UserInfo
                    >((a, b, c, d, f, h, i, m) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                     JoinType.Left, a.CCHECK_USER_NAME==m.UserID})
                .Where((a, b, c, d, f, h, i, m) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, h) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, h, i, m) => a.CTEMPLATE_ID == templateId)
                .WhereIF(moNo != "", (a, b, c, d, f, h, i, m) => a.CSCAN_BARCODE == moNo)
                .WhereIF(itemNo != 0, (a, b, c, d, f, h, i, m) => a.CITEM_ID == itemNo)
                .WhereIF(cmoLot != "", (a, b, c, d, f, h, i, m) => a.CMO_LOT == cmoLot)
                .WhereIF(wcNo != 0, (a, b, c, d, f, h, i, m) => a.CWC_ID == wcNo)
                 .OrderBy((a, b, c, d, f, h, i, m) => a.CSTART_TIME, OrderByType.Desc)
                .Select((a, b, c, d, f, h, i, m) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.UserName
                }).ToList();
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
        /// 生产记录修改查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEditData(long parentWcNo, long templateId, long itemNo, string moNo, string cmoLot, long wcNo, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, TBL_BD_WC,
                    TBL_NP_TEMPLATE, TBL_MO, view_UserInfo, view_UserInfo
                    >((a, b, c, d, f, h, i, j, m, n) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID, JoinType.Left,a.CSCAN_BARCODE == j.CORDER_NO,
                     JoinType.Left, a.CCHECK_USER_NAME==m.UserID,JoinType.Left, a.CEND_USER_NAME==n.UserID})
                .Where((a, b, c, d, f, h, i, j, m, n) => a.CSTATE == "A" && a.CSTATUS == 0 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, h, i, j, m, n) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, h, i, j, m, n) => a.CTEMPLATE_ID == templateId)
                .WhereIF(moNo != "", (a, b, c, d, f, h, i, j, m, n) => a.CSCAN_BARCODE == moNo)
                .WhereIF(itemNo != 0, (a, b, c, d, f, h, i, j, m, n) => a.CITEM_ID == itemNo)
                .WhereIF(cmoLot != "", (a, b, c, d, f, h, i, j, m, n) => j.CMO_LOT == cmoLot)
                .WhereIF(wcNo != 0, (a, b, c, d, f, h, i, j, m, n) => a.CWC_ID == wcNo)
                 .OrderBy((a, b, c, d, f, h, i, j, m, n) => a.CSTART_TIME, OrderByType.Desc)
                .Select((a, b, c, d, f, h, i, j, m, n) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    a.CWC_ID,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = j.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.UserName,
                    a.CEND_TIME,
                    CEND_DISPLAY_NAME = n.UserName
                })
                .ToOffsetPage(pageIndex, pageSize, ref totalCount);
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
        /// 生产记录项目
        /// </summary>
        /// <param name="wsId"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLogItem(long wsId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM, TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b, c) => new object[] {
                JoinType.Left, a.CTEMPLATE_ITEM_CODE==b.CTEMPLATE_ITEM_CODE ,JoinType.Left, b.CCHECK_CONTENT==c.CID})
                    .Where((a, b, c) => a.CWS_LOG_ID == wsId)
                    .Select((a, b, c) => new
                    {
                        a.CID,
                        a.CWS_LOG_ID,
                        a.CTEMPLATE_ITEM_CODE,
                        a.CTEMPLATE_ITEM_NAME,
                        a.CTEMPLATE_ITEM_DESC,
                        a.CSEQ,
                        a.CTEMPLATE_ITEM_TAG,
                        a.CSTANDARD_VALUE,
                        a.CUNIT,
                        a.CSTANDARD_MIN_VALUE,
                        a.CSTANDARD_MAX_VALUE,
                        a.CALARM_MIN_VALUE,
                        a.CALARM_MAX_VALUE,
                        a.CINPUT_VALUE,
                        a.CRESULT,
                        b.CINPUT_TYPE,
                        b.CSTANDARD_VALUE_TYPE,
                        b.CIS_SHOW_STANDARD,
                        b.CDEFAULT_VALUE_TYPE,
                        b.CDEFAULT_VALUE,
                        b.CLIST_SOURCE_TYPE,
                        b.CLIST_SOURCE,
                        b.CIS_MUST,
                        b.CIS_CHECK_RESULT,
                        b.CCHECK_WAY,
                        c.CREGEX_NAME,
                    })
                .OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpGet]
        public dynamic GetWsLogItemGroup(long wsId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM>()
                    .Where(a => a.CWS_LOG_ID == wsId)
                .OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToList();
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
        /// 生产记录统计报表
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="templateName"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateReport(long processId, string templateName, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_NP_TEMPLATE>((a, b, c) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CTEMPLATE_ID==c.CID   })
                .Where((a, b) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                .WhereIF(templateName != "", (a, b, c) => (SqlFunc.IsNull(c.CTEMPLATE_NAME, "")).Contains(templateName))
                .GroupBy((a, b, c) => new { a.CTEMPLATE_ID, c.CTEMPLATE_NAME, a.CPROCESS_ID, b.CPROCESS_NAME })
                .Select((a, b, c) => new
                {
                    a.CTEMPLATE_ID,
                    c.CTEMPLATE_NAME,
                    a.CPROCESS_ID,
                    b.CPROCESS_NAME,
                    NUMBER = SqlFunc.AggregateCount(1),
                    SUM_NUMBER = SqlFunc.AggregateSum(a.CWORK_NUMBER)
                })
                .ToPageList(pageIndex, pageSize, ref totalCount);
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
        /// 生产记录统计报表详情
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="templateId"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateReportDtl(long processId, long templateId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM>((a, b, c, d) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID   })
                .Where((a, b) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt && a.CPROCESS_ID == processId
                && a.CTEMPLATE_ID == templateId)
                .Select((a, b, c, d) => new TBL_SFC_WS_LOG
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO
                })
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Asc)
                .ToPageList(pageIndex, pageSize, ref totalCount);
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
        /// 生产记录报表 - 行转列
        /// </summary>
        /// <param name="parentWcNo"></param>
        /// <param name="templateId"></param>
        /// <param name="cmoLot"></param>
        /// <param name="itemNo"></param>
        /// <param name="wcNo"></param>
        /// <param name="customerCode"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLogAll(string parentWcNo, string templateId, string cmoLot, string itemNo, string wcNo, string customerCode, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@templateId", templateId);
                var p2 = new SugarParameter("@parentWcNo", parentWcNo);
                var p3 = new SugarParameter("@cmoLot", cmoLot);
                var pa = new SugarParameter("@itemNo", itemNo);
                var pb = new SugarParameter("@wcNo", wcNo);
                var pc = new SugarParameter("@customerCode", customerCode);
                var p4 = new SugarParameter("@startDt", startDt);
                var p5 = new SugarParameter("@endDt", endDt);
                var p6 = new SugarParameter("@pageIndex", pageIndex);
                var p7 = new SugarParameter("@pageSize", pageSize);
                var p8 = new SugarParameter("@totalCount", 0, true);//设置为output
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_LOG_NEW", p1, p2, p3, pa, pb, pc, p4, p5, p6, p7, p8);//返回dt

                if (p8.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p8.Value);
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

        //获取模板下拉框
        //SELECT C.CID,C.CTEMPLATE_NAME FROM TBL_NP_TEMPLATE C
        [HttpGet]
        public dynamic GetWsTemplate(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_TYPE>((a, b) => new object[]{
                    JoinType.Left,a.CTEMPLATE_TYPE_ID == b.CID
                })
                .Where((a, b) => a.CTEMPLATE_NAME.Contains(condition) && b.CTEMPLATE_TYPE_CODE == "WS")
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    CTEMPLATE_NAME = a.CTEMPLATE_NAME
                }).Take(number).ToList();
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
        /// 车间下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsWc(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "WORKSHOP" && (a.CWC_NO + a.CWC_NAME).Contains(condition))
                    .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                    .Select((a, b) => new
                    {
                        CPARENT_WC_ID = a.CID,
                        Code = a.CWC_NO,
                        Name = a.CWC_NAME
                    }).Take(number).ToList();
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
        /// 通过车间获取设备
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetMachineDataByWc(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC>((a, b) => new object[] {
                JoinType.Inner, a.CPARENT==b.CID})
                .Where((a, b) => (a.CWC_NO + b.CWC_NAME).Contains(condition) && b.CWC_NO == wcNo)
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select((a, b) => new
                {
                    a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToList();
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
        /// 通过车间联动模板
        /// </summary>
        /// <param name="parentWcNo"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWcTemplate(string parentWcNo, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC, TBL_BD_WC, TBL_SFC_WS_LOG_ITEM, TBL_NP_TEMPLATE>((A, C, F, E, Y) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID,JoinType.Left,C.CPARENT== F.CID,JoinType.Left,A.CID == E.CWS_LOG_ID,JoinType.Left,A.CTEMPLATE_ID == Y.CID})
                  .Where((A, C, F, E, Y) => F.CWC_NO == parentWcNo)
                .GroupBy((A, C, F, E, Y) => new { A.CTEMPLATE_ID, Y.CTEMPLATE_NAME })
               .OrderBy((A, C, F, E, Y) => A.CTEMPLATE_ID, OrderByType.Asc)
                .Select((A, C, F, E, Y) => new
                {
                    CTEMPLATE_ID = A.CTEMPLATE_ID,
                    CTEMPLATE_NAME = Y.CTEMPLATE_NAME,
                }).Take(number).ToList();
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
        /// 通过车间联动设备
        /// </summary>
        /// <param name="parentWcNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWcEquipment(string parentWcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC, TBL_BD_WC, TBL_SFC_WS_LOG_ITEM>((A, C, F, E) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID,JoinType.Left,C.CPARENT== F.CID,JoinType.Left,A.CID == E.CWS_LOG_ID})
                 .Where((A, C, F, E) => F.CWC_NO == parentWcNo)
                .GroupBy((A, C, F, E) => new { A.CWC_ID, C.CWC_NO, C.CWC_NAME })
               .OrderBy((A, C, F, E) => A.CWC_ID, OrderByType.Asc)
                .Select((A, C, F, E) => new
                {
                    CWC_ID = A.CWC_ID,
                    CWC_NO = C.CWC_NO,
                    CWC_NAME = C.CWC_NAME
                }).ToList();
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
        /// 通过车间联动模板
        /// </summary>
        /// <param name="parentWcId"></param>
        /// <param name="contition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateByWc(long parentWcId, string contition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC, TBL_NP_TEMPLATE>((A, C, Y) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID,JoinType.Left,A.CTEMPLATE_ID == Y.CID})
                  .Where((A, C, Y) => C.CPARENT == parentWcId && Y.CTEMPLATE_NAME.Contains(contition))
                .GroupBy((A, C, Y) => new { A.CTEMPLATE_ID, Y.CTEMPLATE_NAME })
               .OrderBy((A, C, Y) => A.CTEMPLATE_ID, OrderByType.Asc)
                .Select((A, C, Y) => new
                {
                    CTEMPLATE_ID = A.CTEMPLATE_ID,
                    CTEMPLATE_NAME = Y.CTEMPLATE_NAME,
                }).ToList();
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
        /// 通过车间联动设备
        /// </summary>
        /// <param name="parentWcId"></param>
        /// <param name="contition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetDataByWc(long parentWcId, string contition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC>((A, C) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID})
                 .WhereIF(contition != "", (A, C) => (C.CWC_NO + C.CWC_NAME).Contains(contition))
                 .Where((A, C) => C.CPARENT == parentWcId)
                .GroupBy((A, C) => new { A.CWC_ID, C.CWC_NO, C.CWC_NAME })
               .OrderBy((A, C) => A.CWC_ID, OrderByType.Asc)
                .Select((A, C) => new
                {
                    CWC_ID = A.CWC_ID,
                    CWC_NO = C.CWC_NO,
                    CWC_NAME = C.CWC_NAME
                }).ToList();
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
        /// 钢片点数统计
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetSheetTotal(string wcNo, DateTime startDt, DateTime endDt, int totalCount)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_SFC_WS_LOG_NEW_720] '{wcNo}','{startDt}','{endDt}','{totalCount}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// PI点数统计
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetPITotal(string wcNo, DateTime startDt, DateTime endDt, int totalCount)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_SFC_WS_LOG_NEW_721] '{wcNo}','{startDt}','{endDt}','{totalCount}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetData(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC>((A, C) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID})
                 .WhereIF(condition != "", (A, C) => (C.CWC_NO + C.CWC_NAME).Contains(condition))
                 .Where((A, C) => C.CPARENT == 5823406129348613)//只搜索制三装配
                .GroupBy((A, C) => new { A.CWC_ID, C.CWC_NO, C.CWC_NAME, C.CPARENT })
               .OrderBy((A, C) => A.CWC_ID, OrderByType.Asc)
                .Select((A, C) => new
                {
                    CPARENT_WC_ID = C.CPARENT,
                    CWC_ID = A.CWC_ID,
                    CWC_NO = C.CWC_NO,
                    CWC_NAME = C.CWC_NAME
                }).Take(number).ToList();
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
        /// 只获取类型为设备的工作中心
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEquipmentDatas(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "EQUIPMENT" && (a.CWC_NO + a.CWC_NAME).Contains(condition))
                    .OrderBy((a, b) => a.CWC_NO, OrderByType.Asc)
                    .Select((a, b) => new
                    {
                        CWC_ID = a.CID,
                        a.CWC_NAME
                    }).Take(number).ToList();
                rst.Datas = datas;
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
        /// 生产记录报表：产品下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetItems(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //var datas = DBProvider.MainDB.Ado.GetDataTable($@"select top({number}) a.CITEM_ID,b.CITEM_NO from TBL_SFC_WS_LOG as a inner join TBL_BD_ITEM as b on a.CITEM_ID=b.CID where b.CITEM_NO like '%{condition}%' group by a.CITEM_ID,b.CITEM_NO");
                var datas = DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .Where(a => a.CSTATE == "A" && a.CITEM_SOURCE == "M")
                    .WhereIF(condition != "", a => SqlFunc.IsNull(a.CITEM_NAME, "").Contains(condition))
                    .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
                    .Select(a => new
                    {
                        CITEM_ID = a.CID,
                        a.CITEM_NO
                    }).Take(number).ToList();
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
        [HttpGet]
        public dynamic GetMos(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //var datas = DBProvider.MainDB.Ado.GetDataTable($@"select top({number}) CSCAN_BARCODE from TBL_SFC_WS_LOG where CSCAN_BARCODE like '%{condition}%' group by CSCAN_BARCODE");
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"SELECT * FROM (
                            select  top({number}) CSCAN_BARCODE from TBL_SFC_WS_LOG where CSCAN_BARCODE like '%{condition}%' 
                            order by CSTART_TIME DESC)T GROUP BY CSCAN_BARCODE");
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

        [HttpGet]
        public dynamic GetLotNoByItemId(long itemId,string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //var datas = DBProvider.MainDB.Ado.GetDataTable($@"select top({number}) CSCAN_BARCODE from TBL_SFC_WS_LOG where CSCAN_BARCODE like '%{condition}%' group by CSCAN_BARCODE");
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"select  top({number}) CORDER_NO from tbl_mo where CITEM_ID={itemId} AND  CORDER_NO like '%{condition}%' 
                            order by CID desc");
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
        /// 设备点检统计主表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="CSHIFT"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWSLogInfo(string condition, string CSHIFT)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"SELECT T.CWC_NAME,T.CPROCESS_NAME,CSHIFT,COUNT(1) SumCount FROM (
                            SELECT ISNULL(e.CWC_NAME,d.CWC_NAME)CWC_NAME,b.CPROCESS_NO,b.CPROCESS_NAME,a.CSHIFT,
                             CONVERT(VARCHAR(10),a.CSTART_TIME,120) CSTART_TIME
                            FROM dbo.TBL_SFC_WS_LOG a LEFT JOIN dbo.TBL_BD_PROCESS b ON a.CPROCESS_ID=b.CID
                            LEFT JOIN dbo.TBL_NP_TEMPLATE c ON a.CTEMPLATE_ID=c.CID
                            LEFT JOIN dbo.TBL_BD_WC d ON a.CWC_ID=d.CID
                            LEFT JOIN dbo.TBL_BD_WC e ON d.CPARENT=e.CID 
                            )T
                            WHERE T.CWC_NAME IS NOT NULL 
                            AND (T.CWC_NAME + T.CPROCESS_NAME) like '%{condition}%' 

                            AND T.CSHIFT like '%{CSHIFT}%' ");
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
        /// web生产记录查询
        /// </summary>
        /// <param name="parentWcNo"></param>
        /// <param name="templateId"></param>
        /// <param name="itemNo"></param>
        /// <param name="moNo"></param>
        /// <param name="cmoLot"></param>
        /// <param name="wcNo"></param>
       /// <param name="Cust_Code"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLog_webJYDZ(long parentWcNo, long templateId, long itemNo, string moNo, string cmoLot, long wcNo,string Cust_Code, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, TBL_BD_WC,
                    TBL_NP_TEMPLATE, view_UserInfo, view_UserInfo,TBL_MO
                    >((a, b, c, d, f, h, i, m, n,o) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  (a.CSTART_USER_NAME==f.UserID && a.CSTART_USER_NAME!=null),JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                     JoinType.Left, (a.CCHECK_USER_NAME==m.UserID && a.CCHECK_USER_NAME!=null),JoinType.Left,a.CEND_USER_NAME==n.UserID,JoinType.Left,a.CSCAN_BARCODE==o.CORDER_NO})
                .Where((a, b, c, d, f, h, i, m, n) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, h, i, m, n) => c.CPARENT == parentWcNo)
                .WhereIF(templateId != 0, (a, b, c, d, f, h, i, m, n) => a.CTEMPLATE_ID == templateId)
                .WhereIF(moNo != "", (a, b, c, d, f, h, i, m, n) => a.CSCAN_BARCODE == moNo)
                .WhereIF(itemNo != 0, (a, b, c, d, f, h, i, m, n) => a.CITEM_ID == itemNo)
                .WhereIF(cmoLot != "", (a, b, c, d, f, h, i, m, n) => a.CMO_LOT == cmoLot)
                .WhereIF(wcNo != 0, (a, b, c, d, f, h, i, m, n) => a.CWC_ID == wcNo)
                 .WhereIF(Cust_Code != "", (a, b, c, d, f, h, i, m, n,o) =>  o.CUST_CODE== Cust_Code)
                 .OrderBy((a, b, c, d, f, h, i, m, n) => a.CSTART_TIME, OrderByType.Desc)
                .Select((a, b, c, d, f, h, i, m, n,o) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.UserName,
                    CEND_DISPLAY_NAME = n.UserName,
                    a.CEND_TIME,
                    CUNIT = SqlFunc.IsNull(a.CUNIT, ""),
                    o.CUST_CODE,
                    a.BOARD_TYPE
                })
                .ToPageList(pageIndex, pageSize, ref totalCount);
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
        /// 主表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="CSHIFT"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWSLogMain(string condition, string CSHIFT,DateTime startTime, DateTime endTime)
        {
            //DateTime Stime =Convert.ToDateTime(startTime.ToString("yyyy-MM-dd")+" 00:00");
            //DateTime Etime = Convert.ToDateTime(endTime.ToString("yyyy-MM-dd") + " 23:59");
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"SELECT T.CID,T.CPROCESSID,T.CWC_NAME,T.CPROCESS_NAME,CSHIFT,COUNT(1) SumCount FROM (
                            SELECT e.CID,b.CID CPROCESSID,ISNULL(e.CWC_NAME,d.CWC_NAME)CWC_NAME,b.CPROCESS_NO,b.CPROCESS_NAME,a.CSHIFT,
                             CONVERT(VARCHAR(10),a.CSTART_TIME,120) CSTART_TIME
                            FROM dbo.TBL_SFC_WS_LOG a LEFT JOIN dbo.TBL_BD_PROCESS b ON a.CPROCESS_ID=b.CID
                            LEFT JOIN dbo.TBL_NP_TEMPLATE c ON a.CTEMPLATE_ID=c.CID
                            LEFT JOIN dbo.TBL_BD_WC d ON a.CWC_ID=d.CID
                            LEFT JOIN dbo.TBL_BD_WC e ON d.CPARENT=e.CID 
                               WHERE a.CDATETIME_CREATED BETWEEN '{startTime}' AND '{endTime}'
                            )T
                            WHERE T.CWC_NAME IS NOT NULL 
                            AND (T.CWC_NAME + T.CPROCESS_NAME) like '%{condition}%' 
                            AND T.CSHIFT like '%{CSHIFT}%'  GROUP BY T.CID,T.CPROCESSID,T.CWC_NAME,T.CPROCESS_NAME,CSHIFT
                            ORDER BY T.CWC_NAME ");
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
        /// 明细
        /// </summary>
        /// <param name="CWC_ID"></param>
        /// <param name="CPROCESS_ID"></param>
        /// <param name="CSHIFT"></param>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWSLogDtl(long CWC_ID, long CPROCESS_ID, string CSHIFT,string condition,DateTime startTime,DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@CPROCESS_ID", CPROCESS_ID);
                var p2 = new SugarParameter("@CWC_ID", CWC_ID);
                var p3 = new SugarParameter("@CSHIFT", CSHIFT);
                var p3_1 = new SugarParameter("@condition", condition);
                var p3_2 = new SugarParameter("@startTime", startTime);
                var p3_3 = new SugarParameter("@endTime", endTime);
                var p4 = new SugarParameter("@pageIndex", pageIndex);
                var p5 = new SugarParameter("@pageSize", pageSize);
                var p6 = new SugarParameter("@TOTAL_ROWS", "0", true);
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetWSLogDtl", p1, p2, p3, p3_1,p3_2,p3_3, p4, p5, p6);

                rst.Datas = page;
                rst.TotalRows = Convert.ToInt32(p6.Value);
            }
            catch (Exception)
            {

                throw;
            }
            return rst;
        }

    }
}
