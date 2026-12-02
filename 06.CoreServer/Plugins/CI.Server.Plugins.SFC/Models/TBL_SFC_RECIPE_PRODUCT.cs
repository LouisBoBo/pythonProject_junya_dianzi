using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    /// <summary>
    /// 产品配方
    /// </summary>
    [SugarTable("TBL_SFC_RECIPE_PRODUCT")]
    public class TBL_SFC_RECIPE_PRODUCT : ModelBase
    {
        /// <summary>
        /// 智能单元类配方ID
        /// </summary>
        public long CSU_R_ID { get; set; }
        /// <summary>
        /// 智能单元类ID
        /// </summary>
        public long CSU_ID { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public int? CVERSION { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public long CITEM_ID { get; set; }
        /// <summary>
        /// 工序ID
        /// </summary>
        public long CPROCESS_ID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 状态：0待审核、1审核通过、2审核驳回，3失效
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
        /// <summary>
        /// 审核描述
        /// </summary>
        public string CAUDIT_DESC { get; set; }
        [SugarColumn(IsIgnore =true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string ITEM_NO { get; set; }
    }
}