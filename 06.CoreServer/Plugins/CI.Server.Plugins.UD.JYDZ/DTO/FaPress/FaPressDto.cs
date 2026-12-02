namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    /// <summary>
    /// 当前操作人。账号用于权限和数据范围，姓名写入签名。
    /// </summary>
    public class FaPressUserDto
    {
        /// <summary>登录账号</summary>
        public string Account { get; set; } = string.Empty;

        /// <summary>显示姓名</summary>
        public string DisplayName { get; set; } = string.Empty;
    }

    /// <summary>
    /// 列表查询条件。发起、审批、查询三个页面共用。
    /// </summary>
    public class FaPressQueryDto
    {
        /// <summary>开始日期，按表单日期筛选</summary>
        public DateTime? StartTime { get; set; }

        /// <summary>结束日期，查询时包含当天</summary>
        public DateTime? EndTime { get; set; }

        /// <summary>完成情况：0 未完成，1 已完成，2 或空为全部</summary>
        public string? FinishStatus { get; set; }

        /// <summary>料号，模糊匹配</summary>
        public string? ItemNo { get; set; }

        /// <summary>FA型号，模糊匹配</summary>
        public string? FaNo { get; set; }

        /// <summary>发起人姓名，模糊匹配</summary>
        public string? ApplyName { get; set; }

        /// <summary>当前环节，精确匹配</summary>
        public string? CurrNode { get; set; }

        /// <summary>页码，从 1 开始</summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>每页条数</summary>
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// 列表行。只返回台账需要的字段，明细另查。
    /// </summary>
    public class FaPressListDto
    {
        /// <summary>主键</summary>
        public long CID { get; set; }
        /// <summary>单据编号</summary>
        public string? CBILL_NO { get; set; }
        /// <summary>料号</summary>
        public string? CITEM_NO { get; set; }
        /// <summary>FA型号</summary>
        public string? CFA_NO { get; set; }
        /// <summary>表单日期</summary>
        public DateTime? CFA_DATE { get; set; }
        /// <summary>发起人</summary>
        public string? CAPPLICANT_NAME { get; set; }
        /// <summary>发起时间</summary>
        public DateTime? CAPPLICANT_TIME { get; set; }
        /// <summary>当前环节</summary>
        public string? CCURR_NODE { get; set; }
        /// <summary>是否完成：0 未完成，1 已完成</summary>
        public int CIS_FINISH { get; set; }
        /// <summary>结论：ACC / REJ</summary>
        public string? CRESULT { get; set; }
        /// <summary>压板程序号</summary>
        public string? CPROGRAM_NO { get; set; }
    }

    /// <summary>
    /// 制作记录保存和明细。字段与主表一致，子表随明细一起提交。
    /// </summary>
    public class FaPressSaveDto
    {
        /// <summary>主键，新增时为 0</summary>
        public long CID { get; set; }
        /// <summary>true 表示提交并流入下一环节，false 只保存草稿</summary>
        public bool Submit { get; set; }
        /// <summary>单据编号</summary>
        public string? CBILL_NO { get; set; }
        /// <summary>料号</summary>
        public string? CITEM_NO { get; set; }
        /// <summary>料号版本</summary>
        public string? CITEM_VERSION { get; set; }
        /// <summary>FA型号</summary>
        public string? CFA_NO { get; set; }
        /// <summary>表单日期</summary>
        public DateTime? CFA_DATE { get; set; }
        /// <summary>排版块数</summary>
        public string? CPNL_QTY { get; set; }
        /// <summary>层数</summary>
        public string? CSTACK_QTY { get; set; }
        /// <summary>板料供货商及规格</summary>
        public string? CBOARD_VENDOR_SPEC { get; set; }
        /// <summary>牛皮纸张数</summary>
        public string? CKRAFT_QTY { get; set; }
        /// <summary>排版方式</summary>
        public string? CLAYERUP_TYPE { get; set; }
        /// <summary>压板结构图片相对路径</summary>
        public string? CSTRUCTURE_PATH { get; set; }
        /// <summary>压板结构图片地址</summary>
        public string? CSTRUCTURE_URL { get; set; }
        /// <summary>介质厚度 MI 要求</summary>
        public string? CMEDIUM_REQUIRE { get; set; }
        /// <summary>介质厚度序号1左侧实测</summary>
        public string? CMEDIUM_A1 { get; set; }
        /// <summary>介质厚度序号1右侧实测</summary>
        public string? CMEDIUM_B1 { get; set; }
        /// <summary>介质厚度序号2左侧实测</summary>
        public string? CMEDIUM_A2 { get; set; }
        /// <summary>介质厚度序号2右侧实测</summary>
        public string? CMEDIUM_B2 { get; set; }
        /// <summary>介质厚度序号3左侧实测</summary>
        public string? CMEDIUM_A3 { get; set; }
        /// <summary>介质厚度序号3右侧实测</summary>
        public string? CMEDIUM_B3 { get; set; }
        /// <summary>介质厚度序号4左侧实测</summary>
        public string? CMEDIUM_A4 { get; set; }
        /// <summary>介质厚度序号4右侧实测</summary>
        public string? CMEDIUM_B4 { get; set; }
        /// <summary>介质厚度序号5左侧实测</summary>
        public string? CMEDIUM_A5 { get; set; }
        /// <summary>介质厚度序号5右侧实测</summary>
        public string? CMEDIUM_B5 { get; set; }
        /// <summary>介质厚度序号6左侧实测</summary>
        public string? CMEDIUM_A6 { get; set; }
        /// <summary>介质厚度序号6右侧实测</summary>
        public string? CMEDIUM_B6 { get; set; }
        /// <summary>压板厚度 MI 要求</summary>
        public string? CPRESS_REQUIRE { get; set; }
        /// <summary>压板厚度序号1左侧实测</summary>
        public string? CPRESS_A1 { get; set; }
        /// <summary>压板厚度序号1右侧实测</summary>
        public string? CPRESS_B1 { get; set; }
        /// <summary>压板厚度序号2左侧实测</summary>
        public string? CPRESS_A2 { get; set; }
        /// <summary>压板厚度序号2右侧实测</summary>
        public string? CPRESS_B2 { get; set; }
        /// <summary>压板厚度序号3左侧实测</summary>
        public string? CPRESS_A3 { get; set; }
        /// <summary>压板厚度序号3右侧实测</summary>
        public string? CPRESS_B3 { get; set; }
        /// <summary>压板厚度序号4左侧实测</summary>
        public string? CPRESS_A4 { get; set; }
        /// <summary>压板厚度序号4右侧实测</summary>
        public string? CPRESS_B4 { get; set; }
        /// <summary>压板厚度序号5左侧实测</summary>
        public string? CPRESS_A5 { get; set; }
        /// <summary>压板厚度序号5右侧实测</summary>
        public string? CPRESS_B5 { get; set; }
        /// <summary>压板厚度序号6左侧实测</summary>
        public string? CPRESS_A6 { get; set; }
        /// <summary>压板厚度序号6右侧实测</summary>
        public string? CPRESS_B6 { get; set; }
        /// <summary>压板程序号</summary>
        public string? CPROGRAM_NO { get; set; }
        /// <summary>可靠性及外观：无 / 有</summary>
        public string? CRELIABILITY { get; set; }
        /// <summary>结论：ACC / REJ</summary>
        public string? CRESULT { get; set; }
        /// <summary>审核意见，经理节点使用</summary>
        public string? CREMARK { get; set; }
        /// <summary>驳回目标环节</summary>
        public string? CRETURN_NODE { get; set; }
        /// <summary>当前环节，服务端以数据库为准，此字段只用于并发校验</summary>
        public string? CCURR_NODE { get; set; }
        /// <summary>压板参数，含 15 段和冷压</summary>
        public List<FaPressParamDto> Params { get; set; } = new();
        /// <summary>半固化片，三行</summary>
        public List<FaPressPpDto> PpList { get; set; } = new();
        /// <summary>靶位距，长边和短边</summary>
        public List<FaPressTargetDto> Targets { get; set; } = new();
    }

    /// <summary>
    /// 明细。在保存对象上增加签名、审核和流转信息，供页面展示。
    /// </summary>
    public class FaPressDetailDto : FaPressSaveDto
    {
        /// <summary>压板厚度签名</summary>
        public string? CPRESS_SIGN { get; set; }
        /// <summary>压板厚度签名时间</summary>
        public DateTime? CPRESS_SIGN_TIME { get; set; }
        /// <summary>介质厚度签名</summary>
        public string? CMEDIUM_SIGN { get; set; }
        /// <summary>介质厚度签名时间</summary>
        public DateTime? CMEDIUM_SIGN_TIME { get; set; }
        /// <summary>介质厚度确认签名</summary>
        public string? CMEDIUM_CONFIRM_SIGN { get; set; }
        /// <summary>介质厚度确认时间</summary>
        public DateTime? CMEDIUM_CONFIRM_TIME { get; set; }
        /// <summary>工艺签名</summary>
        public string? CPROCESS_SIGN { get; set; }
        /// <summary>工艺签名时间</summary>
        public DateTime? CPROCESS_SIGN_TIME { get; set; }
        /// <summary>可靠性签名</summary>
        public string? CRELIABILITY_SIGN { get; set; }
        /// <summary>可靠性签名时间</summary>
        public DateTime? CRELIABILITY_SIGN_TIME { get; set; }
        /// <summary>生产部审核人</summary>
        public string? CPD_MAN { get; set; }
        /// <summary>生产部审核时间</summary>
        public DateTime? CPD_TIME { get; set; }
        /// <summary>生产部审核结果</summary>
        public string? CPD_RESULT { get; set; }
        /// <summary>生产部审核意见</summary>
        public string? CPD_REMARK { get; set; }
        /// <summary>工艺部审核人</summary>
        public string? CTD_MAN { get; set; }
        /// <summary>工艺部审核时间</summary>
        public DateTime? CTD_TIME { get; set; }
        /// <summary>工艺部审核结果</summary>
        public string? CTD_RESULT { get; set; }
        /// <summary>工艺部审核意见</summary>
        public string? CTD_REMARK { get; set; }
        /// <summary>品质部审核人</summary>
        public string? CQD_MAN { get; set; }
        /// <summary>品质部审核时间</summary>
        public DateTime? CQD_TIME { get; set; }
        /// <summary>品质部审核结果</summary>
        public string? CQD_RESULT { get; set; }
        /// <summary>品质部审核意见</summary>
        public string? CQD_REMARK { get; set; }
        /// <summary>发起人工号</summary>
        public string? CAPPLICANT_ACCOUNT { get; set; }
        /// <summary>发起人姓名</summary>
        public string? CAPPLICANT_NAME { get; set; }
        /// <summary>发起时间</summary>
        public DateTime? CAPPLICANT_TIME { get; set; }
        /// <summary>是否完成</summary>
        public int CIS_FINISH { get; set; }
        /// <summary>完成时间</summary>
        public DateTime? CFINISH_TIME { get; set; }
        /// <summary>流转记录</summary>
        public List<FaPressLogDto> Logs { get; set; } = new();
    }

    /// <summary>压板参数行</summary>
    public class FaPressParamDto
    {
        /// <summary>参数类型：压板 / 冷压</summary>
        public string? CPARAM_TYPE { get; set; }
        /// <summary>步骤号</summary>
        public int CSTEP_NO { get; set; }
        /// <summary>温度</summary>
        public string? CTEMP { get; set; }
        /// <summary>压力</summary>
        public string? CPRESSURE { get; set; }
        /// <summary>时间</summary>
        public string? CTIME { get; set; }
    }

    /// <summary>半固化片行</summary>
    public class FaPressPpDto
    {
        /// <summary>行号</summary>
        public int CSEQ { get; set; }
        /// <summary>型号</summary>
        public string? CTYPE { get; set; }
        /// <summary>供应商</summary>
        public string? CVENDOR { get; set; }
        /// <summary>R/C</summary>
        public string? CRC { get; set; }
        /// <summary>R/F</summary>
        public string? CRF { get; set; }
        /// <summary>G/T</summary>
        public string? CGT { get; set; }
    }

    /// <summary>靶位距一个边</summary>
    public class FaPressTargetDto
    {
        /// <summary>长边或短边</summary>
        public string? CITEM_NAME { get; set; }
        /// <summary>理论值</summary>
        public string? CTHEORY { get; set; }
        /// <summary>公差</summary>
        public string? CTOLERANCE { get; set; }
        /// <summary>平均值</summary>
        public string? CAVERAGE { get; set; }
        /// <summary>实测格子</summary>
        public List<FaPressTargetValueDto> Values { get; set; } = new();
    }

    /// <summary>靶位距一个实测格</summary>
    public class FaPressTargetValueDto
    {
        /// <summary>行号，1 或 2</summary>
        public int CROW { get; set; }
        /// <summary>列号，1 到 6</summary>
        public int CCOL { get; set; }
        /// <summary>实测值</summary>
        public string? CVALUE { get; set; }
    }

    /// <summary>流转记录展示</summary>
    public class FaPressLogDto
    {
        /// <summary>环节</summary>
        public string? CNODE_NAME { get; set; }
        /// <summary>动作</summary>
        public string? CACTION_TYPE { get; set; }
        /// <summary>驳回到</summary>
        public string? CTO_NODE { get; set; }
        /// <summary>操作人</summary>
        public string? CACTOR_NAME { get; set; }
        /// <summary>操作时间</summary>
        public DateTime? CACTION_TIME { get; set; }
        /// <summary>意见</summary>
        public string? CREMARK { get; set; }
    }

    /// <summary>料号下拉项，发起时带出档案里已有的资料</summary>
    public class FaPressItemDto
    {
        /// <summary>料号主键</summary>
        public long CID { get; set; }
        /// <summary>料号</summary>
        public string? CITEM_NO { get; set; }
        /// <summary>版本</summary>
        public string? CITEM_VERSION { get; set; }
        /// <summary>名称</summary>
        public string? CITEM_NAME { get; set; }
        /// <summary>规格，页面填入板料供货商及规格，发起人再核对</summary>
        public string? CITEM_SPEC { get; set; }
        /// <summary>层数</summary>
        public int? CLAYER { get; set; }
    }

    /// <summary>压板程序及步骤</summary>
    public class FaPressProgramDto
    {
        /// <summary>程序主键</summary>
        public long CID { get; set; }
        /// <summary>程序号</summary>
        public string? CPROGRAM_NO { get; set; }
        /// <summary>程序名称</summary>
        public string? CPROGRAM_NAME { get; set; }
        /// <summary>步骤参数</summary>
        public List<FaPressParamDto> Params { get; set; } = new();
    }

    /// <summary>
    /// 从 ERP MI 带出的制作资料。只包含表上能对上的字段，查不到的字段留空。
    /// </summary>
    public class FaPressMiDto
    {
        /// <summary>FA型号，对应产品编号</summary>
        public string? CFA_NO { get; set; }
        /// <summary>版本</summary>
        public string? CITEM_VERSION { get; set; }
        /// <summary>排版块数</summary>
        public string? CPNL_QTY { get; set; }
        /// <summary>层数，取压合排版层数</summary>
        public string? CSTACK_QTY { get; set; }
        /// <summary>板料供货商及规格</summary>
        public string? CBOARD_VENDOR_SPEC { get; set; }
        /// <summary>介质厚度 MI 要求</summary>
        public string? CMEDIUM_REQUIRE { get; set; }
        /// <summary>压板厚度 MI 要求</summary>
        public string? CPRESS_REQUIRE { get; set; }
        /// <summary>压合程序号。温度、压力、时间不在 MI 参数里</summary>
        public string? CPROGRAM_NO { get; set; }
        /// <summary>半固化片。供应商、R/F、G/T 有值才填</summary>
        public List<FaPressPpDto> PpList { get; set; } = new();
        /// <summary>靶位距理论值。公差在 MI 里没有</summary>
        public List<FaPressTargetDto> Targets { get; set; } = new();
        /// <summary>层压叠层文字，给上传压板结构图时对照，不写入记录</summary>
        public List<string> StructureLines { get; set; } = new();
    }

    /// <summary>角色编码</summary>
    public class FaPressRoleDto
    {
        /// <summary>账号</summary>
        public string? CUSER_NAME { get; set; }
        /// <summary>角色编码</summary>
        public string? CROLE_CODE { get; set; }
        /// <summary>角色名称</summary>
        public string? CROLE_NAME { get; set; }
    }
}
