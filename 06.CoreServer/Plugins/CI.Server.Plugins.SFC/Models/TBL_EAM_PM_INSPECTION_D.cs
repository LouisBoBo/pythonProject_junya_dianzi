using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_EAM_PM_INSPECTION_D")]
    public class TBL_EAM_PM_INSPECTION_D : ModelBase
    {
        public Int64 CHID { get; set; }
        public Int64 CTEMP_ID { get; set; }
        public Int64 CITEM_ID { get; set; }
        public String CITEM_NO { get; set; }
        public String CITEM_NAME { get; set; }
        public String CITEM_DESC { get; set; }
        public String CITEM_FREQ { get; set; }
        public int CSEQ { get; set; }
        public String CITEM_TAG { get; set; }
        public String CDEFAULT_VALUE { get; set; }
        public String CSTANDARD_VALUE { get; set; }
        public Decimal CALARM_MIN { get; set; }
        public Decimal CALARM_MAX { get; set; }
        public Decimal CWARM_MIN { get; set; }
        public Decimal CWARM_MAX { get; set; }
        public String CLIST_SOURCE { get; set; }
        public String CINPUT_TYPE { get; set; }
        public String CINPUT_VALUE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALREADY_INPUT_VALUE { get; set; }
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
        public string CREMARK { get; set; }
        public string CRESULT { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public List<TBL_EAM_PM_INSPECTION_FILE_MAP> FileLists { get; set; } = new List<TBL_EAM_PM_INSPECTION_FILE_MAP>();
        /// <summary>
        /// 平均值项目ID
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CAVG_ITEM_ID { get; set; } = "";
        /// <summary>
        /// 差值项目ID
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CDIFF_ITEM_ID { get; set; } = "";
    }
}
