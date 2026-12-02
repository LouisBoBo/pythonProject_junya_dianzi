namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class SetPcsGetLotInfo_Args
    {
        /// <summary>
        /// lot卡号
        /// </summary>
        public string lotNo { get; set; }
        /// <summary>
        /// 设备编号，默认值RCP00001
        /// </summary>
        public string equipmentNo { get; set; } = "RCP00001";
        /// <summary>
        /// 工序编号，默认值LSP1
        /// </summary>
        public string processNo { get; set; } = "LSP1";
        /// <summary>
        /// 用户账号
        /// </summary>
        public string user { get; set; } = "";
    }
    public class SetPcsGetLotInfo_ReturnArgs
    {
        /// <summary>
        /// 型号
        /// </summary>
        public string ItemNo { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 工单数量
        /// </summary>
        public int Qty { get; set; }
        /// <summary>
        /// Pnl码坐标X
        /// </summary>
        public double PositionX { get; set; }
        /// <summary>
        /// Pnl码坐标Y
        /// </summary>
        public double PositionY { get; set; }
        /// <summary>
        /// 周期码坐标x
        /// </summary>
        public double? Position2X { get; set; }
        /// <summary>
        /// 周期码坐标y
        /// </summary>
        public double? Position2Y { get; set; }
    }
}
