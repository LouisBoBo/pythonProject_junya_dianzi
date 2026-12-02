using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 生产包装标签表(区分内外箱)
    /// </summary>
    [SugarTable("TBL_BD_TEMPLATE_GROUP")]
    public class TBL_BD_TEMPLATE_GROUP : ModelBase
    {
        public string CTEMPLATE_GROUP_NO { get; set; }
        public string CTEMPLATE_GROUP_NAME { get; set; }
        public string CTEMPLATE_GROUP_DESC { get; set; }
    }
}
