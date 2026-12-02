using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_BD_ERRORMSG
    /// </summary>
    [SugarTable("TBL_BD_ERRORMSG")]
    public class TBL_BD_ERRORMSG : ModelBase
    {

        /// <summary>
        /// 修理型号
        /// </summary>
        public string REPAIRTYPE { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public long? QTY { get; set; }

        /// <summary>
        /// 异常情况
        /// </summary>
        public string ERROR_MSG { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string REMARK { get; set; }




        [SugarColumn(IsIgnore = true)]
        public string BOARD_TYPE { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUST_CODE { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUST_NAME { get; set; }
    } 
}
