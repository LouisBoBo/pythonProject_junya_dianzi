using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Infrastructure.Domain.Services.Storage;
using CI.Server.Plugins.PCB.DefectiveProd.Bll;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats;
using SqlSugar;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    /// <summary>
    /// 人员委托
    /// </summary>
    [Route("api/Defective/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Defective")]
    public class EmpEntrustController : BaseRepository<TBL_BD_EMP_ENTRUST>
    {
        private readonly IStorageService _storageService;
        public EmpEntrustController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }



		/// <summary>
		/// 获取返回节点
		/// </summary>
		/// <param name="loginName"></param>
		/// <returns></returns>

		[HttpGet]
        public async Task<FunctionResult> EntrustEmpForMe(string loginName)
        {
           
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
					EntrustEmp serv = new EntrustEmp(db);
					rst.Datas = await serv.EntrustEmpForMe(loginName);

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
		/// 新增或更换委托人
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> AddEntrust(TBL_BD_EMP_ENTRUST model)
		{
            FunctionResult rst = new FunctionResult();
            try
            {
				model.CDATETIME_CREATED = DateTime.Now;
				model.CDATETIME_MODIFIED= DateTime.Now;
				model.CUSER_CREATED = model.CENTRUST_FROM;
				model.CUSER_MODIFIED = model.CENTRUST_FROM;
				model.CSDATE = DateTime.Now;
				model.CEDATE = DateTime.Now;	
				
				if (string.IsNullOrEmpty(model.CENTRUST_FROM) || string.IsNullOrEmpty(model.CENTRUST_TO))
				{
					throw new Exception("必须指定委托人和被委托人");
				}
                using (var db = DBProvider.MainDB)
                {
                    EntrustEmp serv = new EntrustEmp(db);
                    rst.Datas = await serv.AddEntrust(model);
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
		/// 更新委托状态
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> UpdateEntrustStatus(TBL_BD_EMP_ENTRUST model)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				
				using (var db = DBProvider.MainDB)
				{
					EntrustEmp serv = new EntrustEmp(db);
					rst.Datas = await serv.UpdateEntrustStatus(model);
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
		/// 委托查询
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> Search(SearchDto dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				
				using (var db = DBProvider.MainDB)
				{
					EntrustEmp serv = new EntrustEmp(db);
					rst.Datas = await serv.Search(dto);
				}
				rst.TotalRows = dto.TotalRowCount;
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
