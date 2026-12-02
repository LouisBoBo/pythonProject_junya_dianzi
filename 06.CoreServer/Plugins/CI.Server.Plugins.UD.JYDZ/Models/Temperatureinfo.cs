using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("Temperatureinfo")]
    public class Temperatureinfo
    {
        public string addressCode { get; set; }
        public string addressName { get; set; }
        public string jctype { get; set; }
        public double equipmentMax { get; set; }
        public double equipmentMin { get; set; }
        public int ID { get; set; }
        public double specMax { get; set; }
        public int isDisabled { get; set; }

    }
}
