using CI.Server.Infrastructure;
using CI.Server.Plugins.PnlCodeStatReport.Bll;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.PnlCodeStatReport.Controllers
{
    [Route("api/PnlCode/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "PnlCodeStatReport")]
    public class CommonController :  BaseRepository<TBL_EAP_DEVICE_PRINTER>
    {
        public CommonController(IUnitOfWork unitOfWork,
          IHttpContextAccessor httpContext,
          IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
           // PluginCode = PluginConsts.PluginCode;
           
        }

        /// <summary>
        /// 取所有的打码机
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllPrinters(string kind)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    rst.Datas = await db.Queryable<TBL_EAP_DEVICE_PRINTER>()
                        .WhereIF(!string.IsNullOrEmpty(kind) && kind !="All",p=>p.CDEVICE_KIND == kind)
                        .ToListAsync(); 
                }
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
        /// 取所有的转码机
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllTransferCodePrinter()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    rst.Datas = await db.Queryable<TBL_BD_WC>()
                        .Where( p => p.CWC_NO.StartsWith("LNDZ-SS-DM-%"))
                        .ToListAsync();
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public FunctionResult GetAllCodeReaders()
        {

            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    rst.Datas = db.Queryable<TBL_EAP_CODE_READER>().ToList();
                }
                rst.Success = true;
                return rst;
            }
            catch (Exception ex)
            {
               rst.msg = ex.Message;
            }
            return rst;
        }

    }
}
