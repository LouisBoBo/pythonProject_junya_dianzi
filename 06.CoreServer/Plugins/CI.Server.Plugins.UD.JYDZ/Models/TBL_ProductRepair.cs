using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_ProductRepair")]
    public class TBL_ProductRepair : ModelBase
    {
        public string CNAME_CREATED { get; set; }
        public string CNAME_MODIFIED { get; set; }
        public string CRepairType { get; set; }
        public string CBarcode { get; set; }
        public string CBarCodeType { get; set; }
        public string CLotNo { get; set; }
        public string CItem_No { get; set; }
        public string CRepairUser { get; set; }
        public string CRepairName { get; set; }
        public DateTime CRepairTime { get; set; }
        public string CMachineNo { get; set; }
    }
}
