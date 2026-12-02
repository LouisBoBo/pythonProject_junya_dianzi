using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 工艺根据信息
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_GY_FOLLOW_UP")]
    public class TBL_QC_DEFECTIVE_GY_FOLLOW_UP : ModelBase
    {
	
        /// <summary>
        /// 关联不合格品处理单表
        /// </summary>
        public long CMAIN_ID { get; set; }
    	
        /// <summary>
        /// 工艺部跟进：(含返修方法)
        /// </summary>
        public string? CGY_REMARK { get; set; }
    	
        /// <summary>
        /// 工艺部确认人(工艺工程师)
        /// </summary>
        public string? CGY_CONFIRM_MAN { get; set; }
    	
        /// <summary>
        /// 工艺部确认时间
        /// </summary>
        public DateTime? CGY_CONFIRM_TIME { get; set; }
    	
        /// <summary>
        /// 工艺部主管确认
        /// </summary>
        public string? CGY_CSUPERVISE_MAN { get; set; }
    	
        /// <summary>
        /// 工艺部主管确认时间
        /// </summary>
        public DateTime? CGY_CSUPERVISE_TIME { get; set; }

        /// <summary>
        /// 责任主管处理结果
        /// </summary>
        public string CCRES_SUPERVISE_RESULT { get; set; }

        /// <summary>
        /// 处理节点id
        /// </summary>
        public long CNODE_ID { get; set; } = 0;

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
