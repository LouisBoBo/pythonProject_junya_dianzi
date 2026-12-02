using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_BD_ASSEMBLY")]
    public class TBL_BD_ASSEMBLY : ModelBase
    {
        public string CASSEMBLY_NAME { get; set; }
        public string CASSEMBLY_DESC { get; set; }
        public long? CGROUP_ID { get; set; }
    }
}
