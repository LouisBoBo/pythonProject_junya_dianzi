using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT_FAKE")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT_FAKE : ModelBase
    {
        public long? CVARIABLE_ID { get; set; }
        /// <summary>
        /// 上控制图管制上限
        /// </summary>
        public double? CUCL_CONTROL_UP_LIMIT { get; set; }
        /// <summary>
        /// 上控制图管制中线
        /// </summary>
        public double? CUCL_CONTROL_MIDDLE { get; set; }
        /// <summary>
        /// 上控制图管制下限
        /// </summary>
        public double? CUCL_CONTROL_LOW_LIMIT { get; set; }
        /// <summary>
        /// 下控制图管制上限
        /// </summary>
        public double? CLCL_CONTROL_UP_LIMIT { get; set; }
        /// <summary>
        /// 下控制图管制中线
        /// </summary>
        public double? CLCL_CONTROL_MIDDLE { get; set; }
        /// <summary>
        /// 下控制图管制下限
        /// </summary>
        public double? CLCL_CONTROL_LOW_LIMIT { get; set; }
        public string CCONTROL_METHOD { get; set; }
    }
}