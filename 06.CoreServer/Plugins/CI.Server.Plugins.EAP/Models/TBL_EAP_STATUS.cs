using SqlSugar;

namespace CI.Server.Plugins.EAP
{
    [SugarTable("TBL_EAP_STATUS")]
    public class TBL_EAP_STATUS
    {
        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long CID { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public int? CDEVICE_ID { get; set; }

        /// <summary>
        /// 设备时间
        /// </summary>
        public DateTime? CMACHINE_TIME { get; set; }

        /// <summary>
        /// 机器编码
        /// </summary>
        public string CMACHINE_NAME { get; set; }

        /// <summary>
        /// 机器ID
        /// </summary>
        public string CMACHINE_USER { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string CFILE_NAME { get; set; }

        public string CTEXT { get; set; }

        public int? CSTATUS { get; set; }

        public DateTime? CDEVICE_TIME { get; set; }

        public double? CTIME_DIFFERENCE { get; set; }

        public int? CMANUAL_STATUS { get; set; }

        public string CUNIT_STATUS { get; set; }

        public DateTime? CSTATUS_START_TIME { get; set; }

        public decimal? CDURATION { get; set; }

        public decimal? CQTY { get; set; }

        public decimal? CPROGRESS { get; set; }

        public string CLOT { get; set; }

        public string CITEM_NO { get; set; }

        public string CVERSION { get; set; }

        public double? COEE { get; set; }

        public string CEXTRA { get; set; }

        public string CREMARK { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? CDATETIME_MODIFIED { get; set; }
    }
}