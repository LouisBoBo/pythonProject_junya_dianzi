using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 设备保养模板表
    /// </summary>
    [SugarTable("TBL_EAM_EM_TEMPLATE")]
    public class TBL_EAM_EM_TEMPLATE : ModelBase
    {

        /// <summary>
        /// (预留)审批流ID
        /// </summary>
        public long? CAPPROVAL_ID { get; set; }

        /// <summary>
        /// (预留)审批流状态
        /// </summary>
        public int? CAPPROVAL_STATUS { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        public string? CTEMP_NO { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string? CTEMP_NAME { get; set; }

        /// <summary>
        /// 模板描述
        /// </summary>
        public string? CTEMP_DESC { get; set; }

        /// <summary>
        /// 文件管控编号
        /// </summary>
        public string? CTEMP_VERSION { get; set; }

        /// <summary>
        /// 模板类型(01:设备点检 02：仪器校验)
        /// </summary>
        public string? CTEMPLATE_TYPE { get; set; }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

        /// <summary>
        /// 报表输出方式，1：通用报表 2：自定义报表
        /// </summary>
        public int CREPORT_SHOW_KIND { get; set; }

        /// <summary>
        ///  0设备点检，1生产部点检，2工艺确认，默认0
        /// </summary>
        public int CTYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int CNEED_GY_CONFIRM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int CNEED_MAINTENANCE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public bool CRST
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CRST_ZH
        {
            get; set;
        }

    }
}
