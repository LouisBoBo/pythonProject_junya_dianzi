using SqlSugar;

namespace CI.Server.Plugins.EAP
{
    /// <summary>
    /// 设备报警表
    /// </summary>
    [SugarTable("TBL_EAP_ALARM")]
    public class TBL_EAP_ALARM
    {
        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long CID { get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>
        public string CMACHINE_CODE { get; set; }

        /// <summary>
        /// 报警代码
        /// </summary>
        public string CERROR_NO { get; set; }

        /// <summary>
        /// 报警信息
        /// </summary>
        public string CERROR_MESSAGE { get; set; }

        /// <summary>
        /// 报警等级
        /// </summary>
        public int? CALERT_LEVEL { get; set; }

        /// <summary>
        /// 报警开始时间
        /// </summary>
        public DateTime? CSTART_TIME { get; set; }

        /// <summary>
        /// 报警结束时间
        /// </summary>
        public DateTime? CEND_TIME { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        public string CITEM_NO { get; set; }

        /// <summary>
        /// LOT号
        /// </summary>
        public string CLOT_NO { get; set; }

        /// <summary>
        /// 接口上传过来的唯一ID
        /// </summary>
        public string CALARM_ID { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? CDATETIME_MODIFIED { get; set; }
    }
}