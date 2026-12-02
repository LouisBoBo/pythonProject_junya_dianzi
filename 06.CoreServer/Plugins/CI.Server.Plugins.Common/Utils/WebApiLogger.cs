using Newtonsoft.Json;
using System.Text;

namespace CI.Server.Plugins.Common.Utils
{
    /// <summary>
    /// WebApi 调用日志：当前项目磁盘根目录\WebApiLog\yyyy-MM-dd\Controller名\HH.txt
    /// 每行格式：时间：接口名称传入数据
    /// </summary>
    public static class WebApiLogger
    {
        /// <summary>
        /// 当前程序所在磁盘根目录 + WebApiLog，如 E:\WebApiLog
        /// </summary>
        private static readonly string RootPath = Path.Combine(
            Path.GetPathRoot(AppContext.BaseDirectory) ?? Path.DirectorySeparatorChar.ToString(),
            "WebApiLog");
        private static readonly object FileLock = new object();

        /// <summary>
        /// 写入接口调用日志
        /// </summary>
        /// <param name="controllerName">控制器名称，如 ERPController</param>
        /// <param name="actionName">接口名称</param>
        /// <param name="inputData">传入参数</param>
        public static void Write(string controllerName, string actionName, object? inputData)
        {
            try
            {
                var now = DateTime.Now;
                // 根目录\日期文件夹\控制器文件夹
                var dir = Path.Combine(RootPath, now.ToString("yyyy-MM-dd"), controllerName);
                Directory.CreateDirectory(dir);

                // 每小时一个记事本文件，如 13.txt
                var filePath = Path.Combine(dir, now.ToString("HH") + ".txt");
                var paramText = FormatInput(inputData);
                var line = $"{now:yyyy-MM-dd HH:mm:ss.fff}：{actionName}{paramText}{Environment.NewLine}";

                lock (FileLock)
                {
                    File.AppendAllText(filePath, line, Encoding.UTF8);
                }
            }
            catch
            {
            }
        }

        private static string FormatInput(object? inputData)
        {
            if (inputData == null)
            {
                return string.Empty;
            }

            if (inputData is string text)
            {
                return text;
            }

            return JsonConvert.SerializeObject(inputData);
        }
    }
}
