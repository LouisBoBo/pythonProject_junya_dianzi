using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Http;


using System.IO;



namespace CI.EAP.Infrastructure
{
    public class FileTransferHelper1
    {
        /// <summary>
        /// .net 4.0不可用
        /// </summary>
        /// <param name="apiUrl"></param>
        /// <param name="filePath"></param>
        /// <param name="workStationId"></param>
        /// <param name="serviceId"></param>
        /// <param name="reqGetLogId"></param>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public static int UploadFile(string apiUrl, string filePath,string workStationId,string serviceId, string reqGetLogId,DateTime startTime)
        {
            int fSize = 0;
            //HttpClient client = new HttpClient(new HttpClientHandler() { UseCookies = false })//若想手动设置Cookie则必须设置UseCookies = false
            //从httpClient池取client
            //HttpClient client = HttpClientHelper.GetHttpClientPool().GetItem();
            //if (client == null)
            //{
            //    throw new CustomException(GlobalConstant.GetHttpClinetErrMsg);
            //}

            //if (string.IsNullOrEmpty(filePath) && !File.Exists(filePath))
            //{
            //    return 0;
            //}

            //string fileName = Path.GetFileName(filePath);
            //FileStream fStream = null;

            //try
            //{
            //    fStream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            //    fSize = (int)fStream.Length;

            //    string boundary = string.Format("----WebKitFormBoundary{0}", DateTime.Now.Ticks.ToString("x"));

            //    MultipartFormDataContent content = new MultipartFormDataContent(boundary);

            //    //httpReq.ContentType = "multipart/form-data; boundary=" + strBoundary;
            //    //content.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
            //    content.Headers.Remove("Content-Type");
            //    content.Headers.TryAddWithoutValidation("Content-Type", "multipart/form-data; boundary=" + boundary);
            //    //content.Headers.Add("Cookie", TokenManager.Token);
            //    content.Headers.Add("client", "true");

            //    content.Add(new StringContent(workStationId), "WorkStationId");
            //    content.Add(new StringContent(serviceId), "ServiceId");
            //    content.Add(new StringContent(reqGetLogId), "ReqGetLogId");
            //    content.Add(new StringContent(startTime.ToString()), "StartTime");
            //    content.Add(new StreamContent(fStream, fSize), "filename", fileName);
               
            //    // content.Add(new StringContent(JsonHelper.Serialize(entity)), "dtoStr");

               
            //    var response = client.PostAsync(apiUrl, content).Result;

            //    string resContent = response.Content.ReadAsStringAsync().Result;
            //    var res = JSONHelper.DeserializeJSON<ResponseMessage<bool>>(resContent);

            //    if (!res.data.Success)
            //    {
            //        throw new CustomException(res.data.Content);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw new CustomException(ex.Message);
            //}
            //finally
            //{
            //    if (fStream != null)
            //    {
            //        //关闭文件流
            //        fStream.Close();
            //    }
            //    //client.Dispose();
            //    HttpClientHelper.GetHttpClientPool().ReturnItem(ref client);
            //}
            return fSize;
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

            outStream.Close();
            inStream.Close();
        }



        private static FileStream CreateFile(string fileName)
        {
            string filePath = Path.GetDirectoryName(fileName);
            if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);
            return File.Create(fileName);
        }


        

        /// <summary>
        /// 将本地文件上传到指定的服务器(HttpWebRequest方法)
        /// </summary>
        /// <param name="address">文件上传到的服务器</param>
        /// <param name="fileNamePath">要上传的本地文件（全路径）</param>
        /// <param name="saveName">文件上传后的名称</param>
        /// <returns>服务器反馈信息</returns>
        public static string UploadWithWebRequest(string address, string fileNamePath, string workStationId, string serviceId, string reqGetLogId, DateTime startTime)
        {
            // 要上传的文件
            FileStream fs = new FileStream(fileNamePath, FileMode.Open, FileAccess.Read);
            BinaryReader r = new BinaryReader(fs);

            //时间戳
            string strBoundary = "----------" + DateTime.Now.Ticks.ToString("x");
            byte[] boundaryBytes = Encoding.ASCII.GetBytes("\r\n--" + strBoundary + "\r\n");
            //请求头部信息
            string saveName = Path.GetFileName(fileNamePath);
            StringBuilder sb = new StringBuilder();
            sb.Append("--");
            sb.Append(strBoundary);
            sb.Append("\r\n");
            sb.Append("Content-Disposition: form-data; name=\"");
            sb.Append("file");
            sb.Append("\"; filename=\"");
            sb.Append(saveName);
            sb.Append("\"");
            sb.Append("\r\n");
            sb.Append("Content-Type: ");
            sb.Append("application/octet-stream");
            sb.Append("\r\n");
            sb.Append("\r\n");
            string strPostHeader = sb.ToString();
            byte[] postHeaderBytes = Encoding.UTF8.GetBytes(strPostHeader);

            // 根据uri创建HttpWebRequest对象
            HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(new Uri(address));
            httpReq.Method = "POST";

            //对发送的数据不使用缓存【重要、关键】
            httpReq.AllowWriteStreamBuffering = false;

            //设置获得响应的超时时间（300秒）

            //httpReq.Timeout = 300000;

            httpReq.ContentType = "multipart/form-data; boundary=" + strBoundary;
            long length = fs.Length + postHeaderBytes.Length + boundaryBytes.Length;
            long fileLength = fs.Length;
            httpReq.ContentLength = length;

            try
            {
                //每次上传4k
                int bufferLength = 4096;
                byte[] buffer = new byte[bufferLength];
                //已上传的字节数
                long offset = 0;

                //开始上传时间
                //DateTime startTime = DateTime.Now;
                int size = r.Read(buffer, 0, bufferLength);
                Stream postStream = httpReq.GetRequestStream();

                //发送请求头部消息
                postStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);
                while (size > 0)
                {
                    postStream.Write(buffer, 0, size);
                    offset += size;
                    TimeSpan span = DateTime.Now - startTime;
                    //1024*1024=1048576
                    size = r.Read(buffer, 0, bufferLength);
                }

                //添加尾部的时间戳

                postStream.Write(boundaryBytes, 0, boundaryBytes.Length);
                postStream.Close();
                //获取服务器端的响应
                WebResponse webRespon = httpReq.GetResponse();
                Stream s = webRespon.GetResponseStream();
                StreamReader sr = new StreamReader(s);
                //读取服务器端返回的消息
                string serverMsg = sr.ReadLine();
                s.Close();
                sr.Close();
            }

            catch (Exception ex)
            {
                LogHelper.Error(ex.Message);
            }
            finally
            {

                fs.Close();
                r.Close();
            }
            return "";
        }
    }
}
