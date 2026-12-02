namespace CI.Server.Plugins.PCB.Package
{
    public class LotModel
    {
        public string MachineCode { get; set; }

        public string OrderNo { get; set; }
    }

    public class LotInfo
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        public string ItemNO { get; set; }

        /// <summary>
        /// 周期
        /// </summary>
        public string DateCode { get; set; }

        /// <summary>
        /// 单片SET净重
        /// </summary>
        public decimal? SETWeight { get; set; }

        /// <summary>
        /// 板长
        /// </summary>
        public decimal? SetLength { get; set; }

        /// <summary>
        /// 板宽
        /// </summary>
        public decimal? SetWidth { get; set; }

        /// <summary>
        /// 板厚
        /// </summary>
        public decimal? SetThick { get; set; }

        /// <summary>
        /// 拼版数
        /// </summary>
        public int? PCSPerSET { get; set; }

        /// <summary>
        /// 包规
        /// </summary>
        public string PackSpec { get; set; }

        /// <summary>
        /// 计划数
        /// </summary>
        public int? PlanQty { get; set; }

        /// <summary>
        /// 客户编码
        /// </summary>
        public string CustomerCode { get; set; }

        /// <summary>
        /// 异常SET信息
        /// </summary>
        public List<ERRDetail>? ErrSETDetail { get; set; }
    }

    public class ERRDetail
    {
        /// <summary>
        /// 错误类型(重码/报废/Core叠反/其它)
        /// </summary>
        public string ErrType { get; set; }

        /// <summary>
        /// 异常SET条码
        /// </summary>
        public string SetBarcode { get; set; }
    }

    public class SETInfo
    {
        /// <summary>
        /// 机台编码
        /// </summary>
        public string MachineCode { get; set; }

        /// <summary>
        /// 当前工单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 当前产品型号
        /// </summary>
        public string ItemNo { get; set; }

        /// <summary>
        /// 周期
        /// </summary>
        public string DateCode { get; set; }

        /// <summary>
        /// 分拣叉位/分拣框
        /// </summary>
        public string Fail { get; set; }

        /// <summary>
        /// 好板数
        /// </summary>
        public int? PCS_OK { get; set; }

        /// <summary>
        /// 差板数
        /// </summary>
        public int? PCS_NG { get; set; }

        /// <summary>
        /// 身份标签ID
        /// </summary>
        public string SortingID { get; set; }

        /// <summary>
        /// 身份标签二维码内容
        /// </summary>
        public string SortingQRCode { get; set; }

        /// <summary>
        /// 分拣时间
        /// </summary>
        public DateTime? SortingTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string CORDER_NUMBER { get; set; }

        /// <summary>
        /// 当前堆的SET明细
        /// </summary>
        public List<string>? SETCodeList { get; set; }
    }

    /// <summary>
    /// 流程参数
    /// </summary>
    public class ERPParamDto
    {
        /// <summary>
        /// 流程配置ID
        /// </summary>
        public string PId { get; set; }
        /// <summary>
        /// 参数Id
        /// </summary>
        public string ParamId { get; set; }
        /// <summary>
        /// 参数名称
        /// </summary>
        public string ParamName { get; set; }
        /// <summary>
        /// 参数值
        /// </summary>
        public string ParamValue { get; set; }
        /// <summary>
        /// 单位名称
        /// </summary>
        public string ParamUnit { get; set; }
    }
}