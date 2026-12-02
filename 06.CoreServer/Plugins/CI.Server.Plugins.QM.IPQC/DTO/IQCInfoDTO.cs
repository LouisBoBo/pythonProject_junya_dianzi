using CI.Server.Plugins.QM.IPQC.Models;

namespace CI.Server.Plugins.QM.IPQC.DTO
{
    public class IQCInfoDTO
    {
        public TBL_IQC_INSPECTION_RECORD InspectInfo { get; set; }
        public List<TBL_IQC_INSPECTION_RECORD_ITEM> InspectItems { get; set; } = new List<TBL_IQC_INSPECTION_RECORD_ITEM>();
    }
}
