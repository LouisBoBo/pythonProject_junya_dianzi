using CI.Server.Infrastructure.Extensions.WebApiClientServiceDiscovery;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var APIGroups = new List<Tuple<string, string>>
{
     new Tuple<string, string>("EAP","设备联机"),
};

builder.WebHost.UseKestrel((ctx, options) =>
{
    options.ListenAnyIP(int.Parse(builder.Configuration["Port"]));
    Console.WriteLine("启动端口:" + builder.Configuration["Port"]);
});

builder.Configuration.ConfigDefault();
builder.Services.AddDefault("CI.Server.Plugins.EAP", APIGroups);
builder.Logging.ConfigNLog();
builder.Services.AddHttpClient();
var app = builder.Build();
app.UseDefault(app.Environment, app.Services, APIGroups);
app.Run();
