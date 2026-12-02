



using CI.Server.Infrastructure.Extensions.WebApiClientServiceDiscovery;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var APIGroups = new List<Tuple<string, string>>
{
     new Tuple<string, string>("AVIDataCollection","Avi数据采集"),
};

builder.WebHost.UseKestrel((ctx, options) =>
{
    options.ListenAnyIP(int.Parse(builder.Configuration["Port"]));
    Console.WriteLine("启动端口:" + builder.Configuration["Port"]);
});

builder.Configuration.ConfigDefault();
// builder.Services.AddDiscoveryTypedClient<IPluginsApi>((options, serviceProvider) => { });
builder.Services.AddDefault("CI.Server.Plugins.EAP.AVI", APIGroups);
//builder.Services.AddDefault("CI.Server.Plugins.UD.ZHLY");
builder.Logging.ConfigNLog();
builder.Services.AddHttpClient();
var app = builder.Build();
app.UseDefault(app.Environment, app.Services, APIGroups);
//app.UseDefault(app.Environment, app.Services);
app.Run();
