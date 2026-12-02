using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using System.Net;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 包装规则 时间：2024年8月30日
    /// </summary>
    [Route("api/package/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class PackageRuleController : BaseRepository<TBL_BD_ITEM>
    {

        public PackageRuleController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        #region 包装规则绑定产品
        /// <summary>
        /// 产品查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemAllDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .Where(a => (a.CITEM_NO + SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CITEM_SPEC, "")).Contains(condition))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new TBL_BD_ITEM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);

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
        /// 获取包装规则关联的产品  
        /// </summary>
        /// <param name="type">类型： 0：查询产品 1：查询客户</param>
        /// <param name="packId">包装规则id</param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPackageDatas(int type, long packId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE_LINK>()
                    .LeftJoin<TBL_SFC_PACKAGE_RULE>((a, b) =>  a.CPACKAGE_RULE_ID == b.CID && a.CPACKAGE_RULE_ID == packId )
                    .InnerJoinIF<TBL_BD_CUSTOMER>(type == 1, (a, b, c) => a.CCUSTOMER_ID == c.CID)
                    .InnerJoinIF<TBL_BD_ITEM>(type != 1, (a, b, c, d) =>a.CITEM_ID==d.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c, d, e) => a.CITEM_ID == e.CID)
                    .LeftJoin<TBL_BD_CUSTOMER>((a, b, c, d, e, f) => a.CCUSTOMER_ID == f.CID)
                    .Where((a, b, c, d, e, f) => b.CRULE_NAME.Contains(condition))
                    .Select((a, b, c, d, e, f) => new {
                        a.CID,
                        a.CPACKAGE_RULE_ID,
                        a.CITEM_ID,
                        a.CCUSTOMER_ID,
                        a.CREMARK,
                        e.CITEM_NO,
                        e.CITEM_NAME,
                        e.CITEM_VERSION,
                        f.CUSTOMER_NO,
                        f.CUSTOMER_NAME
                        //b.CRULE_NAME,
                        //c.CITEM_NO,
                        //c.CITEM_NAME
                    })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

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
        /// 包装规则绑定产品
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddPackageTemplateFunction(List<TBL_SFC_PACKAGE_RULE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "保存失败！未关连产品。";
                    rst.Success = false;
                    return rst;
                }

                foreach ( var item in list)
                {
                    item.CID = YitIdHelper.NextId();
                    item.CUSER_CREATED = CurrentUserName;
                }
                var result = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_RULE_LINK>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "保存数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "保存数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 删除包装规则绑定产品
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic DeletePackageItem(List<TBL_SFC_PACKAGE_RULE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0) {
                    rst.Content = "删除失败！";
                    rst.Success = false;
                    return rst;
                }

                int fly = DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_RULE_LINK>(list).ExecuteCommand();
                

                if (fly < 1)
                {
                    rst.Content = "删除失败！";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = "删除成功！";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        
        #endregion

        #region 产品绑定包装规则
        /// <summary>
        /// 包装规则查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPackageAllDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE>()
                .Where(a => (SqlFunc.IsNull(a.CRULE_NAME, "")).Contains(condition))
                .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Asc)
                .Select(a => new TBL_SFC_PACKAGE_RULE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);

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
        /// 产品获取关联的包装规则数据  
        /// </summary>
        /// <param name="type">类型： 0：查询产品 1：查询客户</param>
        /// <param name="itemId">产品id</param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetItemDatas(int type,long itemId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE_LINK>()
                    .LeftJoin<TBL_SFC_PACKAGE_RULE>((a, b) => a.CPACKAGE_RULE_ID == b.CID  && a.CITEM_ID == itemId)
                    .InnerJoinIF<TBL_BD_CUSTOMER>(type == 1, (a, b, c) => a.CCUSTOMER_ID == c.CID)
                    .InnerJoinIF<TBL_BD_ITEM>(type != 1, (a, b, c, d) => a.CITEM_ID == d.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c, d, e) => a.CITEM_ID == e.CID)
                    .LeftJoin<TBL_BD_CUSTOMER>((a, b, c, d, e, f) => a.CCUSTOMER_ID == f.CID)
                    .Where((a, b, c, d, e, f) => b.CRULE_NAME.Contains(condition))
                    .Select((a, b, c, d, e, f) => new 
                    {
                        a.CID,
                        a.CPACKAGE_RULE_ID,
                        a.CITEM_ID,
                        a.CCUSTOMER_ID,
                        b.CRULE_NAME,
                        b.CREMARK,
                        e.CITEM_NO,
                        e.CITEM_NAME,
                        e.CITEM_VERSION,
                        f.CUSTOMER_NO,
                        f.CUSTOMER_NAME

                    })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);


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
        /// 产品绑定包装规则
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddItemTemplateFunction(List<TBL_SFC_PACKAGE_RULE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "保存失败！未关连包装规则。";
                    rst.Success = false;
                    return rst;
                }

                foreach (var item in list)
                {
                    item.CID = YitIdHelper.NextId();
                    item.CUSER_CREATED = CurrentUserName;
                }

                var result = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_RULE_LINK>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "保存数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "保存数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }



        #endregion

        #region 产品绑定编码规则(规则配置页面)

        /// <summary>
        /// 编码规则表查询
        /// </summary>
        /// <param name="condition">CITEM_NO</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemRuleDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_RULE>()
               .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CRULE_NO, "") + SqlFunc.IsNull(a.CRULE_NAME, "")).Contains(condition))
               .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
               .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                functionResult.Success = true;
                functionResult.TotalRows = totalCount;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 获取产品关联编码规则
        /// </summary>
        /// <param name="itemId">产品id</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemRuleItem(long itemId)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_RULE>()
                    .LeftJoin<TBL_SYS_DICTIONARY>((a, b) => a.CITEM_RULE_TYPE == SqlFunc.ToString(b.CID) && b.CPARENT == "BD_RULE_TYPE")
                    .LeftJoin<TBL_BD_RULE>((a, b, c) => a.CRULE_ID == c.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c, d) => a.CITEM_ID == d.CID)
                    .Where((a, b, c, d) => a.CITEM_ID == itemId)
                    .Select((a, b, c, d) => new {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_ID=a.CITEM_ID,
                        CITEM_RULE_TYPE=a.CITEM_RULE_TYPE,
                        CRULE_ID=a.CRULE_ID,
                        CITEM_TYPE=a.CITEM_TYPE,
                        CSEQ = a.CSEQ,
                        CQTY = a.CQTY,
                        CREMARK =a.CREMARK,
                        d.CITEM_NO,
                        d.CITEM_NAME,
                        d.CITEM_VERSION,
                        b.CDIC_CODE,
                        b.CDIC_NAME,
                        c.CRULE_NO,
                        c.CRULE_NAME,
                    }).ToListAsync();

                functionResult.Success = true;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 新增产品关联规则
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddRuleItem(List<TBL_BD_ITEM_RULE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "保存失败！未关连规则。";
                    rst.Success = false;
                    return rst;
                }

                foreach (var item in list)
                {
                    item.CID = YitIdHelper.NextId();
                    item.CUSER_CREATED = CurrentUserName;
                    item.CDATETIME_CREATED = DateTime.Now;
                }

                int fly = DBProvider.MainDB.Insertable<TBL_BD_ITEM_RULE>(list).ExecuteCommand();
                if (fly < 1)
                {
                    rst.Content = "保存失败！";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = "保存成功！";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除规则关联产品
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic DeleteRuleItem(List<TBL_BD_ITEM_RULE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int fly = DBProvider.MainDB.Deleteable<TBL_BD_ITEM_RULE>(list).ExecuteCommand();
                if (fly < 1)
                {
                    rst.Content = "删除失败！";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = "删除成功！";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        #endregion


        #region 产品绑定包装模版(打印标签设计页面)

        /// <summary>
        /// 获取模板数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetAllTemplate(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b) => new object[] { JoinType.Left, a.CTEMPLATE_GROUP_ID == b.CID })
                    .Where((a, b) => (SqlFunc.IsNull(a.CTEMPLATE_NO, "") + SqlFunc.IsNull(a.CTEMPLATE_NAME, "") + SqlFunc.IsNull(a.CTEMPLATE_DESC, "")).Contains(condition))
                    .OrderBy((a, b) => a.CTEMPLATE_NO, OrderByType.Asc)
                    .Select((a, b) => new TBL_BD_TEMPLATE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTEMPLATE_GROUP_NAME = b.CTEMPLATE_GROUP_NAME
                    }).ToPageList(pageIndex, pageSize, ref totalCount);

                rst.Datas = datas;
                rst.TotalRows = totalCount;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 产品关联标签模板
        /// </summary>
        /// <param name="itemId">产品id</param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetTemplateItem(long itemId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable< TBL_SFC_PACKAGE_LABEL_LINK,TBL_BD_TEMPLATE, TBL_BD_ITEM>((a, b, c) => new object[] {
                    JoinType.Inner,a.CTEMPLATE_ID== b.CID,JoinType.Inner, a.CITEM_ID==c.CID })
                    .Where((a, b, c) => c.CID == itemId)
                .WhereIF(condition != "", (a, b, c) => ((SqlFunc.IsNull(c.CITEM_NO, "")).Contains(condition)))
                .OrderBy((a, b, c) => c.CITEM_NO, OrderByType.Asc)
                .Select((a, b, c) => new 
                {
                    a.CID,
                    a.CTEMPLATE_ID,
                    a.CITEM_ID,
                    a.CCUSTOMER_ID,
                    a.CREMARK,
                    c.CITEM_NO,
                    c.CITEM_NAME,
                    c.CITEM_VERSION,
                    b.CTEMPLATE_NO,
                    b.CTEMPLATE_NAME,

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
        /// 新增产品关联标签模板
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddTemplateItemList(List<TBL_SFC_PACKAGE_LABEL_LINK> list)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    fr.Content = "保存失败！未关连标签模板。";
                    fr.Success = false;
                    return fr;
                }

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

        /// <summary>
        /// 删除规则关联产品
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic DeleteTemplateItem(List<TBL_SFC_PACKAGE_LABEL_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int fly = DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_LABEL_LINK>(list).ExecuteCommand();
                if (fly < 1)
                {
                    rst.Content = "删除失败！";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = "删除成功！";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }




        #endregion


    }
}
