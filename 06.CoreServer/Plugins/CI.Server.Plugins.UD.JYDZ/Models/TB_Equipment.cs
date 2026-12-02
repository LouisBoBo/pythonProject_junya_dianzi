using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TB_Equipment")]
    public class TB_Equipment : ModelBase
    {
        public string CNAME_CREATED { get; set; }
        public string CNAME_MODIFIED { get; set; }
        public string ENo { get; set; }
        public string EName { get; set; }
        public string Standards { get; set; }
        public string DeptNo { get; set; }
        public string DeptName { get; set; }
        public string PurchaseDate { get; set; }
        public string D001 { get; set; }
        public string D001Name { get; set; }
        public string D002 { get; set; }
        public string D002Name { get; set; }
    }
}
