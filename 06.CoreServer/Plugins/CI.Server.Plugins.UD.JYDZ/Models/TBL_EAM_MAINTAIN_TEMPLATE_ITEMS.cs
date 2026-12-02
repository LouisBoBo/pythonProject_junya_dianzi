using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_EAM_MAINTAIN_TEMPLATE_ITEMS")]
    public class TBL_EAM_MAINTAIN_TEMPLATE_ITEMS : ModelBase
    {
        public Int64 CTEMP_ID { get; set; }
        //public Int64 CITEM_ID { get; set; }
        public String CITEM_NO { get; set; }
        public String CITEM_NAME { get; set; }
        public String CITEM_DESC { get; set; }
        public int CSEQ { get; set; }
        public String CITEM_FREQ { get; set; }
        public String CITEM_TAG { get; set; }
        public String CDEFAULT_VALUE { get; set; }
        public String CSTANDARD_VALUE { get; set; }
        public Decimal CALARM_MIN { get; set; }
        public Decimal CALARM_MAX { get; set; }
        public Decimal CWARM_MIN { get; set; }
        public Decimal CWARM_MAX { get; set; }
        public String CLIST_SOURCE { get; set; }
        public String CINPUT_TYPE { get; set; }
        public String CUNIT { get; set; }
        public bool CIS_SHOW_STANDARD { get; set; }
        public Boolean CIS_KEY_ITEM { get; set; }
        public Boolean CIS_MUST { get; set; }
        public Boolean CIS_CHECK_RESULT { get; set; }
        public Boolean CIS_REGULAR { get; set; }
        public String CREGULAR { get; set; }
        public String CREGULAR_TIPS { get; set; }
        public Boolean CIS_SERVICE_CHECK { get; set; }
        public String CSERVICE { get; set; }
        public Boolean CIS_INTERVAL { get; set; }
        public bool CIS_MUST_UPLOAD_IMG { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }


        [SqlSugar.SugarColumn(IsIgnore = true)]
        public bool CRST { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CRST_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_EDIT_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTEMP_NO { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTEMP_NAME { get; set; }
    }
}
