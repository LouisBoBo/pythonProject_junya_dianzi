using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    [SugarTable("TBL_BD_EMP_ENTRUST")]
    public class TBL_BD_EMP_ENTRUST : ModelBase
    {
        
        /// <summary>
        ///  谁委托
        /// </summary>
        public string CENTRUST_FROM { get; set; }

        /// <summary>
        /// 委托谁
        /// </summary>
        public string CENTRUST_TO { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime CSDATE { get; set; }= DateTime.Now;
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime CEDATE { get; set; }=DateTime.Now;  

        [SugarColumn(IsIgnore =true)]
		public string CENTRUST_FROM_REALNAME { get; set; }

		[SugarColumn(IsIgnore = true)]
		public string CENTRUST_TO_REALNAME { get; set; }
	}
}
