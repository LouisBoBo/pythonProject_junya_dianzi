using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportByInspectionWorkerService
{
    public class TemplateAuditDTO
    {
        /// <summary>
        /// CID
        /// </summary>
        public long CID { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public string CAUDIT_STATUS { get; set; }
        /// <summary>
        /// 审核备注
        /// </summary>
        public string CAUDIT_REMARK { get; set; }
    }
}
