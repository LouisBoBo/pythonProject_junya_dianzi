using SqlSugar;

namespace CI.Server.Plugins.EAP
{
    [SugarTable("TBL_EAP_HTEST")]
    public class TBL_EAP_HTEST
    {
        /// <summary>
        /// 唯一ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long CID { get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>
        public string CMACHINE_CODE { set; get; }

        /// <summary>
        /// 工单号
        /// </summary>
        public string CORDER_NO { set; get; }

        /// <summary>
        /// 料号
        /// </summary>
        public string CITEM_NO { set; get; }

        /// <summary>
        /// PNL码
        /// </summary>
        public string CBARCODE { get; set; }

        /// <summary>
        /// 测试架型号
        /// </summary>
        public string CTEST_MODEL { get; set; }

        /// <summary>
        /// 测试数量
        /// </summary>
        public int CTEST_QTY { get; set; }

        /// <summary>
        /// 开路数量
        /// </summary>
        public int COPEN_QTY { get; set; }

        /// <summary>
        /// 短路数量
        /// </summary>
        public int CSHORT_QTY { get; set; }

        /// <summary>
        /// 开短路数量
        /// </summary>
        public int COPEN_SHORT_QTY { get; set; }

        /// <summary>
        /// 微开数量
        /// </summary>
        public int CMICIRO_OPEN_QTY { set; get; }

        /// <summary>
        /// 微短数量
        /// </summary>
        public int CMICRO_SHORT_QTY { set; get; }

        /// <summary>
        /// 四线不良数量
        /// </summary>
        public int CPOOR_FOURTH_LINE_QTY { set; get; }

        /// <summary>
        /// 合格数量
        /// </summary>
        public int CPASS_QTY { set; get; }

        /// <summary>
        /// 合格率
        /// </summary>
        public string CYIELD_RETE { get; set; }

        /// <summary>
        /// 测试电压
        /// </summary>
        public string CTEST_VOLT { get; set; }

        /// <summary>
        /// 绝缘电阻
        /// </summary>
        public string CINSULATION_RESIST { get; set; }

        /// <summary>
        /// 导通电阻
        /// </summary>
        public string CCONDUCTION_RESIST { get; set; }

        /// <summary>
        /// 测试开始时间
        /// </summary>
        public DateTime? CSTART_TIME { get; set; }

        /// <summary>
        /// 测试结束时间
        /// </summary>
        public DateTime? CEND_TIME { get; set; }

        /// <summary>
        /// 测试结果
        /// </summary>
        public string CRESULT { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CDATETIME_CREATED { get; set; }
    }
}