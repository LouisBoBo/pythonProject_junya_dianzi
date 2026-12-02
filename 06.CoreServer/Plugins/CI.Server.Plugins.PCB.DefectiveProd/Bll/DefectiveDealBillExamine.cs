using MathNet.Numerics;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System.Data;
using System.Diagnostics;
using WebApiClient.Attributes;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 不合格品处理单审批
    /// </summary>
    public class DefectiveDealBillExamine
    {

        private SqlSugarClient _db;
        private ILogger _logger;

        public DefectiveDealBillExamine(SqlSugarClient db)
        {
            _db = db;
        }

        public async Task<bool> Examine(ExamineDto dto)
        {
            bool result = true;
            switch (dto.NodeName)
            {
                case "申请审批":
                    result = await ExamineApply(dto);
                    break;
                case "品质确认审批": // IPQA主管审批
                    result = await ExaminePzConfirm(dto);
                    //result = await ExaminePzConfirmNew(dto);
                    break;
                case "工艺经理指派":
                    result = await Designate(dto);
                    break;
                case "责任部经理指派":
                    result = await Designate(dto);
                    break;
                case "工艺部跟进审批":
                    result = await ExamineGyFollowUp(dto);
                    result = true;
                    break;
                case "责任部门原因分析审批":
                    result = await ExamineReasonAnaly(dto);
                    result = true;
                    break;
                case "纠正和预防措施经理审批":
                case "责任部门经理审批":
                    result = await ExaminePrecaution(dto);
                    result = true;
                    break;
                case "品质部跟进验证审批":
                    result = await ExamineVerify(dto);
                    result = true;
                    break;
               
            }

            return result;
        }

        /// <summary>
        /// 不合格品处理单审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ExamineBill(ExamineBillDto dto)
        {
            TBL_QC_RETURN_NODE rNode = null;

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";

            TBL_QC_DEFECTIVE_APPLY_DATA model = null;

            TBL_QC_DEAL_NODE nextNode = null;

            //TBL_QC_DEFECTIVE_EXAMINE examineNode = new TBL_QC_DEFECTIVE_EXAMINE
            //{
            //    CUSER_CREATED = dto.UserName,
            //    CUSER_MODIFIED = dto.UserName,
            //    CMAIN_ID = dto.Id,
            //    CNODE_ID = dto.NodeId,
            //    CKIND = dto.Kind,
            //    CCONTENT = dto.DealContent,
            //    CDEAL_MAN = dto.RealName,
            //    CDEAL_RESULT = dto.DealResult
            //};

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            sql = $"update TBL_QC_DEFECTIVE_EXAMINE set CDATETIME_MODIFIED=getdate(), CNODE_ID={dto.NodeId},CDEAL_MAN='{dto.RealName}',";
            if (dto.DealResult == 2)
            {
                if (string.IsNullOrEmpty(dto.DealContent))
                {
                    throw new Exception("退回必须填写原因");
                }

                if (string.IsNullOrEmpty(dto.ToNodeName))
                {
                    throw new Exception("退回必须指定节点");
                }

                rNode = new TBL_QC_RETURN_NODE
                {
                    CBILL_ID = 0,
                    CUSER_CREATED = dto.UserName,
                    CUSER_MODIFIED = dto.UserName,
                    CFROM_NODE_ID = dto.NodeId,
                    CFROM_NODE_NAME = dto.NodeName,
                    CFROM_USER_NAME = dto.UserName,
                    CTO_NODE_NAME = dto.ToNodeName,
                    CIS_DEAL = 0,
                    CMAIN_ID = dto.Id
                };

                nextNode = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, dto.ToNodeName);
                sql += $" CDEAL_RESULT=2,CRETURN_TO_NODE_NAME='{dto.ToNodeName}',";
            }
            else
            {
                // 同意
                model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
                if (model == null)
                {
                    throw new Exception("参数错误，不合格品处理单不存在！");
                }

                sql += " CDEAL_RESULT=1,";
            }

            sql += $"CCONTENT='{dto.DealContent}' where cmain_id={dto.Id} and ckind='{dto.Kind}' and CSTATE='A'";

            try
            {
                await _db.BeginTranAsync();

                // 更新审批节点
                await _db.Ado.ExecuteCommandAsync(sql);

                // 退回
                if (rNode != null)
                {
                    await _db.Insertable<TBL_QC_RETURN_NODE>(rNode).ExecuteCommandAsync();                    
                    ReturnBillExamine(dto,rNode);

                    // 新增退回节点
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nextNode).ExecuteCommandAsync();
                    
                   sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='{dto.ToNodeName}',CCURR_NODE_ID={nextNode.CID} where CID={dto.Id}";

                    await _db.Ado.ExecuteCommandAsync(sql);
                }
                // 更新节点信息               
                UpdateNode(dto, returnNodeName);

             
                string sendMan = "";
                if (dto.DealResult == 1)
                {
                   sendMan =  await BillExamineFinished(dto, model);
                }  
                
                await _db.CommitTranAsync();

                // 发送消息
                //TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
                if (!string.IsNullOrEmpty(sendMan))
                {
                    Common.PushMessage(model, sendMan, dto.DealResult, dto.DealContent, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批申请单异常：{ex.Message}");
            }            
        }

        /// <summary>
        /// 创建审批节点
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private async Task<DefectiveExamineDto> CreateExamineNodes(ExamineDto dto)
        { 
            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p=>p.CID == dto.Id).FirstAsync();
            if (model == null)
            {
                throw new Exception("操作错误，不合格处理单不存在！");
            }

            DefectiveExamineDto result = new DefectiveExamineDto();

            List<string> nodeNameList = new List<string>();
            List<string> deptCodeList = new List<string>();
            List<string> kindList = new List<string>();
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEFECTIVE_EXAMINE> examineList = new List<TBL_QC_DEFECTIVE_EXAMINE>();
            nodeNameList.Add("生产部经理审批");
            deptCodeList.Add("02");
            kindList.Add("01");


            nodeNameList.Add("工艺部经理审批");
            deptCodeList.Add("11");
            kindList.Add("02");

            nodeNameList.Add("品质部经理审批");
            deptCodeList.Add("03");
            kindList.Add("03");

            nodeNameList.Add("计划部经理审批");
            deptCodeList.Add("1401");
            kindList.Add("04");
            if (model.CQC_CRES_BELONG == "供应商")
            {
                nodeNameList.Add("采购部经理审批");
                deptCodeList.Add("07");
                kindList.Add("05");
            }

            //nodeNameList.Add("总经理审批");

            for (int i = 0; i < nodeNameList.Count; i++)
            {
                var tmpList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "部门经理审批", deptCodeList[i], 1, "", nodeNameList[i].Replace("审批",""));
                tmpList.ForEach(item =>
                {
                    item.CEXAMINE_KIND = kindList[i];
                    item.CKIND = 2;
                });


                if (tmpList != null && tmpList.Count > 0)
                { 
                    nodeList.AddRange(tmpList);
                }

                examineList.Add(CreateExamine(dto, kindList[i]));
            }

            result.NodeList = nodeList;
            result.ExamineList = examineList;
            return result;
        }

        private TBL_QC_DEFECTIVE_EXAMINE CreateExamine(ExamineDto dto,string kind)
        {
            TBL_QC_DEFECTIVE_EXAMINE examineNode = new TBL_QC_DEFECTIVE_EXAMINE
            {
                CUSER_CREATED = dto.UserName,
                CUSER_MODIFIED = dto.UserName,
                CMAIN_ID = dto.Id,
                CNODE_ID = dto.NodeId,
                CKIND = kind,
                CCONTENT = "",
                CDEAL_MAN = "",
                CDEAL_RESULT = 0
            };
            return examineNode;
        }

        private async Task<string> BillExamineFinished(ExamineBillDto dto,TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
           
           
           string sendMan = "";
            string sql = $"select count(cid) from TBL_QC_DEFECTIVE_EXAMINE where CSTATE='A' and cdeal_result=1 and cmain_id={model.CID}";
            DataTable dt = await _db.Ado.GetDataTableAsync(sql);
            int rowCount = 0;
            int finishCount = int.Parse( dt.Rows[0][0].ToString());

            sql = $"select count(cid) from TBL_QC_DEFECTIVE_EXAMINE where CSTATE='A' and cmain_id={model.CID}";
            dt = await _db.Ado.GetDataTableAsync(sql);
            rowCount = int.Parse(dt.Rows[0][0].ToString());

            bool isFinish = finishCount>=rowCount ?true : false;

            TBL_QC_DEFECTIVE_EXAMINE examineInfo = null;

          

            if (isFinish)
            {
                if (model.CQC_LEVEL == "重大" && dto.Kind != "06")
                {
                    // 提交总经理审批
                    nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "总经理审批", "01", 1, "总经理");
                    nodeList.ForEach(item => { item.CKIND = 2; item.CEXAMINE_KIND = "06"; });
                    examineInfo = CreateExamine(dto, "06");
                    examineInfo.CNODE_ID = nodeList[0].CID;

                   await  _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(examineInfo).ExecuteCommandAsync();

                    sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='总经理审批',CCURR_NODE_ID={nodeList[0].CID} where cid={model.CID}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    sendMan = nodeList[0].CDEAL_MAN;

				}
                else
                {
                    if ( model.CQC_LEVEL == "轻微" )
                    {
						// 完成
						sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_STATUS=3,CIS_FINISH=1,CFINISH_TIME=getdate() where cid={model.CID}";
						await _db.Ado.ExecuteCommandAsync(sql);
					}
                    else
                    {
                        // 提交，品质确认工程师继续跟进
                        sendMan= await CommitIPQAFllowup(dto, model);
                        
					}
				}
            }


            return sendMan ;
        }



		private async Task<string> CommitIPQAFllowup(ExamineDto dto, TBL_QC_DEFECTIVE_APPLY_DATA info)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

				
			string deptCode = Common.GetRespDeptCode(info.CQC_CRES_BELONG);		

			// 提交，品质确认工程师继续跟进
			nodeList = await CreateCorrectDealNode(dto, info.CQC_CRES_BELONG, dto.UserName, DateTime.Now, dto.NodeName, "品质确认", "品质部跟进验证");

			string sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='{nodeList[0].CNAME}',CCURR_NODE_ID={nodeList[0].CID} where cid={dto.Id}";
		

			// 更新单据的流程节点
			await _db.Ado.ExecuteCommandAsync(sql);

			UpdateNode(dto);

			// 新增下一个节点
			await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();		
			await _db.CommitTranAsync();

			return nodeList[0].CDEAL_MAN;
			
		}

		private async Task<bool> ExamineApply(ExamineDto dto)
        {
            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }

            if (dto.DealResult == 1)
            {
                if (dto.NextDealEmp == null) throw new Exception("必须指定品质工程师");

                if (string.IsNullOrEmpty(dto.NextDealEmp.cuser_name)
                    || string.IsNullOrEmpty(dto.NextDealEmp.cdisplay_name)
                    || dto.NextDealEmp.cid == 0
                    )
                {
                    throw new Exception("必须指定品质工程师");
                }
            }
            
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

           
            model.CSUPERVISE_MAN = dto.RealName;
            model.CSUPERVISE_TIME = DateTime.Now;
            if (dto.DealResult == 1)
            {
                nodeList = Common.CreateDealNode(dto.Id,dto.NextDealEmp.cid, dto.NextDealEmp.cuser_name,dto.NextDealEmp.cdisplay_name, DateTime.Now, "品质确认",1,_db);
                model.CCONFIG_RESULT = dto.DealContent;
                model.CCURR_NODE = "品质确认";
                model.CCURR_NODE_ID = nodeList[0].CID;               
            }
            else
            {
               var node = await CreateReturnNode( model, DateTime.Now, "审批退回");
                model.CCONFIG_RESULT = $"[退回]{dto.DealContent}";
                model.CCURR_NODE = "审批退回";
                model.CCURR_NODE_ID = node.CID;
               nodeList.Add(node);
            }

            try
            {
               await  _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).UpdateColumns(p => new
                {
                    p.CSUPERVISE_MAN,
                    p.CSUPERVISE_TIME,
                    p.CCONFIG_RESULT,
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID
                }).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync(); 

                await _db.CommitTranAsync();

                // 发送消息
                Common.PushMessage(model, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批申请单异常：{ex.Message}");
            }
        }

        /// <summary>
        ///  IPQA主管审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<bool> ExaminePzConfirm(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }
            model.CSUPERVISE_MAN_PZ = dto.RealName;
            model.CSUPERVISE_TIME_PZ = DateTime.Now;
            model.CIS_FINISH = 0;
            model.CFINISH_TIME = DateTime.Now;

            DefectiveExamineDto res = new DefectiveExamineDto();
            string sql = "";

            if (dto.DealResult == 1)
            {
                ////不需要返工了
                //if (model.CQC_RULE == "返工")
                //{
                //    // 工艺部经理指派工艺工程
                //    //model.CCURR_NODE = "工艺经理指派";
                //    //nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "11", "工艺部");

                //    // 不需要工艺经理指派，直接进入工艺部跟进
                //    model.CCURR_NODE = "工艺部跟进";
                    
                //    nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "品质确认", model.CCURR_NODE, model.CPROC_ID, "GY");
                //    model.CCURR_NODE_ID = nodeList[0].CID;
                  
                //    model.CCURR_STATUS = 1;
                //}
                //else
                {
                    // 特采 、报废
                    if (model.CQC_LEVEL == "轻微")
                    {
                        // 进入审批环节                        
                        model.CCURR_STATUS = 2;
                        model.CFINISH_TIME = DateTime.Now;

                        //创建审批节点
                        res = await CreateExamineNodes(dto);
                        nodeList = res.NodeList;
                        model.CCURR_NODE = "部门经理审批";
                        model.CCURR_NODE_ID = nodeList[0].CID;
                    }
                    else
                    {
                        // 责任部经理指派工程师
                        //model.CCURR_NODE = "责任部经理指派";
                        //string respDeptCode = Common.GetRespDeptCode(model.CQC_CRES_BELONG);
                        //nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, respDeptCode, model.CQC_CRES_BELONG);

                        string respDeptCode = Common.GetRespKindCode(model.CQC_CRES_BELONG);
                        // 不需要责任部经理指派，直接进入责任部原因分析
                        model.CCURR_NODE = "责任部门原因分析";

                        nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "品质确认", model.CCURR_NODE, model.CPROC_ID, respDeptCode);

                        model.CCURR_NODE_ID = nodeList[0].CID;
                        model.CCURR_STATUS = 1;
                    }
                }

                model.CCONFIG_RESULT_PZ = dto.DealContent;
            }
            else
            {
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "品质确认");
                model.CCONFIG_RESULT_PZ = $"[退回]{dto.DealContent}";
                model.CCURR_NODE = "品质确认";
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).UpdateColumns(p => new
                {
                    p.CSUPERVISE_MAN_PZ,
                    p.CSUPERVISE_TIME_PZ,
                    p.CCONFIG_RESULT_PZ,
                    p.CCURR_STATUS,
                    p.CFINISH_TIME,
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID
                }).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                if (model.CCURR_STATUS == 2)
                {
                    // 新增审批信息
                    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
                }
                if (dto.IsReturnNode)
                {
                    sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 如果是部门经理审批节点，更新（新增）审批节点
                    UpdateExamineNode(nodeList);
                }

                await _db.CommitTranAsync();

                // 发送消息
                Common.PushMessage(model, nodeList, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
        ///  IPQA主管审批（新）
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<bool> ExaminePzConfirmNew(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }
            model.CSUPERVISE_MAN_PZ = dto.RealName;
            model.CSUPERVISE_TIME_PZ = DateTime.Now;
            model.CIS_FINISH = 0;
            model.CFINISH_TIME = DateTime.Now;

            DefectiveExamineDto res = new DefectiveExamineDto();
            string sql = "";

            if (dto.DealResult == 1)
            {
                if (model.CQC_RULE == "返工")
                {
                    // 工艺部经理指派工艺工程
                    //model.CCURR_NODE = "工艺经理指派";
                    //nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 1, "11", "工艺部");

                    // 不需要工艺经理指派，直接进入工艺部跟进
                    model.CCURR_NODE = "工艺部跟进";

                    nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "品质确认", model.CCURR_NODE, model.CPROC_ID, "GY");
                    model.CCURR_NODE_ID = nodeList[0].CID;

                    model.CCURR_STATUS = 1;
                }
                else
                {
                    // 特采 、报废
                    if (model.CIS_DO_PRECAUTION == false)
                    {
                        // 进入审批环节                        
                        model.CCURR_STATUS = 2;
                        model.CFINISH_TIME = DateTime.Now;

                        //创建审批节点
                        res = await CreateExamineNodes(dto);
                        nodeList = res.NodeList;
                        model.CCURR_NODE = "部门经理审批";
                        model.CCURR_NODE_ID = nodeList[0].CID;
                    }
                    else
                    {
                        string respDeptCode = Common.GetRespKindCode(model.CQC_CRES_BELONG);
                        // 责任人分析原因
                        model.CCURR_NODE = "责任人分析原因";

                        nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "品质确认", model.CCURR_NODE, model.CPROC_ID, respDeptCode);

                        model.CCURR_NODE_ID = nodeList[0].CID;
                        model.CCURR_STATUS = 1;
                    }
                }

                model.CCONFIG_RESULT_PZ = dto.DealContent;
            }
            else
            {
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "品质确认");
                model.CCONFIG_RESULT_PZ = $"[退回]{dto.DealContent}";
                model.CCURR_NODE = "品质确认";
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).UpdateColumns(p => new
                {
                    p.CSUPERVISE_MAN_PZ,
                    p.CSUPERVISE_TIME_PZ,
                    p.CCONFIG_RESULT_PZ,
                    p.CCURR_STATUS,
                    p.CFINISH_TIME,
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID
                }).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                if (model.CCURR_STATUS == 2)
                {
                    // 新增审批信息
                    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
                }
                if (dto.IsReturnNode)
                {
                    sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 如果是部门经理审批节点，更新（新增）审批节点
                    UpdateExamineNode(nodeList);
                }

                await _db.CommitTranAsync();

                // 发送消息
                Common.PushMessage(model, nodeList, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 指派
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<bool> Designate(ExamineDto dto)
        {
            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }

            if (dto.DealResult == 1)
            {
                if (dto.NextDealEmp == null) throw new Exception("必须指定工程师");

                if (string.IsNullOrEmpty(dto.NextDealEmp.cuser_name)
                    || string.IsNullOrEmpty(dto.NextDealEmp.cdisplay_name)
                    || dto.NextDealEmp.cid == 0
                    )
                {
                    throw new Exception("必须指定工程师");
                }
            }

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

           
            //model.CSUPERVISE_MAN = dto.RealName;
            //model.CSUPERVISE_TIME = DateTime.Now;

            if (dto.DealResult == 1)
            {
                if (dto.NodeName == "工艺经理指派")
                {
                    model.CCURR_NODE = "工艺部跟进";
                }
                else
                {
                    // 责任部经理指派
                    model.CCURR_NODE = "责任部门原因分析";
                }

                nodeList = Common.CreateDealNode(dto.Id, dto.NextDealEmp.cid, dto.NextDealEmp.cuser_name, dto.NextDealEmp.cdisplay_name, DateTime.Now, model.CCURR_NODE, 1, _db);
                model.CCONFIG_RESULT = dto.DealContent;

                
                
                model.CCURR_NODE_ID = nodeList[0].CID;
            }
            else
            {
                model.CCURR_NODE = "品质确认";
                var node = await CreateReturnNode(dto.Id,dto.UserName, DateTime.Now, model.CCURR_NODE);
                model.CCONFIG_RESULT = $"[退回]{dto.DealContent}";            
                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).UpdateColumns(p => new
                {
                    p.CSUPERVISE_MAN,
                    p.CSUPERVISE_TIME,
                    p.CCONFIG_RESULT,
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID
                }).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                await _db.CommitTranAsync();

                // 发送消息
                Common.PushMessage(model, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"指派异常：{ex.Message}");
            }
        }

        private async Task<bool> ExamineGyFollowUp(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_GY_FOLLOW_UP model = await _db.Queryable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>()
                .Where(p => p.CMAIN_ID == dto.Id)
                .OrderByDescending(p=>p.CID)
                .FirstAsync();

            if (model == null)
            {
                throw new Exception("工艺跟进单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }


            model.CGY_CSUPERVISE_MAN = dto.RealName;
            model.CGY_CSUPERVISE_TIME = DateTime.Now;
            model.CDATETIME_MODIFIED = DateTime.Now;

            string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";

            //string roleCode = GetRespRoleCode(dto.Id);

            DefectiveExamineDto res = new DefectiveExamineDto();

            bool handleIsFinished = false;

            TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (applyData == null)
            {
                throw new Exception("操作错误，申请单不存在");
            }

            if (dto.DealResult == 1)
            {
                //nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "责任部门原因分析",roleCode);

                // 判断严重程度
               

                if (applyData.CQC_LEVEL == "轻微")
                {
                    // 进入审批环节 、创建审批节点
                    res = await CreateExamineNodes(dto);
                    nodeList = res.NodeList;
                    applyData.CCURR_NODE = "部门经理审批";
                    // 申请单处理已完成
                    handleIsFinished = true;  
                    sql += $" CCURR_NODE='部门经理审批',CCURR_NODE_ID={nodeList[0].CID},CCURR_STATUS=2,CFINISH_TIME=getdate()";
                }
                else
                {
                    // 责任部经理指派工程师

                    //string respDeptCode = Common.GetRespDeptCode(applyData.CQC_CRES_BELONG);
                    // nodeList = await CreateDealNode(dto.Id, model.CUSER_CREATED, model.CDATETIME_CREATED, "责任部经理指派", 1, respDeptCode, applyData.CQC_CRES_BELONG);

                    // nodeList.ForEach(p => p.CKIND = 2);

                    // 根据责任工序，取相应的品质工程师，不需要责任部经理指派
                   
                    string kind = "PZ";
                    if (applyData.CQC_CRES_BELONG == "生产")
                    {
                        kind = "ZG";// 责任是生产，
                    }
                    else if (applyData.CQC_CRES_BELONG == "工艺")
                    {
                        kind = "GY";
                    }
                    else
                    {
                        kind = "PZ";// 暂时默认是品质工程师
                    }

                    applyData.CCURR_NODE = "责任部门原因分析";
                    nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "工艺部跟进", "责任部门原因分析", applyData.CPROC_ID, kind);
                    sql += $" CCURR_NODE='责任部门原因分析',CCURR_NODE_ID={nodeList[0].CID},CCURR_STATUS=1";
                }


                model.CCRES_SUPERVISE_RESULT = dto.DealContent;
            }
            else
            {
                // 退回到工艺部跟进
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "工艺部跟进");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
                nodeList.Add(node);
            }

            sql += $" where cid={dto.Id}";

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>(model).UpdateColumns(p => new
                {
                    p.CGY_CSUPERVISE_MAN,
                    p.CGY_CSUPERVISE_TIME,
                    p.CCRES_SUPERVISE_RESULT
                }).ExecuteCommandAsync();

                // 更新单据的流程节点
                await _db.Ado.ExecuteCommandAsync(sql);

                UpdateNode(dto);

                // 新增下一个节点
               await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                if (handleIsFinished)
                {
                    // 新增审批信息
                    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
                }

                if (dto.IsReturnNode)
                {
                    sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 如果是部门经理审批节点，更新（新增）审批节点
                    UpdateExamineNode(nodeList);
                }

                await _db.CommitTranAsync();

                // 发送消息
                Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批申请单异常：{ex.Message}");
            }
        }

        private async Task<bool> ExamineReasonAnaly(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_REASON_ANALY model = await _db.Queryable<TBL_QC_DEFECTIVE_REASON_ANALY>()
                .Where(p => p.CMAIN_ID == dto.Id)
                .OrderByDescending(p => p.CID)
                .FirstAsync();

            if (model == null)
            {
                throw new Exception("责任部分原因分析单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }


            model.CCRES_SUPERVISE = dto.RealName;
            model.CCRES_SUPERVISE_TIME = DateTime.Now;

            string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";


			TBL_QC_DEFECTIVE_APPLY_DATA info = _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).First();
			if (model == null)
			{
				throw new Exception("不合格品处理单不存在");
			}

            string deptCode = Common.GetRespDeptCode(info.CQC_CRES_BELONG);




			if (dto.DealResult == 1)
            {
                //nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "纠正和预防措施", deptCode, 2, processNo);
                //nodeList = await CreateNextDealNode(dto, DateTime.Now, "责任部门原因分析", "纠正和预防措施", deptCode, 2, processNo);
                // 取责任原因分析节点的处理人，继续处理纠正和预防措施
                nodeList = await CreateCorrectDealNode(dto,info.CQC_CRES_BELONG,  dto.UserName, DateTime.Now, "责任部门原因分析", "责任部门原因分析", "纠正和预防措施");
                model.CCRES_SUPERVISE_RESULT = dto.DealContent;
                sql += $" CCURR_NODE='{nodeList[0].CNAME}',CCURR_NODE_ID={nodeList[0].CID}";
            }
            else
            {
                // 退回到责任部门原因分析
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "责任部门原因分析");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
                nodeList.Add(node);
            }

            sql += $" where cid={dto.Id}";

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_REASON_ANALY>(model).UpdateColumns(p => new
                {
                    p.CCRES_SUPERVISE,
                    p.CCRES_SUPERVISE_TIME,
                    p.CCRES_SUPERVISE_RESULT
                }).ExecuteCommandAsync();

                // 更新单据的流程节点
                await _db.Ado.ExecuteCommandAsync(sql);

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                if (dto.IsReturnNode)
                {
                    sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 如果是部门经理审批节点，更新（新增）审批节点
                    UpdateExamineNode(nodeList);
                }

                await _db.CommitTranAsync();

                // 发送消息
                TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
                Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批申请单异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 预防措施审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<bool> ExaminePrecaution(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_PRECAUTION model = await _db.Queryable<TBL_QC_DEFECTIVE_PRECAUTION>()
                .Where(p => p.CMAIN_ID == dto.Id)
                .OrderByDescending(p => p.CID)
                .FirstAsync();

            if (model == null)
            {
                throw new Exception("纠正和预防措施单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }


            model.CACTION_CRES_MANAGE = dto.RealName;
            model.CACTION_CRES_MANAGE_TIME = DateTime.Now;

            string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";


			TBL_QC_DEFECTIVE_APPLY_DATA info = _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).First();
			if (model == null)
			{
				throw new Exception("不合格品处理单不存在");
			}
			int currStatus = 1;

			string deptCode = Common.GetRespDeptCode(info.CQC_CRES_BELONG);
			DefectiveExamineDto res = new DefectiveExamineDto();

			if (dto.DealResult == 1)
            {

				// 进入审批环节
				res = await CreateExamineNodes(dto);
				nodeList = res.NodeList;
				//nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "生产部经理审批", "", 1, "02");
				sql += $" CCURR_STATUS=2,CFINISH_TIME=getdate(),CCURR_NODE='部门经理审批',CCURR_NODE_ID={nodeList[0].CID}";

				currStatus = 2;
			}
            else
            {
                // 退回到工艺部跟进
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "纠正和预防措施");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
                nodeList.Add(node);
            }

            sql += $" where cid={dto.Id}";

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_PRECAUTION>(model).UpdateColumns(p => new
                {
                    p.CACTION_CRES_MANAGE,
                    p.CACTION_CRES_MANAGE_TIME,
                    p.CCRES_SUPERVISE_RESULT
                }).ExecuteCommandAsync();

                // 更新单据的流程节点
                await _db.Ado.ExecuteCommandAsync(sql);

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				if (currStatus == 2)
				{
					// 新增审批信息
					await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
				}


				//if (dto.IsReturnNode)
    //            {
    //                sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
    //                await _db.Ado.ExecuteCommandAsync(sql);

    //                // 如果是部门经理审批节点，更新（新增）审批节点
    //                UpdateExamineNode(nodeList);
    //            }

                await _db.CommitTranAsync();

                // 发送消息
                TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
                Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }


        /// <summary>
        /// 跟进验证审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<bool> ExamineVerify(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_PZ_FOLLOW_UP model = await _db.Queryable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>()
                .Where(p => p.CMAIN_ID == dto.Id)
                .OrderByDescending(p => p.CID)
                .FirstAsync();

            if (model == null)
            {
                throw new Exception("跟进验证单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }

            int currStatus = 1;

            model.CQC_FOLLOW_UP_SUPERVISE = dto.RealName;
            model.CQC_FOLLOW_UP_SUPERVISE_TIME = DateTime.Now;

            
            string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set ";

           // string deptCode = GetRespDeptCode(dto.Id, out string processNo);

            DefectiveExamineDto res = new DefectiveExamineDto();

            //bool isContinue = false;

            model.CCRES_SUPERVISE_RESULT = dto.DealContent;

            if (dto.DealResult == 1)
            {
				// 完成
				sql += $" CCURR_STATUS=3,CIS_FINISH=1,CFINISH_TIME=getdate()";
			}
            else
            {
                // 退回到
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "品质部跟进验证");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
                nodeList.Add(node);
            }
            sql += $" where cid={dto.Id}";

            

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>(model).UpdateColumns(p => new
                {
                    p.CQC_FOLLOW_UP_SUPERVISE,
                    p.CQC_FOLLOW_UP_SUPERVISE_TIME,
                    p.CCRES_SUPERVISE_RESULT
                }).ExecuteCommandAsync();               

                UpdateNode(dto);

                // 新增下一个节点
                if (nodeList.Count > 0)
                {
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                }
                // 更新单据的流程节点
                await _db.Ado.ExecuteCommandAsync(sql);

                // 如果是退回节点，修改处理标志
                sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CMAIN_ID={dto.Id} and CTO_NODE_NAME='品质部跟进验证' ";
                await _db.Ado.ExecuteCommandAsync(sql);


                await _db.CommitTranAsync();

                // 发送消息
                
				if (nodeList.Count > 0)
				{  
                    TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
					Common.PushMessage(applyData, nodeList, dto.DealResult, dto.DealContent, _db);
				}
				return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

		private async Task<bool> ExamineVerifyBAK(ExamineDto dto)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			TBL_QC_DEFECTIVE_PZ_FOLLOW_UP model = await _db.Queryable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>()
				.Where(p => p.CMAIN_ID == dto.Id)
				.OrderByDescending(p => p.CID)
				.FirstAsync();

			if (model == null)
			{
				throw new Exception("跟进验证单不存在");
			}

			if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
			{
				throw new Exception("退回必须填写原因");
			}

			int currStatus = 1;

			model.CQC_FOLLOW_UP_SUPERVISE = dto.RealName;
			model.CQC_FOLLOW_UP_SUPERVISE_TIME = DateTime.Now;


			string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set ";

			// string deptCode = GetRespDeptCode(dto.Id, out string processNo);

			DefectiveExamineDto res = new DefectiveExamineDto();

			//bool isContinue = false;

			model.CCRES_SUPERVISE_RESULT = dto.DealContent;

			if (dto.DealResult == 1)
			{
				//if (model.CQC_FOLLOW_UP == "继续跟进")
				//{
				//    // 继续在原节点
				//   // nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "工艺部跟进", "UN-14");
				//    //isContinue = true;
				//   // sql += $" CCURR_NODE='工艺部跟进',CCURR_NODE_ID={nodeList[0].CID}";
				//}
				//else
				//{
				//    // 进入审批环节
				//    res = await CreateExamineNodes(dto);
				//    nodeList = res.NodeList;
				//    //nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "生产部经理审批", "", 1, "02");
				//    sql += $" CCURR_STATUS=2,CFINISH_TIME=getdate(),CCURR_NODE='部门经理审批',CCURR_NODE_ID={nodeList[0].CID}";
				//    if (model.CQC_FOLLOW_UP == "重新发出CAR")
				//    {
				//        sql += $",CCAR_NO='{carNo}'";
				//    }
				//    currStatus = 2;
				//}

				// 进入审批环节
				res = await CreateExamineNodes(dto);
				nodeList = res.NodeList;
				//nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "生产部经理审批", "", 1, "02");
				sql += $" CCURR_STATUS=2,CFINISH_TIME=getdate(),CCURR_NODE='部门经理审批',CCURR_NODE_ID={nodeList[0].CID}";
				//if (model.CQC_FOLLOW_UP == "重新发出CAR")
				//{
				//    sql += $",CCAR_NO='{carNo}'";
				//}
				currStatus = 2;
			}
			else
			{
				// 退回到
				var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "品质部跟进验证");
				model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
				sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
				nodeList.Add(node);
			}
			sql += $" where cid={dto.Id}";

			//TBL_QC_RETURN_NODE rNode = null;
			//if (isContinue)
			//{
			//    rNode = await CreateReturnNodeByNode(dto,"品质部跟进验证", "工艺部跟进");
			//}

			try
			{
				await _db.BeginTranAsync();
				await _db.Updateable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>(model).UpdateColumns(p => new
				{
					p.CQC_FOLLOW_UP_SUPERVISE,
					p.CQC_FOLLOW_UP_SUPERVISE_TIME,
					p.CCRES_SUPERVISE_RESULT
				}).ExecuteCommandAsync();



				UpdateNode(dto);

				// 新增下一个节点
				await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

				if (currStatus == 2)
				{
					// 新增审批信息
					await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
				}

				// 更新单据的流程节点
				await _db.Ado.ExecuteCommandAsync(sql);

				// 如果是退回节点，修改处理标志
				sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CMAIN_ID={dto.Id} and CTO_NODE_NAME='品质部跟进验证' ";
				await _db.Ado.ExecuteCommandAsync(sql);

				//if (isContinue)
				//{
				//    // 继续跟进，插入退回节点
				//    await _db.Insertable<TBL_QC_RETURN_NODE>(rNode).ExecuteCommandAsync();
				//}



				await _db.CommitTranAsync();

				// 发送消息
				TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
				Common.PushMessage(applyData, nodeList, dto.DealResult, dto.DealContent, _db);
				return true;
			}
			catch (Exception ex)
			{
				await _db.RollbackTranAsync();
				throw new Exception($"审批异常：{ex.Message}");
			}
		}

		private async Task<TBL_QC_RETURN_NODE> CreateReturnNodeByNode(ExamineDto dto,string fromNodeName,string toNodeName)
        {
            var node = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CMAIN_ID == dto.Id && p.CNAME == fromNodeName && p.CIS_DEAL == 1).FirstAsync();

            var rNode = new TBL_QC_RETURN_NODE
            {
                CBILL_ID = 0,
                CUSER_CREATED = dto.UserName,
                CUSER_MODIFIED = dto.UserName,
                CFROM_NODE_ID = node.CID,
                CFROM_NODE_NAME = node.CNAME,
                CFROM_USER_NAME = node.CDEAL_USER_NAME,
                CTO_NODE_NAME =toNodeName,
                CIS_DEAL = 0,
                CMAIN_ID = node.CID
            };

            return rNode;
        }

       

        /// <summary>
        /// 审批节点退回
        /// </summary>
        /// <param name="dto"></param>
        private void ReturnBillExamine(ExamineBillDto dto, TBL_QC_RETURN_NODE rNode)
        {
            string sql = $"update TBL_QC_DEFECTIVE_EXAMINE set CSTATE='D' where CMAIN_ID={dto.Id}";

            _db.Ado.ExecuteCommand(sql);

            // 更新接的处理状态
            sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_RESULT=2,CDEAL_CONTETNT='{dto.RealName}退回到{dto.ToNodeName}' where CMAIN_ID={dto.Id} and CIS_DEAL=0 and CNAME='{dto.NodeName}'";
            _db.Ado.ExecuteCommand(sql);
        }

        /// <summary>
        /// 取责任归属角色
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private string GetRespRoleCode(long id)
        { 
            TBL_QC_DEFECTIVE_APPLY_DATA model = _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p=>p.CID==id).First();
            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            string respProcess = model.CQC_CRES_BELONG.ToString();
            string roleCode = "";
            switch (respProcess)
            {
                case "生产":
                    roleCode = "UN-09";
                    break;
                case "工艺":
                    roleCode = "UN-14";
                    break;
                case "设备":
                    roleCode = "UN-13";
                    break;
                case "供应商":
                    roleCode = "UN-11";
                    break;
                case "工程":
                    roleCode = "UN-08";
                    break;
                case "其他":
                    roleCode = "UN-12";
                    break;
            }

            return roleCode;
        }

        /// <summary>
        /// 责任归属部门
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private string GetRespDeptCode(long id,out string respProcess)
        {
            TBL_QC_DEFECTIVE_APPLY_DATA model = _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == id).First();
            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            respProcess = model.CQC_CRES_BELONG.ToString();
            string deptCode = Common.GetRespDeptCode(respProcess);

            return deptCode;
        }



        

        private void UpdateNode(ExamineDto dto, string returnNodeName = "")
        {
          
            string sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT={dto.DealResult},CDEAL_CONTETNT='{dto.DealContent}',CRETURN_TO_NODE_NAME='{returnNodeName}' where cid={dto.NodeId}";

            _db.Ado.ExecuteCommand(sql);
        }

        private void UpdateExamineNode(List<TBL_QC_DEAL_NODE> nodeList)
        {
            if (nodeList[0].CNAME != "部门经理审批")
            {
                return;
            }

            List<TBL_QC_DEFECTIVE_EXAMINE> examineList = new List<TBL_QC_DEFECTIVE_EXAMINE>();
            foreach (var item in nodeList)
            {
                examineList.Add(new TBL_QC_DEFECTIVE_EXAMINE
                {
                    CUSER_CREATED = item.CUSER_CREATED,
                    CUSER_MODIFIED = item.CUSER_MODIFIED,
                    CMAIN_ID = item.CMAIN_ID,
                    CNODE_ID = item.CID,
                    CKIND = item.CEXAMINE_KIND,
                    CCONTENT = "",
                    CDEAL_MAN = item.CDEAL_MAN,
                    CDEAL_RESULT = 0
                });
            }

            _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(examineList).ExecuteCommand();
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, int orgLevel, string deptCode, string deptName)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

			string position = orgLevel == 1 ? "经理" : "主管";

            DataTable dt = await
               _db.Ado.GetDataTableAsync($"exec SP_GET_DEPT_LEADER '','{deptCode}',{orgLevel}");

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"{deptName}未配置{position}，请联系管理员在“不合格品-{position}”配置");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };

				delegateNodeList = Common.CreateDelegateNode(node,2, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {
                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 2;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }


        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string deptNo,int kind,string processNo,string roleName="")
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

			string kindName = kind == 1 ? "经理" : "主管";

            DataTable dt = await
               _db.Ado.GetDataTableAsync($"exec SP_GET_DEPT_LEADER '{processNo}','{deptNo}',{kind}");

            if (dt == null || dt.Rows.Count == 0)
            {
                if (string.IsNullOrEmpty(roleName))
                {
                    throw new Exception($"责任部门：未配置{kindName},请先在角色配置{kindName}");
                }
                else
                {
                    throw new Exception($"未配置{roleName},请先在角色配置{kindName}");
                }
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };

				delegateNodeList = Common.CreateDelegateNode(node,1, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {

                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    //node.ROLE_NAME = dr["cdisplay_name"].ToString();

                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CKIND = 1;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }


        private async Task<List<TBL_QC_DEAL_NODE>> CreateNextDealNode(ExamineDto dto,DateTime date, string currNodeName, string nextNodeName, string roleCode)
        { 
            // 1.判断该节点是否是退回节点
            TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>().Where(p=>p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL ==0 && p.CMAIN_ID == dto.Id).OrderByDescending(p=>p.CID).FirstAsync();
            // 不存在，按流程获取下一个节点
            if (rNode == null)
            { 
                return await CreateDealNode(dto.Id,dto.UserName,date,nextNodeName,roleCode);
            }

            dto.IsReturnNode = true;
            dto.ReturnNodeId = rNode.CID;

            return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
        }

        /// <summary>
        /// 根据工序创建下一个节点
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="date"></param>
        /// <param name="currNodeName"></param>
        /// <param name="nextNodeName"></param>
        /// <param name="procId"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        private async Task<List<TBL_QC_DEAL_NODE>> CreateNextDealNodeByProcess(ExamineDto dto, DateTime date, string currNodeName, string nextNodeName, long procId,string kind)
        {
            // 1.判断该节点是否是退回节点
            TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>().Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id).OrderByDescending(p => p.CID).FirstAsync();
            // 不存在，按流程获取下一个节点
            if (rNode == null)
            {
                return await CreateDealNodeByProcessId(dto.Id, dto.UserName, date, nextNodeName, procId,kind);
            }

            dto.IsReturnNode = true;
            dto.ReturnNodeId = rNode.CID;

            return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
        }

        /// <summary>
        /// 创建纠正和预防处理节点
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="date"></param>
        /// <param name="currNodeName"></param>
        /// <param name="tgtNodeName"></param>
        /// <param name="nextNodeName"></param>
        /// <returns></returns>
        private async Task<List<TBL_QC_DEAL_NODE>> CreateCorrectDealNode(ExamineDto dto,string respBelong,string userName, DateTime date, string currNodeName, string tgtNodeName,string nextNodeName)
        {
            string shiftNo = Common.GetShiftNo(date);
            string roleNoInNight = "";
			if (shiftNo == "B")
			{
				// 取夜班角色
				roleNoInNight = Common.GetRoleNoInNightByRespBelong(respBelong);
			}
			// 1.判断该节点是否是退回节点
			TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>().Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id).FirstAsync();
            // 不存在，按流程获取下一个节点
            if (rNode == null)
            {
                if (shiftNo == "B" && (!string.IsNullOrEmpty(roleNoInNight)))
                {
					// 取晚班的值班人员
					return await CreateDealNode(dto.Id, userName, date, nextNodeName, roleNoInNight);
					
				}

                // 取指定节点的处理人（本方法可认为取责任原因分析节点的处理人）
                TBL_QC_DEAL_NODE node = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CNAME.Equals(tgtNodeName) && p.CIS_DEAL == 1 && p.CMAIN_ID == dto.Id).OrderByDescending(p=>p.CID).FirstAsync();
                return Common.CreateDealNode(dto.Id,node.CDEAL_MAN_ID,node.CDEAL_USER_NAME, node.CDEAL_MAN, date, nextNodeName, 1,_db);
            }
            dto.IsReturnNode = true;
            dto.ReturnNodeId = rNode.CID;
            return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateNextDealNode(ExamineDto dto, DateTime date, string currNodeName, string nextNodeName, string deptNo, int kind, string processNo)
        {
            // 1.判断该节点是否是退回节点
            TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>().Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id).FirstAsync();
            // 不存在，按流程获取下一个节点
            if (rNode == null)
            {
                return await CreateDealNode(dto.Id, dto.UserName, date, nextNodeName, deptNo, kind, processNo);
            }
            dto.IsReturnNode = true;
            dto.ReturnNodeId = rNode.CID;
            return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date,dto.UserName);
        }


        private async Task<List<TBL_QC_DEAL_NODE>> GetNodeInfoFromReturnNodeId(long returnNodeId,DateTime date,string userName)
        {
            var nodeInfo = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CID == returnNodeId).FirstAsync();

            if (nodeInfo == null)
            {
                throw new Exception("未找到退回节点");
            }

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            if (nodeInfo.CNAME == "部门经理审批")
            {
                // 如果是部门经理审批环节退回，所有部门经理都必须重新审批
                nodeList = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CNAME == "部门经理审批"
                    && p.CMAIN_ID == nodeInfo.CMAIN_ID && p.CDATETIME_CREATED == nodeInfo.CDATETIME_CREATED
                ).ToListAsync();
            }
            else
            { 
                nodeList.Add(nodeInfo);
            }

            List<TBL_QC_DEAL_NODE> newNodeList = new List<TBL_QC_DEAL_NODE>();

            foreach (var item in nodeList)
            {
                TBL_QC_DEAL_NODE newNode = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CDEAL_CONTETNT = "",
                    CDEAL_MAN = item.CDEAL_MAN,
                    CDEAL_MAN_ID = item.CDEAL_MAN_ID,
                    CDEAL_USER_NAME = item.CDEAL_USER_NAME,
                    CDEAL_RESULT = 0,
                    CIS_DEAL = 0,
                    CDEAL_TIME = date,
                    CEXAMINE_KIND = item.CEXAMINE_KIND,
                    CKIND = item.CKIND,
                    CROLE_ID = item.CROLE_ID,
                    ROLE_NAME = item.ROLE_NAME,
                    CMAIN_ID = item.CMAIN_ID,
                    CNAME = item.CNAME
                };
                newNodeList.Add(newNode);
            }
            return newNodeList;
        }

      

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

			string sql = $@"select c.cid,c.cuser_name,c.cdisplay_name,a.crole_code,a.crole_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid 
