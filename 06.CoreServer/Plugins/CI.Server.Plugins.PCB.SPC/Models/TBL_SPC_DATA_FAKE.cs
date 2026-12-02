using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_DATA_FAKE")]
    public class TBL_SPC_DATA_FAKE : ModelBase
    {
        public long CVARIABLE_ID { get; set; }
        public DateTime CINPUT_TIME { get; set; }
        public decimal CVALUE { get; set; }
        //1代表单值图上图,2代表单值图下图
        //3代表均值图上图，4代表均值图下图
        public int CTYPE { get; set; }
        public string CIS_NG { get; set; }
        public string CNG_REASON { get; set; }
        public decimal CINPUT_VALUE1 { get; set; }
        public decimal CINPUT_VALUE2 { get; set; }
        public decimal CINPUT_VALUE3 { get; set; }
        public decimal CINPUT_VALUE4 { get; set; }
        public decimal CINPUT_VALUE5 { get; set; }
        public decimal CINPUT_VALUE6 { get; set; }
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

        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public decimal CINPUT_VALUE
        {
            get
            {

                return CVALUE;
            }
            set
            {

            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CVALUE_NG_REASON
        {
            get
            {

                return CNG_REASON;
            }
            set
            {

            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWORKSHOP { get; set; }
        public long? CITEM_ID { get; set; }
        public long? CSOURCE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CVARIABLE_NAME { get; set; }
    }
}
