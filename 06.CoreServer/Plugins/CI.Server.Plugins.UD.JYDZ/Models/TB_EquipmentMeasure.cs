using CI.Server.Infrastructure;
using CsvHelper.Configuration.Attributes;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TB_EquipmentMeasure")]
    public class TB_EquipmentMeasure: ModelBase
    {
        public string CNAME_CREATED { get; set; }
        public string CNAME_MODIFIED { get; set; }
        public string YQLC { get; set; }
        public string BCWT { get; set; }
        public string BCWTLC { get; set; }
        public string FDZ { get; set; }
        public string YC { get; set; }
        public string XZLX { get; set; }
        public string XZRQ { get; set; }
        public string XCXZRQ { get; set; }
        public int XZPL { get; set; }
        public string Result { get; set; }
        public string Status { get; set; }
        public string XZCKGF { get; set; }
        public string JSZZ { get; set; }
        public string BCWTGF { get; set; }
        public string FHGFSM { get; set; }
        public string BGBH { get; set; }
        public int AlarmDays { get; set; }
    }

    [SugarTable("TB_EquipmentCheck")]
    public class TB_EquipmentCheck: ModelBase
    {
        public string CNAME_CREATED { get; set; }
        public string CNAME_MODIFIED { get; set; }
        public long PID { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int Status { get; set; } = 0;
        public string XYSJ { get; set; }
        public string CheckUser { get; set; }
        public string CheckName { get; set; }
        public DateTime CheckTime { get; set; }
        [SugarColumn(IsIgnore = true)]
        public IFormFile Attachment { get; set; }
    }
}
