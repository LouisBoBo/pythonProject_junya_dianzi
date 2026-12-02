using SqlSugar;
using CI.Server.Infrastructure;
using System;
using CI.Server.Infrastructure.DB;

namespace CI.Server.Plugins.EAP.CodeReader
{
    [Serializable]
    public class ModelMultekAPIResult
    {
        public bool Success { get; set; } = true;
        public ModelMultekUserLogin Data { get; set; }

    }
    public class ModelMultekUser
    {
        public string code { get; set; }
        public string password { get; set; }
        public string appid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class ModelMultekUserLogin
    {
        public long UserId { get; set; }
        public string CnName { get; set; }
        public string code { get; set; }
    }
}
