using CI.Server.Infrastructure.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using System.Text;

namespace CI.Server.Plugins.Common.Utils
{
    public class HttpHelper
    {
        public async Task<T> Post<T>(string url,object param) 
        {
            using (HttpClient hc = new HttpClient())
            {
                var content = new StringContent(JsonConvert.SerializeObject(param), Encoding.UTF8, "application/json");
                var response = await hc.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                var rstcontent = await response.Content.ReadAsStringAsync();
                var rst = JsonConvert.DeserializeObject<WebApiResponse<T>>(rstcontent);
                return rst.Data;
            }
        }
        public async Task<T> Get<T>(string url) 
        {
            using (HttpClient hc = new HttpClient())
            {
                var response = await hc.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var rstcontent = await response.Content.ReadAsStringAsync();
                var rst = JsonConvert.DeserializeObject<WebApiResponse<T>>(rstcontent);
                return rst.Data;
            }
        }
    }
}
