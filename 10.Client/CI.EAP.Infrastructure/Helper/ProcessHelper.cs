using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;


namespace CI.EAP.Infrastructure
{
    public class ProcessHelper
    {
        public static bool IsRunningProcess(string processName)
        {
            Process[] arrPro = GetProcess();
            foreach (Process p in arrPro)
            {
                if (p.ProcessName == processName) return true;
            }
            return false;
        }

        public static bool ProcessIsRuning(string processName)
        {
            Process[] processes = Process.GetProcessesByName(processName);

            foreach (Process p in processes)
            {
                if (p.ProcessName == processName) return true;
            }
            return false;
        }

        public static void CloseProcess(string processName)
        {
            Process process = Process.GetProcessesByName(processName).FirstOrDefault();

            if (process == null)
                return;
            process.CloseMainWindow();
            //if (!result) process.Kill();
            if (Process.GetProcessesByName(processName).Length != 0)
                process.Kill();
            //return result;
        }

        public static void StartProcess(string fileName)
        {
            Process process = new Process();
            process.StartInfo = new ProcessStartInfo(fileName);
            process.Start();

        }

        public static Process[] GetProcess(string ip = "")
        {
            if (string.IsNullOrEmpty(ip))
                return Process.GetProcesses();
            return Process.GetProcesses(ip);
        }

        public static bool AppIsExists(string appFileName)
        {
            if (System.IO.File.Exists(appFileName))
            {
                return true;
            }

            return false;
        }

        public static void OpenResourceManager(string path)
        {
            Process process = new Process();
            process.StartInfo.UseShellExecute = true;
            process.StartInfo.FileName = path;
            process.Start();
            process.Dispose();
            process.Close();
            process = null;
        }

        public static bool ConnectShareDirectory(string path, string userName, string passWord)
        {
            bool Flag = false;
            Process proc = new Process();
            try
            {
                proc.StartInfo.FileName = "cmd.exe";
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.RedirectStandardInput = true;
                proc.StartInfo.RedirectStandardOutput = true;
                proc.StartInfo.RedirectStandardError = true;
                proc.StartInfo.CreateNoWindow = true;
                proc.Start();
                string dosLine = @"net use " + path + " /User:" + userName + " " + passWord + " /PERSISTENT:YES";
                proc.StandardInput.WriteLine(dosLine);
                proc.StandardInput.WriteLine("exit");
                while (!proc.HasExited)
                {
                    proc.WaitForExit(1000);
                }
                string errormsg = proc.StandardError.ReadToEnd();
                proc.StandardError.Close();
                if (string.IsNullOrEmpty(errormsg))
                {
                    Flag = true;
                }
                else
                {
                    if (errormsg.IndexOf("不允许一个用户使用一个以上用户名与服务器或共享资源的多重连接") >= 0)
                    {
                        Flag = true;
                    }
                    else
                    {
                        throw new ShareDirException(errormsg);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ShareDirException(ex.Message);
            }
            finally
            {
                proc.Close();
                proc.Dispose();
            }
            return Flag;
        }
    }
}
