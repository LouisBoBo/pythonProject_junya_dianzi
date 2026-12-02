using CI.Server.Infrastructure;
using NPOI.SS.Formula.Functions;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{  
    /// <summary>
    /// TBL_QM_FQA_INSPECT_RECORD_ITEM
    /// </summary>
    [SugarTable("TBL_QM_FQA_INSPECT_RECORD_ITEM")]
    public class TBL_QM_FQA_INSPECT_RECORD_ITEM : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public long? CINSPECTION_RECORD_ID { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public long? CTEMPLATE_ITEM_ID { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CTEMPLATE_ITEM_CODE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CTEMPLATE_ITEM_NAME { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CTEMPLATE_ITEM_DESC { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public int? CSEQ { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CTEMPLATE_ITEM_TAG { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public int? CSTANDARD_VALUE_TYPE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CSTANDARD_VALUE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CUNIT { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CSTANDARD_MAX_ALLOW { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CSTANDARD_MIN_ALLOW { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? CALARM_MAX_VALUE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? CALARM_MIN_VALUE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CINPUT_VALUE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public int? CRESULT { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CREMARK { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public int? CINSEPCT_WAY { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public long? CINSPECTION_TOOL_CID { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? CSAMPLE_QTY { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? UPPER_TOLERANCE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? LOWER_TOLERANCE { get; set; }
    	
        /// <summary>
        /// 是否送物理实验室
        /// </summary>
        public string? CIS_PHYSICS_LAB { get; set; }

        [SugarColumn(IsIgnore =true)]
        public int CINPUT_TYPE { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CIS_SHOW_STANDARD { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CDEFAULT_VALUE_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDEFAULT_VALUE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CLIST_SOURCE_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CLIST_SOURCE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_MUST { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_CHECK_RESULT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CCHECK_WAY { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CREGEX_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MAX_VALUE_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSTANDARD_MAX_VALUE_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MIN_VALUE_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSTANDARD_MIN_VALUE_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCOLOR { get; set; }
        /// <summary>
        /// 检验值个数
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int? CINPUT_COUNT { get; set; }


    } 
}
