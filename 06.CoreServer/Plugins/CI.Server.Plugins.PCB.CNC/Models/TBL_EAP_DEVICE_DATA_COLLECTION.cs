using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Identity;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC.Models
{
    [SugarTable("TBL_EAP_DEVICE_DATA_COLLECTION")]
    public class TBL_EAP_DEVICE_DATA_COLLECTION : ModelBase
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string CWC_NO { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }

        /// <summary>
        /// 采集项目名称
        /// </summary>
        public string CPROJIECT_NAME { get; set; }

        /// <summary>
        /// 标准值
        /// </summary>
        public string CSTAND_VALUE { get; set; }    

        /// <summary>
        /// 采集值
        /// </summary>
        public string CINPUT_VALUE{ get; set; }

        /// <summary>
        /// 采集时间
        /// </summary>
        public DateTime CCREATED_TIME { get; set; }
    }
}
