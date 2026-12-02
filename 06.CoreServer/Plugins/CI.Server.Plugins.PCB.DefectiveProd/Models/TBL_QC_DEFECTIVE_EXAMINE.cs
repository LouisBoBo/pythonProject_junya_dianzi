using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 审批信息
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_EXAMINE")]
    public class TBL_QC_DEFECTIVE_EXAMINE : ModelBase
    {
	
        /// <summary>
        /// 关联不合格品处理单表
        /// </summary>
        public long CMAIN_ID { get; set; }
    	
        /// <summary>
        /// 处理节点id
        /// </summary>
        public long? CNODE_ID { get; set; }
    	
        /// <summary>
        /// 01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
        /// </summary>
        public string CKIND { get; set; }
    	
        /// <summary>
        /// 审批意见
        /// </summary>
        public string CCONTENT { get; set; }
    	
        /// <summary>
        /// 审批人
        /// </summary>
        public string CDEAL_MAN { get; set; }
    	
        /// <summary>
        /// 1:同意 2：退回
        /// </summary>
        public int CDEAL_RESULT { get; set; }

        /// <summary>
        /// 退回到节点
        /// </summary>
        public string CRETURN_TO_NODE_NAME { get; set; } = "";

    } 
}
