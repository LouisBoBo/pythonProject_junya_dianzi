using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 不合格品处理单审批
    /// </summary>
    public class DefectiveDealBillReview
    {
        private SqlSugarClient _db;
        private ILogger _logger;

        public DefectiveDealBillReview(SqlSugarClient db)
        {
            _db = db;
        }

        public async Task<bool> Examine(ExamineDto dto)
        {
            bool result = true;
            switch (dto.NodeName)
            {
                case "申请审批": //IPQA工程师确认
                    result = await ExamineApply(dto);
                    break;

                case "品质确认审批": // IPQA主管审批
                    result = await ExaminePzConfirm(dto); //下一个节点 责任单位主管确认
                    break;

                case "责任单位主管确认":
                    TBL_QC_DEFECTIVE_APPLY_DATA model =
                        await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync() ??
                        throw new Exception("不合格品处理单不存在");
                    if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
                    {
                        throw new Exception("退回必须填写原因");
                    }

                    result = await ProcessEngineerVerify(dto, model); //下一个节点 工艺工程师确认    上一个节点品质确认审批
                    break;

                case "工艺工程师确认": // 下一个节点  部门经理会审
                    TBL_QC_DEFECTIVE_APPLY_DATA modelProcessEngineer =
                        await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync() ??
                        throw new Exception("不合格品处理单不存在");
                    if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
                    {
                        throw new Exception("退回必须填写原因");
                    }

                    result = await ConfirmByResponsibleUnitSupervisorAsync(dto, modelProcessEngineer); //上一个节点 责任单位主管确认
                    break;
            }

            return result;
        }

        #region 申请审批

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

            TBL_QC_DEFECTIVE_APPLY_DATA model =
                await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            model.CSUPERVISE_MAN = dto.RealName;
            model.CSUPERVISE_TIME = DateTime.Now;
            if (dto.DealResult == 1)
            {
                nodeList = Common.CreateDealNode(dto.Id, dto.NextDealEmp.cid, dto.NextDealEmp.cuser_name,
                    dto.NextDealEmp.cdisplay_name, DateTime.Now, "品质确认", 1, _db);
                model.CCONFIG_RESULT = dto.DealContent;
                model.CCURR_NODE = "品质确认";
                model.CCURR_NODE_ID = nodeList[0].CID;
            }
            else
            {
                var node = await CreateReturnNode(model, DateTime.Now, "审批退回");
                model.CCONFIG_RESULT = $"[退回]{dto.DealContent}";
                model.CCURR_NODE = "审批退回";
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
                throw new Exception($"审批申请单异常：{ex.Message}");
            }
        }

        #endregion 申请审批

        #region 品质确认审批

        /// <summary>
        ///  IPQA主管审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<bool> ExaminePzConfirm(ExamineDto dto)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            TBL_QC_DEFECTIVE_APPLY_DATA model =
                await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
            {
                throw new Exception("退回必须填写原因");
            }

            model.CCURR_STATUS = 2;
            model.CIS_FINISH = 0;

            DefectiveExamineDto res = new DefectiveExamineDto();
            string sql = "";

            if (dto.DealResult == 1)
            {
                string respDeptCode = "ZG";
                model.CCURR_NODE = "责任单位主管确认";
                nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "品质确认", model.CCURR_NODE,
                    model.CPROC_ID, respDeptCode, 2);
                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_NODE = nodeList[0].CNAME;
                model.CSUPERVISE_MAN_PZ = dto.RealName;
                model.CSUPERVISE_TIME_PZ = DateTime.Now;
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
                    p.CCURR_NODE,
                    p.CCURR_NODE_ID
                }).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                //if (model.CCURR_STATUS == 2)
                //{
                //    var nextQcDefectiveExamine = CreateExamine(dto, "02");
                //    // 新增审批信息
                //    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(nextQcDefectiveExamine).ExecuteCommandAsync();
                //}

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

        #endregion 品质确认审批

        #region 责任单位主管确认

        private async Task<bool> ProcessEngineerVerify(ExamineDto dto,
            TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            DefectiveExamineDto res = new DefectiveExamineDto();
            string sql = "";

            model.CCURR_STATUS = 2;
            if (dto.DealResult == 1)
            {
                string respDeptCode = "GY";
                model.CCURR_NODE = "工艺工程师确认";
                nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "责任单位主管确认", model.CCURR_NODE,
                    model.CPROC_ID, respDeptCode, 2);
                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_NODE = nodeList[0].CNAME ?? "工艺工程师确认";
                model.CCONFIG_RESULT_ZRZG = dto.DealContent;
                model.CCONFIG_RESULT_MAN_ZRZG = dto.RealName;
                model.CCONFIG_RESULT_TIME_ZRZG = DateTime.Now;
                model.CCONFIG_RESULT = "同意";

                //新加
                TBL_QC_DEFECTIVE_REASON_ANALY model2 = new TBL_QC_DEFECTIVE_REASON_ANALY
                {
                    CMAIN_ID = dto.Id,
                    CCONTENT = model.CCONFIG_RESULT_ZRZG,
                    CRES_CONFIRM_MAN = model.CCONFIG_RESULT_MAN_ZRZG,
                    CRES_CONFIRM_TIME = model.CCONFIG_RESULT_TIME_ZRZG
                };
                await _db.Insertable<TBL_QC_DEFECTIVE_REASON_ANALY>(model2).ExecuteCommandAsync();
            }
            else
            {
                model.CCURR_NODE = "品质确认审批";
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, model.CCURR_NODE);
                model.CCONFIG_RESULT_ZRZG = $"[退回]{dto.DealContent}";
                model.CCONFIG_RESULT_MAN_ZRZG = dto.RealName;
                model.CCONFIG_RESULT_TIME_ZRZG = DateTime.Now;
                model.CCONFIG_RESULT = "退回";

                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).UpdateColumns(p => new
                {
                    p.CCURR_STATUS,
                    p.CCONFIG_RESULT_ZRZG,
                    p.CCONFIG_RESULT_MAN_ZRZG,
                    p.CCONFIG_RESULT_TIME_ZRZG,
                    p.CCONFIG_RESULT,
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

        #endregion 责任单位主管确认

        #region 工艺工程师确认

        private async Task<bool> ConfirmByResponsibleUnitSupervisorAsync(ExamineDto dto,
            TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            DefectiveExamineDto res = new DefectiveExamineDto();

            if (dto.DealResult == 1)
            {
                // 进入审批环节
                res = await CreateExamineNodes(dto);
                nodeList = res.NodeList;

                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_NODE = "部门经理审批";
                model.CCONFIG_RESULT_GY = dto.DealContent;
                model.CCONFIG_RESULT_TIME_GY = DateTime.Now;
                model.CCONFIG_RESULT_MAN_GY = dto.RealName;

                //新加
                TBL_QC_DEFECTIVE_GY_FOLLOW_UP model2 = new TBL_QC_DEFECTIVE_GY_FOLLOW_UP
                {
                    CMAIN_ID = dto.Id,
                    CGY_REMARK = model.CCONFIG_RESULT_GY,
                    CGY_CONFIRM_MAN = model.CCONFIG_RESULT_MAN_GY,
                    CGY_CONFIRM_TIME = model.CCONFIG_RESULT_TIME_GY
                };
                await _db.Insertable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>(model2).ExecuteCommandAsync();
            }
            else
            {
                model.CCURR_NODE = "责任单位主管确认";
                // 退回到工艺部跟进
                var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, model.CCURR_NODE);
                model.CCONFIG_RESULT_GY = $"[退回]{dto.DealContent}";
                model.CCONFIG_RESULT_TIME_GY = DateTime.Now;
                model.CCONFIG_RESULT_MAN_GY = dto.RealName;

                model.CCURR_NODE_ID = node.CID;
                nodeList.Add(node);
            }

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).UpdateColumns(p => new
                {
                    p.CCURR_NODE_ID,
                    p.CCURR_NODE,
                    p.CCONFIG_RESULT_GY,
                    p.CCONFIG_RESULT_MAN_GY,
                    p.CCONFIG_RESULT_TIME_GY,
                }).ExecuteCommandAsync();

                UpdateNode(dto);

                // 新增下一个节点
                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                if (dto.DealResult == 1)
                {
                    // 新增审批信息
                    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
                }

                if (dto.IsReturnNode)
                {
                    string sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
                    await _db.Ado.ExecuteCommandAsync(sql);

                    // 如果是部门经理审批节点，更新（新增）审批节点
                    UpdateExamineNode(nodeList);
                }

                await _db.CommitTranAsync();

                // 发送消息
                TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                    .Where(p => p.CID == dto.Id).FirstAsync();
                Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"审批异常：{ex.Message}");
            }
        }

        #endregion 工艺工程师确认

        #region 部门经理会审

        /// <summary>
        /// 不合格品处理单审批——部门经理会审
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

            string returnNodeName = string.IsNullOrEmpty(dto.ToNodeName) ? "" : dto.ToNodeName;

            sql =
                $"update TBL_QC_DEFECTIVE_EXAMINE set CDATETIME_MODIFIED=getdate(), CNODE_ID={dto.NodeId},CDEAL_MAN='{dto.RealName}',";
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
                    ReturnBillExamine(dto, rNode);

                    // 新增退回节点
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nextNode).ExecuteCommandAsync();

                    sql =
                        $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='{dto.ToNodeName}',CCURR_NODE_ID={nextNode.CID} where CID={dto.Id}";

                    await _db.Ado.ExecuteCommandAsync(sql);
                }

                // 更新节点信息
                UpdateNode(dto, returnNodeName);

                string sendMan = "";

                //经理审批
                if (dto is { DealResult: 1 } &&
                    dto.NodeName == "部门经理审批")
                {
                    sendMan = await ManagerBillExamineToApproveByTechnical(dto, model);
                }

                if (dto is { DealResult: 1 } && dto.NodeName == "技术总监审批")
                {
                    sendMan = await ApproveByTechnicalBillExamineToFinish(dto, model);
                }

                if (dto is { DealResult: 1 } && dto.NodeName == "总经理审批")
                {
                    sql =
                        $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_STATUS=3,CIS_FINISH=1,CFINISH_TIME=getdate() where cid={model.CID}";
                    await _db.Ado.ExecuteCommandAsync(sql);
                }

                if (!string.IsNullOrEmpty(sendMan))
                {
                    sendMan = sendMan.TrimStart('\'').TrimEnd('\'');
                    Common.PushMessage(model, sendMan, dto.DealResult, dto.DealContent, _db);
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

        /// <summary>
        /// 由经理会审到技术总监
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<string> ManagerBillExamineToApproveByTechnical(ExamineBillDto dto, TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sendMan = "";
            var result = await _db.Queryable<TBL_QC_DEFECTIVE_EXAMINE>()
                .Where(n => n.CSTATE == "A" && n.CMAIN_ID == model.CID)
                .Select(n => new { RowCount = 1, FinishFlag = n.CDEAL_RESULT == 1 ? 1 : 0 })
                .ToListAsync();

            int rowCount = result.Count;
            int finishCount = result.Sum(n => n.FinishFlag);

            bool isFinish = finishCount >= rowCount;

            if (isFinish)
            {
                if (model.CQC_LEVEL == "重大")
                {
                    // 提交总经理审批
                    nodeList = await CreateDealNodeByRoleAsync(dto.Id, dto.UserName, DateTime.Now, "技术总监审批", "JSZJ");
                    nodeList.ForEach(item =>
                    {
                        item.CKIND = 2;
                        item.CEXAMINE_KIND = "07";
                        sendMan += $"'{item.CDEAL_MAN}',";
                    });
                    TBL_QC_DEFECTIVE_EXAMINE examineInfo = CreateExamine(dto, "07");
                    examineInfo.CNODE_ID = nodeList[0].CID;

                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(examineInfo).ExecuteCommandAsync();

                    string sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='技术总监审批',CCURR_NODE_ID={nodeList[0].CID} where cid={model.CID}";
                    await _db.Ado.ExecuteCommandAsync(sql);
                }
                else
                {
                    string sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_STATUS=3,CIS_FINISH=1,CFINISH_TIME=getdate() where cid={model.CID}";
                    await _db.Ado.ExecuteCommandAsync(sql);
                }
            }

            return sendMan.TrimEnd(',');
        }

        private async Task<string> ApproveByTechnicalBillExamineToFinish(ExamineBillDto dto, TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

            string sendMan = "";

            // 按料号判断是否汽车板：汽车板进入总经理审批，非汽车板则流程结束
            // 不合格品单料号字段为 CLOT（对应前端料号/批号，选项值为产品型号 CITEM_NO）
            var isCarBoard = await _db.Queryable<VM_ITEM_BOARD_TYPE>().AnyAsync(e => e.CUSTOMER_PART_NUMBER == model.CLOT && e.BOARD_TYPE == "汽车板");

            if (isCarBoard)
            {
                // 汽车板：提交总经理审批
                nodeList = await CreateDealNodeByRoleAsync(dto.Id, dto.UserName, DateTime.Now, "总经理审批", "ZJL");
                nodeList.ForEach(item =>
                {
                    item.CKIND = 2;
                    item.CEXAMINE_KIND = "06";
                    sendMan += $"'{item.CDEAL_MAN}',";
                });
                TBL_QC_DEFECTIVE_EXAMINE examineInfo = CreateExamine(dto, "06");
                examineInfo.CNODE_ID = nodeList[0].CID;

                await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(examineInfo).ExecuteCommandAsync();

                string sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='总经理审批',CCURR_NODE_ID={nodeList[0].CID} where cid={model.CID}";
                await _db.Ado.ExecuteCommandAsync(sql);
            }
            else
            {
                // 非汽车板：流程结束
                string sql = $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_STATUS=3,CIS_FINISH=1,CFINISH_TIME=getdate() where cid={model.CID}";
                await _db.Ado.ExecuteCommandAsync(sql);
            }

            return sendMan.TrimEnd(',');
        }

        #endregion 部门经理会审

        /// <summary>
        /// 创建审批节点
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private async Task<DefectiveExamineDto> CreateExamineNodes(ExamineDto dto)
        {
            TBL_QC_DEFECTIVE_APPLY_DATA model =
                await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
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
                var tmpList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "部门经理审批", deptCodeList[i], 1, "",
                    nodeNameList[i].Replace("审批", ""));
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

        private TBL_QC_DEFECTIVE_EXAMINE CreateExamine(ExamineDto dto, string kind)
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

        /// <summary>
        /// 审批节点退回
        /// </summary>
        /// <param name="dto"></param>
        private void ReturnBillExamine(ExamineBillDto dto, TBL_QC_RETURN_NODE rNode)
        {
            string sql = $"update TBL_QC_DEFECTIVE_EXAMINE set CSTATE='D' where CMAIN_ID={dto.Id}";

            _db.Ado.ExecuteCommand(sql);

            // 更新接的处理状态
            sql =
                $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_RESULT=2,CDEAL_CONTETNT='{dto.RealName}退回到{dto.ToNodeName}' where CMAIN_ID={dto.Id} and CIS_DEAL=0 and CNAME='{dto.NodeName}'";
            _db.Ado.ExecuteCommand(sql);
        }

        private void UpdateNode(ExamineDto dto, string returnNodeName = "")
        {
            string sql =
                $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT={dto.DealResult},CDEAL_CONTETNT='{dto.DealContent}',CRETURN_TO_NODE_NAME='{returnNodeName}' where cid={dto.NodeId}";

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
        private async Task<List<TBL_QC_DEAL_NODE>> CreateNextDealNodeByProcess(ExamineDto dto, DateTime date,
            string currNodeName, string nextNodeName, long procId, string kind, int cKind = 1)
        {
            // 1.判断该节点是否是退回节点
            TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>()
                .Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id)
                .OrderByDescending(p => p.CID).FirstAsync();
            // 不存在，按流程获取下一个节点
            if (rNode == null)
            {
                return await CreateDealNodeByProcessId(dto.Id, dto.UserName, date, nextNodeName, procId, kind, cKind);
            }

            dto.IsReturnNode = true;
            dto.ReturnNodeId = rNode.CID;

            return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
        }

        private async Task<List<TBL_QC_DEAL_NODE>> GetNodeInfoFromReturnNodeId(long returnNodeId, DateTime date,
            string userName)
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
                                                                              && p.CMAIN_ID == nodeInfo.CMAIN_ID &&
                                                                              p.CDATETIME_CREATED ==
                                                                              nodeInfo.CDATETIME_CREATED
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

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNodeByProcessId(long billId, string userName,
            DateTime date, string nodeName, long procId, string kind, int cKind = 1)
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
                sql =
                    $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid
where a.crole_code='{roleNoInNight}'";
            }
            else
            {
                sql =
                    $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_BD_FUNC_FOUR_CONF a join tbl_sys_user c on a.{fldName}=c.cuser_name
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
                delegateNodeList = Common.CreateDelegateNode(node, 1, _db);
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
                    node.CKIND = cKind;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        #region 创建新节点

        /// <summary>
        /// 根据角色创建节点
        /// </summary>
        /// <param name="billId"></param>
        /// <param name="userName"></param>
        /// <param name="date"></param>
        /// <param name="nodeName"></param>
        /// <param name="roleCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNodeByRoleAsync(long billId, string userName,
            DateTime date,
            string nodeName, string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

            string sql =
                $@"select c.cid,c.cuser_name,c.cdisplay_name,a.crole_code,a.crole_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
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

                delegateNodeList = Common.CreateDelegateNode(node, 1, _db);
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

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date,
            string nodeName, string deptNo, int kind, string processNo)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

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

                delegateNodeList = Common.CreateDelegateNode(node, 1, _db);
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
                    node.CKIND = 1;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date,
            string nodeName, string deptNo, int kind, string processNo, string roleName)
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

                delegateNodeList = Common.CreateDelegateNode(node, 1, _db);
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
                    node.CKIND = 1;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        #endregion 创建新节点

        #region 返回节点产生

        private async Task<TBL_QC_DEAL_NODE> CreateReturnNode(long billId, string currUserName, DateTime date,
            string lastNodeName)
        {
            //取上一个节点的信息
            TBL_QC_DEAL_NODE lastNode = await _db.Queryable<TBL_QC_DEAL_NODE>()
                .Where(p => p.CMAIN_ID == billId && p.CNAME.Equals(lastNodeName) && p.CIS_DEAL == 1)
                .OrderByDescending(p => p.CID).FirstAsync();

            TBL_QC_DEAL_NODE node = new TBL_QC_DEAL_NODE
            {
                CDATETIME_CREATED = date,
                CDATETIME_MODIFIED = date,
                CUSER_CREATED = currUserName,
                CUSER_MODIFIED = currUserName,
                CNAME = lastNodeName
            };

            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
            delegateNodeList = Common.CreateDelegateNode(node, 1, _db);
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
                node.CKIND = lastNode.CKIND;
            }

            return node;
        }

        private async Task<TBL_QC_DEAL_NODE> CreateReturnNode(TBL_QC_DEFECTIVE_APPLY_DATA data, DateTime date,
            string nodeName)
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
                .Select(p => new TBL_SYS_USER
                {
                    CID = p.CID,
                    CDISPLAY_NAME = p.CDISPLAY_NAME
                }).FirstAsync();
            if (user == null)
            {
                throw new Exception($"用户名：{data.CUSER_CREATED}不存在");
            }

            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
            delegateNodeList = Common.CreateDelegateNode(node, 1, _db);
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

        #endregion 返回节点产生

        #region 暂时用不到

        // /// <summary>
        // /// 创建纠正和预防处理节点
        // /// </summary>
        // /// <param name="dto"></param>
        // /// <param name="date"></param>
        // /// <param name="currNodeName"></param>
        // /// <param name="tgtNodeName"></param>
        // /// <param name="nextNodeName"></param>
        // /// <returns></returns>
        // private async Task<List<TBL_QC_DEAL_NODE>> CreateCorrectDealNode(ExamineDto dto, string respBelong,
        //     string userName, DateTime date, string currNodeName, string tgtNodeName, string nextNodeName)
        // {
        //     string shiftNo = Common.GetShiftNo(date);
        //     string roleNoInNight = "";
        //     if (shiftNo == "B")
        //     {
        //         // 取夜班角色
        //         roleNoInNight = Common.GetRoleNoInNightByRespBelong(respBelong);
        //     }
        //
        //     // 1.判断该节点是否是退回节点
        //     TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>()
        //         .Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id)
        //         .FirstAsync();
        //     // 不存在，按流程获取下一个节点
        //     if (rNode == null)
        //     {
        //         if (shiftNo == "B" && (!string.IsNullOrEmpty(roleNoInNight)))
        //         {
        //             // 取晚班的值班人员
        //             return await CreateDealNodeByRoleAsync(dto.Id, userName, date, nextNodeName, roleNoInNight);
        //         }
        //
        //         // 取指定节点的处理人（本方法可认为取责任原因分析节点的处理人）
        //         TBL_QC_DEAL_NODE node = await _db.Queryable<TBL_QC_DEAL_NODE>()
        //             .Where(p => p.CNAME.Equals(tgtNodeName) && p.CIS_DEAL == 1 && p.CMAIN_ID == dto.Id)
        //             .OrderByDescending(p => p.CID).FirstAsync();
        //         return Common.CreateDealNode(dto.Id, node.CDEAL_MAN_ID, node.CDEAL_USER_NAME, node.CDEAL_MAN, date,
        //             nextNodeName, 1, _db);
        //     }
        //
        //     dto.IsReturnNode = true;
        //     dto.ReturnNodeId = rNode.CID;
        //     return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
        // }

        // private async Task<string> CommitIPQAFllowup(ExamineDto dto, TBL_QC_DEFECTIVE_APPLY_DATA info)
        // {
        //     List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
        //
        //     string deptCode = Common.GetRespDeptCode(info.CQC_CRES_BELONG);
        //
        //     // 提交，品质确认工程师继续跟进
        //     nodeList = await CreateCorrectDealNode(dto, info.CQC_CRES_BELONG, dto.UserName, DateTime.Now, dto.NodeName,
        //         "品质确认", "品质部跟进验证");
        //
        //     string sql =
        //         $"update TBL_QC_DEFECTIVE_APPLY_DATA set CCURR_NODE='{nodeList[0].CNAME}',CCURR_NODE_ID={nodeList[0].CID} where cid={dto.Id}";
        //
        //     // 更新单据的流程节点
        //     await _db.Ado.ExecuteCommandAsync(sql);
        //
        //     UpdateNode(dto);
        //
        //     // 新增下一个节点
        //     await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
        //     await _db.CommitTranAsync();
        //
        //     return nodeList[0].CDEAL_MAN;
        // }

        // private async Task<bool> ExamineGyFollowUp(ExamineDto dto)
        // {
        //     List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
        //
        //     TBL_QC_DEFECTIVE_GY_FOLLOW_UP model = await _db.Queryable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>()
        //         .Where(p => p.CMAIN_ID == dto.Id)
        //         .OrderByDescending(p => p.CID)
        //         .FirstAsync();
        //
        //     if (model == null)
        //     {
        //         throw new Exception("工艺跟进单不存在");
        //     }
        //
        //     if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
        //     {
        //         throw new Exception("退回必须填写原因");
        //     }
        //
        //     model.CGY_CSUPERVISE_MAN = dto.RealName;
        //     model.CGY_CSUPERVISE_TIME = DateTime.Now;
        //     model.CDATETIME_MODIFIED = DateTime.Now;
        //
        //     string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";
        //
        //     DefectiveExamineDto res = new DefectiveExamineDto();
        //
        //     bool handleIsFinished = false;
        //
        //     TBL_QC_DEFECTIVE_APPLY_DATA applyData =
        //         await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id).FirstAsync();
        //
        //     if (applyData == null)
        //     {
        //         throw new Exception("操作错误，申请单不存在");
        //     }
        //
        //     if (dto.DealResult == 1)
        //     {
        //         //nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "责任部门原因分析",roleCode);
        //
        //         // 判断严重程度
        //
        //         if (applyData.CQC_LEVEL == "轻微")
        //         {
        //             // 进入审批环节 、创建审批节点
        //             res = await CreateExamineNodes(dto);
        //             nodeList = res.NodeList;
        //             applyData.CCURR_NODE = "部门经理审批";
        //             // 申请单处理已完成
        //             handleIsFinished = true;
        //             sql +=
        //                 $" CCURR_NODE='部门经理审批',CCURR_NODE_ID={nodeList[0].CID},CCURR_STATUS=2,CFINISH_TIME=getdate()";
        //         }
        //         else
        //         {
        //             // 责任部经理指派工程师
        //
        //             //string respDeptCode = Common.GetRespDeptCode(applyData.CQC_CRES_BELONG);
        //             // nodeList = await CreateDealNode(dto.Id, model.CUSER_CREATED, model.CDATETIME_CREATED, "责任部经理指派", 1, respDeptCode, applyData.CQC_CRES_BELONG);
        //
        //             // nodeList.ForEach(p => p.CKIND = 2);
        //
        //             // 根据责任工序，取相应的品质工程师，不需要责任部经理指派
        //
        //             string kind = "PZ";
        //             if (applyData.CQC_CRES_BELONG == "生产")
        //             {
        //                 kind = "ZG"; // 责任是生产，
        //             }
        //             else if (applyData.CQC_CRES_BELONG == "工艺")
        //             {
        //                 kind = "GY";
        //             }
        //             else
        //             {
        //                 kind = "PZ"; // 暂时默认是品质工程师
        //             }
        //
        //             applyData.CCURR_NODE = "责任部门原因分析";
        //             nodeList = await CreateNextDealNodeByProcess(dto, DateTime.Now, "工艺部跟进", "责任部门原因分析",
        //                 applyData.CPROC_ID, kind);
        //             sql += $" CCURR_NODE='责任部门原因分析',CCURR_NODE_ID={nodeList[0].CID},CCURR_STATUS=1";
        //         }
        //
        //         model.CCRES_SUPERVISE_RESULT = dto.DealContent;
        //     }
        //     else
        //     {
        //         // 退回到工艺部跟进
        //         var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "工艺部跟进");
        //         model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
        //         sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
        //         nodeList.Add(node);
        //     }
        //
        //     sql += $" where cid={dto.Id}";
        //
        //     try
        //     {
        //         await _db.BeginTranAsync();
        //         await _db.Updateable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>(model).UpdateColumns(p => new
        //         {
        //             p.CGY_CSUPERVISE_MAN,
        //             p.CGY_CSUPERVISE_TIME,
        //             p.CCRES_SUPERVISE_RESULT
        //         }).ExecuteCommandAsync();
        //
        //         // 更新单据的流程节点
        //         await _db.Ado.ExecuteCommandAsync(sql);
        //
        //         UpdateNode(dto);
        //
        //         // 新增下一个节点
        //         await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
        //
        //         if (handleIsFinished)
        //         {
        //             // 新增审批信息
        //             await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
        //         }
        //
        //         if (dto.IsReturnNode)
        //         {
        //             sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
        //             await _db.Ado.ExecuteCommandAsync(sql);
        //
        //             // 如果是部门经理审批节点，更新（新增）审批节点
        //             UpdateExamineNode(nodeList);
        //         }
        //
        //         await _db.CommitTranAsync();
        //
        //         // 发送消息
        //         Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         await _db.RollbackTranAsync();
        //         throw new Exception($"审批申请单异常：{ex.Message}");
        //     }
        // }
        //
        // private async Task<bool> ExamineReasonAnaly(ExamineDto dto)
        // {
        //     List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
        //
        //     TBL_QC_DEFECTIVE_REASON_ANALY model = await _db.Queryable<TBL_QC_DEFECTIVE_REASON_ANALY>()
        //         .Where(p => p.CMAIN_ID == dto.Id)
        //         .OrderByDescending(p => p.CID)
        //         .FirstAsync();
        //
        //     if (model == null)
        //     {
        //         throw new Exception("责任部分原因分析单不存在");
        //     }
        //
        //     if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
        //     {
        //         throw new Exception("退回必须填写原因");
        //     }
        //
        //     model.CCRES_SUPERVISE = dto.RealName;
        //     model.CCRES_SUPERVISE_TIME = DateTime.Now;
        //
        //     string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";
        //
        //     TBL_QC_DEFECTIVE_APPLY_DATA info = _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id)
        //         .First();
        //     if (model == null)
        //     {
        //         throw new Exception("不合格品处理单不存在");
        //     }
        //
        //     string deptCode = Common.GetRespDeptCode(info.CQC_CRES_BELONG);
        //
        //     if (dto.DealResult == 1)
        //     {
        //         //nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "纠正和预防措施", deptCode, 2, processNo);
        //         //nodeList = await CreateNextDealNode(dto, DateTime.Now, "责任部门原因分析", "纠正和预防措施", deptCode, 2, processNo);
        //         // 取责任原因分析节点的处理人，继续处理纠正和预防措施
        //         nodeList = await CreateCorrectDealNode(dto, info.CQC_CRES_BELONG, dto.UserName, DateTime.Now,
        //             "责任部门原因分析", "责任部门原因分析", "纠正和预防措施");
        //         model.CCRES_SUPERVISE_RESULT = dto.DealContent;
        //         sql += $" CCURR_NODE='{nodeList[0].CNAME}',CCURR_NODE_ID={nodeList[0].CID}";
        //     }
        //     else
        //     {
        //         // 退回到责任部门原因分析
        //         var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "责任部门原因分析");
        //         model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
        //         sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
        //         nodeList.Add(node);
        //     }
        //
        //     sql += $" where cid={dto.Id}";
        //
        //     try
        //     {
        //         await _db.BeginTranAsync();
        //         await _db.Updateable<TBL_QC_DEFECTIVE_REASON_ANALY>(model).UpdateColumns(p => new
        //         {
        //             p.CCRES_SUPERVISE,
        //             p.CCRES_SUPERVISE_TIME,
        //             p.CCRES_SUPERVISE_RESULT
        //         }).ExecuteCommandAsync();
        //
        //         // 更新单据的流程节点
        //         await _db.Ado.ExecuteCommandAsync(sql);
        //
        //         UpdateNode(dto);
        //
        //         // 新增下一个节点
        //         await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
        //
        //         if (dto.IsReturnNode)
        //         {
        //             sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
        //             await _db.Ado.ExecuteCommandAsync(sql);
        //
        //             // 如果是部门经理审批节点，更新（新增）审批节点
        //             UpdateExamineNode(nodeList);
        //         }
        //
        //         await _db.CommitTranAsync();
        //
        //         // 发送消息
        //         TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
        //             .Where(p => p.CID == dto.Id).FirstAsync();
        //         Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
        //
        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         await _db.RollbackTranAsync();
        //         throw new Exception($"审批申请单异常：{ex.Message}");
        //     }
        // }
        //
        // /// <summary>
        // /// 预防措施审批
        // /// </summary>
        // /// <param name="dto"></param>
        // /// <returns></returns>
        // /// <exception cref="Exception"></exception>
        // private async Task<bool> ExaminePrecaution(ExamineDto dto)
        // {
        //     List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
        //
        //     TBL_QC_DEFECTIVE_PRECAUTION model = await _db.Queryable<TBL_QC_DEFECTIVE_PRECAUTION>()
        //         .Where(p => p.CMAIN_ID == dto.Id)
        //         .OrderByDescending(p => p.CID)
        //         .FirstAsync();
        //
        //     if (model == null)
        //     {
        //         throw new Exception("纠正和预防措施单不存在");
        //     }
        //
        //     if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
        //     {
        //         throw new Exception("退回必须填写原因");
        //     }
        //
        //     model.CACTION_CRES_MANAGE = dto.RealName;
        //     model.CACTION_CRES_MANAGE_TIME = DateTime.Now;
        //
        //     string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set";
        //
        //     TBL_QC_DEFECTIVE_APPLY_DATA info = _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == dto.Id)
        //         .First();
        //     if (model == null)
        //     {
        //         throw new Exception("不合格品处理单不存在");
        //     }
        //
        //     int currStatus = 1;
        //
        //     string deptCode = Common.GetRespDeptCode(info.CQC_CRES_BELONG);
        //     DefectiveExamineDto res = new DefectiveExamineDto();
        //
        //     if (dto.DealResult == 1)
        //     {
        //         // 进入审批环节
        //         res = await CreateExamineNodes(dto);
        //         nodeList = res.NodeList;
        //         //nodeList = await CreateDealNode(dto.Id, dto.UserName, DateTime.Now, "生产部经理审批", "", 1, "02");
        //         sql += $" CCURR_STATUS=2,CFINISH_TIME=getdate(),CCURR_NODE='部门经理审批',CCURR_NODE_ID={nodeList[0].CID}";
        //
        //         currStatus = 2;
        //     }
        //     else
        //     {
        //         // 退回到工艺部跟进
        //         var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "纠正和预防措施");
        //         model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
        //         sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
        //         nodeList.Add(node);
        //     }
        //
        //     sql += $" where cid={dto.Id}";
        //
        //     try
        //     {
        //         await _db.BeginTranAsync();
        //         await _db.Updateable<TBL_QC_DEFECTIVE_PRECAUTION>(model).UpdateColumns(p => new
        //         {
        //             p.CACTION_CRES_MANAGE,
        //             p.CACTION_CRES_MANAGE_TIME,
        //             p.CCRES_SUPERVISE_RESULT
        //         }).ExecuteCommandAsync();
        //
        //         // 更新单据的流程节点
        //         await _db.Ado.ExecuteCommandAsync(sql);
        //
        //         UpdateNode(dto);
        //
        //         // 新增下一个节点
        //         await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
        //
        //         if (currStatus == 2)
        //         {
        //             // 新增审批信息
        //             await _db.Insertable<TBL_QC_DEFECTIVE_EXAMINE>(res.ExamineList).ExecuteCommandAsync();
        //         }
        //
        //         //if (dto.IsReturnNode)
        //         //            {
        //         //                sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CID={dto.ReturnNodeId}";
        //         //                await _db.Ado.ExecuteCommandAsync(sql);
        //
        //         //                // 如果是部门经理审批节点，更新（新增）审批节点
        //         //                UpdateExamineNode(nodeList);
        //         //            }
        //
        //         await _db.CommitTranAsync();
        //
        //         // 发送消息
        //         TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
        //             .Where(p => p.CID == dto.Id).FirstAsync();
        //         Common.PushMessage(applyData, nodeList[0].CDEAL_MAN, dto.DealResult, dto.DealContent, _db);
        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         await _db.RollbackTranAsync();
        //         throw new Exception($"审批异常：{ex.Message}");
        //     }
        // }
        //
        // /// <summary>
        // /// 跟进验证审批
        // /// </summary>
        // /// <param name="dto"></param>
        // /// <returns></returns>
        // /// <exception cref="Exception"></exception>
        // private async Task<bool> ExamineVerify(ExamineDto dto)
        // {
        //     List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
        //
        //     TBL_QC_DEFECTIVE_PZ_FOLLOW_UP model = await _db.Queryable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>()
        //         .Where(p => p.CMAIN_ID == dto.Id)
        //         .OrderByDescending(p => p.CID)
        //         .FirstAsync();
        //
        //     if (model == null)
        //     {
        //         throw new Exception("跟进验证单不存在");
        //     }
        //
        //     if (dto.DealResult == 2 && string.IsNullOrEmpty(dto.DealContent))
        //     {
        //         throw new Exception("退回必须填写原因");
        //     }
        //
        //     int currStatus = 1;
        //
        //     model.CQC_FOLLOW_UP_SUPERVISE = dto.RealName;
        //     model.CQC_FOLLOW_UP_SUPERVISE_TIME = DateTime.Now;
        //
        //     string sql = "update TBL_QC_DEFECTIVE_APPLY_DATA set ";
        //
        //     // string deptCode = GetRespDeptCode(dto.Id, out string processNo);
        //
        //     DefectiveExamineDto res = new DefectiveExamineDto();
        //
        //     //bool isContinue = false;
        //
        //     model.CCRES_SUPERVISE_RESULT = dto.DealContent;
        //
        //     if (dto.DealResult == 1)
        //     {
        //         // 完成
        //         sql += $" CCURR_STATUS=3,CIS_FINISH=1,CFINISH_TIME=getdate()";
        //     }
        //     else
        //     {
        //         // 退回到
        //         var node = await CreateReturnNode(dto.Id, dto.UserName, DateTime.Now, "品质部跟进验证");
        //         model.CCRES_SUPERVISE_RESULT = $"[退回]{dto.DealContent}";
        //         sql += $" CCURR_NODE='{node.CNAME}',CCURR_NODE_ID={node.CID}";
        //         nodeList.Add(node);
        //     }
        //
        //     sql += $" where cid={dto.Id}";
        //
        //     try
        //     {
        //         await _db.BeginTranAsync();
        //         await _db.Updateable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>(model).UpdateColumns(p => new
        //         {
        //             p.CQC_FOLLOW_UP_SUPERVISE,
        //             p.CQC_FOLLOW_UP_SUPERVISE_TIME,
        //             p.CCRES_SUPERVISE_RESULT
        //         }).ExecuteCommandAsync();
        //
        //         UpdateNode(dto);
        //
        //         // 新增下一个节点
        //         if (nodeList.Count > 0)
        //         {
        //             await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
        //         }
        //
        //         // 更新单据的流程节点
        //         await _db.Ado.ExecuteCommandAsync(sql);
        //
        //         // 如果是退回节点，修改处理标志
        //         sql = $"update TBL_QC_RETURN_NODE set CIS_DEAL=1 where CMAIN_ID={dto.Id} and CTO_NODE_NAME='品质部跟进验证' ";
        //         await _db.Ado.ExecuteCommandAsync(sql);
        //
        //         await _db.CommitTranAsync();
        //
        //         // 发送消息
        //
        //         if (nodeList.Count > 0)
        //         {
        //             TBL_QC_DEFECTIVE_APPLY_DATA applyData = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
        //                 .Where(p => p.CID == dto.Id).FirstAsync();
        //             Common.PushMessage(applyData, nodeList, dto.DealResult, dto.DealContent, _db);
        //         }
        //
        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         await _db.RollbackTranAsync();
        //         throw new Exception($"审批异常：{ex.Message}");
        //     }
        // }

        #endregion 暂时用不到
    }
}