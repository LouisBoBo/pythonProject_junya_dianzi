using Org.BouncyCastle.Bcpg.OpenPgp;
using System.Security.Permissions;

namespace CI.Server.Plugins.TPM.PointInspection
{
    public class InpectItemDto
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        public string CWC_NAME { get; set; }

        /// <summary>
        ///  设备编号
        /// </summary>
        public string CWC_NO { get; set; }

        /// <summary>
        ///  线别
        /// </summary>
        public string CLINE_NO { get; set; }

        /// <summary>
        /// 所属工序
        /// </summary>
        public string WORK_SHOP { get; set; }

        /// <summary>
        ///  任务开始时间,对应到点检表的CTASK_STAND_TIME_S
        /// </summary>
        public DateTime CDATETIME_CREATED { get; set; }

        public string CTEMP_NAME { get; set; }

        public int ROWCOUNT { get; set; }
        public int COLCOUNT { get; set; }

        public string CTEMP_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CSTANDARD_VALUE { get; set; }

        /// <summary>
        /// 频率
        /// </summary>
        public string CITEM_FREQ { get; set; }

        public string CEMPOLYEE_NAME { get; set; }
        public string CDIC_NAME { get; set; }

        public string CCHECK_USER { get; set; }
        public string CIPQC_CHECK_USER { get; set; }

        /// <summary>
        /// 工艺确认
        /// </summary>
        public string CGY_CHECK_USER { get; set; }

        public string CCHECK_TIME { get; set; }
        public DateTime CINSPECTION_TIME { get; set; }

        public string CINPUT_VALUE { get; set; }

        public int CDAY { get; set; }

        public string CSHIFT_NO { get; set; }
        public DateTime CSHIFT_DATE { get; set; }
        public long CSEQ { get; set; }

        /// <summary>
        /// 文件管控编号
        /// </summary>
        public string CINSTANCE_ID { get; set; }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

        /// <summary>
        /// 工艺确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_GY_CONFIRM { get; set; }

        /// <summary>
        /// 模板文控编号
        /// </summary>
        public string CTEMP_VERSION { get; set; }

        /// <summary>
        ///  备注
        /// </summary>
        public string CREMARK { get; set; }

        /// <summary>
        /// 0:未执行 1：已执行 2：超时未执行 3：不执行
        /// </summary>
        public int CTASK_STATUS { get; set; }

        public string CFREQ_DESC { get; set; }

        /// <summary>
        /// 标签分组
        /// </summary>
        public string CITEM_TAG { get; set; } = "";

        /// <summary>
        /// 月份
        /// </summary>
        public int MONTHS { get; set; }
    }

    /// <summary>
    /// 报表非表格内的参数
    /// </summary>
    public class ReportBaseInfo
    {
        /// <summary>
        /// 模板
        /// </summary>
        public string TemplateName { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateNo { get; set; }

        /// <summary>
        /// 工序
        /// </summary>
        public string ProcessName { get; set; }

        /// <summary>
        /// 线别
        /// </summary>
        public string DeviceNo { get; set; }

        /// <summary>
        /// 设备
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public string YYYYMM { get; set; }
    }
}