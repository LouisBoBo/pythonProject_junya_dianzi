using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 标签模板
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class LabelTemplateController : BaseRepository<TBL_BD_ITEM>
    {
        public LabelTemplateController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取所有标签模板
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetAllTemplateDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b) => new object[] {
                    JoinType.Inner, a.CTEMPLATE_GROUP_ID ==b.CID})
                    .Where((a, b) => b.CTEMPLATE_GROUP_NO.Contains("Package"))
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CTEMPLATE_NO, "") + SqlFunc.IsNull(a.CTEMPLATE_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CTEMPLATE_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    a.CTEMPLATE_NO,
                    a.CTEMPLATE_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 标签模板关联客户
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetTemplateCustomer(long templateId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE, TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_CUSTOMER>((a, b, c) => new object[] {
                    JoinType.Inner, a.CID==b.CTEMPLATE_ID,JoinType.Inner, b.CCUSTOMER_ID==c.CID })
                    .Where((a, b, c) => a.CID == templateId)
                .WhereIF(condition != "", (a, b, c) => (SqlFunc.IsNull(c.CUSTOMER_NO, "") + SqlFunc.IsNull(c.CUSTOMER_NAME, "")).Contains(condition))
                .OrderBy((a, b, c) => c.CUSTOMER_NO, OrderByType.Asc)
                .Select((a, b, c) => new
                {
                    CUSTOMER_ID = c.CID,
                    c.CUSTOMER_NO,
                    c.CUSTOMER_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 标签模板关联产品
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetTemplateItem(long templateId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE, TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_ITEM>((a,b, c)=>new object[] { 
                    JoinType.Inner, a.CID==b.CTEMPLATE_ID,JoinType.Inner, b.CITEM_ID==c.CID })
                    .Where((a, b, c) => a.CID == templateId)
                .WhereIF(condition != "", (a, b, c) => ((SqlFunc.IsNull(c.CITEM_NO, "")).Contains(condition)))
                .OrderBy((a, b, c) => c.CITEM_NO, OrderByType.Asc)
                .Select((a, b, c) => new
                {
                    CITEM_ID = c.CID,
                    c.CITEM_NO,
                    c.CITEM_NAME,
                    c.CITEM_VERSION
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 新增客户
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddCustomer(TBL_SFC_PACKAGE_LABEL_LINK model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                TBL_BD_TEMPLATE template = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE>().Where(it => it.CID == model.CTEMPLATE_ID).First();
                if (template == null)
                {
                    fr.Content = $"模板ID在系统不存在!";
                    fr.Success = false;
                    return fr;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_CUSTOMER>().Where(it => it.CID == model.CCUSTOMER_ID).Any())
                {
                    fr.Content = $"客户ID在系统不存在!";
                    fr.Success = false;
                    return fr;
                }
                var datas = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE, TBL_SFC_PACKAGE_LABEL_LINK>((a, b) => new object[] { JoinType.Inner, a.CID == b.CTEMPLATE_ID })
                     .Where((a, b) => b.CCUSTOMER_ID == model.CCUSTOMER_ID && a.CTEMPLATE_GROUP_ID == template.CTEMPLATE_GROUP_ID)
                     .Select((a, b) => new { a.CTEMPLATE_NAME }).First();
                if (datas != null)
                {
                    fr.Content = $"一个客户只能绑定一个内箱或外箱标签，已绑定[{datas.CTEMPLATE_NAME}]";
                    fr.Success = false;
                    return fr;
                }
                if (DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_LABEL_LINK>().Where(a => a.CCUSTOMER_ID == model.CCUSTOMER_ID && a.CTEMPLATE_ID == model.CTEMPLATE_ID).Any())
                {
                    fr.Content = $"新增失败，数据重复!";
                    fr.Success = false;
                    return fr;
                }
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_CREATED = DateTime.Now;
                model.CID = YitIdHelper.NextId();
                model.CITEM_ID = 0;
                var result = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LABEL_LINK>(model).ExecuteCommand();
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
        /// <summary>
        /// 新增产品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddItem(TBL_SFC_PACKAGE_LABEL_LINK model)
        {
            FunctionResult fr = new FunctionResult();
            try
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
                var result = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LABEL_LINK>(model).ExecuteCommand();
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
        /// <summary>
        /// 移除客户
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult DeleteCustomer(TBL_SFC_PACKAGE_LABEL_LINK model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE>().Where(it => it.CID == model.CTEMPLATE_ID).Any())
                {
                    fr.Content = $"模板ID在系统不存在!";
                    fr.Success = false;
                    return fr;
                }
                if (model.CCUSTOMER_ID == 0)
                {
                    //移除全部客户
                    DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_LABEL_LINK>()
                        .Where(a => a.CTEMPLATE_ID == model.CTEMPLATE_ID && a.CITEM_ID == 0).ExecuteCommand();
                }
                else
                {
                    DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_LABEL_LINK>()
                        .Where(a => a.CTEMPLATE_ID == model.CTEMPLATE_ID && a.CCUSTOMER_ID == model.CCUSTOMER_ID && a.CITEM_ID == 0).ExecuteCommand();
                }
                fr.Success = true;
                fr.Content = "移除成功！";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        /// <summary>
        /// 移除产品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult DeleteItem(TBL_SFC_PACKAGE_LABEL_LINK model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE>().Where(it => it.CID == model.CTEMPLATE_ID).Any())
                {
                    fr.Content = $"模板ID在系统不存在!";
                    fr.Success = false;
                    return fr;
                }
                if (model.CITEM_ID == 0)
                {
                    //移除全部产品
                    DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_LABEL_LINK>()
                        .Where(a => a.CTEMPLATE_ID == model.CTEMPLATE_ID && a.CCUSTOMER_ID == 0).ExecuteCommand();
                }
                else
                {
                    DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_LABEL_LINK>()
                        .Where(a => a.CTEMPLATE_ID == model.CTEMPLATE_ID && a.CITEM_ID == model.CITEM_ID && a.CCUSTOMER_ID == 0).ExecuteCommand();
                }
                fr.Success = true;
                fr.Content = "移除成功！";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }

        [HttpGet]
        public async Task<FunctionResult> TemplateUrl(string  CITEM_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT a.CTEMPLATE_PATH,d.CTEMPLATE_GROUP_NO FROM TBL_BD_TEMPLATE a INNER JOIN 
                                        TBL_SFC_PACKAGE_LABEL_LINK b ON a.CID=b.CTEMPLATE_ID
                                        INNER JOIN dbo.TBL_BD_ITEM c ON b.CITEM_ID=c.CID
                                        LEFT JOIN dbo.TBL_BD_TEMPLATE_GROUP d ON a.CTEMPLATE_GROUP_ID=d.CID
                                        WHERE c.CITEM_NO='{CITEM_NO}'");
                if (datas == null || datas.Rows.Count==0)
                {
                    rst.Success = false;
                    rst.Content = "当前物料没有配置打印模板,请重试";
                    rst.Datas = datas;
                }
                else
                {
                    rst.Success = true;
                    rst.Content = "模版数据获取成功!";
                    rst.Datas = datas;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }




    }
}
