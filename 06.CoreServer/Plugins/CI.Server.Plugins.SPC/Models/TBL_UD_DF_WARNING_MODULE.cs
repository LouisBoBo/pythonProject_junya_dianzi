using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC.Models
{
    /// <summary>
    /// 预警模块
    /// </summary>
    [SugarTable("TBL_UD_DF_WARNING_MODULE")]
    public class TBL_UD_DF_WARNING_MODULE : ModelBase
    {
        /// <summary>
        /// 模块编码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 模块名称
        /// </summary>
        public string CNAME { get; set; }
        /// <summary>
        /// 模块类型
        /// </summary>
        public string CTYPE { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CDESC { get; set; }
    }
}
