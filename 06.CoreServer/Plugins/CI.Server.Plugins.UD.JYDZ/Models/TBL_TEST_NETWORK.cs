using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("Table_Test")]
    public class TBL_TEST_NETWORK : ModelBase
    {
        public string CNETWORK_CODE { get; set; }
        public string CNETWORK_NAME { get; set; }
        public string CNETWORK_REGION { get; set; }
        public string CNETWORK_ADDRESS { get; set; }
        public string CNETWORK_POINT { get; set; }
        public int CLOCK_NUM { get; set; }
        public int CNETWORK_STATUS { get; set; }
        public string CDESC { get; set; }
    }

    [SugarTable("Table_Test_02")]
    public class TBL_TEST_NETWORK_02 : ModelBase
    {
        public string CNETWORK_CODE { get; set; }
        public string CNETWORK_NAME { get; set; }
        public string CNETWORK_REGION { get; set; }
        public string CNETWORK_ADDRESS { get; set; }
        public string CNETWORK_POINT { get; set; }
        public int CLOCK_NUM { get; set; }
        public int CNETWORK_STATUS { get; set; }
        public string CDESC { get; set; }
    }
}
