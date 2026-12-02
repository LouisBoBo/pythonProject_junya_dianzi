using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Dto;
using Newtonsoft.Json;
using SqlSugar;

namespace CI.Server.Plugins.Common
{
    /// <summary>
    /// 数据同步类
    /// </summary>
    public class DataSyncHelper
    {
        /// <summary>
        /// 推送数据
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="db">数据库实例</param>
        /// <param name="path">接口路径</param>
        /// <param name="ApiDataCall">http请求回调</param>
        /// <returns>返回数据推送结果</returns>
        public static async Task<FunctionResult> PushData(object data, ISqlSugarClient db, string path, Func<string, string, Task<WebApiResponse<FunctionResult>>> ApiDataCall)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var dict = await db
                   .Queryable<TBL_SYS_PARAM>()
                   .InnerJoin<TBL_SYS_PARAM_TYPE>((a, b) => a.CPARAM_TYPE == b.CID)
                   .Where((a, b) => b.CPARAM_TYPE_NO == "SYS_SYNC_PARAM")
                   .ToDictionaryAsync(t1 => t1.CPARAM_CODE, t2 => t2.CPARAM_VALUE);

                if (dict == null || !dict.Any())
                {
                    throw new Exception("请配置系统参数");
                }

                var _ApiUrl = "";
                var _IsEnabled = true;

                if (dict.ContainsKey("ApiUrl") && !string.IsNullOrWhiteSpace(dict["ApiUrl"]?.ToString()))
                {
                    _ApiUrl = dict["ApiUrl"]?.ToString();
                }
                if (string.IsNullOrWhiteSpace(_ApiUrl))
                {
                    throw new Exception("请配置系统参数的接口地址");
                }
                if (dict.ContainsKey("IsEnabled"))
                {
                    _IsEnabled = dict["IsEnabled"]?.ToString() == "1";
                }
                if (_IsEnabled)
                {
                    var response = await ApiDataCall(_ApiUrl + path, JsonConvert.SerializeObject(data));

                    if (response == null) throw new Exception("请求失败");
                    if (!response.success) throw new Exception($"请求失败:{response.message}");

                    fr = response.Data;
                    fr.Content = "同步成功";
                }
                else
                {
                    fr.Success = false;
                    fr.Content = "同步失败，数据同步已禁用，请开启后再试！";
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }
    }
}
