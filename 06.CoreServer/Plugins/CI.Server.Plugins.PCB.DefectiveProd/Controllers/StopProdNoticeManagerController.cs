using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Plugins.PCB.DefectiveProd.Bll;
using Microsoft.AspNetCore.Mvc;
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
    /// 停产通知单管理服务
    /// </summary>
    [Route("api/Defective/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Defective")]
    public class StopProdNoticeManagerController : BaseRepository<TBL_QC_STOP_PROD_NOTICE>
    {
        private readonly IStorageService _storageService;
        public StopProdNoticeManagerController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }


		[HttpGet]
		public FunctionResult GetStopProdNoticeInstanc()
		{
			FunctionResult rst = new FunctionResult();
			rst.Datas = new TBL_QC_STOP_PROD_NOTICE();
			return rst;
		}

		[HttpGet]
		public FunctionResult GetStopProdNoticeNodeInstanc()
		{
			FunctionResult rst = new FunctionResult();
			rst.Datas = new TBL_QC_STOP_PROD_NOTICE_NODE();
			return rst;
		}

		/// <summary>
		/// 我发起的停产通知单
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> BillIsMyLauch(StopProdNoticeSearchDto dto)
        {
            FunctionResult rst = new();
            try
            {
				using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.BillIsMyLauch(dto);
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
		/// 我待审批的停产通知单
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> WatingForExaminBillForMe(StopProdNoticeSearchDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.WatingForExaminBillForMe(dto);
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
		/// 停产通知单查询
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> Search(StopProdNoticeSearchDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.Search(dto);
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
					StopProdNotice serv = new StopProdNotice(db);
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
		/// 保存停产通知单
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> SaveDealBill(TBL_QC_STOP_PROD_NOTICE dto)
        {
            FunctionResult rst = new();
            try
            {
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;

                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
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
		/// 生产和工艺会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineProdAndGYSign(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExamineProdAndGYSign(dto);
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
		/// 品质经理审核
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExaminePZJL(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExaminePZJL(dto);    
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
		/// 品质总监批准
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ApprovalPZZJ(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ApprovalPZZJ(dto);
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
		/// 保存改善方案
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> SaveImproveScheme(TBL_QC_STOP_PROD_NOTICE dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.SaveImproveScheme(dto);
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
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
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
		/// 流程审批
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
					StopProdNotice serv = new StopProdNotice(db);
                    switch (dto.NodeName)
                    {
						//                 case "生产/工艺会签":
						//rst.Datas = await serv.ExamineProdAndGYSign(dto);
						//break;
						case "品质经理审核":
							rst.Datas = await serv.ExaminePZJL(dto);
							break;
						case "品质总监批准":
							rst.Datas = await serv.ApprovalPZZJ(dto);
							break;
						case "部门经理会签":
							rst.Datas = await serv.ExamineSign(dto);
                            break;
						case "分管领导审批":
							rst.Datas = await serv.ExamineFGLD(dto);
							break;
						case "总经理审批":
							rst.Datas = await serv.ExamineZJL(dto);
							break;
						case "长期有效纠正措施审核":
							rst.Datas = await serv.ExamineCorrectScheme(dto);
							break;
						case "效果确认审核":// 完成
							rst.Datas = await serv.ExamineConfirmResult(dto);
							break;
						//case "恢复正常生产通知审核":
						//	rst.Datas = await serv.ExamineRecoverProduceNotice(dto);
						//	break;
						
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
		/// 分管领导会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineFGLD(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExamineFGLD(dto);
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
		/// 总经理批准
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineZJL(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExamineZJL(dto);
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
		/// 制定长期有效纠正措施
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> SaveCorrectScheme(TBL_QC_STOP_PROD_NOTICE dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.SaveCorrectScheme(dto);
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
		/// 制定长期有效纠正措施审核
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineCorrectScheme(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExamineCorrectScheme(dto);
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
		/// 效果确认(含恢复生产通知)
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ConfirmResult(TBL_QC_STOP_PROD_NOTICE dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ConfirmResult(dto);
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
		/// 效果确认审核
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineConfirmResult(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExamineConfirmResult(dto);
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
		/// 恢复正常生产通知
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> RecoverProduceNotice(TBL_QC_STOP_PROD_NOTICE dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.RecoverProduceNotice(dto);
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
		/// 恢复正常生产通知审核
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> ExamineRecoverProduceNotice(ExamineBillDto dto)
        {
            FunctionResult rst = new();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    StopProdNotice serv = new StopProdNotice(db);
                    rst.Datas = await serv.ExamineRecoverProduceNotice(dto);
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
