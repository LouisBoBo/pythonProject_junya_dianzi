using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC.Models
{
    /// <summary>
    /// IQC记录详情表(通用)
    /// </summary>
    [SugarTable("TBL_IQC_INSPECTION_RECORD_ITEM")]
    public class TBL_IQC_INSPECTION_RECORD_ITEM : ModelBase
    {

        /// <summary>
        /// 
        /// </summary>
        public string? CINSPECT_CODE { get; set; }

        /// <summary>
        /// 检查项目
        /// </summary>
        public string? CINSPECTION_ITEM { get; set; }

        /// <summary>
        /// 检验规格
        /// </summary>
        public string? CSPECIFICATION { get; set; }

        /// <summary>
        /// 抽样数量
        /// </summary>
        public string? CSAMPLE_SIZE { get; set; }

        /// <summary>
        /// 检验结果：OK/NG
        /// </summary>
        public string? CRESULT { get; set; }

        /// <summary>
        /// 合格
        /// </summary>
        public string? CQUALIFIED { get; set; }

        /// <summary>
        /// 不合格
        /// </summary>
        public string? UNCQUALIFIED { get; set; }

        /// <summary>
        /// 检验仪器设备名称
        /// </summary>
        public string? CTEST_EQUIPMENT { get; set; }

        /// <summary>
        /// 检验记录CID
        /// </summary>
        public long? CRECORD_CID { get; set; }

        /// <summary>
        /// 检验日期
        /// </summary>
        public DateTime? CINSPECT_DATE { get; set; }
        /// <summary>
        /// 不合格率
        /// </summary>
        public string CUCONFORMITY_RATE { get; set; }

    }
}
