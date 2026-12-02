using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 夹头扭力测试
    /// </summary>
    [SugarTable("TBL_EAM_DRILL_TWISTING_FORCE")]
    public class TBL_EAM_DRILL_TWISTING_FORCE:ModelBase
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
        /// 主轴转速
        /// </summary>
        public Decimal CSP_QTY { get; set; }

        /// <summary>
        /// SP1
        /// </summary>
        public Decimal? CSP1 { get; set; }

        /// <summary>
        /// SP2
        /// </summary>
        public Decimal? CSP2 { get; set; }

        /// <summary>
        /// SP3
        /// </summary>
        public Decimal? CSP3 { get; set; }

        /// <summary>
        /// SP4
        /// </summary>
        public Decimal? CSP4 { get; set; }

        /// <summary>
        /// SP5
        /// </summary>
        public Decimal? CSP5 { get; set; }

        /// <summary>
        /// SP6
        /// </summary>
        public Decimal? CSP6 { get; set; }

		public Decimal? CSP7 { get; set; }
		public Decimal? CSP8 { get; set; }
		public Decimal? CSP9 { get; set; }
		public Decimal? CSP10 { get; set; }
		public Decimal? CSP11 { get; set; }
		public Decimal? CSP12 { get; set; }

		/// <summary>
		/// 检测结果
		/// </summary>
		public String CRESULT { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public String CREMARK { get; set; }
        /// <summary>
        /// 轴数
        /// </summary>
        public String CNumberofaxes { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CSAVE_NUMBER { get; set; }


        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; } = "";
		[SugarColumn(IsIgnore = true)]
		public string CWC_NAME { get; set; } = "";

		[SugarColumn(IsIgnore = true)]
		public string CDISPLAY_NAME { get; set; } = "";

	}
}
