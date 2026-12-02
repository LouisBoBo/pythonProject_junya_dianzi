using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC.Models
{
    /// <summary>
    /// TBL_QM_PL_LOG_ITEM
    /// </summary>
    [SugarTable("TBL_QM_PL_LOG_ITEM")]
    public class TBL_QM_PL_LOG_ITEM : ModelBase
    {

        public long CPL_LOG_ID { get; set; }

        public long CTEMPLATE_ITEM_ID { get; set; }

        public string CTEMPLATE_ITEM_CODE { get; set; }

        public string CTEMPLATE_ITEM_NAME { get; set; }

        public string CTEMPLATE_ITEM_DESC { get; set; }

        public int? CSEQ { get; set; }

        public string CTEMPLATE_ITEM_TAG { get; set; }

        public int? CSTANDARD_VALUE_TYPE { get; set; }

        public string CSTANDARD_VALUE { get; set; }

        public string CUNIT { get; set; }

        public decimal? CSTANDARD_MAX_VALUE { get; set; }

        public string CSTANDARD_MAX_ALLOW { get; set; }

        public decimal? CSTANDARD_MIN_VALUE { get; set; }

        public string CSTANDARD_MIN_ALLOW { get; set; }

        public decimal? CALARM_MAX_VALUE { get; set; }

        public decimal? CALARM_MIN_VALUE { get; set; }

        public string CINPUT_VALUE { get; set; }

        public int? CRESULT { get; set; }

        public string CREMARK { get; set; }
        /// <summary>
        /// 送检要求
        /// </summary>
        public string CSUBMIT_REQUEST { get; set; }
        public string CPOSITION { get; set; }
        public int CINPUT_VALUE_COUNT { get; set; } = 1;

        /// <summary>
        /// 文本框数量
        /// </summary>
        public int CTEXTBOX_QTY { get; set; }

        /// <summary>
        /// 报废数量
        /// </summary>
        public int CSCRAP_QTY { get; set; }
    }
}
