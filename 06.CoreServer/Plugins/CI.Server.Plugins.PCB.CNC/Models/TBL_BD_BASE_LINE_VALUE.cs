using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_BD_BASE_LINE_VALUE")]
    public class TBL_BD_BASE_LINE_VALUE : ModelBase
    {

        public long CBASE_LINE_TYPE_ID { get; set; }
        public string CBASE_LINE_NO { get; set; }
        public string CBASE_LINE_NAME { get; set; }
        public string CBASE_LINE_DESC { get; set; }
        public decimal CBASE_LINE_VALUE { get; set; }
        public string CBASE_LINE_MIN_VALUE { get; set; }
        public string CBASE_LINE_MAX_VALUE { get; set; }
        public string CSEQ { get; set; }
    }
}