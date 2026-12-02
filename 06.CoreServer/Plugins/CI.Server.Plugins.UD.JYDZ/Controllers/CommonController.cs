using CI.Server.Infrastructure;
using CI.Server.Plugins.Common.Common;
using CI.Server.Plugins.Common.Utils;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/JYDZ/[controller]/[action]")]
    public class CommonController : BaseRepository<TB_Equipment>
    {
        IConfiguration Cfg;
        FunctionResult result = new FunctionResult();
        public CommonController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            Cfg = configuration;
        }

        [HttpGet]
        public dynamic GetDictionaryList(string parent)
        {
            WebApiLogger.Write(nameof(CommonController), nameof(GetDictionaryList), new { parent });
            try
            {
                if (string.IsNullOrEmpty(parent))
                {
                    result.Success = false;
                    result.Content = "这典【parent】参数不能为空！";
                    return result;
                }

                result.Datas = new CommonDomain(DBProvider.MainDB).GetDictionaryList( parent);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        [HttpGet]
        public dynamic GetDeptList()
        {
            try
            {
                result.Datas = new CommonDomain(DBProvider.MainDB).GetDeptList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }
    }
}
