using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.SFC.WS
{
    /// <summary>
    /// 生产记录自动过数配置
    /// </summary>
    [SugarTable("TBL_SFC_WS_COUNT_AUTO")]
    public class TBL_SFC_WS_COUNT_AUTO : ModelBase
    {
        /// <summary>
        /// 工序ID
        /// </summary>
        public long CPROCESS_ID { get; set; }
        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}
