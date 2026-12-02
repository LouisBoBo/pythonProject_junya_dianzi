using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    /// <summary>
    /// 智能单位类配方
    /// </summary>
    [SugarTable("TBL_SFC_RECIPE_SMART_UNIT")]
    public class TBL_SFC_RECIPE_SMART_UNIT : ModelBase
    {
        /// <summary>
        /// 智能单元类ID
        /// </summary>
        public long CSU_ID { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CSU_NAME { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public int? CVERSION { get; set; }
        /// <summary>
        /// 状态：0待审核、1审核通过、2审核不通过
        /// </summary>
        public int? CSTATUS { get; set; }
        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? CAUDIT_TIME { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string CAUDIT_USER { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CAUDIT_USER_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CUSER_CREATED_NAME { get; set; }
        /// <summary>
        /// 审核描述
        /// </summary>
        public string CAUDIT_DESC { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}