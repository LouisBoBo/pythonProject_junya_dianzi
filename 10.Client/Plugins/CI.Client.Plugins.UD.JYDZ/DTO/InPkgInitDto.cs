using System.Collections.Generic;
using System.Data;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    public class InPkgInitDto
    {
        /// <summary>
        /// 结存
        /// </summary>
        public List<CurrentBalanceInfo> BalanceInfo { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public List<SALES_ORDER_INFO> OrderList{ get; set; }

        /// <summary>
        /// 包装规则
        /// </summary>

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }
    }
}
