namespace CI.Server.Plugins.PCB.CNC.Models.Dtos
{
    public class DeviceGetYHPPInfoByMoOrderOutput
    {
        public string WORK_ORDER_NUMBER { get; set; }
        public List<string> YHPP { get; set; }

        public string CUSTOMER_PART_NUMBER { get; set; }

        public string CP_REV { get; set; }

        public string PARAMETER_VALUE { get; set; }

        public string ROHS { get; set; }

        public string TG { get; set; }

    }
}
