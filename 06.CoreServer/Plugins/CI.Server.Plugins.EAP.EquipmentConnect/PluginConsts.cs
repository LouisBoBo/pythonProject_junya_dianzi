using CI.Base.Core;
namespace CI.Server.Plugins.EAP.AVI
{
    /// <summary>
    /// 定义公共常量结构
    /// </summary>
    public partial class PluginConsts
    {
        public const string PluginCode = "19003";
        public const string PluginName = " CI.Server.Plugins.EAP.EquipmentConnect";
        public const string PluginCNName = "EAP设备直连插件";
        public const string PluginDesc = "AVI数据采集插件";
        public const string ExceptionTag = CommonConstants.ExServerPluginTag + PluginCode;
        public void Language()
        {
        }
    }
}