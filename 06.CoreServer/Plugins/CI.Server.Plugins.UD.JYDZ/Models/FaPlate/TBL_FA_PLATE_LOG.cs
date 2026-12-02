using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 电镀FA流转记录。列表点进去的「流转信息」选项卡读这张表。
    /// </summary>
    [SugarTable("TBL_FA_PLATE_LOG")]
    public class TBL_FA_PLATE_LOG : ModelBase
    {
        /// <summary>主表主键</summary>
        public long CBILL_ID { get; set; }
        /// <summary>处理时所在节点</summary>
        public string CNODE_NAME { get; set; }
        /// <summary>保存、提交、通过、驳回</summary>
        public string CACTION_TYPE { get; set; }
        /// <summary>处理后的节点</summary>
        public string CTO_NODE { get; set; }
        /// <summary>操作人账号</summary>
        public string CACTOR_ACCOUNT { get; set; }
        /// <summary>操作人姓名</summary>
        public string CACTOR_NAME { get; set; }
        /// <summary>操作时间</summary>
        public DateTime? CACTION_TIME { get; set; }
        /// <summary>意见</summary>
        public string CREMARK { get; set; }
    }
}
