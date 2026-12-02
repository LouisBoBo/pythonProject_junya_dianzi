using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("VM_ALL_USER")]
    public class VM_ALL_USER : ModelBase
    {
        public String CUSER_NAME { get; set; }
        public String CDISPLAY_NAME { get; set; }
    }
}
