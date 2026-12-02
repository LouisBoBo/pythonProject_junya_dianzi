using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    /// <summary>
    /// 标签模板
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class LabelTemplateController : BaseRepository<TBL_BD_ITEM>
    {

        public LabelTemplateController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }


        /// <summary>
        /// 新增产品列表
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddItemList(List<TBL_SFC_PACKAGE_LABEL_LINK> list)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                foreach (var model in list)
                {
                    TBL_BD_TEMPLATE template = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE>().Where(it => it.CID == model.CTEMPLATE_ID).First();
                    if (template == null)
                    {
                        fr.Content = $"模板ID在系统不存在!";
                        fr.Success = false;
                        return fr;
                    }
                    if (!DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(it => it.CID == model.CITEM_ID).Any())
                    {
                        fr.Content = $"产品ID在系统不存在!";
                        fr.Success = false;
                        return fr;
                    }
                    var datas = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE, TBL_SFC_PACKAGE_LABEL_LINK>((a, b) => new object[] { JoinType.Inner, a.CID == b.CTEMPLATE_ID })
                            .Where((a, b) => b.CITEM_ID == model.CITEM_ID && a.CTEMPLATE_GROUP_ID == template.CTEMPLATE_GROUP_ID)
                            .Select((a, b) => new { a.CTEMPLATE_NAME }).First();
                    if (datas != null)
                    {
                        fr.Content = $"一个产品只能绑定一个内箱或外箱标签，已绑定[{datas.CTEMPLATE_NAME}]";
                        fr.Success = false;
                        return fr;
                    }
                    model.CUSER_CREATED = CurrentUserName;
                    model.CDATETIME_CREATED = DateTime.Now;
                    model.CID = YitIdHelper.NextId();
                    model.CCUSTOMER_ID = 0;

                }

                var result = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LABEL_LINK>(list).ExecuteCommand();
                if (result < 1)
                {
                    fr.Success = false;
                    fr.Content = "保存失败！";
                    return fr;
                }
                fr.Success = true;
                fr.Content = "保存成功！";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }


    }
}
