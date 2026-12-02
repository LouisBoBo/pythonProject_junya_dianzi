using CI.Server.Infrastructure;
using NPOI.OpenXmlFormats.Wordprocessing;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection
{

    [SugarTable("VM_EAP_CURRENT_DATA")]
    public class VM_EAP_CURRENT_DATA 
    {
        /// <summary>
        /// 原子名称
        /// </summary>
        public int CSERVER_SERIAL { get; set; }
        /// <summary>
        /// 原子名称
        /// </summary>
        public int CDEVICE_ID { get; set; }
        /// <summary>
        /// 原子描述
        /// </summary>
        public int CDEVICE_SERIAL { get; set; }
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
        public int CVALUE_TYPE { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public double CVALUE { get; set; }

        public string  CDEVICE_NO { get; set; }
    }
}
