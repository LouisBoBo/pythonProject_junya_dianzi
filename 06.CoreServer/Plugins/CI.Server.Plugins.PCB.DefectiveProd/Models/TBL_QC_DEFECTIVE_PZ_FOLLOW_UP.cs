using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 品质跟进信息
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_PZ_FOLLOW_UP")]
    public class TBL_QC_DEFECTIVE_PZ_FOLLOW_UP : ModelBase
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
        /// 跟进验证（品质部）
        /// </summary>
        public string? CQC_FOLLOW_UP { get; set; }
    	
        /// <summary>
        /// CAR编号
        /// </summary>
        public string? CQC_FOLLOW_UP_NO { get; set; }
    	
        /// <summary>
        /// 描述(跟进验证（品质部）)
        /// </summary>
        public string? CQC_FOLLOW_UP_REMARK { get; set; }
    	
        /// <summary>
        /// 跟进人（品质部）
        /// </summary>
        public string? CQC_FOLLOW_UP_MAN { get; set; }
    	
        /// <summary>
        /// 跟进人确认（品质部）
        /// </summary>
        public DateTime? CQC_FOLLOW_UP_MAN_TIME { get; set; }

        /// <summary>
        /// 单位主管（跟进验证，品质部）
        /// </summary>
        public string CQC_FOLLOW_UP_SUPERVISE { get; set; } = "";
    	
        /// <summary>
        /// 单位主管确认时间（跟进验证，品质部）
        /// </summary>
        public DateTime? CQC_FOLLOW_UP_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 责任主管处理结果
        /// </summary>
        public string CCRES_SUPERVISE_RESULT { get; set; }

        /// <summary>
        /// 跟进验证日期
        /// </summary>
        public DateTime? CQC_FOLLOW_UP_TIME { get; set; }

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
