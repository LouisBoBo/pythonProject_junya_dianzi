using CI.Base.Core;
namespace CI.Server.Plugins.PCB.CNC;

/// <summary>
/// 定义公共常量结构
/// </summary>
public partial class PluginConsts
{
    public const string PluginCode = "9000";
    public const string PluginName = " CNC";
    public const string PluginCNName = "钻孔车间服务";
    public const string PluginDesc = "钻孔车间服务";
    public const string ExceptionTag = CommonConstants.ExServerPluginTag + PluginCode;
    public void Language()
    {
    }
}