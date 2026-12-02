using CI.Server.Infrastructure.Extensions.WebApiClientServiceDiscovery;
using CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Apis;
using CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Services;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode
{
    public class G
    {
        public static void Init()
        {
            InitDatas();
        }

        private static void InitDatas()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddDiscoveryTypedClient<IPluginsApi>((options, serviceProvider) => { });
            serviceCollection.AddSingleton<PluginsApiService>();

            PluginsServiceManager.ServiceProvider = serviceCollection.BuildServiceProvider();
        }
    }
}
