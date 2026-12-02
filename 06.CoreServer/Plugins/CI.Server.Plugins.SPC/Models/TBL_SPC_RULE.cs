using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 判异规则
    /// </summary>
    [SugarTable("TBL_SPC_RULE")]
    public class TBL_SPC_RULE : ModelBase
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 编码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string CCONTENT { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        [SugarColumn(IsJson = true)]
        public double[] CPARAM { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
        /// <summary>
        /// 是否已选中
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public bool CIS_CHECKED { get; set; }
    }
}
