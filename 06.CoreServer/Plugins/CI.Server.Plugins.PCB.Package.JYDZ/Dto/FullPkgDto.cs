using System.Data;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
{
    public class FullPkgDto
    {
        /// <summary>
        /// 包装主表
        /// </summary>
        public TBL_SFC_PACKAGE PkgMain { get; set; }

        /// <summary>
        /// 包装子表（扩展表）
        /// </summary>
        public TBL_SFC_PACKAGE_EXTEND PkgExtend{ get; set; }

        
    }
}
