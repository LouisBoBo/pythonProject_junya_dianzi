using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportByInspectionWorkerService
{
    public class DeviceTaskDTO
    {
        public string CEQUIPMENT_CODE { get; set; } = "";
        public string CEQUIPMENT_CODE2 { get; set; } = "";
        public string CEQUIPMENT_NAME { get; set; } = "";
        public double? COEE { get; set; }
        public double? CPROGRESS { get; set; }
        public string CREAL_STATUS { get; set; } = "";
        public string CITEM_NO { get; set; } = "";
        public string CMACHINE_TIME { get; set; } = ""; // 或 DateTime（需手动解析）
        public string CFILE_NAME { get; set; } = "";
        public double? SumAlarm { get; set; }
        public double? AlarmTime { get; set; }
    }
}
