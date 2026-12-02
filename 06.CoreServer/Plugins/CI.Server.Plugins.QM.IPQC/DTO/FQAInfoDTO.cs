namespace CI.Server.Plugins.QM.IPQC.DTO
{
    public class FQAInfoDTO
    {
        public TBL_QM_INSPECT_RECORD InspectInfo { get; set; }
        public List<TBL_QM_INSPECTION_RECORD_ITEM> InspectItems { get; set; } = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
        public dto InspectOrder { get; set; }
    }
    public class dto
    {
        public string CITEM_NO { get; set; } = "";
        
    }
}
