using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    [SugarTable("TBL_BD_FUNC_FOUR_CONF")]
    public class TBL_BD_FUNC_FOUR_CONF : ModelBase
    {
        /// <summary>
        /// 关联部门ID
        /// </summary>
        public long CORG_ID { get; set; }
        /// <summary>
        ///  工序名称
        /// </summary>
        public string CPROCESS_NAME { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string CFLOOR { get; set; }

        /// <summary>
        /// 主管ID
        /// </summary>
        public string CDIRECTOR_NO { get; set; }
        /// <summary>
        /// 工程工程师ID
        /// </summary>
        public string CENGINEER_GY_NO{ get; set; }
        /// <summary>
        /// 品质工程师ID
        /// </summary>
        public string CENGINEER_PZ_NO { get; set; }
        /// <summary>
        /// 维护工程师ID
        /// </summary>
        public string CENGINEER_WH_NO { get; set; }

        /// <summary>
        /// 主管
        /// </summary>
        public string CDIRECTOR_NAME { get; set; }
        /// <summary>
        /// 工艺工程师
        /// </summary>
        public string CENGINEER_GY_NAME { get; set; }
        /// <summary>
        /// 品质工程师
        /// </summary>
        public string CENGINEER_PZ_NAME{ get; set; }
        /// <summary>
        /// 维护工程师
        /// </summary>
        public string CENGINEER_WH_NAME { get; set; }


        /// <summary>
        /// 供应商ID
        /// </summary>
        public string SUPPLIER_NO { get; set; }

        /// <summary>
        /// 供应商
        /// </summary>
        public string SUPPLIER_NAME { get; set; }

        /// <summary>
        /// 工程ID
        /// </summary>
        public string ENGINEERING_NO { get; set; }

        /// <summary>
        /// 工程
        /// </summary>
        public string ENGINEERING_NAME { get; set; }

        /// <summary>
        /// 其他ID
        /// </summary>
        public string OTHER_NO { get; set; }

        /// <summary>
        /// 其他
        /// </summary>
        public string OTHER_NAME { get; set; }

    }
}
