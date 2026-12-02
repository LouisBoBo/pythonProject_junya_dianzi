using CI.Server.Plugins.EAP.CodeReader;
using CI.Server.Infrastructure.Extensions.WebApiClientServiceDiscovery;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var APIGroups = new List<Tuple<string, string>>
{
    new Tuple<string, string>("CodeReader","∂¡¬ÎAPI"),
};
builder.Configuration.ConfigDefault();
// builder.Services.AddDiscoveryTypedClient<IPluginsApi>((options, serviceProvider) => { });
builder.Services.AddDefault("CI.Server.Plugins.EAP.CodeReader", APIGroups);
//builder.Services.AddDefault("CI.Server.Plugins.EAP.CodeReader");
builder.Logging.ConfigNLog();
var app = builder.Build();
app.UseDefault(app.Environment, app.Services, APIGroups);
//app.UseDefault(app.Environment, app.Services);
app.Run();
