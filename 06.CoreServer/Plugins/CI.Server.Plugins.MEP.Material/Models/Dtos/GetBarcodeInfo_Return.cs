namespace CI.Server.Plugins.MEP.Material.Models.Dtos
{
    public class GetBarcodeInfo_Return
    {
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_SPEC { get; set; }

        public decimal CQTY { get; set; }

        public string CBARCODE { get; set; }

        public string CSUPPLIER_NAME { get; set; }

        
    }
}
