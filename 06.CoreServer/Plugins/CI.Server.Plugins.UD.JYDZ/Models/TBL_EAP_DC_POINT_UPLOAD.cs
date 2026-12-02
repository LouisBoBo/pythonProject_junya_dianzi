using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DC_POINT_UPLOAD : ModelBase
    {
        /// <summary>
        /// 机台编码
        /// </summary>
        [SugarColumn(ColumnName = "CMACHINE_CODE")]
        public string CMACHINE_CODE { get; set; }
        /// <summary>
        /// 当前批次号
        /// </summary>
        [SugarColumn(ColumnName = "CORDER_NO")]
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 当前产品型号
        /// </summary>
        [SugarColumn(ColumnName = "CITEM_NO")]
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 当前批次号
        /// </summary>
        [SugarColumn(ColumnName = "CLOT_NO")]
        public string CLOT_NO { get; set; }
        /// <summary>
        /// 当前产品条码
        /// </summary>
        [SugarColumn(ColumnName = "CBARCODE")]
        public string CBARCODE { get; set; }
        /// <summary>
        /// 开路数量
        /// </summary>
        [SugarColumn(ColumnName = "COPEN_QTY")]
        public int COPEN_QTY { get; set; }
        /// <summary>
        /// 短路数量
        /// </summary>
        [SugarColumn(ColumnName = "CSHORT_QTY")]
        public int CSHORT_QTY { get; set; }
        /// <summary>
        /// 微开数量
        /// </summary>
        [SugarColumn(ColumnName = "CMICRO_OPEN_QTY")]
        public int CMICRO_OPEN_QTY { get; set; }
        /// <summary>
        /// 微短数量
        /// </summary>
        [SugarColumn(ColumnName = "CMICRO_SHORT_QTY")]
        public int CMICRO_SHORT_QTY { get; set; }
        /// <summary>
        /// 好板数
        /// </summary>
        [SugarColumn(ColumnName = "COK_QTY")]
        public int COK_QTY { get; set; }
        /// <summary>
        /// 坏板数量
        /// </summary>
        [SugarColumn(ColumnName = "CNG_QTY")]
        public int CNG_QTY { get; set; }
        /// <summary>
        /// 不确定数量
        /// </summary>
        [SugarColumn(ColumnName = "CUNCERTAINTY_QTY")]
        public int CUNCERTAINTY_QTY { get; set; }
        /// <summary>
        /// 直通率
        /// </summary>
        [SugarColumn(ColumnName = "CTHROUGH_RATE")]
        public double CTHROUGH_RATE { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        [SugarColumn(ColumnName = "CUSER")]
        public string CUSER { get; set; }
        /// <summary>
        /// 检查时间
        /// </summary>
        [SugarColumn(ColumnName = "CTEST_TIME")]
        public DateTime CTEST_TIME { get; set; }
        /// <summary>
        /// 检查结果
        /// </summary>
        [SugarColumn(ColumnName = "CRESULT")]
        public string CRESULT { get; set; }
        /// <summary>
        /// 绝缘电压
        /// </summary>
        [SugarColumn(ColumnName = "CINSULATION_VOLT")]
        public string CINSULATION_VOLT { get; set; }
        /// <summary>
        /// 绝缘阀值
        /// </summary>
        [SugarColumn(ColumnName = "CINSULATION_TH")]
        public string CINSULATION_TH { get; set; }
        /// <summary>
        /// 导通阀值
        /// </summary>
        [SugarColumn(ColumnName = "CCONDUCTION_TH")]
        public string CCONDUCTION_TH {  get; set; }

        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAP_DC_POINT_UPLOAD_ITEM> PointData {  get; set; }

    }
}
