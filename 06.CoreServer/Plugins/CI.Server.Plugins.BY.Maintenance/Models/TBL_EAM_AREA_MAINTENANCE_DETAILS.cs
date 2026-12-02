using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 保养计划详情表
    /// </summary>
    [SugarTable("TBL_EAM_AREA_MAINTENANCE_DETAILS")]
    public class TBL_EAM_AREA_MAINTENANCE_DETAILS : ModelBase
    {

        /// <summary>
        /// 设备CID
        /// </summary>
        public long CDEVICE_CID { get; set; }


        public string CDEVICE_NO { get; set; }
        public string CDEVICE_NAME { get; set; }


        /// <summary>
        /// 保养时间
        /// </summary>
        public decimal? CMAINTENANCE_TIME { get; set; }

        /// <summary>
        /// 计划区域CID
        /// </summary>
        public long? CPROJECT_AREA_CID { get; set; }

        /// <summary>
        /// 所属计划表CID
        /// </summary>
        public long? CPROJECT_CID { get; set; }

        /// <summary>
        /// 计划具体天
        /// </summary>
        public string? CDAY { get; set; }

        /// <summary>
        /// 计划月份
        /// </summary>
        public string? CMONTH { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? CREAMARK { get; set; }

        /// <summary>
        /// 上级设备名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? ParentDeviceName { get; set; }

        /// <summary>
        /// 上级设备端名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? ParentDeviceShortName { get; set; }


        /// <summary>
        /// 保养时间字符串
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMAINTENANCE_TIME_STR { get; set; }

    }
}
