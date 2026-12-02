using CI.Server.Infrastructure;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 原因分析信息
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_REASON_ANALY")]
    public class TBL_QC_DEFECTIVE_REASON_ANALY : ModelBase
    {
	
        /// <summary>
        /// 关联不合格品处理单表
        /// </summary>
        public long CMAIN_ID { get; set; }
    	
        /// <summary>
        /// 分析人(责任部门(原因分析))
        /// </summary>
        public string? CRES_CONFIRM_MAN { get; set; }
    	
        /// <summary>
        /// 分析人确认时间(责任部门(原因分析))
        /// </summary>
        public DateTime? CRES_CONFIRM_TIME { get; set; }
    	
        /// <summary>
        /// 分析内容
        /// </summary>
        public string? CCONTENT { get; set; }
    	
        /// <summary>
        /// 处理节点id
        /// </summary>
        public long CNODE_ID { get; set; }

        /// <summary>
        ///责任工序主管
        /// </summary>

        public string CCRES_SUPERVISE { get; set; }
        /// <summary>
        ///责任主管审批时间
        /// </summary>

        public DateTime? CCRES_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 责任主管处理结果
        /// </summary>
        public string CCRES_SUPERVISE_RESULT { get; set; }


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
