using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportByInspectionWorkerService
{
    public class CheckTaskDTO
    {
        /// <summary>
        /// 任务类型
        /// </summary>
        public string CTASK_TYPE { get; set; }
        /// <summary>
        /// 频次
        /// </summary>
        public string CTASK_TAG { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime CTASK_CREATED_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime CTASK_STAND_TIME_S { get; set; }
        /// <summary>
        /// 模板名称
        /// </summary>
        public string CTEMP_NAME { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string CWC_NAME { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string CWC_NO { get; set; }
        /// <summary>
        /// 车间名称
        /// </summary>
        public string CWC_PROCESS_NAME { get; set; }
        /// <summary>
        /// 车间编号
        /// </summary>
        public string CWC_PROCESS_NO { get; set; }

    }
}
