using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_BD_PRODUCTRATE
    /// </summary>
    [SugarTable("TBL_BD_PRODUCTRATE")]
    public class TBL_BD_PRODUCTRATE : ModelBase
    {
	
        /// <summary>
        /// 成品板类型
        /// </summary>
        public string ProductionBoardType { get; set; }
    	
        /// <summary>
        /// 产品型号
        /// </summary>
        public string Product { get; set; }
    	
        /// <summary>
        /// 测试总数
        /// </summary>
        public long? TestCount { get; set; }
    	
        /// <summary>
        /// PASS
        /// </summary>
        public long? PassCount { get; set; }
    	
        /// <summary>
        /// 开路
        /// </summary>
        public long? CutCount { get; set; }
    	
        /// <summary>
        /// 短路
        /// </summary>
        public long? ShortCount { get; set; }
    	
        /// <summary>
        /// 开短路
        /// </summary>
        public long? CutShortCount { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string BOARD_TYPE { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUST_CODE { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUST_NAME { get; set; }

    } 
}
