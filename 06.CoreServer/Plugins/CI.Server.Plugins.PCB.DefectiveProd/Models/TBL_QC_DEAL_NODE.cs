using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 流程环节节点
    /// </summary>
    [SugarTable("TBL_QC_DEAL_NODE")]
    public class TBL_QC_DEAL_NODE : ModelBase
    {
	
        /// <summary>
        /// 处理节点的名称
        /// </summary>
        public string CNAME { get; set; }
    	
        /// <summary>
        /// 角色ID
        /// </summary>
        public long CROLE_ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string ROLE_NAME { get; set; } = "";
    	
        /// <summary>
        /// 处理人ID
        /// </summary>
        public long CDEAL_MAN_ID { get; set; }
    	
        /// <summary>
        /// 处理人名称
        /// </summary>
        public string CDEAL_MAN { get; set; }
    	
        /// <summary>
        /// 处理时间
        /// </summary>
        public DateTime CDEAL_TIME { get; set; }

        /// <summary>
        /// 1：已处理 0：未处理
        /// </summary>
        public int CIS_DEAL { get; set; } = 0;

        /// <summary>
        /// 0:未处理 1：同意 2：退回 3：驳回
        /// </summary>
        public int CDEAL_RESULT { get; set; } = 0;

        public string CDEAL_USER_NAME { get; set; } = "";
        /// <summary>
        /// 处理意见
        /// </summary>
        public string CDEAL_CONTETNT { get; set; } = "";

        /// <summary>
        /// 处理单ID
        /// </summary>
        public long CMAIN_ID { get; set; }

        /// <summary>
        /// 1:表单处理 2：审批
        /// </summary>
        public int CKIND { get; set; } = 1;

        /// <summary>
        /// 只有当不合格品处理单为审批状态时，有用：01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理  07技术总监
        /// </summary>
        public string CEXAMINE_KIND { get; set; } = "00";

        /// <summary>
        /// 退回到节点
        /// </summary>
        public string CRETURN_TO_NODE_NAME { get; set; } = "";


        /// <summary>
        /// 附件标签
        /// </summary>
        public string CATTACH_TAG { get; set; } = "";

    } 
}
