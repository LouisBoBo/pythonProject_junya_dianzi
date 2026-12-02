using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class ForgeryController : BaseRepository<TBL_SFC_WS_LOG_F>
    {
        public ForgeryController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        //web生产记录查询
        [HttpGet]
        public dynamic GetWsLog_web(long parentWcNo, long templateId, long itemNo, string moNo, string cmoLot, long wcNo, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_F, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, TBL_BD_WC,
                    TBL_NP_TEMPLATE, view_UserInfo,view_UserInfo
                    >((a, b, c, d, f, h, i, m, n) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                     JoinType.Left, a.CCHECK_USER_NAME==m.UserID,JoinType.Left,a.CEND_USER_NAME==n.UserID})
                .Where((a, b, c, d, f, h, i, m,n) => a.CSTATE == "A" && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, h,m,n) => c.CPARENT == parentWcNo)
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
                    a.CEND_TIME,
                    CEND_DISPLAY_NAME= n.UserName
                })
              // .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        public dynamic GetWsLogItem(long wsId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM_F, TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b, c) => new object[] {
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
    }
}
