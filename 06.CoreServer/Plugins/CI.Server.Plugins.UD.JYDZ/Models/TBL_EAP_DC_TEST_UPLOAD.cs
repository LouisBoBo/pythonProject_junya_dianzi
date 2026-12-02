using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DC_TEST_UPLOAD : ModelBase
    {
        /// <summary>
        /// 机台编码
        /// </summary>
        public string CMACHINE_CODE { get; set; }
        /// <summary>
        /// 当前批次号
        /// </summary>
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 当前产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 当前批次号
        /// </summary>
        public string CLOT_NO { get; set; }
        /// <summary>
        /// 当前产品条码
        /// </summary>
        public string CBARCODE { get; set; }
        /// <summary>
        /// 开路数量
        /// </summary>
        public int COPEN_QTY { get; set; }
        /// <summary>
        /// 短路数量
        /// </summary>
        public int CSHORT_QTY { get; set; }
        /// <summary>
        /// 微开数量
        /// </summary>
        public int CMICRO_OPEN_QTY { get; set; }
        /// <summary>
        /// 微短数量
        /// </summary>
        public int CMICRO_SHORT_QTY { get; set; }
        /// <summary>
        /// 好板数
        /// </summary>
        public int COK_QTY { get; set; }
        /// <summary>
        /// 坏板数量
        /// </summary>
        public int CNG_QTY { get; set; }
        /// <summary>
        /// 不确定数量
        /// </summary>
        public int CUNCERTAINTY_QTY { get; set; }
        /// <summary>
        /// 直通率
        /// </summary>
        public double CTHROUGH_RATE { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string CUSER { get; set; }
        /// <summary>
        /// 检查时间
        /// </summary>
        public DateTime CTEST_TIME { get; set; }
        /// <summary>
        /// 检查结果
        /// </summary>
        public string CRESULT { get; set; }
        /// <summary>
        /// 绝缘电压
        /// </summary>
        public string CINSULATION_VOLT { get; set; }
        /// <summary>
        /// 绝缘阀值
        /// </summary>
        public string CINSULATION_TH { get; set; }
        /// <summary>
        /// 导通阀值
        /// </summary>
        public string CCONDUCTION_TH { get; set; }

        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAP_DC_TEST_UPLOAD_ITEM> Defects { get; set; }
    }
}
