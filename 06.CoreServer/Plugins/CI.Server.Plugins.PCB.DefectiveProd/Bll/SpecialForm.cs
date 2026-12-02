using Jint.Parser;
using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using SqlSugar.DbConvert;
using System;
using System.Data;
using System.IO.Pipelines;
using System.Security.Cryptography;
using WebApiClient.Attributes;
using WorkflowCore.Interface;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 特采单
    /// </summary>
    public class SpecialForm    
    {

        private SqlSugarClient _db;
        private ILogger _logger;    

        public SpecialForm(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 我发起的特采单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_SPECIAL_FORM>> BillIsMyLauch(SpecialFormSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_SPECIAL_FORM>()
                .LeftJoin<VM_ITEM_BOARD_TYPE>((p, b) => p.CITEM_NO == b.CUSTOMER_PART_NUMBER)
                .Where(p => p.CUSER_CREATED.Equals(dto.LoginUserName))
                .WhereIF(dto.SDate != null, p => p.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate != null, p => p.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))                
                .WhereIF(dto.FinishStatus !=2, p => p.CIS_FINISH.Equals(dto.FinishStatus))
				.WhereIF(!string.IsNullOrEmpty(dto.ProcessName), p => p.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
				.WhereIF(!string.IsNullOrEmpty(dto.LotNo), p => p.CLOT_NO.Contains(dto.LotNo))
                 .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), p => p.CITEM_NO.Contains(dto.ItemNo))
                .OrderByDescending(p => p.CID)
                .Select((p, b) => new TBL_QC_SPECIAL_FORM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(p.CID),
                    BOARD_TYPE = b.BOARD_TYPE
                })
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }


        /// <summary>
        /// 我待审批的特采单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_SPECIAL_FORM>> WatingForExaminBillForMe(SpecialFormSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_SPECIAL_FORM>()
                .InnerJoin<TBL_QC_DEAL_NODE>((a, b) => a.CID == b.CMAIN_ID && a.CCURR_NODE == b.CNAME)
                .LeftJoin<VM_ITEM_BOARD_TYPE>((a, b, c) => a.CITEM_NO == c.CUSTOMER_PART_NUMBER)
                .Where((a, b) => b.CDEAL_USER_NAME.Equals(dto.LoginUserName) && b.CIS_DEAL == 0 && a.CCURR_STATUS < 3)
                .WhereIF(dto.SDate.HasValue, (a, b) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate.HasValue, (a, b) => a.CAPPLY_DATE < dto.EDate!.Value.AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.Customer), (a, b) => a.CCUSTOMER.Equals(dto.Customer))
                .WhereIF(!string.IsNullOrEmpty(dto.ApplyProcessName), (a, b) => a.CAPPLY_PROCESS_NAME.Equals(dto.ApplyProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.Cycle), (a, b) => a.CCYCLE.Equals(dto.Cycle))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a, b) => a.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.NgName), (a, b) => a.CNG_NAME.Contains(dto.NgName))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a, b) => a.CITEM_NO.Contains(dto.ItemNo))
                .Distinct()
                .OrderBy((a, b, c) => a.CAPPLY_DATE, OrderByType.Desc)
                .Select((a, b, c) => new TBL_QC_SPECIAL_FORM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    ExamineNode = b,
                    BOARD_TYPE = c.BOARD_TYPE
                })
                .ToListAsync();

            dto.TotalRowCount = totalNumber;
            return list;
        }

        public async Task<List<TBL_QC_SPECIAL_FORM>> Search(SpecialFormSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_SPECIAL_FORM>().LeftJoin<VM_ITEM_BOARD_TYPE>((a, b) => a.CITEM_NO == b.CUSTOMER_PART_NUMBER)
                .WhereIF(dto.IsShowcase, a => a.CSHOWCASE == true)
                .WhereIF(dto.SDate.HasValue, (a) => a.CAPPLY_DATE >= dto.SDate)
                .WhereIF(dto.EDate.HasValue, (a) => a.CAPPLY_DATE < dto.EDate!.Value.AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a) => a.CITEM_NO.Contains(dto.ItemNo))
                .WhereIF(!string.IsNullOrEmpty(dto.LotNo), (a) => a.CLOT_NO.Equals(dto.LotNo))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a) => a.CRESP_PROCESS_NAME.Equals(dto.ProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.Customer), (a) => a.CCUSTOMER.Equals(dto.Customer))
                .WhereIF(!string.IsNullOrEmpty(dto.ApplyProcessName), (a) => a.CAPPLY_PROCESS_NAME.Equals(dto.ApplyProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.Cycle), (a) => a.CCYCLE.Equals(dto.Cycle))
                .WhereIF(!string.IsNullOrEmpty(dto.CurrNodeName), (a) => a.CCURR_NODE.Contains(dto.CurrNodeName))
                .WhereIF(dto.CurrStatus > 0, (a) => a.CCURR_STATUS.Equals(dto.CurrStatus))
                .WhereIF(dto.FinishStatus != 2, (a) => a.CIS_FINISH.Equals(dto.FinishStatus))
                .OrderBy(a => a.CAPPLY_DATE, OrderByType.Desc)
                .Select((a, b) => new TBL_QC_SPECIAL_FORM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    BOARD_TYPE = b.BOARD_TYPE
                })
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }

        /// <summary>
        /// 只更新客户展示
        /// </summary>
        /// <param name="cid"></param>
        /// <param name="showcase"></param>
        /// <returns></returns>
        public async Task<bool> UpdateShowcase(long cid, bool? showcase)
        {
            int rows = await _db.Updateable<TBL_QC_SPECIAL_FORM>()
                .SetColumns(p => p.CSHOWCASE == showcase)
                .Where(p => p.CID == cid)
                .ExecuteCommandAsync();

            return rows > 0;
        }
        
        /// <summary>
        ///  保存特采单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveDealBill(TBL_QC_SPECIAL_FORM model)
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
				//nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "发起特采申请单", "品质审核", model.CRESP_PROCESS_ID, "PZ",1);
				// 改为IPQA主管审核
				model.CCURR_NODE = "品质审核";
				nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "0306", "IPQA", "", 1);
				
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
                    item.CTAB_NAME = "TBL_QC_SPECIAL_FORM";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_SPECIAL_FORM' and cbid={model.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                if (isAdd)
                {
                    model.CNO = MakeNo();
                    await _db.Insertable<TBL_QC_SPECIAL_FORM>(model).ExecuteCommandAsync();                    
                }
                else
                {
                    await _db.Updateable<TBL_QC_SPECIAL_FORM>(model).ExecuteCommandAsync();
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
                if (ex.Message.IndexOf("udx_qc_special_form_01") >= 0)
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
        ///  保存特采单(新)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveDealBillNew(TBL_QC_SPECIAL_FORM model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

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
                model.CCURR_NODE = "是否同意特采审批";
                // 申请工序（工艺）
                var nodeListGy = await workFlow.CreateNextDealNodeByProcessName(dto, DateTime.Now, "", "是否同意特采审批", model.CAPPLY_PROCESS_NAME, "PZ", 2);
                //根据添加人获取其主管节点列表
                var nodeListZuguan = await workFlow.CreateZuguanDealNodeByCreatedUserName(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 2);
				if (nodeListGy!= null && nodeListGy.Count>0)
				{
					nodeList.AddRange(nodeListGy);
                }

                if (nodeListZuguan != null && nodeListZuguan.Count > 0)
                {
                    nodeList.AddRange(nodeListZuguan);
                }
                if (nodeList.Count == 0)
                {
					throw new Exception($"未找到申请人主管或申请工序的品质工程师");
                }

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
                    item.CTAB_NAME = "TBL_QC_SPECIAL_FORM";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_SPECIAL_FORM' and cbid={model.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                if (isAdd)
                {
                    model.CNO = MakeNo();
                    await _db.Insertable<TBL_QC_SPECIAL_FORM>(model).ExecuteCommandAsync();
                }
                else
                {
                    var sql22 = _db.Updateable<TBL_QC_SPECIAL_FORM>(model).ToSqlString();
                    Console.WriteLine(sql22);
                    await _db.Updateable<TBL_QC_SPECIAL_FORM>(model).ExecuteCommandAsync();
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
                if (ex.Message.IndexOf("udx_qc_special_form_01") >= 0)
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
        ///  保存品质确认
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SavePzConfirm(TBL_QC_SPECIAL_FORM model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            bool isAdd = model.Mode == 0 ? true : false;

            

			WorkFlow workFlow = new WorkFlow(_db);

            var entity = await _db.Queryable<TBL_QC_SPECIAL_FORM>().FirstAsync(e => e.CID == model.CID);
            ExamineBillDto dto = new ExamineBillDto
            {
                UserName = entity.CUSER_CREATED,
                Id = model.CID,
                DealResult = model.DealResult,
                ToNodeName = model.ToNodeName,
                DealContent = model.DealContent,
                // 优先用待办节点ID，避免主表只记了并行节点中的第一条
                NodeId = model.ExamineNode != null && model.ExamineNode.CID > 0 ? model.ExamineNode.CID : model.CCURR_NODE_ID,
                NodeName = entity.CCURR_NODE,
            };


			foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_SPECIAL_FORM";
					item.CKIND = "02";
				}
			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_SPECIAL_FORM' and cbid={model.CID} and ckind='02'";

            if (model.Mode == 2 && dto.DealResult != 2)
			{
				model.CCURR_NODE = "原因分析与改善措施";
                // 责任工序（工艺）
				nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "品质审核", "原因分析与改善措施", model.CRESP_PROCESS_ID, "ZG", 1);

				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}

            try
			{
				await _db.BeginTranAsync();

                // 校验单据仍在品质审核，防止退回后旧待办继续提交
                await EnsureCanExamineAsync(entity, dto, "品质审核");

				// 插入记录
				if (!isAdd)
				{
					//先删除附件
					await _db.Ado.ExecuteCommandAsync(sql);					
				}

				await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

				if (model.Mode == 2 && dto.DealResult != 2)
				{
                    // 同意：写入下一节点待办，并关闭同级其余未处理人
					await InsertDealNodeListAsync(nodeList);
					workFlow.UpdateNode(model.ExamineNode != null && model.ExamineNode.CID > 0 ? model.ExamineNode.CID : dto.NodeId);
                    await CloseSameLevelPendingNodesAsync(model.CID, entity.CCURR_NODE, dto.NodeId);
				}
                else if (dto.DealResult==2)
                {
                    // 退回：事务内重建目标节点待办
                    nodeList = await RetornToNodeProcess(dto, workFlow, model);
                    await InsertDealNodeListAsync(nodeList);
                    workFlow.UpdateNode(dto, model.ToNodeName);
                }

                    // 保存表单品质审核（含 CCURR_STATUS，退回未提交时要落到 0）
                    await _db.Updateable<TBL_QC_SPECIAL_FORM>(model).UpdateColumns(p => new
                    {
                        p.CCURR_NODE,
                        p.CCURR_NODE_ID,
                        p.CCURR_STATUS,
                        p.CPZ_ACCPET,
                        p.CPZ_LET_OFF,
                        p.CPZ_ADD_COMMENT,
                        //p.CPZ_UNDER_LINE,
                        //p.CPZ_UNDER_LINE_DESC,
                        //p.CPZ_OUTER_SIGN,
                        //p.CPZ_OUTER_SIGN_DESC,
                        p.CPZ_MAN,
                        p.CPZ_USER_NAME,
                        p.CPZ_DATE,
                        p.CPZ_DATE_IN,
                        p.CPZ_MAN_IN,
                        p.CPZ_USER_NAME_IN,
                        p.CPZ_SIGN_DEPTS,
                        p.CPZ_SIGN_DEPT_NOS
                    }).ExecuteCommandAsync();


				await _db.CommitTranAsync();

				// 发送消息
				if (model.Mode == 2 || model.DealResult==2)
				{
					PushMessage(model, nodeList, 1, "", _db);
				}
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"保存品质审核异常：{ex.Message}");
			}
		}


		/// <summary>
		///  保存原因分析和改善措施
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> SaveGyReasonAnalyse(TBL_QC_SPECIAL_FORM model)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE> ();

			
			WorkFlow workFlow = new WorkFlow(_db);

            var entity = await _db.Queryable<TBL_QC_SPECIAL_FORM>().FirstAsync(e => e.CID == model.CID);
            ExamineBillDto dto = new ExamineBillDto
            {
                UserName = entity.CUSER_CREATED,
                Id = model.CID,
                DealResult = model.DealResult,
                ToNodeName = model.ToNodeName,
                DealContent = model.DealContent,
                // 优先用待办节点ID，避免主表只记了并行节点中的第一条
                NodeId = model.ExamineNode != null && model.ExamineNode.CID > 0 ? model.ExamineNode.CID : model.CCURR_NODE_ID,
                NodeName = entity.CCURR_NODE,
            };


            foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_SPECIAL_FORM";
				}
			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_SPECIAL_FORM' and cbid={model.CID} and (ckind='03' or ckind='04')";


            if (model.Mode == 2 && dto.DealResult != 2)
            {
                //model.CCURR_NODE = "责任工序主管审批";
                // 工艺主管
                //nodeList = await workFlow.CreateNextDealNodeByProcess(dto, DateTime.Now, "原因分析与改善措施", model.CCURR_NODE, model.CRESP_PROCESS_ID, "ZG", 2);

                model.CCURR_NODE = "部门经理及分管领导会签";

				nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, model.CPZ_SIGN_DEPT_NOS);
				// 分管领导会签
				var	nodeList1 = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "FGLD", 2);
				if (nodeList1.Count > 0)
				{
					nodeList1.ForEach(p => p.CEXAMINE_KIND = "FGLD");
					nodeList.AddRange(nodeList1);	
				}

				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
			}

            try
			{
				await _db.BeginTranAsync();

                // 校验单据仍在原因分析节点
                await EnsureCanExamineAsync(entity, dto, "原因分析与改善措施");

                // 退回时先重建目标节点，再统一回写主表
                if (dto.DealResult == 2)
                {
                    nodeList = await RetornToNodeProcess(dto, workFlow, model);
                }

				// 更新主表
				await _db.Updateable<TBL_QC_SPECIAL_FORM>(model).UpdateColumns(p => new
				{
					p.CCURR_NODE,
					p.CCURR_NODE_ID,
					p.CCURR_STATUS,
					p.CGY_CORR_ACTION,
					p.CGY_REASON_ANALY,
					p.CGY_DATE_IN,
					p.CGY_MAN_IN,
					p.CGY_USER_NAME_IN
				}).ExecuteCommandAsync();

				// 插入附件
				//先删除附件
				await _db.Ado.ExecuteCommandAsync(sql);
				await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2 && dto.DealResult != 2)
                {
                    // 同意进入会签：写待办并重建会签签署表（先清后增）
                    await InsertDealNodeListAsync(nodeList);
					workFlow.UpdateNode(model.ExamineNode != null && model.ExamineNode.CID > 0 ? model.ExamineNode.CID : dto.NodeId);
                    await CloseSameLevelPendingNodesAsync(model.CID, entity.CCURR_NODE, dto.NodeId);
                    await InsertDealNode(model.CID, model.CCURR_NODE_ID, dto.UserName, DateTime.Now, model.CPZ_SIGN_DEPT_NOS, model.CPZ_SIGN_DEPTS);
				}
                else if (dto.DealResult == 2)
                {
                    // 退回只插入目标待办，不再重插会签签署表
                    await InsertDealNodeListAsync(nodeList);
                    workFlow.UpdateNode(dto, model.ToNodeName);
                }


				await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2 || model.DealResult == 2)
                {
                    PushMessage(model, nodeList, 1, "", _db);
				}
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"保存原因分析与改善措施异常：{ex.Message}");
			}
		}

		/// <summary>
		/// 工艺主管审批
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineGY(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new WorkFlow(_db);
			
			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
			{
				// 同意
				model.CCURR_NODE = "部门经理会签";
				
				nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, dto.UserName,DateTime.Now,model.CCURR_NODE,model.CPZ_SIGN_DEPT_NOS);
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
				sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} " +
					$",CGY_MAN='{dto.RealName}',CGY_USER_NAME='{dto.UserName}',CGY_DATE=getdate() where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				
				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				if (dto.DealResult == 1)
				{
					await InsertDealNode(model.CID,model.CCURR_NODE_ID, dto.UserName, DateTime.Now, model.CPZ_SIGN_DEPT_NOS, model.CPZ_SIGN_DEPTS);
				}
				await _db.CommitTranAsync();

				if (dto.DealResult == 1)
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
		/// 部门会签
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> ExamineSign(ExamineBillDto dto)
		{

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = "";

			//string dealResult = "同意";

			WorkFlow workFlow = new WorkFlow(_db);

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();
			int signNodeCount = model.CPZ_SIGN_DEPT_NOS.Split(',').Length;

			// 判断会签是否完成
			//sql = $"select count(cid) from TBL_QC_SPECIAL_FORM_NODE where chid={dto.Id} and cdeal_result=0  and CNODE_ID={model.CCURR_NODE_ID} and ckind_name<>'分管领导' and ckind_name<>'总经理'";
			//DataTable dt = await _db.Ado.GetDataTableAsync(sql);
			//int count = int.Parse(dt.Rows[0][0].ToString());

			bool isDeal = Common.CheckNodeIsTheLastToDeal(dto, _db);

			if (isDeal)
			{
				// 会签已完成，转到下一环节
				model.CCURR_NODE = "总经理审批";
				//nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "FGLD", 2);
				nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;			 
			}
			
			try
			{
				await _db.BeginTranAsync();

				// 会签完成
				if (isDeal)
				{
					// 1.更新当前节点
					sql = $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);

					// 2.新增下一个节点
					await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
				}

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				sql = $@"update TBL_QC_SPECIAL_FORM_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
				await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (isDeal)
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
		/// 获取用户是否是品质部经理
		/// </summary>
		/// <param name="userName"></param>
		/// <returns></returns>
		public async Task<bool> GetUserIsPZManager(string userName)
		{
            var isPZManager = false;

            DataTable dt = await
           _db.Ado.GetDataTableAsync($"exec SP_GET_DEPT_LEADER '','03',1");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["cuser_name"].ToString() == userName)
                    {
                        isPZManager = true;
                        break;
                    }
                }
            }
			return isPZManager;
        }

        /// <summary>
		/// 获取用户不合格品部门
		/// </summary>
		/// <param name="userName"></param>
		/// <returns></returns>
		public string GetUserPZOrgName(string userName)
        {
            var sql = @$"select top 1 e.corg_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id 
                        join tbl_sys_user c on b.cuser_id=c.cid 
                        join tbl_sys_user_org_map d on c.cid=d.cuser_id 
                        join tbl_sys_organization e on e.cid=d.corg_id 
                        where 1=1  
                        and c.CUSER_NAME ='{userName}'
                        and a.crole_code='UN-18'";

            var orgName = _db.Ado.GetString(sql);
            
            return orgName;
        }

        /// <summary>
        /// 部门会签(新)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ExamineSignNew(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";

            //string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();
            // 校验单据仍在会签节点
            await EnsureCanExamineAsync(model, dto, "部门经理及分管领导会签");
            int signNodeCount = model.CPZ_SIGN_DEPT_NOS.Split(',').Length;

            bool isDeal = Common.CheckNodeIsTheLastToDeal(dto, _db);

            var isCarBoard = false;

            // 最后一人同意才推进；退回不能当成会签完成
            if (isDeal && dto.DealResult != 2)
			{
                isCarBoard = await _db.Queryable<VM_ITEM_BOARD_TYPE>()
                    .AnyAsync(e =>
                    e.CUSTOMER_PART_NUMBER == model.CITEM_NO
                    && e.BOARD_TYPE == "汽车板"
                    );
                model.CIS_MANAGER_AUDIT = isCarBoard;
				// 会签已完成，转到下一环节
                if (isCarBoard == true)
				{
                    model.CCURR_NODE = "总经理审批";
                    nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
                    model.CCURR_NODE_ID = nodeList[0].CID;
                    model.CCURR_STATUS = 1;
                }
                else
                {
                    model.CCURR_NODE = "FQA确认";
                    nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "PZB-FQA-ZG", 1);
                    model.CCURR_NODE_ID = nodeList[0].CID;
                    model.CCURR_STATUS = 1;
                }
            }

			try
            {
                await _db.BeginTranAsync();

                if (dto.DealResult == 2)
                {
                    // 退回：重建目标节点，同时回写当前状态（含退回未提交时 CCURR_STATUS=0）
                    nodeList = await RetornToNodeProcess(dto, workFlow, model);
                    sql = $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS} where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);
                    await InsertDealNodeListAsync(nodeList);
                }
                else if (isDeal)
				{
					if (isCarBoard == true)
					{
						sql = $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS},CIS_MANAGER_AUDIT=1 where CID={dto.Id}";
					}
					else
					{
						sql = $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS} where CID={dto.Id}";
					}
					await _db.Ado.ExecuteCommandAsync(sql);
					await InsertDealNodeListAsync(nodeList);
				}

                workFlow.UpdateNode(dto, returnNodeName);

                // 退回时不改签署表，避免污染新一轮会签记录
                if (dto.DealResult != 2)
                {
                    sql = $@"update TBL_QC_SPECIAL_FORM_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
                    await _db.Ado.ExecuteCommandAsync(sql);
                }

                await _db.CommitTranAsync();

                if ((isDeal && dto.DealResult != 2) || dto.DealResult == 2)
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
        /// 分管领导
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

			TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();

			
			model.CCURR_NODE = "总经理审批";
			nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
			model.CCURR_NODE_ID = nodeList[0].CID;
			model.CCURR_STATUS = 1;


			try
			{
				await _db.BeginTranAsync();

				// 1.更新当前节点
				sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
				await _db.Ado.ExecuteCommandAsync(sql);

				// 2.新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				// 3.更新上一节点的处理信息               
				workFlow.UpdateNode(dto, returnNodeName);

				// 4.保存表单的处理人
				sql = $@"update TBL_QC_SPECIAL_FORM_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
				await _db.Ado.ExecuteCommandAsync(sql);

				await _db.CommitTranAsync();

				if (dto.DealResult == 1)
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
		/// 总经理审批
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

			string result = "";

			string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

			TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();
            await EnsureCanExamineAsync(model, dto, "总经理审批");

            // DealResult：1同意 2退回 其他不同意。不用 Mode（非持久化字段，库中永远是默认值）
			if (dto.DealResult == 1)
			{
				model.CCURR_NODE = "FQA确认";
				nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "PZB-FQA-ZG", 1);
				model.CCURR_NODE_ID = nodeList[0].CID;
				model.CCURR_STATUS = 1;
				
			}
            else if (dto.DealResult != 2)
			{
				result = "NG";
			}


			try
			{
				await _db.BeginTranAsync();

				if (dto.DealResult == 2)
				{
                    // 退回：落目标节点，不再走 NG 结案
					nodeList = await RetornToNodeProcess(dto, workFlow, model);
					sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS} where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);
					await InsertDealNodeListAsync(nodeList);
				}
				else if (dto.DealResult == 1)
				{
					sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS} where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);
					await InsertDealNodeListAsync(nodeList);
				}
				else
				{
					// 完成(不同意)
					sql += $"update TBL_QC_SPECIAL_FORM set CRESULT='NG',CRESULT_DESC='{dto.DealContent}'" +
						$",CCURR_STATUS=2,CIS_FINISH=1,CFINISH_TIME=getdate() where CID={dto.Id}";
					await _db.Ado.ExecuteCommandAsync(sql);
				}


				workFlow.UpdateNode(dto, returnNodeName);

                // 退回不改签署表
				if (dto.DealResult != 2)
				{
					sql = $@"update TBL_QC_SPECIAL_FORM_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
					await _db.Ado.ExecuteCommandAsync(sql);
				}

				await _db.CommitTranAsync();

				if (dto.DealResult == 1 || dto.DealResult == 2)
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
        /// 品质经理审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ExaminePZJL(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";

            //string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string result = "";

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();

            if (dto.DealResult == 1)
            {

                model.CCURR_NODE = "总经理审批";
                nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }
            else
            {
                model.CCURR_NODE = "FQA确认";
                nodeList = await workFlow.CreateDealNode(model.CID, dto.UserName, DateTime.Now, model.CCURR_NODE, "PZB-FQA-ZG", 1);
                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }


            try
            {
                await _db.BeginTranAsync();

                // 1.更新当前节点
                if (dto.DealResult == 1)
                {
                    sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID} where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 2.新增下一个节点
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                }
                //else
                //{
                //    // 完成(不同意)
                //    sql += $"update TBL_QC_SPECIAL_FORM set CRESULT='NG',CRESULT_DESC='{dto.DealContent}'" +
                //        $",CCURR_STATUS=2,CIS_FINISH=1,CFINISH_TIME=getdate() where CID={dto.Id}";
                //    await _db.Ado.ExecuteCommandAsync(sql);
                //}


                // 3.更新上一节点的处理信息               
                workFlow.UpdateNode(dto, returnNodeName);

                // 4.保存表单的处理人
                sql = $@"update TBL_QC_SPECIAL_FORM_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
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
        /// 退回到指定节点：关闭当前同级未处理待办，按目标节点重建待办。必须在事务内调用。
        /// </summary>
        /// <param name="dto">审批入参，ToNodeName 为空则退回未提交</param>
        /// <param name="workFlow">流程节点创建器</param>
        /// <param name="model">特采单主表，方法内会改当前节点和状态</param>
        /// <returns>目标节点待办列表，退回未提交时为空</returns>
		private async Task<List<TBL_QC_DEAL_NODE>> RetornToNodeProcess(ExamineBillDto dto, WorkFlow workFlow, TBL_QC_SPECIAL_FORM model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            // 删除当前节点其余未处理人，避免退回后旧待办残留
            List<TBL_QC_DEAL_NODE> currSameLevelNodeList = await _db.Queryable<TBL_QC_DEAL_NODE>()
                    .Where(x => x.CMAIN_ID == model.CID)
                    .Where(x => x.CNAME == model.CCURR_NODE)
                    .Where(x => x.CIS_DEAL == 0)
                    .Where(x => x.CID != dto.NodeId)
                    .ToListAsync();
            if (currSameLevelNodeList.Count > 0)
            {
                await _db.Deleteable(currSameLevelNodeList).ExecuteCommandAsync();
            }

            // 按申请人重建待办，不能用退回操作人（否则主管会挂到退回人头上）
            string applicant = string.IsNullOrWhiteSpace(model.CUSER_CREATED) ? dto.UserName : model.CUSER_CREATED;
            ExamineBillDto applicantDto = new ExamineBillDto
            {
                Id = model.CID,
                UserName = applicant,
                NodeId = dto.NodeId,
                DealResult = dto.DealResult,
                ToNodeName = dto.ToNodeName,
                DealContent = dto.DealContent
            };

            if (!string.IsNullOrWhiteSpace(dto.ToNodeName))
            {
                switch (dto.ToNodeName)
                {
                    case "是否同意特采审批":
                        // 重建品质工程师 + 申请人主管并行待办
                        model.CCURR_NODE = "是否同意特采审批";
                        var nodeListGy = await workFlow.CreateNextDealNodeByProcessName(applicantDto, DateTime.Now, "", "是否同意特采审批", model.CAPPLY_PROCESS_NAME, "PZ", 2);
                        var nodeListZuguan = await workFlow.CreateZuguanDealNodeByCreatedUserName(model.CID, applicant, DateTime.Now, model.CCURR_NODE, 2);
                        if (nodeListGy != null && nodeListGy.Count > 0)
                        {
                            nodeList.AddRange(nodeListGy);
                        }

                        if (nodeListZuguan != null && nodeListZuguan.Count > 0)
                        {
                            nodeList.AddRange(nodeListZuguan);
                        }
                        if (nodeList.Count == 0)
                        {
                            throw new Exception($"未找到申请人主管或申请工序的品质工程师");
                        }

                        model.CCURR_NODE_ID = nodeList[0].CID;
                        model.CCURR_STATUS = 1;
                        break;
                    case "品质审核":
                        model.CCURR_NODE = "品质审核";
                        nodeList = await workFlow.CreateDealNode(model.CID, applicant, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "0306", "IPQA", "", 1);

                        model.CCURR_NODE_ID = nodeList[0].CID;
                        model.CCURR_STATUS = 1;
                        break;
                    case "原因分析与改善措施":
                        model.CCURR_NODE = "原因分析与改善措施";
                        nodeList = await workFlow.CreateNextDealNodeByProcess(applicantDto, DateTime.Now, "品质审核", "原因分析与改善措施", model.CRESP_PROCESS_ID, "ZG", 1);

                        model.CCURR_NODE_ID = nodeList[0].CID;
                        model.CCURR_STATUS = 1;
                        break;
                    case "部门经理及分管领导会签":
                        // 重建会签待办，并先清后增签署表
                        model.CCURR_NODE = "部门经理及分管领导会签";

                        nodeList = await workFlow.CreateSignNodesByDeptNos(model.CID, applicant, DateTime.Now, model.CCURR_NODE, model.CPZ_SIGN_DEPT_NOS);
                        var nodeList1 = await workFlow.CreateDealNode(model.CID, applicant, DateTime.Now, model.CCURR_NODE, "FGLD", 2);
                        if (nodeList1.Count > 0)
                        {
                            nodeList1.ForEach(p => p.CEXAMINE_KIND = "FGLD");
                            nodeList.AddRange(nodeList1);
                        }

                        model.CCURR_NODE_ID = nodeList[0].CID;
                        model.CCURR_STATUS = 1;
                        await InsertDealNode(model.CID, model.CCURR_NODE_ID, applicant, DateTime.Now, model.CPZ_SIGN_DEPT_NOS, model.CPZ_SIGN_DEPTS);
                        break;
                    case "总经理审批":
                        // 非汽车板没有总经理环节，落到 FQA确认
                        if (model.CIS_MANAGER_AUDIT == true)
                        {
                            model.CCURR_NODE = "总经理审批";
                            nodeList = await workFlow.CreateDealNode(model.CID, applicant, DateTime.Now, model.CCURR_NODE, 1, "01", "总经办", "", 2);
                            model.CCURR_NODE_ID = nodeList[0].CID;
                            model.CCURR_STATUS = 1;
                        }
                        else
                        {
                            model.CCURR_NODE = "FQA确认";
                            nodeList = await workFlow.CreateDealNode(model.CID, applicant, DateTime.Now, model.CCURR_NODE, "PZB-FQA-ZG", 1);
                            model.CCURR_NODE_ID = nodeList[0].CID;
                            model.CCURR_STATUS = 1;
                        }
                        break;
                    default:
                        // 未识别的目标节点，退回申请人重新提交
                        model.CCURR_NODE = "未提交";
                        model.CCURR_NODE_ID = 0;
                        model.CCURR_STATUS = 0;
                        break;
                }
            }
            else
            {
                // 未指定退回节点时退回未提交
                model.CCURR_NODE = "未提交";
                model.CCURR_NODE_ID = 0;
                model.CCURR_STATUS = 0;
            }
            return nodeList;
        }

        /// <summary>
        /// 校验当前单据仍停留在待处理节点，防止退回后旧待办继续审批。
        /// </summary>
        /// <param name="model">特采单主表</param>
        /// <param name="dto">审批入参，含当前待办节点ID、节点名称</param>
        /// <param name="expectedNodeName">期望的当前节点名称，为空则只校验 dto.NodeName</param>
        /// <returns></returns>
        private async Task EnsureCanExamineAsync(TBL_QC_SPECIAL_FORM model, ExamineBillDto dto, string expectedNodeName = null)
        {
            if (model == null)
            {
                throw new Exception("单据不存在");
            }
            if (!string.IsNullOrWhiteSpace(expectedNodeName) && model.CCURR_NODE != expectedNodeName)
            {
                throw new Exception("当前单据已不在该审批节点，请刷新后重试");
            }
            if (!string.IsNullOrWhiteSpace(dto.NodeName) && model.CCURR_NODE != dto.NodeName)
            {
                throw new Exception("当前单据已不在该审批节点，请刷新后重试");
            }
            if (dto.NodeId > 0)
            {
                var dealNode = await _db.Queryable<TBL_QC_DEAL_NODE>().FirstAsync(x => x.CID == dto.NodeId);
                if (dealNode == null)
                {
                    throw new Exception("审批节点不存在");
                }
                if (dealNode.CMAIN_ID != model.CID)
                {
                    throw new Exception("审批节点与单据不匹配");
                }
                if (dealNode.CIS_DEAL == 1)
                {
                    throw new Exception("该审批节点已处理，请刷新后重试");
                }
            }
        }

        /// <summary>
        /// 串行节点任一人通过后，关闭同级其余未处理待办，避免退回重走后待办累积。
        /// </summary>
        /// <param name="billId">特采单ID</param>
        /// <param name="nodeName">当前节点名称</param>
        /// <param name="exceptNodeId">当前操作人待办ID，不关闭这条</param>
        /// <returns></returns>
        private async Task CloseSameLevelPendingNodesAsync(long billId, string nodeName, long exceptNodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeName))
            {
                return;
            }
            await _db.Updateable<TBL_QC_DEAL_NODE>()
                .SetColumns(x => new TBL_QC_DEAL_NODE
                {
                    CIS_DEAL = 1,
                    CDEAL_RESULT = 1,
                    CDEAL_CONTETNT = "同级节点已通过，自动关闭",
                    CDEAL_TIME = DateTime.Now
                })
                .Where(x => x.CMAIN_ID == billId && x.CNAME == nodeName && x.CIS_DEAL == 0 && x.CID != exceptNodeId)
                .ExecuteCommandAsync();
        }

        /// <summary>
        /// 插入待办节点，空列表不写库。
        /// </summary>
        /// <param name="nodeList">待插入的审批节点</param>
        /// <returns></returns>
        private async Task InsertDealNodeListAsync(List<TBL_QC_DEAL_NODE> nodeList)
        {
            if (nodeList != null && nodeList.Count > 0)
            {
                await _db.Insertable(nodeList).ExecuteCommandAsync();
            }
        }

        /// <summary>
        /// 主管/品质工程师审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ExamineZGPZGCS(ExamineBillDto dto)
        {

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";

            //string dealResult = "同意";

            WorkFlow workFlow = new WorkFlow(_db);

            string result = "";

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where(p => p.CID == dto.Id).FirstAsync();
            await EnsureCanExamineAsync(model, dto, "是否同意特采审批");
            // 通过后要关掉同级未处理待办，先记下当前节点名（后面会改成品质审核）
            string currNodeName = model.CCURR_NODE;

            if (dto.DealResult == 1)
            {
                model.CCURR_NODE = "品质审核";
                nodeList = await workFlow.CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "0306", "IPQA", "", 1);

                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }
            else if (dto.DealResult != 2)
            {
                result = "NG";
            }


            try
            {
                await _db.BeginTranAsync();

                if (dto.DealResult == 1)
                {
                    sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS} where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);
                    await InsertDealNodeListAsync(nodeList);
                    // 首节点并行待办：任一人通过后关闭其余人，避免退回重走后待办累积
                    await CloseSameLevelPendingNodesAsync(model.CID, currNodeName, dto.NodeId);
                }
                else if (dto.DealResult == 2)
                {
                    // 退回并插入目标待办（原先只改主表、不插节点）
                    nodeList = await RetornToNodeProcess(dto, workFlow, model);
                    sql += $"update TBL_QC_SPECIAL_FORM set CCURR_NODE='{model.CCURR_NODE}',CCURR_NODE_ID={model.CCURR_NODE_ID},CCURR_STATUS={model.CCURR_STATUS} where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);
                    await InsertDealNodeListAsync(nodeList);
                }
                else
                {
                    sql += $"update TBL_QC_SPECIAL_FORM set CRESULT='NG',CRESULT_DESC='{dto.DealContent}'" +
                        $",CCURR_STATUS=2,CIS_FINISH=1,CFINISH_TIME=getdate() where CID={dto.Id}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                }


                workFlow.UpdateNode(dto, returnNodeName);

                // 退回不改签署表
                if (dto.DealResult != 2)
                {
                    sql = $@"update TBL_QC_SPECIAL_FORM_NODE set CDATETIME_MODIFIED=getdate(), CUSER_MODIFIED='{dto.UserName}',CREAL_NAME='{dto.RealName}'
					,CDEAL_RESULT='{dto.DealResult}',CDEAL_CONTENT='{dto.DealContent}' where chid={dto.Id} and ckind='{dto.Kind}'";
                    await _db.Ado.ExecuteCommandAsync(sql);
                }

                await _db.CommitTranAsync();

                if (dto.DealResult == 1 || dto.DealResult == 2)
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
        ///  FQA确认
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SaveFQAConfirm(TBL_QC_SPECIAL_FORM model)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE> ();

			bool isAdd = model.Mode == 0 ? true : false;

			WorkFlow workFlow = new WorkFlow(_db);

            var entity = await _db.Queryable<TBL_QC_SPECIAL_FORM>().FirstAsync(e => e.CID == model.CID);
            ExamineBillDto dto = new ExamineBillDto
            {
                UserName = entity.CUSER_CREATED,
                Id = model.CID,
                DealResult = model.DealResult,
                ToNodeName = model.ToNodeName,
                DealContent = model.DealContent,
                // 优先用待办节点ID，避免主表只记了并行节点中的第一条
                NodeId = model.ExamineNode != null && model.ExamineNode.CID > 0 ? model.ExamineNode.CID : model.CCURR_NODE_ID,
                NodeName = entity.CCURR_NODE,
            };

            foreach (var item in model.AttachList)
			{
				if (item.CBID == 0)
				{
					item.CBID = model.CID;
					item.CMAIN_ID = model.CID;
					item.CTAB_NAME = "TBL_QC_SPECIAL_FORM";
					item.CKIND = "05";
				}
			}

			string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_SPECIAL_FORM' and cbid={model.CID} and ckind='05'";


			try
			{
				await _db.BeginTranAsync();

                // 校验单据仍在 FQA确认
                await EnsureCanExamineAsync(entity, dto, "FQA确认");

				// 插入记录
				if (!isAdd)
				{
					//先删除附件
					await _db.Ado.ExecuteCommandAsync(sql);
				}

				await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

				if (model.Mode == 2 && dto.DealResult != 2)
				{
                    // 提交当前节点（本节点无后续待办）
					await InsertDealNodeListAsync(nodeList);
					workFlow.UpdateNode(model.ExamineNode != null && model.ExamineNode.CID > 0 ? model.ExamineNode.CID : dto.NodeId);
                    await CloseSameLevelPendingNodesAsync(model.CID, entity.CCURR_NODE, dto.NodeId);
				}
                else if (dto.DealResult == 2)
                {
                    // 退回：重建目标待办，主表一并回写当前节点
                    nodeList = await RetornToNodeProcess(dto, workFlow, model);
                    await InsertDealNodeListAsync(nodeList);
                    workFlow.UpdateNode(dto, model.ToNodeName);
                }
                else
                {
                    model.CCURR_STATUS = 2;
                    model.CIS_FINISH = 1;
                    model.CFINISH_TIME = DateTime.Now;
                    model.CRESULT = "OK";
                }

                // 退回时一并回写当前节点，结案时回写完成状态
				await _db.Updateable<TBL_QC_SPECIAL_FORM>(model).UpdateColumns(p => new
				{
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID,
					p.CCURR_STATUS,
					p.CIS_FINISH,
					p.CFINISH_TIME,
					p.CRESULT,

					p.CFQA_CONFIRM,
					p.CPZ_UNDER_LINE,
					p.CPZ_UNDER_LINE_DESC,
					p.CPZ_OUTER_SIGN,
					p.CPZ_OUTER_SIGN_DESC,
					p.CFQA_MAN,
					p.CFQA_USER_NAME,
					p.CFQA_DATE,
					p.CFQA_DATE_IN,
					p.CFQA_MAN_IN,
					p.CFQA_USER_NAME_IN
				}).ExecuteCommandAsync();


				await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2 && model.DealResult != 2)
                {
                    // 全部节点发送消息
                    Common.PushMessage(dto.Id, "特采申请单", "FQA跟进及效果确认", dto.DealResult, dto.UserName, dto.RealName, dto.DealContent, _db);
                }
                else if(model.DealResult == 2)
                {
                    PushMessage(model, nodeList, 1, "", _db);
                }
                return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"操作异常：{ex.Message}");
			}
		}

        /// <summary>
        /// 重建会签签署表：先删该单旧记录再插入，避免退回重走后签署行重复。
        /// </summary>
        /// <param name="billId">特采单ID</param>
        /// <param name="nodeId">当前会签节点ID</param>
        /// <param name="userName">操作人账号</param>
        /// <param name="dealTime">处理时间</param>
        /// <param name="deptNos">会签部门编号，逗号分隔</param>
        /// <param name="deptNames">会签部门名称，逗号分隔</param>
        /// <returns></returns>
		private async Task<bool> InsertDealNode(long billId,long nodeId,string userName,DateTime dealTime, string deptNos,string deptNames)
        {
            // 先清后增，保证同一单据只有当前这一轮签署记录
            await _db.Deleteable<TBL_QC_SPECIAL_FORM_NODE>().Where(p => p.CHID == billId).ExecuteCommandAsync();

			List<TBL_QC_SPECIAL_FORM_NODE> fNodeList = new List<TBL_QC_SPECIAL_FORM_NODE>();

			if (string.IsNullOrEmpty(deptNos))
			{
				deptNos = "FGLD,01";
				deptNames = "分管领导,总经理";
			}
			else
			{
				deptNos += ",FGLD,01";
				deptNames += ",分管领导,总经理";
			}
			string[] tmpArr = deptNos.Split(',');
			string[] tmpArr1 = deptNames.Split(",");



			for(int i=0;i<tmpArr.Length;i++)
			{
				TBL_QC_SPECIAL_FORM_NODE fNode = new TBL_QC_SPECIAL_FORM_NODE
				{
					CDATETIME_CREATED = dealTime,
					CDATETIME_MODIFIED = dealTime,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CDEAL_RESULT = 0,
					CNODE_ID =nodeId,
					CHID = billId,
					CKIND = tmpArr[i],
					CREAL_NAME = "",
					CKIND_NAME = tmpArr1[i]
				};
				fNodeList.Add(fNode);
			}

            await _db.Insertable<TBL_QC_SPECIAL_FORM_NODE>(fNodeList).ExecuteCommandAsync();
            return true;
        }

		private bool PushMessage(TBL_QC_SPECIAL_FORM data, string userName, SqlSugarClient db)
		{
			return PushMessage(data, userName, 1, "", db);
		}

		public bool PushMessage(TBL_QC_SPECIAL_FORM data, List<TBL_QC_DEAL_NODE> nodeList, int dealResult, string reason, SqlSugarClient db)
		{
			string users = string.Join(",", nodeList.Select(p => p.CDEAL_MAN));
			return PushMessage(data, users.Replace(",", "','"), dealResult, reason, db);
		}

		private bool PushMessage(TBL_QC_SPECIAL_FORM data, string userName, int dealResult, string reason, SqlSugarClient db)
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

		


        public async Task<TBL_QC_SPECIAL_FORM> GetBillDetail(long id)
        {
            TBL_QC_SPECIAL_FORM model = await _db.Queryable<TBL_QC_SPECIAL_FORM>().Where((a) => a.CID == id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不存在");
            }

            string  currNode = model.CCURR_NODE.ToString();

            // 获取附件
            model.AttachList = await _db.Queryable<TBL_QC_ATTACHES>().Where(p=>p.CMAIN_ID == id).ToListAsync();

			model.SignNodeList = await _db.Queryable<TBL_QC_SPECIAL_FORM_NODE>().Where(p => p.CHID == id).ToListAsync();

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
			string sql = $"select top 1 cno from TBL_QC_SPECIAL_FORM where CAPPLY_DATE>='{sDate.ToString("yyyy-MM-dd HH:00")}' and CAPPLY_DATE<'{eDate.ToString("yyyy-MM-dd HH:00")}' order by cno desc";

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

			string newNo = $"TC-{dateStr}-{count.ToString().PadLeft(4, '0')}";
			return newNo;

		}
	}
}
