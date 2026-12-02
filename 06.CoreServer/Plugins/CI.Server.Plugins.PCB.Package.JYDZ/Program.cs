//using CI.Server.Api.Plugins;
using CI.Server.Infrastructure.Extensions.WebApiClientServiceDiscovery;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger 文档分组
var APIGroups = new List<Tuple<string, string>>
{
    new Tuple<string, string>("SYS","系统配置"),
    new Tuple<string, string>("MD","开发平台"),
    new Tuple<string, string>("CNC","钻孔车间数字化"),
    new Tuple<string, string>("JYDZ","骏亚电子定制"),
    new Tuple<string, string>("Package","生产包装")
};


builder.Configuration.ConfigDefault();
builder.WebHost.UseKestrel((ctx, options) =>
{
    options.ListenAnyIP(int.Parse(builder.Configuration["Port"]));
    Console.WriteLine("启动端口:" + builder.Configuration["Port"]);
});
//builder.Services.AddDiscoveryTypedClient<IPluginsApi>((options, serviceProvider) => { });
//builder.Services.AddDefault("CI.Server.Plugins.Test", APIGroups);
builder.Services.AddDefault("CI.Server.Plugins.PCB.Package.JYDZ");// 传入插件名称、分组名称
builder.Logging.ConfigNLog();
var app = builder.Build();
//app.UseDefault(app.Environment, app.Services, APIGroups);
app.UseDefault(app.Environment, app.Services);
app.Run();
