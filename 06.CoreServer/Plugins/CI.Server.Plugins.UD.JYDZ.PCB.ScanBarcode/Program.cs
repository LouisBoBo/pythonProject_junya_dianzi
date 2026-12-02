var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var APIGroups = new List<Tuple<string, string>>
{
    new Tuple<string, string>("JYDZ","骏亚条码打印接口服务"),
};

builder.Configuration.ConfigDefault();
builder.WebHost.UseKestrel((ctx, options) =>
{
    options.ListenAnyIP(int.Parse(builder.Configuration["Port"]));
    Console.WriteLine("启动端口:" + builder.Configuration["Port"]);
});

builder.Services.AddDefault("CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode", APIGroups);
builder.Logging.ConfigNLog();
var app = builder.Build();
app.UseDefault(app.Environment, app.Services, APIGroups);
app.Run();