
namespace CI.Server.Plugins.SFC.Recipe
{
    public class RECIPE_ITEM_DECIVE
    {
        public long? CopyDeviceId { get; set; }
        public List<TBL_BD_WC> DeviceDatas { get; set; }
        public List<TBL_SFC_RECIPE_ITEM> RecipeItems { get; set; }
    }
    public class RECIPE_ITEM_SMART_UNIT
    {
        /// <summary>
        /// 智能单元类ID
        /// </summary>
        public long CWC_ID { get; set; }
        /// <summary>
        /// 审核状态,默认0
        /// </summary>
        public int STATUS { get; set; } = 0;
        /// <summary>
        /// 配方参数ID
        /// </summary>
        public List<TBL_SFC_RECIPE_ITEM> CRI_LIST { get; set; }

        public RECIPE_ITEM_SMART_UNIT()
        {
            STATUS = 0;
        }
    }
    public class RECIPE_SMART_UNIT
    {
        public long? CopyRecipeId { get; set; }
        public List<TBL_BD_WC> SmartUnitList { get; set; }
    }
    public class PARAM_MODEL
    {
        /// <summary>
        /// 产品
        /// </summary>
        public long CITEM_ID { get; set; } = 0;
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 流程卡号
        /// </summary>
        public string CMO_LOT { get; set; } = "";
        /// <summary>
        /// 智能单元类配方
        /// </summary>
        public long CSU_R_ID { get; set; } = 0;
        /// <summary>
        /// 参数编码
        /// </summary>
        public string CRI_NO { get; set; }
        /// <summary>
        /// 表达式
        /// </summary>
        public string CEXPRESSION { get; set; }
        /// <summary>
        /// MI参数
        /// </summary>
        public List<VW_MI_PROCESS_GENERAL> MI_DATAS { get; set; }
    }
}
