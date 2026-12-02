using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Model;
using CI.Server.Plugins.Common.Utils;
using CI.Server.Plugins.UD.JYDZ.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/JYDZ/[controller]/[action]")]
    public class ERPController : BaseRepository<TBL_SYS_LOG>
    {
        IConfiguration Cfg;
        FunctionResult result = new FunctionResult();
        public ERPController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            Cfg = configuration;
        }

        /// <summary>
        /// 获取ERP中Lot的产品信息
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLotProduct(string lotNo)
        {
            WebApiLogger.Write(nameof(ERPController), nameof(GetLotProduct), new { lotNo });
            try
            {
                result.Datas = new ERPDomain().GetLotProduct(DBProvider.GetDB("ERPDB"), lotNo);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取ERP中Lot的当前工序
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLotCurProcess(string lotNo)
        {
            WebApiLogger.Write(nameof(ERPController), nameof(GetLotCurProcess), new { lotNo });
            try
            {
                result.Datas = new ERPDomain().GetLotCurProcess(DBProvider.GetDB("ERPDB"), lotNo);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取ERP中Lot的对应所有工序
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLotProcessList(string lotNo)
        {
            WebApiLogger.Write(nameof(ERPController), nameof(GetLotProcessList), new { lotNo });
            try
            {
                result.Datas = new ERPDomain().GetLotProcessList(DBProvider.GetDB("ERPDB"), lotNo);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取Lot工序的参数信息
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLotProcessParamList(string lotNo)
        {
            WebApiLogger.Write(nameof(ERPController), nameof(GetLotProcessParamList), new { lotNo });
            try
            {
                result.Datas = new ERPDomain().GetLotProcessParamList(DBProvider.GetDB("ERPDB"), lotNo);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取ERP中Lot的当前产品信息及当前工序
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLotProductAndCurProcess(string lotNo)
        {
            WebApiLogger.Write(nameof(ERPController), nameof(GetLotProductAndCurProcess), new { lotNo });
            try
            {
                result.Datas = new ERPDomain().GetLotProductAndCurProcess(DBProvider.GetDB("ERPDB"), lotNo);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 查询ERP中MI
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetMI(string lotNo)
        {
            WebApiLogger.Write(nameof(ERPController), nameof(GetMI), new { lotNo });
            try
            {
                result.Datas = new ERPDomain().GetMI(DBProvider.GetDB("ERPDB"), lotNo);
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
