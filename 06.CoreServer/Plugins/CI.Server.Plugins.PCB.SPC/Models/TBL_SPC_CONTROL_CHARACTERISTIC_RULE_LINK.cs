using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK : ModelBase
    {
        public long? CVARIABLE_ID { get; set; }
        public long? CRULE_ID { get; set; }
        public long? CGROUP_ID { get; set; }
        public int? CCHART_TYPE { get; set; }//1上图、2下图
    }
}