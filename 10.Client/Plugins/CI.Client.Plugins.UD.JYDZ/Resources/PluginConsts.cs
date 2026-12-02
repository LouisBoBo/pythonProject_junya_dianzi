using System;
using CI.Common;
using System.Collections.Generic;
using CI.Client.Common.Resources;
namespace CI.Common
{
    /// <summary>
    /// 定义公共常量结构
    /// </summary>
    public partial  class PluginConsts
    {
        public const string PluginName = "CI.Client.Plugins.SFC.DataCollection";
        public const string PluginCNName = "流程扫描";
        public const string CN_CUR_ENTERPRISECODE_VERIFY = "CN_CUR_ENTERPRISECODE_VERIFY";

        public static Dictionary<string, string> LocalLanguages = new Dictionary<string, string>();
        public void  Language()
        {
            LocalLanguages.Add(CN_CUR_ENTERPRISECODE_VERIFY, "企业简称不能为空");
            CNGlobalConsts.Languages.Add(PluginName, LocalLanguages);
        }
    }
}