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
    public class EffectPreventiveManagerController : BaseRepository<TBL_QC_EFFECT_PREVENTIVE>
    {
        private readonly IStorageService _storageService;
        public EffectPreventiveManagerController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }

       

		[HttpGet]
		public FunctionResult GetEffectInstanc()
		{
			FunctionResult rst = new FunctionResult();
			rst.Datas = new TBL_QC_EFFECT_PREVENTIVE();
			return rst;
		}

        /// <summary>
        ///  取接受部门列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetReceiveDeptList()
        {
			string sql = $@"select distinct
d.corg_id,e.corg_no,e.corg_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid
join tbl_sys_user_org_map d on c.cid=d.cuser_id
join tbl_sys_organization e on e.cid=d.corg_id
where a.crole_code='UN-19'";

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
        public async Task<FunctionResult> BillIsMyLauch(EffectPreventiveSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    EffectPreventive serv = new EffectPreventive(db);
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
        public async Task<FunctionResult> WatingForExaminBillForMe(EffectPreventiveSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               // dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
					EffectPreventive serv = new EffectPreventive(db);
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
        public async Task<FunctionResult> Search(EffectPreventiveSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    EffectPreventive serv = new EffectPreventive(db);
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
                    EffectPreventive serv = new EffectPreventive(db);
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
        public async Task<FunctionResult> SaveApplyBill(TBL_QC_EFFECT_PREVENTIVE dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                dto.CSHIFT_NO = Bll.Common.GetShiftNo(dto.CDATETIME_CREATED);

                dto.COWNER_DATE = DateTime.Now;
                dto.COWNER_USER_NAME = CurrentUserName;

                using (var db = DBProvider.MainDB)
                {
                    if (dto.CRESP_PROCESS_ID>0)
                    {
                        var fourConf = db.Queryable<TBL_BD_FUNC_FOUR_CONF>().InSingle(dto.CRESP_PROCESS_ID);
                        if (fourConf!=null)
                        {
                            dto.CRESP_PROCESS = fourConf.CPROCESS_NAME;
                        }
                    }
                    EffectPreventive serv = new EffectPreventive(db);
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
		/// 工艺经理审批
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
					EffectPreventive serv = new EffectPreventive(db);
					rst.Datas = await serv.Examine(dto);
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
		/// 接受人处理
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> SaveRecemanDeal(TBL_QC_EFFECT_PREVENTIVE dto)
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
                    EffectPreventive serv = new EffectPreventive(db);
                    rst.Datas = await serv.SaveRecemanDeal(dto);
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
		/// 保存原因分析及对策制定
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> SaveAnalyzeReasonActionDeal(TBL_QC_EFFECT_PREVENTIVE dto)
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
                    EffectPreventive serv = new EffectPreventive(db);
                    rst.Datas = await serv.SaveAnalyzeReasonActionDeal(dto);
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
        /// 纠正及预防措施效果确认
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
		public async Task<FunctionResult> SaveEffectConfirm(TBL_QC_EFFECT_PREVENTIVE dto)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				dto.CUSER_CREATED = CurrentUserName;
				dto.CUSER_MODIFIED = dto.CUSER_CREATED;
				dto.CDATETIME_CREATED = DateTime.Now;
				dto.CDATETIME_MODIFIED = DateTime.Now;

                dto.CCONFIRM_MAN = dto.RealName;
                dto.CCONFIRM_USER_NAME = dto.RealName;
                dto.CCONFIRM_DATE = dto.CDATETIME_CREATED;

				using (var db = DBProvider.MainDB)
				{
					EffectPreventive serv = new EffectPreventive(db);
					rst.Datas = await serv.SaveEffectConfirm(dto);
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
        /// 保存FMEA/变更控制修改
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveFMEAControl(TBL_QC_EFFECT_PREVENTIVE dto)
        {
            
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;

                dto.CCONFIRM_MAN = dto.RealName;
                dto.CCONFIRM_USER_NAME = dto.RealName;
                dto.CCONFIRM_DATE = dto.CDATETIME_CREATED;

                using (var db = DBProvider.MainDB)
                {
                    EffectPreventive serv = new EffectPreventive(db);
                    rst.Datas = await serv.SaveFMEAControl(dto);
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
