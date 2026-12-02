using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Data;
using System.Text.RegularExpressions;

using System.IO;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip;

using System.Diagnostics;

namespace CI.EAP.Infrastructure
{
    public class ZipHelper
    {
        #region 压缩文件
        /// <summary>
        /// 递归压缩文件夹，可指定不要压缩的文件夹
        /// </summary>
        /// <param name="FolderToZip"></param>
        /// <param name="s"></param>
        /// <param name="ParentFolderName"></param>
        /// <param name="notZipDir">不要压缩的文件夹</param>
        /// <returns></returns>
        public static bool ZipFileDictoryInStream(string FolderToZip, ZipOutputStream s, string ParentFolderName,string notZipDir)
        {
            bool res = true;
            string[] folders, filenames;
            ZipEntry entry = null;
            FileStream fs = null;
            // Crc32 crc = new Crc32();
            int bufferSize = 1024 * 4;
            byte[] buffer = new byte[bufferSize];
            int readCount = 0;
            try
            {

                //创建当前文件夹
                entry = new ZipEntry(Path.Combine(ParentFolderName, Path.GetFileName(FolderToZip) + "/")); //加上 “/” 才会当成是文件夹创建
                s.PutNextEntry(entry);
                s.Flush();


                //先压缩文件，再递归压缩文件夹 
                filenames = Directory.GetFiles(FolderToZip);
                foreach (string file in filenames)
                {
                    entry = new ZipEntry(Path.Combine(ParentFolderName, Path.GetFileName(FolderToZip) + "/" + Path.GetFileName(file)));
                    s.PutNextEntry(entry);

                    fs = new FileStream(file, FileMode.Open, FileAccess.Read);
                    //br = new BinaryReader(fs);
                    readCount = fs.Read(buffer, 0, bufferSize);
                    while (readCount > 0)
                    {
                        s.Write(buffer, 0, readCount);
                        readCount = fs.Read(buffer, 0, bufferSize);
                    }
                    fs.Close();

                    #region 原代码
                    //打开压缩文件
                    //fs = File.OpenRead(file);
                    //byte[] buffer = new byte[fs.Length];
                    //fs.Read(buffer, 0, buffer.Length);
                    //entry = new ZipEntry(Path.Combine(ParentFolderName, Path.GetFileName(FolderToZip) + "/" + Path.GetFileName(file)));

                    //entry.DateTime = DateTime.Now;
                    //entry.Size = fs.Length;
                    //fs.Close();

                    //crc.Reset();
                    //crc.Update(buffer);

                    //entry.Crc = crc.Value;

                    //s.PutNextEntry(entry);

                    //s.Write(buffer, 0, buffer.Length);
                    #endregion
                }
            }
            catch(Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                    fs = null;
                }
                if (entry != null)
                {
                    entry = null;
                }
                GC.Collect();
                GC.Collect(1);
            }


            folders = Directory.GetDirectories(FolderToZip);
            foreach (string folder in folders)
            {
                if (!string.IsNullOrEmpty(notZipDir))
                {
                    if (notZipDir == folder.ToLower())
                    {
                        continue;
                    }
                }
                if (!ZipFileDictoryInStream(folder, s, Path.Combine(ParentFolderName, Path.GetFileName(FolderToZip)),notZipDir))
                {
                    return false;
                }
            }

            return res;
        }

        /// <summary>
        /// 压缩目录(可指定不要压缩的文件夹)
        /// </summary>
        /// <param name="FolderToZip">待压缩的文件夹，全路径格式</param>
        /// <param name="ZipedFile">压缩后的文件名，全路径格式</param>
        /// <param name="notZipDir">不要压缩的子目录名，全路径格式</param>
        /// <param name="Password"></param>ZipedFile
        /// <returns></returns>
        public static bool ZipFileDictory(string FolderToZip, string ZipedFile,string notZipDir, String Password)
        {
            bool res;

            if (!string.IsNullOrEmpty(notZipDir))
            {
                notZipDir = notZipDir.ToLower();
            }

            if (!Directory.Exists(FolderToZip))
            {
                return false;
            }

            string destDir = Path.GetDirectoryName(ZipedFile);
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            ZipOutputStream s = new ZipOutputStream(File.Create(ZipedFile));
            s.SetLevel(6);
            s.Password = Password;

            res = ZipFileDictoryInStream(FolderToZip, s, "", notZipDir);

            s.Finish();
            s.Close();

            return res;
        }

