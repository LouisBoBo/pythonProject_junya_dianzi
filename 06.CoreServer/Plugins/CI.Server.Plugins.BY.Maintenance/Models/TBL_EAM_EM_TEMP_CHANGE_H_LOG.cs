using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// TBL_EAM_EM_TEMP_CHANGE_H_LOG
    /// </summary>
    [SugarTable("TBL_EAM_EM_TEMP_CHANGE_H_LOG")]
    public class TBL_EAM_EM_TEMP_CHANGE_H_LOG : ModelBase
    {

        /// <summary>
        /// (预留)审批流ID
        /// </summary>
        public long? CAPPROVAL_ID { get; set; }

        /// <summary>
        /// (预留)审批流状态
        /// </summary>
        public int? CAPPROVAL_STATUS { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long? CTEMP_ID { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        public string? CTEMP_NO { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string? CTEMP_NAME { get; set; }

        /// <summary>
        /// 模板描述
        /// </summary>
        public string? CTEMP_DESC { get; set; }

        /// <summary>
        /// 变更提交时间
        /// </summary>
        public DateTime? CCHANGE_TIME { get; set; }

        /// <summary>
        /// 变更人账号
        /// </summary>
        public string? CCHANGE_USER_NO { get; set; }

        /// <summary>
        /// 变更原因
        /// </summary>
        public string? CCHANGE_REMARK { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? CAUDIT_TIME { get; set; }

        /// <summary>
        /// 审核人账号
        /// </summary>
        public string? CAUDIT_USER_NO { get; set; }

        /// <summary>
        /// 审核回复
        /// </summary>
        public string? CAUDIT_REMARK { get; set; }

        /// <summary>
        /// 审核结果（0待提交,1待审核,2已通过,3已驳回）
        /// </summary>
        public int CAUDIT_STATUS { get; set; }

        /// <summary>
        /// 版本说明
        /// </summary>
        public string? CTEMP_VERSION { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCHANGE_USER_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CAUDIT_USER_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CAUDIT_STATUS_ZH
        {
            get; set;
        }

    }
}
