using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("VW_QM_ASSAY_ITEM")]
    public class VW_QM_ASSAY_ITEM
    {
        public long CID { get; set; }
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public string CMEDICINE_TANK_NO { get; set; }
        public string CMEDICINE_TANK_NAME { get; set; }
        public int? CTASK_STATUS { get; set; }
        public DateTime? CTASK_STAND_TIME_S { get; set; }
        public DateTime? CTASK_STAND_TIME_E { get; set; }
        public string CASSAY_USER_NAME { get; set; }
        public int? CASSAY_STATUS { get; set; }
        public DateTime? CASSAY_TIME { get; set; }
        public string CSHIFT { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CINPUT_VALUE { get; set; }
        public string CRETEST_VALUE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public int? CRESULT { get; set; }
        public string CREPLENISHMENT { get; set; }
        public string CSTART_VALUE { get; set; }
        public string CEND_VALUE { get; set; }
        public string CTITRATION_VALUE { get; set; }
        public string CREMARK { get; set; }
        public string CPROCESS_INFO { get; set; }
        public string CCORRECTIVE_ACTION { get; set; }
        public int? CCHECK_STATUS { get; set; }
        public string CCHECK_USER { get; set; }
        public DateTime? CCHECK_TIME { get; set; }
        public long CWC_ID { get; set; }
        public long CMEDICINE_TANK_ID { get; set; }
        public string CIS_OPEN_LINE { get; set; }
        public string CUNIT { get; set; }
        public string CFORMULA { get; set; }
        public string CINPUT_FORMULA { get; set; }

        public int? CINPUT_TYPE { get; set; }

        public string CRETEST_USER { get; set; }

        public DateTime? CRETEST_TIME { get; set; }

        public int? CRETEST_RESULT { get; set; }

        //public string CUNIT_2 { get; set; }
        public int? CSEQ { get; set; }
        public string CROWREMARK { get; set; }
    }
}
