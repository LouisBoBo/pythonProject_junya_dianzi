using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_FJZ_ITEM")]
    public class TBL_BD_FJZ_ITEM : ModelBase
    {
        /// <summary>
        /// 主表ID
        /// </summary>
        public long CMAIN_ID { get; set; }

        /// <summary>
        /// SET码
        /// </summary>
        public string SETCODE { get; set; }
    }
}