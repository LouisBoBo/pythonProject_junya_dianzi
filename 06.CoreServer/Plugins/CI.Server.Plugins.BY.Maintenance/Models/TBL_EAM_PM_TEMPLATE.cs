using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_TEMPLATE")]
    public class TBL_EAM_PM_TEMPLATE : ModelBase
    {
        public long? CAPPROVAL_ID
        {
            get; set;
        }
        public int CAPPROVAL_STATUS
        {
            get; set;
        }
        public string CTEMP_NO
        {
            get; set;
        }
        public string CTEMP_NAME
        {
            get; set;
        }
        public string CTEMP_DESC
        {
            get; set;
        }
        public string CTEMP_VERSION
        {
            get; set;
        }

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
        /// <summary>
        /// 模板类型
        /// </summary>
        public string CTEMPLATE_TYPE
        {
            get; set;
        }

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

        /// <summary>
        /// 报表输出方式，1：通用报表 2：自定义报表
        /// </summary>
        public int CREPORT_SHOW_KIND { get; set; } = 1;
        /// <summary>
        /// 0设备点检，1生产部点检，默认0
        /// </summary>
        public int CTYPE { get; set; } = 0;
        /// <summary>
        /// 工艺确认 0：不需要，1：需要，默认0
        /// </summary>
        public int CNEED_GY_CONFIRM { get; set; } = 0;
        /// <summary>
        /// 保养表： 0：不是，1：是，默认0
        /// </summary>
        public int CNEED_MAINTENANCE { get; set; } = 0;

    }
}
