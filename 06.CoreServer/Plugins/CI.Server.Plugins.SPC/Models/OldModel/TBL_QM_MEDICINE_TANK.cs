using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_QM_MEDICINE_TANK")]
    public class TBL_QM_MEDICINE_TANK : ModelBase
    {
        public long? CWC_ID { get; set; }
        public string CMEDICINE_TANK_NO { get; set; }
        public string CMEDICINE_TANK_NAME { get; set; }
        public string CREMARK { get; set; }
        public long? CTEMPLATE_ID { get; set; }
    }
}