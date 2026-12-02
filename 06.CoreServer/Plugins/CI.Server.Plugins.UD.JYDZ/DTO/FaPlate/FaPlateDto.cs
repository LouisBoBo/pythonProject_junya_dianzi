namespace CI.Server.Plugins.UD.JYDZ.DTO.FaPlate
{
    /// <summary>
    /// 三个列表共用的查询条件。
    /// </summary>
    public class FaPlateQueryDto
    {
        /// <summary>申请开始日期，含当天。</summary>
        public DateTime? StartTime { get; set; }
        /// <summary>申请结束日期，查询时不含当天结束之后。</summary>
        public DateTime? EndTime { get; set; }
        /// <summary>2全部，0未完成，1已完成</summary>
        public string FinishStatus { get; set; }
        /// <summary>产品型号，模糊匹配。</summary>
        public string ItemNo { get; set; }
        /// <summary>单号，模糊匹配。</summary>
        public string BillNo { get; set; }
        /// <summary>客户名称，按主表名称模糊匹配，不按客户编码。</summary>
        public string CustomerCode { get; set; }
        /// <summary>申请人姓名，模糊匹配。</summary>
        public string ApplyName { get; set; }
        /// <summary>当前节点，精确匹配。</summary>
        public string CurrNode { get; set; }
        /// <summary>页码，从 1 开始。</summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>每页条数。</summary>
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// 列表行。
    /// </summary>
    public class FaPlateListDto
    {
        /// <summary>主键。</summary>
        public long CID { get; set; }
        /// <summary>单号，格式 FAyyyyMMdd 加 4 位流水。</summary>
        public string CBILL_NO { get; set; }
        /// <summary>产品型号。</summary>
        public string CITEM_NO { get; set; }
        /// <summary>产品版本。</summary>
        public string CITEM_VERSION { get; set; }
        /// <summary>客户名称。</summary>
        public string CCUSTOMER_NAME { get; set; }
        /// <summary>当前节点。</summary>
        public string CCURR_NODE { get; set; }
        /// <summary>申请人姓名。</summary>
        public string CAPPLICANT_NAME { get; set; }
        /// <summary>申请单位。</summary>
        public string CAPPLICANT_DEPT { get; set; }
        /// <summary>申请时间。</summary>
        public DateTime? CAPPLY_TIME { get; set; }
        /// <summary>未提交、流转中、已退回、已完成。</summary>
        public string CSTATUS { get; set; }
        /// <summary>0未完成，1已完成。</summary>
        public int CIS_FINISH { get; set; }
    }

    /// <summary>
    /// 保存、提交、办理时前端提交的表单。审核栏不从这里写入。
    /// </summary>
    public class FaPlateSaveDto
    {
        /// <summary>主键。新建时小于等于 0。</summary>
        public long CID { get; set; }
        /// <summary>true 提交并进入下一节点，false 只保存。</summary>
        public bool Submit { get; set; }
        /// <summary>办理意见。第六节备注用 CREMARK，两者分开。</summary>
        public string CDEAL_CONTENT { get; set; }
        /// <summary>线别，A、B 或 C。</summary>
        public string CLINE { get; set; }
        /// <summary>表头日期。</summary>
        public DateTime? CFA_DATE { get; set; }
        /// <summary>产品型号，对应料号。</summary>
        public string CITEM_NO { get; set; }
        /// <summary>产品版本。</summary>
        public string CITEM_VERSION { get; set; }
        /// <summary>客户名称，不存编码。</summary>
        public string CCUSTOMER_NAME { get; set; }
        /// <summary>表面处理。</summary>
        public string CSURFACE { get; set; }
        /// <summary>A 料或 B 料。</summary>
        public string CAB_TYPE { get; set; }
        /// <summary>生产板长，单位 mm，不含单位文字。</summary>
        public string CBOARD_LEN { get; set; }
        /// <summary>生产板宽，单位 mm，不含单位文字。</summary>
        public string CBOARD_WID { get; set; }
        /// <summary>最小菲林线宽，单位 mm，不含单位文字。</summary>
        public string CMIN_LINE_W { get; set; }
        /// <summary>最小菲林线距，单位 mm，不含单位文字。</summary>
        public string CMIN_LINE_S { get; set; }
        /// <summary>板厚，单位 mm，不含单位文字。</summary>
        public string CBOARD_THICK { get; set; }
        /// <summary>最小钻孔孔径，单位 mm，不含单位文字。</summary>
        public string CMIN_HOLE { get; set; }
        /// <summary>厚径比左边。</summary>
        public string CASPECT_L { get; set; }
        /// <summary>厚径比右边。</summary>
        public string CASPECT_R { get; set; }
        /// <summary>底铜厚度左，单位 OZ，不含单位文字。</summary>
        public string CBASE_CU1 { get; set; }
        /// <summary>底铜厚度右，单位 OZ，不含单位文字。</summary>
        public string CBASE_CU2 { get; set; }
        /// <summary>TL 面电镀面积百分比。</summary>
        public string CTL_PCT { get; set; }
        /// <summary>BL 面电镀面积百分比。</summary>
        public string CBL_PCT { get; set; }
        /// <summary>TL 面电镀面积，单位 ft²。</summary>
        public string CTL_FT { get; set; }
        /// <summary>BL 面电镀面积，单位 ft²。</summary>
        public string CBL_FT { get; set; }
        /// <summary>要求厚度，6 格：板电孔铜、板电表铜、图形镀铜孔壁、图形镀铜表面、图形镀锡孔壁、图形镀锡表面。单位 um。</summary>
        public List<string> Thick { get; set; }
        /// <summary>电流密度，6 格。板电是合并格，第 2 位空着。单位 ASF。</summary>
        public List<string> Asf { get; set; }
        /// <summary>电镀时间，6 格。板电是合并格，第 2 位空着。单位 min。</summary>
        public List<string> Minutes { get; set; }
        /// <summary>夹板方式，H 横夹，V 竖夹。</summary>
        public string CCLAMP { get; set; }
        /// <summary>数量，单位块/飞靶。</summary>
        public string CQTY { get; set; }
        /// <summary>是否夹边条，Y 是，N 否。</summary>
        public string CEDGE_BAR { get; set; }
        /// <summary>铜缸号。</summary>
        public string CTANK_NO { get; set; }
        /// <summary>制作人。</summary>
        public string CMAKER { get; set; }
        /// <summary>孔铜测厚仪，4 个位置各 9 个点。位置顺序为左、中、右、DIMM。单位 um。</summary>
        public List<List<string>> CuPoints { get; set; }
        /// <summary>切片数据，4 行，顺序为左、中、右、DIMM。</summary>
        public List<FaPlateSliceDto> Slice { get; set; }
        /// <summary>铜厚判定，对应左、中、右。</summary>
        public string CCU_JUDGE { get; set; }
        /// <summary>铜厚检测人，对应左、中、右。</summary>
        public string CCU_USER { get; set; }
        /// <summary>DIMM 行的判定。</summary>
        public string CCU_JUDGE_DIMM { get; set; }
        /// <summary>DIMM 行的检测人。</summary>
        public string CCU_USER_DIMM { get; set; }
        /// <summary>蚀刻后孔径测量，固定 6 行。</summary>
        public List<FaPlateHoleDto> Holes { get; set; }
        /// <summary>实际外观状况。</summary>
        public string CAPPEAR_ACTUAL { get; set; }
        /// <summary>要求线宽/线距。</summary>
        public string CREQ_LINE { get; set; }
        /// <summary>实际线宽/线距。</summary>
        public string CACT_LINE { get; set; }
        /// <summary>蚀刻检测结果判定。</summary>
        public string CETCH_RESULT { get; set; }
        /// <summary>蚀刻检测人，孔径一侧。</summary>
        public string CETCH_USER_LEFT { get; set; }
        /// <summary>蚀刻检测人，外观一侧。</summary>
        public string CETCH_USER_RIGHT { get; set; }
        /// <summary>第六节备注。</summary>
        public string CREMARK { get; set; }
    }

    /// <summary>
    /// 一个位置的切片数据。单位 um。
    /// </summary>
    public class FaPlateSliceDto
    {
        /// <summary>孔壁铜厚。</summary>
        public string WallCu { get; set; }
        /// <summary>表面铜厚。DIMM 行无此格。</summary>
        public string SurfCu { get; set; }
        /// <summary>孔壁锡厚。</summary>
        public string WallSn { get; set; }
        /// <summary>表面锡厚。DIMM 行无此格。</summary>
        public string SurfSn { get; set; }
    }

    /// <summary>
    /// 蚀刻后一行孔径测量。单位 mm。
    /// </summary>
    public class FaPlateHoleDto
    {
        /// <summary>孔径要求值。</summary>
        public string Require { get; set; }
        /// <summary>实际孔径。</summary>
        public string Actual { get; set; }
        /// <summary>结果判定。</summary>
        public string Result { get; set; }
    }

    /// <summary>
    /// 明细。在保存内容上补单据头、签名和流转记录。
    /// </summary>
    public class FaPlateDetailDto : FaPlateSaveDto
    {
        /// <summary>单号。</summary>
        public string CBILL_NO { get; set; }
        /// <summary>未提交、流转中、已退回、已完成。</summary>
        public string CSTATUS { get; set; }
        /// <summary>0未完成，1已完成。</summary>
        public int CIS_FINISH { get; set; }
        /// <summary>当前节点。</summary>
        public string CCURR_NODE { get; set; }
        /// <summary>申请人姓名。</summary>
        public string CAPPLICANT_NAME { get; set; }
        /// <summary>申请单位。</summary>
        public string CAPPLICANT_DEPT { get; set; }
        /// <summary>申请时间。</summary>
        public DateTime? CAPPLY_TIME { get; set; }
        /// <summary>审核签名。工艺工程师通过时写入，不由前端提交。</summary>
        public string CAUDITOR { get; set; }
        /// <summary>品质部确认签名。品质工程师通过时写入，不由前端提交。</summary>
        public string CQA { get; set; }
        /// <summary>流转记录，按时间从早到晚。</summary>
        public List<FaPlateLogDto> Logs { get; set; }
    }

    /// <summary>
    /// 一条流转记录。只记录已经发生的动作。
    /// </summary>
    public class FaPlateLogDto
    {
        /// <summary>办理环节。</summary>
        public string CNODE_NAME { get; set; }
        /// <summary>动作：保存、提交、通过、驳回。</summary>
        public string CACTION_TYPE { get; set; }
        /// <summary>流向。保存时为空，提交和通过为下一节点，驳回为退回节点。</summary>
        public string CTO_NODE { get; set; }
        /// <summary>操作人姓名。</summary>
        public string CACTOR_NAME { get; set; }
        /// <summary>操作时间。</summary>
        public DateTime? CACTION_TIME { get; set; }
        /// <summary>办理意见。</summary>
        public string CREMARK { get; set; }
    }

    /// <summary>
    /// 驳回请求。
    /// </summary>
    public class FaPlateRejectDto
    {
        /// <summary>单据主键。</summary>
        public long CID { get; set; }
        /// <summary>退回节点，必须在当前节点之前。</summary>
        public string CRETURN_NODE { get; set; }
        /// <summary>驳回意见，必填。</summary>
        public string CDEAL_CONTENT { get; set; }
    }

    /// <summary>
    /// MI 带出的客户。主表只保存名称。
    /// </summary>
    public class FaPlateCustomerDto
    {
        /// <summary>客户编码，只在带出时返回，不写入主表。</summary>
        public string CCUST_CODE { get; set; }
        /// <summary>客户名称。</summary>
        public string CCUSTOMER_NAME { get; set; }
    }

    /// <summary>
    /// 按产品型号和版本从 MI 对上的基本资料。
    /// </summary>
    public class FaPlateMiDto
    {
        /// <summary>表面处理。</summary>
        public string CSURFACE { get; set; }
        /// <summary>生产板长，不含单位。</summary>
        public string CBOARD_LEN { get; set; }
        /// <summary>生产板宽，不含单位。</summary>
        public string CBOARD_WID { get; set; }
        /// <summary>最小菲林线宽，不含单位。</summary>
        public string CMIN_LINE_W { get; set; }
        /// <summary>最小菲林线距，不含单位。</summary>
        public string CMIN_LINE_S { get; set; }
        /// <summary>板厚，不含单位。</summary>
        public string CBOARD_THICK { get; set; }
        /// <summary>最小钻孔孔径，不含单位。</summary>
        public string CMIN_HOLE { get; set; }
        /// <summary>底铜厚度左，不含单位。</summary>
        public string CBASE_CU1 { get; set; }
        /// <summary>底铜厚度右，不含单位。</summary>
        public string CBASE_CU2 { get; set; }
        /// <summary>TL 面电镀面积百分比。</summary>
        public string CTL_PCT { get; set; }
        /// <summary>BL 面电镀面积百分比。</summary>
        public string CBL_PCT { get; set; }
        /// <summary>TL 面电镀面积。</summary>
        public string CTL_FT { get; set; }
        /// <summary>BL 面电镀面积。</summary>
        public string CBL_FT { get; set; }
        /// <summary>要求厚度，6 格，顺序与保存时的 Thick 相同。</summary>
        public List<string> Thick { get; set; } = new List<string> { "", "", "", "", "", "" };
        /// <summary>该型号在 MI 中的客户列表。</summary>
        public List<FaPlateCustomerDto> Customers { get; set; } = new List<FaPlateCustomerDto>();
    }
}