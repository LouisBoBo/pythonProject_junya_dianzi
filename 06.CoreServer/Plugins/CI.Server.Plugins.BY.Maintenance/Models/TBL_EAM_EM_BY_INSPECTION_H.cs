using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// TBL_EAM_EM_BY_INSPECTION_H
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_INSPECTION_H")]
    public class TBL_EAM_EM_BY_INSPECTION_H : ModelBase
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
        /// 任务编码
        /// </summary>
        public string? CTASK_NO { get; set; }

        /// <summary>
        /// 任务类型（自动任务、手动任务、主动任务）
        /// </summary>
        public string? CTASK_TYPE { get; set; }

        /// <summary>
        /// 任务标签（用于区分任务属于哪一个频次的第几次任务）
        /// </summary>
        public string? CTASK_TAG { get; set; }

        /// <summary>
        /// 任务标准时间段：开始
        /// </summary>
        public DateTime? CTASK_STAND_TIME_S { get; set; }

        /// <summary>
        /// 任务标准时间段：结束
        /// </summary>
        public DateTime? CTASK_STAND_TIME_E { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        public DateTime? CTASK_CREATED_TIME { get; set; }

        /// <summary>
        /// 基础任务编码（用于手动任务以及主动任务关联到最近一次的自动任务上）
        /// </summary>
        public string? CBASE_TASK_NO { get; set; }

        /// <summary>
        /// 任务状态（0待执行,1已执行,2超时,3不执行,4补录）
        /// </summary>
        public int CTASK_STATUS { get; set; }

        /// <summary>
        /// 员工账号（点检）
        /// </summary>
        public string? CEMPOLYEE_NO { get; set; }

        /// <summary>
        /// 员工名称（点检人）
        /// </summary>
        public string? CEMPOLYEE_NAME { get; set; }

        /// <summary>
        /// 工作中心ID（设备）
        /// </summary>
        public long CWC_ID { get; set; }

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
        /// 点检时间
        /// </summary>
        public DateTime? CINSPECTION_TIME { get; set; }

        /// <summary>
        /// 点检结果（OK、NG、未检）
        /// </summary>
        public string? CRESULT { get; set; }

        /// <summary>
        /// 点检备注
        /// </summary>
        public string? CREMARK { get; set; }

        /// <summary>
        /// 确认状态（0待确认，1通过，2需复检）
        /// </summary>
        public int CCHECK_STATUS { get; set; }

        /// <summary>
        /// 确认备注
        /// </summary>
        public string? CCHECK_REMARK { get; set; }

        /// <summary>
        /// 确认人编号
        /// </summary>
        public string? CCHECK_USER { get; set; }

        /// <summary>
        /// 确认时间
        /// </summary>
        public DateTime? CCHECK_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? CIS_INTERVAL { get; set; }

        ///// <summary>
        ///// 模板类型
        ///// </summary>
        //public string? CTEMPLATE_TYPE { get; set; }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

        /// <summary>
        /// 报表输出方式，1：通用报表 2：自定义报表
        /// </summary>
        public int CREPORT_SHOW_KIND { get; set; }


        /// <summary>
        /// 调度备注
        /// </summary>
        public string? CDISPATCH_REMARK { get; set; }


        [SugarColumn(IsIgnore = true)]
        public string CCHECK_USER_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_STATUS_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTASK_STATUS_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTASK_REMARK
        {
            get
            {
                if (CBASE_TASK_NO != CTASK_NO)
                {
                    return "复检";
                }
                else
                {
                    return "待检";
                }
            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CREMARK_ZH { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CWC_STATE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CLINK_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_PROCESS_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_PROCESS_NAME { get; set; }
        //点检确认人
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CIPQC_CHECK_STATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_REMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_STATUS_ZH { get; set; }
        //IPQC点检确认时间
        [SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_TIME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_USER_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_REPEAT_INSPECT { get; set; }

        [SugarColumn(IsIgnore = true)]
        public int Minute { get; set; }
        /// <summary>
        /// 不执行操作时间
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public DateTime? CNO_PM_TIME { get; set; }
        /// <summary>
        /// 不执行操作人
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CNO_PM_USER_NAME { get; set; }
        /// <summary>
        /// 模板类型
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_TYPE { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CWORKSHOP_NO { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CWORKSHOP_NAME { get; set; }

        /// <summary>
        /// 工艺部确认人
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CENGINEERING_CHECK_USER { get; set; }
        /// <summary>
        /// 工艺部确认时间
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CENGINEERING_CHECK_TIME { get; set; }
        /// <summary>
        /// 工艺部确认状态
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CENGINEERING_CHECK_STATUS_ZH { get; set; }
        /// <summary>
        /// 工艺部确认状态
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int CENGINEERING_CHECK_STATUS { get; set; }

    }
}
