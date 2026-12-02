using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 纠正和预防措施信息
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_PRECAUTION")]
    public class TBL_QC_DEFECTIVE_PRECAUTION : ModelBase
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
        /// 改善措施确定(纠正和预防措施)
        /// </summary>
        public string? CACTION_RULE { get; set; }

        /// <summary>
        /// 其他描述
        /// </summary>
        public string CACTION_RULE_OTHER { get; set; } = "";

        /// <summary>
        /// 责任工序主管(改善措施确定)
        /// </summary>
        public string? CACTION_CRES_SUPERVISE { get; set; }
    	
        /// <summary>
        /// 责任工序主管确认时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_CRES_SUPERVISE_TIME { get; set; }
    	
        /// <summary>
        /// 工艺部(改善措施确定)
        /// </summary>
        public string? CACTION_GY_SUPERVISE { get; set; }
    	
        /// <summary>
        /// 工艺部确认时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_GY_SUPERVISE_TIME { get; set; }
    	
        /// <summary>
        /// 时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_TIME { get; set; }
    	
        /// <summary>
        /// 责任工序经理(改善措施确定)
        /// </summary>
        public string? CACTION_CRES_MANAGE { get; set; }
    	
        /// <summary>
        /// 责任工序经理确认时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_CRES_MANAGE_TIME { get; set; }

        /// <summary>
        /// 责任工序经理处理结果
        /// </summary>
        public string CCRES_SUPERVISE_RESULT { get; set; }

        /// <summary>
        /// 工艺处理结果
        /// </summary>
        public  string CCRES_SUPERVISE_RESULT_QY { get; set; }

        /// <summary>
        /// 处理内容
        /// </summary>
        public string? CCONTENT { get; set; }

        /// <summary>
        /// 1:保存 2：提交
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int Mode { get; set; } = 1;

        /// <summary>
        /// 附件
        /// </summary>

        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_ATTACHES> AttachList { get; set; }

    } 
}
