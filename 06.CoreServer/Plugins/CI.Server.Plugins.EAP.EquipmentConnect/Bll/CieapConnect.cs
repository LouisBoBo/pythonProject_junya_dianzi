using Newtonsoft.Json;

namespace CI.Server.Plugins.EAP.EquipmentConnect.Bll
{
    public class CieapConnect
    {

        public static async Task<string> Plc(ModelEapData model)
        {
            var bb = "";
			using (var httpClient = new HttpClient())
			{
				var str = JsonConvert.SerializeObject(model);
				HttpContent content = new StringContent(str);
				content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
				httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic",
					Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("admin:123456")));
				var aa = await httpClient.PostAsync(@"http://192.168.64.87:522/Edge/WriteData", content);
				bb = await aa.Content.ReadAsStringAsync();
			}
			return bb;
        }
        public class ModelEapData
        {
            public string data { get; set; }
            public string value { get; set; }
        }

    }
}
