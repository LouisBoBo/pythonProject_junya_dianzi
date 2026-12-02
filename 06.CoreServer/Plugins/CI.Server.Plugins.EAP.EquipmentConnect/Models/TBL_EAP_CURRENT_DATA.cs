using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.EquipmentConnect.Models
{
	[SugarTable("TBL_EAP_CURRENT_DATA", IsCreateTableFiledSort = true)]
	public class TBL_EAP_CURRENT_DATA : ModelBase
	{
        [SugarColumn(IsNullable = true)]
        public long? CTAG_ID { get; set; }

        [SugarColumn(IsNullable = true)]
        public string CVALUE { get; set; }
    }
}
