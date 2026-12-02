using System.Data;
using System.DirectoryServices.Protocols;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
{
    public class ScanInPkgDto
    {
        public string Barcode { get; set; } = "";
        /// <summary>
        /// 首包信息
        /// </summary>
        public VM_PACKAGE FirstPkgInfo { get; set; }

        /// <summary>
        /// 所有内包信息
        /// </summary>
        public VM_PACKAGE ThisPkgInfo { get; set; }

        /// <summary>
        /// 包装规则
        /// </summary>

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }
    }
}
