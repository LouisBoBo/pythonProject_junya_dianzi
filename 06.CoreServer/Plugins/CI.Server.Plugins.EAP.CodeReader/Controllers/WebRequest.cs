using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.EAP.CodeReader
{
    public static class XLWebRequest
    {
        public static string POSTRequest(string IP, string url, string ParameterModel)
        {
            //结果
            string result = "";
            //请求类
            HttpWebRequest request = null;
            //请求响应类
            HttpWebResponse response = null;
            //响应结果读取类
            StreamReader reader = null;
            try
            {
                request = System.Net.WebRequest.Create("http://" + IP + url) as HttpWebRequest;
                ServicePointManager.Expect100Continue = false;
                request.Method = "POST";
                request.ContentType = "text/xml";
                request.Timeout = 60000;
                //var param = JsonConvert.SerializeObject(ParameterModel);
                byte[] data = Encoding.UTF8.GetBytes(ParameterModel);
                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
                response = (HttpWebResponse)request.GetResponse();
                reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                result = reader.ReadToEnd();
            }
            catch(Exception ex)
            {
                result = ex.Message.ToString();
            }
            finally
            {
                if (request != null)
                {
                    request.Abort();
                }
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }
                if (response != null)
                {
                    response.Close();
                }
            }
            return result; 
        }
    }
    [Serializable]
    public class JSON_PACKGE_RETURN
    {
        public bool success { get; set; }
        public CMessage message { get; set; }
        public object data { get; set; }
        
    }
    public class CMessage
    {
        public string code { get; set; }
        public string content { get; set; }
    }
}
