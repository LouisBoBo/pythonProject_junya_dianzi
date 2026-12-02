using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_BD_REPAIRRATE
    /// </summary>
    [SugarTable("TBL_BD_REPAIRRATE")]
    public class TBL_BD_REPAIRRATE : ModelBase
    {
	
        /// <summary>
        /// 成品板类型
        /// </summary>
        public string ProductionBoardType { get; set; }
    	
        /// <summary>
        /// 修理型号
        /// </summary>
        public string REPAIRNO { get; set; }
    	
        /// <summary>
        /// 外开
        /// </summary>
        public long? WAIKAI { get; set; }
    	
        /// <summary>
        /// 外短
        /// </summary>
        public long? WAIDUAN { get; set; }
    	
        /// <summary>
        /// 假开
        /// </summary>
        public long? JIAKAI { get; set; }
    	
        /// <summary>
        /// 微短
        /// </summary>
        public long? WEIDUAN { get; set; }
    	
        /// <summary>
        /// 绿油PAD
        /// </summary>
        public long? LYPAD { get; set; }
    	
        /// <summary>
        /// 字符上PAD
        /// </summary>
        public long? ZFSPAD { get; set; }
    	
        /// <summary>
        /// 擦花
        /// </summary>
        public long? CAHUA { get; set; }
    	
        /// <summary>
        /// 夹膜
        /// </summary>
        public long? JIAMO { get; set; }
    	
        /// <summary>
        /// 偏孔
        /// </summary>
        public long? PIANKONG { get; set; }
    	
        /// <summary>
        /// 渗镀
        /// </summary>
        public long? SHENDU { get; set; }
    	
        /// <summary>
        /// 内开
        /// </summary>
        public long? NEIKAI { get; set; }
    	
        /// <summary>
        /// 内短
        /// </summary>
        public long? NEIDUAN { get; set; }
    	
        /// <summary>
        /// H01
        /// </summary>
        public long? H01 { get; set; }
    	
        /// <summary>
        /// 蚀刻不净
        /// </summary>
        public long? SHIKBUJIN { get; set; }
    	
        /// <summary>
        /// 其它
        /// </summary>
        public long? OTHER { get; set; }
    	
        /// <summary>
        /// 送修参数
        /// </summary>
        public long? REPAIECOUNT { get; set; }
    	
        /// <summary>
        /// 报废数
        /// </summary>
        public long? SCRAPCOUNT { get; set; }
    	
        /// <summary>
        /// 送返测试数
        /// </summary>
        public long? RTESTCOUNT { get; set; }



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
