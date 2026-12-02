using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 流程退回节点
    /// </summary>
    [SugarTable("TBL_QC_RETURN_NODE")]
    public class TBL_QC_RETURN_NODE : ModelBase
    {
	
        
    	
        /// <summary>
        /// 处理单ID
        /// </summary>
        public long CMAIN_ID { get; set; }

        /// <summary>
        /// 处理单ID
        /// </summary>
        public long CBILL_ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string CTO_NODE_NAME { get; set; } = "";

        /// <summary>
        /// 退回的节点用户
        /// </summary>
        public string CFROM_USER_NAME { get; set; }

        /// <summary>
        /// 退回的节点名称
        /// </summary>
        public string CFROM_NODE_NAME { get; set; }

        /// <summary>
        /// 退回的节点ID
        /// </summary>
        public long CFROM_NODE_ID { get; set; }

        public int CIS_DEAL { get; set; } = 1;

    } 
}
