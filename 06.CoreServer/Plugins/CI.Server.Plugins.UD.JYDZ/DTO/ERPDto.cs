namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    /// <summary>
    /// ERP产品信息
    /// </summary>
    public class ERPProductDto
    {
        /// <summary>
        /// Lot号
        /// </summary>
        public string LotNo { get; set; }
        /// <summary>
        /// 产品Id
        /// </summary>
        public string PrId { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string PrNo { get; set; }

        /// <summary>
        /// 版本型号
        /// </summary>
        public string Ver { get; set; }
        /// <summary>
        /// 部件Id
        /// </summary>
        public string PartId { get; set; }

        /// <summary>
        /// 部件编号
        /// </summary>
        public string PartNo { get; set; }

        /// <summary>
        /// PNL数量
        /// </summary>
        public float PNLCount { get; set; }

        /// <summary>
        /// SET数量
        /// </summary>
        public float SETCount { get; set; }

        /// <summary>
        /// PCS数量
        /// </summary>
        public float PCSCount { get; set; }
        /// <summary>
        /// 工序编号
        /// </summary>
        public string PNo { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string PName { get; set; }
        /// <summary>
        /// 工序配置ID
        /// </summary>
        public string PId { get; set; }
        /// <summary>
        /// 工序顺序
        /// </summary>
        public int SortId { get; set; }
    }

    /// <summary>
    /// ERP工序
    /// </summary>
    public class ERPProcessDto
    {
        /// <summary>
        /// Lot号
        /// </summary>
        public string LotNo { get; set; }
        /// <summary>
        /// 产品(部件)编号
        /// </summary>
        public string PrNo { get; set; }
        /// <summary>
        /// 工序编号
        /// </summary>
        public string PNo { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string PName { get; set; }
        /// <summary>
        /// 工序配置ID
        /// </summary>
        public string PId { get; set; }
        /// <summary>
        /// 工序顺序
        /// </summary>
        public int SortId { get; set; }
    }

    /// <summary>
    /// MI信息
    /// </summary>
    public class ERPMIDto
    {
        /// <summary>
        /// 产品编号
        /// </summary>
        public string PrNo { get; set; }
        /// <summary>
        /// 版本型号
        /// </summary>
        public string Ver { get; set; }
        /// <summary>
        /// 产品部件编号
        /// </summary>
        public string PrPartNo { get; set; }
        /// <summary>
        /// 层数
        /// </summary>
        public string Layers { get; set; }
        /// <summary>
        /// 交货形式
        /// </summary>
        public string DeliveryForm { get; set; }
        /// <summary>
        /// 交货尺寸
        /// </summary>
        public string DeliverySize { get; set; }
        /// <summary>
        /// PCS/Sheet
        /// </summary>
        public string PCSSheet { get; set; }
        /// <summary>
        /// 工艺类型
        /// </summary>
        public string ProcessType { get; set; }
        /// <summary>
        /// 测试要求
        /// </summary>
        public string TestRequest { get; set; }
        /// <summary>
        /// 成型方法
        /// </summary>
        public string MoldingMethod { get; set; }
        /// <summary>
        /// 阻焊颜色
        /// </summary>
        public string SolderMaskColor { get; set; }
        /// <summary>
        /// 字符颜色
        /// </summary>
        public string CharacterColor { get; set; }
        /// <summary>
        /// 成品厚度
        /// </summary>
        public string ProductThickness { get; set; }
        /// <summary>
        /// 外层铜厚
        /// </summary>
        public string OuterThickness { get; set; }
        /// <summary>
        /// 内层铜厚
        /// </summary>
        public string InnerThickness { get; set; }
        /// <summary>
        /// 接受叉板数
        /// </summary>
        public string ForkSetQty { get; set; }
        /// <summary>
        /// 基材要求
        /// </summary>
        public string BasicRequest { get; set; }
        /// <summary>
        /// 包装要求
        /// </summary>
        public string PackageRequest { get; set; }
        /// <summary>
        /// 报告内附件
        /// </summary>
        public string ReportAttachment { get; set; }
        /// <summary>
        /// ERP全局参数
        /// </summary>
        public List<ERPParamDto> GlobalParamList = new List<ERPParamDto>();
        /// <summary>
        /// 流程
        /// </summary>
        public List<ERPProcessDetailDto> ProcessList = new List<ERPProcessDetailDto>();
    }

    /// <summary>
    /// 产品流程设置清单明细
    /// </summary>
    public class ERPProcessDetailDto
    {
        /// <summary>
        /// 流程配置ID
        /// </summary>
        public string PId { get; set; }
        /// <summary>
        /// 工序编号
        /// </summary>
        public string PNo { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string PName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 流程参数
        /// </summary>
        public List<ERPParamDto> ParamList = new List<ERPParamDto>();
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


    public class ERPBoxCustomerDto
    {
        /// <summary>
        /// 产品名称
        /// </summary>
        public string CUSTOMER_PART_NUMBER { get; set; }


        /// <summary>
        /// 版本
        /// </summary>
        public string CP_REV { get; set; }


        /// <summary>
        /// 环保
        /// </summary>
        public string GREEN_DESC { get; set; }


        /// <summary>
        /// 环保标志
        /// </summary>
        public string GREEN_FLAG { get; set; }


        /// <summary>
        /// 客户编码
        /// </summary>
        public string CUST_CODE { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CUSTOMER_NAME { get; set; }


        /// <summary>
        /// 客户简称
        /// </summary>
        public string ABBR_NAME { get; set; }


        /// <summary>
        /// 客户型号
        /// </summary>
        public string Customer_Part_Desc { get; set; }



        /// <summary>
        ///客户料号
        /// </summary>
        public string Customer_Matl_Desc { get; set; }
    }


    /// <summary>
    /// ERPLOT黑名单
    /// </summary>
    public class ERPLotBlackListDto
    {
        public string Guid { get; set; }
        public string CrUser { get; set; }
        public string CrName { get; set; }
        public DateTime? CrTime { get; set; }
        public string LastUpUser { get; set; }
        public string LastUpName { get; set; }
        public DateTime? LastUpTime { get; set; }

        /// <summary>
        /// LOT工单号
        /// </summary>
        public string LotNo { get; set; }


        /// <summary>
        /// 产品流程编号
        /// </summary>
        public string PNo { get; set; }


        /// <summary>
        /// 是否解禁
        /// </summary>
        public int IsValid { get; set; }


        /// <summary>
        /// 产品编号
        /// </summary>
        public string PrNo { get; set; }


        /// <summary>
        /// 版本
        /// </summary>
        public string Ver { get; set; }


        /// <summary>
        /// PNL数量
        /// </summary>
        public int PNLQty { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

    }
}
