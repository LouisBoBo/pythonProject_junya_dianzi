using CI.Server.Infrastructure;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_CURRENT_DATA
    {
        /// <summary>
        /// 原子名称
        /// </summary>
        public string CSERVER_SERIAL { get; set; }
        /// <summary>
        /// 原子名称
        /// </summary>
        public string CDEVICE_ID { get; set; }
        /// <summary>
        /// 原子描述
        /// </summary>
        public string CDEVICE_SERIAL { get; set; }
        /// <summary>
        /// 原子描述
        /// </summary>
        public string CDEVICE_NAME { get; set; }
        /// <summary>
        /// 参数集
        /// </summary>
        public string CTAG_NAME {  get; set; }
        /// <summary>
        /// 测点ID
        /// </summary>
        public int CTAG_ID { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime CDATETIME_MODIFIED { get; set; }
        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime CDT { get; set; }
        /// <summary>
        /// 值类型
        /// </summary>
        public string CVALUE_TYPE { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public string CVALUE { get; set; }


    }
}
