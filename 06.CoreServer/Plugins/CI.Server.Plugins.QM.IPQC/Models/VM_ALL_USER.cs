using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [SugarTable("VM_ALL_USER")]
    public class VM_ALL_USER
    {
        public String CUSER_NAME { get; set; }
        public String CDISPLAY_NAME { get; set; }
    }
}
