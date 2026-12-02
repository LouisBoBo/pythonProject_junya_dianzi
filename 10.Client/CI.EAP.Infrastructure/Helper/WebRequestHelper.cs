using System;
using System.Collections.Generic;
using System.Text;

using System.Net;
using System.IO;

namespace CI.EAP.Infrastructure
{
    public static class WebRequestHelper
    {
        /// <summary>
        /// 调用api返回json
        /// </summary>
        /// <param name="url">api地址</param>
        /// <param name="jsonstr">接收参数</param>
        /// <param name="type">类型</param>
        /// <returns></returns>
        public static string HttpApi(string url, string jsonstr, string type)
        {
            Encoding encoding = Encoding.UTF8;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);//webrequest请求api地址
            request.Accept = "text/html,application/xhtml+xml,*/*";
            request.ContentType = "application/json";
            request.Method = type.ToUpper().ToString();//get或者post
            byte[] buffer = encoding.GetBytes(jsonstr);
            request.ContentLength = buffer.Length;
            request.GetRequestStream().Write(buffer, 0, buffer.Length);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }


        public static HttpWebRequest CreateWebRequest(string token)
        {
            //发送模板消息
            Encoding encoding = Encoding.UTF8;
            string sendAddress = "https://api.weixin.qq.com/cgi-bin/message/template/send?access_token=" + token;
            HttpWebRequest sendRequest = (HttpWebRequest)WebRequest.Create(sendAddress);
            sendRequest.Method = "POST";
            sendRequest.ContentLength = 0;
            sendRequest.ContentType = "application/json";
            sendRequest.KeepAlive = true;
            sendRequest.ServicePoint.UseNagleAlgorithm = false;
            sendRequest.ServicePoint.ConnectionLimit = 20000;
            sendRequest.ServicePoint.Expect100Continue = false;
            //sendRequest.AllowReadStreamBuffering = false;
            sendRequest.Proxy = null;
            return sendRequest;
        }
    }
}
