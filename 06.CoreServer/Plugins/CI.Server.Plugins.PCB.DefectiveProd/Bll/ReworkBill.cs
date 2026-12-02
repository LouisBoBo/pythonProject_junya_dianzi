using CI.Server.Infrastructure.Attributes;
using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System;
using System.Data;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 不合格品处理单
    /// </summary>
    public class ReworkDealBill
    {

        private SqlSugarClient _db;
        private ILogger _logger;

        public ReworkDealBill(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 我发起的返工单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_REWORK>> ReworkBillIsMyLauch(ReworkBillSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_REWORK>()
                .LeftJoin<VM_ITEM_BOARD_TYPE>((p, b) => p.CITEM_NO == b.CUSTOMER_PART_NUMBER)
                .Where(p => p.CUSER_CREATED.Equals(dto.LoginUserName))
                .WhereIF(dto.SDate != null, p => p.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, p => p.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))                
                .WhereIF(dto.FinishStatus !=2, p => p.CIS_FINISH.Equals(dto.FinishStatus))
				.WhereIF(!string.IsNullOrEmpty(dto.ProcessName), p => p.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
				.WhereIF(!string.IsNullOrEmpty(dto.LotNo), p => p.CLOT_NO.Contains(dto.LotNo))
                 .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), p => p.CITEM_NO.Contains(dto.ItemNo))
                .OrderByDescending(p => p.CID)
                .Select((p,b) => new TBL_QC_REWORK
                {
                    CID = SqlFunc.GetSelfAndAutoFill(p.CID),
                    BOARD_TYPE=b.BOARD_TYPE
                })
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }


        /// <summary>
        /// 我待审批的返工单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_REWORK>> WatingForExaminReworkBillForMe(ReworkBillSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_REWORK>()
                .InnerJoin<TBL_QC_DEAL_NODE>((a, b) => a.CID == b.CMAIN_ID && a.CCURR_NODE == b.CNAME)
                .LeftJoin<VM_ITEM_BOARD_TYPE>((a, b,c) => a.CITEM_NO==c.CUSTOMER_PART_NUMBER)
                .Where((a, b) => b.CDEAL_USER_NAME.Equals(dto.LoginUserName) && b.CIS_DEAL == 0 && a.CCURR_STATUS < 3)
                 .WhereIF(dto.SDate != null, (a, b) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, (a, b) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a, b) => a.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.LotNo), (a, b) => a.CLOT_NO.Contains(dto.LotNo))
                 .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a, b) => a.CITEM_NO.Contains(dto.ItemNo))
                .OrderByDescending((a, b) => a.CID)
                .Select((a, b,c) => new TBL_QC_REWORK
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    ExamineNode = b,
                    BOARD_TYPE=c.BOARD_TYPE
                })
                .ToListAsync();

            dto.TotalRowCount = totalNumber;
            return list;
        }

        public async Task<List<TBL_QC_REWORK>> Search(ReworkBillSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_REWORK>()
                .LeftJoin<VM_ITEM_BOARD_TYPE>((a, b) => a.CITEM_NO == b.CUSTOMER_PART_NUMBER)
                .WhereIF(dto.SDate != null, (a) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, (a) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a) => a.CITEM_NO.Equals(dto.ItemNo))
                 .WhereIF(!string.IsNullOrEmpty(dto.LotNo), (a) => a.CLOT_NO.Equals(dto.LotNo))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a) => a.CRESP_PROCESS_NAME.Equals(dto.ProcessName))                
                 .WhereIF(!string.IsNullOrEmpty(dto.CurrNodeName), (a) => a.CCURR_NODE.Contains(dto.CurrNodeName))
                .WhereIF(dto.CurrStatus>0, (a) => a.CCURR_STATUS.Equals(dto.CurrStatus))
                .WhereIF(dto.FinishStatus != 2, (a) => a.CIS_FINISH.Equals(dto.FinishStatus))
                .OrderByDescending(a => a.CID)          
                .Select((a,b)=> new TBL_QC_REWORK
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    BOARD_TYPE=b.BOARD_TYPE
                })
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }
        
        /// <summary>
        ///  保存返工单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveDealBill(TBL_QC_REWORK model)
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

			if (model.Mode == 2)
            {
				// 提交
				//nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, "申请审批", 2, model.CAPPLICANT_DEPT_NO, emp.corg_name, "PZZG-WB",1);

				nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "发起返工单", "工艺制定", model.CRESP_PROCESS_ID, "GY",1);
				model.CCURR_NODE = "工艺制定";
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
                    item.CTAB_NAME = "TBL_QC_REWORK";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_REWORK' and cbid={model.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                if (isAdd)
                {
                    model.CNO = MakeNo();
                    await _db.Insertable<TBL_QC_REWORK>(model).ExecuteCommandAsync();
                    if (model.CDEFECTIVE_ID != 0)
                    {
                        var defectModel = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                            .FirstAsync(e => e.CID == model.CDEFECTIVE_ID);
                        if (defectModel == null)
                        {
                            throw new Exception($"未找到不合格品，ID：{model.CDEFECTIVE_ID}");
                        }
                        else
                        {
                            defectModel.CREWORK_ID = model.CID;
                            var defectModelUpdateCount = await _db.Updateable(defectModel)
                                .UpdateColumns(e => e.CREWORK_ID)
                                .ExecuteCommandAsync();
                        }
                    }
                }
                else
                {
                    await _db.Updateable<TBL_QC_REWORK>(model).ExecuteCommandAsync();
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
                if (ex.Message.IndexOf("udx_rework_bill_02") >= 0)
                {
                    throw new Exception($"编号重复：{ex.Message}，请稍后重试");
                }
                else
                {
                    throw new Exception($"保存不合格品处理单异常：{ex.Message}");
                }
            }
        }

        /// <summary>
        ///  保存返工记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveReworkRecord(TBL_QC_REWORK model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            bool isAdd = model.Mode == 0 ? true : false;

           

            model.RecordList.ForEach(p => p.CHID = model.CID);

			WorkFlow workFlow = new WorkFlow(_db);
			

			if (model.Mode == 2)
			{
				//model.CCURR_NODE = "工艺经理审批";
               // nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "11", "工艺部", "GYZG-WB", 2);

				model.CCURR_NODE = "工艺/品质经理审批";
				nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE,"03,11");

				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}
			else
			{
				model.CCURR_NODE = "未提交";
				model.CCURR_NODE_ID = 0;
				model.CCURR_STATUS = 0;
			}

            string sql = $"delete from TBL_QC_REWORK_RECORD where chid={model.CID}";

			try
			{
				await _db.BeginTranAsync();

                // 更新主表
                await _db.Updateable<TBL_QC_REWORK>(model).UpdateColumns(p => new
                {
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID,
                    p.CCURR_STATUS
                }).ExecuteCommandAsync();

				// 插入记录
				if (!isAdd)
				{
					//先删除记录
					await _db.Ado.ExecuteCommandAsync(sql);					
				}

				await _db.Insertable<TBL_QC_REWORK_RECORD>(model.RecordList).ExecuteCommandAsync();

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
                // 保存表单的处理人
                await InsertRewordDealNode(model.CID,model.CUSER_CREATED,model.RealName,"GY","同意","",model.CDATETIME_CREATED,model.CDATETIME_CREATED);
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
				throw new Exception($"保存返工单记录异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 工艺经理审批（已取消）
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineGY(ExamineBillDto dto)
		{
            
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";
            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);
			
			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
			{
				// 同意
				model.CCURR_NODE = "品质经理审批";
				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "03", "品质部", "PZZG-WB", 2);

				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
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

                dealResult = "退回";
                var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                model.CCURR_NODE = dto.ToNodeName;
				model.CCURR_NODE_ID = node.CID;
				nodeList.Add(node);
			}

			try
			{
				await _db.BeginTranAsync();

                // 1.更新当前节点
				sql += $"update TBL_QC_REWORK set CCURR_NODE='{model.CCURR_NODE}'," +
                    $"CCURR_NODE_ID={model.CCURR_NODE_ID}, CCURR_STATUS = {model.CCURR_STATUS}, CDATETIME_MODIFIED = getDate() where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				
				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName, "GY_APPR", dealResult,dto.DealContent,DateTime.Now, DateTime.Now);

				await _db.CommitTranAsync();


				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

        /// <summary>
		/// 工艺、品质经理审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineGY_PZ(ExamineBillDto dto)
        {
            if (string.IsNullOrEmpty(dto.Kind))
            {
                throw new Exception("必须指定Kind参数");
            }


            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            bool isTheLast = false;

            string nodeKind = "GY_APPR";
            if (dto.Kind == "03")
            {
                nodeKind = "PZ_APPR";
            }

            if (dto.DealResult == 1) // 同意
            {
                // 判断当前处理人是否是该节点最后一个处理人
                isTheLast = Common.CheckNodeIsTheLastToDeal(dto,_db);
                if (isTheLast)
                {
                    // 获取业务单据【面积】
                    decimal area = model.CAREA; // 面积

                    var isCarBoard = await _db.Queryable<VM_ITEM_BOARD_TYPE>()
                    .AnyAsync(e =>
                    e.CUSTOMER_PART_NUMBER == model.CITEM_NO
                    && e.BOARD_TYPE == "汽车板"
                    );

                    var isExpectDianDu = model.CRESP_PROCESS_NAME == "图形电镀" || model.CRESP_PROCESS_NAME == "全板电镀";

                    // 面积大于等于70需要技术总监审批，否则计划经理会签
                    if (area >= 70 || isCarBoard==true || isExpectDianDu == true)
                    {
                        model.CCURR_NODE = "技术总监审批";
                        nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "JSZJ", 2);
                    }
                    else
                    {
						//model.CCURR_NODE = "计划经理会签";
						//nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "1401", "计划部", "UN-18", 2);

						model.CCURR_NODE = "生产/计划经理会签";
						nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE, "02,1401");
					}

                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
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

                dealResult = "退回";
                var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                model.CCURR_NODE = dto.ToNodeName;
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();

                if (isTheLast)
                {
                    // 1.更新当前节点
                    string sql = $"update TBL_QC_REWORK set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CDATETIME_MODIFIED=getDate() where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 2.新增下一个节点
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                }

				// 3.更新上一节点的处理信息
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人

				await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName, nodeKind, dealResult,dto.DealContent, model.CDATETIME_CREATED, model.CDATETIME_CREATED);

                await _db.CommitTranAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
		/// 技术总监审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineTechDirector(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1) // 同意
            {
				//model.CCURR_NODE = "计划经理会签";
				//nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "1401", "计划部", "UN-18", 2);

				model.CCURR_NODE = "生产/计划经理会签";
				nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, model.CUSER_CREATED, DateTime.Now, model.CCURR_NODE, "02,1401");

				model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1; // 审批状态：0-未提交；1-审批中；2-审批完成
            }
            else // 不同意
            {
                dealResult = "不同意";
                model.CCURR_STATUS = 2; // 审批状态：0-未提交；1-审批中；2-审批完成

                // 审批完成发送消息
                // -----------
                // 发消息
                Common.PushMessage(model.CID, "返工流程卡", "技术总监审批", 1, model.CUSER_CREATED, model.RealName, "", _db);
            }

            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                string sql = $"update TBL_QC_REWORK set CCURR_STATUS = {model.CCURR_STATUS}, CIS_FINISH = 1, CFINISH_TIME = getdate() where CID = {dto.Id}";

                // 同意 or 不同意
                if (model.CCURR_STATUS != 2)
                {
                    sql = $"update TBL_QC_REWORK set CCURR_NODE = '{model.CCURR_NODE}', CCURR_NODE_ID = {model.CCURR_NODE_ID}, CDATETIME_MODIFIED = getDate() where CID = {dto.Id}";
                    // 2.新增下一个节点
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                }
                await _db.Ado.ExecuteCommandAsync(sql);

                // 3.更新上一节点的处理信息
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
                await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName, "CTO_APPR", dealResult,dto.DealContent, model.CDATETIME_CREATED, model.CDATETIME_CREATED);

                await _db.CommitTranAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
		/// 计划经理会签（不用）
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExaminePlanManager(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1) // 同意
            {
                model.CCURR_NODE = "生产经理会签";
                nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "02", "生产部", "SCB-JL", 2);

                model.CCURR_NODE_ID = nodeList[0].CID;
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

                dealResult = "退回";
                var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                model.CCURR_NODE = dto.ToNodeName;
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                string sql = $"update TBL_QC_REWORK set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CDATETIME_MODIFIED=getDate() where CID={dto.Id}";
                await _db.Ado.ExecuteCommandAsync(sql);

                // 2.新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                // 3.更新上一节点的处理信息
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
                await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName, "JH_SIGN", dealResult,dto.DealContent, model.CDATETIME_CREATED, dto.dateTime);

                await _db.CommitTranAsync();


                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
		/// 生产/计划经理会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineProduceManager(ExamineBillDto dto)
        {
            if (string.IsNullOrEmpty(dto.Kind))
            {
                throw new Exception("必须指定Kind参数");
            }

			string nodeKind = "JH_SIGN";
			if (dto.Kind == "02")
			{
				nodeKind = "SC_SIGN";
			}

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            bool isTheLast = false;

            if (dto.DealResult == 1) // 同意
            {
                isTheLast = Common.CheckNodeIsTheLastToDeal(dto, _db);

                if (isTheLast)
                {
                    // 获取业务单据【面积】
                    decimal area = model.CAREA; // 面积

                    var isCarBoard = await _db.Queryable<VM_ITEM_BOARD_TYPE>()
                    .AnyAsync(e =>
                    e.CUSTOMER_PART_NUMBER == model.CITEM_NO
                    && e.BOARD_TYPE == "汽车板"
                    );

                    // 面积大于等于70需要生产总监会签，否则IPQA确认
                    if (area >= 70 || isCarBoard==true)
                    {
                        model.CCURR_NODE = "生产总监会签";
                        nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, "SCZJ", 2);
                    }
                    else
                    {
						//model.CCURR_NODE = "IPQA确认";
						//根据责任工序，找四功能小组
						//nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "生产经理会签", "IPQA确认", model.CRESP_PROCESS_ID, "PZ", 1);

						model.CCURR_NODE = "IPQC主管确认";
						nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "0304", "IPQC", "", 1);
						model.CCURR_NODE_ID = nodeList[0].CID;
					}

                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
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

                dealResult = "退回";
                var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

                model.CCURR_NODE = dto.ToNodeName;
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();

                if (isTheLast)
                {
                    // 1.更新当前节点
                    string sql = $"update TBL_QC_REWORK set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CDATETIME_MODIFIED=getDate() where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 2.新增下一个节点
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                }

                // 3.更新上一节点的处理信息
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
                await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName,nodeKind, dealResult,dto.DealContent, model.CDATETIME_CREATED, model.CDATETIME_CREATED);

                await _db.CommitTranAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
		/// 生产总监会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineProduceDirector(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1) // 同意
            {
                //model.CCURR_NODE = "IPQA确认";
                //nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "生产经理会签", "IPQA确认", model.CRESP_PROCESS_ID, "PZ", 1);

                var isCarBoard = await _db.Queryable<VM_ITEM_BOARD_TYPE>()
                    .AnyAsync(e =>
                    e.CUSTOMER_PART_NUMBER == model.CITEM_NO
                    && e.BOARD_TYPE == "汽车板"
                    );
                //是汽车板
                if (isCarBoard == true)
                {
                    model.CCURR_NODE = "总经理审批";
                    nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "01", "总经办", "", 2);
                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
                else
                {
                    model.CCURR_NODE = "IPQC主管确认";
                    nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "0304", "IPQC", "", 1);
                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
            }
            else // 不同意
            {
                dealResult = "不同意";
                model.CCURR_STATUS = 2; // 审批状态：0-未提交；1-审批中；2-审批完成
                                
                // 审批完成发送消息
                // -----------
                // 发消息
                Common.PushMessage(model.CID, "返工流程卡", "生产总监会签", 1, model.CUSER_CREATED, model.RealName, "", _db);
            }
            //else
            //{
            //    // 退回
            //    if (string.IsNullOrEmpty(dto.DealContent))
            //    {
            //        throw new Exception("退回必须填写原因");
            //    }

            //    if (string.IsNullOrEmpty(dto.ToNodeName))
            //    {
            //        throw new Exception("退回必须指定节点");
            //    }

            //    dealResult = "退回";
            //    var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

            //    model.CCURR_NODE = dto.ToNodeName;
            //    model.CCURR_NODE_ID = node.CID;
            //    nodeList.Add(node);
            //}

            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                string sql = $"update TBL_QC_REWORK set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CDATETIME_MODIFIED = getDate() where CID={dto.Id}";
                await _db.Ado.ExecuteCommandAsync(sql);

                // 2.新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                // 3.更新上一节点的处理信息
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
                await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName, "PTO_SIGN", dealResult,dto.DealContent, model.CDATETIME_CREATED, model.CDATETIME_CREATED);

                await _db.CommitTranAsync();


                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }


        /// <summary>
		/// 总经理审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineZJL(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1) // 同意
            {
                //model.CCURR_NODE = "IPQA确认";
                //nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "生产经理会签", "IPQA确认", model.CRESP_PROCESS_ID, "PZ", 1);

                model.CCURR_NODE = "IPQC主管确认";
                nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "0304", "IPQC", "", 1);
                model.CCURR_NODE_ID = nodeList[0].CID;
            }
            else // 不同意
            {
                dealResult = "不同意";
                model.CCURR_STATUS = 2; // 审批状态：0-未提交；1-审批中；2-审批完成

                // 审批完成发送消息
                // -----------
                // 发消息
                Common.PushMessage(model.CID, "返工流程卡", "生产总监会签", 1, model.CUSER_CREATED, model.RealName, "", _db);

            }
            //else
            //{
            //    // 退回
            //    if (string.IsNullOrEmpty(dto.DealContent))
            //    {
            //        throw new Exception("退回必须填写原因");
            //    }

            //    if (string.IsNullOrEmpty(dto.ToNodeName))
            //    {
            //        throw new Exception("退回必须指定节点");
            //    }

            //    dealResult = "退回";
            //    var node = await workFlow.CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);

            //    model.CCURR_NODE = dto.ToNodeName;
            //    model.CCURR_NODE_ID = node.CID;
            //    nodeList.Add(node);
            //}

            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                string sql = $"update TBL_QC_REWORK set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CDATETIME_MODIFIED = getDate() where CID={dto.Id}";
                await _db.Ado.ExecuteCommandAsync(sql);

                // 2.新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                // 3.更新上一节点的处理信息
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
                await InsertRewordDealNode(model.CID, dto.UserName, dto.RealName, "GM_SIGN", dealResult, dto.DealContent, model.CDATETIME_CREATED, model.CDATETIME_CREATED);

                await _db.CommitTranAsync();


                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
		/// IPQC主管确认
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineConfirmIPQC(TBL_QC_REWORK model)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            //TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where(p => p.CID == dto.CID).FirstAsync();

            model.CCURR_STATUS = 2; // 审批状态：0-未提交；1-审批中；2-审批完成

            try
            {
                await _db.BeginTranAsync();

                // 更新当前节点
                string sql = $"update TBL_QC_REWORK set CCURR_STATUS = {model.CCURR_STATUS}, CIS_FINISH = 1, CFINISH_TIME = getdate(),CDATETIME_MODIFIED = getDate() where CID = {model.CID}";
                await _db.Ado.ExecuteCommandAsync(sql);

                // 保存表单的处理人
                await InsertRewordDealNode(model.CID, model.CAPPLY_NAME, model.RealName, "IPQA_CONFIRM", dealResult, "", model.CDATETIME_CREATED, model.CDATETIME_CREATED);

                // 更新节点处理状态
				sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT=1,CDEAL_CONTETNT='' where CMAIN_ID={model.CID} and CNAME='IPQC主管确认'";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 更新子表
				string deleteSql = $"delete from TBL_QC_REWORK_RECORD where chid = {model.CID}";
                // 先删除子表记录
                await _db.Ado.ExecuteCommandAsync(deleteSql);

                // 重新插入子表记录
                await _db.Insertable<TBL_QC_REWORK_RECORD>(model.RecordList).ExecuteCommandAsync();

                await _db.CommitTranAsync();

				// -----------
				// 发消息
				Common.PushMessage(model.CID, "返工流程卡", "IPQC主管确认",1, model.CUSER_CREATED,model.RealName,"", _db);

				return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        private async Task<bool> InsertRewordDealNode(long billId, string userName, string realName,string kind,string dealResult,string dealConent, DateTime dealTime, DateTime fininshDate)
        {
            fininshDate = DateTime.Now;
            dealTime = DateTime.Now;
            TBL_QC_REWORK_NODE node = new TBL_QC_REWORK_NODE
            {
                CDATETIME_CREATED = dealTime,
                CDATETIME_MODIFIED = dealTime,
                CUSER_CREATED = userName,
                CUSER_MODIFIED = userName,
                CDEAL_RESULT = dealResult,
                CFINISH_TIME = fininshDate,
                CHID = billId,
                CKIND = kind,
                CCONTENT=dealConent,
                CREAL_NAME = realName
            };

            await _db.Insertable<TBL_QC_REWORK_NODE>(node).ExecuteCommandAsync();
            return true;
        }

		private bool PushMessage(TBL_QC_REWORK data, string userName, SqlSugarClient db)
		{
			return PushMessage(data, userName, 1, "", db);
		}

		public bool PushMessage(TBL_QC_REWORK data, List<TBL_QC_DEAL_NODE> nodeList, int dealResult, string reason, SqlSugarClient db)
		{
			string users = string.Join(",", nodeList.Select(p => p.CDEAL_MAN));
			return PushMessage(data, users.Replace(",", "','"), dealResult, reason, db);
		}

		private bool PushMessage(TBL_QC_REWORK data, string userName, int dealResult, string reason, SqlSugarClient db)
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
				title = $"您处理的返工单被退回，原因：{reason}";
			}
			else
			{
				title = $"您有一条返工单待处理事宜[{data.CCURR_NODE}]";
			}

			content = $"编号：{data.CNO}；发起人：{data.CAPPLY_DATE}；客户：{data.CCUSTOMER}；责任工序：{data.CRESP_PROCESS_NAME}；工单：{data.CLOT_NO}；数量：{data.CQTY}{data.CUNIT}；面积：{data.CAREA}FT；返工原因：{data.CREASON}";


            return  Common.PushMessage(title, content, userName, dealResult, reason, _db);
		}

		


        public async Task<TBL_QC_REWORK> GetBillDetail(long id)
        {
            TBL_QC_REWORK model = await _db.Queryable<TBL_QC_REWORK>().Where((a) => a.CID == id).FirstAsync();

            if (model == null)
            {
                throw new Exception("返工单不存在");
            }

            string  currNode = model.CCURR_NODE.ToString();

            // 获取附件
            model.AttachList = await _db.Queryable<TBL_QC_ATTACHES>().Where(p=>p.CMAIN_ID == id).ToListAsync();

            model.RecordList = await _db.Queryable<TBL_QC_REWORK_RECORD>().Where(p => p.CHID == id).ToListAsync();
            model.ReworkNodeList = await _db.Queryable<TBL_QC_REWORK_NODE>().Where(p => p.CHID == id).ToListAsync();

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
			string sql = $"select  top 1 cno from TBL_QC_REWORK where CAPPLY_DATE>='{sDate.ToString("yyyy-MM-dd HH:00")}' and CAPPLY_DATE<'{eDate.ToString("yyyy-MM-dd HH:00")}' order by cno desc";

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

			string newNo = $"FG-{dateStr}-{count.ToString().PadLeft(4, '0')}";
			return newNo;

		}

        
	}
}
