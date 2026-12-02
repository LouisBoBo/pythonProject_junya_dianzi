using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_BD_PROCESS_USER_LINK")]
    public class TBL_BD_PROCESS_USER_LINK : ModelBase
    {
        public long CUSER_ID { get; set; }
        public long CPROCESS_ID { get; set; }
    }
}
