using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;


namespace CI.EAP.Infrastructure
{
    public class FileHelper
    {
        public static byte[] FileToByteArray(string fileName)
        {
            byte[] buff = null;

            FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            long numBytes = new FileInfo(fileName).Length;
         
            buff = br.ReadBytes((int)numBytes);
            fs.Close();
            br.Close();
            return buff;
        }

        public static void ByteArrayToFile(byte[] fileContent, string targetFile)
        {
            string dir = Path.GetDirectoryName(targetFile);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (MemoryStream dataStream = new MemoryStream(fileContent))
            {
                using (FileStream stream = new FileStream(targetFile, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    int bufferSize = 1024;
                    byte[] buffer = new byte[bufferSize];
                    while (dataStream.Read(buffer, 0, bufferSize) != 0)
                    {
                        stream.Write(buffer, 0, bufferSize);
                    }

                    stream.Close();
                }
                dataStream.Close();
            }
        }
        /// <summary>
        /// 写入文本到文件
        /// </summary>
        /// <param name="destDir">目录</param>
        /// <param name="fileName">要写入的文件名</param>
        /// <param name="content">内容</param>
        public static void WriteTextToFile(string destDir,string fileName, string content)
        {
            string fullName = Path.Combine(destDir, fileName);
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            if (!File.Exists(fullName))
            {
                using (FileStream fs = File.Create(fullName))
                {
                    fs.Close();
                    fs.Dispose();
                }
            }

            using (StreamWriter writer = new StreamWriter(fullName, false, Encoding.Default))
            {
                writer.BaseStream.Seek(0, SeekOrigin.End);
                writer.WriteLine("{0}",content);
                writer.Flush();
            }
        }

        public static void WriteErrorLogToFile(string errMsg)
        {
            List<string> lines = new List<string>();
            lines.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            lines.Add(errMsg);
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "err_log.log");
            WriteTextToFileByLine(filePath, lines);
        }

