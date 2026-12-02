using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_WMS_DRILL_LIFE_TYPE")]
    public class TBL_WMS_DRILL_LIFE_TYPE : ModelBase
    {
        public string CTYPE_NO { get; set; }
        public string CTYPE_NAME { get; set; }
        public string CREMARKS { get; set; }
    }
}