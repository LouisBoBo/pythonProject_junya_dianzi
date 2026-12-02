using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_EAM_PM_TEMPLATE_ITEMS")]
    public class TBL_EAM_PM_TEMPLATE_ITEMS : ModelBase
    {
        public long CTEMP_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_DESC { get; set; }
        public string CITEM_FREQ { get; set; }
        public int CSEQ { get; set; }
        public string CITEM_TAG { get; set; }
        public string CDEFAULT_VALUE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public decimal? CALARM_MIN { get; set; }
        public decimal? CALARM_MAX { get; set; }
        public decimal? CWARM_MIN { get; set; }
        public decimal? CWARM_MAX { get; set; }
        public string CLIST_SOURCE { get; set; }
        /// <summary>
        /// 输入类型
        /// </summary>
        public string CINPUT_TYPE { get; set; }
        public string CUNIT { get; set; }
        public bool CIS_SHOW_STANDARD { get; set; }
        public bool CIS_KEY_ITEM { get; set; }
        public bool CIS_MUST { get; set; }
        /// <summary>
        /// 是否检查结果
        /// </summary>
        public bool CIS_CHECK_RESULT { get; set; }
        public bool CIS_REGULAR { get; set; }
        public string CREGULAR { get; set; }
        public string CREGULAR_TIPS { get; set; }
        public bool CIS_SERVICE_CHECK { get; set; }
        public string CSERVICE { get; set; }
        public bool CIS_MUST_UPLOAD_IMG { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }
        public Boolean? CIS_INTERVAL { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public bool CRST { get; set; } = true;
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CRST_ZH { get; set; } = "";

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_ZH { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTEMP_NO { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTEMP_NAME { get; set; }

    }
}
