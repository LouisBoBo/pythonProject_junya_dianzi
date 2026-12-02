using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("Temperature")]
    public class Temperature
    {
       public string addressCode { get; set; }
        public string jctype { get; set; }
        public double equipmentValue { get; set; }
        public int signalIntensity { get; set; }
        public string times { get; set; }
        public double createdate { get; set; }
        public int ID { get; set; }

    }
}
