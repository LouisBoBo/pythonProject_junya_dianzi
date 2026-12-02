using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_UNIT")]
    public class TBL_BD_UNIT : ModelBase
    {
        public string CUNIT_CODE { get; set; }
        public string CUNIT_NAME { get; set; }
        public long? CPARENT_UNIT_ID { get; set; }
        public string CUNIT_PATH { get; set; }
        public int? CSEQ { get; set; }
        public double? CCONVERSION { get; set; }
        public string CSOURCE_ID { get; set; }
        public string CREMARK { get; set; }
    }
}