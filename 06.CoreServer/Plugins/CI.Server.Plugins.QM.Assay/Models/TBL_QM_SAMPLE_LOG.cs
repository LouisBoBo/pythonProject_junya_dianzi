using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_QM_SAMPLE_LOG")]
    public class TBL_QM_SAMPLE_LOG : ModelBase
    {
        public long CMEDICINE_TANK_ID { get; set; }
        public int CSTATUS { get; set; }
        public string CSAMPLE_USER { get; set; }
        public DateTime? CSAMPLE_TIME { get; set; }
        public string CREMARK { get; set; }
        public string CSAMPLE_BARCODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CMEDICINE_TANK_NO { get; set; }
        //public string CSAMPLE_REMARK { get; set; }
    }
}
