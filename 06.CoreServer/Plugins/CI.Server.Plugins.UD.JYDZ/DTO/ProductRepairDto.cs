namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    public class ProductRepairDto
    {
        public string RepairType { get; set; }
        public string RepairUser { get; set; }
        public string RepairName { get; set; }
        public string MachineNo { get; set; }
        public List<ProductRepairBarcodeReadDto> BarcodeList = new List<ProductRepairBarcodeReadDto>();
    }

    public class ProductRepairBarcodeReadDto
    {
        public string PNL { get; set; }
        public string PrNo { get; set; }
        public string Ver { get; set; }
        public string LotNo { get; set; }
        public string ReadTime { get; set; }
    }
}
