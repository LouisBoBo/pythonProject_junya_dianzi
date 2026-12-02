using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Net;

using System.Threading.Tasks;
using System.Net.Http;

namespace ExportByInspectionWorkerService
{
   
    public class HttpWebRequestHelper
    {
        public static T Post<T>(string apiUrl, string body)
        {
            return Post<T>(apiUrl, body, null);
        }

        public static T Post<T>(string apiUrl, string body, Dictionary<string, string> headers)
        {
            //释放资源，每次请求重新创建
            using (var client = new HttpClient())
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                    if (headers != null)
                    {
                        foreach (var item in headers)
                        {
                            request.Headers.Add(item.Key, item.Value);
                        }
                    }

                    var response = client.SendAsync(request).Result;
                    response.EnsureSuccessStatusCode();
                    var resData = response.Content.ReadAsStringAsync().Result;
                    return JSONHelper.DeserializeJSON<T>(resData);
                }
                catch (Exception ex)
                {
                    throw new CustomException($"POST请求失败: {apiUrl}", ex);
                }
            }
            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            //request.Method = "Post";
            //request.ContentType = "application/json";

            //if(headers!= null)
            //{
            //    foreach(var item in headers)
            //    {
            //        request.Headers.Add(item.Key, item.Value);
            //    }
            //}

            ////body = "{\"username\": \"root\",\"password\": \"zr@123456\",\"grant_type\": \"password\",\"tenant_code\": \"33633\" }";

            //byte[] postData = Encoding.UTF8.GetBytes(body);
            //request.ContentLength = postData.Length;
            //using (Stream write = request.GetRequestStream())
            //{
            //    write.Write(postData, 0, postData.Length);
            //}

            ////write.Flush();
            ////write.Dispose();

            ////postData = null;

            //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //StreamReader reader = new StreamReader(response.GetResponseStream());
            //string resData = reader.ReadToEnd();
            //reader.Close();
            //reader.Dispose();

            //response.Close();

            //var res = JSONHelper.DeserializeJSON<T>(resData);
            //return res;
        }

        public static T Get<T>(string apiUrl)
        {
            return Get<T>(apiUrl, null);
        }

        public static T Get<T>(string apiUrl, Dictionary<string, string> headers)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);

                    if (headers != null)
                    {
                        foreach (var item in headers)
                        {
                            request.Headers.Add(item.Key, item.Value);
                        }
                    }

                    var response = client.SendAsync(request).Result;
                    response.EnsureSuccessStatusCode();
                    var resData = response.Content.ReadAsStringAsync().Result;
                    return JSONHelper.DeserializeJSON<T>(resData);
                }
                catch (Exception ex)
                {
                    throw new CustomException($"GET请求失败: {apiUrl}", ex);
                }
            }
            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            //request.Method = "Get";
            //if (headers != null)
            //{
            //    foreach (var item in headers)
            //    {
            //        request.Headers.Add(item.Key, item.Value);
            //    }
            //}

            //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //StreamReader reader = new StreamReader(response.GetResponseStream());
            //string resData = reader.ReadToEnd();
            //reader.Close();
            //reader.Dispose();

            //var res = JSONHelper.DeserializeJSON<T>(resData);
            //return res;
        }

        public static bool UploadFile(string apiUrl, string filePath, byte[] paraContent)
        {
            if (!File.Exists(filePath))
            {
                throw new CustomException("文件不存在");
            }

           

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "Post";
            request.ContentType = "application/json";
            request.AllowWriteStreamBuffering = false;
            
            Stream write = request.GetRequestStream();

            // 要上传的文件
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            BinaryReader fileReader = new BinaryReader(fs);

            //每次上传4k
            int bufferLength = 4096;
            byte[] buffer = new byte[bufferLength];
            //已上传的字节数
            long offset = 0;
            
            int size = fileReader.Read(buffer, 0, bufferLength);
            
            while (size > 0)
            {
                write.Write(buffer, 0, size);
                offset += size;
                size = fileReader.Read(buffer, 0, bufferLength);
            }

            //write.Write(postData);
            write.Flush();
            write.Dispose();


            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string resData = reader.ReadToEnd();
            reader.Close();
            reader.Dispose();

            response.Close();

            var res = JSONHelper.DeserializeJSON<bool>(resData);
            return res;
        }

        public static void DownLoadFile(string url, string fileName)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            WebResponse response = request.GetResponse();
            Stream stream = response.GetResponseStream();

            byte[] buffer = new byte[1024];
            Stream outStream = CreateFile(fileName);
            Stream inStream = response.GetResponseStream();

            int l;
            do
            {
                l = inStream.Read(buffer, 0, buffer.Length);
                if (l > 0)
                    outStream.Write(buffer, 0, l);
            }
            while (l > 0);

            stream.Close();
            outStream.Close();
            inStream.Close();
        }



        private static FileStream  CreateFile(string fileName)
        {
            string filePath = Path.GetDirectoryName(fileName);
            if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);
            return File.Create(fileName);
        }
    }
}
