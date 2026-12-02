using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_REWORK_RECORD
    /// </summary>
    [SugarTable("TBL_QC_REWORK_RECORD")]
    public class TBL_QC_REWORK_RECORD : ModelBase
    {
	
        /// <summary>
        /// 工艺流程
        /// </summary>
        public string CGY_FLOW { get; set; }
    	
        /// <summary>
        /// 返工责任工序
        /// </summary>
        public string CREWORK_FLOW { get; set; }
    	
        /// <summary>
        /// 参数说明
        /// </summary>
        public string CPARAMS { get; set; }
    	
        /// <summary>
        /// 返工风险
        /// </summary>
        public string CRISK { get; set; }
    	
        /// <summary>
        /// 送板数量
        /// </summary>
        public string CSEND_QTY { get; set; }
    	
        /// <summary>
        /// 收板数量
        /// </summary>
        public string CREC_QTY { get; set; }
    	
        /// <summary>
        /// 完成时间
        /// </summary>
        public string CFINISH_DATE { get; set; }
    	
        /// <summary>
        /// 不良记录
        /// </summary>
        public string CNG_RECORD { get; set; }
    	
        /// <summary>
        /// QA确认
        /// </summary>
        public string CQA { get; set; }
    	
        /// <summary>
        /// 关联返工表
        /// </summary>
        public long CHID { get; set; }
    	
    } 
}
