using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// TBL_BD_THREEDREPORT
    /// </summary>
    [SugarTable("TBL_BD_THREEDREPORT")]
    public class TBL_BD_THREEDREPORT : ModelBase
    {

        /// <summary>
        /// 日期(三次元表单日期，单据第一列日期=日期+班次)
        /// </summary>
        public string? THREED_DATETIME { get; set; }

        /// <summary>
        /// 班次
        /// </summary>
        public string? CSHIFT_NO { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        public string? CJOB_NAME { get; set; }

        /// <summary>
        /// 层次
        /// </summary>
        public string? CLAYER { get; set; }

        /// <summary>
        /// 要求靶距：长边
        /// </summary>
        public string? RTD_SIDE { get; set; }

        /// <summary>
        /// 要求靶距：短边
        /// </summary>
        public string? RTD_DISTANCE { get; set; }

        /// <summary>
        /// 实测靶距：长边
        /// </summary>
        public string? ATD_LONG { get; set; }

        /// <summary>
        /// 实测靶距：短边
        /// </summary>
        public string? ATD_SHORT { get; set; }

        /// <summary>
        /// 偏差：长边
        /// </summary>
        public string? CDEVIATION_LONG { get; set; }

        /// <summary>
        /// 偏差：短边
        /// </summary>
        public string? CDEVIATION_SHORT { get; set; }

        /// <summary>
        /// 公差标准
        /// </summary>
        public string? CTOLERANCE { get; set; }

        /// <summary>
        /// 层间极差：长边
        /// </summary>
        public string? LAYER_LONG { get; set; }

        /// <summary>
        /// 层间极差：短边
        /// </summary>
        public string? LAYER_SHORT { get; set; }

        /// <summary>
        /// Core与Core之间极差：长边
        /// </summary>
        public string? CORE_LONG { get; set; }

        /// <summary>
        /// Core与Core之间极差：短边
        /// </summary>
        public string? CORE_SHORT { get; set; }

        /// <summary>
        /// 对角线：最大值
        /// </summary>
        public string? DIAGONAL_MAX { get; set; }

        /// <summary>
        /// 对角线：最小值
        /// </summary>
        public string? DIAGONAL_MIN { get; set; }

        /// <summary>
        /// 偏差值
        /// </summary>
        public string? CDEVIATION_VALUE { get; set; }

        /// <summary>
        /// 层间涨缩：左斜线
        /// </summary>
        public string? LAYER_LEFT { get; set; }

        /// <summary>
        /// 层间涨缩：右斜线
        /// </summary>
        public string? LAYER_RIGHT { get; set; }

        /// <summary>
        /// 对角线Core与Core：左斜线
        /// </summary>
        public string? CORE_LEFT { get; set; }

        /// <summary>
        /// 对角线Core与Core：右斜线
        /// </summary>
        public string? CORE_RIGHT { get; set; }

        /// <summary>
        /// 判定
        /// </summary>
        public string? CINITIAL_NG { get; set; }

        /// <summary>
        /// 层类型
        /// </summary>
        public string LAYER_TYPE { get; set; }

    }
}
