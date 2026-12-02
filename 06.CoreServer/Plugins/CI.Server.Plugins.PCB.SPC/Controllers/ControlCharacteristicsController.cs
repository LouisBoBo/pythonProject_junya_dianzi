using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.SPC
{
    /// <summary>
    /// 管制特性服务
    /// </summary>
    [Route("api/spc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class ControlCharacteristicsController : BaseRepository<TBL_BD_ITEM>
    {
        public ControlCharacteristicsController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 车间下拉框接口
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetProcessList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_WC, TBL_BD_WC>((a, b, c) => new object[] {
                    JoinType.Inner, a.CWC_ID == b.CID, JoinType.Inner, b.CPARENT == c.CID })
                    .Where((a, b, c) => (c.CWC_NO + SqlFunc.IsNull(c.CWC_NAME, "")).Contains(condition))
                    .Select((a, b, c) => new
                    {
                        CPROCESS_ID = c.CID,
                        CPROCESS_NAME = c.CWC_NAME
                    })
                    .MergeTable()
                    .GroupBy(a => a.CPROCESS_ID).GroupBy(a => a.CPROCESS_NAME).ToList();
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
        /// 管制特性查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="processName"></param>
        /// <param name="wcName"></param>
        /// <param name="chartType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetControlCharacteristics(string condition, string processName, string wcName, string chartType, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e, g, h) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CPROCESS_ID == c.CID, JoinType.Left, b.CPARENT == d.CID, JoinType.Left, a.CCHART_TYPE == e.CDIC_CODE,
                    JoinType.Left, a.CUSER_CREATED == g.CUSER_NAME, JoinType.Left, a.CUSER_MODIFIED == h.CUSER_NAME })
                    .WhereIF(condition != "", (a, b, c, d, e, g, h) => (SqlFunc.IsNull(a.CVARIABLE_CODE, "") + SqlFunc.IsNull(a.CVARIABLE_NAME, "")).Contains(condition))
                    .WhereIF(wcName != "", (a, b, c, d, e, g, h) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(processName != "", (a, b, c, d, e, g, h) => d.CWC_NAME == processName)
                    .WhereIF(chartType != "", (a, b, c, d, e, g, h) => a.CCHART_TYPE == chartType)
                    .OrderBy((a, b, c, d, e, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, g, h) => new TBL_SPC_CONTROL_CHARACTERISTIC
                    {
                        //CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CID = a.CID,
                        CSTATUS = a.CSTATUS,
                        CDATETIME_MODIFIED = a.CDATETIME_MODIFIED,
                        CVARIABLE_CODE = a.CVARIABLE_CODE,
                        CVARIABLE_NAME = a.CVARIABLE_NAME,
                        CCRITIAL_CONTROL = a.CCRITIAL_CONTROL,
                        CPROCESS_ID = a.CPROCESS_ID,
                        CWC_ID = a.CWC_ID,
                        CUNIT = a.CUNIT,
                        CDECIML_PLACES = a.CDECIML_PLACES,
                        CTYPE = a.CTYPE,
                        CCHART_TYPE = a.CCHART_TYPE,
                        CSPECIFICATION_UP_LIMIT = a.CSPECIFICATION_UP_LIMIT,
                        CSPECIFICATION_LOW_LIMIT = a.CSPECIFICATION_LOW_LIMIT,
                        CSAMPLE_COUNT = a.CSAMPLE_COUNT,
                        CSAMPLING_FREQ = a.CSAMPLING_FREQ,
                        CSAMPLING_UNIT = a.CSAMPLING_UNIT,
                        CSAMPLING_REMARK = a.CSAMPLING_REMARK,
                        CCPK = a.CCPK,
                        CCALCULATION_METHOD = a.CCALCULATION_METHOD,
                        CMEASURE_INSTRUMENT = a.CMEASURE_INSTRUMENT,
                        CMEASURE_REMARK = a.CMEASURE_REMARK,
                        CMEASURE_METHOD = a.CMEASURE_METHOD,
                        CREFRENCE_FILE = a.CREFRENCE_FILE,
                        CWC_NAME = b.CWC_NAME,
                        CPROCESS_NAME = SqlFunc.IIF(c.CPROCESS_NAME == null, "/", c.CPROCESS_NAME),
                        CWORKSHOP = d.CWC_NAME,
                        CCHART_TYPE_NAME = e.CDIC_NAME,
                        CUSER_CREATED_NAME = g.CDISPLAY_NAME,
                        CUSER_MODIFIED_NAME = SqlFunc.IIF(h.CDISPLAY_NAME == null, g.CDISPLAY_NAME, h.CDISPLAY_NAME)
                    }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 添加管控限制
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddControlCharacteristic(TBL_SPC_CONTROL_CHARACTERISTIC model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(x => x.CVARIABLE_NAME == model.CVARIABLE_NAME).First();
                if (data != null)
                {
                    rst.Success = false;
                    rst.Content = "名称在数据库中已经存在，不允许重复添加！";
                    return rst;
                }
                model.CID = YitIdHelper.NextId();
                model.CVARIABLE_CODE = model.CID.ToString();
                //规格上限
                double d = 0;
                if (model.CSPECIFICATION_UP_LIMIT.ToString().Trim() == "/")
                {
                    model.CSPECIFICATION_UP_LIMIT = "/";
                }
                else
                {
                    if (!double.TryParse(model.CSPECIFICATION_UP_LIMIT, out d))
                    {
                        rst.Success = false;
                        rst.Content = "规格上限格式错误";
                        return rst;
                    }
                }
                if (model.CSPECIFICATION_LOW_LIMIT.ToString().Trim() == "/")
                {
                    model.CSPECIFICATION_LOW_LIMIT = "/";
                }
                else
                {
                    if (!double.TryParse(model.CSPECIFICATION_LOW_LIMIT, out d))
                    {
                        rst.Success = false;
                        rst.Content = "规格下限格式错误";
                        return rst;
                    }
                }
                model.CUSER_MODIFIED = CurrentUserName;
                var result = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "插入数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "添加成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 更新管控限制
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateControlCharacteristic(TBL_SPC_CONTROL_CHARACTERISTIC model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(x => x.CID == model.CID).First();
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "此条数据在数据库不存在！";
                    return rst;
                }
                if (DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(x => x.CID != model.CID && x.CVARIABLE_NAME == model.CVARIABLE_NAME).Any())
                {
                    rst.Success = false;
                    rst.Content = "名称在数据库中已经存在，不允许重复添加！";
                    return rst;
                }
                //规格上限
                double d = 0;
                if (model.CSPECIFICATION_UP_LIMIT.ToString().Trim() == "/")
                {
                    model.CSPECIFICATION_UP_LIMIT = "/";
                }
                else
                {
                    if (!double.TryParse(model.CSPECIFICATION_UP_LIMIT, out d))
                    {
                        rst.Success = false;
                        rst.Content = "规格上限格式错误";
                        return rst;
                    }
                }
                if (model.CSPECIFICATION_LOW_LIMIT.ToString().Trim() == "/")
                {
                    model.CSPECIFICATION_LOW_LIMIT = "/";
                }
                else
                {
                    if (!double.TryParse(model.CSPECIFICATION_LOW_LIMIT, out d))
                    {
                        rst.Success = false;
                        rst.Content = "规格下限格式错误";
                        return rst;
                    }
                }
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_CONTROL_CHARACTERISTIC>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据库数据失败！";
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
        /// 删除管控限制
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic DeleteControlCharacteristic(TBL_SPC_CONTROL_CHARACTERISTIC model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(x => x.CID == model.CID).First();
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "此条数据在数据库不存在！";
                    return rst;
                }
                var result = DBProvider.MainDB.Deleteable<TBL_SPC_CONTROL_CHARACTERISTIC>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除数据失败！";
                    return rst;
                }
                var result1 = DBProvider.MainDB.Deleteable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(x => x.CVARIABLE_ID == model.CID).ExecuteCommand();
                var result2 = DBProvider.MainDB.Deleteable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(x => x.CVARIABLE_ID == model.CID).ExecuteCommand();
                var result3 = DBProvider.MainDB.Deleteable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(x => x.CVARIABLE_ID == model.CID).ExecuteCommand();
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
        /// 根据ID获取管控限制
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLimtById(long Id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(x => x.CSTATE == "A" && x.CVARIABLE_ID == Id).First();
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
        /// 管控限制：更新管控上下限
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateCharacteristicLimit(TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT oldDatas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(x => x.CSTATE == "A" && x.CVARIABLE_ID == model.CVARIABLE_ID).First();
                if (oldDatas != null)
                {
                    TBL_SPC_CONTROL_CHARACTERISTIC_LOG log = new TBL_SPC_CONTROL_CHARACTERISTIC_LOG();
                    if (oldDatas.CUCL_CONTROL_UP_LIMIT != model.CUCL_CONTROL_UP_LIMIT)
                    {
                        log.CCONTENT = $"上控制图管制上限{oldDatas.CUCL_CONTROL_UP_LIMIT}改成{model.CUCL_CONTROL_UP_LIMIT}";
                    }
                    if (oldDatas.CUCL_CONTROL_MIDDLE != model.CUCL_CONTROL_MIDDLE)
                    {
                        log.CCONTENT = log.CCONTENT + $"/上控制图管制中线{oldDatas.CUCL_CONTROL_MIDDLE}改成{model.CUCL_CONTROL_MIDDLE}";
                    }
                    if (oldDatas.CUCL_CONTROL_LOW_LIMIT != model.CUCL_CONTROL_LOW_LIMIT)
                    {
                        log.CCONTENT = log.CCONTENT + $"/上控制图管制下限{oldDatas.CUCL_CONTROL_LOW_LIMIT}改成{model.CUCL_CONTROL_LOW_LIMIT}";
                    }
                    if (oldDatas.CLCL_CONTROL_MIDDLE != model.CLCL_CONTROL_MIDDLE)
                    {
                        log.CCONTENT = log.CCONTENT + $"/下控制图管制中线{oldDatas.CLCL_CONTROL_MIDDLE}改成{model.CLCL_CONTROL_MIDDLE}";
                    }
                    if (oldDatas.CLCL_CONTROL_UP_LIMIT != model.CLCL_CONTROL_UP_LIMIT)
                    {
                        log.CCONTENT = log.CCONTENT + $"/下控制图管制上限{oldDatas.CLCL_CONTROL_UP_LIMIT}改成{model.CLCL_CONTROL_UP_LIMIT}";
                    }
                    if (oldDatas.CLCL_CONTROL_LOW_LIMIT != model.CLCL_CONTROL_LOW_LIMIT)
                    {
                        log.CCONTENT = log.CCONTENT + $"/下控制图管制下限{oldDatas.CLCL_CONTROL_LOW_LIMIT}改成{model.CLCL_CONTROL_LOW_LIMIT}";
                    }
                    if (!string.IsNullOrEmpty(log.CCONTENT))
                    {
                        log.CUSER_CREATED = CurrentUserName;
                        log.CDATETIME_CREATED = DateTime.Now;
                        log.CVARIABLE_ID = model.CVARIABLE_ID;
                        log.CUPDATE_TYPE = 1;
                        DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_LOG>(log).ExecuteCommand();

                        //只有数据发生改变才做操作
                        oldDatas.CSTATE = "D";
                        var result = DBProvider.MainDB.Updateable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>(oldDatas).ExecuteCommand();
                        if (result < 1)
                        {
                            rst.Success = false;
                            rst.Content = "删除旧的关联管控上下限数据失败！";
                            return rst;
                        }
                        model.CID = YitIdHelper.NextId();
                        model.CDATETIME_CREATED = DateTime.Now;
                        model.CUSER_CREATED = CurrentUserName;
                        model.CDATETIME_MODIFIED = DateTime.Now;
                        model.CUSER_MODIFIED = CurrentUserName;
                        var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>(model).ExecuteCommand();
                        if (result1 < 1)
                        {
                            rst.Success = false;
                            rst.Content = "插入新的关联管控上下限数据失败！";
                            return rst;
                        }
                    }
                }
                else
                {
                    //第一次新增
                    model.CDATETIME_CREATED = DateTime.Now;
                    model.CUSER_CREATED = CurrentUserName;
                    model.CDATETIME_MODIFIED = DateTime.Now;
                    model.CUSER_MODIFIED = CurrentUserName;
                    var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>(model).ExecuteCommand();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "插入新的关联管控上下限数据失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 根据ID获取判异规则
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetRuleLinksById(long Id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(x => x.CSTATE == "A" && x.CVARIABLE_ID == Id).ToList();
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
        /// 管控限制：更新判异规则
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateCharacteristicRuleLink(List<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK> list1 = list.Where(x => x.CCHART_TYPE == 1).ToList();//上图判异规则
                List<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK> list2 = list.Where(x => x.CCHART_TYPE == 2).ToList();//下图判异规则
                if (list1 == null || list1.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "上图判异规则不能为空！";
                    return rst;
                }
                if (list2 == null || list2.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "下图判异规则不能为空！";
                    return rst;
                }
                DateTime dt = DateTime.Now;
                long groupId = YitIdHelper.NextId();
                if (list1 != null && list1.Count > 0)
                {
                    string newRule = list1[0].CRULE_ID.ToString();
                    list1[0].CDATETIME_CREATED = dt;
                    list1[0].CUSER_CREATED = CurrentUserName;
                    list1[0].CDATETIME_MODIFIED = dt;
                    list1[0].CUSER_MODIFIED = CurrentUserName;
                    list1[0].CID = YitIdHelper.NextId();
                    list1[0].CGROUP_ID = groupId;
                    for (int i = 1; i < list1.Count; i++)
                    {
                        newRule = newRule + "," + list1[i].CRULE_ID.ToString();
                        list1[i].CDATETIME_CREATED = dt;
                        list1[i].CUSER_CREATED = CurrentUserName;
                        list1[i].CDATETIME_MODIFIED = dt;
                        list1[i].CUSER_MODIFIED = CurrentUserName;
                        list1[i].CID = YitIdHelper.NextId();
                        list1[i].CGROUP_ID = groupId;
                    }
                    var oldDatas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(x => x.CCHART_TYPE == 1 && x.CSTATE == "A" && x.CVARIABLE_ID == list1[0].CVARIABLE_ID).ToList();
                    if (oldDatas.Count > 0)
                    {
                        string oldRule = oldDatas[0].CRULE_ID.ToString();
                        oldDatas[0].CSTATE = "D";
                        for (int i = 1; i < oldDatas.Count; i++)
                        {
                            oldRule = oldRule + "," + oldDatas[i].CRULE_ID.ToString();
                            oldDatas[i].CSTATE = "D";
                        }
                        TBL_SPC_CONTROL_CHARACTERISTIC_LOG log = new TBL_SPC_CONTROL_CHARACTERISTIC_LOG();
                        if (newRule != oldRule)
                        {
                            log.CCONTENT = $"判异规则{oldRule}改成{newRule}";
                        }
                        if (!string.IsNullOrEmpty(log.CCONTENT))
                        {
                            log.CUSER_CREATED = CurrentUserName;
                            log.CDATETIME_CREATED = dt;
                            log.CVARIABLE_ID = list1[0].CVARIABLE_ID;
                            log.CUPDATE_TYPE = 2;
                            DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_LOG>(log).ExecuteCommand();

                            var result = DBProvider.MainDB.Updateable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>(oldDatas).ExecuteCommand();
                            if (result < 1)
                            {
                                rst.Success = false;
                                rst.Content = "删除旧的关联判异规则数据失败！";
                                return rst;
                            }

                            var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>(list1).ExecuteCommand();
                            if (result1 < 1)
                            {
                                rst.Success = false;
                                rst.Content = "插入新的关联判异规则数据失败！";
                                return rst;
                            }
                        }
                    }
                    else
                    {
                        var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>(list1).ExecuteCommand();
                        if (result1 < 1)
                        {
                            rst.Success = false;
                            rst.Content = "插入新的关联判异规则数据失败！";
                            return rst;
                        }
                    }
                }
                if (list2 != null && list2.Count > 0)
                {
                    string newRule = list2[0].CRULE_ID.ToString();
                    list2[0].CDATETIME_CREATED = dt;
                    list2[0].CUSER_CREATED = CurrentUserName;
                    list2[0].CDATETIME_MODIFIED = dt;
                    list2[0].CUSER_MODIFIED = CurrentUserName;
                    list2[0].CID = YitIdHelper.NextId();
                    list2[0].CGROUP_ID = groupId;
                    for (int i = 1; i < list2.Count; i++)
                    {
                        newRule = newRule + "," + list2[i].CRULE_ID.ToString();
                        list2[i].CDATETIME_CREATED = dt;
                        list2[i].CUSER_CREATED = CurrentUserName;
                        list2[i].CDATETIME_MODIFIED = dt;
                        list2[i].CUSER_MODIFIED = CurrentUserName;
                        list2[i].CID = YitIdHelper.NextId();
                        list2[i].CGROUP_ID = groupId;
                    }
                    var oldDatas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(x => x.CCHART_TYPE == 2 && x.CSTATE == "A" && x.CVARIABLE_ID == list2[0].CVARIABLE_ID).ToList();
                    if (oldDatas.Count > 0)
                    {
                        string oldRule = oldDatas[0].CRULE_ID.ToString();
                        oldDatas[0].CSTATE = "D";
                        for (int i = 1; i < oldDatas.Count; i++)
                        {
                            oldRule = oldRule + "," + oldDatas[i].CRULE_ID.ToString();
                            oldDatas[i].CSTATE = "D";
                        }
                        TBL_SPC_CONTROL_CHARACTERISTIC_LOG log = new TBL_SPC_CONTROL_CHARACTERISTIC_LOG();
                        if (newRule != oldRule)
                        {
                            log.CCONTENT = $"判异规则{oldRule}改成{newRule}";
                        }
                        if (!string.IsNullOrEmpty(log.CCONTENT))
                        {
                            log.CUSER_CREATED = CurrentUserName;
                            log.CDATETIME_CREATED = dt;
                            log.CVARIABLE_ID = list2[0].CVARIABLE_ID;
                            log.CUPDATE_TYPE = 2;
                            DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_LOG>(log).ExecuteCommand();

                            var result = DBProvider.MainDB.Updateable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>(oldDatas).ExecuteCommand();
                            if (result < 1)
                            {
                                rst.Success = false;
                                rst.Content = "删除旧的关联判异规则数据失败！";
                                return rst;
                            }

                            var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>(list2).ExecuteCommand();
                            if (result1 < 1)
                            {
                                rst.Success = false;
                                rst.Content = "插入新的关联判异规则数据失败！";
                                return rst;
                            }
                        }
                    }
                    else
                    {
                        var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>(list2).ExecuteCommand();
                        if (result1 < 1)
                        {
                            rst.Success = false;
                            rst.Content = "插入新的关联判异规则数据失败！";
                            return rst;
                        }
                    }
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 根据ID获取项目数据
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetItemLinkById(long Id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(x => x.CVARIABLE_ID == Id).ToList();
                rst.Success = true;
                rst.Datas = data;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 更新关联项目
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateCharacteristicItemLink(List<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var oldDatas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(x => x.CVARIABLE_ID == list[0].CVARIABLE_ID).ToList();
                if (oldDatas.Count > 0)
                {
                    var result = DBProvider.MainDB.Deleteable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>(oldDatas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除旧的关联项目数据失败！";
                        return rst;
                    }
                }
                var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>(list).ExecuteCommand();
                if (result1 < 1)
                {
                    rst.Success = false;
                    rst.Content = "插入新的关联项目数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 根据ID获取关联产品型号数据
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetDataLinks(long Id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Left, a.CITEM_ID == b.CID })
                    .Where((a, b) => a.CVARIABLE_ID == Id)
                    .Select((a, b) => new TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_NO = b.CITEM_NO
                    }).ToList();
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
        /// 更新关联料号
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateCharacteristicDataLinks(List<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有任何提交的数据！";
                    return rst;
                }
                var oldDatas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>().Where(x => x.CVARIABLE_ID == list[0].CVARIABLE_ID).ToList();
                if (oldDatas.Count > 0)
                {
                    var result = DBProvider.MainDB.Deleteable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>(oldDatas).ExecuteCommand();
                    if (result < 0)
                    {
                        rst.Success = false;
                        rst.Content = "删除旧数据失败！";
                        return rst;
                    }
                }
                var result1 = DBProvider.MainDB.Insertable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>(list).ExecuteCommand();
                if (result1 < 0)
                {
                    rst.Success = false;
                    rst.Content = "更新关联料号数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新关联料号数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        //根据类型和设备ID或者工序ID获取药水缸或者检验模板的数据
        public dynamic GetTempDatasByType(long type, long wcId, long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (type == 1)//化学实验室
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().Where(x => x.CSTATE == "A" && x.CWC_ID == wcId)
                         .Select(x => new
                         {
                             Key = x.CMEDICINE_TANK_NO,
                             Value = x.CMEDICINE_TANK_NAME
                         }).ToList();
                    rst.Datas = datas;
                }
                else if (type == 2)//物理实验室
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID })
                        .Where((a, b) => a.CPROCESS_ID == processId && b.CTEMPLATE_TYPE_ID == 5)
                        .Select((a, b) => new
                        {
                            Key = b.CTEMPLATE_CODE,
                            Value = b.CTEMPLATE_NAME
                        }).ToList();
                    rst.Datas = datas;
                }
                else if (type == 3)//IPQC
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                        .Where(b => b.CTEMPLATE_TYPE_ID == 3)
                        .Select(b => new
                        {
                            Key = b.CTEMPLATE_CODE,
                            Value = b.CTEMPLATE_NAME
                        }).ToList();
                    rst.Datas = datas;
                }
                else
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                        .Where(b => b.CTEMPLATE_TYPE_ID == type)
                        .Select(b => new
                        {
                            Key = b.CID,
                            Value = b.CTEMPLATE_NAME
                        }).ToList();
                    rst.Datas = datas;
                }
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
        /// 更据药水缸编号或者模板编号获取项目下拉框数据源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetItemsByCode(long type, string code)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (type == 1)
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK, TBL_NP_TEMPLATE_ITEM>((a, b) => new object[] {
                       JoinType.Inner, a.CTEMPLATE_ID == b.CTEMPLATE_ID })
                         .Where((a, b) => a.CMEDICINE_TANK_NO == code)
                         .Select((a, b) => new
                         {
                             Key = b.CTEMPLATE_ITEM_CODE,
                             Value = b.CTEMPLATE_ITEM_NAME
                         }).ToList();
                    rst.Datas = datas;
                }
                else if (type == 2)
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG, TBL_QM_PL_LOG_ITEM>((a, b) => new object[] {
                        JoinType.Inner, a.CID == b.CPL_LOG_ID })
                        .Where((a, b) => a.CPROCESS_ID == Convert.ToInt64(code) && a.CDATETIME_CREATED >= DateTime.Now.AddMonths(-3).Date && a.CDATETIME_CREATED <= DateTime.Now)
                        .GroupBy((a, b) => new { b.CTEMPLATE_ITEM_CODE, b.CTEMPLATE_ITEM_NAME })
                        .Select((a, b) => new
                        {
                            Key = b.CTEMPLATE_ITEM_CODE,
                            Value = b.CTEMPLATE_ITEM_NAME
                        }).ToList();
                    rst.Datas = datas;
                }
                else if (type == 3)
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_ITEM>((a, b) => new object[] {
                        JoinType.Inner, a.CID == b.CTEMPLATE_ID })
                        .Where((a, b) => a.CTEMPLATE_CODE == code)
                        .Select((a, b) => new
                        {
                            Key = b.CTEMPLATE_ITEM_CODE,
                            Value = b.CTEMPLATE_ITEM_NAME
                        }).ToList();
                    rst.Datas = datas;
                }
                else
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_ITEM>((a, b) => new object[] {
                        JoinType.Inner, a.CID == b.CTEMPLATE_ID })
                        .Where((a, b) => b.CTEMPLATE_ID == Convert.ToInt64(code))
                        .Select((a, b) => new
                        {
                            Key = b.CTEMPLATE_ITEM_CODE,
                            Value = b.CTEMPLATE_ITEM_NAME
                        }).ToList();
                    rst.Datas = datas;

                }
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
        /// 更新管控限制状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateStatus(TBL_SPC_CONTROL_CHARACTERISTIC model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(x => x.CID == model.CID).First();
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "此条数据在数据库不存在！";
                    return rst;
                }
                data.CSTATUS = model.CSTATUS;
                data.CDATETIME_MODIFIED = DateTime.Now;
                data.CUSER_MODIFIED = CurrentUserName;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_CONTROL_CHARACTERISTIC>(data).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据库数据失败！";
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
    }
}
