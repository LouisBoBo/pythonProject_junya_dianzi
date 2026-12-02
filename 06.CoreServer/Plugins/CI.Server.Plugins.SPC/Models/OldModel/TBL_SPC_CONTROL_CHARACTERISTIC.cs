using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC : ModelBase
    {
        public string CVARIABLE_CODE { get; set; }
        public string CVARIABLE_NAME { get; set; }
        public string CCRITIAL_CONTROL { get; set; }
        [SugarColumn(IsIgnore =true)]
        public string CCRITIAL_CONTROL_NAME
        {
            get
            {
                return CCRITIAL_CONTROL == "Y" ? "是" : "否";
            }
        }
        public long? CPROCESS_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        public long? CWC_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        public string CUNIT { get; set; }
        public int? CDECIML_PLACES { get; set; }
        public string CTYPE { get; set; }
        public string CCHART_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCHART_TYPE_NAME { get; set; }
        public double? CSPECIFICATION_UP_LIMIT { get; set; }
        public double? CSPECIFICATION_LOW_LIMIT { get; set; }
        public double? CSPECIFICATION_STANDARD { get; set; }
        public int? CSAMPLE_COUNT { get; set; }
        public int? CSAMPLING_FREQ { get; set; }
        public string CSAMPLING_UNIT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSAMPLING_UNIT_NAME { get; set; }
        public string CSAMPLING_REMARK { get; set; }
        public double? CCPK { get; set; }
        public string CCALCULATION_METHOD { get; set; }
        public string CMEASURE_INSTRUMENT { get; set; }
        [SugarColumn(IsIgnore =true)]
        public string CMEASURE_INSTRUMENT_NAME { get; set; }
        public string CMEASURE_REMARK { get; set; }
        public string CMEASURE_METHOD { get; set; }
        public string CREFRENCE_FILE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CUSER_CREATED_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CUSER_MODIFIED_NAME { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public List<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK> links { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT limit { get; set; }

        //[SugarColumn(IsIgnore = true)]
        //public List<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK> item { get; set; }
    }
}