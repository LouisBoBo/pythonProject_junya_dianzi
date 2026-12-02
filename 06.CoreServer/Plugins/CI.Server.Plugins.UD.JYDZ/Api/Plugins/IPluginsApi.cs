using CI.Server.Infrastructure.Dto;
using CI.Server.Infrastructure;
using WebApiClient;
using WebApiClient.Attributes;
using CI.Server.Plugins.UD.JYDZ;

namespace CI.Server.Api.Plugins
{
    //[Host("")]
    public interface IPluginsApi: IHttpApi
    {
        
        [HttpPost]
        //[Uri("api/sys/user/update")]
        ITask<WebApiResponse<FunctionResult>> Update([Uri] string url,[JsonContent] TBL_SYS_USER_INFO request);

 
    }
}