        public static void WriteTextToFileByLine(string filePath, List<string> lines)
        {
            string destDir = Path.GetDirectoryName(filePath);

            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            //if (!File.Exists(filePath))
            //{
            //    using (FileStream fs = File.Create(filePath))
            //    {
            //        fs.Close();
            //        fs.Dispose();
            //    }
            //}

            using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.BaseStream.Seek(0, SeekOrigin.End);
                    foreach (var content in lines)
                    {
                        writer.WriteLine("{0}", content);
                    }
                    writer.Flush();
                }
            }
        }

        public static void StreamToFile(Stream data, string targetFile)
        {
            byte[] fileContent = new byte[data.Length];
            ByteArrayToFile(fileContent, targetFile);
        }

        /// <summary>
        /// 流写文件
        /// </summary>
        /// <param name="stream">流</param>
        /// <param name="path">文件保存路径</param>
        /// <returns>文件大小（字节）</returns>
        public static long StreamWriteFile(System.IO.Stream stream, string path)
        {
            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            const int FILE_WRITE_SIZE = 1024;//写出缓冲区大小
            long writeCount = 0;
            using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Write, FILE_WRITE_SIZE, true))
            {
                byte[] byteArr = new byte[FILE_WRITE_SIZE];
                int readCount = 0;
                while ((readCount = stream.Read(byteArr, 0, byteArr.Length)) > 0)
                {
                    fileStream.Write(byteArr, 0, readCount);
                    writeCount += readCount;
                }
            }
            return writeCount;
        }

        public static void CopyFile(string file, string targetDir)
        {
            if (!File.Exists(file))
            {
                return;
            }
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }
            string fileName = Path.GetFileName(file);
            File.Copy(file, targetDir + @"\" + fileName, true);
        }

        public static DateTime GetFileLastAccessTime(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return GlobalConstant.InitDate;
            }

            FileInfo fileInfo = new FileInfo(fileName);

            DateTime lastTime = fileInfo.LastWriteTime;
            fileInfo = null;

            return lastTime;
        }

        /// <summary>
        /// 读文件的第N行
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="rowIndex"></param>
        /// <returns></returns>
        public static string ReaderContentByRow(string filePath, int rowIndex)
        {
            if (!File.Exists(filePath))
            {
                return "";
            }

            string content = "";
            int i = 0;
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    while (!reader.EndOfStream)
                    {
                        if (i == rowIndex)
                        {
                            content = reader.ReadLine();
                            break;
                        }
                       i++;
                    }
                }
            }

            return content;
        }

        public static List<string> ReadNewExceptionFromLogFile(string fileName,DateTime lastExceptionTime)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }
            //var file = File.OpenRead(fileName);
            FileInfo fileInfo = new FileInfo(fileName);
            if (fileInfo.LastWriteTime <=lastExceptionTime)
            {
                return new List<string>() { ""};
            }
            fileInfo = null;
            var file = File.OpenRead(fileName);
            List<string> list = new List<string>();
            int lineCount = 2;            
            try
            {              
                int i = 0;
                using (var stream = new StreamReader(file))
                {
                    while (!stream.EndOfStream && i < lineCount)
                    {
                        list.Add(stream.ReadLine());
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            finally
            {
                if (file != null)
                    file.Close();
            }

            return list;
        }

        

        public static string ReadFileContent(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return "";
            }
            string content = "";

            try
            {
                
                using (var stream = new StreamReader(fileName))
                {
                    content = stream.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            

            return content;
        }

        public static List<string> ReadFileContentByLine(string fileName)
        {
            List<string> contentList = new List<string>();
            if (!File.Exists(fileName))
            {
                return contentList;
            }
            string content = "";
            using (FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (StreamReader reader = new StreamReader(stream,Encoding.Default))
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    while (!reader.EndOfStream)
                    {
                        content = reader.ReadLine();
                        contentList.Add(content);
                    }
                }
            }

            return contentList;
        }

        /// <summary>
        /// 验证字符串是否是正确的目录
        /// </summary>
        /// <returns></returns>
        public static bool CheckDirectoryIsValid(string path)
        {
            System.Text.RegularExpressions.Regex regex =  new System.Text.RegularExpressions.Regex(@"^[a-zA-Z]:((\\+[^\/:*?""<>|]+)+)\s*$");
            if (regex.IsMatch(path))
            {
                return true;
            }

            return false;
        }
        /// <summary>
        /// 将某个目录下的指定日期前的文件移到指定目录
        /// </summary>
        /// <param name="srcDir">要移动的目录名</param>
        /// <param name="destDir">目标目录</param>
        /// <param name="beforeDate">移动该日期前的文件</param>
        public static void MoveFile(string srcDir, string destDir, DateTime beforeDate)
        {
            try
            {
                if (!Directory.Exists(srcDir))
                {
                    return;
                }

                destDir = $"{destDir}\\{beforeDate.AddDays(-1).ToString("yyyy-MM-dd")}-b";

                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                DirectoryInfo directory = new DirectoryInfo(srcDir);
                FileInfo[] files = directory.GetFiles();
                List<FileInfo> fileInfoList = files.Where(p => p.LastWriteTime < beforeDate).ToList();
                string destFile = "";
                foreach (var file in fileInfoList)
                {
                    try
                    {
                        destFile = $"{destDir}\\{file.Name}";
                        if (File.Exists(destFile))
                        {
                            File.Delete(destFile);
                        }
                        File.Move(file.FullName, destFile);
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Error($"移动文件：{file.FullName}失败,原因：{ex.Message}");
                        LogHelper.Error(ex.StackTrace);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex.Message);
                LogHelper.Error(ex.StackTrace);
            }
        }

        /// <summary>
        /// 移动文件
        /// </summary>
        /// <param name="srcFilePath">要移动的文件</param>
        /// <param name="rename">为移动后的文件更名，如果为空，则不改名，不为空，则在原文件后加“rename”后缀</param>
        public static void MoveFile(string srcFilePath,string rename = "")
        {
            try
            {
                if (!File.Exists(srcFilePath))
                {
                    return;
                }
                // 将已经读取的文件移动到当前目录下的backup
                FileInfo fInfo = new FileInfo(srcFilePath);
                DateTime fileDate = fInfo.LastWriteTime;
                string destDir = Path.GetDirectoryName(srcFilePath);
                //DirectoryInfo dInfo = new DirectoryInfo(destDir);
                //destDir = dInfo.Parent.Name;


                destDir = $"{destDir}\\backup\\{fileDate.ToString("yyyy-MM-dd")}";
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }
                string destFileName = fInfo.Name;
                if (!string.IsNullOrEmpty(rename))
                {
                    destFileName = $"{rename}_{destFileName}";
                }

                string destFile = $"{destDir}\\{destFileName}";
                if (File.Exists(destFile))
                {
                    File.Delete(destFile);
                }
                File.Move(srcFilePath, destFile);

            }
            catch (Exception ex)
            {
                LogHelper.Error($"移动文件：{srcFilePath}失败,原因：{ex.Message}");
                LogHelper.Error(ex.StackTrace);
            }
        }

        /// <summary>
        /// 移动文件指定目录
        /// </summary>
        /// <param name="srcFilePath">要移动的文件</param>
        /// <param name="destDir">目标目录</param>
        public static void MoveFileToDestDir(string srcFilePath,string destDir)
        {
            try
            {
                if (!File.Exists(srcFilePath))
                {
                    return;
                }
                // 将已经读取的文件移动到当前目录下的backup
                //FileInfo fInfo = new FileInfo(srcFilePath);
                string fileName = Path.GetFileName(srcFilePath);
                DateTime fileDate = File.GetCreationTime(srcFilePath);
                destDir = Path.Combine(destDir, fileDate.ToString("yyyy-MM-dd"));
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                string destFile = $"{destDir}\\{fileName}";
              
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }
               
                if (File.Exists(destFile))
                {
                    File.Delete(destFile);
                }
                File.Move(srcFilePath, destFile);

            }
            catch (Exception ex)
            {
                LogHelper.Error($"移动文件：{srcFilePath}失败,原因：{ex.Message}");
                LogHelper.Error(ex.StackTrace);
            }
        }

        /// <summary>
        /// 删除指定目录N天前的文件
        /// </summary>
        /// <param name="destDir"></param>
        /// <param name="outDays"></param>
        public static int RemoveFiles(string destDir, int outDays)
        {
            int count = 0;
            try
            {

                //根据日期确定当前要读取的文件
                if (!Directory.Exists(destDir))
                {
                    throw new CustomException($"{destDir}不存在");
                }

                DirectoryInfo directory = new DirectoryInfo(destDir);
                FileInfo[] files = directory.GetFiles();

                // 判断该目录是否有文件
                foreach (var file in files)
                {
                    if (file.LastWriteTime.AddDays(outDays) < DateTime.Today)
                    {
                        file.Delete();
                        count++;
                    }
                }

            }
            catch (Exception ex)
            {
                LogHelper.Error($"删除文件失败,原因：{ex.Message}");
                LogHelper.Error(ex.StackTrace);
            }
            return count;
        }

        /// <summary>
        /// 获取文件完整路径
        /// </summary>
        /// <param name="destDir">指定目录</param>
        public static void RemoveAllFilesInDir(string destDir, int outDays)
        {
            //绑定到指定的文件夹目录
            DirectoryInfo dir = new DirectoryInfo(destDir);

            //检索表示当前目录的文件和子目录
            FileSystemInfo[] fsinfos = dir.GetFileSystemInfos();

            //遍历检索的文件和子目录
            foreach (FileSystemInfo info in fsinfos)
            {
                try
                {
                    //判断是否为空文件夹　　
                    if (info is DirectoryInfo)
                    {
                        //递归调用
                        RemoveAllFilesInDir(info.FullName, outDays);
                    }
                    else
                    {
                        //将得到的文件全路径放入到集合中
                        if (info.LastWriteTime.AddDays(outDays) < DateTime.Today)
                        {
                            info.Delete();
                        }

                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex.Message);
                    LogHelper.Error(ex.StackTrace);
                }
            }
        }

        public static T CreatParaConfigFromFile<T>(string fileName)
        {
            if (!File.Exists(fileName))
                throw new CustomException("参数文件不存在");
            //FileStream stream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
            string jsonStr = "";
            using (var stream = new StreamReader(fileName,Encoding.Default))
            {
                jsonStr = stream.ReadToEnd();
            }
            if (string.IsNullOrEmpty(jsonStr))
                return default(T);

            var info = JSONHelper.DeserializeJSON<T>(jsonStr);
            return info;
        }

        /// <summary>
        /// 取目录及子目录的所有文件
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static string[] GetAllInDirectory(string dir)
        {
            string[] files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories);

            return files;
        }

       


    }
}
