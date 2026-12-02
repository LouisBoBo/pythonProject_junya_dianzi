using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_NG_DATA1")]
    public class TBL_SPC_NG_DATA1 : ModelBase
    {
        public string CCHART_TYPE { get; set; }
        public int? CTYPE { get; set; }
        public long? CPROCESS_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        public long? CWC_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public string CITEM_NAME { get; set; }
        public DateTime? CINPUT_TIME { get; set; }
        public string CINPUT_VALUE1 { get; set; }
        public string CINPUT_VALUE2 { get; set; }
        public string CINPUT_VALUE3 { get; set; }
        public string CINPUT_VALUE4 { get; set; }
        public string CINPUT_VALUE5 { get; set; }
        public string CINPUT_VALUE6 { get; set; }
        public string CVALUE_NG_REASON { get; set; }
        public string CDIFF_VALUE_NG_REASON { get; set; }
        public string CREASON_ANALYSIS { get; set; }
        public string CREDRESS_MEASURE { get; set; }
        public string CCRAFT_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCRAFT_AUDIT_MAN_NAME { get; set; }
        public DateTime? CCRAFT_AUDIT_TIME { get; set; }
        public int? CCRAFT_AUDIT_STATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCRAFT_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CCRAFT_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        public string CIPQA_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQA_AUDIT_MAN_NAME { get; set; }
        public DateTime? CIPQA_AUDIT_TIME { get; set; }
        public int? CIPQA_AUDIT_STATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQA_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CIPQA_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        public string CQA_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CQA_AUDIT_MAN_NAME { get; set; }
        public DateTime? CQA_AUDIT_TIME { get; set; }
        public int? CQA_AUDIT_STATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CQA_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CQA_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        public string CQUALITY_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CQUALITY_AUDIT_MAN_NAME { get; set; }
        public DateTime? CQUALITY_AUDIT_TIME { get; set; }
        public int? CQUALITY_AUDIT_STATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CQUALITY_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CQUALITY_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
    }
}