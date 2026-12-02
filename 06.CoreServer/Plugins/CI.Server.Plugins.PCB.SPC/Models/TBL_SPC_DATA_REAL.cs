using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_DATA_REAL")]
    public class TBL_SPC_DATA_REAL : ModelBase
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
        /// <summary>
        /// 原因分析
        /// </summary>
        public string CREASON_ANALYSIS { get; set; }
        /// <summary>
        /// 纠正措施
        /// </summary>
        public string CREDRESS_MEASURE { get; set; }
        /// <summary>
        /// 工艺审核人
        /// </summary>
        public string CCRAFT_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCRAFT_AUDIT_MAN_NAME { get; set; }
        /// <summary>
        /// 工艺审核时间
        /// </summary>
        public DateTime? CCRAFT_AUDIT_TIME { get; set; }
        /// <summary>
        /// 工艺审核状态
        /// </summary>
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
        /// <summary>
        /// IPQA审核人
        /// </summary>
        public string CIPQA_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIPQA_AUDIT_MAN_NAME { get; set; }
        /// <summary>
        /// IPQA审核时间
        /// </summary>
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
        /// <summary>
        /// 品保审核人
        /// </summary>
        public string CQA_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CQA_AUDIT_MAN_NAME { get; set; }
        /// <summary>
        /// 品保审核时间
        /// </summary>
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
        /// <summary>
        /// 品质工程审核人
        /// </summary>
        public string CQUALITY_AUDIT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CQUALITY_AUDIT_MAN_NAME { get; set; }
        /// <summary>
        /// CQUALITY_AUDIT_TIME
        /// </summary>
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
        public decimal CINPUT_VALUE {
            get
            {
                
                return CVALUE;
            }
            set
            {

            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CVALUE_NG_REASON {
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
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CVARIABLE_NAME { get; set; }
    }
}
