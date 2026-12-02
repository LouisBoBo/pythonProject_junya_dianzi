
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CI.EAP.Infrastructure
{
    public class ParaConfigInfo
    {
        private string serverIp;
        public string ServerIp
        {
            get { return serverIp; }
            set { serverIp = value; }
        }

        private int serverPort;

        public int ServerPort
        {
            get { return serverPort; }
            set { serverPort = value; }
        }


        private string workPath;
        public string WorkPath
        {
            get { return workPath; }
            set { workPath = value; }
        }

        private string logDir;
        public string LogDir
        {
            get { return logDir; }
            set { logDir = value; }
        }

        private string workStation;
        public string WorkStation
        {
            get { return workStation; }
            set { workStation = value; }
        }

        private int interval;

        public int Interval
        {
            get { return interval; }
            set { interval = value; }
        }

        private int heart;

        public int Heart
        {
            get { return heart; }
            set { heart = value; }
        }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime ModifyDate { get; set; }

        /// <summary>
        ///  日志备份天数
        /// </summary>
        public int BackupDays { get; set; }

        public string ServerURL
        {
            get {
                return $"http://{serverIp}:{serverPort}";
            }
        }

        public string DataLogBackupDir
        {
            get { return $"{workPath}\\DriverDataBackup"; }
        }
    }
}
