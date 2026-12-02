using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    /// <summary>
    /// 系统初始化配置
    /// </summary>
    [SugarTable("TBL_SYS_SYSTEM_INIT")]
    public class TBL_SYS_SYSTEM_INIT : ModelBase
    {
        /// <summary>
        /// 字典代码
        /// </summary>
        public string CDIC_CODE { get; set; }
        /// <summary>
        /// 字典名称
        /// </summary>
        public string CDIC_NAME { get; set; }
        /// <summary>
        /// 字典描述
        /// </summary>
        public string CDIC_DESC { get; set; }
        /// <summary>
        /// 字典类型
        /// </summary>
        public string CDIC_TYPE { get; set; }
        /// <summary>
        /// 字典值
        /// </summary>
        public string CDIC_VALUE { get; set; }
        /// <summary>
        /// 字典值扩展
        /// </summary>
        public string CDIC_VALUE_EX { get; set; }
        /// <summary>
        /// 字典值类型
        /// </summary>
        public string CDIC_GROUP_VALUE_TYPE { get; set; }
        /// <summary>
        /// 字典值表达式
        /// </summary>
        public string CDIC_GROUP_VALUE_EXPRESSION { get; set; }
        /// <summary>
        /// 字典在分组中的顺序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 父字典ID
        /// </summary>
        public string CPARENT { get; set; }
        /// <summary>
        /// 父字典ID
        /// </summary>
        public long CPARENT_DIC_ID { get; set; }
        /// <summary>
        /// 字典描述
        /// </summary>
        public string CCODE_PATH { get; set; }
        /// <summary>
        /// 字典描述
        /// </summary>
        public string CNAME_PATH { get; set; }
        /// <summary>
        /// 是否系统级
        /// </summary>
        public string CIS_CATEGORY { get; set; }
        /// <summary>
        /// 是否系统级
        /// </summary>
        public string CIS_SYS { get; set; }
        /// <summary>
        /// 是否默认
        /// </summary>
        public string CIS_DEFAULT { get; set; }
    }
}
