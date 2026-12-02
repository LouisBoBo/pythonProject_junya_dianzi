using System.Globalization;
using System.Text.RegularExpressions;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Utils;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 内层与层压FA制作记录。负责发起、环节提交、驳回、查询和导出。
    /// 同一单据用行锁加“当前环节必须一致”保证重复提交和并发只有一次成功。
    /// </summary>
    public class FaPressRecordDomain
    {
        /// <summary>发起环节。页面和流转记录都显示 IPQC，旧数据里的“未提交”按同一环节处理。</summary>
        public const string LaunchNode = "IPQC";

        /// <summary>环节顺序。驳回只能退到当前环节之前。</summary>
        public static readonly string[] Nodes =
        {
            LaunchNode, "化验室填写", "介质厚度确认", "工艺填写", "可靠性外观检查", "生产部审核", "工艺部审核", "品质部审核", "已完成"
        };

        /// <summary>
        /// 环节对应字典编码。字典父级是 FARole，名称里放系统角色编码，改字典即可换角色。
        /// 发起由菜单权限控制，不在这里校验。
        /// </summary>
        private static readonly Dictionary<string, string> NodeDicCodes = new()
        {
            ["化验室填写"] = "FA1",
            ["介质厚度确认"] = "FA2",
            ["工艺填写"] = "FA3",
            ["可靠性外观检查"] = "FA2",
            ["生产部审核"] = "FA4",
            ["工艺部审核"] = "FA5",
            ["品质部审核"] = "FA6"
        };

        private readonly SqlSugarClient _db;

        /// <summary>
        /// 创建领域服务。
        /// </summary>
        /// <param name="db">主库连接</param>
        public FaPressRecordDomain(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 查询当前账号发起的记录。
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <param name="user">当前用户</param>
        /// <returns>列表和总行数</returns>
        public Task<(List<FaPressListDto> rows, int total)> QueryMyAsync(FaPressQueryDto query, FaPressUserDto user)
        {
            return QueryAsync(query, user.Account);
        }

        /// <summary>
        /// 查询当前角色待处理的记录。没有对应角色时返回空列表。
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <param name="user">当前用户</param>
        /// <returns>列表和总行数</returns>
        public async Task<(List<FaPressListDto> rows, int total)> QueryApproveAsync(FaPressQueryDto query, FaPressUserDto user)
        {
            var nodeRoles = await LoadNodeRolesAsync();
            var roles = await GetRoleCodesAsync(user.Account);
            var nodes = nodeRoles.Where(x => x.Value.Overlaps(roles)).Select(x => x.Key).ToList();
            if (nodes.Count == 0) return (new List<FaPressListDto>(), 0);
            return await QueryAsync(query, null, nodes);
        }

        /// <summary>
        /// 查询全部记录，供查询页使用。
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>列表和总行数</returns>
        public Task<(List<FaPressListDto> rows, int total)> QueryAllAsync(FaPressQueryDto query)
        {
            return QueryAsync(query, null);
        }

        /// <summary>
        /// 读取一张记录的主表、压板参数、半固化片、靶位距和流转记录。
        /// </summary>
        /// <param name="id">主表主键</param>
        /// <returns>明细</returns>
        public async Task<FaPressDetailDto> GetDetailAsync(long id)
        {
            var record = await _db.Queryable<TBL_FA_PRESS_RECORD>().FirstAsync(x => x.CID == id && x.CSTATE == "A");
            if (record == null) throw new Exception("记录不存在。");

            var detail = MapDetail(record);
            detail.Params = await _db.Queryable<TBL_FA_PRESS_PARAM>()
                .Where(x => x.CRECORD_ID == id && x.CSTATE == "A")
                .OrderBy(x => x.CPARAM_TYPE)
                .OrderBy(x => x.CSTEP_NO)
                .Select(x => new FaPressParamDto
                {
                    CPARAM_TYPE = x.CPARAM_TYPE,
                    CSTEP_NO = x.CSTEP_NO,
                    CTEMP = x.CTEMP,
                    CPRESSURE = x.CPRESSURE,
                    CTIME = x.CTIME
                }).ToListAsync();
            detail.PpList = await _db.Queryable<TBL_FA_PRESS_PP>()
                .Where(x => x.CRECORD_ID == id && x.CSTATE == "A")
                .OrderBy(x => x.CSEQ)
                .Select(x => new FaPressPpDto
                {
                    CSEQ = x.CSEQ,
                    CTYPE = x.CTYPE,
                    CVENDOR = x.CVENDOR,
                    CRC = x.CRC,
                    CRF = x.CRF,
                    CGT = x.CGT
                }).ToListAsync();

            var targets = await _db.Queryable<TBL_FA_PRESS_TARGET>()
                .Where(x => x.CRECORD_ID == id && x.CSTATE == "A")
                .ToListAsync();
            var values = await _db.Queryable<TBL_FA_PRESS_TARGET_VALUE>()
                .Where(x => x.CRECORD_ID == id && x.CSTATE == "A")
                .ToListAsync();
            detail.Targets = targets.Select(x => new FaPressTargetDto
            {
                CITEM_NAME = x.CITEM_NAME,
                CTHEORY = x.CTHEORY,
                CTOLERANCE = x.CTOLERANCE,
                CAVERAGE = x.CAVERAGE,
                Values = values.Where(v => v.CTARGET_ID == x.CID)
                    .OrderBy(v => v.CROW).ThenBy(v => v.CCOL)
                    .Select(v => new FaPressTargetValueDto { CROW = v.CROW, CCOL = v.CCOL, CVALUE = v.CVALUE })
                    .ToList()
            }).ToList();
            var logRows = await _db.Queryable<TBL_FA_PRESS_LOG>()
                .Where(x => x.CRECORD_ID == id && x.CSTATE == "A")
                .OrderBy(x => x.CACTION_TIME)
                .Select(x => new
                {
                    x.CNODE_NAME,
                    x.CACTION_TYPE,
                    x.CTO_NODE,
                    x.CACTOR_ACCOUNT,
                    x.CACTOR_NAME,
                    x.CACTION_TIME,
                    x.CREMARK
                }).ToListAsync();
            var names = await LoadDisplayNamesAsync(logRows.Select(x => x.CACTOR_ACCOUNT).Append(detail.CAPPLICANT_ACCOUNT));
            var replaced = new Dictionary<string, string>();
            var applicant = PersonName(names, detail.CAPPLICANT_ACCOUNT, detail.CAPPLICANT_NAME);
            if (IsDigitName(detail.CAPPLICANT_NAME) && applicant != detail.CAPPLICANT_NAME)
                replaced[detail.CAPPLICANT_NAME!] = applicant!;
            detail.CAPPLICANT_NAME = applicant;
            detail.CCURR_NODE = ShowNode(detail.CCURR_NODE);
            detail.Logs = logRows.Select(x =>
            {
                var actor = PersonName(names, x.CACTOR_ACCOUNT, x.CACTOR_NAME);
                if (IsDigitName(x.CACTOR_NAME) && actor != x.CACTOR_NAME) replaced[x.CACTOR_NAME!] = actor!;
                return new FaPressLogDto
                {
                    CNODE_NAME = ShowNode(x.CNODE_NAME),
                    CACTION_TYPE = x.CACTION_TYPE,
                    CTO_NODE = ShowNode(x.CTO_NODE),
                    CACTOR_NAME = actor,
                    CACTION_TIME = x.CACTION_TIME,
                    CREMARK = x.CREMARK
                };
            }).ToList();
            detail.CPRESS_SIGN = SwapName(detail.CPRESS_SIGN, replaced);
            detail.CMEDIUM_SIGN = SwapName(detail.CMEDIUM_SIGN, replaced);
            detail.CMEDIUM_CONFIRM_SIGN = SwapName(detail.CMEDIUM_CONFIRM_SIGN, replaced);
            detail.CPROCESS_SIGN = SwapName(detail.CPROCESS_SIGN, replaced);
            detail.CRELIABILITY_SIGN = SwapName(detail.CRELIABILITY_SIGN, replaced);
            detail.CPD_MAN = SwapName(detail.CPD_MAN, replaced);
            detail.CTD_MAN = SwapName(detail.CTD_MAN, replaced);
            detail.CQD_MAN = SwapName(detail.CQD_MAN, replaced);
            return detail;
        }

        /// <summary>
        /// 保存或提交发起资料。只有 IPQC 环节、发起人本人可以改，谁能进发起页由菜单权限控制。
        /// 提交后进入化验室填写。重复提交时环节已变化，本次直接失败。
        /// </summary>
        /// <param name="dto">发起内容</param>
        /// <param name="user">当前用户</param>
        /// <returns>主表主键</returns>
        public async Task<long> SaveLaunchAsync(FaPressSaveDto dto, FaPressUserDto user)
        {
            if (string.IsNullOrWhiteSpace(dto.CITEM_NO)) throw new Exception("请选择料号。");
            if (string.IsNullOrWhiteSpace(dto.CFA_NO)) throw new Exception("请填写FA型号。");
            if (!dto.CFA_DATE.HasValue) throw new Exception("请填写日期。");
            if (dto.Submit && string.IsNullOrWhiteSpace(dto.CSTRUCTURE_URL) && string.IsNullOrWhiteSpace(dto.CSTRUCTURE_PATH))
                throw new Exception("请上传压板结构图片。");
            if (dto.Submit && !HasAny(dto.CPRESS_A1, dto.CPRESS_B1, dto.CPRESS_A2, dto.CPRESS_B2, dto.CPRESS_A3, dto.CPRESS_B3, dto.CPRESS_A4, dto.CPRESS_B4, dto.CPRESS_A5, dto.CPRESS_B5, dto.CPRESS_A6, dto.CPRESS_B6))
                throw new Exception("请至少填写一个压板厚度实测值。");

            try
            {
                await _db.Ado.BeginTranAsync();
                TBL_FA_PRESS_RECORD record;
                if (dto.CID <= 0)
                {
                    record = NewRecord(user);
                    record.CBILL_NO = await NextBillNoAsync();
                    record.CAPPLICANT_ACCOUNT = user.Account;
                    record.CAPPLICANT_NAME = user.DisplayName;
                    record.CAPPLICANT_TIME = DateTime.Now;
                    record.CCURR_NODE = LaunchNode;
                }
                else
                {
                    record = await LockAsync(dto.CID);
                    if (!string.Equals(record.CAPPLICANT_ACCOUNT, user.Account, StringComparison.OrdinalIgnoreCase))
                        throw new Exception("只能修改自己发起的记录。");
                    if (!IsLaunchNode(record.CCURR_NODE))
                        throw new Exception("当前环节已变化，请刷新后再操作。");
                }

                ApplyLaunch(record, dto);
                if (dto.Submit)
                {
                    record.CPRESS_SIGN = user.DisplayName;
                    record.CPRESS_SIGN_TIME = DateTime.Now;
                    record.CCURR_NODE = "化验室填写";
                    ClearAfter(record, LaunchNode);
                }
                else
                {
                    record.CCURR_NODE = LaunchNode;
                }
                record.CUSER_MODIFIED = user.Account;
                record.CDATETIME_MODIFIED = DateTime.Now;

                if (dto.CID <= 0)
                    await _db.Insertable(record).ExecuteCommandAsync();
                else
                    await _db.Updateable(record).ExecuteCommandAsync();

                // 选料号时从 MI 带出的程序号、半固化片和靶距理论值一起保存，工艺环节打开时能看到。
                if (HasMiChildren(dto)) await ReplaceProcessChildrenAsync(record.CID, dto, user);

                await AddLogAsync(record.CID, LaunchNode, dto.Submit ? "提交" : "保存", dto.Submit ? "化验室填写" : null, user, null);
                await _db.Ado.CommitTranAsync();
                return record.CID;
            }
            catch
            {
                await _db.Ado.RollbackTranAsync();
                throw;
            }
        }

        /// <summary>
        /// 当前环节办理人提交。按环节只覆盖本环节字段，避免把其他环节的数据冲掉。
        /// 品质部通过后单据完成。并发时只有环节仍匹配的请求能更新成功。
        /// </summary>
        /// <param name="dto">本环节填写内容</param>
        /// <param name="user">当前用户</param>
        public async Task ApproveAsync(FaPressSaveDto dto, FaPressUserDto user)
        {
            if (dto.CID <= 0) throw new Exception("记录不存在。");
            try
            {
                await _db.Ado.BeginTranAsync();
                var record = await LockAsync(dto.CID);
                var node = record.CCURR_NODE ?? "";
                await EnsureNodeRoleAsync(user.Account, node);
                var next = Next(node);
                switch (node)
                {
                    case "化验室填写":
                        if (!HasAny(dto.CMEDIUM_A1, dto.CMEDIUM_B1, dto.CMEDIUM_A2, dto.CMEDIUM_B2, dto.CMEDIUM_A3, dto.CMEDIUM_B3, dto.CMEDIUM_A4, dto.CMEDIUM_B4, dto.CMEDIUM_A5, dto.CMEDIUM_B5, dto.CMEDIUM_A6, dto.CMEDIUM_B6))
                            throw new Exception("请至少填写一个介质厚度实测值。");
                        ApplyMedium(record, dto);
                        record.CMEDIUM_SIGN = user.DisplayName;
                        record.CMEDIUM_SIGN_TIME = DateTime.Now;
                        break;
                    case "介质厚度确认":
                        record.CMEDIUM_CONFIRM_SIGN = user.DisplayName;
                        record.CMEDIUM_CONFIRM_TIME = DateTime.Now;
                        break;
                    case "工艺填写":
                        if (string.IsNullOrWhiteSpace(dto.CPROGRAM_NO)) throw new Exception("请选择或填写压板程序号。");
                        if (dto.Params == null || !dto.Params.Any(x => HasAny(x.CTEMP, x.CPRESSURE, x.CTIME)))
                            throw new Exception("请填写压板参数。");
                        if (dto.PpList == null || !dto.PpList.Any(x => HasAny(x.CTYPE, x.CVENDOR)))
                            throw new Exception("请填写半固化片供应商及规格。");
                        if (dto.Targets == null || dto.Targets.Count < 2 || dto.Targets.Any(x => x.Values == null || !x.Values.Any(v => HasAny(v.CVALUE))))
                            throw new Exception("长边和短边都要至少填写一个靶位距实测值。");
                        record.CPROGRAM_NO = dto.CPROGRAM_NO.Trim();
                        await ReplaceProcessChildrenAsync(record.CID, dto, user);
                        record.CPROCESS_SIGN = user.DisplayName;
                        record.CPROCESS_SIGN_TIME = DateTime.Now;
                        break;
                    case "可靠性外观检查":
                        if (dto.CRELIABILITY != "无" && dto.CRELIABILITY != "有") throw new Exception("请选择可靠性及外观检查结果。");
                        if (dto.CRESULT != "ACC" && dto.CRESULT != "REJ") throw new Exception("请选择结论。");
                        record.CRELIABILITY = dto.CRELIABILITY;
                        record.CRESULT = dto.CRESULT;
                        record.CRELIABILITY_SIGN = user.DisplayName;
                        record.CRELIABILITY_SIGN_TIME = DateTime.Now;
                        break;
                    case "生产部审核":
                        record.CPD_MAN = user.DisplayName;
                        record.CPD_TIME = DateTime.Now;
                        record.CPD_RESULT = "通过";
                        record.CPD_REMARK = dto.CREMARK;
                        break;
                    case "工艺部审核":
                        record.CTD_MAN = user.DisplayName;
                        record.CTD_TIME = DateTime.Now;
                        record.CTD_RESULT = "通过";
                        record.CTD_REMARK = dto.CREMARK;
                        break;
                    case "品质部审核":
                        record.CQD_MAN = user.DisplayName;
                        record.CQD_TIME = DateTime.Now;
                        record.CQD_RESULT = "通过";
                        record.CQD_REMARK = dto.CREMARK;
                        record.CIS_FINISH = 1;
                        record.CFINISH_TIME = DateTime.Now;
                        break;
                    default:
                        throw new Exception("当前环节不能在审批页提交。");
                }

                record.CCURR_NODE = next;
                record.CUSER_MODIFIED = user.Account;
                record.CDATETIME_MODIFIED = DateTime.Now;
                await _db.Updateable(record).ExecuteCommandAsync();
                await AddLogAsync(record.CID, node, node.Contains("审核") ? "通过" : "提交", next, user, dto.CREMARK);
                await _db.Ado.CommitTranAsync();
            }
            catch
            {
                await _db.Ado.RollbackTranAsync();
                throw;
            }
        }

        /// <summary>
        /// 驳回到前面的环节。退回点之后的签名和审核结果清空，已填测量值保留，方便修改后重走。
        /// </summary>
        /// <param name="dto">驳回目标和意见</param>
        /// <param name="user">当前用户</param>
        public async Task RejectAsync(FaPressSaveDto dto, FaPressUserDto user)
        {
            if (dto.CID <= 0) throw new Exception("记录不存在。");
            dto.CRETURN_NODE = ShowNode(dto.CRETURN_NODE);
            if (string.IsNullOrWhiteSpace(dto.CRETURN_NODE)) throw new Exception("请选择退回环节。");
            if (string.IsNullOrWhiteSpace(dto.CREMARK)) throw new Exception("请填写驳回意见。");
            try
            {
                await _db.Ado.BeginTranAsync();
                var record = await LockAsync(dto.CID);
                var node = ShowNode(record.CCURR_NODE) ?? "";
                await EnsureNodeRoleAsync(user.Account, node);
                var currentIndex = Array.IndexOf(Nodes, node);
                var targetIndex = Array.IndexOf(Nodes, dto.CRETURN_NODE);
                if (currentIndex <= 0 || targetIndex < 0 || targetIndex >= currentIndex)
                    throw new Exception("退回环节必须在当前环节之前。");

                MarkReject(record, node, user, dto.CREMARK);
                ClearAfter(record, dto.CRETURN_NODE);
                record.CCURR_NODE = dto.CRETURN_NODE;
                record.CIS_FINISH = 0;
                record.CFINISH_TIME = null;
                record.CUSER_MODIFIED = user.Account;
                record.CDATETIME_MODIFIED = DateTime.Now;
                await _db.Updateable(record).ExecuteCommandAsync();
                await AddLogAsync(record.CID, node, "驳回", dto.CRETURN_NODE, user, dto.CREMARK);
                await _db.Ado.CommitTranAsync();
            }
            catch
            {
                await _db.Ado.RollbackTranAsync();
                throw;
            }
        }

        /// <summary>
        /// 按料号模糊查询档案，带出版本、规格和层数。牛皮纸、排版方式、厚度要求不在料号档案中，页面手工填写。
        /// </summary>
        /// <param name="condition">料号或名称</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns>料号列表和总行数</returns>
        public async Task<(List<FaPressItemDto> rows, int total)> GetItemsAsync(string? condition, int pageIndex, int pageSize)
        {
            RefAsync<int> total = 0;
            var keyword = condition ?? "";
            var rows = await _db.Queryable<TBL_BD_ITEM>()
                .Where(x => (SqlFunc.IsNull(x.CITEM_NO, "") + SqlFunc.IsNull(x.CITEM_NAME, "")).Contains(keyword))
                .OrderBy(x => x.CITEM_NO)
                .Select(x => new FaPressItemDto
                {
                    CID = x.CID,
                    CITEM_NO = x.CITEM_NO,
                    CITEM_VERSION = x.CITEM_VERSION,
                    CITEM_NAME = x.CITEM_NAME,
                    CITEM_SPEC = x.CITEM_SPEC,
                    CLAYER = x.CLAYER
                }).ToPageListAsync(pageIndex, pageSize, total);
            return (rows, total);
        }

        /// <summary>
        /// 按料号和版本从 ERP 带出制作记录能对上的资料。
        /// 产品在 Data0050，根部件在 Data0025，压合和板材参数在 Data0494，介质厚度和叠层在 Data0044。
        /// 牛皮纸张数、排版方式、靶距公差、程序的温度压力时间这些表里没有，不填。
        /// </summary>
        /// <param name="erp">ERP 库</param>
        /// <param name="itemNo">料号。内层料号带点时，点前面的编号作为产品编号</param>
        /// <param name="version">版本，对应 CP_REV</param>
        /// <returns>能带出的字段。产品不存在时返回 null</returns>
        public FaPressMiDto? GetMi(SqlSugarClient erp, string itemNo, string? version)
        {
            var productNo = itemNo.Trim();
            var ver = version?.Trim() ?? "";
            var product = FindProduct(erp, productNo, ver);
            if (product == null && productNo.Contains('.'))
                product = FindProduct(erp, productNo.Split('.')[0], ver);
            if (product == null) return null;

            var parameters = erp.Ado.SqlQuery<ErpParamRow>(
                @"
                    select
                    Dept=RTRIM(F.DEPT_CODE),
                    Name=RTRIM(D.PARAMETER_DESC),
                    Value=RTRIM(C.PARAMETER_VALUE),
                    Unit=RTRIM(ISNULL(E.UNIT_NAME,''))
                    from Data0038(nolock) B
                    inner join Data0034(nolock) F on F.RKEY=B.DEPT_PTR
                    inner join Data0494(nolock) C on C.ROUTE_STEP_PTR=B.RKEY
                    left join Data0278(nolock) D on D.RKEY=C.PARAMETER_PTR
                    left join Data0002(nolock) E on E.RKEY=D.UNIT_PTR
                    where B.SOURCE_PTR=@PartId and B.FLOW_NO=0
                    and RTRIM(F.DEPT_CODE) in ('PRE01','FQA01')
                ",
                new SugarParameter("@PartId", product.PartId));
            var map = new Dictionary<string, ErpParamRow>(StringComparer.Ordinal);
            foreach (var row in parameters)
            {
                var name = MiText(row.Name);
                if (name.Length == 0 || map.ContainsKey(name)) continue;
                map[name] = row;
            }

            var layers = erp.Ado.SqlQuery<ErpLayerRow>(
                @"
                    select seq_no as SeqNo,
                    RTRIM(ISNULL(Mat_description,'')) as Material,
                    RTRIM(ISNULL(Content,'')) as Content,
                    CONVERT(varchar(30), Thickness) as Thickness,
                    RTRIM(ISNULL(REMARK,'')) as Remark
                    from Data0044(nolock)
                    where PARENT_PTR=@PartId
                    order by seq_no
                ",
                new SugarParameter("@PartId", product.PartId));

            var dto = new FaPressMiDto
            {
                CFA_NO = product.PrNo?.Trim(),
                CITEM_VERSION = product.Ver?.Trim(),
                CPNL_QTY = MiValue(map, "压合排板拼版数"),
                CSTACK_QTY = MiValue(map, "压合排版层数"),
                CPRESS_REQUIRE = MiValue(map, "压合厚度"),
                CPROGRAM_NO = MiText(MiRaw(map, "压合程式")),
                CBOARD_VENDOR_SPEC = BoardSpec(MiText(MiRaw(map, "板材供应商")), MiText(product.Mat), MiText(MiRaw(map, "板材类型"))),
                CMEDIUM_REQUIRE = MediumRequire(layers),
                PpList = ParsePp(MiText(MiRaw(map, "压合PP")), MiText(MiRaw(map, "PP供应商"))),
                Targets = ParseTarget(MiText(MiRaw(map, "靶距"))),
                StructureLines = layers.Select(FormatLayer).Where(x => x.Length > 0).ToList()
            };
            return dto;
        }

        /// <summary>按产品编号和版本找根部件。版本必须一致，避免带出别的版本。</summary>
        private static ErpProductRow? FindProduct(SqlSugarClient erp, string productNo, string version)
        {
            var rows = erp.Ado.SqlQuery<ErpProductRow>(
                @"
                    select top 1
                    PrNo=A.CUSTOMER_PART_NUMBER,
                    Ver=A.CP_REV,
                    Mat=A.mat_tp,
                    PartId=B.RKEY
                    from Data0050(nolock) A
                    inner join Data0025(nolock) B on B.ANCESTOR_PTR=A.RKEY and B.PARENT_PTR=0
                    where A.CUSTOMER_PART_NUMBER=@PrNo
                    and A.CP_REV=@Ver
                ",
                new List<SugarParameter>
                {
                    new SugarParameter("@PrNo", productNo),
                    new SugarParameter("@Ver", version)
                });
            return rows.FirstOrDefault();
        }

        /// <summary>层压备注里的介质厚度。同一种要求只保留一次，并带上对应材料。</summary>
        private static string MediumRequire(List<ErpLayerRow> layers)
        {
            var notes = new List<string>();
            foreach (var layer in layers)
            {
                var remark = MiText(layer.Remark);
                if (!remark.Contains("介质厚度")) continue;
                var material = MiText(layer.Material);
                var text = material.Length == 0 || remark.Contains(material) ? remark : material + " " + remark;
                if (!notes.Contains(text)) notes.Add(text);
            }
            return string.Join("；", notes);
        }

        /// <summary>压合PP 按加号拆成型号和含胶量。最多三行，和表上的格子一致。</summary>
        private static List<FaPressPpDto> ParsePp(string raw, string vendor)
        {
            var list = new List<FaPressPpDto>();
            if (raw.Length == 0) return list;
            var parts = raw.Split(new[] { '+', '＋' }, StringSplitOptions.RemoveEmptyEntries);
            var seq = 1;
            foreach (var part in parts)
            {
                if (seq > 3) break;
                var text = part.Trim();
                var match = Regex.Match(text, @"^(?<type>\S+)\s+RC\s*(?<rc>\d+(?:\.\d+)?%?)", RegexOptions.IgnoreCase);
                var rc = "";
                var type = text;
                if (match.Success)
                {
                    type = match.Groups["type"].Value;
                    rc = match.Groups["rc"].Value;
                    if (!rc.EndsWith("%")) rc += "%";
                }
                list.Add(new FaPressPpDto { CSEQ = seq, CTYPE = type, CVENDOR = vendor, CRC = rc });
                seq++;
            }
            return list;
        }

        /// <summary>
        /// 靶距是 A、B 两个点的 X、Y。X 放到长边理论值，Y 放到短边理论值。没有公差。
        /// 格式对不上时，整段文字放到长边，避免把坐标拆错。
        /// </summary>
        private static List<FaPressTargetDto> ParseTarget(string raw)
        {
            var list = new List<FaPressTargetDto>();
            if (raw.Length == 0) return list;
            var match = Regex.Match(raw, @"A:\s*X\s*=\s*(?<ax>[\d.]+)\s*mm.*?Y\s*=\s*(?<ay>[\d.]+)\s*mm.*?B:\s*X\s*=\s*(?<bx>[\d.]+)\s*mm.*?Y\s*=\s*(?<by>[\d.]+)", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            if (!match.Success)
            {
                list.Add(new FaPressTargetDto { CITEM_NAME = "长边", CTHEORY = raw });
                return list;
            }
            list.Add(new FaPressTargetDto { CITEM_NAME = "长边", CTHEORY = $"{match.Groups["ax"].Value}/{match.Groups["bx"].Value}" });
            list.Add(new FaPressTargetDto { CITEM_NAME = "短边", CTHEORY = $"{match.Groups["ay"].Value}/{match.Groups["by"].Value}" });
            return list;
        }

        /// <summary>叠层一行，给发起人对照后上传压板结构图。</summary>
        private static string FormatLayer(ErpLayerRow layer)
        {
            var thick = "";
            if (decimal.TryParse(layer.Thickness, NumberStyles.Any, CultureInfo.InvariantCulture, out var number) && number != 0)
                thick = number.ToString("0.####", CultureInfo.InvariantCulture) + "mm";
            var pieces = new[] { MiText(layer.Material), MiText(layer.Content), thick, MiText(layer.Remark) }.Where(x => x.Length > 0);
            var text = string.Join(" ", pieces);
            return text.Length == 0 ? "" : $"{layer.SeqNo}. {text}";
        }

        private static string MiValue(Dictionary<string, ErpParamRow> map, string name)
        {
            if (!map.TryGetValue(name, out var row)) return "";
            var value = MiText(row.Value);
            var unit = MiText(row.Unit);
            if (value.Length == 0) return "";
            if (unit.Length == 0 || value.Contains(unit)) return value;
            return value + " " + unit;
        }

        private static string MiRaw(Dictionary<string, ErpParamRow> map, string name)
        {
            return map.TryGetValue(name, out var row) ? row.Value ?? "" : "";
        }

        /// <summary>空、无、斜杠都视为没有值。</summary>
        private static string MiText(string? value)
        {
            var text = value?.Trim() ?? "";
            return text is "" or "无" or "/" or "-" ? "" : text;
        }

        /// <summary>供货商加上材质。材质里已经包含板材类型时不再重复。</summary>
        private static string BoardSpec(string vendor, string material, string type)
        {
            if (material.Length > 0 && type.Length > 0 && material.Contains(type)) type = "";
            return JoinText(vendor, material, type);
        }

        private static string JoinText(params string[] values)
        {
            return string.Join(" ", values.Where(x => x.Length > 0).Distinct());
        }

        /// <summary>发起时是否带了程序、半固化片或靶距理论值。</summary>
        private static bool HasMiChildren(FaPressSaveDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.CPROGRAM_NO)) return true;
            if (dto.PpList != null && dto.PpList.Any(x => HasAny(x.CTYPE, x.CVENDOR, x.CRC, x.CRF, x.CGT))) return true;
            return dto.Targets != null && dto.Targets.Any(x => HasAny(x.CTHEORY, x.CTOLERANCE));
        }

        private class ErpProductRow
        {
            public string? PrNo { get; set; }
            public string? Ver { get; set; }
            public string? Mat { get; set; }
            public int PartId { get; set; }
        }

        private class ErpParamRow
        {
            public string? Dept { get; set; }
            public string? Name { get; set; }
            public string? Value { get; set; }
            public string? Unit { get; set; }
        }

        private class ErpLayerRow
        {
            public int SeqNo { get; set; }
            public string? Material { get; set; }
            public string? Content { get; set; }
            public string? Thickness { get; set; }
            public string? Remark { get; set; }
        }

        /// <summary>
        /// 读取固定的压板程序号，供工艺工程师下拉选择。参数写在代码里，不读程序表。
        /// </summary>
        /// <returns>程序列表，不含步骤</returns>
        public Task<List<FaPressProgramDto>> GetProgramsAsync()
        {
            var rows = FaPressPrograms.All.Select(x => new FaPressProgramDto
            {
                CID = x.CID,
                CPROGRAM_NO = x.CPROGRAM_NO,
                CPROGRAM_NAME = x.CPROGRAM_NAME
            }).ToList();
            return Task.FromResult(rows);
        }

        /// <summary>
        /// 读取一套固定程序的 15 段参数和冷压参数。
        /// </summary>
        /// <param name="id">程序主键，1 到 6</param>
        /// <returns>程序和步骤</returns>
        public Task<FaPressProgramDto> GetProgramAsync(long id)
        {
            var program = FaPressPrograms.Find(id);
            if (program == null) throw new Exception("压板程序不存在。");
            return Task.FromResult(program);
        }

        /// <summary>
        /// 查询用户在字典 FARole 里配置过的系统角色。发起不在这个结果里。
        /// </summary>
        /// <param name="userName">登录账号</param>
        /// <returns>角色列表</returns>
        public async Task<List<FaPressRoleDto>> GetUserRoleAsync(string userName)
        {
            var roles = await QueryUserRolesAsync(userName);
            var allowed = (await LoadNodeRolesAsync()).SelectMany(x => x.Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
            return roles.Where(x => allowed.Contains(x.CROLE_CODE ?? "")).ToList();
        }

        /// <summary>
        /// 按原表模板导出一张记录。
        /// </summary>
        /// <param name="id">主表主键</param>
        /// <returns>xls 内容</returns>
        public async Task<byte[]> ExportAsync(long id)
        {
            var detail = await GetDetailAsync(id);
            return await FaPressExcelExporter.ExportAsync(detail);
        }

        /// <summary>按条件分页查询。account 有值时只看该发起人，nodes 有值时只看这些环节。</summary>
        private async Task<(List<FaPressListDto> rows, int total)> QueryAsync(FaPressQueryDto query, string? account, List<string>? nodes = null)
        {
            var pageIndex = query.PageIndex <= 0 ? 1 : query.PageIndex;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;
            var end = query.EndTime?.Date.AddDays(1);
            int? finish = query.FinishStatus == "0" || query.FinishStatus == "1" ? int.Parse(query.FinishStatus) : null;
            RefAsync<int> total = 0;
            var currNode = ShowNode(query.CurrNode);
            var rows = await _db.Queryable<TBL_FA_PRESS_RECORD>()
                .Where(x => x.CSTATE == "A")
                .WhereIF(!string.IsNullOrEmpty(account), x => x.CAPPLICANT_ACCOUNT == account)
                .WhereIF(nodes != null, x => nodes!.Contains(x.CCURR_NODE ?? ""))
                .WhereIF(query.StartTime.HasValue, x => x.CFA_DATE >= query.StartTime)
                .WhereIF(end.HasValue, x => x.CFA_DATE < end)
                .WhereIF(finish.HasValue, x => x.CIS_FINISH == finish)
                .WhereIF(!string.IsNullOrWhiteSpace(query.ItemNo), x => x.CITEM_NO!.Contains(query.ItemNo!))
                .WhereIF(!string.IsNullOrWhiteSpace(query.FaNo), x => x.CFA_NO!.Contains(query.FaNo!))
                .WhereIF(!string.IsNullOrWhiteSpace(query.ApplyName), x => x.CAPPLICANT_NAME!.Contains(query.ApplyName!))
                .WhereIF(currNode == LaunchNode, x => x.CCURR_NODE == LaunchNode || x.CCURR_NODE == "未提交")
                .WhereIF(!string.IsNullOrWhiteSpace(currNode) && currNode != LaunchNode, x => x.CCURR_NODE == currNode)
                .OrderBy(x => x.CID, OrderByType.Desc)
                .Select(x => new FaPressListDto
                {
                    CID = x.CID,
                    CBILL_NO = x.CBILL_NO,
                    CITEM_NO = x.CITEM_NO,
                    CFA_NO = x.CFA_NO,
                    CFA_DATE = x.CFA_DATE,
                    CAPPLICANT_NAME = x.CAPPLICANT_NAME,
                    CAPPLICANT_TIME = x.CAPPLICANT_TIME,
                    CCURR_NODE = x.CCURR_NODE,
                    CIS_FINISH = x.CIS_FINISH,
                    CRESULT = x.CRESULT,
                    CPROGRAM_NO = x.CPROGRAM_NO
                }).ToPageListAsync(pageIndex, pageSize, total);
            if (rows.Count > 0)
            {
                var ids = rows.Select(x => x.CID).ToList();
                var people = await _db.Queryable<TBL_FA_PRESS_RECORD>()
                    .Where(x => ids.Contains(x.CID))
                    .Select(x => new { x.CID, x.CAPPLICANT_ACCOUNT, x.CAPPLICANT_NAME })
                    .ToListAsync();
                var names = await LoadDisplayNamesAsync(people.Select(x => x.CAPPLICANT_ACCOUNT));
                foreach (var row in rows)
                {
                    row.CCURR_NODE = ShowNode(row.CCURR_NODE);
                    var person = people.FirstOrDefault(x => x.CID == row.CID);
                    if (person != null) row.CAPPLICANT_NAME = PersonName(names, person.CAPPLICANT_ACCOUNT, person.CAPPLICANT_NAME);
                }
            }
            return (rows, total);
        }

        /// <summary>按账号取用户表显示名。已经存成纯数字的操作人，打开时用这个结果替换。</summary>
        private async Task<Dictionary<string, string>> LoadDisplayNamesAsync(IEnumerable<string?> accounts)
        {
            var keys = accounts.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim().ToLower()).Distinct().ToList();
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in keys)
            {
                var users = await _db.Queryable<TBL_SYS_USER>()
                    .Where(x => x.CUSER_NAME != null && x.CUSER_NAME.ToLower() == key)
                    .Select(x => x.CDISPLAY_NAME)
                    .Take(1)
                    .ToListAsync();
                var displayName = users.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(displayName)) map[key] = displayName;
            }
            return map;
        }

        /// <summary>纯数字姓名换成用户表里的显示名，查不到就保持原值。</summary>
        private static string? PersonName(Dictionary<string, string> names, string? account, string? current)
        {
            if (!IsDigitName(current) && !string.IsNullOrWhiteSpace(current)) return current;
            if (!string.IsNullOrWhiteSpace(account) && names.TryGetValue(account, out var name) && !string.IsNullOrWhiteSpace(name))
                return name;
            if (IsDigitName(current) && !string.IsNullOrWhiteSpace(account) && !IsDigitName(account)) return account;
            return string.IsNullOrWhiteSpace(current) ? account : current;
        }

        /// <summary>签名栏里保存的数字，按流转记录里已经换成的姓名替换。</summary>
        private static string? SwapName(string? value, Dictionary<string, string> replaced)
        {
            return value != null && replaced.TryGetValue(value, out var name) ? name : value;
        }

        /// <summary>判断是不是一串数字。用户主键会被误写成操作人。</summary>
        private static bool IsDigitName(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.All(char.IsDigit);
        }

        /// <summary>旧单据的“未提交”和现在的 IPQC 是同一个发起环节。</summary>
        private static bool IsLaunchNode(string? node)
        {
            return string.IsNullOrWhiteSpace(node) || node == "未提交" || node == LaunchNode;
        }

        /// <summary>展示用环节名。空值保持空，旧的未提交显示成 IPQC。</summary>
        private static string? ShowNode(string? node)
        {
            return node == "未提交" ? LaunchNode : node;
        }

        /// <summary>锁定主表行。事务未提交前其他请求不能同时改这一张单据。</summary>
        private async Task<TBL_FA_PRESS_RECORD> LockAsync(long id)
        {
            var rows = await _db.Ado.SqlQueryAsync<TBL_FA_PRESS_RECORD>(
                "SELECT * FROM TBL_FA_PRESS_RECORD WITH (UPDLOCK, ROWLOCK) WHERE CID=@id AND CSTATE='A'",
                new SugarParameter("@id", id));
            var record = rows.FirstOrDefault();
            if (record == null) throw new Exception("记录不存在。");
            return record;
        }

        /// <summary>当天流水号在同一事务的更新锁下递增，避免并发生成相同单号。</summary>
        private async Task<string> NextBillNoAsync()
        {
            var prefix = "FA" + DateTime.Now.ToString("yyyyMMdd");
            var table = await _db.Ado.GetDataTableAsync(
                "SELECT ISNULL(MAX(TRY_CAST(RIGHT(CBILL_NO,4) AS INT)),0) AS SEQ FROM TBL_FA_PRESS_RECORD WITH (UPDLOCK, HOLDLOCK) WHERE CBILL_NO LIKE @prefix",
                new SugarParameter("@prefix", prefix + "%"));
            var sequence = table.Rows.Count == 0 ? 1 : Convert.ToInt32(table.Rows[0]["SEQ"]) + 1;
            return prefix + sequence.ToString("0000");
        }

        /// <summary>按字典把环节换成系统角色编码。同一个字典项可以用逗号写多个角色。</summary>
        private async Task<Dictionary<string, HashSet<string>>> LoadNodeRolesAsync()
        {
            var rows = await _db.Ado.SqlQueryAsync<FaDicRoleRow>(
                @"SELECT CDIC_CODE, CDIC_NAME FROM dbo.TBL_SYS_DICTIONARY WITH (NOLOCK) WHERE CPARENT='FARole' AND CSTATE='A'");
            var byCode = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in rows)
            {
                var code = row.CDIC_CODE?.Trim();
                if (string.IsNullOrEmpty(code) || byCode.ContainsKey(code)) continue;
                byCode[code] = SplitRoleCodes(row.CDIC_NAME);
            }

            var result = new Dictionary<string, HashSet<string>>();
            foreach (var pair in NodeDicCodes)
                result[pair.Key] = byCode.TryGetValue(pair.Value, out var roles) ? roles : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            return result;
        }

        private async Task EnsureNodeRoleAsync(string account, string node)
        {
            var nodeRoles = await LoadNodeRolesAsync();
            if (!nodeRoles.TryGetValue(node, out var codes) || codes.Count == 0)
                throw new Exception("当前环节未在字典 FARole 中配置办理角色。");
            var roles = await GetRoleCodesAsync(account);
            if (!codes.Overlaps(roles)) throw new Exception("当前账号没有该环节的办理权限。");
        }

        private async Task<HashSet<string>> GetRoleCodesAsync(string account)
        {
            var roles = await QueryUserRolesAsync(account);
            return roles.Select(x => x.CROLE_CODE ?? "").Where(x => x.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>读取账号在系统角色表里的全部角色。</summary>
        private async Task<List<FaPressRoleDto>> QueryUserRolesAsync(string userName)
        {
            return await _db.Ado.SqlQueryAsync<FaPressRoleDto>(
                @"SELECT a.CUSER_NAME, c.CROLE_CODE, c.CROLE_NAME
                  FROM dbo.TBL_SYS_USER a
                  INNER JOIN dbo.TBL_SYS_USER_ROLE_MAP b ON a.CID = b.CUSER_ID
                  INNER JOIN dbo.TBL_SYS_ROLE c ON b.CROLE_ID = c.CID
                  WHERE LOWER(a.CUSER_NAME) = LOWER(@userName)",
                new SugarParameter("@userName", userName ?? ""));
        }

        /// <summary>字典名称里的角色编码，多个用逗号或分号分隔。</summary>
        private static HashSet<string> SplitRoleCodes(string? text)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(text)) return set;
            foreach (var part in text.Split(new[] { ',', '，', ';', '；' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var code = part.Trim();
                if (code.Length > 0) set.Add(code);
            }
            return set;
        }

        private class FaDicRoleRow
        {
            public string? CDIC_CODE { get; set; }
            public string? CDIC_NAME { get; set; }
        }

        private static string Next(string node)
        {
            var index = Array.IndexOf(Nodes, node);
            if (index < 0 || index >= Nodes.Length - 1) throw new Exception("当前环节不能继续提交。");
            return Nodes[index + 1];
        }

        /// <summary>发起环节写入基础资料和压板厚度。介质实测留给化验室。</summary>
        private static void ApplyLaunch(TBL_FA_PRESS_RECORD record, FaPressSaveDto dto)
        {
            record.CITEM_NO = dto.CITEM_NO?.Trim();
            record.CITEM_VERSION = dto.CITEM_VERSION?.Trim();
            record.CFA_NO = dto.CFA_NO?.Trim();
            record.CFA_DATE = dto.CFA_DATE;
            record.CPNL_QTY = dto.CPNL_QTY?.Trim();
            record.CSTACK_QTY = dto.CSTACK_QTY?.Trim();
            record.CBOARD_VENDOR_SPEC = dto.CBOARD_VENDOR_SPEC?.Trim();
            record.CKRAFT_QTY = dto.CKRAFT_QTY?.Trim();
            record.CLAYERUP_TYPE = dto.CLAYERUP_TYPE?.Trim();
            record.CSTRUCTURE_PATH = dto.CSTRUCTURE_PATH;
            record.CSTRUCTURE_URL = dto.CSTRUCTURE_URL;
            record.CMEDIUM_REQUIRE = dto.CMEDIUM_REQUIRE?.Trim();
            record.CPRESS_REQUIRE = dto.CPRESS_REQUIRE?.Trim();
            record.CPRESS_A1 = dto.CPRESS_A1?.Trim();
            record.CPRESS_B1 = dto.CPRESS_B1?.Trim();
            record.CPRESS_A2 = dto.CPRESS_A2?.Trim();
            record.CPRESS_B2 = dto.CPRESS_B2?.Trim();
            record.CPRESS_A3 = dto.CPRESS_A3?.Trim();
            record.CPRESS_B3 = dto.CPRESS_B3?.Trim();
            record.CPRESS_A4 = dto.CPRESS_A4?.Trim();
            record.CPRESS_B4 = dto.CPRESS_B4?.Trim();
            record.CPRESS_A5 = dto.CPRESS_A5?.Trim();
            record.CPRESS_B5 = dto.CPRESS_B5?.Trim();
            record.CPRESS_A6 = dto.CPRESS_A6?.Trim();
            record.CPRESS_B6 = dto.CPRESS_B6?.Trim();
            if (!string.IsNullOrWhiteSpace(dto.CPROGRAM_NO)) record.CPROGRAM_NO = dto.CPROGRAM_NO.Trim();
        }

        /// <summary>化验室只改介质实测，不改 IPQC 已填的厚度和图片。</summary>
        private static void ApplyMedium(TBL_FA_PRESS_RECORD record, FaPressSaveDto dto)
        {
            record.CMEDIUM_A1 = dto.CMEDIUM_A1?.Trim();
            record.CMEDIUM_B1 = dto.CMEDIUM_B1?.Trim();
            record.CMEDIUM_A2 = dto.CMEDIUM_A2?.Trim();
            record.CMEDIUM_B2 = dto.CMEDIUM_B2?.Trim();
            record.CMEDIUM_A3 = dto.CMEDIUM_A3?.Trim();
            record.CMEDIUM_B3 = dto.CMEDIUM_B3?.Trim();
            record.CMEDIUM_A4 = dto.CMEDIUM_A4?.Trim();
            record.CMEDIUM_B4 = dto.CMEDIUM_B4?.Trim();
            record.CMEDIUM_A5 = dto.CMEDIUM_A5?.Trim();
            record.CMEDIUM_B5 = dto.CMEDIUM_B5?.Trim();
            record.CMEDIUM_A6 = dto.CMEDIUM_A6?.Trim();
            record.CMEDIUM_B6 = dto.CMEDIUM_B6?.Trim();
        }

        /// <summary>工艺环节整组替换参数、半固化片和靶位距，平均值在服务端重算。</summary>
        private async Task ReplaceProcessChildrenAsync(long recordId, FaPressSaveDto dto, FaPressUserDto user)
        {
            await _db.Deleteable<TBL_FA_PRESS_PARAM>().Where(x => x.CRECORD_ID == recordId).ExecuteCommandAsync();
            await _db.Deleteable<TBL_FA_PRESS_TARGET_VALUE>().Where(x => x.CRECORD_ID == recordId).ExecuteCommandAsync();
            await _db.Deleteable<TBL_FA_PRESS_TARGET>().Where(x => x.CRECORD_ID == recordId).ExecuteCommandAsync();
            await _db.Deleteable<TBL_FA_PRESS_PP>().Where(x => x.CRECORD_ID == recordId).ExecuteCommandAsync();

            var now = DateTime.Now;
            var parameters = (dto.Params ?? new List<FaPressParamDto>())
                .Where(x => x.CPARAM_TYPE == "压板" || x.CPARAM_TYPE == "冷压")
                .Select(x => new TBL_FA_PRESS_PARAM
                {
                    CID = YitIdHelper.NextId(),
                    CRECORD_ID = recordId,
                    CPARAM_TYPE = x.CPARAM_TYPE,
                    CSTEP_NO = x.CSTEP_NO,
                    CTEMP = x.CTEMP?.Trim(),
                    CPRESSURE = x.CPRESSURE?.Trim(),
                    CTIME = x.CTIME?.Trim(),
                    CSTATE = "A",
                    CUSER_CREATED = user.Account,
                    CDATETIME_CREATED = now,
                    CUSER_MODIFIED = user.Account,
                    CDATETIME_MODIFIED = now
                }).ToList();
            if (parameters.Count > 0) await _db.Insertable(parameters).ExecuteCommandAsync();

            var ppList = (dto.PpList ?? new List<FaPressPpDto>()).Take(3).Select(x => new TBL_FA_PRESS_PP
            {
                CID = YitIdHelper.NextId(),
                CRECORD_ID = recordId,
                CSEQ = x.CSEQ,
                CTYPE = x.CTYPE?.Trim(),
                CVENDOR = x.CVENDOR?.Trim(),
                CRC = x.CRC?.Trim(),
                CRF = x.CRF?.Trim(),
                CGT = x.CGT?.Trim(),
                CSTATE = "A",
                CUSER_CREATED = user.Account,
                CDATETIME_CREATED = now,
                CUSER_MODIFIED = user.Account,
                CDATETIME_MODIFIED = now
            }).ToList();
            if (ppList.Count > 0) await _db.Insertable(ppList).ExecuteCommandAsync();

            foreach (var target in dto.Targets ?? new List<FaPressTargetDto>())
            {
                var numbers = (target.Values ?? new List<FaPressTargetValueDto>()).Select(x => x.CVALUE);
                var header = new TBL_FA_PRESS_TARGET
                {
                    CID = YitIdHelper.NextId(),
                    CRECORD_ID = recordId,
                    CITEM_NAME = target.CITEM_NAME,
                    CTHEORY = target.CTHEORY?.Trim(),
                    CTOLERANCE = target.CTOLERANCE?.Trim(),
                    CAVERAGE = Average(numbers),
                    CSTATE = "A",
                    CUSER_CREATED = user.Account,
                    CDATETIME_CREATED = now,
                    CUSER_MODIFIED = user.Account,
                    CDATETIME_MODIFIED = now
                };
                await _db.Insertable(header).ExecuteCommandAsync();
                var values = (target.Values ?? new List<FaPressTargetValueDto>())
                    .Where(x => x.CROW is >= 1 and <= 2 && x.CCOL is >= 1 and <= 6)
                    .Select(x => new TBL_FA_PRESS_TARGET_VALUE
                    {
                        CID = YitIdHelper.NextId(),
                        CTARGET_ID = header.CID,
                        CRECORD_ID = recordId,
                        CROW = x.CROW,
                        CCOL = x.CCOL,
                        CVALUE = x.CVALUE?.Trim(),
                        CSTATE = "A",
                        CUSER_CREATED = user.Account,
                        CDATETIME_CREATED = now,
                        CUSER_MODIFIED = user.Account,
                        CDATETIME_MODIFIED = now
                    }).ToList();
                if (values.Count > 0) await _db.Insertable(values).ExecuteCommandAsync();
            }
        }

        /// <summary>退回点之后的签名和审核结论清掉。测量值、程序和图片保留。</summary>
        private static void ClearAfter(TBL_FA_PRESS_RECORD record, string returnNode)
        {
            var index = Array.IndexOf(Nodes, returnNode);
            if (index < 1)
            {
                record.CMEDIUM_SIGN = null;
                record.CMEDIUM_SIGN_TIME = null;
            }
            if (index < 2)
            {
                record.CMEDIUM_CONFIRM_SIGN = null;
                record.CMEDIUM_CONFIRM_TIME = null;
            }
            if (index < 3)
            {
                record.CPROCESS_SIGN = null;
                record.CPROCESS_SIGN_TIME = null;
            }
            if (index < 4)
            {
                record.CRELIABILITY_SIGN = null;
                record.CRELIABILITY_SIGN_TIME = null;
            }
            if (index < 5)
            {
                record.CPD_MAN = null;
                record.CPD_TIME = null;
                record.CPD_RESULT = null;
                record.CPD_REMARK = null;
            }
            if (index < 6)
            {
                record.CTD_MAN = null;
                record.CTD_TIME = null;
                record.CTD_RESULT = null;
                record.CTD_REMARK = null;
            }
            record.CQD_MAN = null;
            record.CQD_TIME = null;
            record.CQD_RESULT = null;
            record.CQD_REMARK = null;
            record.CIS_FINISH = 0;
            record.CFINISH_TIME = null;
        }

        /// <summary>驳回时把当前审核栏记成驳回，方便导出看到是谁退回的。</summary>
        private static void MarkReject(TBL_FA_PRESS_RECORD record, string node, FaPressUserDto user, string? remark)
        {
            var now = DateTime.Now;
            switch (node)
            {
                case "生产部审核":
                    record.CPD_MAN = user.DisplayName;
                    record.CPD_TIME = now;
                    record.CPD_RESULT = "驳回";
                    record.CPD_REMARK = remark;
                    break;
                case "工艺部审核":
                    record.CTD_MAN = user.DisplayName;
                    record.CTD_TIME = now;
                    record.CTD_RESULT = "驳回";
                    record.CTD_REMARK = remark;
                    break;
                case "品质部审核":
                    record.CQD_MAN = user.DisplayName;
                    record.CQD_TIME = now;
                    record.CQD_RESULT = "驳回";
                    record.CQD_REMARK = remark;
                    break;
            }
        }

        private async Task AddLogAsync(long recordId, string node, string action, string? toNode, FaPressUserDto user, string? remark)
        {
            var now = DateTime.Now;
            await _db.Insertable(new TBL_FA_PRESS_LOG
            {
                CID = YitIdHelper.NextId(),
                CRECORD_ID = recordId,
                CNODE_NAME = node,
                CACTION_TYPE = action,
                CTO_NODE = toNode,
                CACTOR_ACCOUNT = user.Account,
                CACTOR_NAME = user.DisplayName,
                CACTION_TIME = now,
                CREMARK = remark,
                CSTATE = "A",
                CUSER_CREATED = user.Account,
                CDATETIME_CREATED = now,
                CUSER_MODIFIED = user.Account,
                CDATETIME_MODIFIED = now
            }).ExecuteCommandAsync();
        }

        private static TBL_FA_PRESS_RECORD NewRecord(FaPressUserDto user)
        {
            var now = DateTime.Now;
            return new TBL_FA_PRESS_RECORD
            {
                CID = YitIdHelper.NextId(),
                CSTATE = "A",
                CIS_FINISH = 0,
                CUSER_CREATED = user.Account,
                CDATETIME_CREATED = now,
                CUSER_MODIFIED = user.Account,
                CDATETIME_MODIFIED = now
            };
        }

        private static FaPressDetailDto MapDetail(TBL_FA_PRESS_RECORD record)
        {
            return new FaPressDetailDto
            {
                CID = record.CID,
                CBILL_NO = record.CBILL_NO,
                CITEM_NO = record.CITEM_NO,
                CITEM_VERSION = record.CITEM_VERSION,
                CFA_NO = record.CFA_NO,
                CFA_DATE = record.CFA_DATE,
                CPNL_QTY = record.CPNL_QTY,
                CSTACK_QTY = record.CSTACK_QTY,
                CBOARD_VENDOR_SPEC = record.CBOARD_VENDOR_SPEC,
                CKRAFT_QTY = record.CKRAFT_QTY,
                CLAYERUP_TYPE = record.CLAYERUP_TYPE,
                CSTRUCTURE_PATH = record.CSTRUCTURE_PATH,
                CSTRUCTURE_URL = record.CSTRUCTURE_URL,
                CMEDIUM_REQUIRE = record.CMEDIUM_REQUIRE,
                CMEDIUM_A1 = record.CMEDIUM_A1,
                CMEDIUM_B1 = record.CMEDIUM_B1,
                CMEDIUM_A2 = record.CMEDIUM_A2,
                CMEDIUM_B2 = record.CMEDIUM_B2,
                CMEDIUM_A3 = record.CMEDIUM_A3,
                CMEDIUM_B3 = record.CMEDIUM_B3,
                CMEDIUM_A4 = record.CMEDIUM_A4,
                CMEDIUM_B4 = record.CMEDIUM_B4,
                CMEDIUM_A5 = record.CMEDIUM_A5,
                CMEDIUM_B5 = record.CMEDIUM_B5,
                CMEDIUM_A6 = record.CMEDIUM_A6,
                CMEDIUM_B6 = record.CMEDIUM_B6,
                CPRESS_REQUIRE = record.CPRESS_REQUIRE,
                CPRESS_A1 = record.CPRESS_A1,
                CPRESS_B1 = record.CPRESS_B1,
                CPRESS_A2 = record.CPRESS_A2,
                CPRESS_B2 = record.CPRESS_B2,
                CPRESS_A3 = record.CPRESS_A3,
                CPRESS_B3 = record.CPRESS_B3,
                CPRESS_A4 = record.CPRESS_A4,
                CPRESS_B4 = record.CPRESS_B4,
                CPRESS_A5 = record.CPRESS_A5,
                CPRESS_B5 = record.CPRESS_B5,
                CPRESS_A6 = record.CPRESS_A6,
                CPRESS_B6 = record.CPRESS_B6,
                CPRESS_SIGN = record.CPRESS_SIGN,
                CPRESS_SIGN_TIME = record.CPRESS_SIGN_TIME,
                CMEDIUM_SIGN = record.CMEDIUM_SIGN,
                CMEDIUM_SIGN_TIME = record.CMEDIUM_SIGN_TIME,
                CMEDIUM_CONFIRM_SIGN = record.CMEDIUM_CONFIRM_SIGN,
                CMEDIUM_CONFIRM_TIME = record.CMEDIUM_CONFIRM_TIME,
                CPROGRAM_NO = record.CPROGRAM_NO,
                CPROCESS_SIGN = record.CPROCESS_SIGN,
                CPROCESS_SIGN_TIME = record.CPROCESS_SIGN_TIME,
                CRELIABILITY = record.CRELIABILITY,
                CRELIABILITY_SIGN = record.CRELIABILITY_SIGN,
                CRELIABILITY_SIGN_TIME = record.CRELIABILITY_SIGN_TIME,
                CRESULT = record.CRESULT,
                CPD_MAN = record.CPD_MAN,
                CPD_TIME = record.CPD_TIME,
                CPD_RESULT = record.CPD_RESULT,
                CPD_REMARK = record.CPD_REMARK,
                CTD_MAN = record.CTD_MAN,
                CTD_TIME = record.CTD_TIME,
                CTD_RESULT = record.CTD_RESULT,
                CTD_REMARK = record.CTD_REMARK,
                CQD_MAN = record.CQD_MAN,
                CQD_TIME = record.CQD_TIME,
                CQD_RESULT = record.CQD_RESULT,
                CQD_REMARK = record.CQD_REMARK,
                CAPPLICANT_ACCOUNT = record.CAPPLICANT_ACCOUNT,
                CAPPLICANT_NAME = record.CAPPLICANT_NAME,
                CAPPLICANT_TIME = record.CAPPLICANT_TIME,
                CCURR_NODE = record.CCURR_NODE,
                CIS_FINISH = record.CIS_FINISH,
                CFINISH_TIME = record.CFINISH_TIME
            };
        }

        private static bool HasAny(params string?[] values)
        {
            return values.Any(x => !string.IsNullOrWhiteSpace(x));
        }

        /// <summary>只对能转成数字的实测值求平均。文字公差不参与计算。</summary>
        private static string Average(IEnumerable<string?> values)
        {
            var numbers = new List<decimal>();
            foreach (var value in values)
            {
                if (string.IsNullOrWhiteSpace(value)) continue;
                if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var number)
                    || decimal.TryParse(value, out number))
                {
                    numbers.Add(number);
                }
            }
            if (numbers.Count == 0) return "";
            return (numbers.Sum() / numbers.Count).ToString("0.####");
        }
    }
}