        /// <summary>
        /// 批量压缩文件
        /// </summary>
        /// <param name="files">要进行压缩的文件名</param>
        /// <param name="ZipedFile">压缩后生成的压缩文件名</param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public static bool ZipFile(List<string> files, string ZipedFile, String Password)
        {
            //如果文件没有找到，则报错
            if (files ==  null || files.Count==0)
            {
                throw new InvalidOperationException("请指定要压缩的文件!");
            }
            FileStream fs = null;
            FileStream ZipFile = null;
            ZipOutputStream ZipStream = null;
            ZipEntry ZipEntry = null;
            BinaryReader br = null;
            bool res = true;

            int bufferSize = 1024 * 4;
            byte[] buffer = new byte[bufferSize];

            try
            {

                ZipFile = File.Create(ZipedFile);
                ZipStream = new ZipOutputStream(ZipFile);
                ZipStream.Password = Password;
               
                ZipStream.SetLevel(6);

                foreach (var file in files)
                {
                    ZipEntry = new ZipEntry(Path.GetFileName(file));
                    ZipStream.PutNextEntry(ZipEntry);

                    fs = new FileStream(file, FileMode.Open, FileAccess.Read,FileShare.ReadWrite);
                    //br = new BinaryReader(fs);
                    int readCount = fs.Read(buffer, 0, bufferSize);
                    while (readCount>0)
                    {
                       
                        ZipStream.Write(buffer, 0, readCount);
                        readCount = fs.Read(buffer, 0, bufferSize);
                    }
                    fs.Close();
                }
            }
            catch (Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            finally
            {
                if (ZipEntry != null)
                {
                    ZipEntry = null;
                }
                if (ZipStream != null)
                {
                    ZipStream.Finish();
                    ZipStream.Close();
                }
                if (ZipFile != null)
                {
                    ZipFile.Close();
                    ZipFile = null;
                }
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                }

                if (br != null)
                {
                    br.Close();
                    br.Dispose();
                }
                GC.Collect();
                GC.Collect(1);
            }

            return res;
        }

        /// <summary>
        /// 压缩文件
        /// </summary>
        /// <param name="FileToZip">要进行压缩的文件名</param>
        /// <param name="ZipedFile">压缩后生成的压缩文件名</param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public static bool ZipFile(string FileToZip, string ZipedFile, String Password)
        {
            //如果文件没有找到，则报错
            if (!File.Exists(FileToZip))
            {
                throw new System.IO.FileNotFoundException("指定要压缩的文件: " + FileToZip + " 不存在!");
            }
            FileStream fs = null;
            FileStream ZipFile = null;
            ZipOutputStream ZipStream = null;
            ZipEntry ZipEntry = null;
            BinaryReader br = null;
            int bufferSize = 1024 *4;
            byte[] buffer = new byte[bufferSize];
            bool res = true;
            try
            {

                ZipFile = File.Create(ZipedFile);
                ZipStream = new ZipOutputStream(ZipFile);
                ZipStream.Password = Password;
                ZipEntry = new ZipEntry(Path.GetFileName(FileToZip));
                ZipStream.PutNextEntry(ZipEntry);
                ZipStream.SetLevel(6);

              
                fs = new FileStream(FileToZip, FileMode.Open, FileAccess.Read);
                br = new BinaryReader(fs);
                
                int readCount = br.Read(buffer, 0, bufferSize);
                while (readCount>0)
                {
                    ZipStream.Write(buffer, 0, readCount);
                    readCount = br.Read(buffer, 0, bufferSize);
                }
            }
            catch (Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            finally
            {
                if (ZipEntry != null)
                {
                    ZipEntry = null;
                }
                if (ZipStream != null)
                {
                    ZipStream.Finish();
                    ZipStream.Close();
                }
                if (ZipFile != null)
                {
                    ZipFile.Close();
                    ZipFile = null;
                }
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                }

                if (br != null)
                {
                    br.Close();
                    br.Dispose();
                }
                GC.Collect();
                GC.Collect(1);
            }

            return res;
        }


