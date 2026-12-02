using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using FreeRedis;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using System.Security.Cryptography;
using Yitter.IdGenerator;
using static Nest.JoinField;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 产品BOM
    /// </summary>
    [Route("api/mep/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MEP_MATERIAL")]
    public class ProductBomController : BaseRepository<TBL_BD_ITEM_BOM>
    {
        public ProductBomController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取产品档案
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .Where(a => a.CITEM_SOURCE == "M")
                .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "")).Contains(condition))
                .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CITEM_ID = a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_VERSION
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
        /// 物料信息弹窗
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMaterialDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .Where(a => a.CITEM_SOURCE == "P")
                .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CITEM_SPEC, "")).Contains(condition))
                .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CCHILD_ID = a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_SPEC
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
        /// 产品BOM
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemBom(long itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_BOM, TBL_BD_ITEM, TBL_BD_PROCESS>((a, b, c) => new object[] {
                JoinType.Inner, a.CCHILD_ID==b.CID, JoinType.Inner, a.CPORCESS_ID==c.CID})
                    .Where((a, b, c) => a.CSTATE == "A" && a.CITEM_ID == itemId)
                .OrderBy((a, b, c) => c.CPROCESS_NO, OrderByType.Asc)
                .Select((a, b, c) => new
                {
                    a.CID,
                    c.CPROCESS_NO,
                    c.CPROCESS_NAME,
                    a.CCHILD_ID,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    b.CITEM_SPEC
                }).ToListAsync();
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
        /// 移除产品BOM
        /// </summary>
        /// <param name="childId"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult DeleteItemBom(long childId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_ITEM_BOM bom = DBProvider.MainDB.Queryable<TBL_BD_ITEM_BOM>().Where(a => a.CID == childId).First();
                if (bom == null)
                {
                    rst.Success = false;
                    rst.Content = "移除失败，ID在系统找不到！";
                    return rst;
                }
                bom.CSTATE = "D";
                bom.CUSER_MODIFIED = CurrentUserName;
                bom.CDATETIME_MODIFIED = DateTime.Now;
                DBProvider.MainDB.Updateable(bom).ExecuteCommand();
                rst.Content = "移除成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 新增物料清单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddItemBom(TBL_BD_ITEM_BOM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "产品ID在系统不存在！";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(a => a.CID == model.CPORCESS_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工序ID在系统不存在！";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CCHILD_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "物料ID在系统不存在！";
                    return rst;
                }
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_CREATED = DateTime.Now;
                int add = DBProvider.MainDB.Insertable(model).ExecuteCommand();
                if (add > 0)
                {
                    rst.Content = "新增成功";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "新增失败";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 产品BOM替代料
        /// </summary>
        /// <param name="childId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemBomReplace(long childId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_BOM_REPLACE, TBL_BD_ITEM>((a, b) => new object[] {
                JoinType.Inner, a.CREPLACE_ITEM_ID==b.CID})
                    .Where((a, b) => a.CSTATE == "A" && a.CITEM_BOM_ID == childId)
                .OrderBy((a, b) => b.CITEM_NO, OrderByType.Asc)
                .Select((a, b) => new
                {
                    CREPLACE_ID = a.CID,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    b.CITEM_SPEC
                }).ToListAsync();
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
        /// 移除产品BOM替代料
        /// </summary>
        /// <param name="replaceId"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult DeleteItemBomReplace(long replaceId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_ITEM_BOM_REPLACE bom = DBProvider.MainDB.Queryable<TBL_BD_ITEM_BOM_REPLACE>().Where(a => a.CID == replaceId).First();
                if (bom == null)
                {
                    rst.Success = false;
                    rst.Content = "移除失败，ID在系统找不到！";
                    return rst;
                }
                bom.CSTATE = "D";
                bom.CUSER_MODIFIED = CurrentUserName;
                bom.CDATETIME_MODIFIED = DateTime.Now;
                DBProvider.MainDB.Updateable<TBL_BD_ITEM_BOM_REPLACE>(bom).ExecuteCommand();
                rst.Content = "移除成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 新增替代料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddItemBomReplace(TBL_BD_ITEM_BOM_REPLACE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_BD_ITEM_BOM>().Where(a => a.CID == model.CITEM_BOM_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "物料清单ID在系统不存在！";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CREPLACE_ITEM_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "替代料ID在系统不存在！";
                    return rst;
                }
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_CREATED = DateTime.Now;
                int add = DBProvider.MainDB.Insertable<TBL_BD_ITEM_BOM_REPLACE>(model).ExecuteCommand();
                if (add > 0)
                {
                    rst.Content = "新增成功";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "新增失败";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 导入物料清单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult ImportItemBom(List<TBL_BD_ITEM_BOM_IMPORT> list)
        {
            FunctionResult rst = new FunctionResult();
            if (list == null || list.Count == 0)
            {
                rst.Success = false;
                rst.Content = "导入失败，数据为空！";
                return rst;
            }
            try
            {
                List<TBL_BD_ITEM_BOM> listBom = new List<TBL_BD_ITEM_BOM>();
                List<TBL_BD_ITEM_BOM_REPLACE> listReplace = new List<TBL_BD_ITEM_BOM_REPLACE>();
                foreach (var model in list)
                {
                    if (!string.IsNullOrEmpty(model.CITEM_NO))
                    {
                        TBL_BD_ITEM bdItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CITEM_NO).First();
                        if (bdItem == null)
                        {
                            rst.Success = false;
                            rst.Content = $"产品编码{model.CITEM_NO}在系统不存在！";
                            return rst;
                        }
                        if (string.IsNullOrEmpty(model.CPORCESS_NO))
                        {
                            rst.Success = false;
                            rst.Content = $"工序编码不能为空";
                            return rst;
                        }
                        TBL_BD_PROCESS bdProcess = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(a => a.CPROCESS_NO == model.CPORCESS_NO).First();
                        if (bdProcess == null)
                        {
                            rst.Success = false;
                            rst.Content = $"工序编码{model.CPORCESS_NO}在系统不存在！";
                            return rst;
                        }
                        if (string.IsNullOrEmpty(model.CCHILD_NO))
                        {
                            rst.Success = false;
                            rst.Content = $"物料编码不能为空";
                            return rst;
                        }
                        TBL_BD_ITEM bdChild = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CCHILD_NO).First();
                        if (bdChild == null)
                        {
                            rst.Success = false;
                            rst.Content = $"物料编码{model.CCHILD_NO}在系统不存在！";
                            return rst;
                        }
                        TBL_BD_ITEM_BOM bom = new TBL_BD_ITEM_BOM();
                        bom.CUSER_CREATED = CurrentUserName;
                        bom.CDATETIME_CREATED = DateTime.Now;
                        bom.CITEM_ID = bdItem.CID;
                        bom.CPORCESS_ID = bdProcess.CID;
                        bom.CCHILD_ID = bdChild.CID;
                        bom.CPOSITION = model.CPOSITION;
                        listBom.Add(bom);
                        if (!string.IsNullOrEmpty(model.CREPLACE_ITEM_1))
                        {
                            TBL_BD_ITEM bdReplace1 = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CREPLACE_ITEM_1).First();
                            if (bdReplace1 == null)
                            {
                                rst.Success = false;
                                rst.Content = $"替代料{model.CREPLACE_ITEM_1}在系统不存在！";
                                return rst;
                            }
                            TBL_BD_ITEM_BOM_REPLACE replace = new TBL_BD_ITEM_BOM_REPLACE();
                            replace.CITEM_BOM_ID = bom.CID;
                            replace.CREPLACE_ITEM_ID = bdReplace1.CID;
                            listReplace.Add(replace);
                        }
                        if (!string.IsNullOrEmpty(model.CREPLACE_ITEM_2))
                        {
                            TBL_BD_ITEM bdReplace2 = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CREPLACE_ITEM_2).First();
                            if (bdReplace2 == null)
                            {
                                rst.Success = false;
                                rst.Content = $"替代料{model.CREPLACE_ITEM_2}在系统不存在！";
                                return rst;
                            }
                            TBL_BD_ITEM_BOM_REPLACE replace = new TBL_BD_ITEM_BOM_REPLACE();
                            replace.CITEM_BOM_ID = bom.CID;
                            replace.CREPLACE_ITEM_ID = bdReplace2.CID;
                            listReplace.Add(replace);
                        }
                        if (!string.IsNullOrEmpty(model.CREPLACE_ITEM_3))
                        {
                            TBL_BD_ITEM bdReplace3 = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CREPLACE_ITEM_3).First();
                            if (bdReplace3 == null)
                            {
                                rst.Success = false;
                                rst.Content = $"替代料{model.CREPLACE_ITEM_3}在系统不存在！";
                                return rst;
                            }
                            TBL_BD_ITEM_BOM_REPLACE replace = new TBL_BD_ITEM_BOM_REPLACE();
                            replace.CITEM_BOM_ID = bom.CID;
                            replace.CREPLACE_ITEM_ID = bdReplace3.CID;
                            listReplace.Add(replace);
                        }
                        if (!string.IsNullOrEmpty(model.CREPLACE_ITEM_4))
                        {
                            TBL_BD_ITEM bdReplace4 = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CREPLACE_ITEM_4).First();
                            if (bdReplace4 == null)
                            {
                                rst.Success = false;
                                rst.Content = $"替代料{model.CREPLACE_ITEM_4}在系统不存在！";
                                return rst;
                            }
                            TBL_BD_ITEM_BOM_REPLACE replace = new TBL_BD_ITEM_BOM_REPLACE();
                            replace.CITEM_BOM_ID = bom.CID;
                            replace.CREPLACE_ITEM_ID = bdReplace4.CID;
                            listReplace.Add(replace);
                        }
                        if (!string.IsNullOrEmpty(model.CREPLACE_ITEM_5))
                        {
                            TBL_BD_ITEM bdReplace5 = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == model.CREPLACE_ITEM_5).First();
                            if (bdReplace5 == null)
                            {
                                rst.Success = false;
                                rst.Content = $"替代料{model.CREPLACE_ITEM_5}在系统不存在！";
                                return rst;
                            }
                            TBL_BD_ITEM_BOM_REPLACE replace = new TBL_BD_ITEM_BOM_REPLACE();
                            replace.CITEM_BOM_ID = bom.CID;
                            replace.CREPLACE_ITEM_ID = bdReplace5.CID;
                            listReplace.Add(replace);
                        }
                    }
                }
                if (listBom.Count > 0)
                {
                    int add = DBProvider.MainDB.Insertable(listBom).ExecuteCommand();
                    if (add > 0)
                    {
                        rst.Content = "导入成功";
                        if (listReplace.Count > 0)
                        {
                            DBProvider.MainDB.Insertable(listReplace).ExecuteCommand();
                        }
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = "导入失败";
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
