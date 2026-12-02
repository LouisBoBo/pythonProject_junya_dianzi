using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class PushController : BaseRepository<TBL_SFC_WS_PUSH_USER>
    {
        public PushController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public dynamic GetList(int type, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_PUSH_USER, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID })
                    .WhereIF(type != 0, (a, b) => a.CPUSH_TYPE == type)
                    .Where((a, b) => a.CSTATE == "A" && (a.CPUSH_USER + b.CTEMPLATE_NAME).Contains(condition))
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b) => new { a.CID, a.CPUSH_TYPE, b.CTEMPLATE_NAME, a.CPUSH_USER }).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public dynamic Save(TBL_SFC_WS_PUSH_USER model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(model.CPUSH_USER))
                {
                    rst.Content = "EMOBILE账号不能为空";
                    rst.Success = false;
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_SFC_WS_PUSH_USER>().Where(a => a.CSTATE == "A" && a.CPUSH_TYPE == model.CPUSH_TYPE && a.CTEMPLATE_ID == model.CTEMPLATE_ID && a.CPUSH_USER == model.CPUSH_USER).Any())
                {
                    DBProvider.MainDB.Insertable<TBL_SFC_WS_PUSH_USER>(model).ExecuteCommand();
                }
                rst.Content = "新增成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public override Task<FunctionResult> Delete(TBL_SFC_WS_PUSH_USER model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DBProvider.MainDB.Deleteable<TBL_SFC_WS_PUSH_USER>(model).ExecuteCommand();
                rst.Content = "删除成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return Task.FromResult(rst);
        }
    }
}
