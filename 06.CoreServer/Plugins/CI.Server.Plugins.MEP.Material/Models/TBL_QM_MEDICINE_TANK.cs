using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    [SugarTable("TBL_QM_MEDICINE_TANK")]
    public class TBL_QM_MEDICINE_TANK : ModelBase
    {
        public long CWC_ID { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public string CWC_NAME { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public string CWC_NO { get; set; }
        public string CMEDICINE_TANK_NO { get; set; }
        public string CMEDICINE_TANK_NAME { get; set; }
        public string CREMARK { get; set; }
        public long? CTEMPLATE_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_NAME { get; set; }
    }
}
