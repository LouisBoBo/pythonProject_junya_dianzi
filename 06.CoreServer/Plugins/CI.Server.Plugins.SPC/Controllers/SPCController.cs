using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SPC
{
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class SPCController : BaseRepository<TBL_SPC_CONTROL_FACTOR>
    {
        public SPCController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        //获取判异规则数据
        [HttpGet]
        public dynamic GetRuleOfDissentDatas()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_RULE>().ToList();
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //更新判异规则数据
        [HttpPost]
        public dynamic UpdateRuleOfDissent(List<TBL_SPC_RULE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.TotalRows = DBProvider.MainDB.Storageable(list).ExecuteCommand(); 
                rst.Content = "更新数据成功！";
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //查询管控限制
        [HttpGet]
        public dynamic GetControlCharacteristics(string condition, string processName, string wcName, string chartType, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int counts = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC, TBL_SYS_DICTIONARY, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e, f, g, h) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CPROCESS_ID == c.CID, JoinType.Left, a.CMEASURE_INSTRUMENT == d.CID.ToString(), JoinType.Left, a.CCHART_TYPE == e.CDIC_CODE, JoinType.Left, a.CSAMPLING_UNIT == f.CDIC_CODE, JoinType.Left, a.CUSER_CREATED == g.CUSER_NAME, JoinType.Left, a.CUSER_MODIFIED == h.CUSER_NAME })
                    .WhereIF(condition != "", (a, b, c, d, e, f, g, h) => (SqlFunc.IsNull(a.CVARIABLE_CODE, "") + SqlFunc.IsNull(a.CVARIABLE_NAME, "")).Contains(condition))
                    .WhereIF(wcName != "", (a, b, c, d, e, f, g, h) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(processName != "", (a, b, c, d, e, f, g, h) => c.CPROCESS_NAME == processName)
                    .WhereIF(chartType != "", (a, b, c, d, e, f, g, h) => a.CCHART_TYPE == chartType)
                    .OrderBy((a, b, c, d, e, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h) => new TBL_SPC_CONTROL_CHARACTERISTIC
                    {
                        CID = a.CID,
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
                        CSPECIFICATION_STANDARD = a.CSPECIFICATION_STANDARD,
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
                        CMEASURE_INSTRUMENT_NAME = d.CWC_NAME,
                        CCHART_TYPE_NAME = e.CDIC_NAME,
                        CSAMPLING_UNIT_NAME = f.CDIC_NAME,
                        CUSER_CREATED_NAME = g.CDISPLAY_NAME,
                        CUSER_MODIFIED_NAME = h.CDISPLAY_NAME
                    }).ToPageList(pageIndex, pageSize, ref counts);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = counts;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //添加管控限制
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

        //更新管控限制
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

        //删除管控限制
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

        //根据ID获取项目数据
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

        //根据ID获取判异规则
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
        //管控限制：更新判异规则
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
                long groupId = YitIdHelper.NextId();
                if (list1 != null && list1.Count > 0)
                {
                    string newRule = list1[0].CRULE_ID.ToString();
                    list1[0].CDATETIME_CREATED = DateTime.Now;
                    list1[0].CUSER_CREATED = CurrentUserName;
                    list1[0].CDATETIME_MODIFIED = DateTime.Now;
                    list1[0].CUSER_MODIFIED = CurrentUserName;
                    list1[0].CID = YitIdHelper.NextId();
                    list1[0].CGROUP_ID = groupId;
                    for (int i = 1; i < list1.Count; i++)
                    {
                        newRule = newRule + "," + list1[i].CRULE_ID.ToString();
                        list1[i].CDATETIME_CREATED = DateTime.Now;
                        list1[i].CUSER_CREATED = CurrentUserName;
                        list1[i].CDATETIME_MODIFIED = DateTime.Now;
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
                            log.CDATETIME_CREATED = DateTime.Now;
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
                    list2[0].CDATETIME_CREATED = DateTime.Now;
                    list2[0].CUSER_CREATED = CurrentUserName;
                    list2[0].CDATETIME_MODIFIED = DateTime.Now;
                    list2[0].CUSER_MODIFIED = CurrentUserName;
                    list2[0].CID = YitIdHelper.NextId();
                    list2[0].CGROUP_ID = groupId;
                    for (int i = 1; i < list2.Count; i++)
                    {
                        newRule = newRule + "," + list2[i].CRULE_ID.ToString();
                        list2[i].CDATETIME_CREATED = DateTime.Now;
                        list2[i].CUSER_CREATED = CurrentUserName;
                        list2[i].CDATETIME_MODIFIED = DateTime.Now;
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
                            log.CDATETIME_CREATED = DateTime.Now;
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

        //根据ID获取管控限制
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
        //管控限制：更新管控上下限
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

        //根据ID获取关联产品型号数据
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

        [HttpGet]
        public dynamic GetItems(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int counts = 0;

                var datas = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CITEM_NO.Contains(condition))
                    .Select(x => new
                    {
                        CID = x.CID,
                        CITEM_NO = x.CITEM_NO,
                        CITEM_SPEC = x.CITEM_SPEC
                    }).ToPageList(pageIndex, pageSize, ref counts);

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = counts;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //添加关联料号，用于均值跑图选定跑图数据使用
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
        [HttpGet]
        public dynamic GetTempDatasByType(int type, long wcId, long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<ModelKeyValue> datas = new List<ModelKeyValue>();

                if (type == 1)//化学实验室
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().Where(x => x.CWC_ID == wcId)
                        .Select(x => new ModelKeyValue
                        {
                            Key = x.CMEDICINE_TANK_NO,
                            Value = x.CMEDICINE_TANK_NAME
                        }).ToList();
                }
                else if (type == 2)//物理实验室
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID })
                        .Where((a, b) => a.CPROCESS_ID == processId && b.CTEMPLATE_TYPE_ID == 5)
                        .Select((a, b) => new ModelKeyValue
                        {
                            Key = b.CTEMPLATE_CODE,
                            Value = b.CTEMPLATE_NAME
                        }).ToList();
                }
                else if (type == 3)//IPQC
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID })
                        .Where((a, b) => a.CPROCESS_ID == processId && b.CTEMPLATE_TYPE_ID == 3)
                        .Select((a, b) => new ModelKeyValue
                        {
                            Key = b.CTEMPLATE_CODE,
                            Value = b.CTEMPLATE_NAME
                        }).ToList();
                }

                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //更据药水缸编号或者模板编号获取项目下拉框数据源
        [HttpGet]
        public dynamic GetItemsByCode(int type, string code)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<ModelKeyValue> datas = new List<ModelKeyValue>();

                if (type == 1)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK, TBL_NP_TEMPLATE_ITEM>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CTEMPLATE_ID })
                        .Where((a, b) => a.CMEDICINE_TANK_NO == code)
                        .Select((a, b) => new ModelKeyValue
                        {
                            Key = b.CTEMPLATE_ITEM_CODE,
                            Value = b.CTEMPLATE_ITEM_NAME
                        }).ToList();
                }
                else if (type == 2)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG, TBL_QM_PL_LOG_ITEM>((a, b) => new object[] { JoinType.Inner, a.CID == b.CPL_LOG_ID })
                        .Where((a, b) => a.CPROCESS_ID == Convert.ToInt64(code) && a.CDATETIME_CREATED >= DateTime.Now.AddMonths(-3).Date && a.CDATETIME_CREATED <= DateTime.Now)
                        .GroupBy((a, b) => new { b.CTEMPLATE_ITEM_CODE, b.CTEMPLATE_ITEM_NAME })
                        .Select((a, b) => new ModelKeyValue
                        {
                            Key = b.CTEMPLATE_ITEM_CODE,
                            Value = b.CTEMPLATE_ITEM_NAME
                        }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_ITEM>((a, b) => new object[] { JoinType.Inner, a.CID == b.CTEMPLATE_ID })
                        .Where((a, b) => a.CTEMPLATE_CODE == code)
                        .Select((a, b) => new ModelKeyValue
                        {
                            Key = b.CTEMPLATE_ITEM_CODE,
                            Value = b.CTEMPLATE_ITEM_NAME
                        }).ToList();
                }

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

        //获取类型下拉框数据源
        [HttpGet]
        public dynamic GetTypeList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<ModelKeyValue> returnlist = new List<ModelKeyValue>();
                returnlist.Add(new ModelKeyValue() { Key = "1", Value = "化学实验室" });
                returnlist.Add(new ModelKeyValue() { Key = "2", Value = "物理实验室" });
                returnlist.Add(new ModelKeyValue() { Key = "3", Value = "IPQC" });

                rst.Success = true;
                rst.Datas = returnlist;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetUnitList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_UNIT>().Where(x => x.CPARENT_UNIT_ID != null).ToList();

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

        [HttpGet]
        public dynamic GetRuleOfDissentList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_RULE>().Select(x => new ModelKeyValue { Key = x.CID.ToString(), Value = x.CCONTENT.Replace("n", x.CPARAM.ToString()) }).ToList();

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetEquipmentDatas(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_NAME.Contains("设备") && (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .Select((a, b) => new ModelKeyValue
                    {
                        Key = a.CID.ToString(),
                        Value = SqlFunc.IsNullOrEmpty(a.CWC_NAME) == true ? a.CWC_NO : a.CWC_NAME
                    }).Take(number).ToList();

                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //图的下拉框查询接口，设备
        [HttpGet]
        public dynamic GetEquipments(int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var chart = "";
                if (type == 1)
                {
                    chart = "IMR_CHART";
                }
                else
                {
                    chart = "Xbar_R_CHART";
                }

                var datas = DBProvider.MainDB.Ado.GetDataTable($@" select b.CID as CWC_ID,b.CWC_NAME from TBL_SPC_CONTROL_CHARACTERISTIC as a inner join TBL_BD_WC as b on a.CWC_ID=b.CID where a.CCHART_TYPE='{chart}' group by b.CID,b.CWC_NAME");

                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        //图的下拉框查询接口，工序
        [HttpGet]
        public dynamic GetProcess(int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var chart = "";
                if (type == 1)
                {
                    chart = "IMR_CHART";
                }
                else
                {
                    chart = "Xbar_R_CHART";
                }

                var datas = DBProvider.MainDB.Ado.GetDataTable($@" select b.CID as CPROCESS_ID,b.CPROCESS_NAME from TBL_SPC_CONTROL_CHARACTERISTIC as a inner join TBL_BD_PROCESS as b on a.CPROCESS_ID=b.CID where a.CCHART_TYPE='{chart}' group by b.CID,b.CPROCESS_NAME");

                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetCharacteristic(long wcId, long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(x => x.CWC_ID == wcId && x.CPROCESS_ID == processId)
                    .Select(x => new { x.CID, x.CVARIABLE_NAME }).ToList();

                rst.Datas = datas;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //单值图
        [HttpGet]
        public dynamic Get_IMR_Datas(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                long limitId = 0;
                long ruleGroupId = 0;
                FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                if (!rstLimit.Success)
                {
                    rst.Success = false;
                    rst.Content = rstLimit.Content;
                    return rst;
                }
                FunctionResult rstRule = GetRuleId(Id, startDate, endDate);
                if (!rstRule.Success)
                {
                    rst.Success = false;
                    rst.Content = rstRule.Content;
                    return rst;
                }
                limitId = Convert.ToInt64(rstLimit.Datas);
                ruleGroupId = Convert.ToInt64(rstRule.Datas);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID && b.CID==limitId,
                    JoinType.Left, a.CID == c.CVARIABLE_ID,
                    JoinType.Left, a.CWC_ID == d.CID,
                    JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,//规格下限
                       a.CSPECIFICATION_UP_LIMIT,//规格上限
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }

                //上图判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] {
                    JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 1 && a.CGROUP_ID == ruleGroupId && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();
                var datas = new List<DATA>();
                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;
                int dataType = Convert.ToInt32(characteristic.CTYPE);//1化学实验室、2物理实验室、3IPQC
                if (dataType == 1)//化学实验室
                {
                    //datas = DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM, TBL_QM_ASSAY_LOG, TBL_QM_MEDICINE_TANK>((a, b, c) => new object[] { JoinType.Inner, a.CASSAY_LOG_ID == b.CID, JoinType.Left, b.CMEDICINE_TANK_ID == c.CID }).Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CTASK_STAND_TIME_S >= startDate && b.CTASK_STAND_TIME_E <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                    //.Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CASSAY_TIME, CID = a.CID, CTEMP_NAME = c.CMEDICINE_TANK_NAME, CITEM_NAME = a.CTEMPLATE_ITEM_NAME }).ToList();
                    var table = DBProvider.MainDB.Ado.GetDataTable($@"select ROW_NUMBER()over(partition by b.CBASE_TASK_NO order by b.CASSAY_TIME)as RowIndex,a.CINPUT_VALUE,b.CASSAY_TIME,a.CID,c.CMEDICINE_TANK_NAME,a.CTEMPLATE_ITEM_NAME 
into #table1 
from TBL_QM_ASSAY_LOG_ITEM as a
inner join TBL_QM_ASSAY_LOG as b on a.CASSAY_LOG_ID=b.CID
inner join TBL_QM_MEDICINE_TANK as c on b.CMEDICINE_TANK_ID=c.CID
where  b.CTASK_STAND_TIME_S >= '{startDate}' and b.CTASK_STAND_TIME_E <= '{endDate}' and b.CTASK_STATUS=1 and a.CINPUT_VALUE!='' and a.CINPUT_VALUE is not null
and a.CTEMPLATE_ITEM_CODE = '{characteristic.CITEM_NO}'
select * from #table1 where RowIndex=1");

                    foreach (DataRow item in table.Rows)
                    {
                        DATA data = new DATA();
                        data.CID = Convert.ToInt64(item["CID"]);
                        data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                        data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                        data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                        data.CTIME = Convert.ToDateTime(item["CASSAY_TIME"]);
                        datas.Add(data);
                    }
                }
                else if (dataType == 2)//物理实验室
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }
                else//IPQC
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }

                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                //上控制图中心线
                double up_middleCL = 0;
                //上控制图上限
                double up_upCL = 0;
                //上控制图下限
                double up_lowCL = 0;
                //规格上限
                double u_sl = 0;
                //规格下限
                double l_sl = 0;

                u_sl = Convert.ToDouble(characteristic.CSPECIFICATION_UP_LIMIT);
                l_sl = Convert.ToDouble(characteristic.CSPECIFICATION_LOW_LIMIT);

                up_lowCL = Convert.ToDouble(characteristic.CUCL_CONTROL_LOW_LIMIT);
                up_middleCL = Convert.ToDouble(characteristic.CUCL_CONTROL_MIDDLE);
                up_upCL = Convert.ToDouble(characteristic.CUCL_CONTROL_UP_LIMIT);

                //1代表使用公式计算上下限，2代表使用已有的上下限，单值的SPC图上控制图，不管方法方式怎么选择都是用已有的，如果没有维护则一定要维护
                //if (characteristic.CCONTROL_METHOD == "2")
                //{
                //    low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);
                //    low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                //    low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);
                //}

                datas = datas.OrderBy(x => x.CTIME).ToList();

                var list = new List<AVERAGE_AND_RANGE>();
                for (var i = 0; i < datas.Count; i++)
                {
                    AVERAGE_AND_RANGE data = new AVERAGE_AND_RANGE();
                    //均值，单值图的均值就是他本身
                    data.X = Convert.ToDouble(datas[i].CINPUT_VALUE);
                    //极差，单值的极差就是本身减去前一个
                    data.R = 0.0;
                    if (i > 0)
                    {
                        data.R = Math.Abs(Convert.ToDouble(datas[i].CINPUT_VALUE) - Convert.ToDouble(datas[i - 1].CINPUT_VALUE));
                    }
                    list.Add(data);
                }

                //总平均值
                var X2 = list.Sum(x => x.X) / list.Count();
                //平均差值
                //var R2 = list.Sum(x => x.R) / (list.Count() - 1);
                //计算CPU，博敏这边的CPU计算公式为：(USL-X2)/(3*S),这里S值得是标准差,所以我们要先算标准差
                //标准差的计算方式是，每行数据（数据数值-总平均值）的绝对值再平方一下除以（数据总个数-1），然后累加起来后再开平方
                double S = 0;
                var count = datas.Count;
                if (count > 1)
                {
                    foreach (var item in datas)
                    {
                        var s = Math.Round(Math.Pow(Math.Abs(Convert.ToDouble(item.CINPUT_VALUE) - X2), 2) / (count - 1), 4);
                        S = S + s;
                    }
                }
                else
                {
                    S = 0;
                }

                double S1 = Math.Sqrt(S);
                double CPU = Math.Round((u_sl - X2) / (3 * S1), 4);
                double CPL = Math.Round((X2 - l_sl) / (3 * S1), 4);

                //CPK的值是min(CPU,CPL)
                var CPK = Math.Min(CPU, CPL);

                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();
                returnData.usl_list = new List<double>();
                returnData.lsl_list = new List<double>();

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                List<TBL_SPC_NG_DATA> ng_data_list = new List<TBL_SPC_NG_DATA>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA>().Where(x => x.CTYPE == dataType && x.CCHART_TYPE == "IMR_CHART" && x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < datas.Count; i++)
                {
                    if (!string.IsNullOrEmpty(datas[i].CTIME.ToString()))
                    {
                        var date = ChangeDate(Convert.ToDateTime(datas[i].CTIME));
                        string Name = date;
                        returnData.NameList.Add(Name);

                        //规格下限（1倍标准差）
                        lsl = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                        returnData.low_sl.Add(lsl);

                        //规格上限（1倍标准差）
                        usl = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                        returnData.up_sl.Add(usl);

                        //2倍规格上限（2倍标准差）
                        usl_2 = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3), 3, MidpointRounding.AwayFromZero);
                        returnData.up_sl_2.Add(usl_2);

                        //2倍规格下限（2倍标准差）
                        lsl_2 = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
                        returnData.low_sl_2.Add(lsl_2);

                        //管控下限
                        returnData.low_cl.Add(up_lowCL);

                        //管控中线
                        returnData.mI_cl.Add(up_middleCL);

                        //管控上限
                        returnData.up_cl.Add(up_upCL);

                        //规格上限
                        returnData.usl_list.Add(u_sl);

                        //规格下限
                        returnData.lsl_list.Add(l_sl);

                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.Name = date;
                        data.Value = Convert.ToDouble(datas[i].CINPUT_VALUE);
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > up_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        data.CID = 0;

                        //查找这个点是否是已经记录的异常点
                        var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CVALUE_NG_REASON));
                        if (ngdataold != null)
                        {
                            if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                            {
                                data.Color = "(0,255,0)";
                            }
                            else
                            {
                                data.Color = "(255,0,0)";
                            }
                            data.CID = ngdataold.CID;
                            data.error = ngdataold.CVALUE_NG_REASON;
                        }
                        else
                        {
                            foreach (var item1 in rules)
                            {
                                //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                                if (item1.CSEQ == 1)
                                {
                                    if (data.Value > up_upCL || data.Value < up_lowCL)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                    }
                                }
                                else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.side != data.side) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        //获取前n-1个点的数据
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.up_or_down != data.up_or_down) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 4)//连续14个点交互升降
                                {
                                    if (i >= 13)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                        var is_true = false;
                                        for (int j = 1; j < datas1.Count; j++)
                                        {
                                            if (datas1[j].up_or_down != datas1[j - 1].up_or_down)
                                            {
                                                is_true = true;
                                            }
                                            else
                                            {
                                                is_true = false;
                                                break;
                                            }
                                        }
                                        if (is_true == true)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续14个点交互升降<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 5)   //连续3个点，有2个点远离中心线2倍标准差
                                {
                                    if (i >= 2)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                        if (data.Value > usl_2 || data.Value < lsl_2)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts >= 2)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 6)    //连续5个点，有4个点远离中心线1倍标准差
                                {
                                    if (i >= 4)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                        if (data.Value > usl || data.Value < lsl)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts >= 4)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 7)  //连续n点在中心线在1倍标准差之内
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value < usl && x.Value > lsl).Count();
                                        if (data.Value < usl && data.Value > lsl)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts == Convert.ToInt32(item1.CPARAM))
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之内<br>";
                                        }
                                    }
                                }
                                else    //连续n点在中心线的1倍标准差之外
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                        if (data.Value > usl || data.Value < lsl)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts == Convert.ToInt32(item1.CPARAM))
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之外<br>";
                                        }
                                    }
                                }
                            }
                            if (data.Color == "(255,0,0)")
                            {
                                TBL_SPC_NG_DATA ngdata = new TBL_SPC_NG_DATA();
                                ngdata.CCHART_TYPE = "IMR_CHART";
                                ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                                ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                                ngdata.CWC_ID = characteristic.CWC_ID;
                                ngdata.CTEMP_NAME = temp_name;
                                ngdata.CITEM_NAME = item_name;
                                ngdata.CINPUT_TIME = datas[i].CTIME;
                                ngdata.CINPUT_VALUE = datas[i].CINPUT_VALUE;
                                ngdata.CVALUE_NG_REASON = data.error;
                                ngdata.CDIFF_VALUE_NG_REASON = "";
                                ng_data_list.Add(ngdata);
                                data.CID = ngdata.CID;
                            }
                        }
                        returnData.value_data.Add(data);
                        value_data_list.Add(data);
                    }
                }

                if (ng_data_list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA>(ng_data_list).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "插入SPC异常点数据到数据库失败！";
                        return rst;
                    }
                }

                returnData.CPK = CPK.ToString();
                returnData.USL = u_sl.ToString();
                returnData.LSL = l_sl.ToString();
                returnData.U_UCL = up_upCL.ToString();
                returnData.U_LCL = up_lowCL.ToString();
                returnData.U_MIDDLE = up_middleCL.ToString();
                returnData.L_LCL = characteristic.CLCL_CONTROL_LOW_LIMIT.ToString();
                returnData.L_UCL = characteristic.CLCL_CONTROL_UP_LIMIT.ToString();
                returnData.L_MIDDLE = characteristic.CLCL_CONTROL_MIDDLE.ToString();
                returnData.CPROCESS_NAME = process_name;
                returnData.CWC_NAME = wc_name;
                returnData.CTEMP_NAME = temp_name;
                returnData.CITEM_NAME = item_name;

                rst.Datas = returnData;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                return rst;
            }
            return rst;
        }

        //单值差值图
        [HttpGet]
        public dynamic Get_IMR_Datas1(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                long limitId = 0;
                long ruleGroupId = 0;
                FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                if (!rstLimit.Success)
                {
                    rst.Success = false;
                    rst.Content = rstLimit.Content;
                    return rst;
                }
                FunctionResult rstRule = GetRuleId(Id, startDate, endDate);
                if (!rstRule.Success)
                {
                    rst.Success = false;
                    rst.Content = rstRule.Content;
                    return rst;
                }
                limitId = Convert.ToInt64(rstLimit.Datas);
                ruleGroupId = Convert.ToInt64(rstRule.Datas);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID  && b.CID==limitId,
                    JoinType.Left, a.CID == c.CVARIABLE_ID,
                    JoinType.Left, a.CWC_ID == d.CID,
                    JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }

                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 2 && a.CGROUP_ID == ruleGroupId && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();

                var datas = new List<DATA>();
                if (characteristic.CTYPE == "1")
                {
                    //datas = DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM, TBL_QM_ASSAY_LOG, TBL_QM_MEDICINE_TANK>((a, b, c) => new object[] { JoinType.Inner, a.CASSAY_LOG_ID == b.CID, JoinType.Left, b.CMEDICINE_TANK_ID == c.CID }).Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CTASK_STAND_TIME_S >= startDate && b.CTASK_STAND_TIME_E <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                    //.Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CASSAY_TIME, CID = a.CID, CTEMP_NAME = c.CMEDICINE_TANK_NAME, CITEM_NAME = a.CTEMPLATE_ITEM_NAME }).ToList();
                    var table = DBProvider.MainDB.Ado.GetDataTable($@"select ROW_NUMBER()over(partition by b.CBASE_TASK_NO order by b.CASSAY_TIME)as RowIndex,a.CINPUT_VALUE,b.CASSAY_TIME,a.CID,c.CMEDICINE_TANK_NAME,a.CTEMPLATE_ITEM_NAME into #table1 from TBL_QM_ASSAY_LOG_ITEM as a
inner join TBL_QM_ASSAY_LOG as b on a.CASSAY_LOG_ID=b.CID
inner join TBL_QM_MEDICINE_TANK as c on b.CMEDICINE_TANK_ID=c.CID
where  b.CTASK_STAND_TIME_S >= '{startDate}' and b.CTASK_STAND_TIME_E <= '{endDate}' and b.CTASK_STATUS=1 and a.CINPUT_VALUE!='' and a.CINPUT_VALUE is not null
and a.CTEMPLATE_ITEM_CODE = '{characteristic.CITEM_NO}'

select * from #table1 where RowIndex=1");

                    foreach (DataRow item in table.Rows)
                    {
                        DATA data = new DATA();
                        data.CID = Convert.ToInt64(item["CID"]);
                        data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                        data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                        data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                        data.CTIME = Convert.ToDateTime(item["CASSAY_TIME"]);
                        datas.Add(data);
                    }

                }
                else if (characteristic.CTYPE == "2")
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }

                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                //下控制图中心线
                double low_middleCL = 0;
                //下控制图上限
                double low_upCL = 0;
                //下控制图下限
                double low_lowCL = 0;

                low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);
                low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);

                datas = datas.OrderBy(x => x.CTIME).ToList();
                var list = new List<AVERAGE_AND_RANGE>();
                for (var i = 0; i < datas.Count; i++)
                {
                    AVERAGE_AND_RANGE data = new AVERAGE_AND_RANGE();
                    //均值，单值图的均值就是他本身
                    data.X = Convert.ToDouble(datas[i].CINPUT_VALUE);
                    //极差，单值的极差就是本身减去前一个
                    data.R = 0.0;
                    if (i > 0)
                    {
                        data.R = Math.Abs(Convert.ToDouble(datas[i].CINPUT_VALUE) - Convert.ToDouble(datas[i - 1].CINPUT_VALUE));
                    }
                    data.CTIME = datas[i].CTIME;
                    list.Add(data);
                }

                //总平均值
                var X2 = list.Sum(x => x.X) / list.Count;
                //平均差值
                var R2 = list.Sum(x => x.R) / (list.Count - 1);

                if (characteristic.CCONTROL_METHOD == "1")
                {
                    //下控制图中心线
                    low_middleCL = R2;
                    //下控制入上限,公式：D4*R2
                    low_upCL = Convert.ToDouble(factor.Where(x => x.CGROUP_COUNT == 2).Select(x => x.D4).FirstOrDefault()) * R2;
                    //下控制图下限，公式：D3*R2,因为单值图差值的子组容量是2，控制系数表中D3的值是“-”,所以直接赋值0
                    low_lowCL = 0.0;
                }

                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                List<TBL_SPC_NG_DATA> ng_data_list = new List<TBL_SPC_NG_DATA>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < list.Count; i++)
                {
                    if (!string.IsNullOrEmpty(list[i].CTIME.ToString()))
                    {
                        var date = ChangeDate(Convert.ToDateTime(list[i].CTIME));
                        returnData.NameList.Add(date);

                        //规格下限
                        lsl = Math.Round(low_middleCL * 0.24333, 3, MidpointRounding.AwayFromZero);
                        returnData.low_sl.Add(lsl);

                        //规格上限
                        usl = Math.Round(low_middleCL * 1.75667, 3, MidpointRounding.AwayFromZero);
                        returnData.up_sl.Add(usl);

                        //2倍规格上限
                        usl_2 = Math.Round(low_middleCL * 2.51333, 3, MidpointRounding.AwayFromZero);
                        returnData.up_sl_2.Add(usl_2);

                        //2倍规格下限
                        lsl_2 = Math.Round(low_lowCL + ((low_middleCL - low_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
                        returnData.low_sl_2.Add(lsl_2);

                        //管控下限
                        //因为博敏这边是使用默认的录入值,并且不录入下控制图的上下限，只录入中线，而且系数是写死的，所以不使用上面计算的管控上线，重新计算过，移植到到其他项目就需要使用上面公式：D3*R2计算的
                        returnData.low_cl.Add(0.0);

                        //管控中线
                        returnData.mI_cl.Add(low_middleCL);

                        //管控上限
                        //因为博敏这边是使用默认的录入值,并且不录入下控制图的上下限，只录入中线，而且系数是写死的，所以不使用上面计算的管控上线，重新计算过，移植到到其他项目就需要使用上面公式：D4*R2计算的
                        var upcl = Math.Round(low_middleCL * 3.27, 3, MidpointRounding.AwayFromZero);
                        returnData.up_cl.Add(upcl);

                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.Name = date;
                        data.Value = Convert.ToDouble(list[i].R);
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > low_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        data.CID = 0;


                        var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CDIFF_VALUE_NG_REASON));
                        if (ngdataold != null)
                        {
                            if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                            {
                                data.Color = "(0,255,0)";
                            }
                            else
                            {
                                data.Color = "(255,0,0)";
                            }
                            data.CID = ngdataold.CID;
                            data.error = ngdataold.CDIFF_VALUE_NG_REASON;
                        }
                        else
                        {
                            foreach (var item1 in rules)
                            {
                                //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                                if (item1.CSEQ == 1)
                                {
                                    if (data.Value > upcl || data.Value < 0.0)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                    }
                                }
                                else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.side != data.side) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        //获取前n-1个点的数据
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.up_or_down != data.up_or_down) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 4)//连续14个点交互升降
                                {
                                    if (i >= 13)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                        var is_true = false;
                                        for (int j = 1; j < datas1.Count; j++)
                                        {
                                            if (datas1[j].up_or_down != datas1[j - 1].up_or_down)
                                            {
                                                is_true = true;
                                            }
                                            else
                                            {
                                                is_true = false;
                                                break;
                                            }
                                        }
                                        if (is_true == true)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续14个点交互升降<br>";
                                        }
                                    }
                                }
                                //else if (item1.CTYPE == 5)   //连续3个点，有2个点远离中心线2倍标准差
                                //{
                                //    if (i >= 2)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                //        if (data.Value > usl_2 || data.Value < lsl_2)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts >= 2)
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                //        }
                                //    }
                                //}
                                //else if (item1.CTYPE == 6)    //连续5个点，有4个点远离中心线1倍标准差
                                //{
                                //    if (i >= 4)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                //        if (data.Value > usl || data.Value < lsl)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts >= 4)
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                //        }
                                //    }
                                //}
                                //else if (item1.CTYPE == 7)  //连续n点在中心线在1倍标准差之内
                                //{
                                //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value < usl && x.Value > lsl).Count();
                                //        if (data.Value < usl && data.Value > lsl)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts == Convert.ToInt32(item1.CCOUNT))
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之内<br>";
                                //        }
                                //    }
                                //}
                                //else    //连续n点在中心线的1倍标准差之外
                                //{
                                //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                //        if (data.Value > usl || data.Value < lsl)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts == Convert.ToInt32(item1.CCOUNT))
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之外<br>";
                                //        }
                                //    }
                                //}
                            }
                            if (data.Color == "(255,0,0)")
                            {
                                TBL_SPC_NG_DATA ngdata = new TBL_SPC_NG_DATA();
                                ngdata.CCHART_TYPE = "IMR_CHART";
                                ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                                ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                                ngdata.CWC_ID = characteristic.CWC_ID;
                                ngdata.CTEMP_NAME = temp_name;
                                ngdata.CITEM_NAME = item_name;
                                ngdata.CINPUT_TIME = datas[i].CTIME;
                                ngdata.CINPUT_VALUE = datas[i].CINPUT_VALUE;
                                ngdata.CVALUE_NG_REASON = "";
                                ngdata.CDIFF_VALUE_NG_REASON = data.error;
                                ng_data_list.Add(ngdata);
                                data.CID = ngdata.CID;
                            }
                        }
                        returnData.value_data.Add(data);
                        value_data_list.Add(data);
                    }
                }
                if (ng_data_list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA>(ng_data_list).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "插入SPC异常点数据到数据库失败！";
                        return rst;
                    }
                }

                rst.Datas = returnData;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //获取白晚班数据
        [HttpGet]
        public string ChangeDate(DateTime time)
        {
            var str = "";
            //var date = time.Date;
            //var line1 = Convert.ToDateTime(date.ToString("yyyy-MM-dd") + " 08:00:00");
            //var line2 = Convert.ToDateTime(date.ToString("yyyy-MM-dd") + " 20:00:00");
            //if (time >= line1 && time < line2)
            //{
            //    str = date.ToString("yyyy-MM-dd") + "/白";
            //}
            //if (time < line1)
            //{
            //    str = date.AddDays(-1).ToString("yyyy-MM-dd") + "/晚";
            //}
            //if (time >= line2)
            //{
            //    str = date.ToString("yyyy-MM-dd") + "/晚";
            //}
            str = time.ToString("yyyy-MM-dd HH:mm");
            return str;
        }

        //均值图
        [HttpGet]
        public dynamic Get_Xbar_Datas(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                long limitId = 0;
                long ruleGroupId = 0;
                FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                if (!rstLimit.Success)
                {
                    rst.Success = false;
                    rst.Content = rstLimit.Content;
                    return rst;
                }
                FunctionResult rstRule = GetRuleId(Id, startDate, endDate);
                if (!rstRule.Success)
                {
                    rst.Success = false;
                    rst.Content = rstRule.Content;
                    return rst;
                }
                limitId = Convert.ToInt64(rstLimit.Datas);
                ruleGroupId = Convert.ToInt64(rstRule.Datas);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID && b.CID==limitId,
                    JoinType.Left, a.CID == c.CVARIABLE_ID,
                    JoinType.Left, a.CWC_ID == d.CID,
                    JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,//规格下限
                       a.CSPECIFICATION_UP_LIMIT,//规格上限
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }

                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 1 && a.CGROUP_ID == ruleGroupId && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //var itemNos = characteristic.Select(x => x.CITEM_NO).ToList();
                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();

                //关联料号表
                var Items = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>().Where(x => x.CVARIABLE_ID == characteristic.CID).ToList();
                if (Items.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "该管控限制没有关联料号，找不到数据计算SPC！";
                    return rst;
                }
                var datas = new List<DATA1>();
                if (characteristic.CTYPE == "2")
                {
                    //物理实验室
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = c.CSEQ
                        }).ToList();
                }
                else
                {
                    //IPQC
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = c.CSEQ
                        }).ToList();
                }
                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                var dates = datas.Select(x => x.Date).Distinct().ToList();
                var datas1 = new List<DATA1>();
                foreach (var item in dates)
                {
                    var data = datas.Where(x => x.Date == item).OrderBy(x => x.CSEQ).FirstOrDefault();
                    datas1.Add(data);
                }

                //上控制图中心线
                double up_middleCL = 0;
                //上控制图上限
                double up_upCL = 0;
                //上控制图下限
                double up_lowCL = 0;
                //规格上限
                double u_sl = 0;
                //规格下限
                double l_sl = 0;

                u_sl = Convert.ToDouble(characteristic.CSPECIFICATION_UP_LIMIT);
                l_sl = Convert.ToDouble(characteristic.CSPECIFICATION_LOW_LIMIT);

                up_lowCL = Convert.ToDouble(characteristic.CUCL_CONTROL_LOW_LIMIT);
                up_middleCL = Convert.ToDouble(characteristic.CUCL_CONTROL_MIDDLE);
                up_upCL = Convert.ToDouble(characteristic.CUCL_CONTROL_UP_LIMIT);

                datas1 = datas1.OrderBy(x => x.CTIME).ToList();
                List<XBar_Value> ValueDatas = new List<XBar_Value>();
                //分割出所有的数值
                foreach (var item in datas1)
                {
                    var values = item.CINPUT_VALUE.Split('/');
                    if (values.Count() > 0)
                    {
                        foreach (var item1 in values)
                        {
                            double temp = 0;
                            if (Double.TryParse(item1, out temp))
                            {
                                XBar_Value value = new XBar_Value();
                                value.CDATE = item.Date;
                                //value.CVALUE = Convert.ToDouble(item1);
                                value.CVALUE = temp;
                                value.CTIME = item.CTIME;
                                ValueDatas.Add(value);
                            }
                        }
                    }
                }
                dates = ValueDatas.OrderBy(x => x.CDATE).Select(x => x.CDATE).Distinct().ToList();
                var list = new List<AVERAGE_AND_RANGE1>();
                for (var i = 0; i < dates.Count; i++)
                {
                    AVERAGE_AND_RANGE1 data = new AVERAGE_AND_RANGE1();
                    var values = ValueDatas.Where(x => x.CDATE == dates[i]).ToList();

                    //均值
                    data.X = values.Sum(x => Convert.ToDouble(x.CVALUE)) / values.Count();
                    //极差，均值的极差是子组中的最大值减去最小值
                    var max = values.Max(x => Convert.ToDouble(x.CVALUE));
                    var min = values.Min(x => Convert.ToDouble(x.CVALUE));
                    data.R = max - min;
                    data.CDATE = dates[i];
                    list.Add(data);
                }
                var counts = ValueDatas.Count();
                //总平均值,博敏这边总平均值是所有数值加起来除以所有数值的个数，而不是所有子组平均值加起来在除以子组的个数
                var X2 = ValueDatas.Sum(x => Convert.ToDouble(x.CVALUE)) / counts;
                //平均差值
                var R2 = list.Sum(x => x.R) / list.Count;

                //if (characteristic.CCONTROL_METHOD == "1")
                //{
                //    //上控制图中心线
                //    up_middleCL = X2;
                //    //上控制入上限,公式：D4*R2
                //    up_upCL = Convert.ToDouble(factor.Where(x => x.CGROUP_COUNT == counts).Select(x => x.D4).FirstOrDefault()) * R2;
                //    //上控制图下限，公式：D3*R2,因为博敏这里差值的子组容量最大是6，控制系数表中D3的值是“-”,所以直接赋值0
                //    up_lowCL = 0.0;
                //}

                //计算CPU，博敏这边的CPU计算公式为：(USL-X2)/(3*S),CPL的计算公式是：（X2-LSL）/(3*S)；这里S值得是标准差,所以我们要先算标准差
                //标准差的计算方式是，（每个数值-总平均值）的绝对值再平方一下除以（数据总个数-1），然后累加起来后再开平方
                if (counts < 2)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据，至少需要2条数据才能生成图";
                    return rst;
                }
                double S = 0;
                if (counts > 1)
                {
                    foreach (var item in ValueDatas)
                    {
                        var s = Math.Round(Math.Pow(Math.Abs(Convert.ToDouble(item.CVALUE) - X2), 2) / (counts - 1), 6);
                        S = S + s;
                    }
                }
                else
                {
                    S = 0;
                }

                double S1 = Math.Sqrt(S);

                double CPU = Math.Round((u_sl - X2) / (3 * S1), 6);
                double CPL = Math.Round((X2 - l_sl) / (3 * S1), 6);

                //CPK的值是min(CPU,CPL)
                var CPK = Math.Min(CPU, CPL);

                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();
                returnData.usl_list = new List<double>();
                returnData.lsl_list = new List<double>();

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                List<TBL_SPC_NG_DATA1> ng_data_list = new List<TBL_SPC_NG_DATA1>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < list.Count; i++)
                {
                    returnData.NameList.Add(list[i].CDATE);

                    //规格下限
                    lsl = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                    returnData.low_sl.Add(lsl);

                    //规格上限
                    usl = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                    returnData.up_sl.Add(usl);

                    //2倍规格上限
                    usl_2 = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3), 3, MidpointRounding.AwayFromZero);
                    returnData.up_sl_2.Add(usl_2);

                    //2倍规格下限
                    lsl_2 = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
                    returnData.low_sl_2.Add(lsl_2);

                    //管控下限
                    returnData.low_cl.Add(up_lowCL);

                    //管控中线
                    returnData.mI_cl.Add(up_middleCL);

                    //管控上限
                    returnData.up_cl.Add(up_upCL);

                    //规格上限
                    returnData.usl_list.Add(u_sl);

                    //规格下限
                    returnData.lsl_list.Add(l_sl);

                    Value_Data data = new Value_Data();
                    data.seq = i;
                    data.Name = list[i].CDATE;
                    data.Value = list[i].X;
                    if (i > 0)
                    {
                        var a = value_data_list[i - 1];
                        if (a.Value > data.Value)
                        {
                            data.up_or_down = "down";
                        }
                        else
                        {
                            data.up_or_down = "up";
                        }
                    }
                    if (data.Value > up_middleCL)
                    {
                        data.side = "top";
                    }
                    else
                    {
                        data.side = "bot";
                    }

                    var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CVALUE_NG_REASON));
                    if (ngdataold != null)
                    {
                        if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                        {
                            data.Color = "(0,255,0)";
                        }
                        else
                        {
                            data.Color = "(255,0,0)";
                        }
                        data.CID = ngdataold.CID;
                        data.error = ngdataold.CVALUE_NG_REASON;
                    }
                    else
                    {
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CSEQ == 1)
                            {
                                if (data.Value > up_upCL || data.Value < up_lowCL)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (value_Datas.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (value_Datas.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < value_Datas.Count; j++)
                                    {
                                        if (value_Datas[j].up_or_down != value_Datas[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 5)   //连续3个点，有2个点远离中心线2倍标准差
                            {
                                if (i >= 2)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                    if (data.Value > usl_2 || data.Value < lsl_2)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 >= 2)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 6)    //连续5个点，有4个点远离中心线1倍标准差
                            {
                                if (i >= 4)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 >= 4)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 7)  //连续n点在中心线在1倍标准差之内
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value < usl && x.Value > lsl).Count();
                                    if (data.Value < usl && data.Value > lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 == Convert.ToInt32(item1.CPARAM))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之内<br>";
                                    }
                                }
                            }
                            else    //连续n点在中心线的1倍标准差之外
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 == Convert.ToInt32(item1.CPARAM))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之外<br>";
                                    }
                                }
                            }
                        }

                        if (data.Color == "(255,0,0)")
                        {
                            var values = ValueDatas.Where(x => x.CDATE == data.Name).ToList();
                            TBL_SPC_NG_DATA1 ngdata = new TBL_SPC_NG_DATA1();
                            ngdata.CCHART_TYPE = "Xbar_R_CHART";
                            ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                            ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                            ngdata.CWC_ID = characteristic.CWC_ID;
                            ngdata.CTEMP_NAME = temp_name;
                            ngdata.CITEM_NAME = item_name;
                            ngdata.CINPUT_TIME = datas[i].CTIME;
                            if (values.Count > 0)
                            {
                                for (int j = 1; j <= values.Count; j++)
                                {
                                    if (j == 1)
                                    {
                                        ngdata.CINPUT_VALUE1 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 2)
                                    {
                                        ngdata.CINPUT_VALUE2 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 3)
                                    {
                                        ngdata.CINPUT_VALUE3 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 4)
                                    {
                                        ngdata.CINPUT_VALUE4 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 5)
                                    {
                                        ngdata.CINPUT_VALUE5 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 6)
                                    {
                                        ngdata.CINPUT_VALUE6 = values[j - 1].CVALUE.ToString();
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            ngdata.CVALUE_NG_REASON = data.error;
                            ngdata.CDIFF_VALUE_NG_REASON = "";
                            ng_data_list.Add(ngdata);
                            data.CID = ngdata.CID;
                        }
                    }

                    returnData.value_data.Add(data);
                    value_data_list.Add(data);
                }

                if (ng_data_list.Count > 0)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA1>(ng_data_list).ExecuteCommand();
                }

                returnData.CPK = CPK.ToString();
                returnData.USL = u_sl.ToString();
                returnData.LSL = l_sl.ToString();
                returnData.U_UCL = up_upCL.ToString();
                returnData.U_LCL = up_lowCL.ToString();
                returnData.U_MIDDLE = up_middleCL.ToString();
                returnData.L_LCL = characteristic.CLCL_CONTROL_LOW_LIMIT.ToString();
                returnData.L_UCL = characteristic.CLCL_CONTROL_UP_LIMIT.ToString();
                returnData.L_MIDDLE = characteristic.CLCL_CONTROL_MIDDLE.ToString();
                returnData.CPROCESS_NAME = process_name;
                returnData.CWC_NAME = wc_name;
                returnData.CTEMP_NAME = temp_name;
                returnData.CITEM_NAME = item_name;

                rst.Success = true;
                rst.Datas = returnData;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //均值极差图
        [HttpGet]
        public dynamic Get_Xbar_Datas1(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                long limitId = 0;
                long ruleGroupId = 0;
                FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                if (!rstLimit.Success)
                {
                    rst.Success = false;
                    rst.Content = rstLimit.Content;
                    return rst;
                }
                FunctionResult rstRule = GetRuleId(Id, startDate, endDate);
                if (!rstRule.Success)
                {
                    rst.Success = false;
                    rst.Content = rstRule.Content;
                    return rst;
                }
                limitId = Convert.ToInt64(rstLimit.Datas);
                ruleGroupId = Convert.ToInt64(rstRule.Datas);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID && b.CID==limitId,
                    JoinType.Left, a.CID == c.CVARIABLE_ID,
                    JoinType.Left, a.CWC_ID == d.CID,
                    JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }

                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 2 && a.CGROUP_ID == ruleGroupId && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();

                var datas = new List<DATA1>();

                if (characteristic.CTYPE == "2")
                {
                    //物理实验室
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = c.CSEQ
                        }).ToList();
                }
                else
                {
                    //IPQC
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = c.CSEQ
                        }).ToList();
                }
                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据！";
                    return rst;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                //下控制图中心线
                double low_middleCL = 0;
                //下控制图上限
                double low_upCL = 0;
                //下控制图下限
                double low_lowCL = 0;

                low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);
                low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);

                datas = datas.OrderBy(x => x.CTIME).ToList();
                var dates = datas.Select(x => x.Date).Distinct().ToList();
                var datas1 = new List<DATA1>();
                foreach (var item in dates)
                {
                    var data = datas.Where(x => x.Date == item).OrderBy(x => x.CSEQ).FirstOrDefault();
                    datas1.Add(data);
                }

                datas1 = datas1.OrderBy(x => x.CTIME).ToList();
                List<XBar_Value> ValueDatas = new List<XBar_Value>();
                //分割出所有的数值
                foreach (var item in datas1)
                {
                    var values = item.CINPUT_VALUE.Split('/');
                    if (values.Count() > 0)
                    {
                        foreach (var item1 in values)
                        {
                            double temp = 0;
                            if (Double.TryParse(item1, out temp))
                            {
                                XBar_Value value = new XBar_Value();
                                value.CDATE = item.Date;
                                value.CVALUE = temp;
                                //value.CVALUE = Convert.ToDouble(item1);
                                value.CTIME = item.CTIME;
                                ValueDatas.Add(value);
                            }
                        }
                    }
                }
                dates = ValueDatas.OrderBy(x => x.CDATE).Select(x => x.CDATE).Distinct().ToList();
                var list = new List<AVERAGE_AND_RANGE1>();
                for (var i = 0; i < dates.Count; i++)
                {
                    AVERAGE_AND_RANGE1 data = new AVERAGE_AND_RANGE1();
                    var values = ValueDatas.Where(x => x.CDATE == dates[i]).ToList();

                    //均值
                    data.X = values.Sum(x => Convert.ToDouble(x.CVALUE)) / values.Count();
                    //极差，均值的极差是子组中的最大值减去最小值
                    var max = values.Max(x => Convert.ToDouble(x.CVALUE));
                    var min = values.Min(x => Convert.ToDouble(x.CVALUE));
                    data.R = max - min;
                    data.CDATE = dates[i];
                    list.Add(data);
                }

                //var counts = datas.Where(x => x.Date == dates[0]).Count();
                ////总平均值,博敏这边总平均值是所有数值加起来除以所有数值的个数，而不是所有子组平均值加起来在除以子组的个数
                //var X2 = datas.Sum(x => Convert.ToDouble(x.CINPUT_VALUE)) / datas.Count;
                ////平均差值
                //var R2 = list.Sum(x => x.R) / list.Count;

                //if (characteristic.CCONTROL_METHOD == "1")
                //{
                //    //下控制图中心线
                //    low_middleCL = R2;
                //    //下控制入上限,公式：D4*R2
                //    low_upCL = Convert.ToDouble(factor.Where(x => x.CGROUP_COUNT == counts).Select(x => x.D4).FirstOrDefault()) * R2;
                //    //下控制图下限，公式：D3*R2,因为博敏这里差值的子组容量最大是6，控制系数表中D3的值是“-”,所以直接赋值0
                //    low_lowCL = 0.0;
                //}

                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                List<TBL_SPC_NG_DATA1> ng_data_list = new List<TBL_SPC_NG_DATA1>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < list.Count; i++)
                {
                    returnData.NameList.Add(list[i].CDATE);

                    //规格下限
                    lsl = Math.Round(low_middleCL * 0.63, 3, MidpointRounding.AwayFromZero);
                    returnData.low_sl.Add(lsl);

                    //规格上限
                    usl = Math.Round(low_middleCL * 1.37, 3, MidpointRounding.AwayFromZero);
                    returnData.up_sl.Add(usl);

                    //2倍规格上限
                    usl_2 = Math.Round(low_middleCL * 1.74, 3, MidpointRounding.AwayFromZero);
                    returnData.up_sl_2.Add(usl_2);

                    //2倍规格下限
                    lsl_2 = Math.Round(low_middleCL * 0.26, 3, MidpointRounding.AwayFromZero);
                    returnData.low_sl_2.Add(lsl_2);

                    //管控下限
                    //因为博敏这边是使用默认的录入值,并且不录入下控制图的上下限，只录入中线，而且系数是写死的，所以不使用上面计算的管控上线，重新计算过，移植到到其他项目就需要使用上面公式：D3*R2计算的
                    returnData.low_cl.Add(0.0);

                    //管控中线
                    returnData.mI_cl.Add(low_lowCL);

                    //管控上限
                    var upcl = Math.Round(low_middleCL * 2.11, 3, MidpointRounding.AwayFromZero);
                    returnData.up_cl.Add(upcl);

                    Value_Data data = new Value_Data();
                    data.seq = i;
                    data.Name = list[i].CDATE;
                    data.Value = list[i].R;
                    if (i > 0)
                    {
                        var a = value_data_list[i - 1];
                        if (a.Value > data.Value)
                        {
                            data.up_or_down = "down";
                        }
                        else
                        {
                            data.up_or_down = "up";
                        }
                    }
                    if (data.Value > low_middleCL)
                    {
                        data.side = "top";
                    }
                    else
                    {
                        data.side = "bot";
                    }

                    var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CDIFF_VALUE_NG_REASON));
                    if (ngdataold != null)
                    {
                        if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                        {
                            data.Color = "(0,255,0)";
                        }
                        else
                        {
                            data.Color = "(255,0,0)";
                        }
                        data.CID = ngdataold.CID;
                        data.error = ngdataold.CDIFF_VALUE_NG_REASON;
                    }
                    else
                    {
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CSEQ == 1)
                            {
                                if (data.Value > upcl || data.Value < 0.0)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (valueDatas.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (valueDatas.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < valueDatas.Count; j++)
                                    {
                                        if (valueDatas[j].up_or_down != valueDatas[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                            //else if (item1.CTYPE == 5)   //连续3个点，有2个点远离中心线2倍标准差
                            //{
                            //    if (i >= 2)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                            //        if (data.Value > usl_2 || data.Value < lsl_2)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 >= 2)
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                            //        }
                            //    }
                            //}
                            //else if (item1.CTYPE == 6)    //连续5个点，有4个点远离中心线1倍标准差
                            //{
                            //    if (i >= 4)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value > usl || x.Value < lsl).Count();
                            //        if (data.Value > usl || data.Value < lsl)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 >= 4)
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                            //        }
                            //    }
                            //}
                            //else if (item1.CTYPE == 7)  //连续n点在中心线在1倍标准差之内
                            //{
                            //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value < usl && x.Value > lsl).Count();
                            //        if (data.Value < usl && data.Value > lsl)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 == Convert.ToInt32(item1.CCOUNT))
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之内<br>";
                            //        }
                            //    }
                            //}
                            //else    //连续n点在中心线的1倍标准差之外
                            //{
                            //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value > usl || x.Value < lsl).Count();
                            //        if (data.Value > usl || data.Value < lsl)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 == Convert.ToInt32(item1.CCOUNT))
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之外<br>";
                            //        }
                            //    }
                            //}
                        }
                        if (data.Color == "(255,0,0)")
                        {
                            var values = ValueDatas.Where(x => x.CDATE == data.Name).ToList();
                            TBL_SPC_NG_DATA1 ngdata = new TBL_SPC_NG_DATA1();
                            ngdata.CCHART_TYPE = "Xbar_R_CHART";
                            ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                            ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                            ngdata.CWC_ID = characteristic.CWC_ID;
                            ngdata.CTEMP_NAME = temp_name;
                            ngdata.CITEM_NAME = item_name;
                            ngdata.CINPUT_TIME = datas[i].CTIME;
                            if (values.Count > 0)
                            {
                                for (int j = 1; j <= values.Count; j++)
                                {
                                    if (j == 1)
                                    {
                                        ngdata.CINPUT_VALUE1 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 2)
                                    {
                                        ngdata.CINPUT_VALUE2 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 3)
                                    {
                                        ngdata.CINPUT_VALUE3 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 4)
                                    {
                                        ngdata.CINPUT_VALUE4 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 5)
                                    {
                                        ngdata.CINPUT_VALUE5 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 6)
                                    {
                                        ngdata.CINPUT_VALUE6 = values[j - 1].CVALUE.ToString();
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            ngdata.CVALUE_NG_REASON = "";
                            ngdata.CDIFF_VALUE_NG_REASON = data.error;
                            ng_data_list.Add(ngdata);
                            data.CID = ngdata.CID;
                        }
                    }

                    returnData.value_data.Add(data);
                    value_data_list.Add(data);
                }

                if (ng_data_list.Count > 0)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA1>(ng_data_list).ExecuteCommand();
                }

                rst.Success = true;
                rst.Datas = returnData;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        #region 每天自动跑图调度使用接口

        [HttpGet]
        public dynamic RunSpcChart()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Excute();
                rst.Success = true;
                rst.Content = "执行成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpGet]
        public async void Excute()
        {
            await Task.Run(() => RunChart());
        }

        [HttpGet]
        public void RunChart()
        {
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().ToList();
                var datas1 = datas.Where(x => x.CCHART_TYPE == "IMR_CHART").ToList();
                var datas2 = datas.Where(x => x.CCHART_TYPE == "Xbar_R_CHART").ToList();
                var endDate = DateTime.Now;//Convert.ToDateTime("2023-07-05 08:00:00");
                foreach (var item in datas1)
                {
                    var startDate = DateTime.Now.AddMonths(-1);//默认一个月Convert.ToDateTime("2023-05-01 08:00:00");
                    TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT limit = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == item.CID).First();
                    TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK rule = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == item.CID).First();
                    if (limit != null && rule != null)
                    {
                        if (limit.CDATETIME_CREATED > startDate)
                        {
                            startDate = limit.CDATETIME_CREATED;//如果在一个月内改过上下限，则开始时间=当天修改时间
                        }
                        if (rule.CDATETIME_CREATED > startDate)
                        {
                            startDate = rule.CDATETIME_CREATED;//如果在一个月内改过判异规则，则开始时间=当天修改时间
                        }
                        Auto_IMR_Datas(item.CID, startDate, endDate);
                        Auto_IMR_Datas1(item.CID, startDate, endDate);
                    }
                }
                foreach (var item in datas2)
                {
                    var startDate = DateTime.Now.AddMonths(-1);//Convert.ToDateTime("2023-05-01 08:00:00");
                    TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT limit = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == item.CID).First();
                    TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK rule = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == item.CID).First();
                    if (limit != null && rule != null)
                    {
                        if (limit.CDATETIME_CREATED > startDate)
                        {
                            startDate = limit.CDATETIME_CREATED;//如果在一个月内改过上下限，则开始时间=当天修改时间
                        }
                        if (rule.CDATETIME_CREATED > startDate)
                        {
                            startDate = rule.CDATETIME_CREATED;//如果在一个月内改过判异规则，则开始时间=当天修改时间
                        }
                        Auto_Xbar_Datas(item.CID, startDate, endDate);
                        Auto_Xbar_Datas1(item.CID, startDate, endDate);
                    }
                }
            }
            catch (Exception ex)
            {
                GC.Collect();
            }
        }
        //单值图
        [HttpGet]
        public string Auto_IMR_Datas(long Id, DateTime startDate, DateTime endDate)
        {
            var message = "";
            try
            {
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] { JoinType.Left, a.CID == b.CVARIABLE_ID, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => b.CSTATE == "A" && a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 1 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();
                var datas = new List<DATA>();
                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;
                if (characteristic.CTYPE == "1")
                {
                    //datas = DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM, TBL_QM_ASSAY_LOG, TBL_QM_MEDICINE_TANK>((a, b, c) => new object[] { JoinType.Inner, a.CASSAY_LOG_ID == b.CID, JoinType.Left, b.CMEDICINE_TANK_ID == c.CID }).Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CTASK_STAND_TIME_S >= startDate && b.CTASK_STAND_TIME_E <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                    //.Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CASSAY_TIME, CID = a.CID, CTEMP_NAME = c.CMEDICINE_TANK_NAME, CITEM_NAME = a.CTEMPLATE_ITEM_NAME }).ToList();
                    var table = DBProvider.MainDB.Ado.GetDataTable($@"select ROW_NUMBER()over(partition by b.CBASE_TASK_NO order by b.CASSAY_TIME)as RowIndex,a.CINPUT_VALUE,b.CASSAY_TIME,a.CID,c.CMEDICINE_TANK_NAME,a.CTEMPLATE_ITEM_NAME into #table1 from TBL_QM_ASSAY_LOG_ITEM as a
inner join TBL_QM_ASSAY_LOG as b on a.CASSAY_LOG_ID=b.CID
inner join TBL_QM_MEDICINE_TANK as c on b.CMEDICINE_TANK_ID=c.CID
where  b.CTASK_STAND_TIME_S >= '{startDate}' and b.CTASK_STAND_TIME_E <= '{endDate}' and b.CTASK_STATUS=1 and a.CINPUT_VALUE!='' and a.CINPUT_VALUE is not null
and a.CTEMPLATE_ITEM_CODE = '{characteristic.CITEM_NO}'

select * from #table1 where RowIndex=1");

                    foreach (DataRow item in table.Rows)
                    {
                        DATA data = new DATA();
                        data.CID = Convert.ToInt64(item["CID"]);
                        data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                        data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                        data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                        data.CTIME = Convert.ToDateTime(item["CASSAY_TIME"]);
                        datas.Add(data);
                    }
                }
                else if (characteristic.CTYPE == "2")
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }

                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                //上控制图中心线
                double up_middleCL = 0;
                //上控制图上限
                double up_upCL = 0;
                //上控制图下限
                double up_lowCL = 0;
                //规格上限
                double u_sl = 0;
                //规格下限
                double l_sl = 0;

                u_sl = Convert.ToDouble(characteristic.CSPECIFICATION_UP_LIMIT);
                l_sl = Convert.ToDouble(characteristic.CSPECIFICATION_LOW_LIMIT);

                up_lowCL = Convert.ToDouble(characteristic.CUCL_CONTROL_LOW_LIMIT);
                up_middleCL = Convert.ToDouble(characteristic.CUCL_CONTROL_MIDDLE);
                up_upCL = Convert.ToDouble(characteristic.CUCL_CONTROL_UP_LIMIT);

                //1代表使用公式计算上下限，2代表使用已有的上下限，单值的SPC图上控制图，不管方法方式怎么选择都是用已有的，如果没有维护则一定要维护
                //if (characteristic.CCONTROL_METHOD == "2")
                //{
                //    low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);
                //    low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                //    low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);
                //}

                datas = datas.OrderBy(x => x.CTIME).ToList();

                var list = new List<AVERAGE_AND_RANGE>();
                for (var i = 0; i < datas.Count; i++)
                {
                    AVERAGE_AND_RANGE data = new AVERAGE_AND_RANGE();
                    //均值，单值图的均值就是他本身
                    data.X = Convert.ToDouble(datas[i].CINPUT_VALUE);
                    //极差，单值的极差就是本身减去前一个
                    data.R = 0.0;
                    if (i > 0)
                    {
                        data.R = Math.Abs(Convert.ToDouble(datas[i].CINPUT_VALUE) - Convert.ToDouble(datas[i - 1].CINPUT_VALUE));
                    }
                    list.Add(data);
                }

                //总平均值
                var X2 = list.Sum(x => x.X) / list.Count();
                //平均差值
                //var R2 = list.Sum(x => x.R) / (list.Count() - 1);
                //计算CPU，博敏这边的CPU计算公式为：(USL-X2)/(3*S),这里S值得是标准差,所以我们要先算标准差
                //标准差的计算方式是，每行数据（数据数值-总平均值）的绝对值再平方一下除以（数据总个数-1），然后累加起来后再开平方
                double S = 0;
                var count = datas.Count;
                if (count > 1)
                {
                    foreach (var item in datas)
                    {
                        var s = Math.Round(Math.Pow(Math.Abs(Convert.ToDouble(item.CINPUT_VALUE) - X2), 2) / (count - 1), 4);
                        S = S + s;
                    }
                }
                else
                {
                    S = 0;
                }

                double S1 = Math.Sqrt(S);

                double CPU = Math.Round((u_sl - X2) / (3 * S1), 4);
                double CPL = Math.Round((X2 - l_sl) / (3 * S1), 4);

                //CPK的值是min(CPU,CPL)
                var CPK = Math.Min(CPU, CPL);

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;

                //规格下限
                lsl = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);

                //规格上限
                usl = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);

                //2倍规格上限
                usl_2 = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3), 3, MidpointRounding.AwayFromZero);

                //2倍规格下限
                lsl_2 = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3), 3, MidpointRounding.AwayFromZero);

                List<TBL_SPC_NG_DATA> ng_data_list = new List<TBL_SPC_NG_DATA>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < datas.Count; i++)
                {
                    if (!string.IsNullOrEmpty(datas[i].CTIME.ToString()))
                    {
                        var date = ChangeDate(Convert.ToDateTime(datas[i].CTIME));

                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.Name = date;
                        data.Value = Convert.ToDouble(datas[i].CINPUT_VALUE);
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > up_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        data.CID = 0;
                        var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CVALUE_NG_REASON));
                        if (ngdataold != null)
                        {
                            if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                            {
                                data.Color = "(0,255,0)";
                            }
                            else
                            {
                                data.Color = "(255,0,0)";
                            }
                            data.CID = ngdataold.CID;
                            data.error = ngdataold.CVALUE_NG_REASON;
                        }
                        else
                        {
                            foreach (var item1 in rules)
                            {
                                //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                                if (item1.CSEQ == 1)
                                {
                                    if (data.Value > up_upCL || data.Value < up_lowCL)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                    }
                                }
                                else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.side != data.side) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        //获取前n-1个点的数据
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.up_or_down != data.up_or_down) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 4)//连续14个点交互升降
                                {
                                    if (i >= 13)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                        var is_true = false;
                                        for (int j = 1; j < datas1.Count; j++)
                                        {
                                            if (datas1[j].up_or_down != datas1[j - 1].up_or_down)
                                            {
                                                is_true = true;
                                            }
                                            else
                                            {
                                                is_true = false;
                                                break;
                                            }
                                        }
                                        if (is_true == true)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续14个点交互升降<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 5)   //连续3个点，有2个点远离中心线2倍标准差
                                {
                                    if (i >= 2)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                        if (data.Value > usl_2 || data.Value < lsl_2)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts >= 2)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 6)    //连续5个点，有4个点远离中心线1倍标准差
                                {
                                    if (i >= 4)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                        if (data.Value > usl || data.Value < lsl)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts >= 4)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 7)  //连续n点在中心线在1倍标准差之内
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value < usl && x.Value > lsl).Count();
                                        if (data.Value < usl && data.Value > lsl)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts == Convert.ToInt32(item1.CPARAM))
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之内<br>";
                                        }
                                    }
                                }
                                else    //连续n点在中心线的1倍标准差之外
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                        if (data.Value > usl || data.Value < lsl)
                                        {
                                            counts = counts + 1;
                                        }
                                        if (counts == Convert.ToInt32(item1.CPARAM))
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之外<br>";
                                        }
                                    }
                                }
                            }
                            if (data.Color == "(255,0,0)")
                            {
                                TBL_SPC_NG_DATA ngdata = new TBL_SPC_NG_DATA();
                                ngdata.CCHART_TYPE = "IMR_CHART";
                                ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                                ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                                ngdata.CWC_ID = characteristic.CWC_ID;
                                ngdata.CTEMP_NAME = temp_name;
                                ngdata.CITEM_NAME = item_name;
                                ngdata.CINPUT_TIME = datas[i].CTIME;
                                ngdata.CINPUT_VALUE = datas[i].CINPUT_VALUE;
                                ngdata.CVALUE_NG_REASON = data.error;
                                ngdata.CDIFF_VALUE_NG_REASON = "";
                                ng_data_list.Add(ngdata);
                                data.CID = ngdata.CID;
                            }
                        }
                        value_data_list.Add(data);
                    }
                }
                if (ng_data_list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA>(ng_data_list).ExecuteCommand();
                }

                message = "成功";
            }
            catch (Exception ex)
            {
                message = "失败：ID:" + Id + ";" + ex.Message;
            }
            return message;
        }

        //单值差值图
        [HttpGet]
        public string Auto_IMR_Datas1(long Id, DateTime startDate, DateTime endDate)
        {
            var message = "";
            try
            {
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] { JoinType.Left, a.CID == b.CVARIABLE_ID, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => b.CSTATE == "A" && a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 2 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();

                var datas = new List<DATA>();
                if (characteristic.CTYPE == "1")
                {
                    //datas = DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM, TBL_QM_ASSAY_LOG, TBL_QM_MEDICINE_TANK>((a, b, c) => new object[] { JoinType.Inner, a.CASSAY_LOG_ID == b.CID, JoinType.Left, b.CMEDICINE_TANK_ID == c.CID }).Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CTASK_STAND_TIME_S >= startDate && b.CTASK_STAND_TIME_E <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                    //.Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CASSAY_TIME, CID = a.CID, CTEMP_NAME = c.CMEDICINE_TANK_NAME, CITEM_NAME = a.CTEMPLATE_ITEM_NAME }).ToList();
                    var table = DBProvider.MainDB.Ado.GetDataTable($@"select ROW_NUMBER()over(partition by b.CBASE_TASK_NO order by b.CASSAY_TIME)as RowIndex,a.CINPUT_VALUE,b.CASSAY_TIME,a.CID,c.CMEDICINE_TANK_NAME,a.CTEMPLATE_ITEM_NAME into #table1 from TBL_QM_ASSAY_LOG_ITEM as a
inner join TBL_QM_ASSAY_LOG as b on a.CASSAY_LOG_ID=b.CID
inner join TBL_QM_MEDICINE_TANK as c on b.CMEDICINE_TANK_ID=c.CID
where  b.CTASK_STAND_TIME_S >= '{startDate}' and b.CTASK_STAND_TIME_E <= '{endDate}' and b.CTASK_STATUS=1 and a.CINPUT_VALUE!='' and a.CINPUT_VALUE is not null
and a.CTEMPLATE_ITEM_CODE = '{characteristic.CITEM_NO}'

select * from #table1 where RowIndex=1");

                    foreach (DataRow item in table.Rows)
                    {
                        DATA data = new DATA();
                        data.CID = Convert.ToInt64(item["CID"]);
                        data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                        data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                        data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                        data.CTIME = Convert.ToDateTime(item["CASSAY_TIME"]);
                        datas.Add(data);
                    }

                }
                else if (characteristic.CTYPE == "2")
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }

                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                //下控制图中心线
                double low_middleCL = 0;
                //下控制图上限
                double low_upCL = 0;
                //下控制图下限
                double low_lowCL = 0;

                low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);
                low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);

                datas = datas.OrderBy(x => x.CTIME).ToList();
                var list = new List<AVERAGE_AND_RANGE>();
                for (var i = 0; i < datas.Count; i++)
                {
                    AVERAGE_AND_RANGE data = new AVERAGE_AND_RANGE();
                    //均值，单值图的均值就是他本身
                    data.X = Convert.ToDouble(datas[i].CINPUT_VALUE);
                    //极差，单值的极差就是本身减去前一个
                    data.R = 0.0;
                    if (i > 0)
                    {
                        data.R = Math.Abs(Convert.ToDouble(datas[i].CINPUT_VALUE) - Convert.ToDouble(datas[i - 1].CINPUT_VALUE));
                    }
                    data.CTIME = datas[i].CTIME;
                    list.Add(data);
                }

                //总平均值
                var X2 = list.Sum(x => x.X) / list.Count;
                //平均差值
                var R2 = list.Sum(x => x.R) / (list.Count - 1);

                if (characteristic.CCONTROL_METHOD == "1")
                {
                    //下控制图中心线
                    low_middleCL = R2;
                    //下控制入上限,公式：D4*R2
                    low_upCL = Convert.ToDouble(factor.Where(x => x.CGROUP_COUNT == 2).Select(x => x.D4).FirstOrDefault()) * R2;
                    //下控制图下限，公式：D3*R2,因为单值图差值的子组容量是2，控制系数表中D3的值是“-”,所以直接赋值0
                    low_lowCL = 0.0;
                }

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                //规格下限
                lsl = Math.Round(low_middleCL * 0.24333, 3, MidpointRounding.AwayFromZero);

                //规格上限
                usl = Math.Round(low_middleCL * 1.75667, 3, MidpointRounding.AwayFromZero);

                //2倍规格上限
                usl_2 = Math.Round(low_middleCL * 2.51333, 3, MidpointRounding.AwayFromZero);

                //2倍规格下限
                lsl_2 = Math.Round(low_lowCL + ((low_middleCL - low_lowCL) / 3), 3, MidpointRounding.AwayFromZero);

                //管控上限
                var upcl = Math.Round(low_middleCL * 3.27, 3, MidpointRounding.AwayFromZero);

                List<TBL_SPC_NG_DATA> ng_data_list = new List<TBL_SPC_NG_DATA>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < list.Count; i++)
                {
                    if (!string.IsNullOrEmpty(list[i].CTIME.ToString()))
                    {
                        var date = ChangeDate(Convert.ToDateTime(list[i].CTIME));

                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.Name = date;
                        data.Value = Convert.ToDouble(list[i].R);
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > low_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        data.CID = 0;

                        var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CDIFF_VALUE_NG_REASON));
                        if (ngdataold != null)
                        {
                            if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                            {
                                data.Color = "(0,255,0)";
                            }
                            else
                            {
                                data.Color = "(255,0,0)";
                            }
                            data.CID = ngdataold.CID;
                            data.error = ngdataold.CDIFF_VALUE_NG_REASON;
                        }
                        else
                        {
                            foreach (var item1 in rules)
                            {
                                //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                                if (item1.CSEQ == 1)
                                {
                                    if (data.Value > upcl || data.Value < 0.0)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                    }
                                }
                                else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.side != data.side) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                                {
                                    if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                    {
                                        //获取前n-1个点的数据
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                        if (datas1.Any(x => x.up_or_down != data.up_or_down) == false)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                        }
                                    }
                                }
                                else if (item1.CSEQ == 4)//连续14个点交互升降
                                {
                                    if (i >= 13)
                                    {
                                        var datas1 = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                        var is_true = false;
                                        for (int j = 1; j < datas1.Count; j++)
                                        {
                                            if (datas1[j].up_or_down != datas1[j - 1].up_or_down)
                                            {
                                                is_true = true;
                                            }
                                            else
                                            {
                                                is_true = false;
                                                break;
                                            }
                                        }
                                        if (is_true == true)
                                        {
                                            data.Color = "(255,0,0)";
                                            data.error = data.error + "连续14个点交互升降<br>";
                                        }
                                    }
                                }
                                //else if (item1.CTYPE == 5)   //连续3个点，有2个点远离中心线2倍标准差
                                //{
                                //    if (i >= 2)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                //        if (data.Value > usl_2 || data.Value < lsl_2)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts >= 2)
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                //        }
                                //    }
                                //}
                                //else if (item1.CTYPE == 6)    //连续5个点，有4个点远离中心线1倍标准差
                                //{
                                //    if (i >= 4)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                //        if (data.Value > usl || data.Value < lsl)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts >= 4)
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                //        }
                                //    }
                                //}
                                //else if (item1.CTYPE == 7)  //连续n点在中心线在1倍标准差之内
                                //{
                                //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value < usl && x.Value > lsl).Count();
                                //        if (data.Value < usl && data.Value > lsl)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts == Convert.ToInt32(item1.CCOUNT))
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之内<br>";
                                //        }
                                //    }
                                //}
                                //else    //连续n点在中心线的1倍标准差之外
                                //{
                                //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                //    {
                                //        var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                //        var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                //        if (data.Value > usl || data.Value < lsl)
                                //        {
                                //            counts = counts + 1;
                                //        }
                                //        if (counts == Convert.ToInt32(item1.CCOUNT))
                                //        {
                                //            data.Color = "(255,0,0)";
                                //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之外<br>";
                                //        }
                                //    }
                                //}
                            }
                            if (data.Color == "(255,0,0)")
                            {
                                TBL_SPC_NG_DATA ngdata = new TBL_SPC_NG_DATA();
                                ngdata.CCHART_TYPE = "IMR_CHART";
                                ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                                ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                                ngdata.CWC_ID = characteristic.CWC_ID;
                                ngdata.CTEMP_NAME = temp_name;
                                ngdata.CITEM_NAME = item_name;
                                ngdata.CINPUT_TIME = datas[i].CTIME;
                                ngdata.CINPUT_VALUE = datas[i].CINPUT_VALUE;
                                ngdata.CVALUE_NG_REASON = "";
                                ngdata.CDIFF_VALUE_NG_REASON = data.error;
                                ng_data_list.Add(ngdata);
                                data.CID = ngdata.CID;
                            }
                        }
                        value_data_list.Add(data);
                    }
                }

                if (ng_data_list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA>(ng_data_list).ExecuteCommand();

                }

                message = "成功";
            }
            catch (Exception ex)
            {
                message = "失败，ID:" + Id + ";" + ex.Message;
            }
            return message;
        }

        //均值图
        [HttpGet]
        public string Auto_Xbar_Datas(long Id, DateTime startDate, DateTime endDate)
        {
            var message = "";
            try
            {
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] { JoinType.Left, a.CID == b.CVARIABLE_ID, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => b.CSTATE == "A" && a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                if (characteristic == null)
                {
                    message = "失败：ID:" + Id + "；查不到这个管控限制的数据";
                    return message;
                }

                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 1 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //var itemNos = characteristic.Select(x => x.CITEM_NO).ToList();
                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();

                //关联料号表
                var Items = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>().Where(x => x.CVARIABLE_ID == characteristic.CID).ToList();
                if (Items.Count < 1)
                {
                    message = "失败：ID:" + Id + "；该管控限制没有关联料号，找不到数据计算SPC！";
                    return message;
                }

                var datas = new List<DATA1>();
                if (characteristic.CTYPE == "2")
                {
                    //物理实验室
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = c.CSEQ
                        }).ToList();
                }
                else
                {
                    //IPQC
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = c.CSEQ
                        }).ToList();
                }
                if (datas.Count < 1)
                {
                    message = "失败：ID:" + Id + "；未找到数据！";
                    return message;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;
                var dates = datas.Select(x => x.Date).Distinct().ToList();
                var datas1 = new List<DATA1>();
                foreach (var item in dates)
                {
                    var data = datas.Where(x => x.Date == item).OrderBy(x => x.CSEQ).FirstOrDefault();
                    datas1.Add(data);
                }
                //上控制图中心线
                double up_middleCL = 0;
                //上控制图上限
                double up_upCL = 0;
                //上控制图下限
                double up_lowCL = 0;
                //规格上限
                double u_sl = 0;
                //规格下限
                double l_sl = 0;

                u_sl = Convert.ToDouble(characteristic.CSPECIFICATION_UP_LIMIT);
                l_sl = Convert.ToDouble(characteristic.CSPECIFICATION_LOW_LIMIT);

                up_lowCL = Convert.ToDouble(characteristic.CUCL_CONTROL_LOW_LIMIT);
                up_middleCL = Convert.ToDouble(characteristic.CUCL_CONTROL_MIDDLE);
                up_upCL = Convert.ToDouble(characteristic.CUCL_CONTROL_UP_LIMIT);

                datas1 = datas1.OrderBy(x => x.CTIME).ToList();
                List<XBar_Value> ValueDatas = new List<XBar_Value>();
                //分割出所有的数值
                foreach (var item in datas1)
                {
                    var values = item.CINPUT_VALUE.Split('/');
                    if (values.Count() > 0)
                    {
                        foreach (var item1 in values)
                        {
                            double temp = 0;
                            if (Double.TryParse(item1, out temp))
                            {
                                XBar_Value value = new XBar_Value();
                                value.CDATE = item.Date;
                                //value.CVALUE = Convert.ToDouble(item1);
                                value.CVALUE = temp;
                                value.CTIME = item.CTIME;
                                ValueDatas.Add(value);
                            }
                        }
                    }
                }
                dates = ValueDatas.OrderBy(x => x.CDATE).Select(x => x.CDATE).Distinct().ToList();
                var list = new List<AVERAGE_AND_RANGE1>();
                for (var i = 0; i < dates.Count; i++)
                {
                    AVERAGE_AND_RANGE1 data = new AVERAGE_AND_RANGE1();
                    var values = ValueDatas.Where(x => x.CDATE == dates[i]).ToList();

                    //均值
                    data.X = values.Sum(x => Convert.ToDouble(x.CVALUE)) / values.Count();
                    //极差，均值的极差是子组中的最大值减去最小值
                    var max = values.Max(x => Convert.ToDouble(x.CVALUE));
                    var min = values.Min(x => Convert.ToDouble(x.CVALUE));
                    data.R = max - min;
                    data.CDATE = dates[i];
                    list.Add(data);
                }
                var counts = ValueDatas.Count();
                if (counts == 0)
                {
                    message = "失败：ID:" + Id + "；未找到数据";
                    return message;
                }

                //总平均值,博敏这边总平均值是所有数值加起来除以所有数值的个数，而不是所有子组平均值加起来在除以子组的个数
                var X2 = ValueDatas.Sum(x => Convert.ToDouble(x.CVALUE)) / counts;
                //平均差值
                var R2 = list.Sum(x => x.R) / list.Count;

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                //规格下限
                lsl = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);

                //规格上限
                usl = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);

                //2倍规格上限
                usl_2 = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3), 3, MidpointRounding.AwayFromZero);

                //2倍规格下限
                lsl_2 = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
                List<TBL_SPC_NG_DATA1> ng_data_list = new List<TBL_SPC_NG_DATA1>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < list.Count; i++)
                {
                    Value_Data data = new Value_Data();
                    data.seq = i;
                    data.Name = list[i].CDATE;
                    data.Value = list[i].X;
                    if (i > 0)
                    {
                        var a = value_data_list[i - 1];
                        if (a.Value > data.Value)
                        {
                            data.up_or_down = "down";
                        }
                        else
                        {
                            data.up_or_down = "up";
                        }
                    }
                    if (data.Value > up_middleCL)
                    {
                        data.side = "top";
                    }
                    else
                    {
                        data.side = "bot";
                    }

                    var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CVALUE_NG_REASON));
                    if (ngdataold != null)
                    {
                        if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                        {
                            data.Color = "(0,255,0)";
                        }
                        else
                        {
                            data.Color = "(255,0,0)";
                        }
                        data.CID = ngdataold.CID;
                        data.error = ngdataold.CVALUE_NG_REASON;
                    }
                    else
                    {
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CSEQ == 1)
                            {
                                if (data.Value > up_upCL || data.Value < up_lowCL)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (value_Datas.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (value_Datas.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < value_Datas.Count; j++)
                                    {
                                        if (value_Datas[j].up_or_down != value_Datas[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 5)   //连续3个点，有2个点远离中心线2倍标准差
                            {
                                if (i >= 2)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                    if (data.Value > usl_2 || data.Value < lsl_2)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 >= 2)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 6)    //连续5个点，有4个点远离中心线1倍标准差
                            {
                                if (i >= 4)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 >= 4)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 7)  //连续n点在中心线在1倍标准差之内
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value < usl && x.Value > lsl).Count();
                                    if (data.Value < usl && data.Value > lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 == Convert.ToInt32(item1.CPARAM))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之内<br>";
                                    }
                                }
                            }
                            else    //连续n点在中心线的1倍标准差之外
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 == Convert.ToInt32(item1.CPARAM))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "点在中心线在1倍标准差之外<br>";
                                    }
                                }
                            }
                        }

                        if (data.Color == "(255,0,0)")
                        {
                            var values = ValueDatas.Where(x => x.CDATE == data.Name).ToList();
                            TBL_SPC_NG_DATA1 ngdata = new TBL_SPC_NG_DATA1();
                            ngdata.CCHART_TYPE = "Xbar_R_CHART";
                            ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                            ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                            ngdata.CWC_ID = characteristic.CWC_ID;
                            ngdata.CTEMP_NAME = temp_name;
                            ngdata.CITEM_NAME = item_name;
                            ngdata.CINPUT_TIME = datas[i].CTIME;
                            if (values.Count > 0)
                            {
                                for (int j = 1; j <= values.Count; j++)
                                {
                                    if (j == 1)
                                    {
                                        ngdata.CINPUT_VALUE1 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 2)
                                    {
                                        ngdata.CINPUT_VALUE2 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 3)
                                    {
                                        ngdata.CINPUT_VALUE3 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 4)
                                    {
                                        ngdata.CINPUT_VALUE4 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 5)
                                    {
                                        ngdata.CINPUT_VALUE5 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 6)
                                    {
                                        ngdata.CINPUT_VALUE6 = values[j - 1].CVALUE.ToString();
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            ngdata.CVALUE_NG_REASON = data.error;
                            ngdata.CDIFF_VALUE_NG_REASON = "";
                            ng_data_list.Add(ngdata);
                            data.CID = ngdata.CID;
                        }
                    }
                    value_data_list.Add(data);
                }
                if (ng_data_list.Count > 0)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA1>(ng_data_list).ExecuteCommand();
                }

                message = "成功";
            }
            catch (Exception ex)
            {
                message = "失败：ID:" + Id + "；" + ex.Message;
            }
            return message;
        }

        //均值极差图
        [HttpGet]
        public string Auto_Xbar_Datas1(long Id, DateTime startDate, DateTime endDate)
        {
            var message = "";
            try
            {
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_PROCESS>((a, b, c, d, e) => new object[] { JoinType.Left, a.CID == b.CVARIABLE_ID, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, a.CPROCESS_ID == e.CID })
                    .Where((a, b, c, d, e) => b.CSTATE == "A" && a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       a.CSPECIFICATION_STANDARD,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CPROCESS_NAME, "/")
                   }).First();

                if (characteristic == null)
                {
                    message = "失败：ID:" + Id + "；未找到数据！";
                    return message;
                }

                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;

                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 2 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();

                //控制系数表数据
                var factor = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_FACTOR>().ToList();

                var datas = new List<DATA1>();

                if (characteristic.CTYPE == "2")
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1 { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"), Date = SqlFunc.ToString(b.CINSPECT_TIME).Substring(0, 10), CSEQ = c.CSEQ }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Inner, b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID })
                        .Where((a, b, c, d) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d) => new DATA1 { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"), Date = SqlFunc.ToString(b.CINSPECT_TIME).Substring(0, 10), CSEQ = c.CSEQ }).ToList();
                }

                if (datas.Count < 1)
                {
                    message = "失败：ID:" + Id + "；未找到数据！";
                    return message;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;

                //下控制图中心线
                double low_middleCL = 0;
                //下控制图上限
                double low_upCL = 0;
                //下控制图下限
                double low_lowCL = 0;

                low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);
                low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);

                datas = datas.OrderBy(x => x.CTIME).ToList();
                var dates = datas.Select(x => x.Date).Distinct().ToList();
                var datas1 = new List<DATA1>();
                foreach (var item in dates)
                {
                    var data = datas.Where(x => x.Date == item).OrderBy(x => x.CSEQ).FirstOrDefault();
                    datas1.Add(data);
                }

                datas1 = datas1.OrderBy(x => x.CTIME).ToList();
                List<XBar_Value> ValueDatas = new List<XBar_Value>();
                //分割出所有的数值
                foreach (var item in datas1)
                {
                    var values = item.CINPUT_VALUE.Split('/');
                    if (values.Count() > 0)
                    {
                        foreach (var item1 in values)
                        {
                            double temp = 0;
                            if (Double.TryParse(item1, out temp))
                            {
                                XBar_Value value = new XBar_Value();
                                value.CDATE = item.Date;
                                //value.CVALUE = Convert.ToDouble(item1);
                                value.CVALUE = temp;
                                value.CTIME = item.CTIME;
                                ValueDatas.Add(value);
                            }
                        }
                    }
                }
                dates = ValueDatas.OrderBy(x => x.CDATE).Select(x => x.CDATE).Distinct().ToList();
                var list = new List<AVERAGE_AND_RANGE1>();
                for (var i = 0; i < dates.Count; i++)
                {
                    AVERAGE_AND_RANGE1 data = new AVERAGE_AND_RANGE1();
                    var values = ValueDatas.Where(x => x.CDATE == dates[i]).ToList();

                    //均值
                    data.X = values.Sum(x => Convert.ToDouble(x.CVALUE)) / values.Count();
                    //极差，均值的极差是子组中的最大值减去最小值
                    var max = values.Max(x => Convert.ToDouble(x.CVALUE));
                    var min = values.Min(x => Convert.ToDouble(x.CVALUE));
                    data.R = max - min;
                    data.CDATE = dates[i];
                    list.Add(data);
                }
                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                //规格下限
                lsl = Math.Round(low_middleCL * 0.63, 3, MidpointRounding.AwayFromZero);

                //规格上限
                usl = Math.Round(low_middleCL * 1.37, 3, MidpointRounding.AwayFromZero);

                //2倍规格上限
                usl_2 = Math.Round(low_middleCL * 1.74, 3, MidpointRounding.AwayFromZero);

                //2倍规格下限
                lsl_2 = Math.Round(low_middleCL * 0.26, 3, MidpointRounding.AwayFromZero);

                //管控下限
                //因为博敏这边是使用默认的录入值,并且不录入下控制图的上下限，只录入中线，而且系数是写死的，所以不使用上面计算的管控上线，重新计算过，移植到到其他项目就需要使用上面公式：D3*R2计算的
                low_lowCL = 0.0;

                //管控上限
                low_upCL = Math.Round(low_middleCL * 2.11, 3, MidpointRounding.AwayFromZero);

                List<TBL_SPC_NG_DATA1> ng_data_list = new List<TBL_SPC_NG_DATA1>();
                var ngdatas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1>().Where(x => x.CPROCESS_ID == characteristic.CPROCESS_ID && x.CWC_ID == characteristic.CWC_ID && x.CTEMP_NAME == temp_name && x.CITEM_NAME == item_name).ToList();
                for (var i = 0; i < list.Count; i++)
                {
                    Value_Data data = new Value_Data();
                    data.seq = i;
                    data.Name = list[i].CDATE;
                    data.Value = list[i].R;
                    if (i > 0)
                    {
                        var a = value_data_list[i - 1];
                        if (a.Value > data.Value)
                        {
                            data.up_or_down = "down";
                        }
                        else
                        {
                            data.up_or_down = "up";
                        }
                    }
                    if (data.Value > low_middleCL)
                    {
                        data.side = "top";
                    }
                    else
                    {
                        data.side = "bot";
                    }

                    var ngdataold = ngdatas.FirstOrDefault(x => x.CINPUT_TIME == datas[i].CTIME && !string.IsNullOrEmpty(x.CDIFF_VALUE_NG_REASON));
                    if (ngdataold != null)
                    {
                        if (ngdataold.CQUALITY_AUDIT_STATUS == 1)
                        {
                            data.Color = "(0,255,0)";
                        }
                        else
                        {
                            data.Color = "(255,0,0)";
                        }
                        data.CID = ngdataold.CID;
                        data.error = ngdataold.CDIFF_VALUE_NG_REASON;
                    }
                    else
                    {
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CSEQ == 1)
                            {
                                if (data.Value > low_upCL || data.Value < 0.0)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CSEQ == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (valueDatas.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CPARAM) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CPARAM) + 1) && x.seq < i).ToList();
                                    if (valueDatas.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CPARAM + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CSEQ == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < valueDatas.Count; j++)
                                    {
                                        if (valueDatas[j].up_or_down != valueDatas[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                            //else if (item1.CTYPE == 5)   //连续3个点，有2个点远离中心线2倍标准差
                            //{
                            //    if (i >= 2)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                            //        if (data.Value > usl_2 || data.Value < lsl_2)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 >= 2)
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                            //        }
                            //    }
                            //}
                            //else if (item1.CTYPE == 6)    //连续5个点，有4个点远离中心线1倍标准差
                            //{
                            //    if (i >= 4)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value > usl || x.Value < lsl).Count();
                            //        if (data.Value > usl || data.Value < lsl)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 >= 4)
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                            //        }
                            //    }
                            //}
                            //else if (item1.CTYPE == 7)  //连续n点在中心线在1倍标准差之内
                            //{
                            //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value < usl && x.Value > lsl).Count();
                            //        if (data.Value < usl && data.Value > lsl)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 == Convert.ToInt32(item1.CCOUNT))
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之内<br>";
                            //        }
                            //    }
                            //}
                            //else    //连续n点在中心线的1倍标准差之外
                            //{
                            //    if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                            //    {
                            //        var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                            //        var counts1 = valueDatas.Where(x => x.Value > usl || x.Value < lsl).Count();
                            //        if (data.Value > usl || data.Value < lsl)
                            //        {
                            //            counts1 = counts1 + 1;
                            //        }
                            //        if (counts1 == Convert.ToInt32(item1.CCOUNT))
                            //        {
                            //            data.Color = "(255,0,0)";
                            //            data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之外<br>";
                            //        }
                            //    }
                            //}
                        }
                        if (data.Color == "(255,0,0)")
                        {
                            var values = ValueDatas.Where(x => x.CDATE == data.Name).ToList();
                            TBL_SPC_NG_DATA1 ngdata = new TBL_SPC_NG_DATA1();
                            ngdata.CCHART_TYPE = "Xbar_R_CHART";
                            ngdata.CTYPE = Convert.ToInt32(characteristic.CTYPE);
                            ngdata.CPROCESS_ID = characteristic.CPROCESS_ID;
                            ngdata.CWC_ID = characteristic.CWC_ID;
                            ngdata.CTEMP_NAME = temp_name;
                            ngdata.CITEM_NAME = item_name;
                            ngdata.CINPUT_TIME = datas[i].CTIME;
                            if (values.Count > 0)
                            {
                                for (int j = 1; j <= values.Count; j++)
                                {
                                    if (j == 1)
                                    {
                                        ngdata.CINPUT_VALUE1 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 2)
                                    {
                                        ngdata.CINPUT_VALUE2 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 3)
                                    {
                                        ngdata.CINPUT_VALUE3 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 4)
                                    {
                                        ngdata.CINPUT_VALUE4 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 5)
                                    {
                                        ngdata.CINPUT_VALUE5 = values[j - 1].CVALUE.ToString();
                                    }
                                    else if (j == 6)
                                    {
                                        ngdata.CINPUT_VALUE6 = values[j - 1].CVALUE.ToString();
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            ngdata.CVALUE_NG_REASON = "";
                            ngdata.CDIFF_VALUE_NG_REASON = data.error;
                            ng_data_list.Add(ngdata);
                            data.CID = ngdata.CID;
                        }
                    }

                    value_data_list.Add(data);
                }
                if (ng_data_list.Count > 0)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_NG_DATA1>(ng_data_list).ExecuteCommand();
                }

                message = "成功";
            }
            catch (Exception ex)
            {
                message = "失败：ID:" + Id + "；" + ex.Message;
            }
            return message;
        }

        #endregion

        [HttpGet]
        public string DateTimeByWeekAndYear(int week, int year)
        {
            //获取当前年第一天
            DateTime someTime = Convert.ToDateTime(year.ToString() + "-01-01");

            int i = someTime.DayOfWeek - DayOfWeek.Monday;
            if (i == -1) i = 6;// i值 > = 0 ，因为枚举原因，Sunday排在最前，此时Sunday-Monday=-1，必须+7=6。
            TimeSpan ts = new TimeSpan(i, 0, 0, 0);

            //获取第N周的星期一
            var someTime1 = someTime.Subtract(ts).AddDays((week - 1) * 7);
            //获得星期几
            var someTime2 = someTime1.AddDays(7);
            //返回这一周的开始日期和结束日期
            return someTime1.ToString("yyyy-MM-dd") + ";" + someTime2.ToString("yyyy-MM-dd");
        }

        //单值CPK管控
        [HttpGet]
        public dynamic GetSampleMonthCpk(string type, int year, int monthOrWeek)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var startDate = "";
                //实际结束日期要大一天，方便数据查询
                var endDate = "";
                if (type == "MONTH")
                {
                    startDate = year.ToString() + "-" + monthOrWeek.ToString() + "-01";
                    endDate = Convert.ToDateTime(startDate).AddMonths(1).Date.ToString("yyyy-MM-dd");
                }
                else
                {
                    var str = DateTimeByWeekAndYear(monthOrWeek, year);
                    var str1 = str.Split(';');
                    startDate = str1[0];
                    endDate = str1[1];
                }

                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_SPC_MONTH_CPK] '{type}','{startDate}','{endDate}'");

                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        //均值CPK管控
        public dynamic GetAvgMonthCpk(string type, int year, int monthOrWeek)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var startDate = "";
                //实际结束日期要大一天，方便数据查询
                var endDate = "";
                //返回界面显示结束日期
                var endDate1 = "";
                var typename = "";
                if (type == "MONTH")
                {
                    startDate = year.ToString() + "-" + monthOrWeek.ToString() + "-01";
                    endDate = Convert.ToDateTime(startDate).AddMonths(1).Date.ToString("yyyy-MM-dd");
                    endDate1 = Convert.ToDateTime(startDate).AddMonths(1).AddDays(-1).Date.ToString("yyyy-MM-dd");
                    typename = "月";
                }
                else
                {
                    var str = DateTimeByWeekAndYear(monthOrWeek, year);
                    var str1 = str.Split(';');
                    startDate = str1[0];
                    endDate = str1[1];
                    endDate1 = endDate;
                    typename = "周";
                }

                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec SP_SPC_MONTH_CPK1 '{startDate}','{endDate}'");
                if (datas.Rows.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未查找到任何数据！";
                    return rst;
                }
                var datas1 = new List<Month_Data>();
                foreach (DataRow row in datas.Rows)
                {
                    var data = new Month_Data();
                    data.CTEMPLATE_ITEM_NAME = row["CTEMPLATE_ITEM_NAME"].ToString();
                    data.CINPUT_VALUE = row["CINPUT_VALUE"].ToString();
                    data.CDATE = row["CDATE"].ToString();
                    data.CITEM_ID = row["CITEM_ID"].ToString();
                    data.CPROCESS_NAME = row["CPROCESS_NAME"].ToString();
                    data.CWC_NAME = row["CWC_NAME"].ToString();
                    data.CTEMP_NAME = row["CTEMP_NAME"].ToString();
                    data.CTYPE = row["CTYPE"].ToString();
                    data.CSPECIFICATION_LOW_LIMIT = Convert.ToDouble(row["CSPECIFICATION_LOW_LIMIT"]);
                    data.CSPECIFICATION_UP_LIMIT = Convert.ToDouble(row["CSPECIFICATION_UP_LIMIT"]);
                    datas1.Add(data);
                }
                List<Month_CPK> list = new List<Month_CPK>();
                //将管控项目过滤出来
                var ItemList = datas1.Select(x => new { x.CPROCESS_NAME, x.CWC_NAME, x.CTEMP_NAME, x.CTEMPLATE_ITEM_NAME, x.CTYPE }).Distinct().ToList();
                foreach (var item in ItemList)
                {
                    var datas2 = datas1.Where(x => x.CPROCESS_NAME == item.CPROCESS_NAME && x.CWC_NAME == item.CWC_NAME && x.CTEMP_NAME == item.CTEMP_NAME && x.CTEMPLATE_ITEM_NAME == item.CTEMPLATE_ITEM_NAME && x.CTYPE == item.CTYPE).ToList();
                    //分割录入值并计算CPK
                    var cpk = CalculationCPK(datas2);
                    if (string.IsNullOrEmpty(cpk.CERROR))
                    {
                        if (cpk.CPK != 9999)
                        {
                            cpk.CCHART_TYPE = "Xbar-R";
                            cpk.CMONTH_OF_WEEK = monthOrWeek;
                            cpk.CTYPE = typename;
                            cpk.CYEAR = year;
                            cpk.CSTART_DATE = startDate;
                            cpk.CEND_DATE = endDate1;
                            if (cpk.CPK < 1.0)
                            {
                                cpk.COLOR = "#FF0000";
                            }
                            else if (cpk.CPK >= 1.0 && cpk.CPK < 1.33)
                            {
                                cpk.COLOR = "#FF9900";
                            }
                            else if (cpk.CPK >= 1.33 && cpk.CPK < 1.67)
                            {
                                cpk.COLOR = "#6633FF";
                            }
                            else
                            {
                                cpk.COLOR = "#00CC00";
                            }
                            list.Add(cpk);
                        }
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = cpk.CERROR;
                        return rst;
                    }
                }

                list = list.OrderBy(x => x.CPK).ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].ID = i + 1;
                }

                rst.Success = true;
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public Month_CPK CalculationCPK(List<Month_Data> list)
        {
            var cpk = new Month_CPK();
            try
            {
                double sum = 0;
                int count = 0;
                var usl = list[0].CSPECIFICATION_UP_LIMIT;
                var lsl = list[0].CSPECIFICATION_LOW_LIMIT;
                List<double> valueList = new List<double>();
                foreach (var item in list)
                {
                    var arr = item.CINPUT_VALUE.Split('/');
                    foreach (var item1 in arr)
                    {
                        double temp = 0;
                        if (Double.TryParse(item1, out temp))
                        {
                            var data = temp;
                            //var data = Convert.ToDouble(item1);
                            valueList.Add(data);
                            sum += data;
                            count++;
                        }
                    }
                }
                if (count > 1)
                {
                    //平均值
                    var X2 = sum / count;
                    //计算CPU，博敏这边的CPU计算公式为：(USL-X2)/(3*S),CPL的计算公式是：（X2-LSL）/(3*S)；这里S值得是标准差,所以我们要先算标准差
                    //标准差的计算方式是，（每个数值-总平均值）的绝对值再平方一下除以（数据总个数-1），然后累加起来后再开平方
                    double S = 0;
                    //if (count > 1)
                    //{
                    foreach (var item in valueList)
                    {
                        var s = Math.Round(Math.Pow(Math.Abs(Convert.ToDouble(item) - X2), 2) / (count - 1), 6);
                        S = S + s;
                    }
                    //}
                    //else
                    //{
                    //    S = 0;
                    //}
                    if (S != 0)
                    {
                        double S1 = Math.Sqrt(S);

                        double CPU = Math.Round((usl - X2) / (3 * S1), 6);
                        double CPL = Math.Round((X2 - lsl) / (3 * S1), 6);

                        //CPK的值是min(CPU,CPL)
                        var CPK = Math.Min(CPU, CPL);
                        cpk.CITEM_NAME = list[0].CTEMPLATE_ITEM_NAME;
                        cpk.CPROCESS_NAME = list[0].CPROCESS_NAME;
                        cpk.CWC_NAME = list[0].CWC_NAME;
                        cpk.CTEMP_NAME = list[0].CTEMP_NAME;
                        cpk.CPK = CPK;
                    }
                    else
                    {
                        cpk.CPK = 9999;
                    }
                }
                else
                {
                    cpk.CPK = 9999;
                }
            }
            catch (Exception ex)
            {
                cpk.CERROR = ex.Message;
            }
            return cpk;
        }

        [HttpGet]
        public dynamic GetMonthOrWeek(string type, int year)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<MONTH_OR_WEEK_COUNT> datas = new List<MONTH_OR_WEEK_COUNT>();
                if (type == "MONTH")
                {
                    for (int i = 1; i <= 12; i++)
                    {
                        var data = new MONTH_OR_WEEK_COUNT();
                        data.Month_Or_Week = i;
                        datas.Add(data);
                    }
                }
                else
                {
                    var total = MaxWeekOfYear(year);
                    for (int i = 1; i <= total; i++)
                    {
                        var data = new MONTH_OR_WEEK_COUNT();
                        data.Month_Or_Week = i;
                        datas.Add(data);
                    }
                }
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
        /// 一年有几周
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet]
        public static int MaxWeekOfYear(int year)
        {
            if (year < 1 || year > 9999)
                throw new ArgumentException("illegal year", "year");

            int maxDays = (DateTime.IsLeapYear(year) ? 366 : 365);

            DayOfWeek firstDayOfWeek = new DateTime(year, 1, 1).DayOfWeek;

            int beforeFirstSunday = (7 - Convert.ToInt32(firstDayOfWeek)) % 7;

            int remainDays = maxDays - beforeFirstSunday;

            int ret = (beforeFirstSunday % 7 == 0 ? 0 : 1);
            ret += (remainDays / 7);
            ret += (remainDays % 7 == 0 ? 0 : 1);

            return ret;
        }

        //单值异常点一览
        [HttpGet]
        public dynamic GetSpcNgDatas(string condition, string processName, string wcName, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var endDate1 = endDate.AddDays(1);

                var datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                    .WhereIF(!string.IsNullOrEmpty(processName), (a, b, c, d, e, f, g) => (SqlFunc.IsNull(f.CPROCESS_NAME, "") + SqlFunc.IsNull(f.CPROCESS_NO, "")).Contains(processName))
                    .WhereIF(!string.IsNullOrEmpty(wcName), (a, b, c, d, e, f, g) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(!string.IsNullOrEmpty(condition), (a, b, c, d, e, f, g) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                    .Where((a, b, c, d, e, f, g) => a.CDATETIME_CREATED >= startDate && a.CDATETIME_MODIFIED < endDate1)
                    .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                        CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                        CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                        CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                        CPROCESS_NAME = SqlFunc.IIF(f.CPROCESS_NAME == null, "/", f.CPROCESS_NAME),
                        CWC_NAME = g.CWC_NAME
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

        [HttpGet]
        public dynamic GetSpcNgDatasUnAudit(int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = new List<TBL_SPC_NG_DATA>();

                //工艺经理待审核数据
                if (type == 1)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                        .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CCRAFT_AUDIT_TIME) && !SqlFunc.IsNullOrEmpty(a.CREASON_ANALYSIS))
                  .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                      CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                      CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                      CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                      CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                      CPROCESS_NAME = f.CPROCESS_NAME,
                      CWC_NAME = g.CWC_NAME
                  }).ToList();
                }
                //IPQA待审核数据
                else if (type == 2)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                        .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CIPQA_AUDIT_TIME) && a.CCRAFT_AUDIT_STATUS == 1)
                  .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                      CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                      CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                      CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                      CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                      CPROCESS_NAME = f.CPROCESS_NAME,
                      CWC_NAME = g.CWC_NAME
                  }).ToList();
                }
                //品保待审核数据
                else if (type == 3)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                        .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CQA_AUDIT_TIME) && a.CIPQA_AUDIT_STATUS == 1)
                 .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                 {
                     CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                     CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                     CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                     CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                     CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                     CPROCESS_NAME = f.CPROCESS_NAME,
                     CWC_NAME = g.CWC_NAME
                 }).ToList();
                }
                //品质待审核数据
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                         .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CQUALITY_AUDIT_TIME) && a.CQA_AUDIT_STATUS == 1)
                 .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                 {
                     CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                     CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                     CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                     CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                     CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                     CPROCESS_NAME = f.CPROCESS_NAME,
                     CWC_NAME = g.CWC_NAME
                 }).ToList();
                }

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

        [HttpGet]
        public dynamic GetSpcNgDataById(long Id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                    .Where((a, b, c, d, e, f, g) => a.CID == Id)
                     .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                     {
                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                         CPROCESS_NAME = f.CPROCESS_NAME,
                         CWC_NAME = g.CWC_NAME
                     }).First();

                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpPost]
        public dynamic UpdateNgDatas(TBL_SPC_NG_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                model.CUSER_MODIFIED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_NG_DATA>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = true;
                    rst.Content = "更新数据到数据库失败！";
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
        [HttpPost]
        public dynamic AuditNgDatas(AuditData model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA>().Where(x => model.ids.Contains(x.CID)).ToList();
                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "系统中找不到数据！";
                    return rst;
                }
                if (model.type == 1)
                {
                    foreach (var data in datas)
                    {
                        data.CCRAFT_AUDIT_MAN = CurrentUserName;
                        data.CCRAFT_AUDIT_STATUS = model.status;
                        data.CCRAFT_AUDIT_TIME = DateTime.Now;
                    }
                }
                else if (model.type == 2)
                {
                    foreach (var data in datas)
                    {
                        data.CIPQA_AUDIT_MAN = CurrentUserName;
                        data.CIPQA_AUDIT_STATUS = model.status;
                        data.CIPQA_AUDIT_TIME = DateTime.Now;
                    }
                }
                else if (model.type == 3)
                {
                    foreach (var data in datas)
                    {
                        data.CQA_AUDIT_MAN = CurrentUserName;
                        data.CQA_AUDIT_STATUS = model.status;
                        data.CQA_AUDIT_TIME = DateTime.Now;
                    }
                }
                else
                {
                    foreach (var data in datas)
                    {
                        data.CQUALITY_AUDIT_MAN = CurrentUserName;
                        data.CQUALITY_AUDIT_STATUS = model.status;
                        data.CQUALITY_AUDIT_TIME = DateTime.Now;
                    }
                }

                var result = DBProvider.MainDB.Updateable<TBL_SPC_NG_DATA>(datas).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据库数据，审核失败！";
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

        //均值异常点一览
        [HttpGet]
        public dynamic GetSpcNgDatas1(string condition, string processName, string wcName, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var endDate1 = endDate.AddDays(1);

                var datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                    .Where((a, b, c, d, e, f, g) => a.CDATETIME_CREATED >= startDate && a.CDATETIME_MODIFIED < endDate1)
                    .WhereIF(!string.IsNullOrEmpty(processName), (a, b, c, d, e, f, g) => (SqlFunc.IsNull(f.CPROCESS_NAME, "") + SqlFunc.IsNull(f.CPROCESS_NO, "")).Contains(processName))
                    .WhereIF(!string.IsNullOrEmpty(wcName), (a, b, c, d, e, f, g) => (SqlFunc.IsNull(g.CWC_NO, "") + SqlFunc.IsNull(g.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(!string.IsNullOrEmpty(condition), (a, b, c, d, e, f, g) => (SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(condition))
                    .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA1
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                        CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                        CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                        CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                        CPROCESS_NAME = f.CPROCESS_NAME,
                        CWC_NAME = g.CWC_NAME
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
        [HttpGet]
        public dynamic GetSpcNgDatasUnAudit1(int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = new List<TBL_SPC_NG_DATA1>();

                //工艺经理待审核数据
                if (type == 1)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                        .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CCRAFT_AUDIT_TIME) && !SqlFunc.IsNullOrEmpty(a.CREASON_ANALYSIS))
                  .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA1
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                      CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                      CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                      CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                      CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                      CPROCESS_NAME = f.CPROCESS_NAME,
                      CWC_NAME = g.CWC_NAME
                  }).ToList();
                }
                //IPQA待审核数据
                else if (type == 2)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                        .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CIPQA_AUDIT_TIME) && a.CCRAFT_AUDIT_STATUS == 1)
                  .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA1
                  {
                      CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                      CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                      CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                      CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                      CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                      CPROCESS_NAME = f.CPROCESS_NAME,
                      CWC_NAME = g.CWC_NAME
                  }).ToList();
                }
                //品保待审核数据
                else if (type == 3)
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                        .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CQA_AUDIT_TIME) && a.CIPQA_AUDIT_STATUS == 1)
                 .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA1
                 {
                     CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                     CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                     CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                     CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                     CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                     CPROCESS_NAME = f.CPROCESS_NAME,
                     CWC_NAME = g.CWC_NAME
                 }).ToList();
                }
                //品质待审核数据
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                         .Where((a, b, c, d, e, f, g) => SqlFunc.IsNullOrEmpty(a.CQUALITY_AUDIT_TIME) && a.CQA_AUDIT_STATUS == 1)
                 .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA1
                 {
                     CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                     CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                     CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                     CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                     CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                     CPROCESS_NAME = f.CPROCESS_NAME,
                     CWC_NAME = g.CWC_NAME
                 }).ToList();
                }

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
        [HttpGet]
        public dynamic GetSpcNgDataById1(long Id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g) => new object[] { JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME, JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CPROCESS_ID == f.CID, JoinType.Left, a.CWC_ID == g.CID })
                    .Where((a, b, c, d, e, f, g) => a.CID == Id)
                     .Select((a, b, c, d, e, f, g) => new TBL_SPC_NG_DATA
                     {
                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                         CPROCESS_NAME = f.CPROCESS_NAME,
                         CWC_NAME = g.CWC_NAME
                     }).First();

                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public dynamic UpdateNgDatas1(TBL_SPC_NG_DATA1 model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                model.CUSER_MODIFIED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_NG_DATA1>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = true;
                    rst.Content = "更新数据到数据库失败！";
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
        [HttpPost]
        public dynamic AuditNgDatas1(AuditData model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_NG_DATA1>().Where(x => model.ids.Contains(x.CID)).ToList();
                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "系统中找不到数据！";
                    return rst;
                }
                if (model.type == 1)
                {
                    foreach (var data in datas)
                    {
                        data.CCRAFT_AUDIT_MAN = CurrentUserName;
                        data.CCRAFT_AUDIT_STATUS = model.status;
                        data.CCRAFT_AUDIT_TIME = DateTime.Now;
                    }
                }
                else if (model.type == 2)
                {
                    foreach (var data in datas)
                    {
                        data.CIPQA_AUDIT_MAN = CurrentUserName;
                        data.CIPQA_AUDIT_STATUS = model.status;
                        data.CIPQA_AUDIT_TIME = DateTime.Now;
                    }
                }
                else if (model.type == 3)
                {
                    foreach (var data in datas)
                    {
                        data.CQA_AUDIT_MAN = CurrentUserName;
                        data.CQA_AUDIT_STATUS = model.status;
                        data.CQA_AUDIT_TIME = DateTime.Now;
                    }
                }
                else
                {
                    foreach (var data in datas)
                    {
                        data.CQUALITY_AUDIT_MAN = CurrentUserName;
                        data.CQUALITY_AUDIT_STATUS = model.status;
                        data.CQUALITY_AUDIT_TIME = DateTime.Now;
                    }
                }

                var result = DBProvider.MainDB.Updateable<TBL_SPC_NG_DATA1>(datas).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据库数据，审核失败！";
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
        /// 获取指定时间段内的管控上下限值
        /// </summary>
        /// <param name="cvariableId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetLimitId(long cvariableId, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            if (cvariableId == 0)
            {
                rst.Success = false;
                rst.Content = "请先选择管制特性！";
                return rst;
            }
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(a => a.CVARIABLE_ID == cvariableId).Any())
                {
                    rst.Success = false;
                    rst.Content = "管制特性还未关联项目，请先关联项目";
                    return rst;
                }
                List<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT> limitList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CVARIABLE_ID == cvariableId).ToList();
                if (limitList == null || limitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置上下限！";
                    return rst;
                }
                var updateTable = DBProvider.MainDB.Ado.GetDataTable($@"SELECT CDATETIME_CREATED FROM TBL_SPC_CONTROL_CHARACTERISTIC_LOG WHERE CUPDATE_TYPE=1 AND CVARIABLE_ID={cvariableId} AND CONVERT(varchar(10), CDATETIME_CREATED, 120)>='{startDate.AddDays(1).ToString("yyyy-MM-dd")}' AND CONVERT(varchar(10), CDATETIME_CREATED, 120)<='{endDate.ToString("yyyy-MM-dd")}'");
                if (updateTable != null && updateTable.Rows.Count > 0)
                {
                    rst.Success = false;
                    rst.Content = $"{Convert.ToDateTime(updateTable.Rows[0][0]).ToString("yyyy-MM-dd")}修改了上下限值，请修改时间后查询";
                    return rst;
                }
                long limitId = 0;
                if (limitList.Count == 1)
                {
                    limitId = limitList[0].CID;
                }
                else
                {
                    var limitTable = DBProvider.MainDB.Ado.GetDataTable($@"SELECT TOP 1 CID FROM TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT WHERE CVARIABLE_ID={cvariableId} AND CONVERT(varchar(10), CDATETIME_CREATED, 120)<='{startDate.ToString("yyyy-MM-dd")}' ORDER BY CDATETIME_CREATED DESC");
                    if (limitTable == null || limitTable.Rows.Count == 0)
                    {
                        TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT tempLimit = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CVARIABLE_ID == cvariableId).OrderBy(a => a.CDATETIME_CREATED).First();
                        limitId = tempLimit.CID;
                    }
                    else
                    {
                        limitId = Convert.ToInt64(limitTable.Rows[0][0].ToString());
                    }
                }
                rst.Datas = limitId;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取指定时间段内的管控上下限值
        /// </summary>
        /// <param name="cvariableId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetRuleId(long cvariableId, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(x => x.CCHART_TYPE == 1 && x.CVARIABLE_ID == cvariableId).Any())
                {
                    rst.Success = false;
                    rst.Content = "管控限制上图还未设置判异规则！";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(x => x.CCHART_TYPE == 2 && x.CVARIABLE_ID == cvariableId).Any())
                {
                    rst.Success = false;
                    rst.Content = "管控限制下图还未设置判异规则！";
                    return rst;
                }
                var ruleList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>()
                    .Select(a => new { a.CGROUP_ID, a.CVARIABLE_ID })
                    .GroupBy(a => a.CGROUP_ID)
                    .GroupBy(a => a.CVARIABLE_ID)
                    .Where(a => a.CVARIABLE_ID == cvariableId).ToList();
                if (ruleList == null || ruleList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置判异规则！";
                    return rst;
                }
                var updateTable = DBProvider.MainDB.Ado.GetDataTable($@"SELECT CDATETIME_CREATED FROM TBL_SPC_CONTROL_CHARACTERISTIC_LOG WHERE CUPDATE_TYPE=2 AND CVARIABLE_ID={cvariableId} AND CONVERT(varchar(10), CDATETIME_CREATED, 120)>='{startDate.AddDays(1).ToString("yyyy-MM-dd")}' AND CONVERT(varchar(10), CDATETIME_CREATED, 120)<='{endDate.ToString("yyyy-MM-dd")}'");
                if (updateTable != null && updateTable.Rows.Count > 0)
                {
                    rst.Success = false;
                    rst.Content = $"{Convert.ToDateTime(updateTable.Rows[0][0]).ToString("yyyy-MM-dd")}修改了判异规则，请修改时间后查询";
                    return rst;
                }
                long ruleGroupId = 0;
                if (ruleList.Count == 1)
                {
                    ruleGroupId = Convert.ToInt64(ruleList[0].CGROUP_ID);
                }
                else
                {
                    var limitTable = DBProvider.MainDB.Ado.GetDataTable($@"SELECT TOP 1 CGROUP_ID FROM TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK WHERE CVARIABLE_ID={cvariableId} AND CONVERT(varchar(10), CDATETIME_CREATED, 120)<='{startDate.ToString("yyyy-MM-dd")}' ORDER BY CDATETIME_CREATED DESC");
                    if (limitTable == null || limitTable.Rows.Count == 0)
                    {
                        var temp = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(a => a.CVARIABLE_ID == cvariableId).OrderBy(a => a.CDATETIME_CREATED).First();
                        //var tempRule = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK>().Where(a => a.CID == temp.CID).First();
                        ruleGroupId = Convert.ToInt64(temp.CGROUP_ID);
                    }
                    else
                    {
                        ruleGroupId = Convert.ToInt64(limitTable.Rows[0][0].ToString());
                    }
                }
                rst.Datas = ruleGroupId;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 工序下拉框接口
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetProcessList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Inner, a.CPROCESS_ID == b.CID })
                    .Where((a, b) => (b.CPROCESS_NO + b.CPROCESS_NAME).Contains(condition))
                    .Select((a, b) => new
                    {
                        a.CPROCESS_ID,
                        b.CPROCESS_NAME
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
    }

    public class MONTH_OR_WEEK_COUNT
    {
        public int Month_Or_Week { get; set; }
    }

    public class AVERAGE_AND_RANGE
    {
        //平均值
        public double X { get; set; }
        //差值
        public double R { get; set; }
        public DateTime? CTIME { get; set; }
    }

    public class AVERAGE_AND_RANGE1
    {
        //平均值
        public double X { get; set; }
        //差值
        public double R { get; set; }
        public string CDATE { get; set; }
    }

    public class DATA
    {
        public string CINPUT_VALUE { get; set; }
        public DateTime? CTIME { get; set; }
        public long CID { get; set; }
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
    }

    public class DATA1
    {
        public string CINPUT_VALUE { get; set; }
        public DateTime? CTIME { get; set; }
        public long CID { get; set; }
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public long CITEM_ID { get; set; }
        public string Date { get; set; }
        public int? CSEQ { get; set; }
    }

    public class XBar_Value
    {
        public string CDATE { get; set; }
        public double CVALUE { get; set; }
        public DateTime? CTIME { get; set; }
    }

    public class AuditData
    {
        public int type { get; set; }
        public long[] ids { get; set; }
        public int status { get; set; }
    }

    public class Month_CPK
    {
        public string CCHART_TYPE { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CWC_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public string CITEM_NAME { get; set; }
        public double CPK { get; set; }
        public string CSTART_DATE { get; set; }
        public string CEND_DATE { get; set; }
        public string CTYPE { get; set; }
        public int CYEAR { get; set; }
        public int CMONTH_OF_WEEK { get; set; }
        public string CERROR { get; set; }
        public string COLOR { get; set; }
        public int ID { get; set; }
    }

    public class Month_Data
    {
        public string CINPUT_VALUE { get; set; }
        public string CITEM_ID { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CWC_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CDATE { get; set; }
        public string CTYPE { get; set; }
        public double CSPECIFICATION_LOW_LIMIT { get; set; }
        public double CSPECIFICATION_UP_LIMIT { get; set; }
    }
}
