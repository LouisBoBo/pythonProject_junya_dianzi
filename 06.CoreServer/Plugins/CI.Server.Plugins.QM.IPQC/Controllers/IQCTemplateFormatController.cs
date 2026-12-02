using CI.Server.Infrastructure;
using CI.Server.Plugins.QM.IPQC.Bll;
using CI.Server.Plugins.QM.IPQC.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Diagnostics;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class IQCTemplateFormatController : BaseRepository<TBL_IQC_INSPECTION_RECORD>
    {
        public IQCTemplateFormatController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取通用IQC详情导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIQCCommonDetail(string id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    IQCDataDetailFormat bll = new IQCDataDetailFormat(db);
                    rst.Datas = await bll.GetIQCCommonDetail(id);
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
        /// 获取通用IQC板材详情导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIQCBCCommonDetail(string id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    IQCDataDetailFormat bll = new IQCDataDetailFormat(db);
                    rst.Datas = await bll.GetIQCBCCommonDetail(id);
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
    }
}
