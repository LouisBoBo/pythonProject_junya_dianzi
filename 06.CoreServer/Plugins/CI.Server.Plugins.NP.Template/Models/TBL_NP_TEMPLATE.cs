using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_NP_TEMPLATE")]
    public class TBL_NP_TEMPLATE : ModelBase
    {
        public long CTEMPLATE_TYPE_ID { get; set; }
        public string CTEMPLATE_CODE { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public string CTEMPLATE_DESC { get; set; }
        public double CTEMPLATE_VERSION { get; set; }
        public long CTEMPLATE_CHANGE_ID { get; set; }
        public long CGROUP_ID { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public string CDEPARTMENT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_TYPE_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 文件管控编号
        /// </summary>
        public string CTEMP_CONTROL_CODE { get; set; }
    }
}