using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Consul;
using Microsoft.AspNetCore.Mvc;
using Spire.Doc.Documents;
using SqlSugar;
using System.ComponentModel;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SFC.Recipe
{
    [Route("api/sfc/recipe/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC.RECIPE")]
    public class RecipeItemController : BaseRepository<TBL_SFC_RECIPE_ITEM>
    {
        public RecipeItemController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            //IFSDB = DBProvider.GetDB("IFS");
        }

        /// <summary>
        /// 获取所有过数工序
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPorcessDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                condition = condition.Trim();
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(a => a.CSTATE == "A" && (SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NO, "")).Contains(condition)).ToListAsync();
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取配方项目列表
        /// </summary>
        /// <param name="condition">关键词</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecipeItemList(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM, TBL_SYS_DICTIONARY>((a, b) => new object[] {
                    JoinType.Left, a.CRI_DATA_TYPE == b.CDIC_CODE&&b.CPARENT=="SFC_FR_DATA_TYPE" })
                    .Where((a, b) => (SqlFunc.IsNull(a.CRI_NO, "") + SqlFunc.IsNull(a.CRI_NAME, "") + SqlFunc.IsNull(a.CRI_DESC, "")).Contains(condition))
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, SqlSugar.OrderByType.Desc)
                    .Select((a, b) => new TBL_SFC_RECIPE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CRI_DATA_TYPE_NAME = b.CDIC_NAME,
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
        /// 新增配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddRecipeItem(TBL_SFC_RECIPE_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                model.CID = YitIdHelper.NextId();

                model.CDATETIME_CREATED = DateTime.Now;
                var s = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().FirstAsync(A => A.CUSER_NAME == CurrentUserName);
                model.CUSER_CREATED = s.CDISPLAY_NAME;

                var data = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM>().Where(x => x.CRI_NO == model.CRI_NO || x.CRI_NAME == model.CRI_NAME).FirstAsync();
                if (data != null)
                {
                    rst.Success = false;
                    rst.Content = $"{model.CRI_NO}编码已经存在，不允许重复添加！";
                    return rst;
                }
                var result = await DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_ITEM>(model).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "插入数据库失败！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "新增成功！";
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 导入配方项目
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ImportRecipeItem(List<TBL_SFC_RECIPE_ITEM> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var model in list)
                {
                    model.CID = YitIdHelper.NextId();
                    model.CDATETIME_CREATED = DateTime.Now;
                    model.CUSER_CREATED = CurrentUserName;
                    if (model.CRI_DATA_TYPE.Trim() == "数字类型")
                    {
                        model.CRI_DATA_TYPE = "SFDT_NUMB";
                    }
                    else if (model.CRI_DATA_TYPE.Trim() == "文本类型")
                    {
                        model.CRI_DATA_TYPE = "SFDT_TEXT";
                    }
                    var data = DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM>().Where(x => x.CRI_NO == model.CRI_NO).First();
                    if (data != null)
                    {
                        rst.Success = false;
                        rst.Content = $"{model.CRI_NO}编码已经存在，不允许重复导入！";
                        return rst;
                    }
                }
                var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_ITEM>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "插入数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "导入成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateRecipeItem(TBL_SFC_RECIPE_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM>().Where(x => x.CID == model.CID).First();
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "在系统中找不到此条数据！";
                    return rst;
                }
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_ITEM>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新到数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 删除配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult DeleteRecipeItem(TBL_SFC_RECIPE_ITEM model)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_SFC_RECIPE_ITEM entity = DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM>().Where(a => a.CID == model.CID).First();
                if (entity == null)
                {
                    functionResult.Success = false;
                    functionResult.Content = "删除失败，配方ID在系统不存在！";
                    return functionResult;
                }
                var result = DBProvider.MainDB.Deleteable<TBL_SFC_RECIPE_ITEM>(model).ExecuteCommand();
                if (result < 1)
                {
                    functionResult.Success = false;
                    functionResult.Content = "删除失败！";
                    return functionResult;
                }
                functionResult.Success = true;
                functionResult.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 获取MI参数
        /// </summary>
        /// <param name="process"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetMIData(string process, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL_INFO>()
                    .Where(a => a.CPROCESS_NO == process)
                    .WhereIF(condition != "", a => (a.CPARAM_NO + a.CPARAM_NAME).Contains(condition))
                    .ToListAsync();
                rst.Content = "查询成功";
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Content = ex.Message;
                rst.Success = false;
                return rst;
            }
            return rst;
        }

        /// <summary>
        /// 获取设备关联配方项目
        /// </summary>
        /// <param name="wcId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDeviceRecipeItem(long wcId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM_DEVICE, TBL_SFC_RECIPE_ITEM, TBL_SYS_DICTIONARY>
                    ((a, b, c) => new object[] {
                        JoinType.Left, a.CRI_ID == b.CID,
                        JoinType.Left, b.CRI_DATA_TYPE == c.CDIC_CODE&&c.CPARENT=="SFC_FR_DATA_TYPE"  })
                  .Where((a, b, c) => a.CWC_ID == wcId)
                  .OrderBy((a, b, c) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                  .Select((a, b, c) => new TBL_SFC_RECIPE_ITEM
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(b.CID),
                      CRI_DATA_TYPE_NAME = c.CDIC_NAME,
                  }).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
                rst.Content = "";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 新增设备配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddDeviceRecipeItem(RECIPE_ITEM_DECIVE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (model.DeviceDatas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择设备";
                    return rst;
                }
                if (model.RecipeItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择配方参数";
                    return rst;
                }
                List<TBL_SFC_RECIPE_ITEM_DEVICE> list = new List<TBL_SFC_RECIPE_ITEM_DEVICE>();
                foreach (var device in model.DeviceDatas)
                {
                    foreach (var item in model.RecipeItems)
                    {
                        if (!await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM_DEVICE>().Where(a => a.CWC_ID == device.CID && a.CRI_ID == item.CID).AnyAsync())
                        {
                            TBL_SFC_RECIPE_ITEM_DEVICE data = new TBL_SFC_RECIPE_ITEM_DEVICE();
                            data.CWC_ID = device.CID;
                            data.CRI_ID = item.CID;
                            list.Add(data);
                        }
                    }
                }
                var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_ITEM_DEVICE>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 移除设备配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteDeviceRecipeItem(RECIPE_ITEM_DECIVE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (model.DeviceDatas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择设备";
                    return rst;
                }
                if (model.RecipeItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择配方参数";
                    return rst;
                }
                List<TBL_SFC_RECIPE_ITEM_DEVICE> list = new List<TBL_SFC_RECIPE_ITEM_DEVICE>();
                foreach (var device in model.DeviceDatas)
                {
                    foreach (var item in model.RecipeItems)
                    {
                        TBL_SFC_RECIPE_ITEM_DEVICE data = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM_DEVICE>().Where(a => a.CWC_ID == device.CID && a.CRI_ID == item.CID).FirstAsync();
                        if (data != null)
                        {
                            list.Add(data);
                        }
                    }
                }
                var result = DBProvider.MainDB.Deleteable<TBL_SFC_RECIPE_ITEM_DEVICE>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "移除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 复制设备配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> CopyDeviceRecipeItem(RECIPE_ITEM_DECIVE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (model.DeviceDatas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择设备";
                    return rst;
                }
                if (model.CopyDeviceId == null)
                {
                    rst.Success = false;
                    rst.Content = "请先选择复制的设备";
                    return rst;
                }
                List<TBL_SFC_RECIPE_ITEM_DEVICE> list = new List<TBL_SFC_RECIPE_ITEM_DEVICE>();
                List<TBL_SFC_RECIPE_ITEM_DEVICE> datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM_DEVICE>().Where(a => a.CWC_ID == model.CopyDeviceId).ToListAsync();
                //if (datas == null || datas.Count == 0)
                //{
                //    rst.Success = false;
                //    rst.Content = "复制设备还未关联配方参数";
                //    return rst;
                //}
                foreach (var device in model.DeviceDatas)
                {
                    await DBProvider.MainDB.Deleteable<TBL_SFC_RECIPE_ITEM_DEVICE>().Where(a => a.CWC_ID == device.CID).ExecuteCommandAsync();
                    foreach (var item in datas)
                    {
                        TBL_SFC_RECIPE_ITEM_DEVICE data = new TBL_SFC_RECIPE_ITEM_DEVICE();
                        data.CWC_ID = device.CID;
                        data.CRI_ID = item.CRI_ID;
                        list.Add(data);
                    }
                }
                if (list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_ITEM_DEVICE>(list).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "新增数据失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "复制成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 设备
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSmartUnitDatas(string condition)
        {
            var fr = new FunctionResult();
            try
            {
                var list1 = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "EQUIPMENT"
                    && (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                        .Select((a, b) => new TBL_BD_WC
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_TYPE_NAME = b.CDIC_NAME
                        })
                    .ToListAsync();
                fr.Datas = list1.OrderBy(t => t.CSEQ).ToList();
                fr.Content = "操作成功";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }
        /// <summary>
        /// 设备配方
        /// </summary>
        /// <param name="wcId">设备ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSmartUnitRecipe(long wcId)
        {
            var fr = new FunctionResult();
            try
            {
                List<TBL_SFC_RECIPE_SMART_UNIT> datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CUSER_CREATED==b.CUSER_NAME, JoinType.Left, a.CAUDIT_USER==c.CUSER_NAME, JoinType.Left, a.CSU_ID==d.CID})
                    .Where(a => a.CSTATE == "A" && a.CSU_ID == wcId)
                    .Select((a, b, c, d) => new TBL_SFC_RECIPE_SMART_UNIT
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CAUDIT_USER_NAME = c.CDISPLAY_NAME,
                        CUSER_CREATED_NAME = b.CDISPLAY_NAME,
                        CSU_NAME = d.CWC_NAME
                    }).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .ToListAsync();
                fr.Datas = datas;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }
        /// <summary>
        /// 智能单元类配方参数
        /// </summary>
        /// <param name="surId">智能单元类配方ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSmartUnitRecipeItem(long surId)
        {
            var fr = new FunctionResult();
            try
            {
                //如果是智能单元类，才会查询智能单元类下面所有设备的配方
                List<TBL_SFC_RECIPE_SMART_UNIT_LINK> datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT_LINK, TBL_SYS_DICTIONARY>((a, b) => new object[] {
                    JoinType.Left, a.CRI_DATA_TYPE == b.CDIC_CODE&&b.CPARENT=="SFC_FR_DATA_TYPE" })
                    .Where((a, b) => a.CSU_R_ID == surId)
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, OrderByType.Asc)
                    .Select((a, b) => new TBL_SFC_RECIPE_SMART_UNIT_LINK
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CRI_DATA_TYPE_NAME = b.CDIC_NAME,
                    }).ToListAsync();
                fr.Datas = datas;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }
        /// <summary>
        /// 新增智能单元类配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddSmartUnitRecipeItem(RECIPE_ITEM_SMART_UNIT model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (model.CRI_LIST.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先配方参数";
                    return rst;
                }
                //TBL_BD_WC wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(a => a.CID == model.CWC_ID && a.CWC_TYPE == 6496679334576133).FirstAsync();
                //if (wc == null)
                //{
                //    rst.Success = false;
                //    rst.Content = "请选择智能单元类";
                //    return rst;
                //}
                TBL_SFC_RECIPE_SMART_UNIT su = new TBL_SFC_RECIPE_SMART_UNIT();
                su.CSU_ID = model.CWC_ID;
                su.CSTATUS = model.STATUS;//待审核
                su.CUSER_CREATED = user;
                su.CDATETIME_CREATED = dt;
                List<TBL_SFC_RECIPE_SMART_UNIT> list = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CSU_ID == model.CWC_ID).ToListAsync();
                if (list != null && list.Count > 0)
                {
                    su.CVERSION = list.Count + 1;
                }
                else
                {
                    su.CVERSION = 1;
                }
                List<TBL_SFC_RECIPE_SMART_UNIT_LINK> datas = new List<TBL_SFC_RECIPE_SMART_UNIT_LINK>();
                List<TBL_SYS_DICTIONARY> dicList = DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>().ToList();
                foreach (var item in model.CRI_LIST)
                {
                    //TBL_SFC_RECIPE_ITEM ri = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_ITEM>().Where(a => a.CID == item.CID).FirstAsync();
                    //if (ri != null)
                    //{
                    TBL_SFC_RECIPE_SMART_UNIT_LINK dtl = new TBL_SFC_RECIPE_SMART_UNIT_LINK();
                    dtl.CSU_R_ID = su.CID;
                    dtl.CRI_ID = item.CID;
                    dtl.CRI_NO = item.CRI_NO;
                    dtl.CRI_NAME = item.CRI_NAME;
                    dtl.CRI_DESC = item.CRI_DESC;
                    if (string.IsNullOrEmpty(item.CRI_DATA_TYPE))
                    {
                        TBL_SYS_DICTIONARY dicModel = dicList.Where(a => a.CDIC_NAME == item.CRI_DATA_TYPE_NAME).FirstOrDefault();
                        dtl.CRI_DATA_TYPE = dicModel != null ? dicModel.CDIC_CODE : "";
                    }
                    else
                    {
                        dtl.CRI_DATA_TYPE = item.CRI_DATA_TYPE;
                    }
                    dtl.CRI_DATA_UNIT = item.CRI_DATA_UNIT;
                    dtl.CRI_TYPE = item.CRI_TYPE;
                    dtl.CVALUE_TYPE = item.CVALUE_TYPE;
                    dtl.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    dtl.CMAX_TOLERANCE = item.CMAX_TOLERANCE;
                    dtl.CMIN_TOLERANCE = item.CMIN_TOLERANCE;
                    dtl.CMAX_VALUE = item.CMAX_VALUE;
                    dtl.CMIN_VALUE = item.CMIN_VALUE;
                    dtl.CREMARK = item.CREMARK;
                    dtl.CSEQ = item.CSEQ;
                    datas.Add(dtl);
                    //}
                }
                var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_SMART_UNIT>(su).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增配方失败！";
                    return rst;
                }
                result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_SMART_UNIT_LINK>(datas).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增配方明细失败！";
                    return rst;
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
        /// 批量生成设备的产品配方
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("{id}")]
        public async Task<FunctionResult> UpdateItemPfAll(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CSU_ID == id && a.CSTATUS == 1).OrderBy(a => a.CVERSION, OrderByType.Desc).ToPageListAsync(1, 1);
                if (model.Count == 0)
                {
                    rst.msg = "当前设备没有可执行配方,请先维护配方";
                    rst.Success = false;
                    return rst;

                }
                //参数编码
                var data = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID > 0).Select(x => new { x.CITEM_NO, x.CID }).ToListAsync();//产品
                var models = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT_LINK>().Where(a => a.CSU_R_ID == model[0].CID).ToListAsync();
                var modelss = new List<VW_MI_PROCESS_GENERAL>();
                Regex specialFormatRegex = new Regex(@"^\[MI:[A-Za-z0-9$]+\]$");
                // 正则表达式匹配数字格式（如 1.1）
                Regex numberFormatRegex = new Regex(@"^\d+(\.\d+)?$");

                //var cs1 = new List<TBL_SFC_RECIPE_PRODUCT>();
                //var cs2 = new List<TBL_SFC_RECIPE_PRODUCT_LINK>();

                foreach (var item in models)
                {
                    if (specialFormatRegex.IsMatch(item.CSTANDARD_VALUE))
                    {
                        // 去掉方括号
                        string trimmedInput = item.CSTANDARD_VALUE.Trim('[', ']');
                        // 按分隔符分割
                        string[] parts = trimmedInput.Split(new char[] { ':', '$' });

                        int pageSize = 40000; // 每页 1000 条
                        int pageIndex = 1;
                        int totalCount = 0;

                        do
                        {
                            var newdata = DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL>().Where(a => a.CPROCESS_NO == parts[1] && a.CPARAM_NO == parts[2])
                                         .ToPageList(pageIndex, pageSize, ref totalCount);

                            // 处理当前页的数据
                            foreach (var it in newdata)
                            {
                                modelss.Add(it);
                            }

                            pageIndex++;
                        } while (pageIndex <= (totalCount / pageSize) + 1);
                    }
                }

                // 将 modelss 转换为字典，优化查找性能
                var modelssDict = modelss
                    .GroupBy(x => new { x.CITEM_NO, x.CPROCESS_NO, x.CPARAM_NO })
                    .ToDictionary(
                        g => g.Key,
                        g => g.First()
                    );

                // 批量插入的列表
                var cs1 = new List<TBL_SFC_RECIPE_PRODUCT>();
                var cs2 = new List<TBL_SFC_RECIPE_PRODUCT_LINK>();

                foreach (var items in data)
                {
                    var abc = 0;
                    var insert = new TBL_SFC_RECIPE_PRODUCT
                    {
                        CITEM_ID = items.CID,
                        CSU_R_ID = model[0].CID,
                        CSU_ID = id,
                        CSTATUS = 0
                    };


                    foreach (var item in models)
                    {
                        var s = "";
                        if (specialFormatRegex.IsMatch(item.CSTANDARD_VALUE))
                        {
                            // 去掉方括号并分割字符串
                            string trimmedInput = item.CSTANDARD_VALUE.Trim('[', ']');
                            string[] parts = trimmedInput.Split(new char[] { ':', '$' });

                            // 使用字典查找
                            var key = new { CITEM_NO = items.CITEM_NO, CPROCESS_NO = parts[1], CPARAM_NO = parts[2] };
                            if (!modelssDict.TryGetValue(key, out var ss))
                            {
                                rst.msg = $"产品编码为:{items.CITEM_NO} 工序名称{parts[1]} 编码为{parts[2]} 不存在";
                                continue;
                            }
                            s = ss.CPARAM_VALUE;
                        } else if (numberFormatRegex.IsMatch(item.CSTANDARD_VALUE)) {

                            s = item.CSTANDARD_VALUE;
                        }
                        else
                        {
                            s = item.CSTANDARD_VALUE;

                        }

                            abc = 1;
                        var insertData = new TBL_SFC_RECIPE_PRODUCT_LINK
                        {
                            CR_PRODUCT_ID = insert.CID,
                            CRI_NO = item.CRI_NO,
                            CRI_NAME = item.CRI_NAME,
                            CSTANDARD_VALUE = s,
                            CREAL_VALUE = s,
                            CRI_DESC = item.CRI_DESC,
                            CMIN_VALUE = item.CMIN_VALUE,
                            CMAX_VALUE = item.CMAX_VALUE,
                            CMIN_TOLERANCE = item.CMIN_TOLERANCE,
                            CMAX_TOLERANCE = item.CMAX_TOLERANCE
                        };
                        cs2.Add(insertData);
                    }
                    if (abc == 1) cs1.Add(insert);

                }


                await DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_PRODUCT>().SetColumns(a => a.CSTATUS == 3).Where(a => a.CID > 0).ExecuteCommandAsync();//之前数据全部失效
                // 批量插入
                DBProvider.MainDB.Fastest<TBL_SFC_RECIPE_PRODUCT>().BulkCopy(cs1);

                // 批量更新
                DBProvider.MainDB.Fastest<TBL_SFC_RECIPE_PRODUCT_LINK>().BulkCopy(cs2);





            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 删除智能单元类配方
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteSmartUnitRecipe(TBL_SFC_RECIPE_SMART_UNIT model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                TBL_SFC_RECIPE_SMART_UNIT su = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CID == model.CID).FirstAsync();
                if (su == null)
                {
                    rst.Success = false;
                    rst.Content = "配方ID在系统不存在";
                    return rst;
                }
                su.CSTATE = "D";
                su.CUSER_MODIFIED = user;
                su.CDATETIME_MODIFIED = dt;
                var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_SMART_UNIT>(su).ExecuteCommand();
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
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 待审核智能单元类配方
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAuditSmartUnitRecipe(string condition)
        {
            var fr = new FunctionResult();
            try
            {
                List<TBL_SFC_RECIPE_SMART_UNIT> datas = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CUSER_CREATED==b.CUSER_NAME, JoinType.Left, a.CAUDIT_USER==c.CUSER_NAME, JoinType.Left, a.CSU_ID==d.CID})
                    .Where((a, b, c, d) => a.CSTATE == "A" && a.CSTATUS == 0 && (SqlFunc.IsNull(d.CWC_NO, "") + SqlFunc.IsNull(d.CWC_NAME, "")).Contains(condition))
                    .Select((a, b, c, d) => new TBL_SFC_RECIPE_SMART_UNIT
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CAUDIT_USER_NAME = c.CDISPLAY_NAME,
                        CUSER_CREATED_NAME = b.CDISPLAY_NAME,
                        CSU_NAME = d.CWC_NAME
                    }).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .ToListAsync();
                fr.Datas = datas;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }
        /// <summary>
        /// 审核智能单元类配方
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AuditSmartUnitRecipe(List<TBL_SFC_RECIPE_SMART_UNIT> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择配方";
                    return rst;
                }
                List<TBL_SFC_RECIPE_SMART_UNIT> datas = new List<TBL_SFC_RECIPE_SMART_UNIT>();
                foreach (var item in list)
                {
                    TBL_SFC_RECIPE_SMART_UNIT model = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CID == item.CID).FirstAsync();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "配方ID在系统不存在";
                        return rst;
                    }
                    model.CAUDIT_USER = user;
                    model.CAUDIT_TIME = dt;
                    model.CSTATUS = item.CSTATUS;
                    model.CAUDIT_DESC = item.CAUDIT_DESC;
                    datas.Add(model);
                }
                var result = DBProvider.MainDB.Updateable<TBL_SFC_RECIPE_SMART_UNIT>(datas).ExecuteCommand();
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
        /// 复制设备配方项目
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> CopySmartUnitRecipe(RECIPE_SMART_UNIT model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                if (model.SmartUnitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择智能单元类再复制";
                    return rst;
                }
                if (model.CopyRecipeId == null)
                {
                    rst.Success = false;
                    rst.Content = "请先选择复制的配方";
                    return rst;
                }
                List<TBL_SFC_RECIPE_SMART_UNIT> list = new List<TBL_SFC_RECIPE_SMART_UNIT>();
                List<TBL_SFC_RECIPE_SMART_UNIT_LINK> datas = new List<TBL_SFC_RECIPE_SMART_UNIT_LINK>();

                TBL_SFC_RECIPE_SMART_UNIT su = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT>().Where(a => a.CID == model.CopyRecipeId).FirstAsync();
                if (su == null)
                {
                    rst.Success = false;
                    rst.Content = "配方ID在系统不存在";
                    return rst;
                }
                List<TBL_SFC_RECIPE_SMART_UNIT_LINK> suLink = await DBProvider.MainDB.Queryable<TBL_SFC_RECIPE_SMART_UNIT_LINK>().Where(a => a.CSU_R_ID == model.CopyRecipeId).ToListAsync();
                if (suLink == null || suLink.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "配方没有参数";
                    return rst;
                }
                foreach (var device in model.SmartUnitList)
                {
                    TBL_SFC_RECIPE_SMART_UNIT copySu = su;
                    copySu.CID = YitIdHelper.NextId();
                    copySu.CUSER_CREATED = user;
                    copySu.CDATETIME_CREATED = dt;
                    copySu.CSU_ID = device.CID;
                    copySu.CREMARK = $"复制{su.CID}";
                    list.Add(copySu);

                    foreach (var item in suLink)
                    {
                        TBL_SFC_RECIPE_SMART_UNIT_LINK suLinkCopy = item;
                        suLinkCopy.CID = YitIdHelper.NextId();
                        suLinkCopy.CSU_R_ID = copySu.CID;
                        suLinkCopy.CUSER_CREATED = user;
                        suLinkCopy.CDATETIME_CREATED = dt;
                        suLinkCopy.CREMARK = $"复制{item.CID}";
                        datas.Add(suLinkCopy);
                    }
                }
                if (list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_SMART_UNIT>(list).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "复制失败！";
                        return rst;
                    }
                    var result2 = DBProvider.MainDB.Insertable<TBL_SFC_RECIPE_SMART_UNIT_LINK>(datas).ExecuteCommand();
                    if (result2 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "复制失败2！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "复制成功！";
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
