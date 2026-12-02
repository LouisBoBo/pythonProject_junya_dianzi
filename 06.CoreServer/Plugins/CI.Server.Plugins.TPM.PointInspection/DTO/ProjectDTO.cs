using CI.Server.Plugins.TPM.PointInspection.Models;

namespace CI.Server.Plugins.TPM.PointInspection.DTO
{
    public class ProjectDTO
    {
        /// <summary>
        /// 维修主计划
        /// </summary>
        public TBL_EAM_AREA_MAINTENANCE_PROJECT Project { get; set; }
        /// <summary>
        /// 计划详情
        /// </summary>
        public List<TBL_EAM_AREA_MAINTENANCE_DETAILS> ProjectDetails { get; set; }
    }
}
