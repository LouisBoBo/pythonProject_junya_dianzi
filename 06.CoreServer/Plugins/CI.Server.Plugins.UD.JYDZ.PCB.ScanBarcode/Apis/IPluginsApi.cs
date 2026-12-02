using CI.Server.Infrastructure;
using WebApiClient;
using WebApiClient.Attributes;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Apis
{
    public interface IPluginsApi : IHttpApi
    {
        [HttpPost]
        ITask<FunctionResult> GetRuleBarcode([Uri] string url, [JsonContent] object request);
    }
}
