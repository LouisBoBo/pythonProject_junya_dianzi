using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class WorkCheckController : BaseRepository<TBL_SFC_WS_LOG>
    {
        public WorkCheckController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 生产记录确认查询
        /// </summary>
        /// <returns></returns>
        /// 0414增加模板、流程卡号搜索
        [HttpGet]
        public dynamic GetCheckWsLog(long parentWcNo, long wcId, string itemNo, string moNo, long templateId, string cmoLot, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, view_UserInfo, view_UserInfo,
                    TBL_BD_WC, TBL_NP_TEMPLATE, TBL_MO>((a, b, c, d, f, g, h, i, j) => new object[] {
                        JoinType.Left,  a.CPROCESS_ID==b.CID, JoinType.Left,  a.CWC_ID==c.CID,JoinType.Left,  a.CITEM_ID==d.CID,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID, JoinType.Left,  a.CEND_USER_NAME==g.UserID,JoinType.Left,c.CPARENT == h.CID,
                    JoinType.Left,a.CTEMPLATE_ID == i.CID, JoinType.Left,a.CSCAN_BARCODE == j.CORDER_NO})
                .Where((a, b, c, d, f, g, h, i, j) => a.CSTATE == "A" && a.CSTATUS == 0 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .WhereIF(parentWcNo != 0, (a, b, c, d, f, g, h, i, j) => c.CPARENT == parentWcNo)
                .WhereIF(wcId != 0, (a, b, c, d, f, g, h, i, j) => a.CWC_ID == wcId)
                .WhereIF(itemNo != "", (a, b, c, d, f, g, h, i, j) => (SqlFunc.IsNull(d.CITEM_NO, "")).Contains(itemNo))
                .WhereIF(moNo != "", (a, b, c, d, f, g, h, i, j) => a.CSCAN_BARCODE.Contains(moNo))
                .WhereIF(templateId != 0, (a, b, c, d, f, g, h, i, j) => a.CTEMPLATE_ID == templateId)
                .WhereIF(cmoLot != "", (a, b, c, d, f, g, h, i, j) => (SqlFunc.IsNull(j.CMO_LOT, "")).Contains(cmoLot))
                 .OrderBy((a, b, c, d, f, g, h, i, j) => a.CDATETIME_CREATED, OrderByType.Desc)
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
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CEND_DISPLAY_NAME = g.UserName,
                    //CTEMPLATE_ID = a.CTEMPLATE_ID,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = j.CMO_LOT,
                    a.CEND_TIME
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
        /// 生产记录确认
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult WsLogCheck(CHEKCK_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;

                List<TBL_SFC_WS_LOG> list = new List<TBL_SFC_WS_LOG>();
                foreach (var item in obj.HidArr)
                {
                    TBL_SFC_WS_LOG model = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CID == item.CID).First();
                    if (model != null)
                    {
                        model.CCHECK_REMARK = obj.CheckRemark;
                        model.CCHECK_TIME = dt;
                        model.CCHECK_USER_NAME = user;
                        model.CSTATUS = obj.CheckStatus;
                        list.Add(model);
                    }
                }
                int index = DBProvider.MainDB.Updateable<TBL_SFC_WS_LOG>(list).ExecuteCommand();
                rst.Success = true;
                rst.Content = $"确认成功{index}条记录";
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
