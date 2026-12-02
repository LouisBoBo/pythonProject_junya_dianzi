using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportByInspectionWorkerService
{
    /// <summary>
    /// 车间用户推送
    /// </summary>
    public class WorkUserDTO
    {
        /// <summary>
        /// 推送账号
        /// </summary>
        public string CACCOUNT { get; set; }
        /// <summary>
        /// 推送车间
        /// </summary>
        public string WORKSHOP_NAME { get; set; }
    }
}
