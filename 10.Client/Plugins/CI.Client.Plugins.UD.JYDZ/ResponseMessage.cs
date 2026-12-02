using System;
using System.Collections.Generic;
using System.Text;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    /// <summary>
    /// 消息
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ResponseMessage<T>
    {
        public bool success { set; get; } = true;
        public Message message { set; get; }

        /// <summary>
        /// 数据
        /// </summary>
        public ResData<T> data { get; set; }

        #region 构造函数
        public ResponseMessage(bool resStatus, string resCode = "10100", string resMsg = "")
        {
            this.success = resStatus;
            this.data = new ResData<T>();
            this.message = new Message
            {
                code = resCode,
                content = resMsg
            };

        }

        public ResponseMessage() : this(ApiMessage.Success.resStatus, ApiMessage.Success.Code, ApiMessage.Success.Msg)
        {
        }

        #endregion
    }

    public class Message
    {
        public string code { get; set; } = "10100";
        public string content { get; set; }
        public string msg { get; set; }
        public string  stackTrace { get; set; }
    }

    public class ResData<T>
    {

        public bool Success { get; set; } = true;
        public string Content { get; set; } = "";
        public int TotalRows { get; set; } = 0;
        public T Datas { set; get; } = default(T);

        //public ResData()
        //{
        //    Success = true;
        //    Content = "";
        //    TotalRows = 0;
        //    Datas = default(T);
        //}
    }

    

}
