using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 检验详情的扩展表
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_EXTEND")]
    public class TBL_EAM_EM_BY_EXTEND : ModelBase
    {
        /// <summary>
        /// 检验详情表CID
        /// </summary>
        public long D_CID { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public string? CABNORMITY { get; set; }

        /// <summary>
        /// 更换配件
        /// </summary>
        public string? CSPARE_PART_SWAP { get; set; }

        /// <summary>
        /// 配件型号
        /// </summary>
        public string? PART_MODEL { get; set; }

    }
}
