using CI.Server.Infrastructure;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 设备类型表
    /// </summary>
    public class TBL_EAM_EQUIPMENT_TYPE : ModelBase
    {
        public string CEQUIPMENT_TYPE_CODE { get; set; }
        public string CEQUIPMENT_TYPE_NAME { get; set; }
        public string CEQUIPMENT_TYPE_DESC { get; set; }
        public string CEQUIPMENT_TYPE_GROUP { get; set; }
    }
}
