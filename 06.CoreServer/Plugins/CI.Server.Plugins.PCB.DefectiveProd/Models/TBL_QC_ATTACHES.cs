using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_ATTACHES
    /// </summary>
    [SugarTable("TBL_QC_ATTACHES")]
    public class TBL_QC_ATTACHES : ModelBase
    {
	
        /// <summary>
        /// 业务，保存关联的表
        /// </summary>
        public string CTAB_NAME { get; set; }
    	
        /// <summary>
        /// 类别，表单的某个部分
        /// </summary>
        public string CKIND { get; set; }
    	
        /// <summary>
        /// 附件路径
        /// </summary>
        public string CPATH { get; set; }
    	
        /// <summary>
        /// 关联业务表
        /// </summary>
        public long CBID { get; set; }

        public long CMAIN_ID { get; set; }

    } 
}
