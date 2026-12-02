using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_REWORK_NODE
    /// </summary>
    [SugarTable("TBL_QC_REWORK_NODE")]
    public class TBL_QC_REWORK_NODE : ModelBase
    {
	
        /// <summary>
        /// 关联返工表
        /// </summary>
        public long CHID { get; set; }
    	
        /// <summary>
        /// GY：工艺 GY_APPR：工艺审批 PZ_APPR:品质审批 CTO_APPR:技术总监 JH_SIGN：计划会审 SC_SIGN:生产会签 PTO_SIGN:生产总监会签
        /// </summary>
        public string CKIND { get; set; }
    	
        /// <summary>
        /// 姓名
        /// </summary>
        public string CREAL_NAME { get; set; }
    	
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime CFINISH_TIME { get; set; }

        public string CDEAL_RESULT { get; set; }

        public string CCONTENT { get; set; }
    } 
}
