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
    /// 包装规则
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class PackageRuleController : BaseRepository<TBL_BD_ITEM>
    {
        public PackageRuleController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 包装规则查询
        /// </summary>
        /// <param name="type"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatas(int type, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE>()
                    .WhereIF(type != 0, a => a.CRULE_TYPE == type)
                    .Where(a => a.CRULE_NAME.Contains(condition))
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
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
        /// 新增包装规则
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddData(TBL_SFC_PACKAGE_RULE model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CRULE_NAME))
                {
                    fr.Content = $"名称不能为空!";
                    fr.Success = false;
                    return fr;
                }

                if (model.CMIN_QTY_IN < 1 || model.CMAX_QTY_IN<0)
                {
                    fr.Content = "内包装数量必须大于0";
                    fr.Success = false;
                    return fr;
                }

                if (model.CMIN_QTY_OUT < 1 || model.CMAX_QTY_OUT < 1 || model.CQTY_IN < 1 || model.CQTY_OUT < 1)
                {
                    fr.Content = "外箱数量必须大于0";
                    fr.Success = false;
                    return fr;
                }

                if (model.CQTY_IN < model.CMIN_QTY_IN || model.CQTY_IN > model.CMAX_QTY_IN)
                {
                    fr.Content = "默认必须大于最小数量，小于最大数量";
                    fr.Success = false;
                    return fr;
                }


                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_ITEM))
                {
                    fr.Content = $"是否混产品不能为空!";
                    fr.Success = false;
                    return fr;
                }
                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_ORDER))
                {
                    fr.Content = $"是否混工单不能为空!";
                    fr.Success = false;
                    return fr;
                }
                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_CYCLE))
                {
                    fr.Content = $"是否混周期不能为空!";
                    fr.Success = false;
                    return fr;
                }

                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_LOT))
                {
                    fr.Content = $"是否混批次不能为空!";
                    fr.Success = false;
                    return fr;
                }
                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_X))
                {
                    fr.Content = $"是否混叉位不能为空!";
                    fr.Success = false;
                    return fr;
                }

                if (DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE>().Where(it => it.CRULE_NAME == model.CRULE_NAME).Any())
                {
                    fr.Content = $"名称{model.CRULE_NAME}已存在!";
                    fr.Success = false;
                    return fr;
                }

                model.CID = YitIdHelper.NextId();
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_CREATED = DateTime.Now;
                var result = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_RULE>(model).ExecuteCommand();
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
        /// 更新包装规则
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult UpdateData(TBL_SFC_PACKAGE_RULE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CRULE_NAME))
                {
                    rst.Content = $"名称不能为空!";
                    rst.Success = false;
                    return rst;
                }

                if (model.CMIN_QTY_IN < 0 || model.CMAX_QTY_IN < 0)
                {
                    rst.Content = "内包装数量必须大于0";
                    rst.Success = false;
                    return rst;
                }

                if (model.CMIN_QTY_OUT < 0 || model.CMAX_QTY_OUT < 0 || model.CQTY_IN < 0 || model.CQTY_OUT < 0)
                {
                    rst.Content = "外箱数量必须大于0";
                    rst.Success = false;
                    return rst;
                }

                if (model.CQTY_IN < model.CMIN_QTY_IN || model.CQTY_IN > model.CMAX_QTY_IN)
                {
                    rst.Content = "默认必须大于最小数量，小于最大数量";
                    rst.Success = false;
                    return rst;
                }

                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_ITEM))
                {
                    rst.Content = $"是否混产品不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_ORDER))
                {
                    rst.Content = $"是否混工单不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_CYCLE))
                {
                    rst.Content = $"是否混周期不能为空!";
                    rst.Success = false;
                    return rst;
                }

                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_LOT))
                {
                    rst.Content = $"是否混批次不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CIS_MULTI_X))
                {
                    rst.Content = $"是否混叉位不能为空!";
                    rst.Success = false;
                    return rst;
                }

                if (DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE>().Where(it =>it.CID!=model.CID && it.CRULE_NAME == model.CRULE_NAME).Any())
                {
                    rst.Content = $"名称{model.CRULE_NAME}已存在!";
                    rst.Success = false;
                    return rst;
                }

                model.CUSER_MODIFIED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                var result = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE_RULE>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "修改数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "修改成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        ///// <summary>
        ///// 删除包装规则
        ///// </summary>
        ///// <param name="model"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public FunctionResult DeleteData(TBL_SFC_PACKAGE_RULE model)
        //{
        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {
        //        var result = DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_RULE>(model).ExecuteCommand();
        //        if (result < 1)
        //        {
        //            rst.Success = false;
        //            rst.Content = "删除失败！";
        //            return rst;
        //        }
        //        rst.Success = true;
        //        rst.Content = "删除成功！";
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message.ToString();
        //    }
        //    return rst;
        //}
        /// <summary>
        /// 删除包装规则
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult DeleteData(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_RULE>().Where(x => x.CID == cid).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 导入包装规则
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult Import(List<TBL_SFC_PACKAGE_RULE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var item in list)
                {
                    if (string.IsNullOrEmpty(item.CRULE_NAME))
                    {
                        rst.Success = false;
                        rst.Content = "规则名称不能为空";
                        return rst;
                    }
                    item.CUSER_CREATED = CurrentUserName;
                    item.CDATETIME_CREATED = DateTime.Now;
                }
                var datas = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_RULE>(list).ExecuteCommand();
                rst.Success = true;
                rst.Content = "导入成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取未关联的产品数据
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetItemDatas(long packageId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM, TBL_SFC_PACKAGE_RULE_LINK>((a, b) => new object[] { 
                    JoinType.Left, a.CID == b.CITEM_ID && b.CPACKAGE_RULE_ID == packageId })
                    .Where((a, b) => b.CPACKAGE_RULE_ID == null && a.CITEM_NO.Contains(condition))
                    .Select((a, b) => new
                    {
                        CITEM_ID = a.CID,
                        a.CITEM_NO
                    })
                    .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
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
        /// 获取已关联产品数据
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetSelectItemDatas(long packageId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM, TBL_SFC_PACKAGE_RULE_LINK>((a, b) => new object[] { 
                    JoinType.Inner, a.CID == b.CITEM_ID })
                    .Where((a, b) => b.CPACKAGE_RULE_ID == packageId && a.CITEM_NO.Contains(condition))
                    .Select((a, b) => new
                    {
                        CITEM_ID = a.CID,
                        a.CITEM_NO
                    })
                    .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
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
        /// 获取未关联的客户数据
        /// </summary>
        /// <returns></returns>
        public async Task<FunctionResult> GetCustomerDatas(long packageId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_CUSTOMER, TBL_SFC_PACKAGE_RULE_LINK>((a, b) => new object[] { 
                    JoinType.Left, a.CID == b.CCUSTOMER_ID && b.CPACKAGE_RULE_ID == packageId })
                    .Where((a, b) => b.CPACKAGE_RULE_ID == null && (a.CUSTOMER_NO + SqlFunc.IsNull(a.CUSTOMER_NAME, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        CCUSTOMER_ID = a.CID,
                        a.CUSTOMER_NO,
                        a.CUSTOMER_NAME
                    })
                    .OrderBy(a => a.CUSTOMER_NO, OrderByType.Asc)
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
        /// 获取已关联客户数据
        /// </summary>
        /// <returns></returns>
        public async Task<FunctionResult> GetSelectCustomerDatas(long packageId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_CUSTOMER, TBL_SFC_PACKAGE_RULE_LINK>((a, b) => new object[] { JoinType.Inner, a.CID == b.CCUSTOMER_ID })
                    .Where((a, b) => b.CPACKAGE_RULE_ID == packageId && (a.CUSTOMER_NO + SqlFunc.IsNull(a.CUSTOMER_NAME, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        CCUSTOMER_ID = a.CID,
                        a.CUSTOMER_NO,
                        a.CUSTOMER_NAME
                    })
                    .OrderBy(a => a.CUSTOMER_NO, OrderByType.Asc)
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
        /// 保存包装规则关联数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public FunctionResult Save(List<TBL_SFC_PACKAGE_RULE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SFC_PACKAGE_RULE model = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE>().Where(x => x.CID == list[0].CPACKAGE_RULE_ID).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"包装规则ID{list[0].CPACKAGE_RULE_ID}不存在";
                    return rst;
                }
                DBProvider.MainDB.Deleteable<TBL_SFC_PACKAGE_RULE_LINK>().Where(x => x.CPACKAGE_RULE_ID == model.CID).ExecuteCommand();

                foreach (var item in list)
                {
                    if (item.CITEM_ID != 0 || item.CCUSTOMER_ID != 0)
                    {
                        DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_RULE_LINK>(item).ExecuteCommand();
                    }
                }
                rst.Success = true;
                rst.Content = $"保存成功";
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
