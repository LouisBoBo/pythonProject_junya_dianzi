using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using MathNet.Numerics.Statistics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Text;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// SPC控制型控制图
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class SpcMonitorController : BaseRepository<TBL_SPC_MONITOR>
    {
        SpcHelper SpcHelper = new SpcHelper();

        public SpcMonitorController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取控制型控制图列表
        /// </summary>
        /// <param name="condition">查询关键字或高级查询json字符串</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        /// <param name="classify">控制图类型(1:产品特性,2:过程特性)</param>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, int start, int length, int classify = 1)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var conditionalModels = new List<IConditionalModel>
                {
                    new ConditionalModel { ConditionalType = ConditionalType.Equal, FieldName = "a.CSTATE", FieldValue = "A" },
                    new ConditionalModel { ConditionalType = ConditionalType.Equal, FieldName = "a.CSPC_CLASSIFY", FieldValue = $"{classify}" }
                };

                if (!string.IsNullOrEmpty(condition))
                {
                    if (condition.StartsWith("{") && condition.EndsWith("}"))
                    {
                        var obj = JObject.Parse(condition);
                        foreach (JProperty token in obj.AsEnumerable<JToken>())
                        {
                            if (token.Name == "CITEM_CODE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalCollections()
                                {
                                    ConditionalList = new List<KeyValuePair<WhereType, ConditionalModel>>()
                                    {
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.And, new ConditionalModel{ FieldName = "b.CITEM_NO", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() }),
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "b.CITEM_NAME", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() })
                                    }
                                });
                            }
                            if (token.Name == "CITEM_TYPE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalModel { ConditionalType = ConditionalType.Equal, FieldName = "a.CITEM_TYPE", FieldValue = token.Value?.ToString() });
                            }
                            if (token.Name == "CFACTORY_CODE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalCollections()
                                {
                                    ConditionalList = new List<KeyValuePair<WhereType, ConditionalModel>>()
                                    {
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.And, new ConditionalModel{ FieldName = "c.CWC_NO", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() }),
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "c.CWC_NAME", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() })
                                    }
                                });
                            }
                            if (token.Name == "CWORKSHOP_CODE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalCollections()
                                {
                                    ConditionalList = new List<KeyValuePair<WhereType, ConditionalModel>>()
                                    {
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.And, new ConditionalModel{ FieldName = "d.CWC_NO", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() }),
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "d.CWC_NAME", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() })
                                    }
                                });
                            }
                            if (token.Name == "CLINE_CODE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalCollections()
                                {
                                    ConditionalList = new List<KeyValuePair<WhereType, ConditionalModel>>()
                                    {
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.And, new ConditionalModel{ FieldName = "e.CWC_NO", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() }),
                                        new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "e.CWC_NAME", ConditionalType = ConditionalType.Like, FieldValue = token.Value?.ToString() })
                                    }
                                });
                            }
                            if (token.Name == "CCHARACTER_TYPE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalModel { ConditionalType = ConditionalType.Like, FieldName = "a.CCHARACTER_TYPE", FieldValue = token.Value?.ToString() });
                            }
                            if (token.Name == "CCHECK_ITEM_ID" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalModel { ConditionalType = ConditionalType.Like, FieldName = "a.CCHECK_ITEM_ID", FieldValue = token.Value?.ToString() });
                            }
                            if (token.Name == "CCHART_CODE" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalModel { ConditionalType = ConditionalType.Like, FieldName = "k.CCHART_CODE", FieldValue = token.Value?.ToString() });
                            }
                            if (token.Name == "CMONITOR_STATUS" && !string.IsNullOrEmpty(token.Value?.ToString()))
                            {
                                conditionalModels.Add(new ConditionalModel { ConditionalType = ConditionalType.Equal, FieldName = "a.CMONITOR_STATUS", FieldValue = token.Value?.ToString() });
                            }
                        }
                    }
                    else
                    {
                        conditionalModels.Add(new ConditionalCollections()
                        {
                            ConditionalList = new List<KeyValuePair<WhereType, ConditionalModel>>()
                            {
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.And, new ConditionalModel{ FieldName = "b.CITEM_NO", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "b.CITEM_NAME", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "a.CITEM_TYPE", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "c.CWC_NO" ,ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "c.CWC_NAME" ,ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "d.CWC_NO", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "d.CWC_NAME" ,ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "e.CWC_NO", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "e.CWC_NAME" ,ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "a.CCHARACTER_TYPE", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "k.CCHART_CODE", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "i.CCODE", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "i.CNAME", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "j.CEQUIPMENT_CODE", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "j.CEQUIPMENT_NAME", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "f.CPROCESS_NO", ConditionalType = ConditionalType.Like, FieldValue = condition }),
                                new KeyValuePair<WhereType, ConditionalModel>(WhereType.Or,  new ConditionalModel{ FieldName = "f.CPROCESS_NAME", ConditionalType = ConditionalType.Like, FieldValue = condition })
                            }
                        });
                    }
                }

                RefAsync<int> totalCount = 0;
                var SQL = DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => a.CFACTORY_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CWORKSHOP_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CLINE_ID == e.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f) => a.CPROCESS_ID == f.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g) => a.CMANAGER_USER_ID == g.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h) => a.CCHART_TYPE_ID == h.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c, d, e, f, g, h, i) => a.CCHECK_ITEM_ID == i.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j) => a.CDEVICE_ID == j.CID)
                    .LeftJoin<TBL_SPC_CHART>((a, b, c, d, e, f, g, h, i, j, k) => a.CCHART_ID == k.CID)
                    .Where(conditionalModels)
                    .Select((a, b, c, d, e, f, g, h, i, j, k) => new TBL_SPC_MONITOR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO,
                        CITEM_NAME = b.CITEM_NAME,
                        CFACTORY_CODE = c.CWC_NO,
                        CFACTORY_NAME = c.CWC_NAME,
                        CWORKSHOP_CODE = d.CWC_NO,
                        CWORKSHOP_NAME = d.CWC_NAME,
                        CLINE_CODE = e.CWC_NO,
                        CLINE_NAME = e.CWC_NAME,
                        CPROCESS_CODE = f.CPROCESS_NO,
                        CPROCESS_NAME = f.CPROCESS_NAME,
                        CMANAGER_USER_NAME = g.CDISPLAY_NAME,
                        CCHART_TYPE_NAME = h.CNAME,
                        CCHECK_ITEM_CODE = i.CCODE,
                        CCHECK_ITEM_NAME = i.CNAME,
                        CDEVICE_CODE = j.CEQUIPMENT_CODE,
                        CDEVICE_NAME = j.CEQUIPMENT_NAME,
                        CGROUP_SIZE = k.CGROUP_SIZE
                    })
                    .OrderBy(a => SqlFunc.IIF((a.CMONITOR_STATUS ?? 0) == 0, int.MaxValue, a.CMONITOR_STATUS), OrderByType.Asc)
                    .ToSqlString();

                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => a.CFACTORY_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CWORKSHOP_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CLINE_ID == e.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f) => a.CPROCESS_ID == f.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g) => a.CMANAGER_USER_ID == g.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h) => a.CCHART_TYPE_ID == h.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c, d, e, f, g, h, i) => a.CCHECK_ITEM_ID == i.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j) => a.CDEVICE_ID == j.CID)
                    .LeftJoin<TBL_SPC_CHART>((a, b, c, d, e, f, g, h, i, j, k) => a.CCHART_ID == k.CID)
                    .Where(conditionalModels)
                    .Select((a, b, c, d, e, f, g, h, i, j, k) => new TBL_SPC_MONITOR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO,
                        CITEM_NAME = b.CITEM_NAME,
                        CFACTORY_CODE = c.CWC_NO,
                        CFACTORY_NAME = c.CWC_NAME,
                        CWORKSHOP_CODE = d.CWC_NO,
                        CWORKSHOP_NAME = d.CWC_NAME,
                        CLINE_CODE = e.CWC_NO,
                        CLINE_NAME = e.CWC_NAME,
                        CPROCESS_CODE = f.CPROCESS_NO,
                        CPROCESS_NAME = f.CPROCESS_NAME,
                        CMANAGER_USER_NAME = g.CDISPLAY_NAME,
                        CCHART_TYPE_NAME = h.CNAME,
                        CCHECK_ITEM_CODE = i.CCODE,
                        CCHECK_ITEM_NAME = i.CNAME,
                        CDEVICE_CODE = j.CEQUIPMENT_CODE,
                        CDEVICE_NAME = j.CEQUIPMENT_NAME,
                        CGROUP_SIZE = k.CGROUP_SIZE
                    })
                    .OrderBy(a => SqlFunc.IIF((a.CMONITOR_STATUS ?? 0) == 0, int.MaxValue, a.CMONITOR_STATUS), OrderByType.Asc)
                    .ToOffsetPageAsync(start, length, totalCount);

                if (datas != null && datas.Count > 0)
                {
                    #region 检查是否有需要更新的监控状态

                    var list = new List<TBL_SPC_MONITOR>();

                    foreach (var item in datas)
                    {
                        var status = item.CVALID_END_TIME == null ? 0 : item.CVALID_END_TIME > DateTime.Now ? 10 : 20;
                        if (item.CMONITOR_STATUS != status)
                        {
                            item.CMONITOR_STATUS = status;
                            item.CDATETIME_MODIFIED = DateTime.Now;
                        }
                    }

                    if (list.Any())
                    {
                        await DBProvider.MainDB.Updateable(list).ExecuteCommandAsync();
                    }

                    #endregion

                    fr.Datas = datas;
                    fr.TotalRows = totalCount;
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 查看指定控制型控制图
        /// </summary>
        /// <param name="model">查询参数</param>
        [HttpPost]
        public async Task<FunctionResult> SearchChart(SearchChartRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                int defaultNumber = 0;
                var exp1 = Expressionable.Create<TBL_SPC_MONITOR, TBL_SPC_CHART>();

                exp1.And((a, b) => a.CSTATE == "A" && a.CSPC_CLASSIFY == model.CalcDim);

                var first = await DBProvider.MainDB.Queryable<TBL_SPC_MONITOR>().FirstAsync(t => t.CID == model.ChartId);

                if (model.ChartId > 0 && first != null)
                {
                    exp1.And((a, b) => a.CID == first.CID);
                }

                #region 生产信息

                if (model.IncomeInfo == null)
                {
                    if (first == null)
                        throw new Exception("工厂信息不能为空");
                    model.IncomeInfo = new IncomeInfoModel();
                    model.IncomeInfo.Factory = $"{first.CFACTORY_ID}";
                    model.IncomeInfo.Workshop = $"{first.CWORKSHOP_ID}";
                    model.IncomeInfo.Line = $"{first.CLINE_ID}";
                    model.IncomeInfo.Device = $"{first.CDEVICE_ID}";
                    defaultNumber = 50;
                }

                if (!string.IsNullOrEmpty(model.IncomeInfo.Factory))
                {
                    var factory = model.IncomeInfo.Factory.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(factory, a.CFACTORY_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Workshop))
                {
                    var workshop = model.IncomeInfo.Workshop.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(workshop, a.CWORKSHOP_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Line))
                {
                    var line = model.IncomeInfo.Line.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(line, a.CLINE_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Device))
                {
                    var device = model.IncomeInfo.Device.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(device, a.CDEVICE_ID));
                }

                #endregion

                #region 物料信息

                if (model.ItemInfo == null)
                {
                    if (first == null)
                        throw new Exception("物料信息不能为空");
                    model.ItemInfo = new ItemInfoModel();
                    model.ItemInfo.Process = $"{first.CPROCESS_ID}";
                    model.ItemInfo.ItemType = $"{first.CITEM_TYPE}";
                    model.ItemInfo.ItemCode = $"{first.CITEM_ID}";
                }

                if (!string.IsNullOrEmpty(model.ItemInfo.Process))
                {
                    var process = model.ItemInfo.Process.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(process, a.CPROCESS_ID));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemType))
                {
                    //注意:这里前端实际传的是物料类型名称
                    var itemType = model.ItemInfo.ItemType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(itemType, a.CITEM_TYPE));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemCode))
                {
                    //注意:这里前端实际传的是ID,而不是编码
                    var itemCode = model.ItemInfo.ItemCode.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(itemCode, a.CITEM_ID));
                }

                #endregion

                #region 检测信息

                if (model.CheckInfo == null)
                {
                    if (first == null)
                        throw new Exception("物料信息不能为空");
                    model.CheckInfo = new CheckInfoModel();
                    model.CheckInfo.CheckType = $"{first.CCHARACTER_TYPE}";
                    model.CheckInfo.CheckItem = $"{first.CCHECK_ITEM_ID}";
                }

                if (!string.IsNullOrEmpty(model.CheckInfo.CheckType))
                {
                    //注意:这里前端实际传的是特性类型名称
                    var checkType = model.CheckInfo.CheckType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(checkType, a.CCHARACTER_TYPE));
                }
                if (!string.IsNullOrEmpty(model.CheckInfo.CheckItem))
                {
                    var checkItem = model.CheckInfo.CheckItem.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp1.And((a, b) => SqlFunc.ContainsArray(checkItem, a.CCHECK_ITEM_ID));
                }
                else
                {
                    throw new Exception("请选择检测项目");
                }

                #endregion

                //获取控制图基本信息
                var data = await DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .InnerJoin<TBL_SPC_CHART>((a, b) => a.CCHART_ID == b.CID)
                    .Where(exp1.ToExpression())
                    .Select((a, b) => new TBL_SPC_MONITOR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CSPEC_UP_LIMIT = b.CSPEC_UP_LIMIT,
                        CSPEC_LOW_LIMIT = b.CSPEC_LOW_LIMIT,
                        CINNER_UP_LIMIT = b.CINNER_UP_LIMIT,
                        CINNER_LOW_LIMIT = b.CINNER_LOW_LIMIT,
                        CSPEC_STANDARD = b.CSPEC_STANDARD,
                        CUCL_UP_LIMIT = b.CUCL_UP_LIMIT,
                        CUCL_MIDDLE = b.CUCL_MIDDLE,
                        CUCL_LOW_LIMIT = b.CUCL_LOW_LIMIT,
                        CLCL_UP_LIMIT = b.CLCL_UP_LIMIT,
                        CLCL_MIDDLE = b.CLCL_MIDDLE,
                        CLCL_LOW_LIMIT = b.CLCL_LOW_LIMIT,
                        CGROUP_SIZE = b.CGROUP_SIZE,
                        CCPK = b.CCPK,
                        CCOV = b.CCOV,
                        CMEAN = b.CMEAN,
                        CCHANGE_NUM_LIST = SqlFunc.Subqueryable<TBL_SPC_CHART>().Where(t => t.CSTATE == "D" && t.CCHART_CODE == b.CCHART_CODE).ToList(t => t.CCHANGE_NUM),
                        CEXCEPTION_ACTION = SqlFunc.Subqueryable<TBL_SPC_EXCEPTION_ACTION>().Where(t => t.CCHART_ID == a.CID).ToList()
                    })
                    .FirstAsync();

                if (data != null)
                {
                    //获取控制图关联的判异规则
                    data.CRULES = await SpcHelper.GetChartRules(data.CCHART_ID ?? 0, DBProvider.MainDB);
                    if (data.CSPEC_UP_LIMIT.HasValue || data.CSPEC_LOW_LIMIT.HasValue)
                    {
                        var exp3 = Expressionable.Create<TBL_SPC_DATA, TBL_SPC_DATA_MONITOR_LINK>();

                        exp3.And((a, b) => a.CSTATE == "A" && b.CCHART_ID == data.CID);

                        #region 时间范围

                        switch (model.TimeType)
                        {
                            case 1:
                                exp3.And((a, b) => a.CCHECK_TIME.Year == DateTime.Now.Year);
                                break;
                            case 2:
                                exp3.And((a, b) => (a.CCHECK_TIME.Month - 1) / 3 + 1 == (DateTime.Now.Month - 1) / 3 + 1);
                                break;
                            case 3:
                                exp3.And((a, b) => a.CCHECK_TIME.ToString("yyyy-MM") == DateTime.Now.ToString("yyyy-MM"));
                                break;
                            case 4:
                                exp3.And((a, b) => SqlFunc.DateIsSame(a.CCHECK_TIME, DateTime.Now));
                                break;
                            case 5:
                                exp3.And((a, b) => a.CCHECK_TIME.Date >= model.CustomTime.StartDate.Date && a.CCHECK_TIME.Date <= model.CustomTime.EndDate.Date);
                                break;
                        }

                        #endregion

                        var query = DBProvider.MainDB
                            .Queryable<TBL_SPC_DATA>()
                            .With(SqlWith.NoLock)
                            .InnerJoin<TBL_SPC_DATA_MONITOR_LINK>((a, b) => a.CID == b.CDATA_ID)
                            .Where(exp3.ToExpression())
                            .OrderBy((a, b) => a.CCHECK_TIME, OrderByType.Desc);
                        if (defaultNumber > 0)
                        {
                            data.CSAMPLE_DATA = await query.Take(defaultNumber).ToListAsync();
                        }
                        else
                        {
                            data.CSAMPLE_DATA = await query.ToListAsync();
                        }
                        if (data.CSAMPLE_DATA != null && data.CSAMPLE_DATA.Any())
                        {
                            var info = SpcHelper.GetControlChartData(data);

                            var chart_data = new SampleDataStatisticsModel
                            {
                                X = info.X,
                                R = info.R,
                                USL = info.USL,
                                LSL = info.LSL,
                                NORMDIST = info.NORMDIST,
                                PROCESS_CAPABILITY = info.PROCESS_CAPABILITY
                            };

                            var exp2 = Expressionable.Create<TBL_SPC_EXCEPTION>();

                            #region 时间范围

                            switch (model.TimeType)
                            {
                                case 1:
                                    exp2.And(a => a.CDATETIME_CREATED.Year == DateTime.Now.Year);
                                    break;
                                case 2:
                                    exp2.And(a => (a.CDATETIME_CREATED.Month - 1) / 3 + 1 == (DateTime.Now.Month - 1) / 3 + 1);
                                    break;
                                case 3:
                                    exp2.And(a => a.CDATETIME_CREATED.ToString("yyyy-MM") == DateTime.Now.ToString("yyyy-MM"));
                                    break;
                                case 4:
                                    exp2.And(a => SqlFunc.DateIsSame(a.CDATETIME_CREATED, DateTime.Now));
                                    break;
                                case 5:
                                    exp2.And(a => a.CDATETIME_CREATED.Date >= model.CustomTime.StartDate.Date && a.CDATETIME_CREATED.Date <= model.CustomTime.EndDate.Date);
                                    break;
                            }

                            #endregion

                            var list = data.CSAMPLE_DATA
                                .Select((a, b) => new
                                {
                                    a.CCHECK_TIME,
                                    a.CTEST_VALUE,
                                    CVIOLATING_POINT_X = DBProvider.MainDB.Queryable<TBL_SPC_EXCEPTION>().With(SqlWith.NoLock).Where(x => x.CCHART_TYPE == 0 && x.CDATA_ID == a.CID).Count(),
                                    CVIOLATING_POINT_MR = DBProvider.MainDB.Queryable<TBL_SPC_EXCEPTION>().With(SqlWith.NoLock).Where(x => x.CCHART_TYPE == 1 && x.CDATA_ID == a.CID).Count()
                                })
                                .ToList();

                            //I控制图异常点数量趋势图
                            var x_outlier_trend_chart = list
                                .GroupBy(t => SpcHelper.GetDisplayDimension(model.TimeDim, t.CCHECK_TIME))
                                .Select(t => new { TIME = t.Key, VALUE = t.Sum(t => t.CVIOLATING_POINT_X) })
                                .ToList();

                            //MR控制图异常点数量趋势图
                            var mr_outlier_trend_chart = list
                                .GroupBy(t => SpcHelper.GetDisplayDimension(model.TimeDim, t.CCHECK_TIME))
                                .Select(t => new { TIME = t.Key, VALUE = t.Sum(t => t.CVIOLATING_POINT_MR) })
                                .ToList();

                            //计算规格中心
                            var scl = (Convert.ToDouble(data.CSPEC_UP_LIMIT) + Convert.ToDouble(data.CSPEC_LOW_LIMIT)) / 2;
                            //求公差带
                            var dif = Math.Abs(Convert.ToDouble(data.CSPEC_UP_LIMIT) - Convert.ToDouble(data.CSPEC_LOW_LIMIT));

                            //Mean偏移趋势图
                            var mean_trend_chart = list
                                .GroupBy(t => SpcHelper.GetDisplayDimension(model.TimeDim, t.CCHECK_TIME))
                                .Select(t1 => new { TIME = t1.Key, VALUE = Math.Round(Math.Abs(t1.Average(t2 => Convert.ToDouble(t2.CTEST_VALUE)) - scl) / (dif / 2) * 100, 1) })
                                .ToList();

                            //Cp/Cpk趋势图
                            var ca_cpk_trend_chart = new List<object>();
                            foreach (var item in list.GroupBy(t => SpcHelper.GetDisplayDimension(model.TimeDim, t.CCHECK_TIME)))
                            {
                                double cp = 0, cpk = 0;
                                double[] lst = item.Select(t => Convert.ToDouble(t.CTEST_VALUE)).ToArray();
                                if (lst.Length > 1)
                                {
                                    double[] mr = SpcHelper.CalculateMovingRange(lst);
                                    double movStd = mr.Average() / SpcHelper.D2;
                                    double u = lst.Average();
                                    double cpu = (Convert.ToDouble(data.CSPEC_UP_LIMIT) - u) / 3 / movStd;
                                    double cpl = (u - Convert.ToDouble(data.CSPEC_LOW_LIMIT)) / 3 / movStd;
                                    if (data.CSPEC_UP_LIMIT > 0 && data.CSPEC_LOW_LIMIT > 0)
                                    {
                                        cp = dif / 6 / movStd;
                                        cpk = Math.Min(cpu, cpl);
                                    }
                                    else if (data.CSPEC_UP_LIMIT > 0)
                                    {
                                        cpk = cpu;
                                    }
                                    else if (data.CSPEC_LOW_LIMIT > 0)
                                    {
                                        cpk = cpl;
                                    }
                                }
                                ca_cpk_trend_chart.Add(new { TIME = item.Key, CP_VALUE = Math.Round(cp, 2), CPK_VALUE = Math.Round(cpk, 2) });
                            }

                            //COV趋势图
                            var cov_trend_chart = list
                                .GroupBy(t => SpcHelper.GetDisplayDimension(model.TimeDim, t.CCHECK_TIME))
                                .Select(t1 => new
                                {
                                    TIME = t1.Key,
                                    VALUE = Math.Round((t1.Count() > 1 ? t1.Select(t => Convert.ToDouble(t.CTEST_VALUE)).StandardDeviation() : 0) / t1.Average(t => Convert.ToDouble(t.CTEST_VALUE)) * 100, 2)
                                })
                                .ToList();

                            chart_data.X_OUTLIER_TREND_CHART = new { DATA = x_outlier_trend_chart };
                            chart_data.MR_OUTLIER_TREND_CHART = new { DATA = mr_outlier_trend_chart };
                            chart_data.MEAN_TREND_CHART = new { DATA = mean_trend_chart, TARGET = data.CMEAN };
                            chart_data.CA_CPK_TREND_CHART = new { DATA = ca_cpk_trend_chart, TARGET = data.CCPK };
                            chart_data.COV_TREND_CHART = new { DATA = cov_trend_chart, TARGET = data.CCOV };

                            data.CCHART_DATA = chart_data;
                        }
                    }
                    else
                    {
                        fr.Content = "规格上限值或下限值不能为空，请输入后重新分析！";
                    }

                    fr.Datas = data;
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 获取SPC数据
        /// </summary>
        /// <param name="code">控制图编码</param>
        /// <param name="timeStart">开始时间</param>
        /// <param name="timeEnd">结束时间</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetSampleList(string code, DateTime? timeStart, DateTime? timeEnd, int start, int length)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //查询关联的生产数据
                var list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_DATA>()
                    .InnerJoin<TBL_SPC_DATA_MONITOR_LINK>((a, b) => a.CID == b.CDATA_ID)
                    .InnerJoin<TBL_SPC_MONITOR>((a, b, c) => b.CCHART_ID == c.CID)
                    .InnerJoin<TBL_SPC_CHART>((a, b, c, d) => c.CCHART_ID == d.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e) => c.CCHART_TYPE_ID == e.CID)
                    .Where((a, b, c, d, e) => c.CSTATE == "A" && c.CCHART_CODE == code)
                    .WhereIF(timeStart.HasValue && timeEnd.HasValue, (a, b, c, d, e) => a.CCHECK_TIME.Date >= timeStart.Value.Date && a.CCHECK_TIME.Date <= timeEnd.Value.Date)
                    .OrderByDescending((a, b, c, d, e) => c.CCHART_CODE)
                    .OrderByDescending((a, b, c, d, e) => a.CCHECK_TIME)
                    .Select((a, b, c, d, e) => new
                    {
                        a.CID,
                        CPRODUCTION_TIME = a.CCHECK_TIME,
                        a.CFACTORY_CODE,
                        a.CFACTORY_NAME,
                        a.CWORKSHOP_CODE,
                        a.CWORKSHOP_NAME,
                        a.CLINE_CODE,
                        a.CLINE_NAME,
                        a.CPROCESS_CODE,
                        a.CPROCESS_NAME,
                        a.CEM_CODE,
                        a.CEM_NAME,
                        a.CMA_TYPE_CODE,
                        a.CMA_TYPE_NAME,
                        a.CMA_CODE,
                        a.CMA_NAME,
                        a.CTEST_ITEM_CODE,
                        a.CTEST_ITEM_NAME,
                        a.CTEST_ITEM_TYPE_CODE,
                        a.CTEST_ITEM_TYPE_NAME,
                        a.CTEST_VALUE,
                        a.CBATCH_NO,
                        a.CUNIT_NAME,
                        a.CSOURCE_NAME,
                        c.CCHART_CODE,
                        c.CMONITOR_STATUS,
                        d.CANALYSIS_STATE,
                        c.CMONITOR_PARAM,
                        d.CUCL_UP_LIMIT,
                        d.CUCL_LOW_LIMIT,
                        a.CGROUP_STD,
                        CMEAN_VALUE = a.CMEAN_VALUE ?? a.CTEST_VALUE,
                        a.CRANGE,
                        d.CGROUP_SIZE,
                        CCHART_TYPE_NAME = e.CNAME,
                        d.CANALYSIS_PARAM,
                        CANALYSIS_NUM = 0
                    })
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Datas = list;
                fr.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 添加控制型控制图
        /// </summary>
        /// <param name="model">控制型控制图实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_SPC_MONITOR model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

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
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 更新控制型控制图
        /// </summary>
        /// <param name="model">控制型控制图实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_SPC_MONITOR model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        await db.Updateable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 自动计算控制型控制图
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AutoSpcChart()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //获取运行中的控制型控制图列表
                var chart_list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .With(SqlWith.NoLock)
                    .LeftJoin<TBL_SPC_CHART>((a, b) => a.CCHART_ID == b.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c) => a.CITEM_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g, h) => a.CMANAGER_USER_ID == h.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h, i) => a.CCHART_TYPE_ID == i.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c, d, e, f, g, h, i, j) => a.CCHECK_ITEM_ID == j.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j, k) => a.CDEVICE_ID == k.CID)
                    .Where((a, b, c, d, e, f, g, h, i, j, k) => a.CSTATE == "A")
                    .OrderBy((a, b, c, d, e, f, g, h, i, j, k) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, i, j, k) => new TBL_SPC_MONITOR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CGROUP_SIZE = b.CGROUP_SIZE,
                        CSPEC_UP_LIMIT = b.CSPEC_UP_LIMIT,
                        CSPEC_LOW_LIMIT = b.CSPEC_LOW_LIMIT,
                        CINNER_UP_LIMIT = b.CINNER_UP_LIMIT,
                        CINNER_LOW_LIMIT = b.CINNER_LOW_LIMIT,
                        CSPEC_STANDARD = b.CSPEC_STANDARD,
                        CUCL_UP_LIMIT = b.CUCL_UP_LIMIT,
                        CUCL_MIDDLE = b.CUCL_MIDDLE,
                        CUCL_LOW_LIMIT = b.CUCL_LOW_LIMIT,
                        CLCL_UP_LIMIT = b.CLCL_UP_LIMIT,
                        CLCL_MIDDLE = b.CLCL_MIDDLE,
                        CLCL_LOW_LIMIT = b.CLCL_LOW_LIMIT,
                        CITEM_CODE = c.CITEM_NO,
                        CITEM_NAME = c.CITEM_NAME,
                        CFACTORY_CODE = d.CWC_NO,
                        CFACTORY_NAME = d.CWC_NAME,
                        CWORKSHOP_CODE = e.CWC_NO,
                        CWORKSHOP_NAME = e.CWC_NAME,
                        CLINE_CODE = f.CWC_NO,
                        CLINE_NAME = f.CWC_NAME,
                        CPROCESS_CODE = g.CPROCESS_NO,
                        CPROCESS_NAME = g.CPROCESS_NAME,
                        CMANAGER_USER_NAME = h.CDISPLAY_NAME,
                        CCHART_TYPE_NAME = i.CNAME,
                        CCHECK_ITEM_CODE = j.CCODE,
                        CCHECK_ITEM_NAME = j.CNAME,
                        CDEVICE_CODE = k.CEQUIPMENT_CODE,
                        CDEVICE_NAME = k.CEQUIPMENT_NAME
                    })
                .ToListAsync();

                int total_data = 0;
                int total_error = 0;
                StringBuilder builder = new StringBuilder();

                foreach (var item in chart_list)
                {
                    try
                    {
                        //1.保存接入的检测数据
                        //2.保存检测数据和控制图关系
                        //3.保存异常点数据

                        var exp1 = Expressionable.Create<TBL_SPC_DATA>().And(a => a.CSTATE == "A");

                        //工厂编码
                        if (!string.IsNullOrWhiteSpace(item.CFACTORY_CODE))
                        {
                            exp1.And(a => a.CFACTORY_CODE == item.CFACTORY_CODE);
                        }
                        //车间编码
                        if (!string.IsNullOrWhiteSpace(item.CWORKSHOP_CODE))
                        {
                            exp1.And(a => a.CWORKSHOP_CODE == item.CWORKSHOP_CODE);
                        }
                        //产线编码
                        if (!string.IsNullOrWhiteSpace(item.CLINE_CODE))
                        {
                            exp1.And(a => a.CLINE_CODE == item.CLINE_CODE);
                        }
                        //工序编码
                        if (!string.IsNullOrWhiteSpace(item.CPROCESS_CODE))
                        {
                            exp1.And(a => a.CPROCESS_CODE == item.CPROCESS_CODE);
                        }
                        //设备编码
                        if (!string.IsNullOrWhiteSpace(item.CDEVICE_CODE))
                        {
                            exp1.And(a => a.CEM_CODE == item.CDEVICE_CODE);
                        }
                        //物料编码
                        if (!string.IsNullOrWhiteSpace(item.CITEM_CODE))
                        {
                            exp1.And(a => a.CMA_CODE == item.CITEM_CODE);
                        }
                        //检测项目编码
                        if (!string.IsNullOrWhiteSpace(item.CCHECK_ITEM_CODE))
                        {
                            exp1.And(a => a.CTEST_ITEM_CODE == item.CCHECK_ITEM_CODE);
                        }

                        //获取最后一次接入的数据
                        var maxID = await DBProvider.MainDB.Queryable<TBL_SPC_DATA>().Where(exp1.ToExpression()).MaxAsync(t => t.CSOURCE_ID);

                        var exp2 = Expressionable.Create<TBL_SPC_DATA_SOURCE>().And(a => a.CSTATE == "A" && a.CID > maxID);

                        #region 查询筛选条件

                        //工厂编码
                        if (!string.IsNullOrWhiteSpace(item.CFACTORY_CODE))
                        {
                            exp2.And(a => a.CFACTORY_CODE == item.CFACTORY_CODE);
                        }
                        //车间编码
                        if (!string.IsNullOrWhiteSpace(item.CWORKSHOP_CODE))
                        {
                            exp2.And(a => a.CWORKSHOP_CODE == item.CWORKSHOP_CODE);
                        }
                        //产线编码
                        if (!string.IsNullOrWhiteSpace(item.CLINE_CODE))
                        {
                            exp2.And(a => a.CLINE_CODE == item.CLINE_CODE);
                        }
                        //工序编码
                        if (!string.IsNullOrWhiteSpace(item.CPROCESS_CODE))
                        {
                            exp2.And(a => a.CPROCESS_CODE == item.CPROCESS_CODE);
                        }
                        //设备编码
                        if (!string.IsNullOrWhiteSpace(item.CDEVICE_CODE))
                        {
                            exp2.And(a => a.CEM_CODE == item.CDEVICE_CODE);
                        }
                        //物料编码
                        if (!string.IsNullOrWhiteSpace(item.CITEM_CODE))
                        {
                            exp2.And(a => a.CMA_CODE == item.CITEM_CODE);
                        }
                        //检测项目编码
                        if (!string.IsNullOrWhiteSpace(item.CCHECK_ITEM_CODE))
                        {
                            exp2.And(a => a.CTEST_ITEM_CODE == item.CCHECK_ITEM_CODE);
                        }

                        #endregion

                        //根据控制图基础信息获取接入的生产数据
                        var spc_datas = await DBProvider.MainDB
                            .Queryable<TBL_SPC_DATA_SOURCE>()
                            .With(SqlWith.NoLock)
                            .Where(exp2.ToExpression())
                            .OrderBy(a => a.CPRODUCTION_TIME)
                            .Select(a => new TBL_SPC_DATA
                            {
                                CBATCH_NO = a.CBATCH_NO,
                                CCHECK_TIME = a.CPRODUCTION_TIME,
                                CFACTORY_CODE = a.CFACTORY_CODE,
                                CFACTORY_NAME = a.CFACTORY_NAME,
                                CWORKSHOP_CODE = a.CWORKSHOP_CODE,
                                CWORKSHOP_NAME = a.CWORKSHOP_NAME,
                                CLINE_CODE = a.CLINE_CODE,
                                CLINE_NAME = a.CLINE_NAME,
                                CPROCESS_CODE = a.CPROCESS_CODE,
                                CPROCESS_NAME = a.CPROCESS_NAME,
                                CEM_CODE = a.CEM_CODE,
                                CEM_NAME = a.CEM_NAME,
                                CMA_TYPE_CODE = a.CMA_TYPE_CODE,
                                CMA_TYPE_NAME = a.CMA_TYPE_NAME,
                                CMA_CODE = a.CMA_CODE,
                                CMA_NAME = a.CMA_NAME,
                                CTEST_ITEM_CODE = a.CTEST_ITEM_CODE,
                                CTEST_ITEM_NAME = a.CTEST_ITEM_NAME,
                                CTEST_ITEM_TYPE_CODE = a.CTEST_ITEM_TYPE_CODE,
                                CTEST_ITEM_TYPE_NAME = a.CTEST_ITEM_TYPE_NAME,
                                CTEST_VALUE = a.CTEST_VALUE,
                                CMEAN_VALUE = a.CTEST_VALUE,
                                CSOURCE_ID = a.CID,
                                CSOURCE_NAME = "接入数据"
                            })
                            .ToListAsync();

                        if (spc_datas == null || !spc_datas.Any())
                        {
                            var status = item.CVALID_END_TIME == null ? 0 : item.CVALID_END_TIME > DateTime.Now ? 10 : 20;
                            if (item.CMONITOR_STATUS != status)
                            {
                                item.CMONITOR_STATUS = status;
                                item.CDATETIME_MODIFIED = DateTime.Now;
                                await DBProvider.MainDB.Updateable(item).UpdateColumns(t => new { t.CMONITOR_STATUS, t.CDATETIME_MODIFIED }).ExecuteCommandAsync();
                            }
                            continue;
                        }

                        for (int i = 0; i < spc_datas.Count; i++)
                        {
                            spc_datas[i].CSEQ = i;
                        }

                        //检测数据
                        var check_datas = spc_datas.Select(t => new SampleDataCalcModel { Id = t.CID, Batch = t.CBATCH_NO, Time = t.CCHECK_TIME, Value = Convert.ToDouble(t.CTEST_VALUE) }).ToList();

                        //计算极差
                        var mr_datas = SpcHelper.CalculateMovingRange(check_datas);
                        // 计算组内标准差
                        double mrStdDev = 0;
                        if (mr_datas.Count > 1)
                        {
                            mrStdDev = mr_datas.Select(t => t.Value).StandardDeviation();
                        }

                        //获取当前控制图的判异规则
                        item.CRULES = await SpcHelper.GetChartRules(item.CCHART_ID ?? 0, DBProvider.MainDB);

                        //获取I控制图异常点
                        var i_violation_point = SpcHelper.CalcViolationPointByRule(check_datas, Convert.ToDouble(item.CUCL_UP_LIMIT), Convert.ToDouble(item.CUCL_MIDDLE), Convert.ToDouble(item.CUCL_LOW_LIMIT), Convert.ToDouble(item.CSPEC_UP_LIMIT), Convert.ToDouble(item.CSPEC_LOW_LIMIT), 0, item.CRULES);

                        //获取MR控制图异常点
                        var mr_violation_point = SpcHelper.CalcViolationPointByRule(mr_datas, Convert.ToDouble(item.CLCL_UP_LIMIT), Convert.ToDouble(item.CLCL_MIDDLE), Convert.ToDouble(item.CLCL_LOW_LIMIT), Convert.ToDouble(item.CSPEC_UP_LIMIT), Convert.ToDouble(item.CSPEC_LOW_LIMIT), 1, item.CRULES);

                        //分析后的异常点
                        var violation_point_list = i_violation_point.Concat(mr_violation_point).SelectMany(t1 => t1.Rules.Select(t2 => new TBL_SPC_EXCEPTION { CCHART_ID = item.CID, CCHART_TYPE = t1.ChartType, CDATA_ID = t1.Id, CRULE_ID = t2.Key, CDESC = t2.Value })).ToList();

                        //检测数据
                        var links = check_datas.Select(t => new TBL_SPC_DATA_MONITOR_LINK { CDATA_ID = t.Id, CCHART_ID = item.CID, CIS_CALC = "Y", CEXCEPTION_NUM = violation_point_list.Count(x => x.CDATA_ID == t.Id) }).ToList();

                        foreach (var data in spc_datas)
                        {
                            data.CGROUP_STD = Convert.ToDecimal(mrStdDev);
                            var mr_data = mr_datas.Find(t => t.Id == data.CID);
                            if (mr_data != null)
                            {
                                data.CRANGE = Convert.ToDecimal(mr_data.Value);
                            }
                        }

                        try
                        {
                            await DBProvider.MainDB.BeginTranAsync();

                            //保存检测数据
                            await DBProvider.MainDB.Insertable<TBL_SPC_DATA>(spc_datas).ExecuteCommandAsync();

                            //保存检测数据和控制图关系
                            await DBProvider.MainDB.Insertable<TBL_SPC_DATA_MONITOR_LINK>(links).ExecuteCommandAsync();

                            //保存异常点
                            if (violation_point_list != null && violation_point_list.Any())
                            {
                                await DBProvider.MainDB.Insertable<TBL_SPC_EXCEPTION>(violation_point_list).ExecuteCommandAsync();
                            }

                            //更新最后一次执行时间
                            item.CLAST_MONITOR_TIME = DateTime.Now;
                            item.CDATETIME_MODIFIED = DateTime.Now;
                            //执行成功后自动延长有效结束时间
                            item.CVALID_END_TIME = DateTime.Now.AddDays(3);
                            item.CMONITOR_STATUS = 10;
                            item.CDESC = $"本次共计算批次数量:{check_datas.Count}";
                            await DBProvider.MainDB.Updateable(item).UpdateColumns(t => new { t.CLAST_MONITOR_TIME, t.CDATETIME_MODIFIED, t.CVALID_END_TIME, t.CDESC }).ExecuteCommandAsync();

                            await DBProvider.MainDB.CommitTranAsync();

                            total_data += check_datas.Count;
                        }
                        catch (Exception)
                        {
                            await DBProvider.MainDB.RollbackTranAsync();
                            throw;
                        }
                    }
                    catch (Exception ex)
                    {
                        total_error++;
                        builder.AppendLine($"{total_error}.{ex.Message}");
                        item.CDESC = $"发生错误:{ex.Message}";
                        item.CDATETIME_MODIFIED = DateTime.Now;
                        await DBProvider.MainDB.Updateable(item).UpdateColumns(t => new { t.CDESC, t.CDATETIME_MODIFIED }).ExecuteCommandAsync();
                    }
                }

                if (builder.Length > 0)
                {
                    if (total_data > 0)
                    {
                        rst.Content = $"成功执行批次数量：{total_data}，但存在{total_error}个错误：{builder}";
                    }
                    else
                    {
                        rst.Content = $"执行失败，存在{total_error}个错误：{builder}";
                    }
                }
                else
                {
                    rst.Content = $"执行成功，共计执行批次数量：{total_data}";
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