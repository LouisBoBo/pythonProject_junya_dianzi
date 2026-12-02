namespace CI.Server.Plugins.QM.IPQC.Models
{
    public class IPQC_ITEM_PROCESS
    {
        public long CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public long CPROCESS_ID { get; set; }
        public string CPROCESS_NAME { get; set; }
        public long CTEMPLATE_ID { get; set; }
        public long CTEMP_ID { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public long CTEMPLATE_ITEM_ID { get; set; }
        public long CTEMP_ITEM_ID { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }

        public decimal? CSTANDARD { get; set; }
        public decimal? CMAX_STANDARD { get; set; }
        public decimal? CMIN_STANDARD { get; set; }
        public decimal? CMAX_TOLERANCE { get; set; }
        public decimal? CMIN_TOLERANCE { get; set; }
        public decimal? CMAX_WARN { get; set; }
        public decimal? CMIN_WARN { get; set; }
        public decimal? CREAL_MAX_STANDARD { get; set; }
        public decimal? CREAL_MIN_STANDARD { get; set; }
        public string CINSPECTION_TYPE { get; set; }
        public string CCOMPARE_SYMBOL { get; set; }
        public int CTYPE { get; set; }
        public string CREMARK { get; set; }


    }
}
