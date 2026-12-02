using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Dto;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog.Extensions.Logging;
using Polly;
using Polly.Retry;
using System.Net;
using System.Net.Http.Json;

namespace CI.Server.Plugins.Common
{
    /// <summary>
    /// 编码规则生成帮助类
    /// </summary>
    public class CodeBuildHelper
    {
        static readonly ILogger _logger;
        static readonly IConfiguration _configuration;
        static readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;

        static CodeBuildHelper()
        {
            //日志记录器
            _logger = LoggerFactory.Create(builder => builder.AddNLog("Configs/NLog.config"))
                .CreateLogger<CodeBuildHelper>();
            // 获取中间件服务配置(这里主要是为了获取服务的IP和端口号)
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("Config/service.info.json", true, true)
                .Build();
            // 定义重试策略，重试3次，每次延迟2秒
            _retryPolicy = Policy
                .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2));
        }

        /// <summary>
        /// 编码生成器
        /// </summary>
        /// <param name="postData">编码生成参数</param>
        public static Task<List<string>> BuildCodeAsync(CodeBuildModel postData)
        {
            return GetCodeFromApiAsync(postData, "BuildCode");
        }

        /// <summary>
        /// 根据规则ID获取编码
        /// </summary>
        /// <param name="postData">编码生成参数</param>
        public static Task<List<string>> GetCodeByRuleIdAsync(CodeBuildModel postData)
        {
            return GetCodeFromApiAsync(postData, "GetCodeByRuleID");
        }

        /// <summary>
        /// 调用API获取编码
        /// </summary>
        /// <param name="postData">编码生成参数</param>
        /// <param name="apiEndpoint">API节点</param>
        /// <returns></returns>
        private static async Task<List<string>> GetCodeFromApiAsync(CodeBuildModel postData, string apiEndpoint)
        {
            var list = new List<string>();

            try
            {
                using (var client = new HttpClient())
                {
                    var url = $"{_configuration["Host"]}:{_configuration["Port"]}/api/bd/RuleGenerator/{apiEndpoint}";

                    HttpResponseMessage response = await _retryPolicy.ExecuteAsync(() => client.PostAsJsonAsync(url, postData));

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        throw new Exception($"[{apiEndpoint}]请求失败,状态码: {response.StatusCode}");
                    }

                    var data = await response.Content.ReadFromJsonAsync<WebApiResponse<FunctionResult>>();

                    if (data != null && data.success && data.Data != null && data.Data.Success)
                    {
                        var datas = data.Data.Datas?.ToString() ?? "";
                        var token = JToken.Parse(datas);
                        if (token.Type == JTokenType.Array)
                        {
                            list = token.ToObject<List<string>>();
                        }
                        else
                        {
                            list.Add(token.ToObject<string>());
                        }
                        _logger.LogInformation($"[{apiEndpoint}]请求成功,返回数据: {JsonConvert.SerializeObject(list)}");
                    }
                    else
                    {
                        _logger.LogWarning($"[{apiEndpoint}]请求没有返回数据");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[{apiEndpoint}]生成规则编码失败: {ex.Message}");
                throw;
            }

            return list;
        }
    }
}
