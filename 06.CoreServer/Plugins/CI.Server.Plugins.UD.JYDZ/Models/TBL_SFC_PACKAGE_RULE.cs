using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 包装规则表
    /// </summary>
    [SugarTable("TBL_SFC_PACKAGE_RULE")]
    public class TBL_SFC_PACKAGE_RULE : ModelBase
    {
        /// <summary>
        /// 规则名称
        /// </summary>
        public string CRULE_NAME { get; set; }
        public int CRULE_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CRULE_TYPE_NAME { get; set; }
        /// <summary>
        /// 是否混产品
        /// </summary>
        public string CIS_MULTI_ITEM { get; set; } = "N";
        /// <summary>
        /// 是否混工单
        /// </summary>
        public string CIS_MULTI_ORDER { get; set; } = "N";
        /// <summary>
        /// 是否混周期
        /// </summary>
        public string CIS_MULTI_CYCLE { get; set; } = "N";
        /// <summary>
        /// 是否混批次
        /// </summary>
        public string CIS_MULTI_LOT { get; set; } = "N";
        /// <summary>
        /// 是否混叉位
        /// </summary>
        public string CIS_MULTI_X { get; set; } = "N";
        /// <summary>
        /// 长
        /// </summary>
        public decimal? CLEN { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public decimal? CWIDTH { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public decimal? CHEIGHT { get; set; }
        /// <summary>
        /// 净重
        /// </summary>
        public decimal? CPKG_WEIGHT { get; set; }
        /// <summary>
        /// 毛重
        /// </summary>
        public decimal? CTOTAL_WEIGHT { get; set; }
        /// <summary>
        /// 误差
        /// </summary>
        public decimal? CDEVIATION { get; set; }
        /// <summary>
        /// 每箱标准数
        /// </summary>
        public decimal? CMAX_QTY { get; set; } = 0;
        /// <summary>
        /// 单包数量
        /// </summary>
        public decimal? CMIN_QTY { get; set; } = 0;
        /// <summary>
        /// 纸箱类型
        /// </summary>
        public string CBOX_TYPE { get; set; }
        /// <summary>
        /// 叉位运算规则
        /// </summary>
        public int? CFAIL_RULE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CFAIL_RULE_NAME { get; set; }
        public string CREMARK { get; set; }
        /// <summary>
        /// 隔板重量
        /// </summary>
        public decimal? CBOX_WEIGHT { get; set; } = 0;
    }
}
