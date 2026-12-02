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
    public class ReworkBillManagerController : BaseRepository<TBL_QC_REWORK>
    {
        private readonly IStorageService _storageService;
        public ReworkBillManagerController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }

        [HttpGet]
        public FunctionResult GetReworkInstanc()
        {
			FunctionResult rst = new FunctionResult();
            rst.Datas = new TBL_QC_REWORK();
            return rst;
		}

		[HttpGet]
		public FunctionResult GetReworkRecordInstanc()
		{
			FunctionResult rst = new FunctionResult();
			rst.Datas = new TBL_QC_REWORK_RECORD();
			return rst;
		}

		[HttpGet]
		public FunctionResult GetReworkNode()
		{
			FunctionResult rst = new FunctionResult();
			rst.Datas = new TBL_QC_REWORK_NODE();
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
        public async Task<FunctionResult> ReworkBillIsMyLauch(ReworkBillSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ReworkBillIsMyLauch(dto);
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
        public async Task<FunctionResult> WatingForExaminReworkBillForMe(ReworkBillSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               // dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
					ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.WatingForExaminReworkBillForMe(dto);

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
        public async Task<FunctionResult> Search(ReworkBillSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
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
                    ReworkDealBill serv = new ReworkDealBill(db);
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
        /// 查看详情的数据集（需要导出）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBillDetailRecordList(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                  List<TBL_QC_REWORK_RECORD> data =  await db.Queryable<TBL_QC_REWORK_RECORD>().Where(p => p.CHID == id).ToListAsync();
                  rst.Datas = data;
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
        public async Task<FunctionResult> SaveApplyBill(TBL_QC_REWORK dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                dto.CSHIFT_NO = Bll.Common.GetShiftNo(dto.CDATETIME_CREATED);

                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.SaveDealBill(dto);
                    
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
		/// 保存返工记录
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> SaveReworkRecord(TBL_QC_REWORK dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{

				dto.CUSER_CREATED = CurrentUserName;
				dto.CUSER_MODIFIED = dto.CUSER_CREATED;
				dto.CDATETIME_CREATED = DateTime.Now;
				dto.CDATETIME_MODIFIED = DateTime.Now;

				if (dto.RecordList == null || dto.RecordList.Count == 0)
				{
					throw new Exception("返工记录不能为空");
				}

				using (var db = DBProvider.MainDB)
				{
					ReworkDealBill serv = new ReworkDealBill(db);
					rst.Datas = await serv.SaveReworkRecord(dto);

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
		/// 工艺经理审批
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
					ReworkDealBill serv = new ReworkDealBill(db);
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
		/// 工艺、品质经理审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineGY_PZ(ExamineBillDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ExamineGY_PZ(dto);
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
		/// 技术总监审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineTechDirector(ExamineBillDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ExamineTechDirector(dto);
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
		/// 计划经理会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExaminePlanManager(ExamineBillDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ExaminePlanManager(dto);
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
		/// 生产/计划经理会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineProduceManager(ExamineBillDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ExamineProduceManager(dto);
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
		/// 生产总监会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineProduceDirector(ExamineBillDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ExamineProduceDirector(dto);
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
		/// IPQC主管确认
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineConfirmIPQC(TBL_QC_REWORK dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
				dto.CUSER_CREATED = CurrentUserName;
				dto.CUSER_MODIFIED = dto.CUSER_CREATED;
				dto.CDATETIME_CREATED = DateTime.Now;
				dto.CDATETIME_MODIFIED = DateTime.Now;

				using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new ReworkDealBill(db);
                    rst.Datas = await serv.ExamineConfirmIPQC(dto);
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
		/// 审批节点统一调用
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> Examine(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ReworkDealBill serv = new(db);

                    // 根据NodeName判断调用节点
                    switch (dto.NodeName)
                    {
                        //case "工艺经理审批" :
                        //    rst.Datas = await serv.ExamineGY(dto);
                        //    break;

                        case "工艺/品质经理审批":
                            rst.Datas = await serv.ExamineGY_PZ(dto);
                            break;

                        case "技术总监审批":
                            rst.Datas = await serv.ExamineTechDirector(dto);
                            break;

                        //case "计划经理会签":
                        //    rst.Datas = await serv.ExaminePlanManager(dto);
                        //    break;
                        case "生产/计划经理会签":
                            rst.Datas = await serv.ExamineProduceManager(dto);
                            break;

                        case "生产总监会签":
                            rst.Datas = await serv.ExamineProduceDirector(dto);
                            break;
                        case "总经理审批":
                            rst.Datas = await serv.ExamineZJL(dto);
                            break;
                        default:
                            rst.Success = false;
                            rst.Content = "请确认【NodeName】节点名称是否传入错误！";
                            return rst;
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
    }
}
