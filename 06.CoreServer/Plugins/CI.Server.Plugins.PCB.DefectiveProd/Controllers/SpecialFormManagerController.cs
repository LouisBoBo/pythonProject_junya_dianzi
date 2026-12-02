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
    /// 返工单管理服务
    /// </summary>
    [Route("api/Defective/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Defective")]
    public class SpecialFormManagerController : BaseRepository<TBL_QC_SPECIAL_FORM>
    {
        private readonly IStorageService _storageService;
        public SpecialFormManagerController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }

        [HttpGet]
        public FunctionResult GetSpecialFormInstanc()
        {
			FunctionResult rst = new FunctionResult();
            rst.Datas = new TBL_QC_SPECIAL_FORM();
            return rst;
		}

		[HttpGet]
		public FunctionResult GetSpecialFormNodeInstanc()
		{
			FunctionResult rst = new FunctionResult();
            rst.Datas = new TBL_QC_SPECIAL_FORM_NODE ();
			return rst;
		}

	

		/// <summary>
		/// 获取返回节点
		/// </summary>
		/// <param name="billId"></param>
		/// <returns></returns>

		[HttpGet]
        public async Task<FunctionResult> GetReturnNodeList(long billId)
        {
            string sql = $@"select CNAME from TBL_QC_DEAL_NODE where cmain_id={billId} 
and CEXAMINE_KIND='00' and ckind=1 group by CNAME";

            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DataTable dt = await db.Ado.GetDataTableAsync(sql);
                    rst.Datas = dt;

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
		/// 我发起的返工单
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> BillIsMyLauch(SpecialFormSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    rst.Datas = await serv.BillIsMyLauch(dto);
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

        /// <summary>
        /// 待我审批处理的单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> WatingForExaminBillForMe(SpecialFormSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               // dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
					SpecialForm serv = new SpecialForm(db);
                    rst.Datas = await serv.WatingForExaminBillForMe(dto);

                }
                rst.Success = true;
                rst.TotalRows = dto.TotalRowCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 不合格品处理单查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Search(SpecialFormSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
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

        /// <summary>
        /// 更新客户展示
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateShowcase(TBL_QC_SPECIAL_FORM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    rst.Datas = await serv.UpdateShowcase(model.CID, model.CSHOWCASE);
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
        /// 查看详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBillDetail(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    rst.Datas = await serv.GetBillDetail(id);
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
        /// 保存申请单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveApplyBill(TBL_QC_SPECIAL_FORM dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                dto.CSHIFT_NO = Bll.Common.GetShiftNo(dto.CDATETIME_CREATED);

                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    //rst.Datas = await serv.SaveDealBill(dto);
                    rst.Datas = await serv.SaveDealBillNew(dto);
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
        /// 品质审核
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
		public async Task<FunctionResult> SavePzConfirm(TBL_QC_SPECIAL_FORM dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				//dto.CUSER_CREATED = CurrentUserName;
				dto.CUSER_MODIFIED = dto.CUSER_CREATED;
				dto.CDATETIME_CREATED = DateTime.Now;
				dto.CDATETIME_MODIFIED = DateTime.Now;

				dto.CPZ_MAN = dto.RealName;
				dto.CPZ_MAN_IN = dto.RealName;
				dto.CPZ_USER_NAME = dto.CUSER_CREATED;
				dto.CPZ_USER_NAME_IN = dto.CUSER_CREATED;
				dto.CPZ_DATE = DateTime.Now;
				dto.CPZ_DATE_IN = DateTime.Now;

				//dto.CPZ_ACCPET = string.IsNullOrEmpty(dto.CPZ_ACCPET) ? "N" : "Y";
				//dto.CPZ_LET_OFF = string.IsNullOrEmpty(dto.CPZ_LET_OFF) ? "N" : "Y";
				//dto.CPZ_OUTER_SIGN = string.IsNullOrEmpty(dto.CPZ_OUTER_SIGN) ? "N" : "Y";
				//dto.CPZ_UNDER_LINE = string.IsNullOrEmpty(dto.CPZ_UNDER_LINE) ? "N" : "Y";


				if (string.IsNullOrEmpty(dto.RealName))
				{
					throw new Exception("RealName必须为当前登录人姓名");
				}

				if (string.IsNullOrEmpty(dto.CUSER_CREATED))
				{
					throw new Exception("必须设置CUSER_CREATED，该字段必须为当前登录人账号");
				}


				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.SavePzConfirm(dto);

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
        /// 品质审核(新)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SavePzConfirmNew(TBL_QC_SPECIAL_FORM dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;

                dto.CPZ_MAN = dto.RealName;
                dto.CPZ_MAN_IN = dto.RealName;
                dto.CPZ_USER_NAME = dto.CUSER_CREATED;
                dto.CPZ_USER_NAME_IN = dto.CUSER_CREATED;
                dto.CPZ_DATE = DateTime.Now;
                dto.CPZ_DATE_IN = DateTime.Now;

                //dto.CPZ_ACCPET = string.IsNullOrEmpty(dto.CPZ_ACCPET) ? "N" : "Y";
                //dto.CPZ_LET_OFF = string.IsNullOrEmpty(dto.CPZ_LET_OFF) ? "N" : "Y";
                //dto.CPZ_OUTER_SIGN = string.IsNullOrEmpty(dto.CPZ_OUTER_SIGN) ? "N" : "Y";
                //dto.CPZ_UNDER_LINE = string.IsNullOrEmpty(dto.CPZ_UNDER_LINE) ? "N" : "Y";


                if (string.IsNullOrEmpty(dto.RealName))
                {
                    throw new Exception("RealName必须为当前登录人姓名");
                }

                if (string.IsNullOrEmpty(dto.CUSER_CREATED))
                {
                    throw new Exception("必须设置CUSER_CREATED，该字段必须为当前登录人账号");
                }


                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    rst.Datas = await serv.SavePzConfirm(dto);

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
        /// 原因分析、纠正改善措施
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
		public async Task<FunctionResult> SaveGyReasonAnalyse(TBL_QC_SPECIAL_FORM dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				

				//dto.CUSER_CREATED = CurrentUserName;
				dto.CUSER_MODIFIED = dto.CUSER_CREATED;
				dto.CDATETIME_CREATED = DateTime.Now;
				dto.CDATETIME_MODIFIED = DateTime.Now;
				dto.CGY_DATE_IN=DateTime.Now;
				dto.CGY_USER_NAME_IN = CurrentUserName;
				dto.CGY_MAN_IN = dto.RealName;

				if (string.IsNullOrEmpty(dto.CGY_REASON_ANALY)
					|| string.IsNullOrEmpty(dto.CGY_CORR_ACTION))
				{
					throw new Exception("原因分析、改进措施不能为空");
				}

				if (string.IsNullOrEmpty(dto.RealName))
				{
					throw new Exception("RealName必须为当前登录人姓名");
				}

				if (string.IsNullOrEmpty(dto.CUSER_CREATED))
				{
					throw new Exception("必须设置CUSER_CREATED，该字段必须为当前登录人账号");
				}

				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.SaveGyReasonAnalyse(dto);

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
		/// 工艺主管审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> ExamineGY(ExamineBillDto dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				
				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.ExamineGY(dto);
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
		/// 审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> Examine(ExamineBillDto dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				

				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					switch (dto.NodeName)
					{
                        case "是否同意特采审批":
                            dto.Kind = "2";
                            rst.Datas = await serv.ExamineZGPZGCS(dto);
                            break;
                        //case "责任工序主管审批":							
                        //	rst.Datas = await serv.ExamineGY(dto);
                        //	break;
                        case "部门经理及分管领导会签":
							if (string.IsNullOrEmpty(dto.Kind))
							{
								throw new Exception("必须指定会签部门");
							}
							//rst.Datas = await serv.ExamineSign(dto);
                            rst.Datas = await serv.ExamineSignNew(dto);                            
                            break;
                        //case "分管领导审批":
                        //	dto.Kind = "FGLD"; 
                        //	rst.Datas = await serv.ExamineFGLD(dto);
                        //	break;
                        case "品质经理审批":
                            //dto.Kind = "04";
                            dto.Kind = "02";
                            rst.Datas = await serv.ExaminePZJL(dto);
                            break;
                        case "总经理审批":
							dto.Kind = "01";
							rst.Datas = await serv.ExamineZJL(dto);
							break;
					}
					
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
        /// 获取用户是否是品质部经理
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUserIsPZManager(string userName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    var isPZManager=await serv.GetUserIsPZManager(userName);
                    rst.Datas = new { isPZManager = isPZManager };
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
        /// 获取用户不合格品部门
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetUserPZOrgName(string userName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    SpecialForm serv = new SpecialForm(db);
                    var orgName = serv.GetUserPZOrgName(userName);
                    rst.Datas = new { orgName = orgName };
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
        /// 部门会签
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
		public async Task<FunctionResult> ExamineSign(ExamineBillDto dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				if (string.IsNullOrEmpty(dto.Kind))
				{
					throw new Exception("必须指定会签部门");
				}

				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.ExamineSign(dto);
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
		/// 分管领导
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> ExamineFGLD(ExamineBillDto dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				dto.Kind = "FGLD";
				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.ExamineGY(dto);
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
		/// 总经理
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> ExamineZJL(ExamineBillDto dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				dto.Kind = "01";
				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.ExamineGY(dto);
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
		/// FQA确认
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> SaveFQAConfirm(TBL_QC_SPECIAL_FORM dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{

				//dto.CUSER_CREATED = CurrentUserName;
				dto.CUSER_MODIFIED = dto.CUSER_CREATED;
				dto.CDATETIME_CREATED = DateTime.Now;
				dto.CDATETIME_MODIFIED = DateTime.Now;

				dto.CPZ_OUTER_SIGN = string.IsNullOrEmpty(dto.CPZ_OUTER_SIGN) ? "N" : "Y";
				dto.CPZ_UNDER_LINE = string.IsNullOrEmpty(dto.CPZ_UNDER_LINE) ? "N" : "Y";
				dto.CFQA_DATE =DateTime.Now;
				dto.CFQA_DATE_IN = DateTime.Now;
				dto.CFQA_MAN = dto.RealName;
				dto.CFQA_MAN_IN = dto.RealName;
				dto.CFQA_USER_NAME = CurrentUserName;
				dto.CFQA_USER_NAME_IN = CurrentUserName;

				if (string.IsNullOrEmpty(dto.CFQA_CONFIRM))
				{
					throw new Exception("跟进及效果确认不能为空");
				}

				if (string.IsNullOrEmpty(dto.RealName))
				{
					throw new Exception("RealName必须为当前登录人姓名");
				}

				if (string.IsNullOrEmpty(dto.CUSER_CREATED))
				{
					throw new Exception("必须设置CUSER_CREATED，该字段必须为当前登录人账号");
				}

				using (var db = DBProvider.MainDB)
				{
					SpecialForm serv = new SpecialForm(db);
					rst.Datas = await serv.SaveFQAConfirm(dto);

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
		/// 删除
		/// </summary>
		/// <param name="ids"></param>
		/// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteForm(List<long> ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (ids.Count < 0)
                {
                    rst.Success = false;
                    rst.Content = "未提交任何数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QC_SPECIAL_FORM>().Where(x => ids.Contains(x.CID)).ToListAsync();
                if (datas.Count > 0)
                {
                    var result = await DBProvider.MainDB.Deleteable<TBL_QC_SPECIAL_FORM>(datas).ExecuteCommandAsync();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "删除成功！";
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
