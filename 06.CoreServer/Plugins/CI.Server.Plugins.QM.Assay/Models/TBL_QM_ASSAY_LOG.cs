using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_QM_ASSAY_LOG")]
    public class TBL_QM_ASSAY_LOG : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public string CTASK_NO { get; set; }
        public int CTASK_TYPE { get; set; }
        public string CTASK_TAG { get; set; }
        public long CWC_ID { get; set; }
        public long CMEDICINE_TANK_ID { get; set; }
        public DateTime? CTASK_STAND_TIME_S { get; set; }
        public DateTime? CTASK_STAND_TIME_E { get; set; }
        public string CBASE_TASK_NO { get; set; }
        public int CTASK_STATUS { get; set; }
        public string CSAMPLE_USER { get; set; }
        public DateTime? CSAMPLE_TIME { get; set; }
        public string CASSAY_USER { get; set; }
        public DateTime? CASSAY_TIME { get; set; }
        public string CSHIFT { get; set; }
        public int CASSAY_STATUS { get; set; }
        /// <summary>
        /// 1正常、2异常
        /// </summary>
        public int CASSAY_RESULT { get; set; }
        public string CREMARK { get; set; }
        public int CCHECK_STATUS { get; set; }
        public string CCHECK_REMARK { get; set; }
        public string CCHECK_USER { get; set; }
        public DateTime? CCHECK_TIME { get; set; }
        public string CRECEIVE_USER { get; set; }
        public DateTime? CRECEIVE_TIME { get; set; }
        public string CSAMPLE_BARCODE { get; set; }
        public string CSAMPLE_REMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CMEDICINE_TANK_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public bool IS_RECHECK { get; set; }//是否创建复检任务

        public string CIS_OPEN_LINE { get; set; }//开线前分析
    }
}
