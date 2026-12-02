using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    /// <summary>
    /// 生产过数管控
    /// </summary>
    [SugarTable("TBL_SFC_COUNT_CONTROL")]
    public class TBL_SFC_COUNT_CONTROL : ModelBase
    {
        /// <summary>
        /// 工序ID
        /// </summary>
        public long CPROCESS_ID { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 原子ID
        /// </summary>
        public long CASSEMBLY_ID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}
