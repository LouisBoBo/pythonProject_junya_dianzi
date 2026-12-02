using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// TBL_EAM_ASSET_TYPE
    /// </summary>
    [SugarTable("TBL_EAM_ASSET_TYPE")]
    public class TBL_EAM_ASSET_TYPE : ModelBase
    {

        /// <summary>
        /// 类别代码
        /// </summary>
        public string? CASSET_TYPE_NO { get; set; }

        /// <summary>
        /// 类别名称
        /// </summary>
        public string? CASSET_TYPE_NAME { get; set; }

        /// <summary>
        /// 类别描述
        /// </summary>
        public string? CASSET_TYPE_DESC { get; set; }

        /// <summary>
        /// 上级ID
        /// </summary>
        public long? CPARENT_ID { get; set; }

        /// <summary>
        /// 类别路径
        /// </summary>
        public string? CPATH { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }

        public int CSTATUS { get; set; }
    	
    } 
}
