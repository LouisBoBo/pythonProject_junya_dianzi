using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC.Models
{
    /// <summary>
    /// IQC记录表主表
    /// </summary>
    [SugarTable("TBL_IQC_INSPECTION_RECORD")]
    public class TBL_IQC_INSPECTION_RECORD : ModelBase
    {

        /// <summary>
        /// 
        /// </summary>
        public string? CINSPECT_CODE { get; set; }

        /// <summary>
        /// 物料
        /// </summary>
        public string? CMATERIAL { get; set; }

        /// <summary>
        /// 规格
        /// </summary>
        public string? CSPEC { get; set; }

        /// <summary>
        /// 来料日期
        /// </summary>
        public DateTime? CINCOMING_DATE { get; set; }

        /// <summary>
        /// 供应商
        /// </summary>
        public string? CSUPPLIER { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public string? CQUANTITY { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string? CBATCH_NO { get; set; }

        /// <summary>
        /// 检验时间
        /// </summary>
        public DateTime CINSPECT_TIME { get; set; }

        /// <summary>
        /// 检验人姓名
        /// </summary>
        public string CINSPECT_USER_NAME { get; set; }

        /// <summary>
        /// 0：不需要审核 1:待审核 2：已审核
        /// </summary>
        public int CSTATUS { get; set; }

        /// <summary>
        /// 审核人姓名
        /// </summary>
        public string? CAPPROVED_USER_NAME { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? CAPPROVED_TIME { get; set; }

        /// <summary>
        /// 处理结果：ACC/REJ
        /// </summary>
        public string? CRESULT { get; set; }

        /// <summary>
        /// 模板类型：0-PP通用,
        /// </summary>
        public string? CTEMPLATE_TYPE { get; set; }
        /// <summary>
        /// 检验温度
        /// </summary>
        public string? CTEMPERATURE { get; set; }
        /// <summary>
        /// 检验湿度
        /// </summary>
        public string CHUMIDITY { get; set; }
        /// <summary>
        /// 模板名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string TEMPLATE_NAME { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string STATUS { get; set; }
        /// <summary>
        /// 附件
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_IQC_ATTACHES> AttachList { get; set; }

    }
}
