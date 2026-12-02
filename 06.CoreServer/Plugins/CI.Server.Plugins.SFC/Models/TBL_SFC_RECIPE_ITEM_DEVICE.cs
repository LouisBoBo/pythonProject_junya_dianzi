using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    /// <summary>
    /// 配方项目和设备
    /// </summary>
    [SugarTable("TBL_SFC_RECIPE_ITEM_DEVICE")]
    public class TBL_SFC_RECIPE_ITEM_DEVICE : ModelBase
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        public long CWC_ID { get; set; }
        /// <summary>
        /// 配方项目ID
        /// </summary>
        public long CRI_ID { get; set; }
    }
}
