using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 验孔机记录报表
    /// </summary>
    [SugarTable("TBL_BD_THMReport")]
    public class TBL_BD_THMReport : ModelBase
    {

        /// <summary>
        /// 型号
        /// </summary>
        public string? CEQUIPMENT_MODEL_NAME { get; set; }

        /// <summary>
        /// LOT卡号
        /// </summary>
        public string? CMO_LOT { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public DateTime THM_DATETIME { get; set; }

        /// <summary>
        /// 班次
        /// </summary>
        public string? CSHIFT_NO { get; set; }

        /// <summary>
        /// 最小孔径
        /// </summary>
        public string? HOLE_PATH_MIN { get; set; }

        /// <summary>
        /// 传输速度
        /// </summary>
        public string? TRA_SPEED { get; set; }

        /// <summary>
        /// 检查数量
        /// </summary>
        public int? CHECK_NUM { get; set; }

        /// <summary>
        /// 不良数量
        /// </summary>
        public int? QTY_NUM { get; set; }

        /// <summary>
        /// 不良率
        /// </summary>
        public decimal? QTY_RATE { get; set; }

        /// <summary>
        /// 不良点：多孔
        /// </summary>
        public int? QTY_HOLE_MANY { get; set; }

        /// <summary>
        /// 不良点：少孔
        /// </summary>
        public int? QTY_HOLE_FEW { get; set; }

        /// <summary>
        /// 不良点：孔大
        /// </summary>
        public int? QTY_HOLE_BIG { get; set; }

        /// <summary>
        /// 不良点：孔小
        /// </summary>
        public int? QTY_HOLE_SMALL { get; set; }

        /// <summary>
        /// 不良点：孔未透
        /// </summary>
        public int? QTY_HOLE_PNO { get; set; }

        /// <summary>
        /// 不良点：披锋
        /// </summary>
        public int? QTY_BURR { get; set; }

        /// <summary>
        /// 不良点：孔塞
        /// </summary>
        public int? QTY_HOLE_PLUG { get; set; }

        /// <summary>
        /// 不良点：断刀
        /// </summary>
        public int? QTY_BREAK { get; set; }

        /// <summary>
        /// 不良点：孔损
        /// </summary>
        public int? QTY_HOLE_LOSE { get; set; }

        /// <summary>
        /// 结果判定
        /// </summary>
        public string? CINITIAL_NG { get; set; }

        /// <summary>
        /// 不良品处理
        /// </summary>
        public string? QTY_HANDLE { get; set; }

    }
}
