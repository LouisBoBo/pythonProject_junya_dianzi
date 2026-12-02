using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.DSM;
using CI.Server.Plugins.SPC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SqlSugar;
using System.Data;
using System.Net;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 预警机制
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class EarlyWarningController : BaseRepository<TBL_UD_DF_WARNING>
    {
        DataSetHelper helper = new DataSetHelper();

        public EarlyWarningController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
           ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            helper.InitHttpClient(httpClientFactory);
        }

        /// <summary>
        /// 获取预警机制列表
        /// </summary>
        /// <param name="condition">查询关键字或高级查询json字符串</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, int start, int length)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalNumber = 0;
                var list = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING>()
                    .LeftJoin<TBL_MD_DATASET>((a, b) => a.CDATASET_ID == b.CID)
                    .LeftJoin<TBL_UD_DF_WARNING_FREQUENCY>((a, b, c) => a.CFREQUENCY == c.CID)
                    .LeftJoin<TBL_UD_DF_WARNING_MODULE>((a, b, c, d) => a.CMODULE == d.CCODE)
                    .Where((a, b, c, d) => SqlFunc.IsNull(a.CINDICAROR, "").Contains(condition) || SqlFunc.IsNull(a.CSTATUS, "").Contains(condition) || SqlFunc.IsNull(a.CTARGET, "").Contains(condition) || SqlFunc.IsNull(a.CRULE, "").Contains(condition))
                    .Select((a, b, c, d) => new TBL_UD_DF_WARNING
                    {
                        CDATASOURCE_ID = b.CDATASOURCE_ID,
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CFREQUENCY_DESC = c.CDESC,
                        CMODULE_NAME = d.CNAME,
                        CPOSITION_ID = SqlFunc.Subqueryable<TBL_UD_DF_WARNING_POSITION>().Where(x => x.CWARNING_ID == a.CID).ToList(x => x.CPOSITION_ID)
                    })
                    .OrderBy(a => a.CSEQ)
                    .ToOffsetPageAsync(start, length, totalNumber);

                if (list.Any())
                {
                    //区域岗位
                    var positions = await DBProvider.MainDB
                        .Queryable<TBL_UD_DF_REGION>()
                        .Where(a => a.CSTATE == "A")
                        .Select(a => new TBL_UD_DF_REGION
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CPOSITIONS = SqlFunc.Subqueryable<TBL_UD_DF_POSITION>().Where(x => x.CSTATE == "A" && x.CREGION_ID == a.CID).ToList()
                        })
                        .ToListAsync();
                    foreach (var item in list)
                    {
                        item.CDETAIL = positions.Select(t1 => new TBL_UD_DF_REGION
                        {
                            CID = t1.CID,
                            CCODE = t1.CCODE,
                            CNAME = t1.CNAME,
                            CDESC = t1.CDESC,
                            CPOSITIONS = t1.CPOSITIONS.Select(t2 => new TBL_UD_DF_POSITION
                            {
                                CID = t2.CID,
                                CCODE = t2.CCODE,
                                CNAME = t2.CNAME,
                                CDESC = t2.CDESC,
                                //判断是否选择了该岗位
                                CIS_CHECKED = item.CPOSITION_ID != null && item.CPOSITION_ID.Contains(t2.CID)
                            })
                            .ToList()
                        }).ToList();
                    }
                }

                rst.TotalRows = totalNumber;
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 添加预警规则
        /// </summary>
        /// <param name="model">预警规则信息</param>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_UD_DF_WARNING model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var details = new List<TBL_UD_DF_WARNING_POSITION>();

                if (model.CDETAIL != null && model.CDETAIL.Any(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CIS_CHECKED)))
                {
                    details = model.CDETAIL
                        .Where(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CIS_CHECKED))
                        .SelectMany(t1 => t1.CPOSITIONS.Where(t => t.CIS_CHECKED).Select(t2 => new TBL_UD_DF_WARNING_POSITION
                        {
                            CWARNING_ID = model.CID,
                            CPOSITION_ID = t2.CID
                        }))
                        .ToList();
                }

                model.CSEQ = await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING>().MaxAsync(t => t.CSEQ) + 1;

                try
                {
                    await DBProvider.MainDB.BeginTranAsync();

                    if (details.Any())
                    {
                        await DBProvider.MainDB.Insertable(details).ExecuteCommandAsync();
                    }

                    await DBProvider.MainDB.Insertable(model).ExecuteCommandAsync();

                    await DBProvider.MainDB.CommitTranAsync();
                }
                catch (Exception ex)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    throw ex;
                }

                #region 生成任务调度

                try
                {
                    var dict = new Dictionary<string, long> { { "CID", model.CID } };
                    var frequency = await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_FREQUENCY>().FirstAsync(t => t.CID == model.CFREQUENCY);

                    var body = new
                    {
                        ApiAuthKey = "",
                        ApiAuthValue = "",
                        ApiParameter = JsonConvert.SerializeObject(dict),
                        ApiRequestType = "POST",
                        ApiUrl = $"{Configuration["TaskJobApi:HOST_URL"]}{Url.Action("AutoEarlyWarn", "EarlyWarning")}",
                        Describe = "",
                        GroupName = "WARNING",
                        Interval = frequency?.CSCHEDULE,
                        TaskName = $"{model.CINDICAROR} - {model.CRULE}",
                        TaskType = 2,
                        Status = 6,
                        id = 0
                    };

                    var response = await PostApiDataAsync<WebApiResponse<FunctionResult>>($"{Configuration["TaskJobApi:JOB_URL"]}/api/quartz/EditJob", JsonConvert.SerializeObject(body));

                    Log.LogInformation($"创建任务调度结果：{JsonConvert.SerializeObject(response)}");

                    if (response.Data != null)
                    {
                        model.CSCHEDULE_TASK_ID = response.Data.GetDatas<ResultQuartzData>()?.id;

                        await DBProvider.MainDB.Updateable(model).ExecuteCommandAsync();
                    }
                }
                catch (Exception ex)
                {
                    Log.LogError($"创建任务调度失败：{GetInnerException(ex).Message}");
                }

                #endregion

                rst.Content = "添加预警规则成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新预警规则
        /// </summary>
        /// <param name="model">预警规则信息</param>
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_UD_DF_WARNING model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var details = new List<TBL_UD_DF_WARNING_POSITION>();

                if (model.CDETAIL != null && model.CDETAIL.Any(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CIS_CHECKED)))
                {
                    details = model.CDETAIL
                        .Where(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CIS_CHECKED))
                        .SelectMany(t1 => t1.CPOSITIONS.Where(t => t.CIS_CHECKED).Select(t2 => new TBL_UD_DF_WARNING_POSITION
                        {
                            CWARNING_ID = model.CID,
                            CPOSITION_ID = t2.CID
                        }))
                        .ToList();
                }

                try
                {
                    await DBProvider.MainDB.BeginTranAsync();

                    await DBProvider.MainDB.Deleteable<TBL_UD_DF_WARNING_POSITION>().Where(t => t.CWARNING_ID == model.CID).ExecuteCommandAsync();

                    if (details.Any())
                    {
                        await DBProvider.MainDB.Insertable(details).ExecuteCommandAsync();
                    }

                    await DBProvider.MainDB.Updateable(model).ExecuteCommandAsync();

                    await DBProvider.MainDB.CommitTranAsync();
                }
                catch (Exception ex)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    throw ex;
                }

                #region 生成任务调度

                try
                {
                    var dict = new Dictionary<string, long> { { "CID", model.CID } };
                    var frequency = await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_FREQUENCY>().FirstAsync(t => t.CID == model.CFREQUENCY);

                    var body = new
                    {
                        ApiAuthKey = "",
                        ApiAuthValue = "",
                        ApiParameter = JsonConvert.SerializeObject(dict),
                        ApiRequestType = "POST",
                        ApiUrl = $"{Configuration["TaskJobApi:HOST_URL"]}/api/EarlyWarning/AutoEarlyWarn",
                        Describe = "",
                        GroupName = "WARNING",
                        Interval = frequency?.CSCHEDULE,
                        TaskName = $"{model.CINDICAROR} - {model.CRULE}",
                        TaskType = 2,
                        Status = 6,
                        id = model.CSCHEDULE_TASK_ID ?? 0
                    };

                    var response = await PostApiDataAsync<WebApiResponse<FunctionResult>>($"{Configuration["TaskJobApi:JOB_URL"]}/api/quartz/EditJob", JsonConvert.SerializeObject(body));

                    Log.LogInformation($"更新任务调度结果：{JsonConvert.SerializeObject(response)}");

                    if (response.Data != null)
                    {
                        model.CSCHEDULE_TASK_ID = response.Data.GetDatas<ResultQuartzData>().id;

                        await DBProvider.MainDB.Updateable(model).ExecuteCommandAsync();
                    }
                }
                catch (Exception ex)
                {
                    Log.LogError($"更新任务调度失败：{GetInnerException(ex).Message}");
                }

                #endregion

                rst.Content = "更新预警规则成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除预警规则
        /// </summary>
        /// <param name="model">预警规则信息</param>
        [HttpPost]
        public override async Task<FunctionResult> Delete(TBL_UD_DF_WARNING model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        await db.Deleteable<TBL_UD_DF_WARNING_POSITION>().Where(t => t.CWARNING_ID == model.CID).ExecuteCommandAsync();

                        await db.Deleteable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }

                #region 删除任务调度

                try
                {
                    var body = new { id = model.CSCHEDULE_TASK_ID ?? 0 };
                    await PostApiDataAsync<WebApiResponse<FunctionResult>>($"{Configuration["TaskJobApi:JOB_URL"]}/api/quartz/DeleteJob", JsonConvert.SerializeObject(body));
                }
                catch (Exception ex)
                {
                    Log.LogError($"删除任务调度失败：{GetInnerException(ex).Message}");
                }

                #endregion

                rst.Content = "删除预警规则成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 批量删除预警规则
        /// </summary>
        /// <param name="list">预警规则列表</param>
        [HttpPost]
        public async Task<FunctionResult> Deletes(List<TBL_UD_DF_WARNING> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        var ids = list.Select(t => t.CID).ToArray();

                        await db.Deleteable<TBL_UD_DF_WARNING_POSITION>().Where(t => SqlFunc.ContainsArray(ids, t.CWARNING_ID)).ExecuteCommandAsync();

                        await db.Deleteable(list).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }

                #region 删除任务调度

                foreach (var item in list)
                {
                    try
                    {
                        var body = new { id = item.CSCHEDULE_TASK_ID ?? 0 };
                        await PostApiDataAsync<WebApiResponse<FunctionResult>>($"{Configuration["TaskJobApi:JOB_URL"]}/api/quartz/DeleteJob", JsonConvert.SerializeObject(body));
                    }
                    catch (Exception ex)
                    {
                        Log.LogError($"删除任务调度失败：{GetInnerException(ex).Message}");
                    }
                }

                #endregion

                rst.Content = "删除预警规则成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 复制预警规则
        /// </summary>
        /// <param name="id">预警规则ID</param>
        [HttpGet]
        public async Task<FunctionResult> Copy(long id)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING>().SingleAsync(t => t.CID == id);

                if (model == null)
                {
                    throw new Exception("找不到预警规则信息");
                }

                var newId = YitIdHelper.NextId();

                var positions = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING_POSITION>()
                    .Where(t => t.CWARNING_ID == model.CID)
                    .Select(t => new TBL_UD_DF_WARNING_POSITION
                    {
                        CWARNING_ID = newId,
                        CPOSITION_ID = t.CPOSITION_ID,
                    })
                    .ToListAsync();

                model.CID = newId;

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        if (positions != null)
                        {
                            await db.Insertable(positions).ExecuteCommandAsync();
                        }

                        await db.Insertable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }

                fr.Datas = model;
                fr.Content = "复制成功";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 获取区域岗位列表
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetPositionList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_REGION>()
                    .Where(a => a.CSTATE == "A")
                    .Select(a => new TBL_UD_DF_REGION
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPOSITIONS = SqlFunc.Subqueryable<TBL_UD_DF_POSITION>().Where(x => x.CSTATE == "A" && x.CREGION_ID == a.CID).ToList()
                    })
                    .ToListAsync();

                rst.Datas = datas;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 自动执行预警机制
        /// </summary>
        /// <param name="model">请求参数</param>
        [HttpPost]
        public async Task<FunctionResult> AutoEarlyWarn(EarlyWarnRequestModel model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var list = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING>()
                    .Where(a => a.CSTATE == "A")
                    .WhereIF(model.CID >= 0, a => a.CID == model.CID)
                    .WhereIF(!string.IsNullOrWhiteSpace(model.CMODULE), a => a.CMODULE == model.CMODULE)
                    .Select(a => new TBL_UD_DF_WARNING
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPOSITION_ID = SqlFunc.Subqueryable<TBL_UD_DF_WARNING_POSITION>().Where(x => x.CSTATE == "A" && x.CWARNING_ID == a.CID).ToList(x => x.CPOSITION_ID)
                    })
                    .OrderBy(a => a.CSEQ)
                    .ToListAsync();

                if (list == null || list.Count == 0)
                {
                    throw new Exception("找不到预警机制信息！");
                }

                //获取消息推送接口
                var apis = DBProvider.MainDB
                    .Queryable<TBL_SYS_PARAM>()
                    .InnerJoin<TBL_SYS_PARAM_TYPE>((a, b) => a.CPARAM_TYPE == b.CID)
                    .InnerJoin<TBL_SYS_PARAM_TYPE>((a, b, c) => b.CPARENT_ID == c.CID)
                    .Where((a, b, c) => c.CPARAM_TYPE_NO == "DF_MAIL_API")
                    .Select((a, b, c) => new TBL_SYS_PARAM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPARAM_TYPE_NO = b.CPARAM_TYPE_NO,
                        CPARAM_TYPE_NAME = b.CPARAM_TYPE_NAME,
                    })
                    .ToList()
                    .GroupBy(t => t.CPARAM_TYPE_NO)
                    .ToDictionary(t1 => t1.Key, t2 => t2.ToDictionary(t3 => t3.CPARAM_CODE, t4 => t4.CPARAM_VALUE));

                //遍历预警机制
                foreach (var item in list)
                {
                    #region 获取基础信息

                    //获取预警消息模板
                    var template = await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_MESSAGE_TEMPLATE>().FirstAsync(t => t.CID == item.CTEMPLATE_ID);
                    if (template == null)
                    {
                        continue;
                    }
                    var _DataSet = await DBProvider.MainDB.Queryable<TBL_MD_DATASET>().FirstAsync(t => t.CPUBLISH_STATUS == 10 && t.CID == item.CDATASET_ID);
                    if (_DataSet == null)
                    {
                        throw new Exception("找不到数据集信息！");
                    }
                    var _DataSource = await DBProvider.MainDB.Queryable<TBL_MD_DATASOURCE>().FirstAsync(t => t.CSTATE == "A" && t.CID == _DataSet.CDATASOURCE_ID);
                    if (_DataSource == null)
                    {
                        throw new Exception("找不到数据源信息！");
                    }
                    var _DataSourceType = await DBProvider.MainDB.Queryable<TBL_MD_DATASOURCE_TYPE>().FirstAsync(t => t.CSTATE == "A" && t.CID == _DataSource.CDATASOURCE_TYPE);
                    if (_DataSourceType == null)
                    {
                        throw new Exception("找不到数据源类型！");
                    }
                    object? parameter = null;
                    if (!string.IsNullOrWhiteSpace(item.CEXPRESSION))
                    {
                        parameter = JsonConvert.DeserializeObject(item.CEXPRESSION);
                    }
                    //执行数据集获取数据
                    var fr = await helper.GetListByDataSetId(new ParameterRequestModel { Id = _DataSet.CID, Parameter = parameter }, DBProvider.MainDB.CopyNew(), CurrentUserName);
                    if (fr == null || !fr.Success || fr.Datas == null)
                    {
                        Console.WriteLine("没有找到数据集返回数据");
                        continue;
                    }
                    //获取预警数据
                    List<Dictionary<string, object>> datas = fr?.Datas is DataTable ?
                        DBProvider.MainDB.Utilities.DataTableToDictionaryList(fr.Datas) :
                        DBProvider.MainDB.Utilities.JsonToColumnsModels(fr?.Datas);
                    if (datas == null || !datas.Any())
                    {
                        Console.WriteLine("没有找到预警数据");
                        continue;
                    }

                    #endregion

                    //遍历预警数据列表
                    foreach (var dict in datas)
                    {
                        var content = template.CCONTENT ?? "";

                        #region 根据返回数据填充消息模板

                        foreach (var dc in dict)
                        {
                            content = content.Replace($"{{{{{dc.Key}}}}}", $"{dc.Value}");
                        }

                        #endregion

                        var exp = Expressionable.Create<TBL_SYS_USER, TBL_UD_DF_POSITION_USER_LINK, TBL_UD_DF_POSITION_USER, TBL_UD_DF_POSITION, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_SUPPLIER>();

                        exp.And((a, b, c, d, e, f, g, h, i) => a.CSTATE == "A" && c.CSTATE == "A" && c.CMODULE == item.CMODULE && SqlFunc.ContainsArray(item.CPOSITION_ID, b.CPOSITION_ID));

                        #region 预警岗位匹配(这里目前暂时固定,后续优化成动态匹配)

                        if (dict.ContainsKey("CFACTORY_CODE") || dict.ContainsKey("CSUPPLIER_NAME") || dict.ContainsKey("工厂"))
                        {
                            var _FACTORY_NAME = string.Empty;
                            if (dict.ContainsKey("CFACTORY_CODE"))
                            {
                                _FACTORY_NAME = dict["CFACTORY_CODE"]?.ToString();
                            }
                            else if (dict.ContainsKey("CFACTORY_NAME"))
                            {
                                _FACTORY_NAME = dict["CFACTORY_NAME"]?.ToString();
                            }
                            else if (dict.ContainsKey("工厂"))
                            {
                                _FACTORY_NAME = dict["工厂"]?.ToString();
                            }
                            exp.And((a, b, c, d, e, f, g, h, i) => e.CWC_NO == _FACTORY_NAME || e.CWC_NAME == _FACTORY_NAME);
                        }
                        if (dict.ContainsKey("CWORKSHOP_CODE") || dict.ContainsKey("CSUPPLIER_NAME") || dict.ContainsKey("车间"))
                        {
                            var _WORKSHOP_NAME = string.Empty;
                            if (dict.ContainsKey("CWORKSHOP_CODE"))
                            {
                                _WORKSHOP_NAME = dict["CWORKSHOP_CODE"]?.ToString();
                            }
                            else if (dict.ContainsKey("CWORKSHOP_NAME"))
                            {
                                _WORKSHOP_NAME = dict["CWORKSHOP_NAME"]?.ToString();
                            }
                            else if (dict.ContainsKey("车间"))
                            {
                                _WORKSHOP_NAME = dict["车间"]?.ToString();
                            }
                            exp.And((a, b, c, d, e, f, g, h, i) => f.CWC_NO == _WORKSHOP_NAME || f.CWC_NAME == _WORKSHOP_NAME);
                        }
                        if (dict.ContainsKey("CLINE_CODE") || dict.ContainsKey("CSUPPLIER_NAME") || dict.ContainsKey("产线"))
                        {
                            var _LINE_NAME = string.Empty;
                            if (dict.ContainsKey("CLINE_CODE"))
                            {
                                _LINE_NAME = dict["CLINE_CODE"]?.ToString();
                            }
                            else if (dict.ContainsKey("CLINE_NAME"))
                            {
                                _LINE_NAME = dict["CLINE_NAME"]?.ToString();
                            }
                            else if (dict.ContainsKey("产线"))
                            {
                                _LINE_NAME = dict["产线"]?.ToString();
                            }
                            exp.And((a, b, c, d, e, f, g, h, i) => g.CWC_NO == _LINE_NAME || g.CWC_NAME == _LINE_NAME);
                        }
                        if (dict.ContainsKey("CPROCESS_CODE") || dict.ContainsKey("CSUPPLIER_NAME") || dict.ContainsKey("工序"))
                        {
                            var _PROCESS_NAME = string.Empty;
                            if (dict.ContainsKey("CPROCESS_CODE"))
                            {
                                _PROCESS_NAME = dict["CPROCESS_CODE"]?.ToString();
                            }
                            else if (dict.ContainsKey("CPROCESS_NAME"))
                            {
                                _PROCESS_NAME = dict["CPROCESS_NAME"]?.ToString();
                            }
                            else if (dict.ContainsKey("工序"))
                            {
                                _PROCESS_NAME = dict["工序"]?.ToString();
                            }
                            exp.And((a, b, c, d, e, f, g, h, i) => h.CPROCESS_NO == _PROCESS_NAME || h.CPROCESS_NAME == _PROCESS_NAME);
                        }
                        if (dict.ContainsKey("CSUPPLIER_CODE") || dict.ContainsKey("CSUPPLIER_NAME") || dict.ContainsKey("供应商"))
                        {
                            var _SUPPLIER_NAME = string.Empty;
                            if (dict.ContainsKey("CSUPPLIER_CODE"))
                            {
                                _SUPPLIER_NAME = dict["CSUPPLIER_CODE"]?.ToString();
                            }
                            else if (dict.ContainsKey("CSUPPLIER_NAME"))
                            {
                                _SUPPLIER_NAME = dict["CSUPPLIER_NAME"]?.ToString();
                            }
                            else if (dict.ContainsKey("供应商"))
                            {
                                _SUPPLIER_NAME = dict["供应商"]?.ToString();
                            }
                            exp.And((a, b, c, d, e, f, g, h, i) => i.CSUPPLIER_NO == _SUPPLIER_NAME || i.CSUPPLIER_NAME == _SUPPLIER_NAME || i.CSUPPLIER_DESC == _SUPPLIER_NAME);
                        }

                        #endregion

                        //获取当前预警消息接收人员列表
                        var userList = DBProvider.MainDB
                            .Queryable<TBL_SYS_USER>()
                            .InnerJoin<TBL_UD_DF_POSITION_USER_LINK>((a, b) => a.CID == b.CUSER_ID)
                            .InnerJoin<TBL_UD_DF_POSITION_USER>((a, b, c) => b.CPOSITION_USER_ID == c.CID)
                            .InnerJoin<TBL_UD_DF_POSITION>((a, b, c, d) => b.CPOSITION_ID == d.CID)
                            .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => c.CFACTORY_ID == e.CID)
                            .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => c.CWORKSHOP_ID == f.CID)
                            .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f, g) => c.CLINE_ID == g.CID)
                            .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g, h) => c.CPROCESS_ID == h.CID)
                            .LeftJoin<TBL_BD_SUPPLIER>((a, b, c, d, e, f, g, h, i) => c.CSUPPLIER_ID == i.CID)
                            .Where(exp.ToExpression())
                            .Select((a, b, c, d) => new
                            {
                                CUSER_ID = a.CID,
                                a.CUSER_NAME,
                                a.CDISPLAY_NAME,
                                a.CEMAIL,
                                a.CMOBILEPHONE,
                                d.CMESSAGE_TYPE
                            })
                            .ToList()
                            .GroupBy(t => new
                            {
                                t.CUSER_ID,
                                t.CUSER_NAME,
                                t.CDISPLAY_NAME,
                                t.CEMAIL,
                                t.CMOBILEPHONE
                            })
                            .Select(t => new
                            {
                                t.Key.CUSER_ID,
                                t.Key.CUSER_NAME,
                                t.Key.CDISPLAY_NAME,
                                t.Key.CEMAIL,
                                t.Key.CMOBILEPHONE,
                                CMESSAGE_TYPE = string.Join(',', t.Where(t1 => !string.IsNullOrWhiteSpace(t1.CMESSAGE_TYPE)).SelectMany(t2 => t2.CMESSAGE_TYPE.Split(',')).Distinct())
                            })
                            .ToList();

                        //创建消息
                        var message = new TBL_UD_DF_WARNING_MESSAGE
                        {
                            CMESSAGE_TYPE = 1,
                            CTITLE = item.CINDICAROR,
                            CSUB_TITLE = template.CTITLE,
                            CCONTENT = content,
                            CMODULE = item.CMODULE,
                            CWARNING_ID = item.CID,
                            CTEMPLATE_ID = template.CID
                        };

                        //没有接收人时只记录报警消息且跳过后面的代码
                        if (userList == null || !userList.Any())
                        {
                            //临时处理重复消息
                            if (await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_MESSAGE>().AnyAsync(t => t.CMODULE == item.CMODULE && t.CWARNING_ID == item.CID && t.CTEMPLATE_ID == template.CID && t.CCONTENT == content))
                            {
                                continue;
                            }

                            await DBProvider.MainDB.Insertable<TBL_UD_DF_WARNING_MESSAGE>(message).ExecuteCommandAsync();

                            continue;
                        }

                        var lst = new Dictionary<string, List<(long UserId, string Address)>>
                        {
                            { "1", new List<(long UserId,string Address)>() },
                            { "10", new List<(long UserId, string Address)>() },
                            { "20", new List<(long UserId, string Address)>() }
                        };

                        //遍历消息接收人员列表
                        foreach (var user in userList)
                        {
                            foreach (var msgType in user.CMESSAGE_TYPE.Split(',').Distinct())
                            {
                                //站内|致信|企业邮箱
                                if (!lst[msgType].Any(t => t.UserId == user.CUSER_ID))
                                {
                                    lst[msgType].Add((user.CUSER_ID, user.CEMAIL));
                                }
                            }
                        }

                        foreach (var key in lst.Keys)
                        {
                            var userContent = content;

                            try
                            {
                                if (apis.ContainsKey(key) && (key.Equals("10") || key.Equals("20")))
                                {
                                    var api = apis[key];

                                    if (!api.ContainsKey("CAPI_URL") || !api.ContainsKey("CSYS_MAIL"))
                                    {
                                        throw new Exception("系统参数未定义消息接口配置");
                                    }

                                    //企业邮箱
                                    if (key == "10")
                                    {
                                        if (!lst[key].Any())
                                        {
                                            continue;
                                        }

                                        var status = 3;
                                        var desc = "发送消息失败";
                                        var ids = lst[key].Select(t => t.UserId).ToList();

                                        try
                                        {
                                            //将换行符和空格转换为html
                                            if (!string.IsNullOrWhiteSpace(userContent))
                                            {
                                                userContent = userContent.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace(" ", "&nbsp;");
                                            }

                                            message.CMESSAGE_TYPE = 10;
                                            message.CCONTENT = userContent;

                                            var address = string.Join(",", lst[key].Select(t => t.Address));

                                            var body = new
                                            {
                                                createByName = api["CSYS_MAIL"],
                                                mailContent = new[] { userContent },
                                                mailTemplateName = "",
                                                mailTitle = item.CINDICAROR,
                                                userAddress = address
                                            };

                                            Log.LogInformation($"发送企业邮箱内容：{JsonConvert.SerializeObject(body)}");

                                            var response = await PostApiDataAsync(api["CAPI_URL"], JsonConvert.SerializeObject(body));

                                            if (response != null)
                                            {
                                                status = response.StatusCode == HttpStatusCode.OK ? 2 : 3;
                                                desc = await response.Content.ReadAsStringAsync();
                                                Log.LogInformation($"邮件响应内容：{desc}");
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            status = 3;
                                            desc = GetInnerException(ex).Message;
                                            Log.LogError(GetInnerException(ex).Message);
                                        }

                                        foreach (var id in ids)
                                        {
                                            //创建消息的接收人
                                            var userMessage = new TBL_UD_DF_WARNING_MESSAGE_USER
                                            {
                                                CMESSAGE_ID = message.CID,
                                                CUSER_ID = id,
                                                CSEND_TIME = DateTime.Now,
                                                CSTATUS = status,
                                                CDESC = desc
                                            };
                                            message.MessageUsers.Add(userMessage);
                                        }
                                    }
                                    //致信
                                    if (key == "20")
                                    {
                                        foreach (var user in lst[key])
                                        {
                                            var status = 3;
                                            var desc = "发送消息失败";

                                            try
                                            {
                                                if (!string.IsNullOrWhiteSpace(userContent))
                                                {
                                                    userContent = userContent.Replace("<br>", "\r\n").Replace("&nbsp;", " ");
                                                }

                                                message.CMESSAGE_TYPE = 20;
                                                message.CCONTENT = userContent;

                                                var body = new
                                                {
                                                    content = userContent,
                                                    sendUserId = api["CSYS_MAIL"],
                                                    url = new string[0],
                                                    userCodes = new[] { user.Address }
                                                };

                                                Log.LogInformation($"发送致信内容：{JsonConvert.SerializeObject(body)}");

                                                var response = await PostApiDataAsync(api["CAPI_URL"], JsonConvert.SerializeObject(body));

                                                if (response != null)
                                                {
                                                    status = response.StatusCode == HttpStatusCode.OK ? 2 : 3;
                                                    desc = await response.Content.ReadAsStringAsync();
                                                    Log.LogInformation($"致信响应内容：{desc}");
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                status = 3;
                                                desc = GetInnerException(ex).Message;
                                                Log.LogError(GetInnerException(ex).Message);
                                            }

                                            //创建消息的接收人
                                            var userMessage = new TBL_UD_DF_WARNING_MESSAGE_USER
                                            {
                                                CMESSAGE_ID = message.CID,
                                                CUSER_ID = user.UserId,
                                                CSEND_TIME = DateTime.Now,
                                                CSTATUS = status,
                                                CDESC = desc
                                            };

                                            message.MessageUsers.Add(userMessage);
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var user in lst[key])
                                    {
                                        //创建消息的接收人
                                        var userMessage = new TBL_UD_DF_WARNING_MESSAGE_USER
                                        {
                                            CMESSAGE_ID = message.CID,
                                            CUSER_ID = user.UserId,
                                            CSEND_TIME = DateTime.Now,
                                            CSTATUS = 2
                                        };

                                        message.MessageUsers.Add(userMessage);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.LogError(GetInnerException(ex).Message);
                            }
                        }

                        try
                        {
                            await DBProvider.MainDB.BeginTranAsync();
                            await DBProvider.MainDB.Insertable<TBL_UD_DF_WARNING_MESSAGE>(message).ExecuteCommandAsync();
                            await DBProvider.MainDB.Insertable<TBL_UD_DF_WARNING_MESSAGE_USER>(message.MessageUsers).ExecuteCommandAsync();
                            await DBProvider.MainDB.CommitTranAsync();
                        }
                        catch (Exception e)
                        {
                            await DBProvider.MainDB.RollbackTranAsync();
                            throw;
                        }
                    }
                }

                rst.Content = "操作成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        Exception GetInnerException(Exception ex)
        {
            if (ex.InnerException == null)
            {
                return ex;
            }
            return GetInnerException(ex.InnerException);
        }
    }
}
