using Org.BouncyCastle.Bcpg.OpenPgp;
using System.Security.Permissions;

namespace CI.Server.Plugins.BY.Maintenance.Models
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
        /// <summary>
        /// 模板名称
        /// </summary>
        public string CTEMP_NAME { get; set; }
        /// <summary>
        /// 跨行数
        /// </summary>
        public int ROWCOUNT { get; set; }
        /// <summary>
        /// 跨列数
        /// </summary>
        public int COLCOUNT { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string CTEMP_NO { get; set; }
        /// <summary>
        /// 保养内容
        /// </summary>
        public string CITEM_NAME { get; set; }

        /// <summary>
        /// 保养描述
        /// </summary>
        public string CITEM_DESC { get; set; }

        /// <summary>
        /// 基准
        /// </summary>
        public string CSTANDARD_VALUE { get; set; }
        /// <summary>
        /// 频率
        /// </summary>
        public string CITEM_FREQ { get; set; }
        
        public string CDIC_NAME { get; set; }

        /// <summary>
        /// 保养人
        /// </summary>
        public string CEMPOLYEE_NAME { get; set; }
        /// <summary>
        /// 生产确认人
        /// </summary>
        public string CCHECK_USER { get; set; }
        /// <summary>
        /// 品质确认人
        /// </summary>
        public string CIPQC_CHECK_USER { get; set; }
        /// <summary>
        /// 工艺部确认
        /// </summary>
        public string CENGINEERING_CHECK_USER { get; set; }


        /// <summary>
        /// 生产确认时间
        /// </summary>
        public string CCHECK_TIME { get; set; }
        public DateTime CINSPECTION_TIME { get; set; }
        /// <summary>
        /// 正常输入值
        /// </summary>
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

        /// <summary>
        /// 异常
        /// </summary>
        public string CABNORMITY { get; set; }

        /// <summary>
        /// 更换配件
        /// </summary>
        public string CSPARE_PART_SWAP { get; set; }

        /// <summary>
        /// 配件型号
        /// </summary>
        public string PART_MODEL { get; set; }
        /// <summary>
        /// 保养时间
        /// </summary>
        public int CMAINTENANCE_TIME { get; set; }
        /// <summary>
        /// 保养频率
        /// </summary>
        public string CMAINTENANCE_FREQUENCY { get; set; }


        public int CMAINTENANCE_CYCLE_DAYS { get {
                var days = 30;
                if (true)
                {
                    if (!string.IsNullOrWhiteSpace(CITEM_FREQ))
                    {
                        if (CITEM_FREQ.Contains("季"))
                        {
                            days = 90;
                        }
                        else if (CITEM_FREQ.Contains("6次/年"))
                        {
                            days = 60;
                        }
                    }
                }
                return days;
            } }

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
        public string YYYYMMDD { get; set; }

        /// <summary>
        ///  设备编号
        /// </summary>
        public string CWC_NO { get; set; }
        /// <summary>
        /// 保养人
        /// </summary>
        public string CEMPOLYEE_NAME { get; set; }
        /// <summary>
        /// 生产确认人
        /// </summary>
        public string CCHECK_USER { get; set; }
        /// <summary>
        /// 品质确认人
        /// </summary>
        public string CIPQC_CHECK_USER { get; set; }
        /// <summary>
        /// 工艺部确认
        /// </summary>
        public string CENGINEERING_CHECK_USER { get; set; }
    }
}
