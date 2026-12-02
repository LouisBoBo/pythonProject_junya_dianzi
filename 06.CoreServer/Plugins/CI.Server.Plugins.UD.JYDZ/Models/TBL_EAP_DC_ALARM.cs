using CI.Server.Infrastructure;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DC_ALARM : ModelBase
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string CMACHINE_CODE { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string CERROR_NO { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string CERROR_MESSAGE { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? CSTART_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? CEND_TIME { get; set; }
        /// <summary>
        /// 工单号码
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
        /// 操作员
        /// </summary>
        public string CUSER { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>

        public string DEVICETYPE { get; set; }


        /// <summary>
        /// 版本号
        /// </summary>

        public string ITEMVERSION { get; set; }

        /// <summary>
        /// 报警时间
        /// </summary>
        public string CTIME { get; set; }

    }
}
