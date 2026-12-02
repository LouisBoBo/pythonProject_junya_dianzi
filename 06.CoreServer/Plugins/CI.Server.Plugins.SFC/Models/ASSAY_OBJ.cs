namespace CI.Server.Plugins.SFC
{
    public class ASSAY_OBJ
    {
        public long CID
        {
            get; set;
        }
        public string CWC_NO
        {
            get; set;
        }
        public string CWC_NAME
        {
            get; set;
        }
        public string CMEDICINE_TANK_NO { get; set; }
        public string CMEDICINE_TANK_NAME { get; set; }
        public DateTime? CASSAY_TIME { get; set; }
        public string CSHIFT { get; set; }
        public string CASSAY_USER_NAME { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CSTART_VALUE { get; set; }//始值
        public string CEND_VALUE { get; set; }//终值
        public string CINPUT_VALUE { get; set; }
        public string CRETEST_VALUE { get; set; }//复测值
        public string CSTANDARD_VALUE { get; set; }
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
        public int CRESULT { get; set; }
        public string CREPLENISHMENT { get; set; }//补加量
        public string CREMARK { get; set; }
    }
}
