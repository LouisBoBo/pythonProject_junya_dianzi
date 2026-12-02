using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("VW_EAP_TAG_VALUE")]
    public class VW_EAP_TAG_VALUE
    {
        public int CDEVICE_ID { get; set; }
        public String CDEVICE_NAME { get; set; }
        public String CTAG_NAME { get; set; }
        public String CGROUP_NAME { get; set; }
        public String CVALUE_STRING { get; set; }
        public DateTime CDATETIME_CREATED { get; set; }
    }
}
