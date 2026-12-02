using System.Data;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
{
    public class InPkgInitDto
    {
        /// <summary>
        /// 结存
        /// </summary>
        public DataTable BalanceInfo { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public DataTable OrderList{ get; set; }

        /// <summary>
        /// 包装规则
        /// </summary>

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }
    }
}
