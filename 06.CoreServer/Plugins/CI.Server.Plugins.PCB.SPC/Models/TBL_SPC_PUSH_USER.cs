using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_PUSH_USER")]
    public class TBL_SPC_PUSH_USER : ModelBase
    {
        public long CVARIABLE_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CVARIABLE_NAME { get; set; }
        /// <summary>
        /// 工艺工程师
        /// </summary>
        public string CPROCESS_ENGINEER { get; set; }
        /// <summary>
        /// 工艺经理
        /// </summary>
        public string CPROCESS_MANAGER { get; set; }
        /// <summary>
        /// IPQA工程师
        /// </summary>
        public string CIPQA_ENGINEER { get; set; }
        /// <summary>
        /// 品质经理
        /// </summary>
        public string CQUALITY_MANAGER { get; set; }
        /// <summary>
        /// 品质工程师
        /// </summary>
        public string CQUALITY_ENGINEER { get; set; }
    }
}