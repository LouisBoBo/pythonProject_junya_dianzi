namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警管理人员岗位名单
    /// </summary>
    [SugarTable("TBL_UD_DF_POSITION_USER")]
    public class TBL_UD_DF_POSITION_USER : ModelBase
    {
        /// <summary>
        /// 工厂ID
        /// </summary>
        public long? CFACTORY_ID { get; set; }
        /// <summary>
        /// 工厂编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CFACTORY_CODE { get; set; }
        /// <summary>
        /// 车间ID
        /// </summary>
        public long? CWORKSHOP_ID { get; set; }
        /// <summary>
        /// 车间编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CWORKSHOP_CODE { get; set; }
        /// <summary>
        /// 产线ID
        /// </summary>
        public long? CLINE_ID { get; set; }
        /// <summary>
        /// 产线编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CLINE_CODE { get; set; }
        /// <summary>
        /// 工序ID
        /// </summary>
        public long? CPROCESS_ID { get; set; }
        /// <summary>
        /// 工序编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_CODE { get; set; }
        /// <summary>
        /// 供应商ID
        /// </summary>
        public long? CSUPPLIER_ID { get; set; }
        /// <summary>
        /// 供应商编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CSUPPLIER_CODE { get; set; }
        /// <summary>
        /// 模块(0:SPC,1:中间品,2:成品,3:来料,4:设计产能,5:认证产能)
        /// </summary>
        public string CMODULE { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CDESC { get; set; }

        /// <summary>
        /// 模块名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMODULE_NAME { get; set; }
        /// <summary>
        /// 岗位人员明细
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_UD_DF_REGION> CDETAIL { get; set; }
        /// <summary>
        /// 岗位列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_UD_DF_POSITION_USER_LINK> CPOSITION_USER { get; set; }
    }
}
