using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.ComponentModel;
using System.Data;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SFC.Recipe
{
    [Route("api/sfc/recipe/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC.RECIPE")]
    public class ProductRecipeController : BaseRepository<TBL_SFC_RECIPE_ITEM>
    {
        public ProductRecipeController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            //IFSDB = DBProvider.GetDB("IFS");
        }

        /// <summary>
        /// 获取产品配方
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="condition">关键词</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecipe(long processId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT, TBL_BD_ITEM, TBL_BD_WC, TBL_BD_PROCESS>((r, a, e, p) => new object[] {
                    JoinType.Inner, a.CID==r.CITEM_ID,  JoinType.Inner, r.CSU_ID==e.CID, JoinType.Left, r.CPROCESS_ID==p.CID })
                    .Where((r, a, e, p) => r.CSTATE == "A")
                    .WhereIF(condition != "", (r, a, e, p) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(e.CWC_NO, "") + SqlFunc.IsNull(e.CWC_NAME, "")).Contains(condition))
                    .OrderBy((r, a, e, p) => a.CITEM_NO, OrderByType.Asc)
                    .Select((r, a, e, p) => new
                    {
                        r.CID,
                        a.CITEM_NAME,
                        e.CWC_NAME,
                        r.CVERSION,
                        r.CSTATUS,
                        r.CDATETIME_CREATED,
                        p.CPROCESS_NAME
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
        /// 获取产品配方参数
        /// </summary>
        /// <param name="id">产品配方ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecipeItem(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT_LINK, TBL_SYS_DICTIONARY>((a, b) => new object[] {
                    JoinType.Left, a.CRI_DATA_TYPE == b.CDIC_CODE&&b.CPARENT=="SFC_FR_DATA_TYPE" })
                    .Where((a, b) => a.CSTATE == "A" && a.CR_PRODUCT_ID == id)
                    .OrderBy((a, b) => a.CSEQ, OrderByType.Asc)
                    .Select((a, b) => new TBL_SFC_RECIPE_PRODUCT_LINK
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
        /// 更新产品配方参数
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateRecipeItem(List<TBL_SFC_RECIPE_PRODUCT_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择产品配方";
                    return rst;
                }
                List<TBL_SFC_RECIPE_PRODUCT_LINK> datas = new List<TBL_SFC_RECIPE_PRODUCT_LINK>();
                long cid = list[0].CR_PRODUCT_ID;
                TBL_SFC_RECIPE_PRODUCT product = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT>().Where(a => a.CID == cid).FirstAsync();
                if (product == null)
                {
                    rst.Success = false;
                    rst.Content = "产品配方ID在系统不存在";
                    return rst;
                }
                if (product.CSTATUS == 0)
                {
                    //待审核状态，直接更新
                    foreach (var item in list)
                    {
                        TBL_SFC_RECIPE_PRODUCT_LINK model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT_LINK>().Where(a => a.CID == item.CID).FirstAsync();
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = "产品配方ID在系统不存在";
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
                    var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT_LINK>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "保存失败！";
                        return rst;
                    }
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT>().SetColumns(it => new TBL_SFC_RECIPE_PRODUCT() { CUSER_MODIFIED = user, CDATETIME_MODIFIED = dt }).Where(a => a.CID == cid).ExecuteCommand();
                }
                else
                {
                    //新增一个版本
                    TBL_SFC_RECIPE_PRODUCT productNew = product;
                    productNew.CID = YitIdHelper.NextId();
                    productNew.CUSER_CREATED = user;
                    productNew.CDATETIME_CREATED = dt;
                    productNew.CVERSION = product.CVERSION + 1;
                    productNew.CSTATUS = 0;
                    foreach (var item in list)
                    {
                        TBL_SFC_RECIPE_PRODUCT_LINK model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT_LINK>().Where(a => a.CID == item.CID).FirstAsync();
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = "产品配方ID在系统不存在";
                            return rst;
                        }
                        TBL_SFC_RECIPE_PRODUCT_LINK modelNew = model;
                        modelNew.CID = YitIdHelper.NextId();
                        modelNew.CR_PRODUCT_ID = productNew.CID;
                        modelNew.CUSER_CREATED = user;
                        modelNew.CDATETIME_CREATED = dt;
                        modelNew.CREAL_VALUE = item.CREAL_VALUE;
                        modelNew.CREMARK = item.CREMARK;
                        modelNew.CMIN_VALUE = item.CMIN_VALUE;
                        modelNew.CMAX_VALUE = item.CMAX_VALUE;
                        datas.Add(modelNew);
                    }
                    //更新原来的数据：禁用
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT>().SetColumns(it => new TBL_SFC_RECIPE_PRODUCT() { CSTATE = "D", CUSER_MODIFIED = user, CDATETIME_MODIFIED = dt }).Where(a => a.CID == cid).ExecuteCommand();
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT_LINK>().SetColumns(it => new TBL_SFC_RECIPE_PRODUCT_LINK() { CSTATE = "D", CUSER_MODIFIED = user, CDATETIME_MODIFIED = dt }).Where(a => a.CR_PRODUCT_ID == cid).ExecuteCommand();
                    //新增
                    var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_PRODUCT>(productNew).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "产品配方保存失败！";
                        return rst;
                    }
                    var result2 = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_PRODUCT_LINK>(datas).ExecuteCommand();
                    if (result2 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "产品配方参数保存失败！";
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
        /// 获取待审核产品配方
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
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT, TBL_BD_ITEM, TBL_BD_WC, TBL_SYS_USER, TBL_SYS_USER>((r, a, e, u, w) => new object[] {
                    JoinType.Inner, a.CID==r.CITEM_ID ,JoinType.Inner, r.CSU_ID==e.CID, JoinType.Left, r.CUSER_MODIFIED==u.CUSER_NAME, JoinType.Left, r.CUSER_CREATED==w.CUSER_NAME })
                    .Where((r, a, e, u, w) => r.CSTATE == "A" && r.CSTATUS == 0)
                    .WhereIF(condition != "", (r, a, e) => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(e.CWC_NO, "") + SqlFunc.IsNull(e.CWC_NAME, "")).Contains(condition))
                    .OrderBy((r, a, e, u, w) => a.CITEM_NO, OrderByType.Asc)
                    .Select((r, a, e, u, w) => new
                    {
                        r.CID,
                        a.CITEM_NAME,
                        r.CVERSION,
                        e.CWC_NAME,
                        r.CDATETIME_CREATED,
                        CDISPLAY_NAME = SqlFunc.IIF(u.CDISPLAY_NAME == null, w.CDISPLAY_NAME, u.CDISPLAY_NAME),
                        r.CDATETIME_MODIFIED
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
        /// 审核产品配方
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AuditRecipe(List<TBL_SFC_RECIPE_PRODUCT> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择产品配方";
                    return rst;
                }
                List<TBL_SFC_RECIPE_PRODUCT> datas = new List<TBL_SFC_RECIPE_PRODUCT>();
                List<TBL_SFC_RECIPE_PRODUCT> oldDatas = new List<TBL_SFC_RECIPE_PRODUCT>();
                foreach (var item in list)
                {
                    TBL_SFC_RECIPE_PRODUCT model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT>().Where(a => a.CID == item.CID).FirstAsync();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "产品配方ID在系统不存在";
                        return rst;
                    }
                    if (model.CSTATUS == 0)
                    {
                        model.CAUDIT_USER = user;
                        model.CAUDIT_TIME = dt;
                        model.CSTATUS = item.CSTATUS;
                        model.CAUDIT_DESC = item.CAUDIT_DESC;
                        datas.Add(model);

                        List<TBL_SFC_RECIPE_PRODUCT> productList = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT>()
                            .Where(a => a.CSTATUS == 1 && a.CITEM_ID == model.CITEM_ID && a.CSU_ID == model.CSU_ID).ToListAsync();

                        foreach (var item1 in productList)
                        {
                            item1.CSTATUS = 3;
                            oldDatas.Add(item1);
                        }
                    }
                }
                if (oldDatas.Count > 0)
                {
                    //之前已审核通过的数据全部失效
                    DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT>(oldDatas).ExecuteCommand();
                }
                var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT>(datas).ExecuteCommand();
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


        [HttpGet]
        public async Task<FunctionResult> GetEqment(string code)
        {
            FunctionResult rst = new FunctionResult();

            rst.Datas = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(a => a.CWC_TYPE == 6496680197029893).ToListAsync();

            return rst;
        }
        [HttpGet]
        public async Task<FunctionResult> GetProduct(string code)
        {
            FunctionResult rst = new FunctionResult();

            rst.Datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .Where(a => a.CSTATE == "A")
                .WhereIF(!string.IsNullOrEmpty(code), a => a.CITEM_NAME.Contains(code) || a.CITEM_NO.Contains(code)).ToPageListAsync(1, 100);

            return rst;
        }
        /// <summary>
        /// 获取设备的产品配方
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="cpId">产品ID</param>
        /// <param name="processId">工序ID</param>
        /// <param name="applyNo">不合格品单号</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemPfAll(long id, long cpId, long processId,string applyNo)
        {
            FunctionResult rst = new FunctionResult();

            var eqe = await DBProvider.MainDB.Queryable<TBL_BD_WC>().FirstAsync(a => a.CWC_NAME.Contains("VCP") && a.CID == id);//获取当前设备是否属于VCP
            if (eqe != null) {
                var eqemodel = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT, TBL_BD_WC,TBL_BD_ITEM>(
                    (a,b,c)=>new JoinQueryInfos(JoinType.Inner,a.CSU_ID==b.CID,JoinType.Inner,a.CITEM_ID==c.CID))
                    .Where((a, b, c) => a.CSTATUS == 1 &&a.CPROCESS_ID==processId&& a.CITEM_ID == cpId &&b.CWC_NAME.Contains("VCP") &&a.CSU_ID!=id&&  SqlFunc.DateDiff(DateType.Day, a.CDATETIME_CREATED, DateTime.Now) <16).Select((a,b,c)=>new TBL_SFC_RECIPE_PRODUCT { 
                    CID=SqlFunc.GetSelfAndAutoFill(a.CID),
                    CWC_NAME=b.CWC_NAME,
                    ITEM_NO=c.CITEM_NO
                    }).ToListAsync();
                if (eqemodel.Count > 0) {
                    var eqes = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT>().FirstAsync(a=>a.CSTATUS == 1 && a.CPROCESS_ID == processId && a.CITEM_ID == cpId && a.CSU_ID==id);
                    if (eqes == null)
                    {
                        var s = eqemodel.Where(a => a.CSU_ID != id).ToList();
                        rst.Content = $"此料号此工艺已在{s[0].CWC_NAME}有配方，只能在{s[0].CWC_NAME}生产，请于{s[0].CDATETIME_CREATED.AddDays(15).Date.ToString("yyyy-MM-dd")}后再创建；";
                        rst.Success = false;
                        return rst;
                    }
                }
            }


            var model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CSU_ID == id && a.CSTATUS == 1).OrderBy(a => a.CVERSION, OrderByType.Desc).ToPageListAsync(1, 1);
            if (model.Count == 0)
            {
                rst.Content = "当前设备没有可执行配方,请先维护配方";
                rst.Success = false;
                return rst;
            }
            var models = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT_LINK, TBL_SFC_RECIPE_ITEM>((a, b) => new object[] {
                JoinType.Inner, a.CRI_NO==b.CRI_NO})
                .Where((a, b) => a.CSU_R_ID == model[0].CID)
                .Select((a, b) => new TBL_SFC_RECIPE_SMART_UNIT_LINK
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CIS_EDIT = b.CIS_EDIT,
                    CLIST_SOURCE = b.CLIST_SOURCE
                })
                .ToListAsync();
            var data = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().FirstAsync(x => x.CID == cpId);//产品
            //获取产品参数
            List<VW_MI_PROCESS_GENERAL> paramDatas = await DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL>().Where(a => a.CITEM_NO == data.CITEM_NO).ToListAsync();

            var modelss = new List<VW_MI_PROCESS_GENERAL>();
            Regex specialFormatRegex = new Regex(@"^\[MI:[A-Za-z0-9$]+\]$");
            // 正则表达式匹配数字格式（如 1.1）
            Regex numberFormatRegex = new Regex(@"^\d+(\.\d+)?$");

            //var cs1 = new List<TBL_SFC_RECIPE_PRODUCT>();
            //var cs2 = new List<TBL_SFC_RECIPE_PRODUCT_LINK>();

            //foreach (var item in models)
            //{
            //    if (specialFormatRegex.IsMatch(item.CSTANDARD_VALUE))
            //    {
            //        // 去掉方括号
            //        string trimmedInput = item.CSTANDARD_VALUE.Trim('[', ']');
            //        // 按分隔符分割
            //        string[] parts = trimmedInput.Split(new char[] { ':', '$' });

            //        var newdata = await DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL>().Where(a => a.CPROCESS_NO == parts[1] && a.CPARAM_NO == parts[2] && a.CITEM_NO == data.CITEM_NO)
            //                     .ToListAsync();

            //        foreach (var ite in newdata) modelss.Add(ite);


            //    }
            //}

            // 将 modelss 转换为字典，优化查找性能
            //var modelssDict = modelss
            //    .GroupBy(x => new { x.CITEM_NO, x.CPROCESS_NO, x.CPARAM_NO })
            //    .ToDictionary(
            //        g => g.Key,
            //        g => g.First()
            //    );

            // 批量插入的列表
            var cs1 = new List<TBL_SFC_RECIPE_PRODUCT>();
            var cs2 = new List<TBL_SFC_RECIPE_PRODUCT_LINK>();
            foreach (var item in models)
            {
                //var s = "";
                //if (specialFormatRegex.IsMatch(item.CSTANDARD_VALUE))
                //{
                //    // 去掉方括号并分割字符串
                //    string trimmedInput = item.CSTANDARD_VALUE.Trim('[', ']');
                //    string[] parts = trimmedInput.Split(new char[] { ':', '$' });

                //    // 使用字典查找
                //    var key = new { CITEM_NO = data.CITEM_NO, CPROCESS_NO = parts[1], CPARAM_NO = parts[2] };
                //    if (!modelssDict.TryGetValue(key, out var ss))
                //    {
                //        //rst.msg = $"产品编码为:{data.CITEM_NO} 工序名称{parts[1]} 编码为{parts[2]} 不存在";
                //        continue;
                //    }
                //    s = ss.CPARAM_VALUE;
                //}
                //else if (numberFormatRegex.IsMatch(item.CSTANDARD_VALUE))
                //{

                //    s = item.CSTANDARD_VALUE;
                //}
                //else
                //{
                //    s = item.CSTANDARD_VALUE;

                //}

                string formula = GetCaculateValue(new PARAM_MODEL
                {
                    CITEM_ID = data.CID,
                    CITEM_NO = data.CITEM_NO,
                    CSU_R_ID = model[0].CID,
                    CRI_NO = item.CRI_NO,
                    CEXPRESSION = item.CSTANDARD_VALUE,
                    MI_DATAS = paramDatas,
                    CMO_LOT = applyNo
                });

                var insertData = new TBL_SFC_RECIPE_PRODUCT_LINK
                {
                    CRI_NO = item.CRI_NO,
                    CRI_NAME = item.CRI_NAME,
                    CSTANDARD_VALUE = formula,
                    CREAL_VALUE = formula,
                    CRI_DESC = item.CRI_DESC,
                    CMIN_VALUE = item.CMIN_VALUE,
                    CMAX_VALUE = item.CMAX_VALUE,
                    CMIN_TOLERANCE = item.CMIN_TOLERANCE,
                    CMAX_TOLERANCE = item.CMAX_TOLERANCE,
                    CITEM_ID = cpId,
                    CSU_R_ID = model[0].CID,
                    CSU_ID = id,
                    CIS_EDIT = item.CIS_EDIT,
                    CLIST_SOURCE = item.CLIST_SOURCE,
                };
                cs2.Add(insertData);
            }


            rst.Datas = cs2;
            return rst;


        }
        /// <summary>
        /// 新增产品配方
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddProduc(List<TBL_SFC_RECIPE_PRODUCT_LINK> model)
        {
            FunctionResult rst = new FunctionResult();
            string user = CurrentUserName;
            DateTime dt = DateTime.Now;
            if (model[0].CIS_CONFIRM == 0)
            {
                if (DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT>().Where(a => a.CITEM_ID == model[0].CITEM_ID && a.CSU_ID == model[0].CSU_ID).Any())
                {
                    rst.Content = "此料号配方已存在，是否更新";
                    rst.Success = true;
                    return rst;
                }
            }
            var insert = new TBL_SFC_RECIPE_PRODUCT
            {
                CUSER_CREATED = user,
                CDATETIME_CREATED = dt,
                CITEM_ID = model[0].CITEM_ID,
                CSU_R_ID = model[0].CSU_R_ID,
                CSU_ID = model[0].CSU_ID,
                CPROCESS_ID = model[0].CPROCESS_ID,
                CSTATUS = 0
            };
            int cseq = 1;
            foreach (var item in model)
            {
                item.CR_PRODUCT_ID = insert.CID;
                item.CSEQ = cseq;
                cseq++;
            }
            try
            {
                await DBProvider.MainDB.BeginTranAsync();
                //之前数据全部失效
                await DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT>().SetColumns(a => a.CSTATUS == 3)
                    .Where(a => a.CITEM_ID == model[0].CITEM_ID && a.CSU_ID == model[0].CSU_ID)
                    .ExecuteCommandAsync();
                // 批量插入                                                                                                                                                                                                                        
                await DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_PRODUCT>(insert).ExecuteCommandAsync();
                // 批量更新
                await DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_PRODUCT_LINK>(model).ExecuteCommandAsync();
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
                var model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT_LINK, TBL_SFC_RECIPE_PRODUCT>((a, b) => new object[] {
                JoinType.Inner, a.CR_PRODUCT_ID==b.CID})
                    .Where((a, b) => a.CID == id)
                    .Select((a, b) => new
                    {
                        a.CRI_NO,
                        b.CSU_ID,
                        b.CPROCESS_ID,
                        b.CITEM_ID
                    }).FirstAsync();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "ID在系统不存在";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_PRODUCT_LINK, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SFC_RECIPE_PRODUCT>((a, b, c, d) => new object[] {
                    JoinType.Left, a.CRI_DATA_TYPE == b.CDIC_CODE&&b.CPARENT=="SFC_FR_DATA_TYPE", JoinType.Left,a.CUSER_CREATED==c.CUSER_NAME, JoinType.Inner,a.CR_PRODUCT_ID==d.CID })
                    .Where((a, b, c, d) => d.CSU_ID == model.CSU_ID && d.CPROCESS_ID == model.CPROCESS_ID && d.CITEM_ID == model.CITEM_ID && a.CRI_NO == model.CRI_NO)
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .Select((a, b, c) => new TBL_SFC_RECIPE_PRODUCT_LINK
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CRI_DATA_TYPE_NAME = b.CDIC_NAME,
                        CUSER_NAME = c.CDISPLAY_NAME,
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
        /// 通过其中一个配方，计算其他配方值
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="cpId">产品ID</param>
        /// <param name="riNo">配方参数编码</param>
        /// <param name="riValue">配方值</param>
        /// <param name="applyNo">不合格品单号</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> ComputedRecipeValue(long id, long cpId, string riNo, string riValue, string applyNo)
        {
            FunctionResult rst = new FunctionResult();

            var model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CSU_ID == id && a.CSTATUS == 1).OrderBy(a => a.CVERSION, OrderByType.Desc).ToPageListAsync(1, 1);
            if (model.Count == 0)
            {
                rst.msg = "当前设备没有可执行配方,请先维护配方";
                rst.Success = false;
                return rst;
            }
            if (applyNo == null)
            {
                applyNo = "";
            }
            var data = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().FirstAsync(x => x.CID == cpId);//产品
            var p2 = new SugarParameter("@itemId", data.CID);
            var p3 = new SugarParameter("@lot", applyNo);
            var p4 = new SugarParameter("@itemNo", data.CITEM_NO);
            var p5 = new SugarParameter("@suRecipeId", model[0].CID);
            var p6 = new SugarParameter("@riNo", riNo);
            var p7 = new SugarParameter("@riValue", riValue);
            var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_RECIPE_COMPUTED", p2, p3, p4, p5, p6, p7);
            rst.Datas = datas;
            return rst;
        }
        public string GetCaculateValue(PARAM_MODEL model)
        {
            string formula = model.CEXPRESSION;
            MatchCollection matches = Regex.Matches(model.CEXPRESSION, @"\[(.*?)\]");
            if (matches != null)
            {
                foreach (System.Text.RegularExpressions.Match mchi in matches)
                {
                    string itemkey = mchi.Groups[1].Value;
                    if (itemkey.Contains(":"))
                    {
                        var spl = itemkey.Split(':');
                        if (spl[0].ToString().ToUpper() == "MI" && spl.Length > 1 && model.MI_DATAS != null)
                        {
                            //MI参数
                            var parts = spl[1].Split('$');
                            VW_MI_PROCESS_GENERAL data = model.MI_DATAS.Where(a => a.CPROCESS_NO == parts[0] && a.CPARAM_NO == parts[1]).FirstOrDefault();
                            if (data != null)
                            {
                                formula = formula.Replace($"[{itemkey}]", data.CPARAM_VALUE);
                            }
                        }
                        else if (spl[0].ToString().ToUpper() == "SP")
                        {
                            //存储过程
                            var p2 = new SugarParameter("@itemId", model.CITEM_ID);
                            var p3 = new SugarParameter("@lot", model.CMO_LOT);
                            var p4 = new SugarParameter("@itemNo", model.CITEM_NO);
                            var p5 = new SugarParameter("@suRecipeId", model.CSU_R_ID);
                            var p6 = new SugarParameter("@riNo", model.CRI_NO);
                            var p7 = new SugarParameter("@param", spl[1].ToString().Trim());
                            var prst = new SugarParameter("@result", "", true);
                            var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_RECIPE_VALUE", p2, p3, p4, p5, p6, p7, prst);
                            if (prst.Value != DBNull.Value)
                            {
                                formula = prst.Value.ToString();
                            }
                        }
                    }
                }
            }
            var temp = EvaluateExpression(formula);
            if (temp != null)
            {
                formula = temp.ToString();
            }
            return formula;
        }
        /// <summary>
        /// 计算表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        static object EvaluateExpression(string expression)
        {
            try
            {
                DataTable table = new DataTable();
                return table.Compute(expression, string.Empty);
            }
            catch (Exception ex)
            {
                return expression;
            }
        }
    }
}
