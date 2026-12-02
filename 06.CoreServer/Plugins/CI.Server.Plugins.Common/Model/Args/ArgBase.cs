using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Model.Args
{
    public class PageArgs
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
        public string Condition { get; set; } = "";
    }
    public class TimeSpanArgs : PageArgs
    {
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
