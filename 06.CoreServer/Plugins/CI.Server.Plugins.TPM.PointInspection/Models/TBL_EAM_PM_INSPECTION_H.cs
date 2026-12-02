using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_EAM_PM_INSPECTION_H")]
    public class TBL_EAM_PM_INSPECTION_H : ModelBase
    {
        public Int64 CAPPROVAL_ID { get; set; }
        public Int32 CAPPROVAL_STATUS { get; set; }
        /// <summary>
        /// 任务编码
        /// </summary>
        public String CTASK_NO { get; set; }
        /// <summary>
        /// 任务类型（自动任务、手动任务、主动任务）
        /// </summary>
        public String CTASK_TYPE { get; set; }
        /// <summary>
        /// 任务标签（用于区分任务属于哪一个频次的第几次任务）
        /// </summary>
        public String CTASK_TAG { get; set; }
        public DateTime? CTASK_CREATED_TIME { get; set; }
        public DateTime? CTASK_STAND_TIME_S { get; set; }
        public DateTime? CTASK_STAND_TIME_E { get; set; }
        public String CBASE_TASK_NO { get; set; }
        /// <summary>
        /// 任务状态任务状态（0待执行,1已执行,2超时,3不执行,4补录）
        /// </summary>
        public Int32 CTASK_STATUS { get; set; } = 0;
        public String CEMPOLYEE_NO { get; set; }
        public String CEMPOLYEE_NAME { get; set; }
        public Int64 CWC_ID { get; set; }
        public Int64 CTEMP_ID { get; set; }
        public String CTEMP_NO { get; set; }
        public String CTEMP_NAME { get; set; }
        public DateTime? CINSPECTION_TIME { get; set; }
        public String CRESULT { get; set; }
        public string CREMARK { get; set; }
        public int CCHECK_STATUS { get; set; }
        public string CCHECK_REMARK { get; set; }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; } = 0;

		/// <summary>
        /// 报表输出方式，1：通用报表 2：自定义报表
        /// </summary>
		public int CREPORT_SHOW_KIND { get; set; } = 1;
        /// <summary>
        /// 确认人
        /// </summary>
        public string CCHECK_USER { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCHECK_USER_NAME { get; set; }
        /// <summary>
        /// 确认时间
        /// </summary>
        public DateTime? CCHECK_TIME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCHECK_STATUS_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTASK_STATUS_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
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
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CREMARK_ZH { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_STATE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public long CLINK_ID { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_PROCESS_NO { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_PROCESS_NAME { get; set; }
        //点检确认人
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CIPQC_CHECK_STATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_REMARK { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_STATUS_ZH { get; set; }
        //IPQC点检确认时间
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_TIME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIPQC_CHECK_USER_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_REPEAT_INSPECT { get; set; }

        public Boolean? CIS_INTERVAL { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int Minute { get; set; }
        /// <summary>
        /// 不执行操作时间
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public DateTime? CNO_PM_TIME { get; set; }
        /// <summary>
        /// 不执行操作人
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CNO_PM_USER_NAME { get; set; }
        /// <summary>
        /// 模板类型
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_TYPE { get; set; }

		[SqlSugar.SugarColumn(IsIgnore = true)]
		public string CWORKSHOP_NO { get; set; }

		[SqlSugar.SugarColumn(IsIgnore = true)]
		public string CWORKSHOP_NAME { get; set; }
        /// <summary>
        /// 上次点检时间
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CUP_CHECK_TIME { get; set; }
        /// <summary>
        /// 下次点检时间
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CNEXT_CHECK_TIME { get; set; }
        /// <summary>
        /// 工检确认人
        /// </summary>

        public string CGY_CHECK_USER { get; set; }

        /// <summary>
        /// 工检确认时间
        /// </summary>

        public DateTime? CGY_CHECK_TIME { get; set; }

        /// <summary>
        /// 工检备注
        /// </summary>

        public string CGY_CHECK_REMARK { get; set; }

        /// <summary>
        /// 工检状态
        /// </summary>
        public int CGY_CHECK_STATUS { get; set; }
    }
}
