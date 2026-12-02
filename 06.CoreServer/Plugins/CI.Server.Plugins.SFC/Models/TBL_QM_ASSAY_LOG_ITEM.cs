using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_QM_ASSAY_LOG_ITEM")]
    public class TBL_QM_ASSAY_LOG_ITEM : ModelBase
    {
        public long CASSAY_LOG_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CTEMPLATE_ITEM_DESC { get; set; }
        public int CSEQ { get; set; }
        public string CTEMPLATE_ITEM_TAG { get; set; }
        public int CSTANDARD_VALUE_TYPE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public string CUNIT { get; set; }
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
        public long CITEM_FREQ_ID { get; set; }
        public string CIS_MUST { get; set; }
        public string CIS_CHECK_RESULT { get; set; }
        public int CINPUT_TYPE { get; set; }
        public int CLIST_SOURCE_TYPE { get; set; }
        public string CLIST_SOURCE { get; set; }
        public int CCHECK_WAY { get; set; }
        public long CCHECK_CONTENT { get; set; }
        public string CINPUT_VALUE { get; set; }
        public int CRESULT { get; set; }
        public string CREMARK { get; set; }
        public string CFORMULA { get; set; }
        public string CREPLENISHMENT { get; set; }//补加量
        public string CINPUT_FORMULA { get; set; }//结果值计算公式
        public string CSTART_VALUE { get; set; }//始值
        public string CEND_VALUE { get; set; }//终值
        public string CPROCESS_INFO { get; set; }//原因分析
        public string CCORRECTIVE_ACTION { get; set; }//纠正措施
        public string CRETEST_VALUE { get; set; }//复测值
        public string CRETEST_USER { get; set; }//复测人
        public DateTime? CRETEST_TIME { get; set; }//复测时间
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CMEDICINE_TANK_NO { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CMEDICINE_TANK_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public DateTime? CASSAY_TIME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CSHIFT { get; set; }
    }
}
