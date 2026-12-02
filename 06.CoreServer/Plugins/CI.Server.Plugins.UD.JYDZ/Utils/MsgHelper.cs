using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.UD.JYDZ.Bll;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;

namespace CI.Server.Plugins.UD.JYDZ.Utils
{
    /// <summary>
    /// 消息推送帮助类
    /// </summary>
    public class MsgHelper
    {
        /// <summary>
        /// 推送消息
        /// </summary>
        /// <param name="title"></param>
        /// <param name="lstUser"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static bool PushMsg(string title, List<TBL_MSG_USER> lstUser,string content)
        {
            var pm = new Push_Message()
            {
                users = lstUser,
                title = title,
                content = content,
            };
            string apiUrl = "http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair";
            string postData = JSONHelper.SerializeJSON<Push_Message>(pm);
            var result = HttpWebRequestHelper.Post<EAP.Infrastructure.ResponseMessage<string>>(apiUrl, postData);

            return result.data.Success;
        }
    }
}
