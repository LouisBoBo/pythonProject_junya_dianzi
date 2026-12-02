using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT : ModelBase
    {
        public long? CVARIABLE_ID { get; set; }
        public double? CUCL_CONTROL_UP_LIMIT { get; set; }
        public double? CUCL_CONTROL_MIDDLE { get; set; }
        public double? CUCL_CONTROL_LOW_LIMIT { get; set; }
        public double? CLCL_CONTROL_UP_LIMIT { get; set; }
        public double? CLCL_CONTROL_MIDDLE { get; set; }
        public double? CLCL_CONTROL_LOW_LIMIT { get; set; }
        public string CCONTROL_METHOD { get; set; }
    }
}