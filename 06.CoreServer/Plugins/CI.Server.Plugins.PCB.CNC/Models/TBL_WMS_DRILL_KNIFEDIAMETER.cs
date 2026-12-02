using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀刀径
    /// </summary>
    [SugarTable("TBL_WMS_DRILL_KNIFEDIAMETER")]
    public class TBL_WMS_DRILL_KNIFEDIAMETER : ModelBase
    {
        /// <summary>
        /// 钻咀编码
        /// </summary>
        public string CDRILL_NO { get; set; }
        /// <summary>
        /// 刀径
        /// </summary>
        public string CKnifeDiameter { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARKS { get; set; }
        /// <summary>
        /// 是否镀膜
        /// </summary>
        public bool? CDM_CHECKED { get; set; }
    }
}