using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PnlCodeStatReport
{

    [SugarTable("TBL_SFC_PCB_PNL_LOG_NG")]
    public class TBL_SFC_PCB_PNL_LOG_NG : ModelBase
    {

        public string CIP { get; set; }
        public string CCONTENT { get; set; }
        

        public string CITEM_VERSION { get; set; }

        public string CMACHINE_NAME { get; set; }

        public string CMACHINE_NO { get; set; }


        [SugarColumn(IsIgnore =true)]
        public string CORDER_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CITEM_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
    }
}