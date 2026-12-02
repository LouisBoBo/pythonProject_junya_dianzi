using CI.Server.Infrastructure;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_SPECIAL_FORM_NODE
    /// </summary>
    [SugarTable("TBL_QC_SPECIAL_FORM_NODE")]
    public class TBL_QC_SPECIAL_FORM_NODE : ModelBase
    {
	
        /// <summary>
        /// 关联特采单
        /// </summary>
        public long CHID { get; set; }

        public long CNODE_ID { get; set; } = 0;
        /// <summary>
        /// PZ：品质部 SC：生产部  GY:工艺部 JH:计划 GC：工程部 PZSH:品质售后 FGLD:分管领导
        /// </summary>
        public string CKIND { get; set; } = "";

        public string CKIND_NAME { get; set; } = "";

        /// <summary>
        /// 姓名
        /// </summary>
        public string CREAL_NAME { get; set; } = "";

        /// <summary>
        /// 处理结果
        /// </summary>
        public int CDEAL_RESULT { get; set; } = 0;

        /// <summary>
        /// 处理结果
        /// </summary>
        public string CDEAL_CONTENT { get; set; } = "";

	} 
}
