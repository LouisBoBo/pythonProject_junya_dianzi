using SqlSugar;

namespace CI.Server.Plugins.EAP
{
    /// <summary>
    /// 稼动率
    /// </summary>
    [SugarTable("TBL_EAP_OEE")]
    public class TBL_EAP_OEE
    {
        /// <summary>
        /// 唯一ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long CID { get; set; }

        public int? CDEVICE_ID { get; set; }

        public DateTime? CSHIFT_DATE { get; set; }

        public string CSHIFT_NO { get; set; }

        public decimal? CWORK { get; set; }

        public decimal? CTOTAL { get; set; }

        public double? COEE { get; set; }

        public string CMACHINE_CODE { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? CDATETIME_MODIFIED { get; set; }
    }
}