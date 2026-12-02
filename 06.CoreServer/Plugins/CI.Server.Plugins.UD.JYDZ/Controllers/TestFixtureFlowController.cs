using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Domain.Enums;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Plugins.UD.JYDZ.DTO.TestFixture;
using CI.Server.Plugins.UD.JYDZ.Models;
using CI.Server.Plugins.UD.JYDZ.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Net;
using System.Text;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试架申请流程接口
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class TestFixtureFlowController : BaseRepository<TBL_TEST_FIXTURE_APPLY>
    {
        private readonly IStorageService _storageService;

        public TestFixtureFlowController(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IStorageService storageService)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            _storageService = storageService;
        }

        /// <summary>
        /// 根据字典父编码读取表单下拉选项，返回值使用字典编码、显示文本使用字典名称。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetDictionaryOptions(string parentCode)
        {
            var result = new FunctionResult();
            try
            {
                var allowed = new[] { "TestFixtureApplyType", "TestFixtureType", "JYDZProvide", "FixtureCostPayer" };
                if (!allowed.Contains(parentCode))
                {
                    result.Success = false;
                    result.Content = "无效的数据字典编码。";
                    return result;
                }

                result.Datas = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                    .Where(x => x.CSTATE == "A" && x.CPARENT == parentCode)
                    .OrderBy(x => x.CSEQ)
                    .Select(x => new { value = x.CDIC_CODE, label = x.CDIC_NAME, sequence = x.CSEQ })
                    .ToListAsync();
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 按流程前缀、日期和原子递增序号生成唯一申请单号。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GenerateTestFixtureNo(long? flowId = null)
        {
            var result = new FunctionResult();
            try
            {
                var prefix = "CSJWF";
                if (flowId.HasValue)
                {
                    prefix = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                        .Where(x => x.CID == flowId.Value && x.CSTATE == "A")
                        .Select(x => x.CFLOW_PREFIX)
                        .FirstAsync() ?? prefix;
                }

                var date = DateTime.Now.ToString("yyyyMMdd");
                var sequence = await DBProvider.MainDB.Ado.SqlQuerySingleAsync<long>(
                    @"DECLARE @value bigint;
                      BEGIN TRANSACTION;
                      SELECT @value = CLAST_SEQUENCE + 1
                      FROM TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE WITH (UPDLOCK, HOLDLOCK)
                      WHERE CNO_PREFIX = @prefix AND CNO_DATE = @date;
                      IF @@ROWCOUNT = 0
                      BEGIN
                          SET @value = 1;
                          INSERT INTO TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE
                          (CID, CNO_PREFIX, CNO_DATE, CLAST_SEQUENCE, CSTATE, CDATETIME_CREATED, CDATETIME_MODIFIED)
                          VALUES (@cid, @prefix, @date, 1, 'A', GETDATE(), GETDATE());
                      END
                      ELSE
                      BEGIN
                          UPDATE TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE
                          SET CLAST_SEQUENCE = @value, CDATETIME_MODIFIED = GETDATE()
                          WHERE CNO_PREFIX = @prefix AND CNO_DATE = @date;
                      END
                      COMMIT TRANSACTION;
                      SELECT @value;",
                    new SugarParameter("@prefix", prefix),
                    new SugarParameter("@date", date),
                    new SugarParameter("@cid", YitIdHelper.NextId()));

                result.Success = true;
                result.Datas = $"{prefix}-{date}-{sequence:0000}";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 查询申请单详情及附件、审批审计记录。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetTestFixtureById(long id)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var apply = await db.Queryable<TBL_TEST_FIXTURE_APPLY>()
                    .Where(x => x.CID == id && x.CSTATE == "A")
                    .FirstAsync();
                if (apply == null)
                {
                    result.Success = false;
                    result.Content = "申请单不存在。";
                    return result;
                }

                // 当前节点名称用于前端控制按钮与字段可编辑性
                var currentNodeName = apply.CCURRENT_NODE_ID.HasValue
                    ? await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                        .Where(x => x.CID == apply.CCURRENT_NODE_ID.Value)
                        .Select(x => x.CNODE_NAME)
                        .FirstAsync()
                    : string.Empty;

                var attachments = await db.Queryable<TBL_TEST_FIXTURE_APPLY_ATTACHMENT>()
                    .Where(x => x.CAPPLY_ID == id && x.CSTATE == "A")
                    .OrderBy(x => x.CDATETIME_CREATED)
                    .ToListAsync();
                var audits = await db.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                    .Where(x => x.CAPPLY_ID == id && x.CSTATE == "A")
                    .OrderBy(x => x.CACTION_TIME)
                    .ToListAsync();

                result.Datas = new
                {
                    apply,
                    currentNodeName,
                    attachments = attachments.Select(x => new
                    {
                        x.CID,
                        x.CAPPLY_ID,
                        x.CATTACHMENT_TYPE,
                        x.CFILE_PATH,
                        x.CFILENAME,
                        x.CFILE_SIZE,
                        x.CFILE_EXTENSION,
                        x.CUPLOAD_ACCOUNT,
                        x.CUPLOAD_NAME,
                        x.CUPLOAD_TIME,
                        x.CUPLOAD_NODE
                    }),
                    audits
                };
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 保存并提交申请，事务内写入表单和附件、记录提交审计并创建首个审批节点任务。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SubmitTestFixture(TestFixtureApplicationRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var apply = dto.CID.GetValueOrDefault() == 0
                    ? new TBL_TEST_FIXTURE_APPLY()
                    : await db.Queryable<TBL_TEST_FIXTURE_APPLY>().FirstAsync(x => x.CID == dto.CID.Value);
                if (apply == null)
                    throw new Exception("申请单不存在。");

                if (string.IsNullOrWhiteSpace(dto.applicationType))
                    throw new Exception("申请类型不能为空。");
                if (dto.applicationType == "ADD" && (!dto.existFixtureCount.HasValue || dto.existFixtureCount <= 0))
                    throw new Exception("加开申请必须填写现有测试架套数。");

                var flowId = dto.flowId ?? apply.CFLOW_ID;
                if (flowId == 0)
                    flowId = await db.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                        .Where(x => x.CSTATE == "A" && x.CFLOW_PREFIX== "CSJWF")
                        .Select(x => x.CID)
                        .FirstAsync();
                if (flowId == 0)
                    throw new Exception("未配置可用的测试架申请流程。");

                MapForm(apply, dto, flowId);
                apply.CID = apply.CID == 0 ? YitIdHelper.NextId() : apply.CID;
                apply.CAPPLY_NO = string.IsNullOrWhiteSpace(dto.applyNo)
                    ? await CreateApplyNo(flowId)
                    : dto.applyNo;
                apply.CAPPLICANT_ACCOUNT = GetCurrentAccount();
                apply.CAPPLICANT_NAME = await GetCurrentUserName();
                apply.CAPPLY_STATUS = "审批中";
                // 发起/重新发起时清除上一次的流程结束时间，入库数量从0开始累计
                apply.CFINISH_DATE = null;
                apply.CSTOCK_IN_QTY = 0;
                apply.CUSER_MODIFIED = GetCurrentAccount();
                apply.CDATETIME_MODIFIED = DateTime.Now;
                if (apply.CDATETIME_CREATED == default)
                {
                    apply.CDATETIME_CREATED = DateTime.Now;
                    apply.CUSER_CREATED = GetCurrentAccount();
                }

                await db.Ado.BeginTranAsync();
                if (dto.CID.GetValueOrDefault() == 0)
                    await db.Insertable(apply).ExecuteCommandAsync();
                else
                    await db.Updateable(apply).ExecuteCommandAsync();

                await SaveAttachments(db, apply.CID, dto);
                await AddAudit(db, apply, null, "提交", "提交申请");
                var nextNode = await MoveToNextNode(db, apply, null);
                await db.Updateable(apply).ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();

                // 提交成功后通知下一个节点的审批人（无后续节点则流程已结束，无需通知）
                if (nextNode != null)
                    await PushTodoMessage(db, apply, apply.CCURRENT_APPROVER_ACCOUNTS);

                result.Success = true;
                result.Content = "提交成功！";
                result.Datas = apply;
            }
            catch (Exception ex)
            {
                await TryRollback();
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 处理当前节点审批通过请求。
        /// </summary>
        [HttpPost]
        public Task<FunctionResult> ApproveTestFixture(TestFixtureApproveRequestDto dto)
        {
            return ProcessApproval(dto, false);
        }

        /// <summary>
        /// 处理当前节点驳回请求；驳回必须填写审核备注并将申请退回申请人填单状态。
        /// </summary>
        [HttpPost]
        public Task<FunctionResult> RejectTestFixture(TestFixtureApproveRequestDto dto)
        {
            return ProcessApproval(dto, true);
        }

        /// <summary>
        /// 查询申请单审批审计记录；已审批记录显示实际操作人，未处理记录显示分配人员快照。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetApproveLogs(long id)
        {
            var result = new FunctionResult();
            try
            {
                // 审计表字段类型推断在 Select 投影中会生成非法 SQL，这里取出实体后在内存中组装展示字段
                var audits = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                    .Where(x => x.CAPPLY_ID == id && x.CSTATE == "A")
                    .OrderBy(x => x.CACTION_TIME)
                    .ToListAsync();

                // 历史数据里 CACTOR_NAME 可能存过 "undefined" 这类占位串，这里统一回退到分配人员或操作账号
                string ResolveUser(string? actorName, string? assignedNames, string? actorAccount)
                {
                    if (!string.IsNullOrWhiteSpace(actorName) && actorName != "undefined") return actorName;
                    if (!string.IsNullOrWhiteSpace(assignedNames) && assignedNames != "undefined") return assignedNames;
                    return string.IsNullOrWhiteSpace(actorAccount) || actorAccount == "undefined" ? string.Empty : actorAccount;
                }

                result.Datas = audits.Select(x => new
                {
                    handled = !string.IsNullOrEmpty(x.CACTOR_ACCOUNT) && x.CACTOR_ACCOUNT != "undefined",
                    nodeName = x.CNODE_NAME,
                    approveUser = ResolveUser(x.CACTOR_NAME, x.CASSIGNED_NAMES, x.CACTOR_ACCOUNT),
                    approveTime = x.CACTION_TIME,
                    action = x.CACTION_TYPE,
                    remark = x.CAUDIT_COMMENT
                }).ToList();
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 将附件保存至 MinIO；提供申请单ID时，同时写入申请附件元数据。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UploadAttach([FromForm] IFormFile formFile, [FromForm] long? applyId = null, [FromForm] string? attachmentType = null)
        {
            var result = new FunctionResult();
            try
            {
                if (formFile == null || formFile.Length == 0)
                    throw new Exception("请选择要上传的文件。");

                var path = await _storageService.SaveFileAndRename(formFile, $"test-fixture-flow", StorageTypeEnum.MinIO);
                
                var minioEndpoint = Configuration.GetSection("Minio:Endpoint").Value?.Trim();
                var isSecureText = Configuration.GetSection("Minio:IsSecure").Value;
                var isSecure = string.Equals(isSecureText, "true", StringComparison.OrdinalIgnoreCase);
                var protocol = isSecure ? "https" : "http";
                var fullPath = string.IsNullOrWhiteSpace(minioEndpoint) ? path.CFILE_PATH : $"{protocol}://{minioEndpoint}/{path.CFILE_PATH}";

                var type = string.IsNullOrWhiteSpace(attachmentType) ? "申请附件" : attachmentType;
                // 上传节点：测试报告对应“上传测试报告”，其余（发起申请附件）对应“申请提交”
                var uploadNode = type == "测试报告" ? "上传测试报告" : "申请提交";
                var uploadAccount = GetCurrentAccount();
                var uploadName = await GetCurrentUserName();
                var uploadTime = DateTime.Now;
                // 文件大小按 KB 记录（向上取整），至少 1KB
                var fileSizeKb = (long)Math.Ceiling(formFile.Length / 1024d);
                if (fileSizeKb < 1) fileSizeKb = 1;
                var fileExtension = Path.GetExtension(formFile.FileName);

                var attachmentId = YitIdHelper.NextId();
                if (applyId.HasValue && applyId.Value > 0)
                {
                    await DBProvider.MainDB.Insertable(new TBL_TEST_FIXTURE_APPLY_ATTACHMENT
                    {
                        CID = attachmentId,
                        CAPPLY_ID = applyId.Value,
                        CATTACHMENT_TYPE = type,
                        CFILE_PATH = fullPath,
                        CFILENAME = formFile.FileName,
                        CFILE_SIZE = fileSizeKb,
                        CFILE_EXTENSION = fileExtension,
                        CUPLOAD_ACCOUNT = uploadAccount,
                        CUPLOAD_NAME = uploadName,
                        CUPLOAD_TIME = uploadTime,
                        CUPLOAD_NODE = uploadNode,
                        CSTATE = "A",
                        CUSER_CREATED = uploadAccount,
                        CDATETIME_CREATED = uploadTime,
                        CUSER_MODIFIED = uploadAccount,
                        CDATETIME_MODIFIED = uploadTime
                    }).ExecuteCommandAsync();
                }

                result.Success = true;
                result.Datas = new
                {
                    CID = applyId.GetValueOrDefault() > 0 ? attachmentId : 0,
                    CFILE_PATH = fullPath,
                    filePath = fullPath,
                    fileName = formFile.FileName,
                    CATTACHMENT_TYPE = type,
                    CFILE_SIZE = fileSizeKb,
                    CFILE_EXTENSION = fileExtension,
                    CUPLOAD_ACCOUNT = uploadAccount,
                    CUPLOAD_NAME = uploadName,
                    CUPLOAD_TIME = uploadTime,
                    CUPLOAD_NODE = uploadNode,
                    saved = applyId.GetValueOrDefault() > 0
                };
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 逻辑删除申请附件元数据，不物理删除 MinIO 文件。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteAttach(TestFixtureIdRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var count = await DBProvider.MainDB.Updateable<TBL_TEST_FIXTURE_APPLY_ATTACHMENT>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_APPLY_ATTACHMENT
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = GetCurrentAccount(),
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .ExecuteCommandAsync();
                result.Success = count > 0;
                result.Content = count > 0 ? "删除成功！" : "附件不存在。";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 在事务内完成审批人任务、审计记录和流程节点状态变更。
        /// 并行节点需所有待办人通过；串行节点任一人通过后即流转。
        /// </summary>
        private async Task<FunctionResult> ProcessApproval(TestFixtureApproveRequestDto dto, bool rejected)
        {
            var result = new FunctionResult();
            try
            {
                if (rejected && string.IsNullOrWhiteSpace(dto.approveRemark))
                    throw new Exception("驳回时审核备注不能为空。");

                var db = DBProvider.MainDB;
                var apply = await db.Queryable<TBL_TEST_FIXTURE_APPLY>()
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .FirstAsync();
                if (apply == null)
                    throw new Exception("申请单不存在。");

                var node = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(x => x.CID == apply.CCURRENT_NODE_ID && x.CSTATE == "A")
                    .FirstAsync();
                if (node == null)
                    throw new Exception("当前审批节点不存在。");

                // 审批通过时才校验节点必填项，驳回不检查页面必填信息
                if (!rejected && node.CNODE_SEQ == 30
                    && string.IsNullOrWhiteSpace(apply.CFIXTURE_TYPE)
                    && string.IsNullOrWhiteSpace(dto.fixtureType))
                    throw new Exception("请先选择测试架类型，再提交审批。");
                // 计划部审核通过时，订单信息必须维护完整并落库；驳回时不强制
                if (!rejected && node.CNODE_SEQ == 20)
                {
                    if (!dto.orderArea.HasValue) throw new Exception("请填写订单面积。");
                    if (string.IsNullOrWhiteSpace(dto.fixtureCostPayer)) throw new Exception("请选择治具费用支付方。");
                    if (!dto.deliveryDate.HasValue) throw new Exception("请选择交期。");
                }

                var tasks = await db.Queryable<TBL_TEST_FIXTURE_APPLY_TASK>()
                    .Where(x => x.CAPPLY_ID == apply.CID && x.CNODE_ID == node.CID && x.CTASK_STATUS == "待审批")
                    .ToListAsync();
                var currentAccount = GetCurrentAccount();
                // 当前账号在本节点的待办任务；历史数据可能存在同人重复任务，一次性全部处理
                var myTasks = tasks.Where(x => x.CAPPROVER_ACCOUNT == currentAccount).ToList();
                if (myTasks.Count == 0 && tasks.Count > 0)
                    myTasks.Add(tasks[0]);
                if (myTasks.Count == 0)
                    throw new Exception("当前用户不在审批人范围内。");

                await db.Ado.BeginTranAsync();
                // 以本次审批动作时间作为任务处理时间；若本次审批使流程结束，同一时间写入主表流程结束时间
                var approveTime = DateTime.Now;
                foreach (var t in myTasks)
                {
                    t.CTASK_STATUS = rejected ? "已驳回" : "已通过";
                    t.CAPPROVED_TIME = approveTime;
                    t.CAUDIT_COMMENT = dto.approveRemark;
                    t.CUSER_MODIFIED = currentAccount;
                    t.CDATETIME_MODIFIED = DateTime.Now;
                }
                await db.Updateable(myTasks).ExecuteCommandAsync();

                // 生产部审核选择/确认的测试架类型需在流转前落库，供后续节点跳过生产部判断及后续节点展示使用
                if (!rejected && node.CNODE_SEQ == 30 && !string.IsNullOrWhiteSpace(dto.fixtureType))
                    apply.CFIXTURE_TYPE = dto.fixtureType;

                // 记录流程流转后所到达的节点，用于审批结束后给下一个节点审批人推送待办消息
                TBL_TEST_FIXTURE_FLOW_NODE? nextNode = null;
                // 审批结束后需要通知的处理人账号：驳回退回到申请人节点，通过则通知下一节点审批人
                string? notifyAccounts = null;
                if (rejected)
                {
                    // 驳回统一退回申请人重新提交：作废当前节点其余待办任务，清空节点信息，状态置为已驳回
                    await db.Updateable<TBL_TEST_FIXTURE_APPLY_TASK>()
                        .SetColumns(x => new TBL_TEST_FIXTURE_APPLY_TASK
                        {
                            CTASK_STATUS = "已取消",
                            CUSER_MODIFIED = GetCurrentAccount(),
                            CDATETIME_MODIFIED = DateTime.Now
                        })
                        .Where(x => x.CAPPLY_ID == apply.CID && x.CTASK_STATUS == "待审批")
                        .ExecuteCommandAsync();

                    apply.CAPPLY_STATUS = "已驳回";
                    apply.CCURRENT_NODE_ID = null;
                    apply.CCURRENT_NODE_SEQ = null;
                    apply.CCURRENT_APPROVER_ACCOUNTS = null;
                    apply.CCURRENT_APPROVER_NAMES = null;
                    // 驳回后流程回到申请人提交节点
                    notifyAccounts = apply.CAPPLICANT_ACCOUNT;
                }
                else
                {
                    // 并行节点需全部审批人通过；串行节点任一人通过即流转
                    var completed = node.CNODE_TYPE == "并行"
                        ? !tasks.Any(x => x.CTASK_STATUS == "待审批")
                        : true;
                    if (completed)
                        nextNode = await MoveToNextNode(db, apply, node, approveTime);
                    else
                        // 并行节点尚有未审批人：主表当前审核人更新为剩余待审批人员
                        await UpdateCurrentApprovers(db, apply, node.CID);
                    // 只有真正流转到下一节点时才通知（并行节点剩余审批人已在节点进入时通知过）
                    if (nextNode != null)
                        notifyAccounts = apply.CCURRENT_APPROVER_ACCOUNTS;
                }

                apply.CUSER_MODIFIED = GetCurrentAccount();
                apply.CDATETIME_MODIFIED = DateTime.Now;
                // 计划部审核维护的订单信息随审批落库
                if (node.CNODE_SEQ == 20)
                {
                    if (dto.orderArea.HasValue) apply.CORDER_AREA = dto.orderArea.Value;
                    if (!string.IsNullOrWhiteSpace(dto.fixtureCostPayer)) apply.CFIXTURE_COST_PAYER = dto.fixtureCostPayer;
                    if (dto.deliveryDate.HasValue) apply.CDELIVERY_DATE = dto.deliveryDate.Value;
                }
                await db.Updateable(apply).ExecuteCommandAsync();

                await AddAudit(db, apply, node, rejected ? "驳回" : "通过", dto.approveRemark);
                await db.Ado.CommitTranAsync();

                // 流程流转到下一处理人后推送待办消息（并行节点尚有其他审批人时不重复推送）
                if (!string.IsNullOrWhiteSpace(notifyAccounts))
                    await PushTodoMessage(db, apply, notifyAccounts, rejected);

                result.Success = true;
                result.Content = rejected ? "驳回成功！" : "审批成功！";
            }
            catch (Exception ex)
            {
                await TryRollback();
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 按当前节点待审人账号推送待审批消息；账号先匹配用户表得到用户ID，再匹配消息用户表，未匹配到消息用户时不推送。
        /// 驳回时推送标题改为驳回提示。推送失败不影响流程流转结果。
        /// </summary>
        private async Task PushTodoMessage(ISqlSugarClient db, TBL_TEST_FIXTURE_APPLY apply, string? approverAccounts, bool rejected = false)
        {
            try
            {
                var accounts = (approverAccounts ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim().ToLower())
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();
                if (accounts.Count == 0) return;

                // 审批人账号 -> 用户ID（任务里的账号统一存小写，SQL 侧对用户表账号转小写后比较）
                var userIds = await db.Queryable<TBL_SYS_USER>()
                    .Where(x => x.CUSER_NAME != null && accounts.Contains(x.CUSER_NAME.ToLower()) && x.CSTATE == "A")
                    .Select(x => x.CID)
                    .ToListAsync();
                if (userIds.Count == 0) return;

                // 用户ID -> 消息推送用户
                var msgUsers = await db.Queryable<TBL_MSG_USER>()
                    .Where(x => x.CUSER_ID.HasValue && userIds.Contains(x.CUSER_ID.Value) && x.CSTATE == "A")
                    .ToListAsync();
                if (msgUsers.Count == 0) return;

                // 测试架类型存的是字典编码，推送内容展示字典名称
                var fixtureTypeName = string.IsNullOrWhiteSpace(apply.CFIXTURE_TYPE)
                    ? string.Empty
                    : await db.Queryable<TBL_SYS_DICTIONARY>()
                        .Where(x => x.CPARENT == "TestFixtureType" && x.CDIC_CODE == apply.CFIXTURE_TYPE)
                        .Select(x => x.CDIC_NAME)
                        .FirstAsync() ?? apply.CFIXTURE_TYPE;

                var title = rejected
                    ? "您发起的测试架申请流程已被驳回，请及时处理"
                    : "您有一张测试架申请流程待审批，请及时处理";
                var content = string.Join(Environment.NewLine, new[]
                {
                    $"申请单号：{apply.CAPPLY_NO}",
                    $"申请时间：{apply.CDATETIME_CREATED:yyyy-MM-dd HH:mm:ss}",
                    $"申请人：{apply.CAPPLICANT_NAME}",
                    $"生产型号：{apply.CPRODUCTION_MODEL}",
                    $"测试架类型：{fixtureTypeName}"
                });

                MsgHelper.PushMsg(title, msgUsers, content);
            }
            catch
            {
                // 消息推送失败不影响主流程
            }
        }

        /// <summary>
        /// 根据节点顺序进入下一节点；已填写测试架类型时跳过生产部审核节点，无后续节点则结束流程并记录流程结束时间。
        /// 返回进入的下一节点，流程结束时返回 null。
        /// </summary>
        private async Task<TBL_TEST_FIXTURE_FLOW_NODE?> MoveToNextNode(ISqlSugarClient db, TBL_TEST_FIXTURE_APPLY apply, TBL_TEST_FIXTURE_FLOW_NODE? current, DateTime? finishTime = null)
        {
            var nodes = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                .Where(x => x.CFLOW_ID == apply.CFLOW_ID && x.CSTATE == "A")
                .OrderBy(x => x.CNODE_SEQ)
                .ToListAsync();
            var next = nodes.FirstOrDefault(x => x.CNODE_SEQ > (current?.CNODE_SEQ ?? 0));
            while (next != null && next.CNODE_SEQ == 30 && !string.IsNullOrWhiteSpace(apply.CFIXTURE_TYPE))
                next = nodes.FirstOrDefault(x => x.CNODE_SEQ > next.CNODE_SEQ);
            // 技术总监审核（50）之后，只有测试架类型为“二+四线测试架”时才需要总经理审核（60），否则流程直接结束
            if (next != null && current?.CNODE_SEQ == 50 && next.CNODE_SEQ == 60
                && !await IsTwoPlusFourLineFixture(db, apply.CFIXTURE_TYPE))
                next = null;

            await db.Updateable<TBL_TEST_FIXTURE_APPLY_TASK>()
                .SetColumns(x => new TBL_TEST_FIXTURE_APPLY_TASK { CTASK_STATUS = "已取消", CUSER_MODIFIED = GetCurrentAccount(), CDATETIME_MODIFIED = DateTime.Now })
                .Where(x => x.CAPPLY_ID == apply.CID && x.CTASK_STATUS == "待审批")
                .ExecuteCommandAsync();

            if (next == null)
            {
                apply.CAPPLY_STATUS = "已完成";
                // 最后一个审批人通过的时间即流程结束时间
                apply.CFINISH_DATE = finishTime ?? DateTime.Now;
                apply.CCURRENT_NODE_ID = null;
                apply.CCURRENT_NODE_SEQ = null;
                apply.CCURRENT_APPROVER_ACCOUNTS = null;
                apply.CCURRENT_APPROVER_NAMES = null;
                return null;
            }

            apply.CAPPLY_STATUS = "审批中";
            apply.CCURRENT_NODE_ID = next.CID;
            apply.CCURRENT_NODE_SEQ = next.CNODE_SEQ;
            await CreateTasks(db, apply, next);
            return next;
        }

        private async Task<bool> IsTwoPlusFourLineFixture(ISqlSugarClient db, string? fixtureType)
        {
            if (string.IsNullOrWhiteSpace(fixtureType))
                return false;
            if (fixtureType.Contains("二+四线测试架"))
                return true;

            return await db.Queryable<TBL_SYS_DICTIONARY>()
                .Where(x => x.CSTATE == "A"
                    && x.CPARENT == "TestFixtureType"
                    && x.CDIC_CODE == fixtureType
                    && x.CDIC_NAME == "二+四线测试架")
                .AnyAsync();
        }

        /// <summary>
        /// 读取节点角色及角色人员配置并生成审批任务快照，避免后续维护角色人员影响已发起流程。
        /// </summary>
        private async Task CreateTasks(ISqlSugarClient db, TBL_TEST_FIXTURE_APPLY apply, TBL_TEST_FIXTURE_FLOW_NODE node)
        {
            var roles = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE_ROLE, TBL_TEST_FIXTURE_FLOW_ROLE>((a, b) => new object[] { JoinType.Left, a.CROLE_ID == b.CID })
                .Where((a, b) => a.CNODE_ID == node.CID && a.CSTATE == "A" && b.CSTATE == "A")
                .Select((a, b) => new { roleId = b.CID, roleName = b.CROLE_NAME })
                .ToListAsync();
            var roleIds = roles.Select(x => x.roleId).ToList();
            var users = roleIds.Count == 0 ? new List<dynamic>() : (await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE_USER>()
                .Where(x => x.CSTATE == "A" && x.CROLE_ID.HasValue && roleIds.Contains(x.CROLE_ID.Value))
                .Select(x => new { x.CROLE_ID, x.CUSER_NAME, x.CDISPLAY_NAME })
                .ToListAsync()).Cast<dynamic>().ToList();

            var tasks = new List<TBL_TEST_FIXTURE_APPLY_TASK>();
            // 同一审批人可能因同一角色重复关联节点、或同时属于多个角色而不止一次出现，按账号去重，确保每人每节点只生成一条任务
            var seenAccounts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var role in roles)
            {
                foreach (var user in users.Where(x => x.CROLE_ID == role.roleId))
                {
                    var account = user.CUSER_NAME?.Trim().ToLower();
                    if (string.IsNullOrEmpty(account) || !seenAccounts.Add(account))
                        continue;
                    tasks.Add(new TBL_TEST_FIXTURE_APPLY_TASK
                    {
                        CID = YitIdHelper.NextId(), CAPPLY_ID = apply.CID, CNODE_ID = node.CID,
                        CROLE_ID = role.roleId, CROLE_NAME = role.roleName,
                        CAPPROVER_ACCOUNT = account, CAPPROVER_NAME = user.CDISPLAY_NAME,
                        CTASK_STATUS = "待审批", CSTATE = "A", CUSER_CREATED = GetCurrentAccount(),
                        CDATETIME_CREATED = DateTime.Now, CUSER_MODIFIED = GetCurrentAccount(), CDATETIME_MODIFIED = DateTime.Now
                    });
                }
            }
            if (tasks.Count == 0)
                throw new Exception($"节点[{node.CNODE_NAME}]未配置审批角色人员。");
            await db.Insertable(tasks).ExecuteCommandAsync();
            await UpdateCurrentApprovers(db, apply, node.CID);
        }

        /// <summary>
        /// 根据当前节点未完成的任务快照更新主表当前审核人账号和姓名。
        /// </summary>
        private async Task UpdateCurrentApprovers(ISqlSugarClient db, TBL_TEST_FIXTURE_APPLY apply, long nodeId)
        {
            var users = await db.Queryable<TBL_TEST_FIXTURE_APPLY_TASK>()
                .Where(x => x.CAPPLY_ID == apply.CID && x.CNODE_ID == nodeId && x.CTASK_STATUS == "待审批")
                .Select(x => new { x.CAPPROVER_ACCOUNT, x.CAPPROVER_NAME })
                .ToListAsync();
            apply.CCURRENT_APPROVER_ACCOUNTS = string.Join(",", users.Select(x => x.CAPPROVER_ACCOUNT).Distinct());
            apply.CCURRENT_APPROVER_NAMES = string.Join(",", users.Select(x => x.CAPPROVER_NAME).Distinct());
        }

        /// <summary>
        /// 追加审批审计快照，保留当时角色和已分配人员信息，历史不依赖实时角色人员关联查询。
        /// </summary>
        private async Task AddAudit(ISqlSugarClient db, TBL_TEST_FIXTURE_APPLY apply, TBL_TEST_FIXTURE_FLOW_NODE? node, string action, string? comment)
        {
            var users = node == null ? new List<TBL_TEST_FIXTURE_APPLY_TASK>() : await db.Queryable<TBL_TEST_FIXTURE_APPLY_TASK>()
                .Where(x => x.CAPPLY_ID == apply.CID && x.CNODE_ID == node.CID)
                .ToListAsync();
            await db.Insertable(new TBL_TEST_FIXTURE_APPLY_AUDIT
            {
                CID = YitIdHelper.NextId(), CAPPLY_ID = apply.CID, CNODE_ID = node?.CID,
                CNODE_NAME = node?.CNODE_NAME ?? "申请提交", CNODE_SEQ = node?.CNODE_SEQ,
                CACTION_TYPE = action, CASSIGNED_ACCOUNTS = string.Join(",", users.Select(x => x.CAPPROVER_ACCOUNT).Distinct()),
                CASSIGNED_NAMES = string.Join(",", users.Select(x => x.CAPPROVER_NAME).Distinct()),
                CACTOR_ACCOUNT = GetCurrentAccount(),
                CACTOR_NAME = await GetCurrentUserName(), 
                CAUDIT_COMMENT = comment, 
                CACTION_TIME = DateTime.Now,
                CSTATE = "A", 
                CUSER_CREATED = GetCurrentAccount(), 
                CDATETIME_CREATED = DateTime.Now,
                CUSER_MODIFIED = GetCurrentAccount(), 
                CDATETIME_MODIFIED = DateTime.Now
            }).ExecuteCommandAsync();
        }

        /// <summary>
        /// 将表单中新上传且尚未落库的附件登记到附件表；已登记附件按 ID 跳过，避免重复插入。
        /// </summary>
        private async Task SaveAttachments(ISqlSugarClient db, long applyId, TestFixtureApplicationRequestDto dto)
        {
            var currentAccount = GetCurrentAccount();
            var currentName = await GetCurrentUserName();
            var now = DateTime.Now;
            var attachments = (dto.attachList ?? new List<TestFixtureAttachmentRequestDto>())
                .Where(x => !string.IsNullOrWhiteSpace(x.fileUrl) && x.CID.GetValueOrDefault() == 0)
                .Select(x =>
                {
                    var type = string.IsNullOrWhiteSpace(x.attachmentType) ? "申请附件" : x.attachmentType;
                    var extension = string.IsNullOrWhiteSpace(x.fileExtension)
                        ? Path.GetExtension(x.fileName ?? string.Empty)
                        : x.fileExtension;
                    return new TBL_TEST_FIXTURE_APPLY_ATTACHMENT
                    {
                        CID = YitIdHelper.NextId(),
                        CAPPLY_ID = applyId,
                        CATTACHMENT_TYPE = type,
                        CFILE_PATH = x.fileUrl,
                        CFILENAME = x.fileName ?? string.Empty,
                        CFILE_SIZE = x.fileSize,
                        CFILE_EXTENSION = extension,
                        // 上传时段信息由上传接口返回、随表单回传；缺失时回退到当前操作人、当前时间并默认申请提交节点
                        CUPLOAD_ACCOUNT = string.IsNullOrWhiteSpace(x.uploadAccount) ? currentAccount : x.uploadAccount,
                        CUPLOAD_NAME = string.IsNullOrWhiteSpace(x.uploadName) ? currentName : x.uploadName,
                        CUPLOAD_TIME = x.uploadTime ?? now,
                        CUPLOAD_NODE = string.IsNullOrWhiteSpace(x.uploadNode) ? "申请提交" : x.uploadNode,
                        CSTATE = "A",
                        CUSER_CREATED = currentAccount, CUSER_MODIFIED = currentAccount,
                        CDATETIME_CREATED = now, CDATETIME_MODIFIED = now
                    };
                }).ToList();
            if (attachments.Count > 0)
                await db.Insertable(attachments).ExecuteCommandAsync();
        }

        /// <summary>
        /// 将前端表单字段映射到申请主表字段；新开申请清除现有测试架套数字段。
        /// </summary>
        private void MapForm(TBL_TEST_FIXTURE_APPLY apply, TestFixtureApplicationRequestDto dto, long flowId)
        {
            apply.CFLOW_ID = flowId;
            apply.CPRODUCTION_MODEL = dto.prodNo;
            apply.CCUSTOMER_CODE = dto.customerCode;
            apply.CBOARD_THICKNESS = dto.boardThickness;
            apply.CTEST_POINTS = dto.testPoints;
            apply.CUNIT_COUNT = dto.unitCount;
            apply.CAPPLICATION_TYPE = dto.applicationType;
            apply.CEXISTING_FIXTURE_COUNT = dto.applicationType == "ADD" ? dto.existFixtureCount : null;
            apply.CFIXTURE_TYPE = dto.fixtureType;
            apply.CJYDZ_PROVIDE = dto.provideItems;
            apply.CORDER_AREA = dto.orderArea;
            apply.CFIXTURE_COST_PAYER = dto.fixtureCostPayer;
            apply.CDELIVERY_DATE = dto.deliveryDate;
        }

        /// <summary>
        /// 在工单序号表中按前缀和日期原子递增，形成申请单号。
        /// </summary>
        private async Task<string> CreateApplyNo(long flowId)
        {
            var prefix = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                .Where(x => x.CID == flowId).Select(x => x.CFLOW_PREFIX).FirstAsync() ?? "CSJWF";
            var date = DateTime.Now.ToString("yyyyMMdd");
            var sequence = await DBProvider.MainDB.Ado.SqlQuerySingleAsync<long>(
                @"DECLARE @value bigint;
                  BEGIN TRANSACTION;
                  SELECT @value = CLAST_SEQUENCE + 1
                  FROM TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE WITH (UPDLOCK, HOLDLOCK)
                  WHERE CNO_PREFIX = @prefix AND CNO_DATE = @date;
                  IF @@ROWCOUNT = 0
                  BEGIN
                      SET @value = 1;
                      INSERT INTO TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE
                      (CID, CNO_PREFIX, CNO_DATE, CLAST_SEQUENCE, CSTATE, CDATETIME_CREATED, CDATETIME_MODIFIED)
                      VALUES (@cid, @prefix, @date, 1, 'A', GETDATE(), GETDATE());
                  END
                  ELSE
                  BEGIN
                      UPDATE TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE
                      SET CLAST_SEQUENCE = @value, CDATETIME_MODIFIED = GETDATE()
                      WHERE CNO_PREFIX = @prefix AND CNO_DATE = @date;
                  END
                  COMMIT TRANSACTION;
                  SELECT @value;",
                new SugarParameter("@prefix", prefix), new SugarParameter("@date", date),
                new SugarParameter("@cid", YitIdHelper.NextId()));
            return $"{prefix}-{date}-{sequence:0000}";
        }

        /// <summary>
        /// 获取当前登录账号并统一转为小写；未取到有效账号时使用默认账号 00000001。
        /// </summary>
        private string GetCurrentAccount()
        {
            var account = CurrentUserName?.Trim().ToLower();
            return string.IsNullOrEmpty(account) || account== "unknown" || account == "undefined"? "00000001" : account;
        }

        /// <summary>
        /// 获取当前登录用户在用户表中的 CID，供审计记录关联用户主键。
        /// </summary>
        private async Task<string> GetCurrentUserId()
        {
            var account = GetCurrentAccount();
            var userId = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && x.CUSER_NAME.ToLower() == account && x.CSTATE == "A")
                .Select(x => x.CID)
                .FirstAsync();
            return userId == 0 ? account : userId.ToString();
        }

        /// <summary>
        /// 从当前请求身份声明读取操作人姓名，缺少姓名声明时回退到登录账号。
        /// </summary>
        private async Task<string> GetCurrentUserName()
        {
            // 登录态里没有姓名时，按账号到用户表匹配显示名
            var account = GetCurrentAccount();
            var displayName = await GetDisplayNameByAccount(account);
            return string.IsNullOrWhiteSpace(displayName) ? account : displayName;
        }

        /// <summary>
        /// 按账号在用户表中查询显示名；查询不到时返回空字符串。
        /// </summary>
        private async Task<string?> GetDisplayNameByAccount(string account)
        {
            if (string.IsNullOrEmpty(account)) return null;
            if (DisplayNameCache.TryGetValue(account, out var cached)) return cached;

            var displayName = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && x.CUSER_NAME.ToLower() == account)
                .Select(x => x.CDISPLAY_NAME)
                .FirstAsync();

            if (!string.IsNullOrWhiteSpace(displayName))
                DisplayNameCache[account] = displayName;
            return displayName;
        }

        /// <summary>
        /// 账号与显示名缓存，避免同一次请求内重复查询用户表。
        /// </summary>
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> DisplayNameCache = new();

        /// <summary>
        /// 尝试回滚当前数据库事务；回滚自身异常不覆盖原始业务异常。
        /// </summary>
        private async Task TryRollback()
        {
            try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
        }

        /// <summary>
        /// 查询当前登录人发起的测试架申请，支持单号、生产编号、状态和申请日期区间筛选并分页。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMyTestFixtureList(string? applyNo, string? prodNo, string? status,
            string? startDate, string? endDate, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var account = GetCurrentAccount();

                if (!DateTime.TryParse(startDate, out var from))
                    from = DateTime.MinValue;
                if (!DateTime.TryParse(endDate, out var to))
                    to = DateTime.MaxValue;

                RefAsync<int> totalCount = 0;
                var rows = await db.Queryable<TBL_TEST_FIXTURE_APPLY, TBL_TEST_FIXTURE_FLOW_NODE>(
                        (a, b) => new object[] { JoinType.Left, a.CCURRENT_NODE_ID == b.CID })
                    .Where((a, b) => a.CSTATE == "A" && a.CAPPLICANT_ACCOUNT == account)
                    .WhereIF(!string.IsNullOrWhiteSpace(applyNo), (a, b) => a.CAPPLY_NO.Contains(applyNo))
                    .WhereIF(!string.IsNullOrWhiteSpace(prodNo), (a, b) => a.CPRODUCTION_MODEL != null && a.CPRODUCTION_MODEL.Contains(prodNo))
                    .WhereIF(!string.IsNullOrWhiteSpace(status), (a, b) => a.CAPPLY_STATUS == status)
                    .Where((a, b) => a.CDATETIME_CREATED >= from && a.CDATETIME_CREATED <= to)
                    .OrderByDescending((a, b) => a.CDATETIME_CREATED)
                    .Select((a, b) => new
                    {
                        a.CID,
                        a.CAPPLY_NO,
                        a.CPRODUCTION_MODEL,
                        a.CCUSTOMER_CODE,
                        a.CFIXTURE_TYPE,
                        a.CORDER_AREA,
                        a.CDELIVERY_DATE,
                        a.CAPPLICANT_NAME,
                        a.CAPPLY_STATUS,
                        a.CCURRENT_APPROVER_NAMES,
                        a.CDATETIME_CREATED,
                        CCURRENT_NODE_NAME = b.CNODE_NAME
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                var applyIds = rows.Select(x => x.CID).ToList();
                var audits = applyIds.Count == 0
                    ? new List<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                    : await db.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                        .Where(x => applyIds.Contains(x.CAPPLY_ID) && x.CSTATE == "A")
                        .OrderBy(x => x.CACTION_TIME)
                        .ToListAsync();
                var latestSubmissionByApply = audits
                    .Where(x => x.CACTION_TYPE == "提交")
                    .GroupBy(x => x.CAPPLY_ID)
                    .ToDictionary(x => x.Key, x => x.Max(a => a.CACTION_TIME));
                var hasApprovalAfterSubmission = audits
                    .Where(x => x.CACTION_TYPE == "通过"
                        && latestSubmissionByApply.ContainsKey(x.CAPPLY_ID)
                        && x.CACTION_TIME > latestSubmissionByApply[x.CAPPLY_ID])
                    .Select(x => x.CAPPLY_ID)
                    .ToHashSet();

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows.Select(row => new
                {
                    row.CID,
                    row.CAPPLY_NO,
                    row.CPRODUCTION_MODEL,
                    row.CCUSTOMER_CODE,
                    row.CFIXTURE_TYPE,
                    row.CORDER_AREA,
                    row.CDELIVERY_DATE,
                    row.CAPPLICANT_NAME,
                    row.CAPPLY_STATUS,
                    row.CCURRENT_APPROVER_NAMES,
                    row.CDATETIME_CREATED,
                    row.CCURRENT_NODE_NAME,
                    CAN_CANCEL = row.CAPPLY_STATUS == "已驳回"
                        || (row.CAPPLY_STATUS == "审批中"
                            && latestSubmissionByApply.ContainsKey(row.CID)
                            && !hasApprovalAfterSubmission.Contains(row.CID))
                }).ToList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 撤销当前登录人发起的申请；仅审批中的单据可撤销，撤销后作废待审批任务。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> CancelTestFixture(TestFixtureCancelRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var account = GetCurrentAccount();
                var apply = await db.Queryable<TBL_TEST_FIXTURE_APPLY>()
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .FirstAsync();
                if (apply == null)
                    throw new Exception("申请单不存在。");
                if (apply.CAPPLICANT_ACCOUNT != account)
                    throw new Exception("只能撤销本人发起的申请。");
                if (!new[] { "审批中", "已驳回" }.Contains(apply.CAPPLY_STATUS))
                    throw new Exception("当前状态不允许撤销。");
                if (apply.CAPPLY_STATUS == "审批中")
                {
                    var latestSubmissionTime = await db.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                        .Where(x => x.CAPPLY_ID == apply.CID && x.CSTATE == "A" && x.CACTION_TYPE == "提交")
                        .OrderByDescending(x => x.CACTION_TIME)
                        .Select(x => x.CACTION_TIME)
                        .FirstAsync();
                    var hasApprovalAfterSubmission = await db.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                        .Where(x => x.CAPPLY_ID == apply.CID
                            && x.CSTATE == "A"
                            && x.CACTION_TYPE == "通过"
                            && x.CACTION_TIME > latestSubmissionTime)
                        .AnyAsync();
                    if (hasApprovalAfterSubmission)
                        throw new Exception("当前节点已审批，不能撤销。");
                }

                // 撤销前先取当前节点，撤销后单据会清空节点信息，审计记录需保留当时的节点快照
                var currentNode = apply.CCURRENT_NODE_ID.HasValue
                    ? await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                        .Where(x => x.CID == apply.CCURRENT_NODE_ID.Value)
                        .FirstAsync()
                    : null;

                await db.Ado.BeginTranAsync();
                await db.Updateable<TBL_TEST_FIXTURE_APPLY_TASK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_APPLY_TASK
                    {
                        CTASK_STATUS = "已取消",
                        CUSER_MODIFIED = GetCurrentAccount(),
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(x => x.CAPPLY_ID == apply.CID && x.CTASK_STATUS == "待审批")
                    .ExecuteCommandAsync();

                apply.CAPPLY_STATUS = "已撤销";
                apply.CCURRENT_NODE_ID = null;
                apply.CCURRENT_NODE_SEQ = null;
                apply.CCURRENT_APPROVER_ACCOUNTS = null;
                apply.CCURRENT_APPROVER_NAMES = null;
                apply.CUSER_MODIFIED = GetCurrentAccount();
                apply.CDATETIME_MODIFIED = DateTime.Now;
                await db.Updateable(apply).ExecuteCommandAsync();

                await AddAudit(db, apply, currentNode, "撤销", dto.comment);
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = "撤销成功！";
            }
            catch (Exception ex)
            {
                await TryRollback();
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 返回申请状态可选项，供列表查询条件使用。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetStatusOptions()
        {
            var result = new FunctionResult();
            try
            {
                var statuses = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_APPLY>()
                    .Where(x => x.CSTATE == "A" && !string.IsNullOrEmpty(x.CAPPLY_STATUS))
                    .GroupBy(x => x.CAPPLY_STATUS)
                    .Select(x => x.CAPPLY_STATUS)
                    .ToListAsync();

                result.Success = true;
                result.Datas = statuses
                    .OrderBy(x => x)
                    .Select(x => new { value = x, name = x })
                    .ToList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 查询分配给当前登录人待审批的申请，按待办任务的创建时间倒序返回并分页。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMyPendingTestFixtureList(string? applyNo, string? prodNo, long? nodeId,
            string? startDate, string? endDate, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var account = GetCurrentAccount();

                if (!DateTime.TryParse(startDate, out var from))
                    from = DateTime.MinValue;
                if (!DateTime.TryParse(endDate, out var to))
                    to = DateTime.MaxValue;

                RefAsync<int> totalCount = 0;
                var rows = await db.Queryable<TBL_TEST_FIXTURE_APPLY_TASK, TBL_TEST_FIXTURE_APPLY, TBL_TEST_FIXTURE_FLOW_NODE>(
                        (t, a, n) => new object[]
                        {
                            JoinType.Inner, t.CAPPLY_ID == a.CID,
                            JoinType.Left, t.CNODE_ID == n.CID
                        })
                    .Where((t, a, n) => t.CAPPROVER_ACCOUNT == account
                        && t.CTASK_STATUS == "待审批"
                        && t.CSTATE == "A"
                        && a.CSTATE == "A"
                        && a.CAPPLY_STATUS == "审批中")
                    .WhereIF(!string.IsNullOrWhiteSpace(applyNo), (t, a, n) => a.CAPPLY_NO.Contains(applyNo))
                    .WhereIF(!string.IsNullOrWhiteSpace(prodNo), (t, a, n) => a.CPRODUCTION_MODEL != null && a.CPRODUCTION_MODEL.Contains(prodNo))
                    .WhereIF(nodeId.HasValue, (t, a, n) => t.CNODE_ID == nodeId.Value)
                    .Where((t, a, n) => a.CDATETIME_CREATED >= from && a.CDATETIME_CREATED <= to)
                    .OrderByDescending((t, a, n) => t.CDATETIME_CREATED)
                    .Select((t, a, n) => new
                    {
                        t.CID,
                        t.CAPPLY_ID,
                        t.CNODE_ID,
                        a.CAPPLY_NO,
                        a.CPRODUCTION_MODEL,
                        a.CCUSTOMER_CODE,
                        a.CFIXTURE_TYPE,
                        a.CAPPLICANT_NAME,
                        a.CAPPLY_STATUS,
                        a.CDATETIME_CREATED,
                        NODE_NAME = n.CNODE_NAME,
                        CURRENT_HANDLER = a.CCURRENT_APPROVER_NAMES,
                        TASK_CREATED_TIME = t.CDATETIME_CREATED
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 查询当前登录人已审批过的申请，取该人最后一次审批动作作为列表展示内容。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMyProcessedTestFixtureList(string? applyNo, string? prodNo, string? myAction,
            string? startDate, string? endDate, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var account = GetCurrentAccount();

                if (!DateTime.TryParse(startDate, out var from))
                    from = DateTime.MinValue;
                if (!DateTime.TryParse(endDate, out var to))
                    to = DateTime.MaxValue;

                RefAsync<int> totalCount = 0;
                var rows = await db.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT, TBL_TEST_FIXTURE_APPLY>(
                        (u, a) => new object[] { JoinType.Inner, u.CAPPLY_ID == a.CID })
                    .Where((u, a) => u.CACTOR_ACCOUNT == account
                        && u.CACTION_TYPE != "提交"
                        && u.CSTATE == "A"
                        && a.CSTATE == "A")
                    .WhereIF(!string.IsNullOrWhiteSpace(applyNo), (u, a) => a.CAPPLY_NO.Contains(applyNo))
                    .WhereIF(!string.IsNullOrWhiteSpace(prodNo), (u, a) => a.CPRODUCTION_MODEL != null && a.CPRODUCTION_MODEL.Contains(prodNo))
                    .WhereIF(!string.IsNullOrWhiteSpace(myAction), (u, a) => u.CACTION_TYPE == myAction)
                    .Where((u, a) => a.CDATETIME_CREATED >= from && a.CDATETIME_CREATED <= to)
                    .OrderByDescending((u, a) => u.CACTION_TIME)
                    .Select((u, a) => new
                    {
                        a.CID,
                        a.CAPPLY_NO,
                        a.CPRODUCTION_MODEL,
                        a.CCUSTOMER_CODE,
                        a.CFIXTURE_TYPE,
                        a.CAPPLICANT_NAME,
                        a.CAPPLY_STATUS,
                        a.CDATETIME_CREATED,
                        HANDLED_NODE = u.CNODE_NAME,
                        MY_ACTION = u.CACTION_TYPE,
                        MY_ACTION_TIME = u.CACTION_TIME,
                        MY_REMARK = u.CAUDIT_COMMENT
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 返回审批动作可选项，供已审列表查询条件使用。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetActionOptions()
        {
            var result = new FunctionResult();
            try
            {
                var actions = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_APPLY_AUDIT>()
                    .Where(x => x.CSTATE == "A" && x.CACTION_TYPE != "提交" && !string.IsNullOrEmpty(x.CACTION_TYPE))
                    .GroupBy(x => x.CACTION_TYPE)
                    .Select(x => x.CACTION_TYPE)
                    .ToListAsync();

                result.Success = true;
                result.Datas = actions
                    .OrderBy(x => x)
                    .Select(x => new { value = x, name = x })
                    .ToList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 返回流程节点可选项，供待审列表按节点筛选。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetNodeOptions(long? flowId = null)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var nodes = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(x => x.CSTATE == "A")
                    .WhereIF(flowId.HasValue, x => x.CFLOW_ID == flowId.Value)
                    .OrderBy(x => x.CNODE_SEQ)
                    .ToPageListAsync(1, 200, totalCount);

                result.Success = true;
                result.Datas = nodes.Select(x => new { value = x.CID, name = x.CNODE_NAME }).ToList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 获取当前登录人的账号与姓名，供表单自动带出申请人信息。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetCurrentUserInfo()
        {
            var result = new FunctionResult();
            try
            {
                result.Success = true;
                result.Datas = new
                {
                    account = GetCurrentAccount(),
                    userName = await GetCurrentUserName()
                };
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 综合查询测试架申请单，按申请时间倒序分页，供流程综合查询页面使用。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SearchTestFixture(TestFixtureQueryRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildQuery(db, dto)
                    .Select((a, b) => new
                    {
                        a.CID,
                        applyNo = a.CAPPLY_NO,
                        applyUserName = a.CAPPLICANT_NAME,
                        applyTime = a.CDATETIME_CREATED,
                        prodNo = a.CPRODUCTION_MODEL,
                        customerCode = a.CCUSTOMER_CODE,
                        boardThickness = a.CBOARD_THICKNESS,
                        applicationType = a.CAPPLICATION_TYPE,
                        existFixtureCount = a.CEXISTING_FIXTURE_COUNT,
                        provideItems = a.CJYDZ_PROVIDE,
                        testPoints = a.CTEST_POINTS,
                        unitCount = a.CUNIT_COUNT,
                        orderArea = a.CORDER_AREA,
                        fixtureCostPayer = a.CFIXTURE_COST_PAYER,
                        deliveryDate = a.CDELIVERY_DATE,
                        fixtureType = a.CFIXTURE_TYPE,
                        currentNode = b.CNODE_NAME,
                        flowStatus = a.CAPPLY_STATUS,
                        currentHandler = a.CCURRENT_APPROVER_NAMES,
                        finishTime = a.CFINISH_DATE
                    })
                    .ToPageListAsync(dto.PageIndex, dto.PageSize, totalCount);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 按综合查询条件返回全部匹配数据（不分页），供前端导出 Excel。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> GetTestFixtureExportList(TestFixtureQueryRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildQuery(db, dto)
                    .Select((a, b) => new
                    {
                        a.CID,
                        applyNo = a.CAPPLY_NO,
                        applyUserName = a.CAPPLICANT_NAME,
                        applyTime = a.CDATETIME_CREATED,
                        prodNo = a.CPRODUCTION_MODEL,
                        customerCode = a.CCUSTOMER_CODE,
                        boardThickness = a.CBOARD_THICKNESS,
                        applicationType = a.CAPPLICATION_TYPE,
                        existFixtureCount = a.CEXISTING_FIXTURE_COUNT,
                        provideItems = a.CJYDZ_PROVIDE,
                        testPoints = a.CTEST_POINTS,
                        unitCount = a.CUNIT_COUNT,
                        orderArea = a.CORDER_AREA,
                        fixtureCostPayer = a.CFIXTURE_COST_PAYER,
                        deliveryDate = a.CDELIVERY_DATE,
                        fixtureType = a.CFIXTURE_TYPE,
                        currentNode = b.CNODE_NAME,
                        flowStatus = a.CAPPLY_STATUS,
                        currentHandler = a.CCURRENT_APPROVER_NAMES,
                        finishTime = a.CFINISH_DATE
                    })
                    .ToListAsync();

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装综合查询过滤条件（申请单号/申请人/申请时间/生产编号/客户代码/测试架类型/当前节点/流程状态/当前审核人/完成时间）。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_APPLY, TBL_TEST_FIXTURE_FLOW_NODE> BuildQuery(ISqlSugarClient db, TestFixtureQueryRequestDto dto)
        {
            var query = db.Queryable<TBL_TEST_FIXTURE_APPLY, TBL_TEST_FIXTURE_FLOW_NODE>(
                    (a, b) => new object[] { JoinType.Left, a.CCURRENT_NODE_ID == b.CID })
                .Where((a, b) => a.CSTATE == "A")
                .WhereIF(!string.IsNullOrWhiteSpace(dto.ApplyNo), (a, b) => a.CAPPLY_NO.Contains(dto.ApplyNo))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.ApplyUserName), (a, b) => a.CAPPLICANT_NAME != null && a.CAPPLICANT_NAME.Contains(dto.ApplyUserName))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.ProdNo), (a, b) => a.CPRODUCTION_MODEL != null && a.CPRODUCTION_MODEL.Contains(dto.ProdNo))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.CustomerCode), (a, b) => a.CCUSTOMER_CODE != null && a.CCUSTOMER_CODE.Contains(dto.CustomerCode))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.FixtureType), (a, b) => a.CFIXTURE_TYPE == dto.FixtureType)
                .WhereIF(dto.NodeId.HasValue, (a, b) => a.CCURRENT_NODE_ID == dto.NodeId.Value)
                .WhereIF(!string.IsNullOrWhiteSpace(dto.CurrentHandler), (a, b) => a.CCURRENT_APPROVER_NAMES != null && a.CCURRENT_APPROVER_NAMES.Contains(dto.CurrentHandler));

            // 进行中 = 既未完成也未撤销（审批中/已驳回等）
            if (!string.IsNullOrWhiteSpace(dto.FlowStatus))
            {
                if (dto.FlowStatus == "进行中")
                    query = query.Where((a, b) => a.CAPPLY_STATUS != "已完成" && a.CAPPLY_STATUS != "已撤销");
                else
                    query = query.Where((a, b) => a.CAPPLY_STATUS == dto.FlowStatus);
            }

            if (!DateTime.TryParse(dto.ApplyStartDate, out var applyFrom))
                applyFrom = DateTime.MinValue;
            if (!DateTime.TryParse(dto.ApplyEndDate, out var applyTo))
                applyTo = DateTime.MaxValue;
            else
                applyTo = applyTo.Date.AddDays(1).AddTicks(-1);
            query = query.Where((a, b) => a.CDATETIME_CREATED >= applyFrom && a.CDATETIME_CREATED <= applyTo);

            // 完成时间只在选择了区间时过滤，未完成单据没有完成时间
            if (!string.IsNullOrWhiteSpace(dto.FinishStartDate) || !string.IsNullOrWhiteSpace(dto.FinishEndDate))
            {
                if (!DateTime.TryParse(dto.FinishStartDate, out var finishFrom))
                    finishFrom = DateTime.MinValue;
                if (!DateTime.TryParse(dto.FinishEndDate, out var finishTo))
                    finishTo = DateTime.MaxValue;
                else
                    finishTo = finishTo.Date.AddDays(1).AddTicks(-1);
                query = query.Where((a, b) => a.CFINISH_DATE != null && a.CFINISH_DATE >= finishFrom && a.CFINISH_DATE <= finishTo);
            }

            return query.OrderByDescending((a, b) => a.CDATETIME_CREATED);
        }

        /// <summary>
        /// Word(.doc/.docx) 附件预览：服务端读取附件并用 Spire.Doc 解析为段落 HTML，供前端在新窗口展示。
        /// 已落库附件按 CID 定位文件；新上传未保存的附件按上传返回的 MinIO 地址定位文件。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> GetWordPreview(TestFixtureWordPreviewRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;

                var fileUrl = dto.url;
                var extension = string.IsNullOrWhiteSpace(dto.extension)
                    ? Path.GetExtension(dto.fileName ?? string.Empty)?.TrimStart('.')
                    : dto.extension.TrimStart('.');

                if (dto.CID > 0)
                {
                    var attachment = await db.Queryable<TBL_TEST_FIXTURE_APPLY_ATTACHMENT>()
                        .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                        .FirstAsync();
                    if (attachment == null)
                        throw new Exception("附件不存在。");
                    fileUrl = attachment.CFILE_PATH;
                    extension = string.IsNullOrWhiteSpace(attachment.CFILE_EXTENSION)
                        ? Path.GetExtension(attachment.CFILENAME ?? string.Empty)?.TrimStart('.')
                        : attachment.CFILE_EXTENSION.TrimStart('.');
                }

                extension = (extension ?? string.Empty).ToLowerInvariant();
                if (extension != "doc" && extension != "docx")
                    throw new Exception("仅支持 Word 文档预览。");
                if (string.IsNullOrWhiteSpace(fileUrl))
                    throw new Exception("附件地址不可用。");

                // 只允许读取本系统 MinIO 下的文件，避免接口被用来访问任意地址
                var minioEndpoint = Configuration.GetSection("Minio:Endpoint").Value?.Trim();
                var isSecure = string.Equals(Configuration.GetSection("Minio:IsSecure").Value, "true", StringComparison.OrdinalIgnoreCase);
                var minioPrefix = $"{(isSecure ? "https" : "http")}://{minioEndpoint}/";
                if (string.IsNullOrWhiteSpace(minioEndpoint)
                    || !fileUrl.StartsWith(minioPrefix, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("附件地址不合法。");

                byte[] bytes;
                using (var http = new HttpClient())
                    bytes = await http.GetByteArrayAsync(fileUrl);

                result.Datas = BuildWordHtml(bytes, extension == "doc" ? Spire.Doc.FileFormat.Doc : Spire.Doc.FileFormat.Docx);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 将 Word 文档解析为段落 HTML（仅文本内容，不含样式和图片）。
        /// </summary>
        private static string BuildWordHtml(byte[] bytes, Spire.Doc.FileFormat format)
        {
            var builder = new StringBuilder();
            using var stream = new MemoryStream(bytes);
            var document = new Spire.Doc.Document();
            try
            {
                document.LoadFromStream(stream, format);
                foreach (Spire.Doc.Section section in document.Sections)
                {
                    foreach (Spire.Doc.Documents.Paragraph paragraph in section.Paragraphs)
                    {
                        var text = (paragraph.Text ?? string.Empty).Trim();
                        if (string.IsNullOrWhiteSpace(text))
                        {
                            builder.Append("<p>&nbsp;</p>");
                            continue;
                        }
                        builder.Append("<p>").Append(WebUtility.HtmlEncode(text)).Append("</p>");
                    }
                }
            }
            finally
            {
                document.Dispose();
            }
            if (builder.Length == 0)
                builder.Append("<p>文档内容为空。</p>");
            return builder.ToString();
        }
    }
}
