using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC.Models
{

    [SugarTable("Temperatureinfo")]
    public class Temperatureinfo
    {
        public string addressCode { get; set; }
        public string addressName { get; set; }
        public string jctype { get; set; }

        public decimal equipmentMax { get; set; }

        public decimal equipmentMin { get;set;}
        public int ID { get; set; }

        public decimal specMax { get; set; }
        public  decimal specMin { get; set; }

        public DateTime currTime { get; set; }
        public decimal currValue { get; set; }

        public DateTime currHour { get; set; }
        public decimal currHourValue { get; set; }

        /// <summary>
        /// 最近推送时间
        /// </summary>
        public DateTime? lastPustTime { get; set; }

    }
}
