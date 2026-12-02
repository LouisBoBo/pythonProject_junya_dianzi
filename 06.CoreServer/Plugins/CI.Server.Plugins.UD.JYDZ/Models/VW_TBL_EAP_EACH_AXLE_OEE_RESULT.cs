using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("VW_TBL_EAP_EACH_AXLE_OEE_RESULT")]
    public class VW_TBL_EAP_EACH_AXLE_OEE_RESULT : ModelBase
    {
        public string CDEVICE_ID { get; set; }
        public string CMACHINE_NAME { get; set; }
        public int CAXLE_NO { get; set; }
        public DateTime CSHIFT_DATE { get; set; }
        public string CSHIFT_NO { get; set; }
        public int CSHIFT_DAY { get; set; }
        public int CYEAR { get; set; }
        public int CMONTH { get; set; }
        public int CDAY { get; set; }

        public int CHOUR { get; set; }

        public decimal CWORK { get; set; }
        public decimal CSTOP { get; set; }
        public decimal CTOTAL { get; set; }
    }
}
