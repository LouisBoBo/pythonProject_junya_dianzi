using System.Data;
using System.DirectoryServices.Protocols;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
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
        public DataTable BalanceInfo { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public DataTable OrderList { get; set; }
    }
}
