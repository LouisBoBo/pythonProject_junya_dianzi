using CI.Server.Infrastructure;

namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class FunctionResultT<T> : FunctionResult
    {
        public new T Datas { get; set; }
        public FunctionResultT() { }
        public FunctionResultT(T _datas)
        {
            Datas = _datas;
        }
    }
}
