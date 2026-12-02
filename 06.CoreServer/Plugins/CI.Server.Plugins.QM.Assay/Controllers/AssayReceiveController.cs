using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class AssayReceiveController : BaseRepository<TBL_QM_ASSAY_LOG>
    {
        public AssayReceiveController(IUnitOfWork unitOfWork,
       IHttpContextAccessor httpContext,
       IConfiguration configuration,
       ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 接收列表:只获取审核通过数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetReceiveData(long wcId, long mtId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            RefAsync<int> totalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas =await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e, f) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CSAMPLE_USER == d.CUSER_NAME, JoinType.Left, a.CASSAY_USER == e.CUSER_NAME, JoinType.Left, a.CCHECK_USER == f.CUSER_NAME })
                    .Where((a, b, c, d, e, f) => a.CASSAY_STATUS == 1 && a.CASSAY_TIME >= startDt && a.CCHECK_TIME <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d, e, f) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d, e, f) => a.CMEDICINE_TANK_ID == mtId)
                    .Select((a, b, c, d, e, f) => new
                    {
                        a.CID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_TAG,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        CSAMPLE_USER_NAME = d.CDISPLAY_NAME,
                        a.CSAMPLE_TIME,
                        a.CASSAY_STATUS,
                        CASSAY_USER_NAME = e.CDISPLAY_NAME,
                        a.CASSAY_TIME,
                        a.CDATETIME_CREATED,
                        a.CCHECK_TIME,
                        CCHECK_USER_NAME = f.CDISPLAY_NAME
                    }).OrderBy(a => a.CCHECK_TIME, OrderByType.Desc).ToPageListAsync(pageIndex, pageSize,totalCount);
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
        /// 化验记录审核接口
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveReceiveData(List<TBL_QM_ASSAY_LOG> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = "请先勾选需要审核的记录";
                    rst.Success = false;
                    return rst;
                }
                List<TBL_QM_ASSAY_LOG> listUpdate = new List<TBL_QM_ASSAY_LOG>();
                foreach (var obj in list)
                {
                    TBL_QM_ASSAY_LOG model = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG>().Where(a => a.CID == obj.CID).FirstAsync();
                    if (model == null)
                    {
                        rst.Content = $"化验Id{obj.CID}查询失败";
                        rst.Success = false;
                        return rst;
                    }
                    if (model.CASSAY_STATUS == 3)
                    {
                        rst.Content = $"化验Id{obj.CID}已接收，不需要重新接收";
                        rst.Success = false;
                        return rst;
                    }
                    string user = CurrentUserName;
                    DateTime dt = DateTime.Now;
                    model.CRECEIVE_USER = user;
                    model.CRECEIVE_TIME = dt;
                    model.CASSAY_STATUS = 3;
                    listUpdate.Add(model);
                }
                var intUpdate = await DBProvider.MainDB.Updateable<TBL_QM_ASSAY_LOG>(listUpdate).UpdateColumns(it => new { it.CRECEIVE_USER, it.CRECEIVE_TIME, it.CCHECK_STATUS }).ExecuteCommandAsync();
                if (intUpdate != listUpdate.Count)
                {
                    rst.Content = "接收失败";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = $"{list.Count}条记录接收成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

    }
}
