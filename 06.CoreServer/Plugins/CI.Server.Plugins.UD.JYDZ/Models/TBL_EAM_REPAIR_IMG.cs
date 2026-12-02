using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_EAM_REPAIR_IMG")]
    public class TBL_EAM_REPAIR_IMG : ModelBase
    {
        public Int64 CREPAIR_ID { get; set; }
        public string CIMAGE_PATH { get; set; }
        public int CTYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTYPE_ZH { get 
            {
                switch (CTYPE)
                {
                    case 1:
                        return "故障图片";
                    case 2:
                        return "维修图片";
                    default:
                        return "其他图片";
                };
            } }

    }
}
