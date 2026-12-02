using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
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
        public DateTime CTASK_CREATED_TIME { get; set; }
        public DateTime? CTASK_STAND_TIME_S { get; set; }
        public DateTime? CTASK_STAND_TIME_E { get; set; }
        public String CBASE_TASK_NO { get; set; }
        /// <summary>
        /// 任务状态（0待执行,1已执行,2已关闭(未执行)）
        /// </summary>
        public Int32 CTASK_STATUS { get; set; } = 0;
        public String CEMPOLYEE_NO { get; set; }
        public String CEMPOLYEE_NAME { get; set; }
        public Int64 CWC_ID { get; set; }
        public Int64 CTEMP_ID { get; set; }
        public String CTEMP_NO { get; set; }
        public String CTEMP_NAME { get; set; }
        public DateTime CINSPECTION_TIME { get; set; }
        public String CRESULT { get; set; }
        public string CREMARK { get; set; }
        public int CCHECK_STATUS { get; set; }
        public string CCHECK_REMARK { get; set; }

    }
}
