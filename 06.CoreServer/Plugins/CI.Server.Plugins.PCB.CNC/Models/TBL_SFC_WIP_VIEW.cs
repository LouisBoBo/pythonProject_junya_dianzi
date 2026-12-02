using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_SFC_WIP_VIEW")]
    public class TBL_SFC_WIP_VIEW 
    {
        public long CID { get; set; }
        public string BatchNo { get; set; }
        public string Units { get; set; }
        public string CITEM_NO { get; set; }
        public string Procwip { get; set; }
        public string ProcessID { get; set; }
    }

}
