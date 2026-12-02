using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// SPC判异规则
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class SpcRuleController : BaseRepository<TBL_SPC_RULE>
    {
        public SpcRuleController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        //获取判异规则数据
        [HttpGet]
        public dynamic GetList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_RULE>().ToList();
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //更新判异规则数据
        [HttpPost]
        public dynamic UpdateList(List<TBL_SPC_RULE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.TotalRows = DBProvider.MainDB.Storageable(list).ExecuteCommand();
                rst.Content = "更新数据成功！";
                rst.Datas = list;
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
