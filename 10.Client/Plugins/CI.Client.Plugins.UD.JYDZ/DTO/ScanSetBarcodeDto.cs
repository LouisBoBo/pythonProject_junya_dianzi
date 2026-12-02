using System.Collections.Generic;
using System.Data;
using CI.Client.Plugins.UD.JY.FP.Package.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    public class ScanSetBarcodeDto
    {
        public string Barcode { get; set; } = "";
        public TBL_SFC_PACKAGE_SET FirstSetInfo { get; set; }


        public TBL_SFC_PACKAGE_SET ThisSetInfo { get; set; }

        /// <summary>
        /// 包装规则
        /// </summary>

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }

        /// <summary>
        /// 结存
        /// </summary>
        public List<CurrentBalanceInfo> BalanceInfo { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public List<SALES_ORDER_INFO> OrderList { get; set; }
    }
}
