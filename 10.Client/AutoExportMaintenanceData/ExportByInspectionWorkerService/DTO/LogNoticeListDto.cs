using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportByInspectionWorkerService
{
    public class LogNoticeListDto
    {
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }

        /// <summary>
        /// 车间名称
        /// </summary>
        public string? WORKSHOP_NAME { get; set; }

        /// <summary>
        /// 主管ID
        /// </summary>
        public string CDIRECTOR_NO { get; set; }

        /// <summary>
        /// 主管
        /// </summary>
        public string CDIRECTOR_NAME { get; set; }

        /// <summary>
        /// 工艺工程师ID
        /// </summary>
        public string CENGINEER_GY_NO { get; set; }

        /// <summary>
        /// 工艺工程师
        /// </summary>
        public string CENGINEER_GY_NAME { get; set; }

        /// <summary>
        /// 品质工程师ID
        /// </summary>
        public string CENGINEER_PZ_NO { get; set; }

        /// <summary>
        /// 品质工程师
        /// </summary>
        public string CENGINEER_PZ_NAME { get; set; }

        /// <summary>
        /// 维护工程师ID
        /// </summary>
        public string CENGINEER_WH_NO { get; set; }

        /// <summary>
        /// 维护工程师
        /// </summary>
        public string CENGINEER_WH_NAME { get; set; }
    }
}
