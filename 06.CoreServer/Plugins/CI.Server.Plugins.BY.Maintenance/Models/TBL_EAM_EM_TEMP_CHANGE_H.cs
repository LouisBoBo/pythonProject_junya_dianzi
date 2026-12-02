using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 设备保养模板更改主表
    /// </summary>
    [SugarTable("TBL_EAM_EM_TEMP_CHANGE_H")]
    public class TBL_EAM_EM_TEMP_CHANGE_H : ModelBase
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
        public long CTEMP_ID { get; set; }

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

        /// <summary>
        /// 模板类型(01:设备点检 02：仪器校验)
        /// </summary>
        public string? CTEMPLATE_TYPE { get; set; }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

        /// <summary>
        ///  0设备点检，1生产部点检，2工艺确认，默认0
        /// </summary>
        public int CTYPE { get; set; }

        /// <summary>
        /// 工艺确认 0：不需要，1：需要，默认0
        /// </summary>
        public int CNEED_GY_CONFIRM { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        public int CNEED_MAINTENANCE { get; set; }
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


        [SugarColumn(IsIgnore = true)]
        public bool CRST
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CRST_ZH
        {
            get; set;
        }

    }
}
