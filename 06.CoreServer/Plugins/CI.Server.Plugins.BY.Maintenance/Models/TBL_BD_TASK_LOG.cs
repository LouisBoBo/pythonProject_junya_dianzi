using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_BD_TASK_LOG")]
    public class TBL_BD_TASK_LOG : ModelBase
    {
		/// <summary>
		/// 01:设备点检
		/// </summary>
		public String CKIND { get; set; } = "01";
        public int CTASK_COUNT { get; set; }

		public int CFINISH_COUNT { get; set; }
		public DateTime CTASK_DATE { get; set; }

		public DateTime CTASK_START_DATE { get; set; }
		public DateTime CTASK_END_DATE { get; set; }
    }
}
