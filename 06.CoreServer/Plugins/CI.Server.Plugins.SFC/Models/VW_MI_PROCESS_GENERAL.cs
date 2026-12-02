using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    public class VW_MI_PROCESS_GENERAL
    {
        
        public string CITEM_NO { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CPARAM_NO { get; set; }
        public string CPARAM_VALUE { get; set; }
    }
}
