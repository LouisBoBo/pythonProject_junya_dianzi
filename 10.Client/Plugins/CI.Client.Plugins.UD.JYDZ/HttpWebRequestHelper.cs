using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Net;

using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
   
    public class HttpWebRequestHelper
    {
        public static T Post<T>(string apiUrl, string body)
        {
            return Post<T>(apiUrl, body, null);
        }

        public static T Post<T>(string apiUrl, string body, Dictionary<string, string> headers)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "Post";
            request.ContentType = "application/json";

            if (headers != null)
            {
                foreach (var item in headers)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
            }

            //body = "{\"username\": \"root\",\"password\": \"zr@123456\",\"grant_type\": \"password\",\"tenant_code\": \"33633\" }";

            byte[] postData = Encoding.UTF8.GetBytes(body);
            request.ContentLength = postData.Length;
            using (Stream write = request.GetRequestStream())
            {
                write.Write(postData, 0, postData.Length);
            }

            //write.Flush();
            //write.Dispose();

            //postData = null;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string resData = reader.ReadToEnd();
            reader.Close();
            reader.Dispose();

            response.Close();

            var res = JSONHelper.DeserializeJSON<T>(resData);
            return res;
        }

        public static T Get<T>(string apiUrl)
        {
            return Get<T>(apiUrl, null);
        }

        public static T Get<T>(string apiUrl, Dictionary<string, string> headers)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "Get";
            if (headers != null)
            {
                foreach (var item in headers)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
            }

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string resData = reader.ReadToEnd();
            reader.Close();
            reader.Dispose();

            var res = JSONHelper.DeserializeJSON<T>(resData);
            return res;
        }

        public static string SerializeJSON<T>(T data)
        {
            IsoDateTimeConverter timeConverter = new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" };
            return JsonConvert.SerializeObject(data, Formatting.Indented, timeConverter);
            //return Newtonsoft.Json.JsonConvert.SerializeObject(data);
        }

        public static T DeserializeJSON<T>(string json)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
        }
    }
}
