using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_SFC_PACKAGE_LABEL_LINK")]
    public class TBL_SFC_PACKAGE_LABEL_LINK : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public long? CITEM_ID { get; set; } = 0;
        public long? CCUSTOMER_ID { get; set; } = 0;
        public string CREMARK { get; set; }

    }
}
