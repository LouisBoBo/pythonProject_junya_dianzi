using CI.Server.Infrastructure;
using SqlSugar;
using System.Security.Principal;
namespace CI.Server.Plugins.PnlCodeStatReport
{

    [SugarTable("TBL_SFC_PCB_PNL_LOG")]
    public class TBL_SFC_PCB_PNL_LOG : ModelBase
    {

        public string CIP { get; set; }
        public string CCONTENT { get; set; }
        public string CORDER_NO { get; set; }
        public long CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }

        public string CITEM_VERSION { get; set; }

        public string CMACHINE_NAME { get; set; }

        public string CMACHINE_NO { get; set; }

        public DateTime CWORK_DAY { get; set; }

        public string CSHIFT_NO { get; set; }

        public  string CUST_CODE { get; set; }
    }
}