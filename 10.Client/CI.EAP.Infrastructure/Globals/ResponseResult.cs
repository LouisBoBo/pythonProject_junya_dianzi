using System;
using System.Collections.Generic;
using System.Text;

namespace CI.EAP.Infrastructure
{
    /// <summary>
    /// 工业互联网API接口响应结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ResponseResult<T>
    {
        public bool success { set; get; } = true;
        public string code { set; get; } = "0";
        public string msg { get; set; }
        public T data { get; set; }

        #region 构造函数
        public ResponseResult(bool resStatus, string code = "0", string resMsg = "")
        {
            this.success = resStatus;
            this.code = code;
            this.data = default(T);
            this.msg = resMsg;
        }
        #endregion
    }


}
