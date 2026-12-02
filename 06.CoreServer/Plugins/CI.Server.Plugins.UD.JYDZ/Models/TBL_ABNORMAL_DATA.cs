using CI.Server.Infrastructure;
using SqlSugar;
using System;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 异常数据表
    /// </summary>
    [SugarTable("TBL_ABNORMAL_DATA")]
    public class TBL_ABNORMAL_DATA : ModelBase
    {
        /// <summary>
        /// 异常类型：0-设备异常，1-药水异常
        /// </summary>
        [SugarColumn(ColumnDescription = "异常类型：0-设备异常，1-药水异常")]
        public int? CABNORMAL_TYPE { get; set; }

        /// <summary>
        /// 异常简介
        /// </summary>
        [SugarColumn(Length = 500, ColumnDescription = "异常简介")]
        public string CABNORMAL_DESC { get; set; }

        /// <summary>
        /// 处理人工号
        /// </summary>
        [SugarColumn(Length = 100, ColumnDescription = "处理人工号")]
        public string CHANDLE_BY { get; set; }

        /// <summary>
        /// 处理人姓名
        /// </summary>
        [SugarColumn(Length = 500, ColumnDescription = "处理人姓名")]
        public string CHANDLE_BY_NAME { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [SugarColumn(ColumnDescription = "处理时间")]
        public DateTime? CHANDLE_DATE { get; set; }

        /// <summary>
        /// 处理状态：0-未处理，1-已处理
        /// </summary>
        [SugarColumn(ColumnDescription = "处理状态：0-未处理，1-已处理")]
        public int? CHANDLE_STATE { get; set; }

        /// <summary>
        /// 涉及软件评估处理方案
        /// </summary>
        [SugarColumn(Length = 1000, ColumnDescription = "涉及软件评估处理方案")]
        public string CRELATE_SOFTWARE_METHOD { get; set; }

        /// <summary>
        /// 受影响生产料号
        /// </summary>
        [SugarColumn(Length = 100, ColumnDescription = "受影响生产料号")]
        public string CINFLUENCE_ITEM_NO { get; set; }

        /// <summary>
        /// 受影响LOT号
        /// </summary>
        [SugarColumn(Length = 100, ColumnDescription = "受影响LOT号")]
        public string CINFLUENCE_LOT_NO { get; set; }

        /// <summary>
        /// 报修记录ID
        /// </summary>
        [SugarColumn(ColumnDescription = "报修记录ID")]
        public long? CREPAIR_ID { get; set; }

        /// <summary>
        /// 药水化验项ID
        /// </summary>
        [SugarColumn(ColumnDescription = "药水化验项ID")]
        public long? CASSAY_ITEM_ID { get; set; }
    }
}