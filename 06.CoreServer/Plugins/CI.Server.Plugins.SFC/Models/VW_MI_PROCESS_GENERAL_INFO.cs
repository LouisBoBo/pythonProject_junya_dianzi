using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    [SugarTable("VW_MI_PROCESS_GENERAL_INFO")]
    public class VW_MI_PROCESS_GENERAL_INFO
    {
        /// <summary>
        /// 工序编码
        /// </summary>
        public string CPROCESS_NO { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string CPROCESS_NAME { get; set; }
        /// <summary>
        /// 参数编码
        /// </summary>
        public string CPARAM_NO { get; set; }
        /// <summary>
        /// 参数名称
        /// </summary>
        public string CPARAM_NAME { get; set; }
    }
}
