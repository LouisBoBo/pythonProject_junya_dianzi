using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 夹头动态测试
    /// </summary>
    [SugarTable("TBL_EAM_DRILL_RUNOUT")]
    public class TBL_EAM_DRILL_RUNOUT:ModelBase
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        public long CWC_ID { get; set; }

        /// <summary>
        /// 标准值
        /// </summary>
        public String CSTANDARD_VALUE { get; set; }

        /// <summary>
        /// SP值数量
        /// </summary>
        public Int32 CSP_QTY { get; set; }

        /// <summary>
        /// 主轴
        /// </summary>
        public Int32 CSP_INDEX { get; set; }

        /// <summary>
        /// 转速30
        /// </summary>
        public Decimal? CSPEED_30 { get; set; }

        /// <summary>
        /// 转速60
        /// </summary>
        public Decimal? CSPEED_60 { get; set; }

        /// <summary>
        /// 转速90
        /// </summary>
        public Decimal? CSPEED_90 { get; set; }

        /// <summary>
        /// 转速120
        /// </summary>
        public Decimal? CSPEED_120 { get; set; }

        /// <summary>
        /// 转速150
        /// </summary>
        public Decimal? CSPEED_150 { get; set; }
        /// <summary>
        /// 转速180
        /// </summary>
        public Decimal? CSPEED_180 { get; set; }
        /// <summary>
        /// 转速20
        /// </summary>
        public Decimal? CSPEED_20 { get; set; }
        /// <summary>
        /// 转速40
        /// </summary>
        public Decimal? CSPEED_40 { get; set; }

        /// <summary>
        /// 测试结果（判定）
        /// </summary>
        public String CRESULT { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public String CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CSAVE_NUMBER { get; set; }
    }
}
