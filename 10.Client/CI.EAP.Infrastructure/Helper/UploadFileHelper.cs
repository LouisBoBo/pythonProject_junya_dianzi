using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace CI.EAP.Infrastructure.Helper
{
    public class UploadFileHelper
    {
        public static string UploadFile(string api, string filePath, List<KeyValuePair<string, string>> paras)
        {
            if (!File.Exists(filePath))
            {
                throw new CustomException("要上传的文件不存在");
            }


            string fileName = Path.GetFileName(filePath);
            FileStream fs = null;
            BinaryReader fileReader = null;
            try
            {
                // 要上传的文件
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                fileReader = new BinaryReader(fs);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // 1.分界线
                    string boundary = string.Format("----{0}", DateTime.Now.Ticks.ToString("x")),       // 分界线可以自定义参数
                        beginBoundary = string.Format("--{0}\r\n", boundary),
                        endBoundary = string.Format("\r\n--{0}--\r\n", boundary);
                    byte[] beginBoundaryBytes = Encoding.UTF8.GetBytes(beginBoundary),
                        endBoundaryBytes = Encoding.UTF8.GetBytes(endBoundary);
                    // 2.组装开始分界线数据体 到内存流中
                    memoryStream.Write(beginBoundaryBytes, 0, beginBoundaryBytes.Length);
                    // 3.组装 上传文件附加携带的参数 到内存流中
                    if (paras != null && paras.Count > 0)
                    {
                        foreach (var keyValuePair in paras)
                        {
                            string parameterHeaderTemplate = string.Format("Content-Disposition: form-data; name=\"{0}\"\r\n\r\n{1}\r\n{2}", keyValuePair.Key, keyValuePair.Value, beginBoundary);
                            byte[] parameterHeaderBytes = Encoding.UTF8.GetBytes(parameterHeaderTemplate);

                            memoryStream.Write(parameterHeaderBytes, 0, parameterHeaderBytes.Length);
                        }
                    }
                    // 4.组装文件头数据体 到内存流中
                    string fileHeaderTemplate = string.Format("Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\nContent-Type: application/octet-stream\r\n\r\n", "FileName", fileName);
                    byte[] fileHeaderBytes = Encoding.UTF8.GetBytes(fileHeaderTemplate);
                    memoryStream.Write(fileHeaderBytes, 0, fileHeaderBytes.Length);
                    // 5.组装文件流 到内存流中
                    byte[] buffer = new byte[1024 * 1024 * 1];
                    int size = fileReader.Read(buffer, 0, buffer.Length);
                    while (size > 0)
                    {
                        memoryStream.Write(buffer, 0, size);
                        size = fileReader.Read(buffer, 0, buffer.Length);
                    }
                    // 6.组装结束分界线数据体 到内存流中
                    memoryStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
                    // 7.获取二进制数据
                    byte[] postBytes = memoryStream.ToArray();
                    // 8.HttpWebRequest 组装
                    HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(new Uri(api, UriKind.RelativeOrAbsolute));
                    webRequest.Method = "POST";
                    webRequest.Timeout = 10000;
                    webRequest.ContentType = string.Format("multipart/form-data; boundary={0}", boundary);
                    webRequest.ContentLength = postBytes.Length;
                    if (Regex.IsMatch(api, "^https://"))
                    {
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                        ServicePointManager.ServerCertificateValidationCallback = CheckValidationResult;
                    }
                    // 9.写入上传请求数据
                    using (Stream requestStream = webRequest.GetRequestStream())
                    {
                        requestStream.Write(postBytes, 0, postBytes.Length);
                        requestStream.Close();
                    }
                    // 10.获取响应
                    using (HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse())
                    {
                        using (StreamReader reader = new StreamReader(webResponse.GetResponseStream()))
                        {
                            string body = reader.ReadToEnd();
                            reader.Close();
                            return body;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
                if (fileReader != null)
                {
                    fileReader.Dispose();
                }
            }
        }

        static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }
    }
}
