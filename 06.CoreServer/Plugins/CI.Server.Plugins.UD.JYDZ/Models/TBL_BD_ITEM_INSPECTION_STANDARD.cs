using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_BD_ITEM_INSPECTION_STANDARD")]
    public class TBL_BD_ITEM_INSPECTION_STANDARD : ModelBase
    {
        public Int64 CITEM_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        public Int64 CPROCESS_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        public Int64 CTEMP_ID { get; set; }
        public Int64 CTEMP_ITEM_ID { get; set; }
        public string CSTANDARD { get; set; }
        public decimal? CMAX_STANDARD { get; set; }
        public decimal? CMIN_STANDARD { get; set; }
        //预警值上限
        public decimal? CMAX_WARN { get; set; }
        //预警值下限
        public decimal? CMIN_WARN { get; set; }
        public decimal? CMAX_TOLERANCE { get; set; }
        public decimal? CMIN_TOLERANCE { get; set; }
        public decimal? CREAL_MAX_STANDARD { get; set; }
        public decimal? CREAL_MIN_STANDARD { get; set; }
        public string CINSPECTION_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CINSPECTION_TYPE_NAME { get; set; }
        public string CCOMPARE_SYMBOL { get; set; }
        public int CTYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTYPE_NAME
        {
            get
            {
                var name = "";
                switch (CTYPE)
                {
                    case 1:
                        name = "按上下限";
                        break;
                    case 2:
                        name = "比较符";
                        break;
                    default:
                        break;
                }
                return name;
            }
        }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSTANDARD_VALUE { get; set; }
    }
}
