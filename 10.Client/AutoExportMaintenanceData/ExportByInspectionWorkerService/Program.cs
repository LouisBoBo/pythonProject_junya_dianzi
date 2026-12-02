using Serilog;
using Microsoft.Extensions.Hosting;

namespace ExportByInspectionWorkerService
{
    public class Program
    {
        public static void Main(string[] args)
        {


            // 配置 Serilog：同时输出到 控制台 + 文件
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()  // 最小日志级别
                .WriteTo.Console(            // 输出到控制台
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.File("logs/worker-.log",
                    rollingInterval: RollingInterval.Day,      // 按天生成新文件
                    retainedFileCountLimit: 7,                 // 最多保留 7 天
                    fileSizeLimitBytes: 10_000_000,            // 单文件最大 10MB
                    rollOnFileSizeLimit: true,                 // 超限时自动滚动
                    encoding: System.Text.Encoding.UTF8,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            IHost host = Host.CreateDefaultBuilder(args)
                // 构建配置，确保加载 appsettings.json
                .ConfigureAppConfiguration((hostContext, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
                })
                .ConfigureServices((hostContext, services) =>
                {
                    // 绑定配置到模型
                    services.Configure<GlobalVars>(hostContext.Configuration.GetSection("GlobalVars"));
                })
                .ConfigureServices(services =>
                {
                    services.AddHostedService<ExportWorker>();
                    services.AddHostedService<SendMsgWorker>();
                })
                .UseSerilog()
                .Build();

            host.Run();
        }
    }
}