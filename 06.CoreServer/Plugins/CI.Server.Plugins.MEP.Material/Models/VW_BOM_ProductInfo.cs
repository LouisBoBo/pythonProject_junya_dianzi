using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    [SugarTable("VW_BOM_ProductInfo")]
    public class VW_BOM_ProductInfo
    {
        public string ProductId { get; set; }
        public string MProductID { get; set; }
        public string BomID { get; set; }
        public string ProcessID { get; set; }
        public string MaterialNo { get; set; }
        public double UseQty { get; set; }
        public string Unit { get; set; }
        public string ShadowMaterial { get; set; }
        public string Remark { get; set; }
        public string Keyin { get; set; }
        public string KeyinTime { get; set; }
        public string ProcessName { get; set; }
    }
}
