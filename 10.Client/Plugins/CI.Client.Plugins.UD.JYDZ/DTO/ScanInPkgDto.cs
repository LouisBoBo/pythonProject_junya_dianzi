using System.Collections.Generic;
using System.Data;
using CI.Client.Plugins.UD.JY.FP.Package.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    public class ScanInPkgDto
    {
        public string Barcode { get; set; } = "";
        public VM_PACKAGE FirstPkgInfo { get; set; }

        public VM_PACKAGE ThisPkgInfo { get; set; }
        /// <summary>
        /// 包装规则
        /// </summary>

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }
    }
}
