using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 鸿富锦
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Foxconn")]
    public class FoxconnController : BaseRepository<TBL_BD_ITEM>
    {
        public FoxconnController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 验证数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> VerifyData(Data_Model model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_FC_VERIFY data = new TBL_FC_VERIFY();
                data.CGUID = model.GUID;
                data.CSTATUS = model.STATUS;
                data.CMESSAGE = model.MESSAGE;
                var result = await DBProvider.MainDB.Insertable<TBL_FC_VERIFY>(data).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "失败";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        public class Data_Model
        {
            public string GUID { get; set; }
            public string STATUS { get; set; }
            public string MESSAGE { get; set; } = "";
        }
    }
}