        /// <summary>
        /// 压缩文件
        /// </summary>
        /// <param name="FileToZip">要进行压缩的文件名</param>
        /// <param name="ZipedFile">压缩后生成的压缩文件名</param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public static bool ZipFilebak(string FileToZip, string ZipedFile, String Password)
        {
            //如果文件没有找到，则报错
            if (!File.Exists(FileToZip))
            {
                throw new CustomException("指定要压缩的文件: " + FileToZip + " 不存在!");
            }
            //FileStream fs = null;
            FileStream ZipFile = null;
            ZipOutputStream ZipStream = null;
            ZipEntry ZipEntry = null;

            bool res = true;
            try
            {
                ZipFile = File.OpenRead(FileToZip);
                byte[] buffer = new byte[ZipFile.Length];
                ZipFile.Read(buffer, 0, buffer.Length);
                ZipFile.Close();

                ZipFile = File.Create(ZipedFile);
                ZipStream = new ZipOutputStream(ZipFile);
                ZipStream.Password = Password;
                ZipEntry = new ZipEntry(Path.GetFileName(FileToZip));
                ZipStream.PutNextEntry(ZipEntry);
                ZipStream.SetLevel(6);

                ZipStream.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            finally
            {
                if (ZipEntry != null)
                {
                    ZipEntry = null;
                }
                if (ZipStream != null)
                {
                    ZipStream.Finish();
                    ZipStream.Close();
                }
                if (ZipFile != null)
                {
                    ZipFile.Close();
                    ZipFile = null;
                }
                GC.Collect();
                GC.Collect(1);
            }

            return res;
        }

        /// <summary>
        /// 压缩文件 和 文件夹
        /// </summary>
        /// <param name="FileToZip">待压缩的文件或文件夹，全路径格式</param>
        /// <param name="ZipedFile">压缩后生成的压缩文件名，全路径格式</param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public static bool Zip(String FileToZip, String ZipedFile, String Password)
        {
            if (Directory.Exists(FileToZip))
            {
                return ZipFileDictory(FileToZip, ZipedFile, "", Password);
            }
            else if (File.Exists(FileToZip))
            {
                return ZipFile(FileToZip, ZipedFile, Password);
            }
            else
            {
                return false;
            }
        }

        public static bool Zip(String FileToZip, String ZipedFile)
        {
            return Zip(FileToZip, ZipedFile, "");
        }

        #endregion

        #region 解压文件
        /// <summary>
        /// 解压功能(解压压缩文件到指定目录)
        /// </summary>
        /// <param name="FileToUpZip">待解压的文件</param>
        /// <param name="ZipedFolder">指定解压目标目录</param>
        /// <param name="isUnzipRootDir">true：正常解压 false:被解压的文件，保存在一个根目录下，解压时，不创建该根目录，所有文件保存到上一级目录</param>
        /// <param name="Password"></param>
        public static void UnZip(string FileToUpZip, string ZipedFolder, bool isUnzipRootDir, string Password)
        {
            if (!File.Exists(FileToUpZip))
            {
                return;
            }

            if (!Directory.Exists(ZipedFolder))
            {
                Directory.CreateDirectory(ZipedFolder);
            }

            ZipInputStream s = null;
            ZipEntry theEntry = null;

            string fileName;
            FileStream streamWriter = null;
            string destDir = "";
            try
            {
                s = new ZipInputStream(File.OpenRead(FileToUpZip));
                s.Password = Password;
                int pot = 0;
                int count = 0;
                string tmpEntryName = "";
                while ((theEntry = s.GetNextEntry()) != null)
                {
                    if (theEntry.Name != String.Empty)
                    {
                        tmpEntryName = theEntry.Name;
                        if (!isUnzipRootDir)
                        {
                            count = Regex.Matches(tmpEntryName, "/").Count;
                            if (count > 0)
                            {
                                // 文件上移一层目录
                                pot = tmpEntryName.IndexOf("/");
                                tmpEntryName = tmpEntryName.Substring(pot + 1);
                                if (string.IsNullOrEmpty(tmpEntryName))
                                {
                                    continue;
                                }
                            }
                        }
                        fileName = Path.Combine(ZipedFolder, tmpEntryName);
                        fileName = fileName.Replace("/", "\\");//change by Mr.HopeGi
                        /**/
                        ///判断文件路径是否是文件夹
                        if (fileName.EndsWith("/") || fileName.EndsWith("\\"))
                        {
                            Directory.CreateDirectory(fileName);
                            continue;
                        }
                        destDir = Path.GetDirectoryName(fileName);
                        if (!Directory.Exists(destDir))
                        {
                            Directory.CreateDirectory(destDir);
                        }
                        // streamWriter = File.Create(fileName);
                        streamWriter = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
                        int size = 2048;
                        byte[] data = new byte[2048];
                        while (true)
                        {
                            size = s.Read(data, 0, data.Length);
                            if (size > 0)
                            {
                                streamWriter.Write(data, 0, size);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new CustomException(ex.Message);
            }
            finally
            {
                if (streamWriter != null)
                {
                    streamWriter.Close();
                    streamWriter = null;
                }
                if (theEntry != null)
                {
                    theEntry = null;
                }
                if (s != null)
                {
                    s.Close();
                    s = null;
                }
                GC.Collect();
                GC.Collect(1);
            }
        }

        public static void UnZip(string FileToUpZip, string ZipedFolder)
        {
            UnZip(FileToUpZip, ZipedFolder, true, "");
        }

        /// <summary>
        /// 解压RAR和ZIP文件(需存在Winrar.exe(只要自己电脑上可以解压或压缩文件就存在Winrar.exe))
        /// </summary>
        /// <param name="UnPath">解压后文件保存目录</param>
        /// <param name="rarPathName">待解压文件存放绝对路径（包括文件名称）</param>
        /// <param name="IsCover">所解压的文件是否会覆盖已存在的文件(如果不覆盖,所解压出的文件和已存在的相同名称文件不会共同存在,只保留原已存在文件)</param>
        /// <param name="PassWord">解压密码(如果不需要密码则为空)</param>
        /// <returns>true(解压成功);false(解压失败)</returns>
        public static bool UnRarOrZip(string UnPath, string rarPathName, bool IsCover, string PassWord)
        {
            if (!Directory.Exists(UnPath))
                Directory.CreateDirectory(UnPath);
            Process Process1 = new Process();
            Process1.StartInfo.FileName = "Winrar.exe";
            Process1.StartInfo.CreateNoWindow = true;
            string cmd = "";
            if (!string.IsNullOrEmpty(PassWord) && IsCover)
                //解压加密文件且覆盖已存在文件( -p密码 )
                cmd = string.Format(" x -p{0} -o+ {1} {2} -y", PassWord, rarPathName, UnPath);
            else if (!string.IsNullOrEmpty(PassWord) && !IsCover)
                //解压加密文件且不覆盖已存在文件( -p密码 )
                cmd = string.Format(" x -p{0} -o- {1} {2} -y", PassWord, rarPathName, UnPath);
            else if (IsCover)
                //覆盖命令( x -o+ 代表覆盖已存在的文件)
                cmd = string.Format(" x -o+ {0} {1} -y", rarPathName, UnPath);
            else
                //不覆盖命令( x -o- 代表不覆盖已存在的文件)
                cmd = string.Format(" x -o- {0} {1} -y", rarPathName, UnPath);
            //命令
            Process1.StartInfo.Arguments = cmd;
            Process1.Start();
            Process1.WaitForExit();//无限期等待进程 winrar.exe 退出
            //Process1.ExitCode==0指正常执行，Process1.ExitCode==1则指不正常执行
            if (Process1.ExitCode == 0)
            {
                Process1.Close();
                return true;
            }
            else
            {
                Process1.Close();
                return false;
            }

        }

        /// <summary>
        /// 压缩文件成RAR或ZIP文件(需存在Winrar.exe(只要自己电脑上可以解压或压缩文件就存在Winrar.exe))
        /// </summary>
        /// <param name="filesPath">将要压缩的文件夹或文件的绝对路径</param>
        /// <param name="rarPathName">压缩后的压缩文件保存绝对路径（包括文件名称）</param>
        /// <param name="IsCover">所压缩文件是否会覆盖已有的压缩文件(如果不覆盖,所压缩文件和已存在的相同名称的压缩文件不会共同存在,只保留原已存在压缩文件)</param>
        /// <param name="PassWord">压缩密码(如果不需要密码则为空)</param>
        /// <returns>true(压缩成功);false(压缩失败)</returns>
        public static bool CondenseRarOrZip(string filesPath, string rarPathName, bool IsCover, string PassWord)
        {
            string rarPath = Path.GetDirectoryName(rarPathName);
            if (!Directory.Exists(rarPath))
                Directory.CreateDirectory(rarPath);
            Process Process1 = new Process();
            Process1.StartInfo.FileName = "Winrar.exe";
            Process1.StartInfo.CreateNoWindow = true;
            string cmd = "";
            if (!string.IsNullOrEmpty(PassWord) && IsCover)
                //压缩加密文件且覆盖已存在压缩文件( -p密码 -o+覆盖 )
                cmd = string.Format(" a -ep1 -p{0} -o+ {1} {2} -r", PassWord, rarPathName, filesPath);
            else if (!string.IsNullOrEmpty(PassWord) && !IsCover)
                //压缩加密文件且不覆盖已存在压缩文件( -p密码 -o-不覆盖 )
                cmd = string.Format(" a -ep1 -p{0} -o- {1} {2} -r", PassWord, rarPathName, filesPath);
            else if (string.IsNullOrEmpty(PassWord) && IsCover)
                //压缩且覆盖已存在压缩文件( -o+覆盖 )
                cmd = string.Format(" a -ep1 -o+ {0} {1} -r", rarPathName, filesPath);
            else
                //压缩且不覆盖已存在压缩文件( -o-不覆盖 )
                cmd = string.Format(" a -ep1 -o- {0} {1} -r", rarPathName, filesPath);
            //命令
            Process1.StartInfo.Arguments = cmd;
            Process1.Start();
            Process1.WaitForExit();//无限期等待进程 winrar.exe 退出
            //Process1.ExitCode==0指正常执行，Process1.ExitCode==1则指不正常执行
            if (Process1.ExitCode == 0)
            {
                Process1.Close();
                return true;
            }
            else
            {
                Process1.Close();
                return false;
            }

        }

        #endregion
    }
}

