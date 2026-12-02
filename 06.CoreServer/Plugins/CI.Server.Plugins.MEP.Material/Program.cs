using CI.Server.Api.Plugins;
using CI.Server.Infrastructure.Extensions.WebApiClientServiceDiscovery;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var APIGroups = new List<Tuple<string, string>>
{
    new Tuple<string, string>("SYS","系统配置"),
    new Tuple<string, string>("MD","开发平台"),
    new Tuple<string, string>("MEP_MATERIAL","物料信息")
};

builder.Configuration.ConfigDefault();
builder.WebHost.UseKestrel((ctx, options) =>
{
    options.ListenAnyIP(int.Parse(builder.Configuration["Port"]));
    Console.WriteLine("启动端口:" + builder.Configuration["Port"]);
});

builder.Services.AddDiscoveryTypedClient<IPluginsApi>((options, serviceProvider) => { });
builder.Services.AddDefault("CI.Server.Plugins.MEP.Material", APIGroups);
builder.Logging.ConfigNLog();
var app = builder.Build();
app.UseDefault(app.Environment, app.Services, APIGroups);
app.Run();
