using CI.Client.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;


namespace CI.Client.Plugins.UD.JY.FP.Package
{
   public class Program
    {


       // get方式
        public static string GetRequest(string url)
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
                Encoding encoding = Encoding.UTF8;
                request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers["Accept-Encoding"] = "gzip,deflase";
                request.AutomaticDecompression = DecompressionMethods.GZip;
                response = (HttpWebResponse)request.GetResponse();

                using (reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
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



        public static string POSTRequest(string url, string ParameterModel)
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
                request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                ServicePointManager.Expect100Continue = false;
                request.Method = "POST";
                request.ContentType = "application/json";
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
            catch (Exception ex)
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
}
