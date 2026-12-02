using CI.Server.Infrastructure;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DC_STATUS : ModelBase
    {
        /// <summary>
        /// 设备编码
        /// </summary>
        public string CMACHINE_CODE { get; set; }
        /// <summary>
        /// 设备状态
        /// </summary>
        public string CSTATUS { get; set; }
        /// <summary>
        /// 当前工单
        /// </summary>
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 当前产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string CVERSION { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string CUSER {  get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string DEVICETYPE { get; set; }

        /// <summary>
        /// 状态代码
        /// </summary>
        public string CSTATUS_REAL { get; set; }

    }
}
