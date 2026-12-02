using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace CI.EAP.Infrastructure
{
    /// <summary>
    /// .net 4.0 不可用
    /// </summary>
    public class HttpClientHelper
    {
        //public static async Task<T> Post<T>(string apiUrl,string body, HttpClient httpClient)
        //{
           
        //    HttpContent requestContent = new StringContent(body);
        //    requestContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");


        //    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, requestContent);

        //    string content = await response.Content.ReadAsStringAsync();
        //    var res = JSONHelper.DeserializeJSON<T>(content);
        //    return res;
        //}

        //public static async Task<T> Get<T>(string apiUrl, HttpClient httpClient)
        //{
        //    //HttpContent requestContent = new StringContent(body);
        //    //requestContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");


        //    HttpResponseMessage response = await httpClient.GetAsync(apiUrl);

        //    string content = await response.Content.ReadAsStringAsync();
        //    var res = JSONHelper.DeserializeJSON<T>(content);
        //    return res;
        //}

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
