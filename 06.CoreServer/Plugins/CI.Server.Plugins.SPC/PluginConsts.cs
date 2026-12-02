using CI.Base.Core;
namespace CI.Server.Plugins.SPC;

/// <summary>
/// 定义公共常量结构
/// </summary>
public partial class PluginConsts
{
    public const string PluginCode = "9000";
    public const string PluginName = " SPC";
    public const string PluginCNName = "统计过程控制服务";
    public const string PluginDesc = "统计过程控制服务";
    public const string ExceptionTag = CommonConstants.ExServerPluginTag + PluginCode;
    public void Language()
    {
    }
}