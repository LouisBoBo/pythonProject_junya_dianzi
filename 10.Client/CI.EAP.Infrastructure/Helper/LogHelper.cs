using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using log4net;

namespace CI.EAP.Infrastructure
{
    public class LogHelper
    {
        public static ILog _logger = null;
        /// <summary>
        /// 默认日志类
        /// </summary>
        static ILog logger
        {
            get
            {
                if (_logger == null)
                {
                    string file = AppDomain.CurrentDomain.BaseDirectory + "log4net.config";
                    log4net.Config.XmlConfigurator.Configure(new FileInfo(file));
                    _logger = LogManager.GetLogger("Drivers");
                }
                return _logger;
            }
        }
        /// <summary>
        /// 记录信息日志
        /// </summary>
        /// <param name="msg"></param>
        public static void Info(string msg)
        {
            logger.Info(msg);
        }
        /// <summary>
        /// 记录调试日志，主要用于SQL或一些方法调用
        /// </summary>
        /// <param name="msg"></param>
        public static void Debug(string msg)
        {
            logger.Debug(msg);
        }
        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="msg"></param>
        public static void Error(string msg)
        {
            logger.Error(msg);
        }
        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="ex"></param>
        public static void Error(Exception ex)
        {
            logger.Error(ex);
        }
        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="msg"></param>
        public static void Error(Exception ex, string msg)
        {
            logger.Error(msg + " " + ex.Message, ex);
        }
    }
}
