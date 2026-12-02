using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Dto;
using WebApiClient;
using WebApiClient.Attributes;

namespace CI.Server.Api.Plugins
{
    //[Host("")]
    public interface IPluginsApi: IHttpApi
    {        
        [HttpPost]
        //[Uri("api/sys/user/update")]
        ITask<WebApiResponse<FunctionResult>> Update([Uri] string url,[JsonContent] TBL_SYS_USER request);
    }
}