where a.crole_code='{roleCode}'";
            DataTable dt = await
               _db.Ado.GetDataTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"角色组：{roleCode}未配置人员");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };

				delegateNodeList = Common.CreateDelegateNode(node,1, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {

                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 1;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNodeByProcessId(long billId, string userName, DateTime date, string nodeName, long procId,string kind)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
			string fldName = "";
            string errMsg = "";

            string roleNoInNight = "";

            string shiftNo = Common.GetShiftNo(date);
            

            if (kind == "ZG")
            {
                fldName = "CDIRECTOR_NO";
                errMsg = "四功能小组未配置主管";
                roleNoInNight = ""; // 晚班暂时未配置生产主管 
			}
            else if (kind == "GY")
            {
                fldName = "CENGINEER_GY_NO";
                errMsg = "四功能小组未配置工艺工程师";
				roleNoInNight = "GY-WB"; // 晚班工艺师
			}
            else if (kind == "PZ")
            {
                fldName = "CENGINEER_PZ_NO";
                errMsg = "四功能小组未配置品质工程师";
				roleNoInNight = "PZ-WB"; // 晚班品质工程师
			}
            else if (kind == "SUPPLIER")
            {
                fldName = "SUPPLIER_NO";
                errMsg = "四功能小组未配置供应商";
                roleNoInNight = "PZ-WB"; 
            }
            else if (kind == "ENGINEERING")
            {
                fldName = "ENGINEERING_NO";
                errMsg = "四功能小组未配置工程";
                roleNoInNight = "PZ-WB"; 
            }
            else if (kind == "OTHER")
            {
                fldName = "OTHER_NO";
                errMsg = "四功能小组未配置其他";
                roleNoInNight = "PZ-WB"; 
            }
            else
            {
                fldName = "CENGINEER_WH_NO";
                errMsg = "四功能小组未配置维护工程师";
            }

            

            string sql = "";

            if (!string.IsNullOrEmpty(roleNoInNight) && shiftNo == "B")
            {
				sql = $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid 
where a.crole_code='{roleNoInNight}'";
			}
            else
            {
                sql = $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_BD_FUNC_FOUR_CONF a join tbl_sys_user c on a.{fldName}=c.cuser_name 
where a.cid={procId}";

			}
            DataTable dt = await
               _db.Ado.GetDataTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception(errMsg);
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };
				delegateNodeList = Common.CreateDelegateNode(node,1, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {
                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 1;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName,DateTime date,string nodeName,int roleLevel,string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();


			DataTable dt = await
               _db.Ado.UseStoredProcedure().GetDataTableAsync($"exec SP_GET_UPPER_LEADER '{userName}',{roleLevel},'{roleCode}'");

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"当前用户所属的部门，未配置主管");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };

				delegateNodeList = Common.CreateDelegateNode(node, 1,_db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {

                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 1;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        
        private async Task<TBL_QC_DEAL_NODE> CreateReturnNode(long billId,string currUserName, DateTime date, string lastNodeName)
        {
           //取上一个节点的信息
            TBL_QC_DEAL_NODE lastNode = await _db.Queryable<TBL_QC_DEAL_NODE>()
                .Where(p=>p.CMAIN_ID == billId && p.CNAME.Equals(lastNodeName) && p.CIS_DEAL == 1)
                .OrderByDescending(p=>p.CID).FirstAsync();

            TBL_QC_DEAL_NODE node = new TBL_QC_DEAL_NODE
            {
                CDATETIME_CREATED = date,
                CDATETIME_MODIFIED = date,
                CUSER_CREATED = currUserName,
                CUSER_MODIFIED = currUserName,
                CNAME = lastNodeName
            };

			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
			delegateNodeList = Common.CreateDelegateNode(node,1, _db);
            if (delegateNodeList.Count > 0)
            {
                node = delegateNodeList[0];
            }
            else
            {

                node.CMAIN_ID = billId;
                node.CDEAL_MAN = lastNode.CDEAL_MAN;
                node.CIS_DEAL = 0;
                node.CDEAL_MAN_ID = lastNode.CDEAL_MAN_ID;
                node.CDEAL_TIME = date;
                node.CDEAL_USER_NAME = lastNode.CDEAL_USER_NAME;
                node.CKIND = 1;
            }
           

            return node;
        }

        private async Task<TBL_QC_DEAL_NODE> CreateReturnNode(TBL_QC_DEFECTIVE_APPLY_DATA data, DateTime date, string nodeName)
        {
            TBL_QC_DEAL_NODE node = new TBL_QC_DEAL_NODE
            {
                CDATETIME_CREATED = date,
                CDATETIME_MODIFIED = date,
                CUSER_CREATED = data.CUSER_CREATED,
                CUSER_MODIFIED = data.CUSER_CREATED,
                CNAME = nodeName
            };

            TBL_SYS_USER user = await _db.Queryable<TBL_SYS_USER>().Where(p => p.CUSER_NAME.Equals(data.CUSER_CREATED))
                .Select(p=> new TBL_SYS_USER { 
                    CID = p.CID,
                    CDISPLAY_NAME = p.CDISPLAY_NAME
                }).FirstAsync();
            if (user == null)
            { 
                throw new Exception($"用户名：{data.CUSER_CREATED}不存在");
            }


			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
			delegateNodeList = Common.CreateDelegateNode(node,1, _db);
            if (delegateNodeList.Count > 0)
            {
                node = delegateNodeList[0];
            }
            else
            {
                node.CMAIN_ID = data.CID;
                node.CDEAL_MAN = user.CDISPLAY_NAME;
                node.CIS_DEAL = 0;
                node.CDEAL_MAN_ID = user.CID;
                node.CDEAL_TIME = date;
                node.CDEAL_USER_NAME = data.CUSER_CREATED;
                node.CKIND = 1;
            }

            return node;
        }

       

    }
}
