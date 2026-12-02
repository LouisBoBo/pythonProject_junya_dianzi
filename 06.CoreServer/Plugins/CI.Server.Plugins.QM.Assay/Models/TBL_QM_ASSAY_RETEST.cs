using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_QM_ASSAY_RETEST")]
    public class TBL_QM_ASSAY_RETEST : ModelBase
    {
        public long CASSAY_LOG_ITEM_ID { get; set; }
        public string CRETEST_VALUE { get; set; }
        public string CRETEST_USER { get; set; }
        public DateTime? CRETEST_TIME { get; set; }

        /// <summary>
        /// 复测结果
        /// </summary>
        public int? CRETEST_RESULT { get; set; }
    }
}