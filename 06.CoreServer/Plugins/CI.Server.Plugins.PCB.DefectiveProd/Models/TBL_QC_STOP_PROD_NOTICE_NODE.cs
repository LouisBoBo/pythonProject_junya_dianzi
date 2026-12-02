using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_STOP_PROD_NOTICE_NODE
    /// </summary>
    [SugarTable("TBL_QC_STOP_PROD_NOTICE_NODE")]
    public class TBL_QC_STOP_PROD_NOTICE_NODE : ModelBase
    {
	
        /// <summary>
        /// 关联停产通知单
        /// </summary>
        public long CHID { get; set; }

        public long CNODE_ID { get; set; } = 0;

        /// <summary>
        /// 02：生产部  11:工艺部 06:设备 FGLD:分管领导 01：总经理
        /// </summary>
        public string CKIND { get; set; }
    	
        /// <summary>
        /// 姓名
        /// </summary>
        public string CREAL_NAME { get; set; }
    	
        /// <summary>
        /// 处理结果
        /// </summary>
        public int CDEAL_RESULT { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string CKIND_NAME { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string CDEAL_CONTENT { get; set; }
    	
    } 
}
