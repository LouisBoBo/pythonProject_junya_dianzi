namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class MesInOutByPnl_Args 
    {
        /// <summary>
        /// 条码
        /// </summary>
        public string[] Barcode { get; set; }
        /// <summary>
        /// 相机地址
        /// </summary>
        public string CameraIP { get; set; }
    }
    public class cuPNL_TrackInOut_Args
    {
        /// <summary>
        /// PNL码
        /// </summary>
        public string PNL { get; set; }
        /// <summary>
        /// 工序
        /// </summary>
        public string Spec { get; set; }
        /// <summary>
        /// 上下机设备
        /// </summary>
        public string Equipment { get; set; }
        /// <summary>
        /// 员工账号
        /// </summary>
        public string Employee { get; set; } = "";
        /// <summary>
        /// 读码器名称(名称中包含"进板"为上机，"出板"为下机)
        /// </summary>
        public string Scanner { get; set; }
        /// <summary>
        /// 工厂
        /// </summary>
        public string Factory { get; set; } = "B2F";
    }
    public class cuPNL_TrackInOut_ReturnArgs 
    {
        /// <summary>
        /// 上下机结果
        /// </summary>
        public bool? Success { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        public string Msg { get; set; }
        /// <summary>
        /// 条码
        /// </summary>
        public string Barcode { get; set; }
    }
}
