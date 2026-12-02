namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    public class DrillEachAxleOeeDTO
    {
        public string CFACTORY { get; set; }
        public string CDEVICE_NO { get; set; }
        public string CDEVICE_NAME { get; set; }
        public int CAXLE_NO { get; set; }
        public decimal CWORK { get; set; }
        public decimal CTOTAL { get; set; }
        public decimal COEE_RATE { get; set; }
        public DateTime CSHIFT_DATE { get; set; }

    }

    public class DrillEachAxleOeeResultDTO
    {
        /// <summary>
        /// 工厂
        /// </summary>
        public string CFACTORY { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string CDEVICE_NO { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string CDEVICE_NAME { get; set; }

        /// <summary>
        /// 主轴1 稼动率
        /// </summary>
        public string CAXLE_ONE_OEE_RATE_TXT { get; set; }
        /// <summary>
        /// 主轴2 稼动率
        /// </summary>
        public string CAXLE_TWO_OEE_RATE_TXT { get; set; }
        /// <summary>
        /// 主轴3 稼动率
        /// </summary>
        public string CAXLE_THREE_OEE_RATE_TXT { get; set; }
        /// <summary>
        /// 主轴4 稼动率
        /// </summary>
        public string CAXLE_FOUR_OEE_RATE_TXT { get; set; }
        /// <summary>
        /// 主轴5 稼动率
        /// </summary>
        public string CAXLE_FIVE_OEE_RATE_TXT { get; set; }
        /// <summary>
        /// 主轴6 稼动率
        /// </summary>
        public string CAXLE_SIX_OEE_RATE_TXT { get; set; }

        /// <summary>
        /// 主轴1 稼动率
        /// </summary>
        public decimal CAXLE_ONE_OEE_RATE { get; set; }
        /// <summary>
        /// 主轴2 稼动率
        /// </summary>
        public decimal CAXLE_TWO_OEE_RATE { get; set; }
        /// <summary>
        /// 主轴3 稼动率
        /// </summary>
        public decimal CAXLE_THREE_OEE_RATE { get; set; }
        /// <summary>
        /// 主轴4 稼动率
        /// </summary>
        public decimal CAXLE_FOUR_OEE_RATE { get; set; }
        /// <summary>
        /// 主轴5 稼动率
        /// </summary>
        public decimal CAXLE_FIVE_OEE_RATE { get; set; }
        /// <summary>
        /// 主轴6 稼动率
        /// </summary>
        public decimal CAXLE_SIX_OEE_RATE { get; set; }
        /// <summary>
        /// 平均稼动率
        /// </summary>
        public string CAXLE_AVG_OEE_RATE_TXT
        {
            get
            {
                return AVGOEERATE.ToString("P");
            }
        }

        public decimal AVGOEERATE
        {
            get
            {
                return (CAXLE_ONE_OEE_RATE + CAXLE_TWO_OEE_RATE + CAXLE_THREE_OEE_RATE + CAXLE_FOUR_OEE_RATE + CAXLE_FIVE_OEE_RATE + CAXLE_SIX_OEE_RATE) / 6;
            }
        }


        /// <summary>
        /// 日期
        /// </summary>
        public DateTime CSHIFT_DATE { get; set; }

        /// <summary>
        /// 日期 txt
        /// </summary>
        public string CSHIFT_DATE_TXT { get; set; }

    }
}
