using CI.Server.Infrastructure.Attributes;
using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System;
using System.Data;
using WebApiClient.Attributes;
using WorkflowCore.Interface;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 纠正/预防措施
    /// </summary>
    public class EffectPreventive   
    {

        private SqlSugarClient _db;
        private ILogger _logger;

        public EffectPreventive(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 我发起的返工单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_EFFECT_PREVENTIVE>> BillIsMyLauch(EffectPreventiveSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>()
                .LeftJoin<TBL_BD_FUNC_FOUR_CONF>((p, b) => p.CRESP_PROCESS_ID == b.CID)
                .Where(p => p.CUSER_CREATED.Equals(dto.LoginUserName))
                .WhereIF(dto.SDate != null, p => p.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, p => p.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))                
                .WhereIF(dto.FinishStatus !=2, p => p.CIS_FINISH.Equals(dto.FinishStatus))
				.WhereIF(!string.IsNullOrEmpty(dto.InitDeptNo), p => p.CINIT_DEPT_NO.Equals(dto.InitDeptNo))
				.WhereIF(!string.IsNullOrEmpty(dto.ReceDeptNo), p => p.CRECE_DEPT_NO.Equals(dto.ReceDeptNo))
                 .WhereIF(!string.IsNullOrEmpty(dto.OccurredPlace), p => p.COCCURRED_PLACE.Contains(dto.OccurredPlace))
				  .WhereIF(!string.IsNullOrEmpty(dto.DefectiveClass), p => p.CDEFECT_CLASS.Equals(dto.DefectiveClass))
				   .WhereIF(!string.IsNullOrEmpty(dto.BillNo), p => p.CNO.Contains(dto.BillNo))
				.OrderByDescending(p => p.CID)
                .Select((p, b) => new TBL_QC_EFFECT_PREVENTIVE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(p.CID)
                })

                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }


		


		/// <summary>
		/// 我待审批的单
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		public async Task<List<TBL_QC_EFFECT_PREVENTIVE>> WatingForExaminBillForMe(EffectPreventiveSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>()
				.InnerJoin<TBL_QC_DEAL_NODE>((a, b) => a.CID == b.CMAIN_ID && a.CCURR_NODE == b.CNAME)
                .LeftJoin<TBL_BD_FUNC_FOUR_CONF>((a, b,c) => a.CRESP_PROCESS_ID == c.CID)
                .Where((a, b) => b.CDEAL_USER_NAME.Equals(dto.LoginUserName) && b.CIS_DEAL == 0 && a.CCURR_STATUS < 3)
                 .WhereIF(dto.SDate != null, (a, b) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, (a, b) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
			   .WhereIF(!string.IsNullOrEmpty(dto.InitDeptNo), (a, b) => a.CINIT_DEPT_NO.Equals(dto.InitDeptNo))
				.WhereIF(!string.IsNullOrEmpty(dto.ReceDeptNo), (a, b) => a.CRECE_DEPT_NO.Equals(dto.ReceDeptNo))
				 .WhereIF(!string.IsNullOrEmpty(dto.OccurredPlace), (a, b) => a.COCCURRED_PLACE.Contains(dto.OccurredPlace))
				  .WhereIF(!string.IsNullOrEmpty(dto.DefectiveClass), (a, b) => a.CDEFECT_CLASS.Equals(dto.DefectiveClass))
				   .WhereIF(!string.IsNullOrEmpty(dto.BillNo), (a, b) => a.CNO.Contains(dto.BillNo))
				.OrderByDescending((a, b) => a.CID)
                .Select((a, b, c) => new TBL_QC_EFFECT_PREVENTIVE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    ExamineNode = b
                })
                .ToListAsync();

            dto.TotalRowCount = totalNumber;
            return list;
        }

        public async Task<List<TBL_QC_EFFECT_PREVENTIVE>> Search(EffectPreventiveSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;
			var endDate = dto.EDate.Value.AddDays(1).Date;
            var list = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>()
				.LeftJoin<TBL_BD_FUNC_FOUR_CONF>((p,b)=> p.CRESP_PROCESS_ID==b.CID)
                .WhereIF(dto.SDate != null, (p) => p.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, (p) => p.CAPPLY_DATE < endDate)               
                .WhereIF(dto.CurrStatus>0, (p) => p.CCURR_STATUS.Equals(dto.CurrStatus))
                .WhereIF(dto.FinishStatus != 2, (p) => p.CIS_FINISH.Equals(dto.FinishStatus))
				.WhereIF(!string.IsNullOrEmpty(dto.InitDeptNo), p => p.CINIT_DEPT_NO.Equals(dto.InitDeptNo))
				.WhereIF(!string.IsNullOrEmpty(dto.ReceDeptNo), p => p.CRECE_DEPT_NO.Equals(dto.ReceDeptNo))
				 .WhereIF(!string.IsNullOrEmpty(dto.OccurredPlace), p => p.COCCURRED_PLACE.Contains(dto.OccurredPlace))
				  .WhereIF(!string.IsNullOrEmpty(dto.DefectiveClass), p => p.CDEFECT_CLASS.Equals(dto.DefectiveClass))
				   .WhereIF(!string.IsNullOrEmpty(dto.BillNo), p => p.CNO.Contains(dto.BillNo))
				.OrderByDescending(p => p.CID)          
				.Select((p,b)=>p)
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }

        /// <summary>
        /// 保存申请单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
		public async Task<bool> SaveDealBill(TBL_QC_EFFECT_PREVENTIVE model)
		{
			List<TBL_QC_DEAL_NODE> nodeList = null;

			bool isAdd = model.CID == 0 ? true : false;
			if (isAdd)
			{
				model.CID = YitIdHelper.NextId();

			}
			model.CSHIFT_NO = Common.GetShiftNo(model.CDATETIME_CREATED);

			WorkFlow workFlow = new WorkFlow(_db);
			ExamineDto dto = new ExamineDto
			{
				UserName = model.CUSER_CREATED,
				Id = model.CID
			};

			Dictionary<string, string> roleDict = new Dictionary<string, string>();

			string dealRoleCode = "";
			string nightRoleCode = "";
			string examineKind = "01";
			string deptNo = "";
			if (model.Mode == 2)
			{
				// 提交
				//nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, "申请审批", 2, model.CAPPLICANT_DEPT_NO, emp.corg_name, "PZZG-WB",1);
				roleDict = await GetRoleListByUserName(model.CUSER_CREATED);
				if (roleDict.Count == 0)
				{
					throw new Exception("未获取到当前用户所属角色，只有“品质部、内/外层AOI、FQC、电测”四个部门可发起该报告");
				}

				if (roleDict.ContainsKey("UN-18"))
				{
					// 经理角色，下一个角色是品质总监
					//dealRoleCode = "PZZJ";
					//examineKind = "03";
					//model.CCURR_NODE = "品质总监核准";

					// 经理角色，下一个角色仍然是经理审批，品质总监取消
					dealRoleCode = "UN-18";
					examineKind = "02";
					deptNo = model.CRECE_DEPT_NO;
					model.CCURR_NODE = "部门经理审批";

				}
				else if (roleDict.ContainsKey("UN-19"))
				{
					// 主管，下一个角色是经理
					dealRoleCode = "UN-18";
					examineKind = "02";
					deptNo = model.CRECE_DEPT_NO;
					model.CCURR_NODE = "部门经理审批";
				}
				else
				{
					dealRoleCode = "UN-19";
					model.CCURR_NODE = "部门主管确认";
					examineKind = "01";
					deptNo = model.CRECE_DEPT_NO;
					nightRoleCode = "PZZG-WB";
				}

				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, dealRoleCode,deptNo, nightRoleCode, 2);

				nodeList.ForEach(p => p.CEXAMINE_KIND = examineKind);

				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			else
			{
				model.CCURR_NODE = "未提交";
				model.CCURR_NODE_ID = 0;
				model.CCURR_STATUS = 0;
			}


			foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_EFFECT_PREVENTIVE";
					//item.CKIND = "01";
				}
			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_EFFECT_PREVENTIVE' and cbid={model.CID} and (ckind='01' or ckind='02')";

			try
			{
				await _db.BeginTranAsync();

				// 插入主表
				if (isAdd)
				{
					model.CNO = MakeNo();
					await _db.Insertable<TBL_QC_EFFECT_PREVENTIVE>(model).ExecuteCommandAsync();
				}
				else
				{
					await _db.Updateable<TBL_QC_EFFECT_PREVENTIVE>(model).ExecuteCommandAsync();
					// 删除附件
					await _db.Ado.ExecuteCommandAsync(sql);
				}

				await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

				if (model.Mode == 2)
				{
					// 提交
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
					// 更新节点状态
					if (model.ExamineNode != null)
					{
						workFlow.UpdateNode(model.ExamineNode.CID);
					}
				}

				await _db.CommitTranAsync();

				// 发送消息
				if (model.Mode == 2)
				{
					PushMessage(model, nodeList, 1, "", _db);
				}
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				if (ex.Message.IndexOf("udx_qc_effect_preventive_01") >= 0)
				{
					throw new Exception($"编号重复：{ex.Message}，请稍后重试");
				}
				else
				{
					throw new Exception($"保存业务处理单异常：{ex.Message}");
				}
			}
		}

		/// <summary>
		///  保存接受人处理信息
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> SaveRecemanDeal(TBL_QC_EFFECT_PREVENTIVE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

           

            WorkFlow workFlow = new WorkFlow(_db);
            ExamineDto dto = new ExamineDto
            {
                UserName = model.CUSER_CREATED,
                Id = model.CID,
                DealContent = "同意",
                DealResult = 1
            };

            model.CROOT_REASAON_DATE = model.CDATETIME_CREATED;

			model.COWNER = model.CROOT_REASON_MAN;
			model.COWNER_USER_NAME = model.CROOT_REASON_USER_NAME;
			model.COWNER_DATE = model.CROOT_REASAON_DATE;

			model.CCAUSE_FOR_ESCAPE_MAN = model.CROOT_REASON_MAN;
            model.CCAUSE_FOR_ESCAPE_USER_NAME = model.CROOT_REASON_USER_NAME;
            model.CCAUSE_FOR_ESCAPE_DATE = model.CROOT_REASAON_DATE;

			model.CLONG_COUNTERMEASURE_MAN = model.CROOT_REASON_MAN;
			model.CLONG_COUNTERMEASURE_USER_NAME = model.CROOT_REASON_USER_NAME;
			model.CLONG_COUNTERMEASURE_DATE = model.CROOT_REASAON_DATE;

			model.CPREVENTIVE_ACTION_MAN = model.CROOT_REASON_MAN;
			model.CPREVENTIVE_ACTION_USER_NAME = model.CROOT_REASON_USER_NAME;
			model.CPREVENTIVE_ACTION_DATE = model.CROOT_REASAON_DATE;


			Dictionary<string, string> roleDict = new Dictionary<string, string>();

            string nightRoleCode = "";
			string topDetpNo = "";
			if (model.Mode == 2)
            {
                // 提交到接受部门经理审批  
                model.CCURR_NODE = "接受部门经理审批";
				topDetpNo = model.CRECE_DEPT_NO.Substring(0, 2);

				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "UN-18", topDetpNo, nightRoleCode, 2);


                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }



            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_EFFECT_PREVENTIVE";                   
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_EFFECT_PREVENTIVE' and cbid={model.CID} and (ckind='03' or ckind='04' or ckind='05' or ckind='06')";

            try
            {
                await _db.BeginTranAsync();

                // 修改主表

				await _db.Updateable<TBL_QC_EFFECT_PREVENTIVE>(model)
                    .UpdateColumns(p=>new { 
						p.CCURR_NODE,
						p.CCURR_NODE_ID,
						p.CCURR_STATUS,

						p.CRESP_PROCESS_ID,//责任工序
						p.CRESP_PROCESS,
						p.CLEADERS,//主导
						p.CMEMBERS,

						p.CCONTAINMENTS,//即时对策
						p.COWNER,
						p.COWNER_USER_NAME,
						p.COWNER_DATE,

						p.CROOT_REASON,// 不良发生原因
                        p.CROOT_REASAON_DATE,
                        p.CROOT_REASON_MAN,
                        p.CROOT_REASON_USER_NAME,

                        p.CCAUSE_FOR_ESCAPE,
                        p.CCAUSE_FOR_ESCAPE_DATE,
                        p.CCAUSE_FOR_ESCAPE_MAN,
                        p.CCAUSE_FOR_ESCAPE_USER_NAME,
                        p.CSIMILAR_EFFECT,

						p.CLONG_COUNTERMEASURE,
                        p.CLONG_COUNTERMEASURE_DATE,
                        p.CLONG_COUNTERMEASURE_MAN,
                        p.CLONG_COUNTERMEASURE_USER_NAME,

                        p.CPREVENTIVE_ACTION,
                        p.CPREVENTIVE_ACTION_DATE,
                        p.CPREVENTIVE_ACTION_MAN,
                        p.CPREVENTIVE_ACTION_USER_NAME
					}).ExecuteCommandAsync();

				// 删除附件
				await _db.Ado.ExecuteCommandAsync(sql);
				await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    if (model.ExamineNode != null)
                    {
                       workFlow.UpdateNode(model.ExamineNode.CID);
                    }
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                if (ex.Message.IndexOf("udx_qc_effect_preventive_01") >= 0)
                {
                    throw new Exception($"编号重复：{ex.Message}，请稍后重试");
                }
                else
                {
                    throw new Exception($"保存业务处理单异常：{ex.Message}");
                }
            }
        }

        /// <summary>
        ///  保存原因分析及对策制定
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveAnalyzeReasonActionDeal(TBL_QC_EFFECT_PREVENTIVE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            WorkFlow workFlow = new WorkFlow(_db);
            ExamineDto dto = new ExamineDto
            {
                UserName = model.CUSER_CREATED,
                Id = model.CID,
                DealContent = "同意",
                DealResult = 1,
                NodeName= model.CCURR_NODE
            };

            model.CROOT_REASAON_DATE = model.CDATETIME_CREATED;

            model.COWNER = model.CROOT_REASON_MAN;
            model.COWNER_USER_NAME = model.CROOT_REASON_USER_NAME;
            model.COWNER_DATE = model.CROOT_REASAON_DATE;

            model.CCAUSE_FOR_ESCAPE_MAN = model.CROOT_REASON_MAN;
            model.CCAUSE_FOR_ESCAPE_USER_NAME = model.CROOT_REASON_USER_NAME;
            model.CCAUSE_FOR_ESCAPE_DATE = model.CROOT_REASAON_DATE;

            model.CLONG_COUNTERMEASURE_MAN = model.CROOT_REASON_MAN;
            model.CLONG_COUNTERMEASURE_USER_NAME = model.CROOT_REASON_USER_NAME;
            model.CLONG_COUNTERMEASURE_DATE = model.CROOT_REASAON_DATE;

            model.CPREVENTIVE_ACTION_MAN = model.CROOT_REASON_MAN;
            model.CPREVENTIVE_ACTION_USER_NAME = model.CROOT_REASON_USER_NAME;
            model.CPREVENTIVE_ACTION_DATE = model.CROOT_REASAON_DATE;


            Dictionary<string, string> roleDict = new Dictionary<string, string>();

            string nightRoleCode = "";
            string topDetpNo = "";
            bool isDeal = Common.CheckNodeIsTheLastToDeal(dto, _db);
            if (model.Mode == 2)
            {
                
                if (isDeal)
                {
                    // 纠正/预防措施效果确认
                    model.CCURR_NODE = "纠正/预防措施效果确认";
                    nodeList = await workFlow.CreateDealNodeByProcessId(dto.Id, dto.UserName, model.CDATETIME_CREATED, model.CCURR_NODE, model.CRESP_PROCESS_ID, "PZ", 2);

                    if (nodeList != null && nodeList.Count > 0)
                    {
                        nodeList = nodeList.Take(1).ToList();
                    }
                    nodeList.ForEach(p => p.CEXAMINE_KIND = "03");

                    model.CCURR_NODE_ID = nodeList[0].CID;
                    model.CCURR_STATUS = 1;

                }
            }

            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_EFFECT_PREVENTIVE";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_EFFECT_PREVENTIVE' and cbid={model.CID} and (ckind='03' or ckind='04' or ckind='05' or ckind='06')";

            try
            {
                await _db.BeginTranAsync();

                // 修改主表

                await _db.Updateable<TBL_QC_EFFECT_PREVENTIVE>(model)
                    .UpdateColumns(p => new {
                        p.CCURR_NODE,
                        p.CCURR_NODE_ID,
                        p.CCURR_STATUS,

                        p.CRESP_PROCESS_ID,//责任工序
                        p.CRESP_PROCESS,
                        p.CLEADERS,//主导
                        p.CMEMBERS,

                        p.CCONTAINMENTS,//即时对策
                        p.COWNER,
                        p.COWNER_USER_NAME,
                        p.COWNER_DATE,

                        p.CROOT_REASON,// 不良发生原因
                        p.CROOT_REASAON_DATE,
                        p.CROOT_REASON_MAN,
                        p.CROOT_REASON_USER_NAME,

                        p.CCAUSE_FOR_ESCAPE,
                        p.CCAUSE_FOR_ESCAPE_DATE,
                        p.CCAUSE_FOR_ESCAPE_MAN,
                        p.CCAUSE_FOR_ESCAPE_USER_NAME,
                        p.CSIMILAR_EFFECT,

                        p.CLONG_COUNTERMEASURE,
                        p.CLONG_COUNTERMEASURE_DATE,
                        p.CLONG_COUNTERMEASURE_MAN,
                        p.CLONG_COUNTERMEASURE_USER_NAME,

                        p.CPREVENTIVE_ACTION,
                        p.CPREVENTIVE_ACTION_DATE,
                        p.CPREVENTIVE_ACTION_MAN,
                        p.CPREVENTIVE_ACTION_USER_NAME
                    }).ExecuteCommandAsync();

                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2 && isDeal)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    
                }

                // 更新节点状态
                if (model.ExamineNode != null)
                {
                    workFlow.UpdateNode(model.ExamineNode.CID);
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                if (ex.Message.IndexOf("udx_qc_effect_preventive_01") >= 0)
                {
                    throw new Exception($"编号重复：{ex.Message}，请稍后重试");
                }
                else
                {
                    throw new Exception($"保存业务处理单异常：{ex.Message}");
                }
            }
        }

        /// <summary>
        ///  保存预防措施确认
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveEffectConfirm(TBL_QC_EFFECT_PREVENTIVE model)
		{
			List<TBL_QC_DEAL_NODE> nodeList = null;



			WorkFlow workFlow = new WorkFlow(_db);
			ExamineDto dto = new ExamineDto
			{
				UserName = model.CUSER_CREATED,
				Id = model.CID,
				DealContent = "同意",
				DealResult = 1
			};

            model.CCONFIRM_MAN = model.RealName;
			model.CCONFIRM_USER_NAME = model.CUSER_CREATED;
			model.CCONFIRM_DATE = model.CDATETIME_CREATED;


			string nightRoleCode = "PZZG-WB";
			if (model.Mode == 2)
			{


                //nightRoleCode = "PZZG-WB";
                //model.CCURR_NODE = "主管确认效果";
                //nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "UN-19", model.CRECE_DEPT_NO, nightRoleCode, 2);

                //nodeList.ForEach(p => p.CEXAMINE_KIND = "01");

                ////// 发起人主管确认
                ////model.CCURR_NODE = "主管确认效果";
                ////            nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "03", "品质部", nightRoleCode, 2);

                //品质经理审批
                var deptNo = "03";//品质部门
                nightRoleCode = "";
                model.CCURR_NODE = "品质经理审批";
                nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "UN-18", deptNo, nightRoleCode, 2);
                if (nodeList!=null && nodeList.Count>0)
                {
                    nodeList = nodeList.Take(1).ToList();
                }
                nodeList.ForEach(p => p.CEXAMINE_KIND = "04");

                model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}

			foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_EFFECT_PREVENTIVE";
				}
			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_EFFECT_PREVENTIVE' and cbid={model.CID} and ckind='07'";

			try
			{
				await _db.BeginTranAsync();

				// 修改主表

				await _db.Updateable<TBL_QC_EFFECT_PREVENTIVE>(model)
					.UpdateColumns(p => new {
						p.CCURR_NODE,
						p.CCURR_NODE_ID,
						p.CCURR_STATUS,
						p.CEFFECT_CONFIRM,
						p.CIS_UPDATE_FMEA,
						p.CIS_UPDATE_CONTROL,

						p.CCONFIRM_DATE,
						p.CCONFIRM_MAN,
						p.CCONFIRM_USER_NAME
						
					}).ExecuteCommandAsync();

				// 删除附件
				await _db.Ado.ExecuteCommandAsync(sql);
				await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

				if (model.Mode == 2)
				{
					// 提交
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
					// 更新节点状态
					if (model.ExamineNode != null)
					{
						workFlow.UpdateNode(model.ExamineNode.CID);
					}
				}

				await _db.CommitTranAsync();

				// 发送消息
				if (model.Mode == 2)
				{
					PushMessage(model, nodeList, 1, "", _db);
				}
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				if (ex.Message.IndexOf("udx_qc_effect_preventive_01") >= 0)
				{
					throw new Exception($"编号重复：{ex.Message}，请稍后重试");
				}
				else
				{
					throw new Exception($"保存业务处理单异常：{ex.Message}");
				}
			}
		}

        /// <summary>
        ///  FMEA/变更控制修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveFMEAControl(TBL_QC_EFFECT_PREVENTIVE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;



            WorkFlow workFlow = new WorkFlow(_db);
            ExamineDto dto = new ExamineDto
            {
                UserName = model.CUSER_CREATED,
                Id = model.CID,
                DealContent = "同意",
                DealResult = 1
            };

            model.CCONFIRM_MAN = model.RealName;
            model.CCONFIRM_USER_NAME = model.CUSER_CREATED;
            model.CCONFIRM_DATE = model.CDATETIME_CREATED;


            string nightRoleCode = "PZZG-WB";
            if (model.Mode == 2)
            {


                //nightRoleCode = "PZZG-WB";
                //model.CCURR_NODE = "主管确认效果";
                //nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "UN-19", model.CRECE_DEPT_NO, nightRoleCode, 2);

                //nodeList.ForEach(p => p.CEXAMINE_KIND = "01");

                ////// 发起人主管确认
                ////model.CCURR_NODE = "主管确认效果";
                ////            nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "03", "品质部", nightRoleCode, 2);

               
                var deptNo = "";
                nightRoleCode = "";
                model.CCURR_NODE = "管理者代表审批";

                nodeList = await workFlow.CreateDealNodeByProcessId(dto.Id, dto.UserName, model.CDATETIME_CREATED, model.CCURR_NODE, model.CRESP_PROCESS_ID, "GY", 2);

                if (nodeList != null && nodeList.Count > 0)
                {
                    nodeList = nodeList.Take(1).ToList();
                }
                nodeList.ForEach(p => p.CEXAMINE_KIND = "01");

                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }

            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_EFFECT_PREVENTIVE";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_EFFECT_PREVENTIVE' and cbid={model.CID} and ckind='07'";

            try
            {
                await _db.BeginTranAsync();

                // 修改主表

                await _db.Updateable<TBL_QC_EFFECT_PREVENTIVE>(model)
                    .UpdateColumns(p => new {
                        p.CCURR_NODE,
                        p.CCURR_NODE_ID,
                        p.CCURR_STATUS,
                        p.CEFFECT_CONFIRM,
                        p.CIS_UPDATE_FMEA,
                        p.CIS_UPDATE_CONTROL,

                        p.CCONFIRM_DATE,
                        p.CCONFIRM_MAN,
                        p.CCONFIRM_USER_NAME

                    }).ExecuteCommandAsync();

                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    if (model.ExamineNode != null)
                    {
                        workFlow.UpdateNode(model.ExamineNode.CID);
                    }
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                if (ex.Message.IndexOf("udx_qc_effect_preventive_01") >= 0)
                {
                    throw new Exception($"编号重复：{ex.Message}，请稍后重试");
                }
                else
                {
                    throw new Exception($"保存业务处理单异常：{ex.Message}");
                }
            }
        }

        /// <summary>
        /// 审批单据
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> Examine(ExamineBillDto dto)
        {
            string nextRoleCode = "";
            string currNode = "";
            bool result = false;
            TBL_QC_EFFECT_PREVENTIVE model = null;
            switch (dto.NodeName)
            {
                case "部门主管确认":
                    nextRoleCode = "UN-18";
                    currNode = "部门经理审批";
                    result= await ExamineBill(dto, currNode,"03", nextRoleCode, "PZZG-WB", 2);
                    break;
                case "部门经理审批":
					////nextRoleCode = "PZZJ";
					////currNode = "品质总监核准";
					////result= await ExamineBill(dto, currNode,"", nextRoleCode, "", 2);
					//currNode = "接受部门处理";
					//result = await JumpReciveMan(dto);
                    currNode = "原因分析及对策制定";
                    result = await JumpAnalyzeReasonAction(dto, currNode, 2);
                    break;
                //case "品质总监核准":   //  已取消              
                //    currNode = "接受部门处理";
                //    result = await JumpReciveMan(dto);
                //    break;
                case "接受部门经理审批":
					currNode = "效果确认";
                    model = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>().Where(p => p.CID == dto.Id).FirstAsync();
                    long userId = Common.GetUserId(model.CUSER_CREATED, _db);
                    result = await JumpBySpecialUser(dto, model, userId, model.CUSER_CREATED, model.CAPPLY_NAME, currNode, 1);
					break;
				case "主管确认效果":
					nextRoleCode = "UN-18";
					currNode = "经理确认效果";
					result = await ExamineBill(dto, currNode,"03", nextRoleCode, "", 2);
					break;
                case "经理确认效果":
					nextRoleCode = "";// 原来的值：PZZJ
					currNode = "经理确认效果";
					result = await ExamineBill(dto, currNode, "", nextRoleCode, "", 2,true);
					break;
                case "品质经理审批":
                    currNode = "FMEA/变更控制修改";
                    result = await JumpFMEAControl(dto, currNode, 2);
                    
                    break;
                case "管理者代表审批":
                    nextRoleCode = "";
                    currNode = "管理者代表审批";
                    result = await ExamineBill(dto, currNode, "", nextRoleCode, "", 2, true);
                    break;
                case "总监"://取消
					nextRoleCode = "";
					currNode = "总监";
					result = await ExamineBill(dto, currNode, "", nextRoleCode, "",2, true);
					break;

            }

            return result;
        }

		/// <summary>
		/// 审批业务单
		/// </summary>
		/// <param name="dto"></param>
		/// <param name="currNode"></param>
		/// <param name="deptNo"></param>
		/// <param name="nextRoleCode"></param>
		/// <param name="nightRoleCode"></param>
		/// <param name="nodeKind"></param>
		/// <param name="isEndNode"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		private async Task<bool> ExamineBill(ExamineBillDto dto, string currNode,string deptNo, string nextRoleCode, string nightRoleCode, int nodeKind, bool isEndNode=false)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";
		    

			WorkFlow workFlow = new WorkFlow(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_EFFECT_PREVENTIVE model = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
            {
                model.CCURR_NODE = currNode;
                // 同意
                if (isEndNode)
                {
                    model.CIS_FINISH = 1;
					model.CCURR_STATUS = 2;
                }
                else
                {
					if (string.IsNullOrEmpty(deptNo))
					{
						nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, nextRoleCode, nightRoleCode, nodeKind);
					}
					else
					{
						nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, nextRoleCode,deptNo, nightRoleCode, nodeKind);
					}
                    model.CCURR_NODE_ID = nodeList[0].CID;
                    model.CCURR_STATUS = 1;
                }
            }
            else if (dto.DealResult == 2)
            {
                // 退回
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("退回必须填写原因");
                }

				if (string.IsNullOrEmpty(dto.ToNodeName))
				{
					//throw new Exception("退回必须指定节点");
                    model.CCURR_NODE = "未提交";
                    model.CCURR_NODE_ID = 0;
					model.CCURR_STATUS = 0;
					model.Mode = 1;
                }
				else
				{
                    var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                    model.CCURR_NODE = dto.ToNodeName;
                    model.CCURR_NODE_ID = node.CID;
                    nodeList.Add(node);
                }
            }
            else
            {
				if (string.IsNullOrEmpty(dto.DealContent))
				{
					throw new Exception("必须注明不同意原因");
				}
                model.CCURR_STATUS = 2;
                model.CIS_FINISH = 1;
			}

			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				sql = $"update TBL_QC_EFFECT_PREVENTIVE set CCURR_NODE='{model.CCURR_NODE}'," +
					$"CCURR_NODE_ID={model.CCURR_NODE_ID}, CCURR_STATUS = {model.CCURR_STATUS},CDATETIME_MODIFIED = getDate()";
                if (dto.DealResult == 3)
                {
                    sql += $",CIS_FINISH=1,CRESULT='NG',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";
                }
                else
                {
                    if (isEndNode)
                    {
						sql += $",CIS_FINISH=1,CRESULT='OK',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";
					}
                }
                sql += $"  where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				
				await _db.CommitTranAsync();

                if (model.CIS_FINISH == 1)
                {
					// 全部节点发送消息
					Common.PushMessage(dto.Id, "纠正及预防措施报告", currNode, dto.DealResult, dto.UserName, dto.RealName, dto.DealContent, _db);
                }
                else {
					PushMessage(model, nodeList, dto.DealResult, dto.DealContent, _db);
				}


				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}


        //原因分析及对策制定
        private async Task<bool> JumpAnalyzeReasonAction(ExamineBillDto dto, string currNode,  int nodeKind, bool isEndNode = false)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";
            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_EFFECT_PREVENTIVE model = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
            {
                model.CCURR_NODE = currNode;
                // 同意
                if (isEndNode)
                {
                    model.CIS_FINISH = 1;
                    model.CCURR_STATUS = 2;
                }
                else
                {
                    long userId = 0;
                    if (dto.DealResult == 1)
                    {
                        userId = Common.GetUserId(model.CRECE_USER_NAME, _db);
                        if (userId == 0)
                        {
                            throw new Exception($"接受人{model.CRECE_MAN}不存在");
                        }
                    }

                    //IPQC主管节点
                    var ipqcZgNodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "PZB-IPQC-GZ", "0304", "", nodeKind);

                    var ipqaNodeList= await workFlow.CreateDealNodeByProcessId(dto.Id, dto.UserName, model.CDATETIME_CREATED, model.CCURR_NODE, model.CRESP_PROCESS_ID, "PZ", nodeKind);

                    var acceptUserNodeList = Common.CreateDealNode(dto.Id, userId, model.CRECE_MAN, model.CRECE_MAN, DateTime.Now, currNode, nodeKind, _db);

                    if (ipqcZgNodeList!=null && ipqcZgNodeList.Count > 0)
					{
						nodeList.Add(ipqcZgNodeList[0]);

                    }

                    if (ipqaNodeList != null && ipqaNodeList.Count > 0)
                    {
						nodeList.Add(ipqaNodeList[0]);

                    }

                    if (acceptUserNodeList != null && acceptUserNodeList.Count > 0)
                    {
                        nodeList.Add(acceptUserNodeList[0]);
                    }

                    model.CCURR_NODE_ID = nodeList[0].CID;
                    model.CCURR_STATUS = 1;
                }
            }
            else if (dto.DealResult == 2)
            {
                // 退回
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("退回必须填写原因");
                }

                if (string.IsNullOrEmpty(dto.ToNodeName))
                {
                    //throw new Exception("退回必须指定节点");
                    model.CCURR_NODE = "未提交";
                    model.CCURR_NODE_ID = 0;
                    model.CCURR_STATUS = 0;
                    model.Mode = 1;
                }
                else
                {
                    var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                    model.CCURR_NODE = dto.ToNodeName;
                    model.CCURR_NODE_ID = node.CID;
                    nodeList.Add(node);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("必须注明不同意原因");
                }
                model.CCURR_STATUS = 2;
                model.CIS_FINISH = 1;
            }

            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                sql = $"update TBL_QC_EFFECT_PREVENTIVE set CCURR_NODE='{model.CCURR_NODE}'," +
                    $"CCURR_NODE_ID={model.CCURR_NODE_ID}, CCURR_STATUS = {model.CCURR_STATUS},CDATETIME_MODIFIED = getDate()";
                if (dto.DealResult == 3)
                {
                    sql += $",CIS_FINISH=1,CRESULT='NG',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";
                }
                else
                {
                    if (isEndNode)
                    {
                        sql += $",CIS_FINISH=1,CRESULT='OK',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";
                    }
                }
                sql += $"  where CID={dto.Id}";
                await _db.Ado.ExecuteCommandAsync(sql);

                // 2.新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                // 3.更新上一节点的处理信息               
                workFlow.UpdateNode(dto, returnNodeName);


                await _db.CommitTranAsync();

                if (model.CIS_FINISH == 1)
                {
                    // 全部节点发送消息
                    Common.PushMessage(dto.Id, "纠正及预防措施报告", currNode, dto.DealResult, dto.UserName, dto.RealName, dto.DealContent, _db);
                }
                else
                {
                    PushMessage(model, nodeList, dto.DealResult, dto.DealContent, _db);
                }


                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        //FMEA/变更控制修改
        private async Task<bool> JumpFMEAControl(ExamineBillDto dto, string currNode, int nodeKind)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";
            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_EFFECT_PREVENTIVE model = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
            {
                model.CCURR_NODE = currNode;
              
                nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "UN-18", "03", "", 2);

                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }
            else if (dto.DealResult == 2)
            {
                // 退回
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("退回必须填写原因");
                }

                if (string.IsNullOrEmpty(dto.ToNodeName))
                {
                    //throw new Exception("退回必须指定节点");
                    model.CCURR_NODE = "未提交";
                    model.CCURR_NODE_ID = 0;
                    model.CCURR_STATUS = 0;
                    model.Mode = 1;
                }
                else
                {
                    var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                    model.CCURR_NODE = dto.ToNodeName;
                    model.CCURR_NODE_ID = node.CID;
                    nodeList.Add(node);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("必须注明不同意原因");
                }
                model.CCURR_STATUS = 2;
                model.CIS_FINISH = 1;
            }

            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                sql = $"update TBL_QC_EFFECT_PREVENTIVE set CCURR_NODE='{model.CCURR_NODE}'," +
                    $"CCURR_NODE_ID={model.CCURR_NODE_ID}, CCURR_STATUS = {model.CCURR_STATUS},CDATETIME_MODIFIED = getDate()";
                if (dto.DealResult == 3)
                {
                    sql += $",CIS_FINISH=1,CRESULT='NG',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";
                }
                sql += $"  where CID={dto.Id}";
                await _db.Ado.ExecuteCommandAsync(sql);

                // 2.新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                // 3.更新上一节点的处理信息               
                workFlow.UpdateNode(dto, returnNodeName);


                await _db.CommitTranAsync();

                if (model.CIS_FINISH == 1)
                {
                    // 全部节点发送消息
                    Common.PushMessage(dto.Id, "纠正及预防措施报告", currNode, dto.DealResult, dto.UserName, dto.RealName, dto.DealContent, _db);
                }
                else
                {
                    PushMessage(model, nodeList, dto.DealResult, dto.DealContent, _db);
                }


                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        public async Task<bool> JumpReciveMan(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			WorkFlow workFlow = new WorkFlow(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_EFFECT_PREVENTIVE model = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>().Where(p => p.CID == dto.Id).FirstAsync();

            long userId = 0;
			if (dto.DealResult == 1)
			{
                userId = Common.GetUserId(model.CRECE_USER_NAME,_db);
                if (userId == 0)
                {
                    throw new Exception($"接受人{model.CRECE_MAN}不存在");
                }
			}


            return await JumpBySpecialUser(dto, model, userId, model.CRECE_USER_NAME, model.CRECE_MAN, "接受部门处理", 1);

		}

		public async Task<bool> JumpBySpecialUser(ExamineBillDto dto,TBL_QC_EFFECT_PREVENTIVE model,long userId,string userName,string realName,string nodeName,int nodeKind)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			WorkFlow workFlow = new WorkFlow(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			if (dto.DealResult == 1)
			{
				
				model.CCURR_NODE = nodeName;
				// 同意
				nodeList = Common.CreateDealNode(dto.Id, userId, userName, realName, DateTime.Now, nodeName, nodeKind, _db);

				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			else if (dto.DealResult == 2)
			{
				// 退回
				if (string.IsNullOrEmpty(dto.DealContent))
				{
					throw new Exception("退回必须填写原因");
				}

				if (string.IsNullOrEmpty(dto.ToNodeName))
				{
                    //throw new Exception("退回必须指定节点");
                    model.CCURR_NODE = "未提交";
                    model.CCURR_NODE_ID = 0;
                    model.CCURR_STATUS = 0;
                    model.Mode = 1;
                }
				else
				{
                    var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                    model.CCURR_NODE = dto.ToNodeName;
                    model.CCURR_NODE_ID = node.CID;
                    nodeList.Add(node);
                }
			}
			else
			{
				if (string.IsNullOrEmpty(dto.DealContent))
				{
					throw new Exception("必须注明不同意原因");
				}
				model.CCURR_STATUS = 2;
				model.CIS_FINISH = 1;
			}

			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				sql = $"update TBL_QC_EFFECT_PREVENTIVE set CCURR_NODE='{model.CCURR_NODE}'," +
					$"CCURR_NODE_ID={model.CCURR_NODE_ID}, CCURR_STATUS = {model.CCURR_STATUS},CDATETIME_MODIFIED = getDate()";
				if (dto.DealResult == 3)
				{
					sql += $",CIS_FINISH=1,CRESULT='NG',CRESULT_DESC='{dto.DealContent}'";
				}

				sql += $"  where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);


				await _db.CommitTranAsync();

				if (model.CIS_FINISH == 1)
				{
					// 全部节点发送消息
				}
				else
				{
					PushMessage(model, nodeList, dto.DealResult, dto.DealContent, _db);
				}


				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

        private bool PushMessage(TBL_QC_EFFECT_PREVENTIVE data, string userName, SqlSugarClient db)
		{
			return PushMessage(data, userName, 1, "", db);
		}

		public bool PushMessage(TBL_QC_EFFECT_PREVENTIVE data, List<TBL_QC_DEAL_NODE> nodeList, int dealResult, string reason, SqlSugarClient db)
		{
            if (nodeList == null || nodeList.Count == 0)
                return true;

			string users = string.Join(",", nodeList.Select(p => p.CDEAL_MAN));
			return PushMessage(data, users.Replace(",", "','"), dealResult, reason, db);
		}

		private bool PushMessage(TBL_QC_EFFECT_PREVENTIVE data, string userName, int dealResult, string reason, SqlSugarClient db)
		{
			if (string.IsNullOrEmpty(userName))
			{
				return false;
			}

			userName = "测试";

            string title = "";
            string content = "";


			if (dealResult == 2)
			{
				title = $"您处理的纠正及预防措施报告被退回，原因：{reason}";
			}
			else
			{
				title = $"您有一条纠正及预防措施报告待处理[{data.CCURR_NODE}]";
			}

			content = $"编号：{data.CNO}；发起人：{data.CAPPLY_DATE}；发起部门：{data.CINIT_DEPT}；接受部门：{data.CRECE_DEPT}；发出原因：{data.CREASON}；风险数量：{data.CRISK_QTY}；";


            return  Common.PushMessage(title, content, userName, dealResult, reason, _db);
		}

		


        public async Task<TBL_QC_EFFECT_PREVENTIVE> GetBillDetail(long id)
        {
            TBL_QC_EFFECT_PREVENTIVE model = await _db.Queryable<TBL_QC_EFFECT_PREVENTIVE>().Where((a) => a.CID == id).FirstAsync();

            if (model == null)
            {
                throw new Exception("返工单不存在");
            }

            string  currNode = model.CCURR_NODE.ToString();

            // 获取附件
            model.AttachList = await _db.Queryable<TBL_QC_ATTACHES>().Where(p=>p.CMAIN_ID == id).ToListAsync();
			model.NodeList = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CMAIN_ID == id)
				.OrderByDescending(p => p.CID).ToListAsync();


			return model;

        }


		private string MakeNo()
		{
			DateTime sDate = DateTime.Now;
			DateTime eDate = DateTime.Now;

			string dateStr = DateTime.Today.ToString("yyyyMMdd");

			if (DateTime.Now.Hour >= 8)
			{
				sDate = DateTime.Today.AddHours(8);
				eDate = DateTime.Today.AddDays(1).AddHours(8);
			}
			else
			{
				sDate = DateTime.Today.AddDays(-1).AddHours(8);
				eDate = DateTime.Today.AddHours(8);
				dateStr = sDate.ToString("yyyyMMdd");
			}
			string sql = $"select top 1 cno  from TBL_QC_EFFECT_PREVENTIVE where CAPPLY_DATE>='{sDate.ToString("yyyy-MM-dd HH:00")}' and CAPPLY_DATE<'{eDate.ToString("yyyy-MM-dd HH:00")}' order by cno desc";

			DataTable dt = _db.Ado.GetDataTable(sql);

			int count = 0;
			string no = "";
			if (dt != null && dt.Rows.Count > 0)
			{
				no = dt.Rows[0][0].ToString();
				string[] tmpArr = no.Split('-');
				count = int.Parse(tmpArr[2]);
			}

			count++;

			string newNo = $"CAR-{dateStr}-{count.ToString().PadLeft(4, '0')}";
			return newNo;

		}

        private async Task<Dictionary<string, string>> GetRoleListByUserName(string userName)
        {
            string sql = $"select distinct crole_code,crole_name from VM_ROLE_EMP where cuser_name='{userName}'";
            DataTable dt = await _db.Ado.GetDataTableAsync(sql);
            Dictionary<string, string> roleDict = new Dictionary<string, string>();
            foreach (DataRow dr in dt.Rows)
            {
                roleDict.Add(dr[0].ToString(), dr[1].ToString());
            }

            return roleDict;
        }
	}
}
