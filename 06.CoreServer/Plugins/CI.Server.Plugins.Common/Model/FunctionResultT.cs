using CI.Server.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Model
{
    public class FunctionResultT<T> : FunctionResult
    {
        public new T Datas { get; set; }
        public FunctionResultT() { }
        public FunctionResultT(T _datas)
        {
            Datas = _datas;
        }
        private string _Content;
        /// <summary>
        /// 返回的文本
        /// </summary>
        public new string Content
        {
            get
            {
                if (ContentList.Count > 0)
                {
                    return $"{(string.IsNullOrEmpty(_Content) ? "" : (_Content + "\n"))}{string.Join(",", ContentList)}";
                }
                return _Content;
            }
            set
            {
                if (_Content != value)
                {
                    _Content = value;
                }
            }
        }
        private List<string> ContentList { get; set; } = new List<string>();
        /// <summary>
        /// 多文本内容可以用这个方法添加，最后会用逗号拼接成一个字符串
        /// </summary>
        /// <param name="content"></param>
        public void AddContent(string content)
        {
            if (ContentList == null) { ContentList = new List<string>(); }
            ContentList.Add(content);
        }
        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="content"></param>
		public void OK(string content = "")
        {
            this.Success = true;
            Content = content;
        }
        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="content"></param>
		public void OK(List<string> content)
        {
            this.Success = true;
            ContentList = content;
        }
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="content"></param>
        public void Fail(string content = "")
        {
            this.Success = false;
            Content = content;
        }
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="content"></param>
        public void Fail(List<string> content)
        {
            this.Success = false;
            ContentList = content;
        }
    }
}
