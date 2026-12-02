using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC.Models
{

    [SugarTable("TemperatureHour")]
    public class TemperatureHour
    {
        public string ADDRESSCODE { get; set; }
        public string JCTYPE { get; set; }

        public decimal? EQUIPMENTVALUE { get; set; }

        public decimal? SIGNALINTENSITY { get;set;}

        public DateTime TIMES { get; set; }
        //public int ID { get; set; }
    }
}
