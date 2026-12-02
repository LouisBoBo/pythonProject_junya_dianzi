using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 消息推送用户
    /// </summary>
    [SugarTable("TBL_MSG_USER")]
    public class TBL_MSG_USER : ModelBase
    {
        /// <summary>
        /// 账号
        /// </summary>
        public string CACCOUNT { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string CUSER_NAME { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string CUSER_TYPE { get; set; }
        //用户表ID
        public long? CUSER_ID { get; set; }
    }
    public class Push_Message
    {
        public List<TBL_MSG_USER> users { get; set; }
        public string content { get; set; }
        public string title { get; set; }
    }
}
