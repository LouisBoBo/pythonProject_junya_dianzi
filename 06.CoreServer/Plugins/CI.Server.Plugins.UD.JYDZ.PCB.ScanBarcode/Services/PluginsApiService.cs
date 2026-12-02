using CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Apis;
using Newtonsoft.Json.Linq;
using SqlSugar;
using SqlSugar.Extensions;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Services
{
    public class PluginsApiService
    {
        IPluginsApi _pluginsApi;

        public PluginsApiService(IPluginsApi pluginsApi)
        {
            _pluginsApi = pluginsApi;
        }

        /// <summary>
        /// 根据编码规则生成条码
        /// </summary>
        /// <param name="host">主机地址</param>
        /// <param name="data">请求参数</param>
        public async Task<List<string>> GetScanBarcodeByRule(string host, object data)
        {
            var barcode = new List<string>();

            var result = await _pluginsApi.GetRuleBarcode($"{host}/api/bd/RuleGenerator/BuildCode", data);
            if (result?.Success == true && result.Data != null)
            {
                JObject obj = JObject.FromObject(result.Data);
                if (obj.ContainsKey("Success") && obj["Success"].ObjToBool() && obj.ContainsKey("Datas"))
                {
                    barcode = obj["Datas"]?.ToObject<List<string>>();
                }
            }

            return barcode;
        }
    }
}
