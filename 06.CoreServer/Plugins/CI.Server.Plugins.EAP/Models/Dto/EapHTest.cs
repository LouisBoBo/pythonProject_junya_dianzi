namespace CI.Server.Plugins.EAP
{
    public class EapHTest
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string MachineCode { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        public string OrderNo { set; get; }
        /// <summary>
        /// 料号
        /// </summary>
        public string ItemNo { set; get; }
        /// <summary>
        /// 当前板条码
        /// </summary>
        public string BarCode { set; get; }
        /// <summary>
        /// 测试架型号
        /// </summary>
        public string TestModel { set; get; }
        /// <summary>
        /// 测试数量
        /// </summary>
        public string TestQty { set; get; }
        /// <summary>
        /// 开路数量
        /// </summary>
        public string OpenQty { set; get; }
        /// <summary>
        /// 短路数量
        /// </summary>
        public string ShortQty { set; get; }
        /// <summary>
        /// 开短路数量
        /// </summary>
        public string OpenShortQty { set; get; }
        /// <summary>
        /// 微开数量
        /// </summary>
        public string MiciroOpenQty { set; get; }
        /// <summary>
        /// 微短数量
        /// </summary>
        public string MiciroShortQty { set; get; }
        /// <summary>
        /// 四线不良数量
        /// </summary>
        public string PoorFourthLineQty { set; get; }
        /// <summary>
        /// PASS数量
        /// </summary>
        public string PassQty { set; get; }
        /// <summary>
        /// PASS概率
        /// </summary>
        public string YieldRate { set; get; }
        public string YieldRete { set; get; }
        /// <summary>
        /// 测试电压
        /// </summary>
        public string TestVolt { set; get; }
        /// <summary>
        /// 绝缘电阻
        /// </summary>
        public string InsulationResist { set; get; }
        /// <summary>
        /// 导通电阻
        /// </summary>
        public string ConductionResist { set; get; }
        /// <summary>
        /// 测试开始时间
        /// </summary>
        public DateTime? StartTime { set; get; }
        /// <summary>
        /// 测试结束时间
        /// </summary>
        public DateTime? EndTime { set; get; }
        /// <summary>
        /// 测试结果
        /// </summary>
        public string Result { set; get; }
        /// <summary>
        /// 详细测试数据
        /// </summary>
        public List<EapHTestData>? Detailed { set; get; }
    }

    /// <summary>
    /// 电测试机详细结果
    /// </summary>
    public class EapHTestData
    {
        /// <summary>
        /// 坐标
        /// </summary>
        public string Coordinate { set; get; }
        /// <summary>
        /// 设定值(目标值)
        /// </summary>
        public string Target { set; get; }
        /// <summary>
        /// 实测值(测试值)
        /// </summary>
        public string Value { set; get; }
        /// <summary>
        /// 结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 单元号
        /// </summary>
        public string Unit { set; get; }
    }
}