using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻机员工交接记录
    /// </summary>
    [SugarTable("TBL_EAP_DRILL_HANDOVER")]
    public class TBL_EAP_DRILL_HANDOVER : ModelBase
    {

        public long CWC_ID { get; set; }

        public string CUSER_NAME { get; set; }

        public string CSHIFT_DATE { get; set; }

        public string CSHIFT_NO { get; set; }

        public string CREMARK { get; set; }
    }
}