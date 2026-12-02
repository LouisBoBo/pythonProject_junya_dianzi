using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC.Models
{

    [SugarTable("Temperature")]
    public class Temperature
    {
        public string ADDRESSCODE { get; set; }
        public string JCTYPE { get; set; }

        public decimal? EQUIPMENTVALUE { get; set; }

        public decimal? SIGNALINTENSITY { get;set;}

        public string TIMES { get; set; }
    }
}
