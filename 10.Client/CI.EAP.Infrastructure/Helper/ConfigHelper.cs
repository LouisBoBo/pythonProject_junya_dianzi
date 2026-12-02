using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

using System.Configuration;

namespace CI.EAP.Infrastructure
{
    public class ConfigHelper
    {
        public static void UpdateAppConfig(string key,string value)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings[key].Value = value;
            config.Save(ConfigurationSaveMode.Full);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public static ParaConfigInfo GetConfigFromFile()
        {
            string configFile = AppDomain.CurrentDomain.BaseDirectory + "\\config.json";
            // DriverConfigInfo info = FileHelper.CreatParaConfigFromFile<DriverConfigInfo>(configFile);

            ParaConfigInfo info = FileHelper.CreatParaConfigFromFile<ParaConfigInfo>(configFile);
            if (info == null)
            {
                throw new CustomException("参数配置错误！");
            }

            return info;
        }
    }
}
