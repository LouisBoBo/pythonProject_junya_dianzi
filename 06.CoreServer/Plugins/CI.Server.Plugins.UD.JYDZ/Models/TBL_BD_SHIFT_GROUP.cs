using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_BD_SHIFT_GROUP
    /// </summary>
    [SugarTable("TBL_BD_SHIFT_GROUP")]
    public class TBL_BD_SHIFT_GROUP : ModelBase
    {
	
        /// <summary>
        /// 班组编号
        /// </summary>
        public string? CSHIFT_GROUP_NO { get; set; }
    	
        /// <summary>
        /// 班组名称
        /// </summary>
        public string? CSHIFT_GROUP_NAME { get; set; }
    	
        /// <summary>
        /// 负责人
        /// </summary>
        public long? CPERSON_ID { get; set; }
    	
        /// <summary>
        /// 定编人数
        /// </summary>
        public int? CQTY { get; set; }
    	
        /// <summary>
        /// 所属工作中心ID
        /// </summary>
        public long? CWC_ID { get; set; }
    	
        /// <summary>
        /// 班次ID
        /// </summary>
        public long? CSHIFT_ID { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CPERSON_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSHIFT_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }

    } 
}
