using System;
using System.Collections.Generic;
using System.Text;

namespace CI.Server.Plugins.SPC
{
    public class ResultQuartzData
    {
        public int? id { set; get; }
        public bool status { get; set; }
        public string message { get; set; }
    }

    public class ResultData<T> where T :class
    {
        public int total { get; set; }
        public List<T> data { get; set; }
    }
}
