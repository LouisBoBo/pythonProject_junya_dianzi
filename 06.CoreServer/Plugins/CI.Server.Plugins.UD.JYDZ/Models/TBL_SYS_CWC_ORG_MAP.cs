using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_SYS_CWC_ORG_MAP
    /// </summary>
    [SugarTable("TBL_SYS_CWC_ORG_MAP")]
    public class TBL_SYS_CWC_ORG_MAP : ModelBase
    {
	
        /// <summary>
        /// 车间ID
        /// </summary>
        public long? CWC_ID { get; set; }
    	
        /// <summary>
        /// 部门ID
        /// </summary>
        public long? CORG_ID { get; set; }


        /// <summary>
        /// 部门名称
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CORG_NAME { get; set; }

    } 
}
