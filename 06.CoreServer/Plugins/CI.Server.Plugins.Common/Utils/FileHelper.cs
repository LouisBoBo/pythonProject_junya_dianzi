using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Utils
{
    public class FileHelper
    {
        /// <summary>
        /// 当前程序所在磁盘根目录 + WebApiLog，如 E:\WebApiLog
        /// </summary>
        private static readonly string RootPath = Path.Combine(
            Path.GetPathRoot(AppContext.BaseDirectory) ?? Path.DirectorySeparatorChar.ToString(),
            "MESFile");

        public static string  GetRootPath()
        {
            return Path.Combine(
                Path.GetPathRoot(AppContext.BaseDirectory) ?? Path.DirectorySeparatorChar.ToString(),
                "MESFile");
        }

        /// <summary>
        /// 保存文件
        /// </summary>
        /// <param name="filePath">相对路径，并且以"\"结尾</param>
        /// <param name="fileName">文件名，包含后缀</param>
        /// <param name="formFile"></param>
        public static string SaveFile(string filePath,string fileName,IFormFile formFile)
        {
            string fileFullPath =$@"{RootPath}\{ filePath}";
            Directory.CreateDirectory(fileFullPath);
            fileFullPath = fileFullPath + fileName;
            using (var fs = new FileStream(fileFullPath, FileMode.Create))
            {
                formFile.CopyToAsync(fs);
            }
            return fileFullPath;
        }

        public static string GetMD5(string filepath)
        {
            try
            {
                FileStream file = new FileStream(filepath, FileMode.Open);
                System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
                byte[] retVal = md5.ComputeHash(file);
                file.Close();

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < retVal.Length; i++)
                {
                    sb.Append(retVal[i].ToString("x2"));
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static byte[] ReadFileToByte(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] rtn = new byte[fs.Length];
                    fs.Read(rtn, 0, (int)fs.Length);
                    return rtn;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static string ReadFileToBase64(string filePath)
        {
            try
            {
                byte[] buffur = ReadFileToByte(filePath);
                return ByteToBase64(buffur);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void WriteFile(string filePath, byte[] buffer)
        {
            try
            {
                using (BinaryWriter bw = new BinaryWriter(File.Create(filePath)))
                {
                    bw.Write(buffer);
                    bw.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static byte[] Base64ToByte(string strbase64)
        {
            try
            {
                byte[] rtn = Convert.FromBase64String(strbase64);
                return rtn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string ByteToBase64(byte[] buffer)
        {
            try
            {
                string rtn = Convert.ToBase64String(buffer);
                return rtn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
