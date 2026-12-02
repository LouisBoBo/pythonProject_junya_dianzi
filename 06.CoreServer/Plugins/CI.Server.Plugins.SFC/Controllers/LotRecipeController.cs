using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SFC.Recipe
{
    [Route("api/sfc/recipe/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC.RECIPE")]
    public class LotRecipeController : BaseRepository<TBL_SFC_RECIPE_ITEM>
    {
        public LotRecipeController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            //IFSDB = DBProvider.GetDB("IFS");
        }
        /// <summary>
        /// 不合格品
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetApplyFormList(string condition)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                var list = await DBProvider.MainDB.Queryable<
                    TBL_REJECT_APPLY_FORM,
                    TBL_REJECT_APPLY_ITEM,
                    TBL_BD_ITEM
                    >((a, g, h) =>
                new object[] {
                    JoinType.Left, a.CID == g.CAPPLY_ID,
                    JoinType.Left, g.CITEM_ID == h.CID
                }).With(SqlWith.NoLock)
                .Where((a, g, h) => a.CSTATE == "A")
                .Select((a, g, h) => new
                {
                    a.CID,
                    a.CDATETIME_CREATED,
                    a.CAPPLY_NO,
                    h.CITEM_NO,
                    g.CITEM_ID
                })
                .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CAPPLY_NO, "")).Contains(condition))
                .OrderByDescending(a => a.CDATETIME_CREATED)
                .Take(200)
                .ToListAsync();
                functionResult.Datas = list;
                functionResult.Success = true;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }
        /// <summary>
        /// 新增工单配方
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddRecipe(List<TBL_SFC_RECIPE_LOT_LINK> model)
        {
            FunctionResult rst = new FunctionResult();
            string user = CurrentUserName;
            DateTime dt = DateTime.Now;
            if (model[0].CIS_CONFIRM == 0)
            {
                if (DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT>().Where(a => a.CAPPLY_NO == model[0].CAPPLY_NO && a.CSU_ID == model[0].CSU_ID).Any())
                {
                    rst.Content = "此不合格品配方已存在，是否更新";
                    rst.Success = true;
                    return rst;
                }
            }
            var insert = new TBL_SFC_RECIPE_LOT
            {
                CUSER_CREATED = user,
                CDATETIME_CREATED = dt,
                CITEM_NAME = model[0].CITEM_NAME,
                CSU_R_ID = model[0].CSU_R_ID,
                CSU_ID = model[0].CSU_ID,
                CPROCESS_ID = model[0].CPROCESS_ID,
                CAPPLY_NO = model[0].CAPPLY_NO,
                CSTATUS = 0
            };
            int cseq = 1;
            foreach (var item in model)
            {
                item.CR_LOT_ID = insert.CID;
                item.CSEQ = cseq;
                cseq++;
            }
            try
            {
                await DBProvider.MainDB.BeginTranAsync();
                //之前数据全部失效
                await DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_LOT>().SetColumns(a => a.CSTATUS == 3)
                    .Where(a => a.CAPPLY_NO == model[0].CAPPLY_NO && a.CSU_ID == model[0].CSU_ID)
                    .ExecuteCommandAsync();
                // 批量插入                                                                                                                                                                                                                        
                await DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_LOT>(insert).ExecuteCommandAsync();
                // 批量更新
                await DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_LOT_LINK>(model).ExecuteCommandAsync();
                await DBProvider.MainDB.CommitTranAsync();
                rst.Content = "";
                rst.Success = true;
                return rst;
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Content = ex.ToString();
                rst.Success = false;
                return rst;
            }
        }
        /// <summary>
        /// 获取工单配方
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="condition">关键词</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecipe(long processId, string condition,  int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT, TBL_BD_PROCESS, TBL_BD_WC>((r, c, e) => new object[] {
                    JoinType.Inner, r.CPROCESS_ID==c.CID, JoinType.Inner, r.CSU_ID==e.CID })
                    .Where((r, c, e) => r.CSTATE == "A")
                    .WhereIF(processId != 0, (r, c, e) => r.CPROCESS_ID == processId)
                    .WhereIF(condition != "", (r, c, e) => (SqlFunc.IsNull(r.CITEM_NAME, "") + SqlFunc.IsNull(e.CWC_NO, "") + SqlFunc.IsNull(e.CWC_NAME, "") + SqlFunc.IsNull(r.CAPPLY_NO, "")).Contains(condition))
                    .OrderBy((r, c, e) => r.CITEM_NAME, OrderByType.Asc)
                    .Select((r, c, e) => new
                    {
                        r.CID,
                        r.CMO_LOT,
                        r.CORDER_NO,
                        r.CAPPLY_NO,
                        r.CITEM_NAME,
                        c.CPROCESS_NAME,
                        e.CWC_NAME,
                        r.CVERSION,
                        r.CDATETIME_CREATED,
                        r.CSTATUS
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取工单配方参数
        /// </summary>
        /// <param name="id">产品配方ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecipeItem(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT_LINK, TBL_SYS_DICTIONARY>((a, b) => new object[] {
                    JoinType.Left, a.CRI_DATA_TYPE == b.CDIC_CODE&&b.CPARENT=="SFC_FR_DATA_TYPE" })
                    .Where((a, b) => a.CSTATE == "A" && a.CR_LOT_ID == id)
                    .OrderBy((a, b) => a.CSEQ, OrderByType.Asc)
                    .Select((a, b) => new TBL_SFC_RECIPE_LOT_LINK
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CRI_DATA_TYPE_NAME = b.CDIC_NAME,
                    }).ToListAsync();
                rst.Success = true;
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
        /// 更新工单配方参数
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateRecipeItem(List<TBL_SFC_RECIPE_LOT_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择工单配方";
                    return rst;
                }
                List<TBL_SFC_RECIPE_LOT_LINK> datas = new List<TBL_SFC_RECIPE_LOT_LINK>();
                long cid = list[0].CR_LOT_ID;
                TBL_SFC_RECIPE_LOT product = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT>().Where(a => a.CID == cid).FirstAsync();
                if (product == null)
                {
                    rst.Success = false;
                    rst.Content = "工单配方ID在系统不存在";
                    return rst;
                }
                if (product.CSTATUS == 0)
                {
                    //待审核状态，直接更新
                    foreach (var item in list)
                    {
                        TBL_SFC_RECIPE_LOT_LINK model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT_LINK>().Where(a => a.CID == item.CID).FirstAsync();
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = "工单配方ID在系统不存在";
                            return rst;
                        }
                        model.CUSER_MODIFIED = user;
                        model.CDATETIME_MODIFIED = dt;
                        model.CREAL_VALUE = item.CREAL_VALUE;
                        model.CREMARK = item.CREMARK;
                        model.CMIN_VALUE = item.CMIN_VALUE;
                        model.CMAX_VALUE = item.CMAX_VALUE;
                        datas.Add(model);
                    }
                    var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_LOT_LINK>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "保存失败！";
                        return rst;
                    }
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_LOT>().SetColumns(it => new TBL_SFC_RECIPE_LOT() { CUSER_MODIFIED = user, CDATETIME_MODIFIED = dt }).Where(a => a.CID == cid).ExecuteCommand();
                }
                else
                {
                    //新增一个版本
                    TBL_SFC_RECIPE_LOT productNew = product;
                    productNew.CID = YitIdHelper.NextId();
                    productNew.CUSER_CREATED = user;
                    productNew.CDATETIME_CREATED = dt;
                    productNew.CVERSION = product.CVERSION + 1;
                    productNew.CSTATUS = 0;
                    foreach (var item in list)
                    {
                        TBL_SFC_RECIPE_LOT_LINK model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT_LINK>().Where(a => a.CID == item.CID).FirstAsync();
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = "工单配方ID在系统不存在";
                            return rst;
                        }
                        TBL_SFC_RECIPE_LOT_LINK modelNew = model;
                        modelNew.CID = YitIdHelper.NextId();
                        modelNew.CR_LOT_ID = productNew.CID;
                        modelNew.CUSER_CREATED = user;
                        modelNew.CDATETIME_CREATED = dt;
                        modelNew.CREAL_VALUE = item.CREAL_VALUE;
                        modelNew.CREMARK = item.CREMARK;
                        modelNew.CMIN_VALUE = item.CMIN_VALUE;
                        modelNew.CMAX_VALUE = item.CMAX_VALUE;
                        datas.Add(modelNew);
                    }
                    //更新原来的数据：禁用
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_LOT>().SetColumns(it => new TBL_SFC_RECIPE_LOT() { CSTATE = "D", CUSER_MODIFIED = user, CDATETIME_MODIFIED = dt }).Where(a => a.CID == cid).ExecuteCommand();
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_LOT_LINK>().SetColumns(it => new TBL_SFC_RECIPE_LOT_LINK() { CSTATE = "D", CUSER_MODIFIED = user, CDATETIME_MODIFIED = dt }).Where(a => a.CR_LOT_ID == cid).ExecuteCommand();
                    //新增数据
                    var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_LOT>(productNew).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "工单配方保存失败！";
                        return rst;
                    }
                    var result2 = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_LOT_LINK>(datas).ExecuteCommand();
                    if (result2 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "工单配方参数保存失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "保存成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取待审核工单配方
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="condition">关键词</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAuditRecipe(long processId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT, TBL_BD_PROCESS, TBL_BD_WC, TBL_SYS_USER>((r, c, e, u) => new object[] {
                    JoinType.Inner, r.CPROCESS_ID==c.CID, JoinType.Inner, r.CSU_ID==e.CID, JoinType.Left, r.CUSER_MODIFIED==u.CUSER_NAME })
                    .Where((r, c, e, u) => r.CSTATE == "A" && r.CSTATUS == 0)
                    .WhereIF(processId != 0, (r, c, e, u) => r.CPROCESS_ID == processId)
                    .WhereIF(condition != "", (r, c, e, u) => (SqlFunc.IsNull(r.CITEM_NAME, "") + SqlFunc.IsNull(e.CWC_NO, "") + SqlFunc.IsNull(e.CWC_NAME, "")).Contains(condition))
                    .OrderBy((r, c, e, u) => r.CITEM_NAME, OrderByType.Asc)
                    .Select((r, c, e, u) => new
                    {
                        r.CID,
                        r.CMO_LOT,
                        r.CORDER_NO,
                        r.CITEM_NAME,
                        c.CPROCESS_NAME,
                        r.CVERSION,
                        e.CWC_NAME,
                        r.CDATETIME_CREATED,
                        u.CDISPLAY_NAME,
                        r.CDATETIME_MODIFIED,
                        r.CAPPLY_NO
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 审核工单配方
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AuditRecipe(List<TBL_SFC_RECIPE_LOT> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择工单配方";
                    return rst;
                }
                List<TBL_SFC_RECIPE_LOT> datas = new List<TBL_SFC_RECIPE_LOT>();
                foreach (var item in list)
                {
                    TBL_SFC_RECIPE_LOT model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT>().Where(a => a.CID == item.CID).FirstAsync();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "工单配方ID在系统不存在";
                        return rst;
                    }
                    model.CAUDIT_USER = user;
                    model.CAUDIT_TIME = dt;
                    model.CSTATUS = item.CSTATUS;
                    model.CAUDIT_DESC = item.CAUDIT_DESC;
                    datas.Add(model);
                }
                var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_LOT>(datas).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "审核失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "审核成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 查询配方参数历史记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecipeItemLog(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT_LINK, TBL_SFC_RECIPE_LOT>((a, b) => new object[] {
                JoinType.Inner, a.CR_LOT_ID==b.CID})
                    .Where((a, b) => a.CID == id)
                    .Select((a, b) => new
                    {
                        a.CRI_NO,
                        b.CSU_ID,
                        b.CPROCESS_ID,
                        b.CMO_LOT
                    }).FirstAsync();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "ID在系统不存在";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_LOT_LINK, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SFC_RECIPE_LOT>((a, b, c, d) => new object[] {
                    JoinType.Left, a.CRI_DATA_TYPE == b.CDIC_CODE&&b.CPARENT=="SFC_FR_DATA_TYPE", JoinType.Left,a.CUSER_CREATED==c.CUSER_NAME, JoinType.Inner,a.CR_LOT_ID==d.CID })
                    .Where((a, b, c, d) => d.CSU_ID == model.CSU_ID && d.CPROCESS_ID == model.CPROCESS_ID && d.CMO_LOT == model.CMO_LOT && a.CRI_NO == model.CRI_NO)
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .Select((a, b, c) => new TBL_SFC_RECIPE_PRODUCT_LINK
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CRI_DATA_TYPE_NAME = b.CDIC_NAME,
                        CUSER_NAME = c.CDISPLAY_NAME
                    }).ToListAsync();
                rst.Success = true;
                rst.Datas = datas;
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
