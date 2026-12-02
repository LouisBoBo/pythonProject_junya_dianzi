using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System;
using System.Data;
using System.IO.Pipelines;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 停产通知单
    /// </summary>
    public class StopProdNotice    
    {

        private SqlSugarClient _db;
        private ILogger _logger;    

        public StopProdNotice(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 我发起的停产通知单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_STOP_PROD_NOTICE>> BillIsMyLauch(StopProdNoticeSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>()
                .Where(p => p.CUSER_CREATED.Equals(dto.LoginUserName))
                .WhereIF(dto.SDate != null, p => p.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, p => p.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
                .WhereIF(dto.FinishStatus !=2, p => p.CIS_FINISH.Equals(dto.FinishStatus))
				.WhereIF(!string.IsNullOrEmpty(dto.ProcessName), p => p.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
				.WhereIF(!string.IsNullOrEmpty(dto.OccurProcessName), p => p.COCCUR_PROCESS_NAME.Contains(dto.OccurProcessName))
                 .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), p => p.CITEM_NOS.Contains(dto.ItemNo))
				  .WhereIF(!string.IsNullOrEmpty(dto.StopDesc), p => p.CSTOP_DESC.Contains(dto.StopDesc))
				   .WhereIF(!string.IsNullOrEmpty(dto.Category), p => p.CCATEGORY.Equals(dto.Category))
				.OrderByDescending(p => p.CID)
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }

        /// <summary>
        /// 我待审批的停产通知单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_STOP_PROD_NOTICE>> WatingForExaminBillForMe(StopProdNoticeSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE, TBL_QC_DEAL_NODE>((a, b) => a.CID == b.CMAIN_ID && a.CCURR_NODE == b.CNAME)
                .Where((a, b) => b.CDEAL_USER_NAME.Equals(dto.LoginUserName) && b.CIS_DEAL == 0 && a.CCURR_STATUS < 3)
                .WhereIF(dto.SDate != null, (a, b) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, (a, b) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
				.WhereIF(!string.IsNullOrEmpty(dto.OccurProcessName), (a, b) => a.COCCUR_PROCESS_NAME.Equals(dto.OccurProcessName))
				.WhereIF(!string.IsNullOrEmpty(dto.Category), (a, b) => a.CCATEGORY.Equals(dto.Category))
				.WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a, b) => a.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.StopDesc), (a, b) => a.CSTOP_DESC.Contains(dto.StopDesc))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a, b) => a.CITEM_NOS.Contains(dto.ItemNo))
                .OrderByDescending((a, b) => a.CID)
                .Select((a, b) => new TBL_QC_STOP_PROD_NOTICE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    ExamineNode = b
                })
                .ToListAsync();

            dto.TotalRowCount = totalNumber;
            return list;
        }

		/// <summary>
		/// 停产通知单查询
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
        public async Task<List<TBL_QC_STOP_PROD_NOTICE>> Search(StopProdNoticeSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>()
                .WhereIF(dto.SDate != null, (a) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, (a) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a) => a.CITEM_NOS.Equals(dto.ItemNo))
                .WhereIF(!string.IsNullOrEmpty(dto.StopDesc), (a) => a.CSTOP_DESC.Equals(dto.StopDesc))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a) => a.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
				.WhereIF(!string.IsNullOrEmpty(dto.Category), (a) => a.CCATEGORY.Equals(dto.Category))
				.WhereIF(!string.IsNullOrEmpty(dto.OccurProcessName), (a) => a.COCCUR_PROCESS_NAME.Equals(dto.OccurProcessName))				
				.WhereIF(!string.IsNullOrEmpty(dto.CurrNodeName), (a) => a.CCURR_NODE.Contains(dto.CurrNodeName))
                .WhereIF(dto.CurrStatus > 0, (a) => a.CCURR_STATUS.Equals(dto.CurrStatus))
                .WhereIF(dto.FinishStatus != 2, (a) => a.CIS_FINISH.Equals(dto.FinishStatus))
                .OrderByDescending(p => p.CID)                
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }
        
        /// <summary>
        ///  保存停产通知单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveDealBill(TBL_QC_STOP_PROD_NOTICE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new();

            bool isAdd = model.CID == 0 ? true : false;

            if (isAdd)
            {
                model.CID = YitIdHelper.NextId();
            }
            model.CSHIFT_NO = Common.GetShiftNo(model.CDATETIME_CREATED);
			
            WorkFlow workFlow = new(_db);

            ExamineDto dto = new()
            {
                UserName = model.CUSER_CREATED,
                Id = model.CID
            };

			if (model.Mode == 2)
            {
				//责任工序对应的生产主管和工艺工程师会签
				// 1.责任工序对应主管
				//var tmpNodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "发起停产通知单", "生产/工艺会签", model.CRESP_PROCESS_ID, "ZG",2);
				//if (tmpNodeList != null && tmpNodeList.Count > 0)
				//{
				//	tmpNodeList.ForEach(p => p.CEXAMINE_KIND ="ZG");
				//	nodeList.AddRange(tmpNodeList);
				//}
				// 2.责任工序对应工艺工程师
				//tmpNodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "发起停产通知单", "生产/工艺会签", model.CRESP_PROCESS_ID, "GY", 2);
				//if (tmpNodeList != null && tmpNodeList.Count > 0)
				//{
				//	tmpNodeList.ForEach(p => p.CEXAMINE_KIND = "GY");
				//	nodeList.AddRange(tmpNodeList);
				//}

				//model.CCURR_NODE = "生产/工艺会签";

				model.CCURR_NODE = "品质经理审核";
				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "03", "品质部", "", 2);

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
                    item.CBID =model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_STOP_PROD_NOTICE";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_STOP_PROD_NOTICE' and cbid={model.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                if (isAdd)
                {
                    model.CNO = MakeNo();
                    await _db.Insertable<TBL_QC_STOP_PROD_NOTICE>(model).ExecuteCommandAsync();
                }
                else
                {
                    await _db.Updateable<TBL_QC_STOP_PROD_NOTICE>(model).ExecuteCommandAsync();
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
                if (nodeList.Count > 0)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                if (ex.Message.IndexOf("udx_qc_stop_prod_notice_01") >= 0)
                {
                    throw new Exception($"编号重复：{ex.Message}，请稍后重试");
                }
                else
                {
                    throw new Exception($"保存特采申请单异常：{ex.Message}");
                }
            }
        }

		/// <summary>
		/// 生产和工艺会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineProdAndGYSign(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new WorkFlow(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();
			string filter = "";
			if (dto.Kind == "ZG")
			{
				filter = "CGY_CONFIRM_MAN=''";
			}
			else
			{
				filter = "CSC_CONFIRM_MAN=''";
			}

			// 判断会签是否完成
			//sql = $"select count(cid) from TBL_QC_STOP_PROD_NOTICE where CID={dto.Id} and {filter}";
			//DataTable dt = await _db.Ado.GetDataTableAsync(sql);
			//int count = int.Parse(dt.Rows[0][0].ToString());

			bool isTheLast = Common.CheckNodeIsTheLastToDeal(dto, _db);

			if (isTheLast)
			{
				// 会签已完成，转到下一环节
				model.CCURR_NODE = "品质经理";
				nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "03", "品质部", "", 2);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}

			sql = "update TBL_QC_STOP_PROD_NOTICE set ";
			if (dto.Kind == "ZG")
			{
				sql += $" CSC_CONFIRM_MAN='{dto.RealName}',CSC_CONFIRM_USER_NAME='{dto.UserName}',CSC_CONFIRM_DATE=getdate()";
			}
			else
			{
				sql += $" CGY_CONFIRM_MAN='{dto.RealName}',CGY_CONFIRM_USER_NAME='{dto.UserName}',CGY_CONFIRM_DATE=getdate()";
			}
			try
			{
				await _db.BeginTranAsync();

				// 会签完成
				if (isTheLast)
				{
					// 1.更新当前节点
					sql += $",CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} ";					

					// 2.新增下一个节点
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				}

				// 更新主表
				sql += $" where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 品质经理审核
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExaminePZJL(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();
						

			if (dto.DealResult == 1)
			{
				// 会签已完成，转到下一环节
				//model.CCURR_NODE = "品质总监批准";
				//nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "PZZJ", 2);

				model.CCURR_NODE = "改善方案或临时对策";
				nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "品质经理审核", model.CCURR_NODE, model.CRESP_PROCESS_ID, "ZG", 1);
				
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			else
			{
				// 退回（不允许退回）
				if (string.IsNullOrEmpty(dto.DealContent))
				{
					throw new Exception("退回必须填写原因");
				}

				if (string.IsNullOrEmpty(dto.ToNodeName))
				{
					throw new Exception("退回必须指定节点");
				}

				//dealResult = "退回";
				var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

				model.CCURR_NODE = dto.ToNodeName;
				model.CCURR_NODE_ID = node.CID;
				nodeList.Add(node);
			}

			sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID}";
			
			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
			
				if (dto.DealResult == 1)
				{
					sql += $",CPZ_EXAMINE_MAN='{dto.RealName}',CPZ_EXAMINE_USER_NAME='{dto.UserName}',CPZ_EXAMINE_DATE=getdate()";
				}
				// 更新主表
				sql += $" where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);


				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

			
				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				await _db.CommitTranAsync();

				if (nodeList.Count>0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 品质总监批准
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ApprovalPZZJ(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();


			if (dto.DealResult == 1)
			{
				// 会签已完成，转到下一环节
				if (model.CCATEGORY == "03")
				{
					// 设备异常
					nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "品质总监批准", "改善方案", model.CRESP_PROCESS_ID, "SB", 1);
				}
				else
				{
					// 非设备异常，工艺部确认方案
					nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "品质总监批准", "改善方案", model.CRESP_PROCESS_ID, "GY", 1);
				}
				model.CCURR_NODE = "改善方案";				
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			else
			{
				// 退回（不允许退回）
				if (string.IsNullOrEmpty(dto.DealContent))
				{
					throw new Exception("退回必须填写原因");
				}

				if (string.IsNullOrEmpty(dto.ToNodeName))
				{
					throw new Exception("退回必须指定节点");
				}

				//dealResult = "退回";
				var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

				model.CCURR_NODE = dto.ToNodeName;
				model.CCURR_NODE_ID = node.CID;
				nodeList.Add(node);
			}

			sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID}";

			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				
				if (dto.DealResult == 1)
				{
					sql += $",CPZ_APPROVE_MAN='{dto.RealName}',CPZ_APPROVE_USER_NAME='{dto.UserName}',CPZ_APPROVE_DATE=getdate()";
				}
				// 更新主表
				sql += $" where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);


				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();


				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		///  保存改善方案
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> SaveImproveScheme(TBL_QC_STOP_PROD_NOTICE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new();

			WorkFlow workFlow = new(_db);

			ExamineDto dto = new()
			{
				UserName = model.CUSER_CREATED,
				Id = model.CID
			};

			string signDeptNos = "02,11,1401";
			//string signRoleNo = "FGLD";

			foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_STOP_PROD_NOTICE";
					item.CKIND = "02";
				}
			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_STOP_PROD_NOTICE' and cbid={model.CID} and ckind='02'";


			if (model.Mode == 2)
			{
				// 会签
				model.CCURR_NODE = "部门经理会签";
				if (model.CCATEGORY == "03") // 设备异常
				{
					signDeptNos = "02,11,06,1401";// 计划
				}
				nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, signDeptNos);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;

				//var tmpNodeList = await workFlow.CreateSignNodesByRoleNos(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, signRoleNo);
				//if (tmpNodeList.Count > 0)
				//{ 
				//	nodeList.AddRange(tmpNodeList);
				//}
			}
			

			try
			{
				await _db.BeginTranAsync();

                //先删除附件
                await _db.Ado.ExecuteCommandAsync(sql);

                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

				if (model.Mode == 2)
				{
					// 提交
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
					// 更新节点状态
					workFlow.UpdateNode(model.ExamineNode.CID);
				}
                // 保存表单临时对策
               await _db.Updateable<TBL_QC_STOP_PROD_NOTICE>(model).UpdateColumns(p => new
                {
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID,
                    p.CTEMP_SCHEME,
                    p.CSCHEME_IN_MAN,
                    p.CSCHEME_IN_USER_NAME,
                    p.CSCHEME_IN_DATE,
                    p.CPRE_FINISH_DATE
                }).ExecuteCommandAsync();

				await InsertDealNode(model.CID,model.CCURR_NODE_ID, model.CUSER_CREATED, DateTime.Now, model.CCATEGORY);

				await _db.CommitTranAsync();

				// 发送消息
				if (nodeList.Count>0)
				{
					PushMessage(model, nodeList, 1, "", _db);
				}
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"保存改善方案或临时对策异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 部门会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineSign(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

			// 判断会签是否完成()
			//sql = $"select count(cid) from TBL_QC_STOP_PROD_NOTICE_NODE where chid={dto.Id} and CDEAL_RESULT=0 and CNODE_ID={model.CCURR_NODE_ID} and CKIND!='01'";
			//DataTable dt = await _db.Ado.GetDataTableAsync(sql);
			//int count = int.Parse(dt.Rows[0][0].ToString());

			bool isTheLast = Common.CheckNodeIsTheLastToDeal(dto, _db);

			if (isTheLast)
			{
				// 会签已完成，转到下一环节
				//model.CCURR_NODE = "总经理批准";
				//nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经理", "", 2);

				model.CCURR_NODE = "分管领导审批";
				nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "FGLD", 2);


				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			
			try
			{
				await _db.BeginTranAsync();

				// 会签完成
				if (isTheLast)
				{
					// 1.更新当前节点
					sql += $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);

					// 2.新增下一个节点
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				}

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
				await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 分管领导会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineFGLDBAK(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new();

			string sql = "";

			WorkFlow workFlow = new(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

			
			model.CCURR_NODE = "总经理";
			nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
			model.CCURR_NODE_ID = nodeList[0].CID;
			model.CCURR_STATUS = 1;


			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
				await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 分管领导审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineFGLD(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new WorkFlow(_db);



			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

			//string roleNo = "GY";
			//if (model.CCATEGORY == "03")
			//{
			//	roleNo = "SB";
			//}
			if (dto.DealResult == 1)
			{
				model.CCURR_NODE = "总经理审批";
				//nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "总经理批准", model.CCURR_NODE, model.CRESP_PROCESS_ID, roleNo, 1);
				nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;

			}

			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				if (dto.DealResult == 1)
				{
					sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);

					// 2.新增下一个节点
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				}
				else
				{
					// 完成(不同意)
					sql = $"update TBL_QC_STOP_PROD_NOTICE set CRESULT='NG',CRESULT_DESC='{dto.DealContent}'" +
						$",CCURR_STATUS=2,CIS_FINISH=1,CFINISH_TIME=getdate() where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);
				}


				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='FGLD'";
				await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (dto.DealResult == 1)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}
				else
				{
					// 所有处理人发送消息
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 总经理批准
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineZJL(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new WorkFlow(_db);

			

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

			string roleNo = "GY";
			if (model.CCATEGORY == "03")
			{
				roleNo = "SB";// 设备工程师
			}
			if (dto.DealResult == 1)
			{
				model.CCURR_NODE = "制定长期有效纠正措施";
				nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "总经理批准", model.CCURR_NODE, model.CRESP_PROCESS_ID, roleNo, 1);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
				
			}
			
			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				if (dto.DealResult == 1)
				{
					sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);

					// 2.新增下一个节点
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				}
				else
				{
					// 完成(不同意)
					sql = $"update TBL_QC_STOP_PROD_NOTICE set CRESULT='NG',CRESULT_DESC='{dto.DealContent}'" +
						$",CCURR_STATUS=2,CIS_FINISH=1,CFINISH_TIME=getdate() where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);
				}


				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='01'";
				await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (dto.DealResult == 1)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}
				else
				{ 
					// 所有处理人发送消息
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		/// <summary>
		///  制定长期有效纠正措施
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> SaveCorrectScheme(TBL_QC_STOP_PROD_NOTICE model)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new();

			WorkFlow workFlow = new(_db);

			ExamineDto dto = new()
			{
				UserName = model.CUSER_CREATED,
				Id = model.CID
			};

			string deptNo = "11", deptName = "工艺部";

			foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_STOP_PROD_NOTICE";
					item.CKIND = "03";
				}
			}

			if (dto.DealResult == 1)
			{
				model.CCURR_NODE = "长期有效纠正措施审核";
				if (model.CCATEGORY == "03")
				{
					deptNo = "06";
					deptName = "设备部";
				}
				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE, 1, deptNo, deptName, "", 2);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;

			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_STOP_PROD_NOTICE' and cbid={model.CID} and ckind='03'";


			try
			{
				await _db.BeginTranAsync();

                //先删除附件
                await _db.Ado.ExecuteCommandAsync(sql);

                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

				if (model.Mode == 2)
				{
					// 提交
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
					// 更新节点状态
					workFlow.UpdateNode(model.ExamineNode.CID);
				}
				
				await _db.Updateable<TBL_QC_STOP_PROD_NOTICE>(model).UpdateColumns(p => new
				{
					p.CCURR_NODE,
					p.CCURR_NODE_ID,
					p.CCORRECT_SCHEME,
					p.CGY_IN_MAN,
					p.CGY_IN_USER_NAME,
					p.CGY_IN_DATE
				}).ExecuteCommandAsync();


				await _db.CommitTranAsync();

				// 发送消息
				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, "", _db);
				}
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"保存制定长期有效纠正措施异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 制定长期有效纠正措施审核
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineCorrectScheme(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new();

			string sql = "";

			WorkFlow workFlow = new(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

			if (dto.DealResult == 1)
			{
				model.CCURR_NODE = "效果确认";
				nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "制定长期有效纠正措施审核", model.CCURR_NODE, model.CRESP_PROCESS_ID, "PZ", 1);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			else
			{
				//dto.ToNodeName = "原因分析与改善措施";
				// 退回（不允许退回）
				if (string.IsNullOrEmpty(dto.DealContent))
				{
					throw new Exception("退回必须填写原因");
				}

				if (string.IsNullOrEmpty(dto.ToNodeName))
				{
					throw new Exception("退回必须指定节点");
				}

				//dealResult = "退回";
				var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

				model.CCURR_NODE = dto.ToNodeName;
				model.CCURR_NODE_ID = node.CID;
				nodeList.Add(node);
			}


			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID}" +
					$",CGY_EXAMINE_MAN='{dto.RealName}',CGY_EXAMINE_USER_NAME='{dto.UserName}',CGY_EXAMINE_DATE=getdate() where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				//sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
				//	,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
				//await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}

				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

        /// <summary>
        /// 效果确认
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ConfirmResult(TBL_QC_STOP_PROD_NOTICE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new();

            WorkFlow workFlow = new(_db);
			
            ExamineDto dto = new()
            {
                UserName = model.CUSER_CREATED,
                Id = model.CID
            };


            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_STOP_PROD_NOTICE";
                    //item.CKIND = "04";
                }
            }

            if (dto.DealResult == 1)
            {
                model.CCURR_NODE = "效果确认审核";
				//nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE, 2, "03", "品质部", "PZZG-WB", 2);
				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE, 1, "03", "品质部", "", 2);
				model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name = 'TBL_QC_STOP_PROD_NOTICE' and cbid = {model.CID} and (ckind = '04' or ckind = '05' or ckind='06')";


            try
            {
                await _db.BeginTranAsync();

                //先删除附件
                await _db.Ado.ExecuteCommandAsync(sql);

                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    workFlow.UpdateNode(model.ExamineNode.CID);
                }

				// 【改善后生产装款】赋值
				//model.CQA_IN_MAN = model.CIPQA_IN_MAN; // QA记录人姓名
				//model.CQA_IN_USER_NAME = model.CIPQA_IN_USER_NAME; // OA记录人账号
                //model.CQA_IN_DATE = model.CIPQA_IN_DATE; // OA记录时间

                await _db.Updateable<TBL_QC_STOP_PROD_NOTICE>(model).UpdateColumns(p => new
                {
					p.CCURR_NODE,
					p.CCURR_NODE_ID,
                    p.CIPQA_CONFIRM,
                    p.CIPQA_IN_MAN,
                    p.CIPQA_IN_USER_NAME,
                    p.CIPQA_IN_DATE,
					p.CQA_PROD_STATUS,
					p.CQA_IN_MAN,
					p.CQA_IN_USER_NAME,
					p.CQA_IN_DATE,
					
					p.CRESTORE_NOTICE,
					p.CRESTORE_IN_MAN,
					p.CRESTORE_IN_USER_NAME,
					p.CRESTORE_IN_DATE,
				}).ExecuteCommandAsync();

                await _db.CommitTranAsync();

                // 发送消息
                if (nodeList.Count > 0)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存效果确认异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 效果确认审核
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ExamineConfirmResult(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new();

            string sql = "";

            WorkFlow workFlow = new(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
            {
				 // 完成
                //model.CCURR_NODE = "恢复正常生产通知";
                //nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "效果确认审核", model.CCURR_NODE, model.CRESP_PROCESS_ID, "PZ", 1);
                //model.CCURR_NODE_ID = nodeList[0].CID;
                //model.CCURR_STATUS = 1;
            }
            else
            {
                // 退回
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("退回必须填写原因");
                }

                if (string.IsNullOrEmpty(dto.ToNodeName))
                {
                    throw new Exception("退回必须指定节点");
                }

                var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                model.CCURR_NODE = dto.ToNodeName;
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }
			
            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID}" ;

				if (dto.DealResult == 1)
				{
					sql += $",CIPQA_EXAMINE_MAN='{dto.RealName}',CIPQA_EXAMINE_USER_NAME='{dto.UserName}',CIPQA_EXAMINE_DATE=getdate()" +
						$",CQA_EXAMINE_MAN='{dto.RealName}',CQA_EXAMINE_USER_NAME='{dto.UserName}',CQA_EXAMINE_DATE=getdate() " +
						$",CRESTORE_EXAMINE_MAN='{dto.RealName}',CRESTORE_EXAMINE_USER_NAME='{dto.UserName}',CRESTORE_EXAMINE_DATE=getdate() " +
						$",CCURR_STATUS=2,CIS_FINISH=1,CRESULT='OK',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";

				}
				sql += $" where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);


                // 2.新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                // 3.更新上一节点的处理信息               
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
     //           sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED = getdate(), CUSER_MODIFIED = '{dto.UserName}', CREAL_NAME = '{dto.RealName}'
					//, CDEAL_RESULT = '{dto.DealResult}', CDEAL_CONTENT = '{dto.DealContent}' where chid = {dto.Id} and ckind = '{dto.Kind}'";
     //           await _db.Ado.ExecuteCommandAsync(sql);

                await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}
				else
				{
					Common.PushMessage(dto.Id, "停产通知单", "效果确认审核", dto.DealResult, dto.UserName, dto.RealName, dto.DealContent, _db);
				}

				return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 恢复正常生产通知
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> RecoverProduceNotice(TBL_QC_STOP_PROD_NOTICE model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new();
          
            WorkFlow workFlow = new(_db);

            ExamineDto dto = new()
            {
                UserName = model.CUSER_CREATED,
                Id = model.CID
            };

            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_STOP_PROD_NOTICE";
                    item.CKIND = "06";
                }
            }

            if (dto.DealResult == 1)
            {
                model.CCURR_NODE = "恢复正常生产通知审核";
                nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE, 1, "03", "品质部", "", 2);
                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;

            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name = 'TBL_QC_STOP_PROD_NOTICE' and cbid = {model.CID} and ckind = '06'";

            try
            {
                await _db.BeginTranAsync();

              
                //先删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    workFlow.UpdateNode(model.ExamineNode.CID);
                }

                await _db.Updateable<TBL_QC_STOP_PROD_NOTICE>(model).UpdateColumns(p => new
                {
					p.CCURR_NODE,
					p.CCURR_NODE_ID,
                    p.CRESTORE_NOTICE,
                    p.CRESTORE_IN_MAN,
                    p.CRESTORE_IN_USER_NAME,
                    p.CRESTORE_IN_DATE,
                }).ExecuteCommandAsync();

                await _db.CommitTranAsync();

                // 发送消息
                if (nodeList.Count > 0)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存恢复正常生产通知异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 恢复正常生产通知审核
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ExamineRecoverProduceNotice(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";

            WorkFlow workFlow = new(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 2)
            {
                // 退回
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("退回必须填写原因");
                }

                if (string.IsNullOrEmpty(dto.ToNodeName))
                {
                    throw new Exception("退回必须指定节点");
                }

                var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                model.CCURR_NODE = dto.ToNodeName;
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();

				
                // 更新当前节点
                sql = $"update TBL_QC_STOP_PROD_NOTICE set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID}" +
					$",CRESTORE_EXAMINE_MAN='{dto.RealName}',CRESTORE_EXAMINE_USER_NAME='{dto.UserName}',CRESTORE_EXAMINE_DATE=getdate() ";

				if (dto.DealResult == 1)
				{
					sql += $",CCURR_STATUS=2,CIS_FINISH=1,CRESULT='OK',CRESULT_DESC='{dto.DealContent}',CFINISH_TIME=getdate()";
				}

				sql += $" where CID={dto.Id}";

				await _db.Ado.ExecuteCommandAsync(sql);

                // 更新上一节点的处理信息               
                workFlow.UpdateNode(dto, returnNodeName);

                // 保存表单的处理人
     //           sql = $@"update TBL_QC_STOP_PROD_NOTICE_NODE set CDATETIME_MODIFIED = getdate(), CUSER_MODIFIED = '{dto.UserName}', CREAL_NAME = '{dto.RealName}'
					//, CDEAL_RESULT = '{dto.DealResult}', CDEAL_CONTENT = '{dto.DealContent}' where chid = {dto.Id} and ckind = '{dto.Kind}'";
     //           await _db.Ado.ExecuteCommandAsync(sql);

                await _db.CommitTranAsync();

				if (nodeList.Count > 0)
				{
					PushMessage(model, nodeList, 1, dto.DealContent, _db);
				}
				else
				{
					Common.PushMessage(dto.Id, "停产通知单", "恢复正常生产通知审核", dto.DealResult, dto.UserName, dto.RealName, dto.DealContent, _db);
				}

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        private async Task<bool> InsertDealNode(long billId,long nodeId, string userName,DateTime dealTime, string category)
        {
			string signDeptNos = "02,11,06,1401,FGLD,01";
			string signDeptNames = "生产,工艺,维修,计划,分管领导,总经理批准";
			List<TBL_QC_STOP_PROD_NOTICE_NODE> fNodeList = new List<TBL_QC_STOP_PROD_NOTICE_NODE>();

			if (category != "03")
			{
				signDeptNos = "02,11,1401,FGLD,01";
				signDeptNames = "生产,工艺,计划,分管领导,总经理批准";
			}
			
			string[] tmpArr = signDeptNos.Split(',');
			string[] tmpArr1 = signDeptNames.Split(",");



			for(int i=0;i<tmpArr.Length;i++)
			{
				TBL_QC_STOP_PROD_NOTICE_NODE fNode = new TBL_QC_STOP_PROD_NOTICE_NODE
				{
					CDATETIME_CREATED = dealTime,
					CDATETIME_MODIFIED = dealTime,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CDEAL_RESULT = 0,
					CHID = billId,
					CNODE_ID = nodeId,
					CKIND = tmpArr[i],
					CREAL_NAME = "",
					CDEAL_CONTENT  = "",
					CKIND_NAME = tmpArr1[i]
				};
				fNodeList.Add(fNode);
			}

            await _db.Insertable<TBL_QC_STOP_PROD_NOTICE_NODE>(fNodeList).ExecuteCommandAsync();
            return true;
        }



		private bool PushMessage(TBL_QC_STOP_PROD_NOTICE data, string userName, SqlSugarClient db)
		{
			return PushMessage(data, userName, 1, "", db);
		}

		public bool PushMessage(TBL_QC_STOP_PROD_NOTICE data, List<TBL_QC_DEAL_NODE> nodeList, int dealResult, string reason, SqlSugarClient db)
		{
			string users = string.Join(",", nodeList.Select(p => p.CDEAL_MAN));
			return PushMessage(data, users.Replace(",", "','"), dealResult, reason, db);
		}

		private bool PushMessage(TBL_QC_STOP_PROD_NOTICE data, string userName, int dealResult, string reason, SqlSugarClient db)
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
				title = $"您处理的特采单被退回，原因：{reason}";
			}
			else
			{
				title = $"您有一条特采单待处理事宜[{data.CCURR_NODE}]";
			}

			//content = $"编号：{data.CNO}；发起人：{data.CAPPLY_DATE}；客户：{data.CCUSTOMER}；责任工序：{data.CRESP_PROCESS_NAME}；工单：{data.CLOT_NO}；数量：{data.CQTY}{data.CUNIT}；面积：{data.CAREA}FT；返工原因：{data.CREASON}";


            return  Common.PushMessage(title, content, userName, dealResult, reason, _db);
		}

		


        public async Task<TBL_QC_STOP_PROD_NOTICE> GetBillDetail(long id)
        {
            TBL_QC_STOP_PROD_NOTICE model = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE>().Where((a) => a.CID == id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不存在");
            }

            string  currNode = model.CCURR_NODE.ToString();

            // 获取附件
            model.AttachList = await _db.Queryable<TBL_QC_ATTACHES>().Where(p=>p.CMAIN_ID == id).ToListAsync();

			model.SignNodeList = await _db.Queryable<TBL_QC_STOP_PROD_NOTICE_NODE>().Where(p => p.CHID == id).ToListAsync();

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
			string sql = $"select top 1 cno from TBL_QC_STOP_PROD_NOTICE where CAPPLY_DATE>='{sDate.ToString("yyyy-MM-dd HH:00")}' and CAPPLY_DATE<'{eDate.ToString("yyyy-MM-dd HH:00")}' order by cno desc";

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

			string newNo = $"TCTZ-{dateStr}-{count.ToString().PadLeft(4, '0')}";
			return newNo;

		}
	}
}
