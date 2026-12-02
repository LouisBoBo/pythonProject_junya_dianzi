namespace CI.Server.Plugins.EAP
{
    /// <summary>
    /// 接收设备状态
    /// </summary>
    public class EapStatus
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string MachineCode { get; set; }

        /// <summary>
        /// 设备状态
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 设备上传时间
        /// </summary>
        public DateTime? MachineTime { get; set; }
    }

    /// <summary>
    /// 接收设备报警
    /// </summary>
    public class EapAlarm
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string MachineCode { get; set; }

        /// <summary>
        /// 报警编码
        /// </summary>
        public string ErrorNo { get; set; }

        /// <summary>
        /// 报警信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 报警等级
        /// </summary>
        public int? AlarmLevel { get; set; }

        /// <summary>
        /// 报警开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 报警结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 当前产品型号
        /// </summary>
        public string ItemNo { get; set; }

        /// <summary>
        /// 当前工单批次号
        /// </summary>
        public string LotNo { get; set; }

        /// <summary>
        /// 报警时的唯一id，同一报警的id一致
        /// </summary>
        public string Id { get; set; }
    }

    /// <summary>
    /// 接收稼动率数据
    /// </summary>
    public class EapOee
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string MachineCode { get; set; }

        /// <summary>
        /// 设备稼动率
        /// </summary>
        public double? Oee { get; set; }

        /// <summary>
        /// 班次开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 班次结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 设备上传稼动率的时间
        /// </summary>
        public DateTime? MachineTime { get; set; }
    }
}