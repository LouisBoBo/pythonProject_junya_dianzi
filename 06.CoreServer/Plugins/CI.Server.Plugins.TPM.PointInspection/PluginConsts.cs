using CI.Base.Core;
namespace CI.Server.Plugins.TPM.PointInspection;

/// <summary>
/// 定义公共常量结构
/// </summary>
public partial class PluginConsts
{
    public const string PluginCode = "9000";
    public const string PluginName = " CI.Server.Plugins.TPM.PointInspection";
    public const string PluginCNName = "设备点检服务";
    public const string PluginDesc = "设备点检服务";
    public const string ExceptionTag = CommonConstants.ExServerPluginTag + PluginCode;
    public void Language()
    {
    }
}