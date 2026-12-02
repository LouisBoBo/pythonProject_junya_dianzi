using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Model;
using CI.Server.Plugins.UD.JYDZ.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 裁磨线
    /// </summary>
    [Route("api/EAP/JYDZ/[controller]/[action]")]
    public class CutGrindController : BaseRepository<TBL_SYS_LOG>
    {
        IConfiguration Cfg;
        FunctionResult result = new FunctionResult();
        public CutGrindController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            Cfg = configuration;
        }

        /// <summary>
        /// 宏胜裁磨线
        /// </summary>
        /// <param name="lotNo"></param>
        /// <param name="machineNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetData_HS(string lotNo,string machineNo)
        {
            return new CutGrindDomain().GetData_HS(
                DBProvider.MainDB, 
                DBProvider.GetDB("ERPDB"), 
                lotNo, 
                machineNo
                );
        }
    }
}
