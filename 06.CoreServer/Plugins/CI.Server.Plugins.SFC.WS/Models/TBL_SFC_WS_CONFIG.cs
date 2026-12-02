using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_CONFIG")]
    public class TBL_SFC_WS_CONFIG : ModelBase
    {
        public long CTEMPLATE_ID
        {
            get; set;
        }

        public long CPROCESS_ID
        {
            get; set;
        }
        public long CIN_PROCESS_ID
        {
            get; set;
        }

        public string CAUTO_COUNT
        {
            get; set;
        }
    }
}
