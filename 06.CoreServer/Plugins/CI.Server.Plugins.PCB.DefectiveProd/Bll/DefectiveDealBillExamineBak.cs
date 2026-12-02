using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Nest;
using Npgsql.Logging;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System.Data;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 不合格品处理单审批
    /// </summary>
    public class DefectiveDealBillExamineBak
    {

        private SqlSugarClient _db;
        private ILogger _logger;

        public DefectiveDealBillExamineBak(SqlSugarClient db)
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
                case "品质确认审批":
                    result = await ExaminePzConfirm(dto);
                    break;
                case "工艺部跟进审批":
                    result = await ExamineGyFollowUp(dto);
                    result = true;
                    break;
                case "责任部门原因分析审批":
                    result = await ExamineReasonAnaly(dto);
                    result = true;
                    break;
                case "纠正和预防措施工艺审批":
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


        public async Task<bool> ExamineBill(ExamineBillDto dto)
        {
            TBL_QC_RETURN_NODE rNode = null;

            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = "";

            TBL_QC_DEFECTIVE_APPLY_DATA model = null;

            TBL_QC_DEFECTIVE_EXAMINE examineNode = new TBL_QC_DEFECTIVE_EXAMINE
            {
                CUSER_CREATED = dto.UserName,
                CUSER_MODIFIED = dto.UserName,
                CMAIN_ID = dto.Id,
                CNODE_ID = dto.NodeId,
                CKIND = dto.Kind,
                CCONTENT = dto.DealContent,
                CDEAL_MAN = dto.RealName,
                CDEAL_RESULT = dto.DealResult
            };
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
                    CMAIN_ID = dto.Id
                };
            }
            else
            {
                // 同意
                model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
                if (model == null)
                {
                    throw new Exception("参数错误，不合格品处理单不存在！");
                }

                nodeList = await CreateNextExamineNode(dto,model);
                if (model.CCURR_STATUS == 3)
                {
                    sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CIS_FINISH=1,CFINISH_TIME=getdate(),CCURR_STATUS=3 where CID={model.CID}";
                }
            }

            try
            {
                await _db.BeginTranAsync();
                // 退回
                if (rNode != null)
                {
                    await _db.Insertable<TBL_QC_RETURN_NODE>(rNode).ExecuteCommandAsync();
                }

                await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(examineNode).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                if (nodeList.Count > 0)
                {
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                }
                else
                { 
                    // 审批完成                  
                    if(!string.IsNullOrEmpty(sql))
                    {
                        await _db.Ado.ExecuteCommandAsync(sql);
                    }
                }

                await _db.CommitTranAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批申请单异常：{ex.Message}");
            }
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateNextExamineNode(ExamineBillDto dto,TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            string deptCode = "";

            string nodeName = "";
           

            if (dto.DealResult == 1)
            {
                if (model.CQC_LEVEL == "中度" && dto.Kind == "03")
                {
                    model.CCURR_STATUS = 3;
                }
                else if (model.CQC_LEVEL == "重大" && dto.Kind == "06")
                {
                    // 重大需要总经理审批
                    model.CCURR_STATUS = 3;
                }
                else if (model.CQC_LEVEL == "轻微" &&  dto.Kind == "02" && model.CQC_CRES_BELONG != "供应商")
                {
                    // 轻微，责任不归属供应商，工艺经理确认后完成
                    model.CCURR_STATUS = 3;
                }
                else if (model.CQC_LEVEL == "轻微" && dto.Kind == "05" && model.CQC_CRES_BELONG == "供应商")
                {
                    // 轻微，责任不归属供应商，工艺经理确认后完成
                    model.CCURR_STATUS = 3;
                }
            }

            switch (dto.Kind)
            {
                case "01":// 生产
                    deptCode = "11";
                    nodeName = "工艺部经理审批";
                    break;
                case "11":// 工艺
                    if (model.CQC_CRES_BELONG == "供应商" && model.CQC_LEVEL == "轻微")
                    {
                        deptCode = "07";
                        nodeName = "采购部经理审批";
                    }
                    else
                    {
                        deptCode = "03";
                        nodeName = "品质部经理审批";
                    }
                    break;
                case "03":// 品质
                    deptCode = "1401";
                    nodeName = "计划部经理审批";
                    break;
                case "04":// 计划
                    if (model.CQC_CRES_BELONG == "供应商")
                    {
                        deptCode = "07";
                        nodeName = "采购部经理审批";
                    }
                    else
                    {
                        deptCode = "01";
                        nodeName = "总经理审批";
                    }
                    break;
                case "05":// 采购
                    if (model.CQC_LEVEL == "重大")
                    {
                        deptCode = "01";
                        nodeName = "总经理审批";                       
                    }
                    break;
                case "06"://总经理，审批完成
                    model.CCURR_STATUS = 3;
                    break;
            }

            if (model.CCURR_STATUS != 3)
            {
                // 审批未完成，继续审批
                nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, nodeName, deptCode, 1, "");
            }

            return nodeList;
        }

        private async Task<bool> ExamineApply(ExamineDto dto)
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
            model.CSUPERVISE_MAN = dto.RealName;
            model.CSUPERVISE_TIME = DateTime.Now;
            if (dto.DealResult == 1)
            {
                nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "品质确认", "UN-20");
                model.CCONFIG_RESULT = "同意";
                model.CCURR_NODE = "品质确认";
                model.CCURR_NODE_ID = nodeList[0].CID;
               
            }
            else
            {
               var node = await CreateReturnNode(model.CUSER_CREATED, DateTime.Now, "审批退回");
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
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批申请单异常：{ex.Message}");
            }
        }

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

            if (dto.DealResult == 1)
            {
                if (model.CQC_RULE == "特采" || model.CQC_RULE == "报废" || model.CQC_LEVEL == "轻微")
                {
                    // 关闭结案
                    //model.CIS_FINISH = 1;
                    model.CCURR_STATUS = 2;
                    model.CFINISH_TIME = DateTime.Now;
                    nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "生产部经理审批","",1, "02");

                    model.CCURR_NODE = "生产部经理审批";
                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
                else
                {
                    nodeList = await CreateDealNode( dto.Id, dto.UserName, DateTime.Now, "工艺部跟进", "UN-14");
                    model.CCONFIG_RESULT_PZ = "同意";
                    model.CCURR_NODE = "工艺部跟进";
                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
            }
            else
            {
                var node = await CreateReturnNode(dto.Id,dto.UserName, DateTime.Now, "品质确认");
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

                await _db.CommitTranAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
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
                throw new Exception("工艺根据单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }


            model.CGY_CSUPERVISE_MAN = dto.RealName;
            model.CGY_CSUPERVISE_TIME = DateTime.Now;

            string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";

            string roleCode = GetRespRoleCode(dto.Id);
           

            if (dto.DealResult == 1)
            {
                nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "责任部门原因分析",roleCode);
                model.CCRES_SUPERVISE_RESULT = "同意";
                sql += $" CCURR_NODE='责任部门原因分析',CCURR_NODE_ID={nodeList[0].CID}";                
            }
            else
            {
                // 退回到工艺部跟进
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "工艺部跟进");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='工艺部跟进',CCURR_NODE_ID={nodeList[0].CID}";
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

                await _db.CommitTranAsync();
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

            string deptCode = GetRespDeptCode(dto.Id,out string processNo);


            if (dto.DealResult == 1)
            {
                nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "纠正和预防措施", deptCode, 2, processNo);
                model.CCRES_SUPERVISE_RESULT = "同意";
                sql += $" CCURR_NODE='纠正和预防措施',CCURR_NODE_ID={nodeList[0].CID}";
            }
            else
            {
                // 退回到工艺部跟进
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "责任部门原因分析");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='责任部门原因分析',CCURR_NODE_ID={nodeList[0].CID}";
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

                await _db.CommitTranAsync();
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

            string deptCode = GetRespDeptCode(dto.Id, out string processNo);


            if (dto.DealResult == 1)
            {
                nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "品质部跟进验证", deptCode, 2, processNo);
                model.CCRES_SUPERVISE_RESULT = "同意";
                sql += $" CCURR_NODE='品质部跟进验证',CCURR_NODE_ID={nodeList[0].CID}";
            }
            else
            {
                // 退回到工艺部跟进
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "纠正和预防措施");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='纠正和预防措施',CCURR_NODE_ID={nodeList[0].CID}";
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


            model.CQC_FOLLOW_UP_SUPERVISE = dto.RealName;
            model.CQC_FOLLOW_UP_SUPERVISE_TIME = DateTime.Now;

            string carNo = "";

            if (model.CQC_FOLLOW_UP == "重新发出CAR")
            {
                if (string.IsNullOrEmpty(model.CQC_FOLLOW_UP_NO))
                {
                    throw new Exception("Car编号不能为空");
                }

                carNo = model.CQC_FOLLOW_UP_NO.Trim();

            }

            string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";

            string deptCode = GetRespDeptCode(dto.Id, out string processNo);


            if (dto.DealResult == 1)
            {
                // 完成
                nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "品质部跟进验证", deptCode, 2, processNo);
                model.CCRES_SUPERVISE_RESULT = "同意";

                if (model.CQC_FOLLOW_UP == "继续跟进")
                {
                    sql += $" CCURR_NODE='品质部跟进验证',CCURR_NODE_ID={nodeList[0].CID}";
                }
                else
                {
                    // 进入审批环节
                    nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "生产部经理审批", "", 1, "02");
                    sql += $",CCURR_STATUS=2,CFINISH_TIME=getdate(),CCURR_NODE='生产部经理审批',CCURR_NODE_ID={nodeList[0].CID}";
                    if (model.CQC_FOLLOW_UP == "重新发出CAR")
                    {
                        sql += $",CCAR_NO='{carNo}'";
                    }
                }
            }
            else
            {
                // 退回到
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "跟进验证");
                model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
                sql += $" CCURR_NODE='跟进验证',CCURR_NODE_ID={nodeList[0].CID}";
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

                // 更新单据的流程节点
                await _db.Ado.ExecuteCommandAsync(sql);

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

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
            string deptCode = "";
            switch (respProcess)
            {
                case "生产":
                    deptCode = "02";
                    break;
                case "工艺":
                    deptCode = "11";
                    break;
                case "设备":
                    deptCode = "06";
                    break;
                case "供应商":// 品质
                    deptCode = "03";
                    break;
                case "工程":
                    deptCode = "12";
                    break;
                case "其他":// 暂定品质
                    deptCode = "03";
                    break;
            }

            return deptCode;
        }

        private void UpdateNode(ExamineDto dto)
        {
            string sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT={dto.DealResult},CDEAL_CONTETNT='{dto.DealContent}' where cid={dto.NodeId}";

            _db.Ado.ExecuteCommand(sql);
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string deptNo,int kind,string processNo)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string kindName = kind == 1 ? "经理" : "主管";

            DataTable dt = await
               _db.Ado.GetDataTableAsync($"exec SP_GET_DEPT_LEADER '{processNo}','{deptNo}',{kind}");

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"责任部门：未配置{kindName},请先在角色配置{kindName}");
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

                node.CMAIN_ID = billId;
                node.CDEAL_MAN = dt.Rows[0]["cdisplay_name"].ToString();
                node.CDEAL_MAN_ID = long.Parse(dt.Rows[0]["cid"].ToString());
                //node.ROLE_NAME = dt.Rows[0]["cdisplay_name"].ToString();
               
                node.CDEAL_TIME = date;
                node.CIS_DEAL = 0;
                node.CKIND = 1;
                node.CDEAL_USER_NAME = dt.Rows[0]["cuser_name"].ToString();
                nodeList.Add(node);
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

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

                node.CMAIN_ID = billId;
                node.CDEAL_MAN = dt.Rows[0]["cdisplay_name"].ToString();
                node.CDEAL_MAN_ID = long.Parse(dt.Rows[0]["cid"].ToString());
                node.CDEAL_TIME = date;
                node.CIS_DEAL = 0;
                node.CDEAL_USER_NAME = dt.Rows[0]["cuser_name"].ToString();
                node.CKIND = 1;
                nodeList.Add(node);
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName,DateTime date,string nodeName,int roleLevel,string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
           

           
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

                node.CMAIN_ID = billId;
                node.CDEAL_MAN = dt.Rows[0]["cdisplay_name"].ToString();
                node.CDEAL_MAN_ID = long.Parse(dt.Rows[0]["cid"].ToString());
                node.CDEAL_TIME = date;
                node.CIS_DEAL = 0;
                node.CDEAL_USER_NAME = dt.Rows[0]["cuser_name"].ToString();
                node.CKIND = 1;
                nodeList.Add(node);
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

            node.CMAIN_ID = billId;
            node.CDEAL_MAN = lastNode.CDEAL_MAN;
            node.CIS_DEAL = 0;
            node.CDEAL_MAN_ID = lastNode.CDEAL_MAN_ID;
            node.CDEAL_TIME = date;
            node.CDEAL_USER_NAME = lastNode.CDEAL_USER_NAME;
            node.CKIND = 1;

            return node;
        }

        private async Task<TBL_QC_DEAL_NODE> CreateReturnNode(string userName, DateTime date, string nodeName)
        {
            TBL_QC_DEAL_NODE node = new TBL_QC_DEAL_NODE
            {
                CDATETIME_CREATED = date,
                CDATETIME_MODIFIED = date,
                CUSER_CREATED = userName,
                CUSER_MODIFIED = userName,
                CNAME = nodeName
            };

            TBL_SYS_USER user = await _db.Queryable<TBL_SYS_USER>().Where(p => p.CUSER_NAME.Equals(userName))
                .Select(p=> new TBL_SYS_USER { 
                    CID = p.CID,
                    CDISPLAY_NAME = p.CDISPLAY_NAME
                }).FirstAsync();
            if (user == null)
            { 
                throw new Exception($"用户名：{userName}不存在");
            }

            node.CMAIN_ID = 0;
            node.CDEAL_MAN = user.CDISPLAY_NAME;
            node.CIS_DEAL = 0;
            node.CDEAL_MAN_ID = user.CID;
            node.CDEAL_TIME = date;
            node.CDEAL_USER_NAME = userName;
            node.CKIND = 1;

            return node;
        }

    }
}
