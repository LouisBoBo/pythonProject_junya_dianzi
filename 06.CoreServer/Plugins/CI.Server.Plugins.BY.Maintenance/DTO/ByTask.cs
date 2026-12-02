namespace CI.Server.Plugins.BY.Maintenance.DTO
{
    public class ByTask
    {
        public long CWC_ID { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string? CWC_NO { get; set; }

        public string CWC_NAME { get; set; }

        public string CPROCESS_NAME { get; set; }

        public long CTEMP_ID { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        public string CTEMP_NO { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string CTEMP_NAME { get; set; }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

        /// <summary>
        /// 报表输出方式，1：通用报表 2：自定义报表
        /// </summary>
        public int CREPORT_SHOW_KIND { get; set; }

        /// <summary>
        /// 文件管控编号
        /// </summary>
        public string? CTEMP_VERSION { get; set; }

        /// <summary>
        /// 计划月份
        /// </summary>
        public string CMONTH { get; set; }

        /// <summary>
        /// 计划具体天
        /// </summary>
        public string CDAY { get; set; }

        /// <summary>
        /// 保养开始时间
        /// </summary>
        public string CMAINTENANCE_START_TIME { get; set; }

        public int FREQ_HOUR { get; set; }

        public DateTime ToTalStart { get; set; }

        public DateTime ToTalEnd { get; set; }

        public int TotalHours { get; set; }

        /// <summary>
        /// 主表ID
        /// </summary>
        public long CHID { get; set; }
    }
}
