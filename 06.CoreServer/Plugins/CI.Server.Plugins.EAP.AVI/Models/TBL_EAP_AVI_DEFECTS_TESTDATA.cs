using CI.Server.Infrastructure;
using SqlSugar;


namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("TBL_EAP_AVI_DEFECTS_TESTDATA")]
    public class TBL_EAP_AVI_DEFECTS_TESTDATA : ModelBase
    {
        public long? CAVI_DATA_ID { get; set; }
        public string COORDINATE { get; set; }
        public string CPOSITION { get; set; }
        public string CNG_NO { get; set; }
        public string CNG_CONTENT { get; set; }
        public int? CIS_FLAG { get; set; }
        public string CDEFECT_TYPE { get; set; }
        public string CDEFECT_NO { get; set; }
        public string CIMG_PATH { get; set; }
        public string CLAYER { get; set; }

        public string CMACHINE_CODE { get; set; }
        public DateTime? CTEST_TIME { get; set; }
    }
}