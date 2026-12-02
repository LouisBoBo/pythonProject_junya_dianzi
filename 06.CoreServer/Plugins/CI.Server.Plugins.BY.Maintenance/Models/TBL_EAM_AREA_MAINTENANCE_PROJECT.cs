using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 保养计划主表
    /// </summary>
    [SugarTable("TBL_EAM_AREA_MAINTENANCE_PROJECT")]
    public class TBL_EAM_AREA_MAINTENANCE_PROJECT : ModelBase
    {

        /// <summary>
        /// 计划名称
        /// </summary>
        public string? CPROJECT_NAME { get; set; }

        /// <summary>
        /// 计划年月
        /// </summary>
        public string? CPROJECT_MONTH { get; set; }

        /// <summary>
        /// 计划人
        /// </summary>
        public string? CPROJECT_PERSON { get; set; }

        /// <summary>
        /// 计划区域CID
        /// </summary>
        public long? CPROJECT_AREA_CID { get; set; }

        /// <summary>
        /// 设备经理
        /// </summary>
        public string? CASSET_MANAGER_NAME { get; set; }

        /// <summary>
        /// 设备经理审核时间
        /// </summary>
        public DateTime? CASSET_MANAGER_TIME { get; set; }

        /// <summary>
        /// 设备经理审核状态：0未审核，1审核通过，2审核不通过(驳回)
        /// </summary>
        public int? CASSET_MANAGER_STATUS { get; set; }
        /// <summary>
        /// 设备经理审核内容
        /// </summary>
        public string? CASSET_MANAGER_REMARK { get; set; }
        /// <summary>
        /// 生产部
        /// </summary>
        public string? CPRODUCT_DEPARTMENT { get; set; }

        /// <summary>
        /// 生产部会签时间
        /// </summary>
        public DateTime? CPRODUCT_DEPARTMENT_TIME { get; set; }
        /// <summary>
        /// 生产部审核内容
        /// </summary>
        public string? CPRODUCT_REMARK { get; set; }
        /// <summary>
        /// 工艺部
        /// </summary>
        public string? CENGINEERING_DEPARTMENT { get; set; }

        /// <summary>
        /// 工艺部会签时间
        /// </summary>
        public DateTime? CENGINEERING_DEPARTMENT_TIME { get; set; }
        /// <summary>
        /// 工艺部审核内容
        /// </summary>
        public string? CENGINEERING_DEPARTMENT_REMARK { get; set; }
        /// <summary>
        /// 计划部
        /// </summary>
        public string? CPLANNING_DEPARTMENT { get; set; }

        /// <summary>
        /// 计划部会签时间
        /// </summary>
        public DateTime? CPLANNING_DEPARTMENT_TIME { get; set; }
        /// <summary>
        /// 计划部审核内容
        /// </summary>
        public string? CPLANNING_DEPARTMENT_REMARK { get; set; }
        /// <summary>
        /// 最终审核：0未审核，1审核通过，2审核不通过(驳回)
        /// </summary>
        public int? CTOTAL_CHECK { get; set; }
        /// <summary>
        /// 最终审核人
        /// </summary>
        public string? CMANAGER_NAME { get; set; }
        /// <summary>
        /// 总经理审核时间
        /// </summary>
        public DateTime? CMANAGER_CHECK_TIME { get; set; }
        /// <summary>
        /// 总经理审核内容
        /// </summary>
        public string? CMANAGER_REMARK { get; set; }

    }
}
