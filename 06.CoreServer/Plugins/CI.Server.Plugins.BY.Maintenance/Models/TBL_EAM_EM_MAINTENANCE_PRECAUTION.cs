using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 设备保养-预防措施
    /// </summary>
    [SugarTable("TBL_EAM_EM_MAINTENANCE_PRECAUTION")]
    public class TBL_EAM_EM_MAINTENANCE_PRECAUTION : ModelBase
    {

        /// <summary>
        /// 设备编号
        /// </summary>
        public string? CDEVICE_CODE { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? CDEVICE_NAME { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string? CDEPT_NAME { get; set; }

        /// <summary>
        /// 厂商名称
        /// </summary>
        public string? CMANUFACTURER_NAME { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARKS { get; set; }


        /// <summary>
        /// 类型名称（1月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_1 { get; set; }

        /// <summary>
        /// 类型名称（2月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_2 { get; set; }

        /// <summary>
        /// 类型名称（3月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_3 { get; set; }

        /// <summary>
        /// 类型名称（4月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_4 { get; set; }

        /// <summary>
        /// 类型名称（5月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_5 { get; set; }

        /// <summary>
        /// 类型名称（6月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_6 { get; set; }

        /// <summary>
        /// 类型名称（7月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_7 { get; set; }

        /// <summary>
        /// 类型名称（8月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_8 { get; set; }

        /// <summary>
        /// 类型名称（9月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_9 { get; set; }

        /// <summary>
        /// 类型名称（10月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_10 { get; set; }

        /// <summary>
        /// 类型名称（11月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_11 { get; set; }

        /// <summary>
        /// 类型名称（12月）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL? CTYPE_NAME_MONTH_12 { get; set; }
    }
}
