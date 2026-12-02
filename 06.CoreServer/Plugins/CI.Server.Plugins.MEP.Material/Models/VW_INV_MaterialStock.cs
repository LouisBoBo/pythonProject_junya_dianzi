using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    [SugarTable("VW_INV_MaterialStock")]
    public class VW_INV_MaterialStock
    {
        //public string MaterialNo { get; set; }
        //public string InsideBarcode { get; set; }
        //public string OutBarcode { get; set; }
        public string PONo { get; set; }
        public string MaterialNo { get; set; }
        public string Keyin { get; set; }
        public string KeyinTime { get; set; }
        public string VendorID { get; set; }
        public string ProductDate { get; set; }
        public string VendorDelBatchno { get; set; }
    }
}
