using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀研磨接收
    /// </summary>
    [SugarTable("TBL_WMS_DRILL_GRIND")]
    public class TBL_WMS_DRILL_GRIND : ModelBase
    {
        /// <summary>
        /// 钻咀条码
        /// </summary>
        public string CBARCODE { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int CQTY { get; set; }
        /// <summary>
        /// 研磨次数
        /// </summary>
        public int? CGRIND_NUMBER { get; set; }
        /// <summary>
        /// 接收人
        /// </summary>
        public string CRECIPIENT { get; set; }
        /// <summary>
        /// 接收时间
        /// </summary>
        public DateTime? CRECEIPT_TIME { get; set; }
        /// <summary>
        /// 完工人/研磨人
        /// </summary>
        public string CCOMPLETION_MAN { get; set; }
        /// <summary>
        /// 完工时间
        /// </summary>
        public DateTime? CCOMPLETION_TIME { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        public string CEQUIPMENT_CODE { get; set; }
        /// <summary>
        /// 货位条码
        /// </summary>
        public string CLOCATION_SERIALNUMBER { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}