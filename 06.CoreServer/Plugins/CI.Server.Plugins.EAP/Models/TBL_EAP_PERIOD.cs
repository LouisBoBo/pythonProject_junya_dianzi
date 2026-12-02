using SqlSugar;

namespace CI.Server.Plugins.EAP
{
    /// <summary>
    /// 状态碎片图
    /// </summary>
    [SugarTable("TBL_EAP_PERIOD")]
    public class TBL_EAP_PERIOD
    {
        /// <summary>
        /// 唯一ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long CID { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public int? CDEVICE_ID { get; set; }

        /// <summary>
        /// 设备状态
        /// </summary>
        public int? CSTATUS { get; set; }

        /// <summary>
        /// 状态开始时间
        /// </summary>
        public DateTime? CSTART_TIME { get; set; }

        /// <summary>
        /// 状态结束时间
        /// </summary>
        public DateTime? CEND_TIME { get; set; }

        /// <summary>
        /// 当趟状态是否结束标识 Y表示结束 N表示未结束
        /// </summary>
        public string CIS_END { get; set; }
    }
}