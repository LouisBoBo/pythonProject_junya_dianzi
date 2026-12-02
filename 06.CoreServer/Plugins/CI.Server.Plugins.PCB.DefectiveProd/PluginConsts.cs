using CI.Base.Core;
namespace CI.Server.Plugins.PCB.DefectiveProd
{
    /// <summary>
    /// 定义公共常量结构
    /// </summary>
    public partial class PluginConsts
    {
        public const string PluginCode = "9000";
        public const string PluginName = " CI.Server.Plugins.PCB.DefectiveProd";
        public const string PluginCNName = "不合格品管理";
        public const string PluginDesc = "不合格品管理";
        public const string ExceptionTag = CommonConstants.ExServerPluginTag + PluginCode;
        public void Language()
        {
        }
    }
}