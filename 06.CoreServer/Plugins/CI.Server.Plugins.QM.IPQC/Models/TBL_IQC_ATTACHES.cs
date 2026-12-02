using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC.Models
{  
    /// <summary>
    /// IQC附件表
    /// </summary>
    [SugarTable("TBL_IQC_ATTACHES")]
    public class TBL_IQC_ATTACHES : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public long? CORG_CODE { get; set; }
    	
        /// <summary>
        /// 业务，保存关联的表
        /// </summary>
        public string? CTAB_NAME { get; set; }
    	
        /// <summary>
        /// 类别，表单的某个部分
        /// </summary>
        public string? CKIND { get; set; }
    	
        /// <summary>
        /// 附件路径
        /// </summary>
        public string CPATH { get; set; }
    	
        /// <summary>
        /// 关联业务表
        /// </summary>
        public long CBID { get; set; }
    	
        /// <summary>
        /// 关联处理单表
        /// </summary>
        public long? CMAIN_ID { get; set; }
    	
    } 
}
