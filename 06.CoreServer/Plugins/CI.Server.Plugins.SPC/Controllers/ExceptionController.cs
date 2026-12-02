using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 异常点数量看板
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class ExceptionController : BaseRepository<TBL_SPC_EXCEPTION>
    {
        SpcHelper SpcHelper = new SpcHelper();

        public ExceptionController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 查询异常点数量看板
        /// </summary>
        /// <param name="model">查询参数</param>
        [HttpPost]
        public async Task<FunctionResult> SearchChart(SearchChartRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_SPC_EXCEPTION, TBL_SPC_MONITOR, TBL_SPC_DATA, TBL_SPC_ITEM>();

                exp.And((a, b, c, d) => c.CSTATE == "A" && b.CSPC_CLASSIFY == model.CalcDim);

                #region 时间范围

                switch (model.TimeType)
                {
                    case 1:
                        exp.And((a, b, c, d) => c.CCHECK_TIME.Year == DateTime.Now.Year);
                        break;
                    case 2:
                        exp.And((a, b, c, d) => (c.CCHECK_TIME.Month - 1) / 3 + 1 == (DateTime.Now.Month - 1) / 3 + 1);
                        break;
                    case 3:
                        exp.And((a, b, c, d) => c.CCHECK_TIME.ToString("yyyy-MM") == DateTime.Now.ToString("yyyy-MM"));
                        break;
                    case 4:
                        exp.And((a, b, c, d) => SqlFunc.DateIsSame(c.CCHECK_TIME, DateTime.Now));
                        break;
                    case 5:
                        exp.And((a, b, c, d) => c.CCHECK_TIME.Date >= model.CustomTime.StartDate.Date && c.CCHECK_TIME.Date <= model.CustomTime.EndDate.Date);
                        break;
                }

                #endregion

                #region 生产信息

                if (!string.IsNullOrEmpty(model.IncomeInfo.Factory))
                {
                    var factory = model.IncomeInfo.Factory.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(factory, b.CFACTORY_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Workshop))
                {
                    var workshop = model.IncomeInfo.Workshop.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(workshop, b.CWORKSHOP_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Line))
                {
                    var line = model.IncomeInfo.Line.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(line, b.CLINE_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Device))
                {
                    var device = model.IncomeInfo.Device.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(device, b.CDEVICE_ID));
                }

                #endregion

                #region 物料信息

                if (!string.IsNullOrEmpty(model.ItemInfo.Process))
                {
                    var process = model.ItemInfo.Process.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(process, b.CPROCESS_ID));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemType))
                {
                    //注意:这里前端实际传的是物料类型名称
                    var itemType = model.ItemInfo.ItemType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(itemType, b.CITEM_TYPE));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemCode))
                {
                    //注意:这里前端实际传的是ID,而不是编码
                    var itemCode = model.ItemInfo.ItemCode.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(itemCode, b.CITEM_ID));
                }

                #endregion

                #region 检测信息

                if (!string.IsNullOrEmpty(model.CheckInfo.CheckType))
                {
                    //注意:这里前端实际传的是特性类型名称
                    var checkType = model.CheckInfo.CheckType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(checkType, b.CCHARACTER_TYPE));
                }
                if (!string.IsNullOrEmpty(model.CheckInfo.CheckItem))
                {
                    var checkItem = model.CheckInfo.CheckItem.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(checkItem, b.CCHECK_ITEM_ID));
                }

                #endregion

                #region 判异规则

                if (model.Rules != null && model.Rules.Any())
                {
                    exp.And((a, b, c, d) => SqlFunc.ContainsArray(model.Rules, a.CRULE_ID));
                }

                #endregion

                var list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_EXCEPTION>()
                    .InnerJoin<TBL_SPC_MONITOR>((a, b) => a.CCHART_ID == b.CID)
                    .InnerJoin<TBL_SPC_DATA>((a, b, c) => a.CDATA_ID == c.CID)
                    .InnerJoin<TBL_SPC_ITEM>((a, b, c, d) => b.CCHECK_ITEM_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => b.CFACTORY_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => b.CWORKSHOP_ID == f.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f, g) => b.CLINE_ID == g.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c, d, e, f, g, h) => b.CITEM_ID == h.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g, h, i) => b.CPROCESS_ID == i.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j) => b.CDEVICE_ID == j.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT_TYPE>((a, b, c, d, e, f, g, h, i, j, k) => j.CTYPE_ID == k.CID)
                    .Where(exp.ToExpression())
                    .Select((a, b, c, d, e, f, g, h, i, j, k) => new
                    {
                        CCHECK_TIME = c.CCHECK_TIME,
                        CTEST_ITEM_NAME = d.CNAME,
                        CFACTORY_CODE = e.CWC_NO,
                        CWORKSHOP_CODE = f.CWC_NO,
                        CLINE_CODE = g.CWC_NO,
                        CITEM_TYPE = b.CITEM_TYPE,
                        CITEM_CODE = h.CITEM_NO,
                        CPROCESS_CODE = i.CPROCESS_NO,
                        CDEVICE_CODE = j.CEQUIPMENT_CODE,
                        CDEVICE_TYPE = k.CEQUIPMENT_TYPE_NAME
                    })
                    .ToListAsync();

                //OOC数量趋势图
                var OOC_TREND_CHART = list.GroupBy(t => SpcHelper.GetDisplayDimension(model.TimeDim, t.CCHECK_TIME)).Select(t => new { X = t.Key, Y = t.Count() }).ToList();

                //By工序OOC数量
                var OOC_BY_PROCESS = list.GroupBy(t => t.CPROCESS_CODE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By工厂OOC数量
                var OOC_BY_FACTORY = list.GroupBy(t => t.CFACTORY_CODE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By车间OOC数量
                var OOC_BY_WORKSHOP = list.GroupBy(t => t.CWORKSHOP_CODE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By产线OOC数量
                var OOC_BY_LINE = list.GroupBy(t => t.CLINE_CODE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By设备类型OOC数量
                var OOC_BY_DEVICE_TYPE = list.GroupBy(t => t.CDEVICE_TYPE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By设备编号OOC数量
                var OOC_BY_DEVICE_CODE = list.GroupBy(t => t.CDEVICE_CODE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By物料类型OOC数量
                var OOC_BY_ITEM_TYPE = list.GroupBy(t => t.CITEM_TYPE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();
                //By物料编码OOC数量
                var OOC_BY_ITEM_CODE = list.GroupBy(t => t.CITEM_CODE).Select(t => new { X = t.Key, Y = t.Count() }).ToList();

                #region By物料编码OOC数量柏拉图

                var OOC_PLATO_CHART_BY_ITEM_CODE = new List<object>();
                var _ITEM_CODE_GROUP_LIST = list.GroupBy(t => t.CITEM_CODE).OrderByDescending(t => t.Count());
                var _ITEM_CODE_TOP10_LIST = _ITEM_CODE_GROUP_LIST.Take(10).ToList();
                var _ITEM_CODE_OTHER_LIST = _ITEM_CODE_GROUP_LIST.Skip(10).ToList();
                double _ITEM_CODE_TOTAL = 0;

                for (int i = 0; i < _ITEM_CODE_TOP10_LIST.Count; i++)
                {
                    var item = _ITEM_CODE_TOP10_LIST[i];
                    if (i == _ITEM_CODE_TOP10_LIST.Count - 1 && (_ITEM_CODE_OTHER_LIST == null || !_ITEM_CODE_OTHER_LIST.Any()))
                    {
                        _ITEM_CODE_TOTAL = 100;
                    }
                    else
                    {
                        _ITEM_CODE_TOTAL += Math.Round(item.Count() / (double)list.Count * 100, 1);
                    }
                    OOC_PLATO_CHART_BY_ITEM_CODE.Add(new { X = item.Key, NG = item.Count(), Y = Math.Round(_ITEM_CODE_TOTAL, 1) });
                }

                if (_ITEM_CODE_OTHER_LIST != null && _ITEM_CODE_OTHER_LIST.Any())
                {
                    OOC_PLATO_CHART_BY_ITEM_CODE.Add(new { X = "其他", NG = _ITEM_CODE_OTHER_LIST.Sum(t => t.Count()), Y = 100 });
                }

                #endregion

                #region By检测项目OOC数量柏拉图

                var OOC_PLATO_CHART_BY_CHECK_ITEM = new List<object>();
                var _CHECK_ITEM_GROUP_LIST = list.GroupBy(t => t.CTEST_ITEM_NAME).OrderByDescending(t => t.Count());
                var _CHECK_ITEM_TOP10_LIST = _CHECK_ITEM_GROUP_LIST.Take(10).ToList();
                var _CHECK_ITEM_OTHER_LIST = _CHECK_ITEM_GROUP_LIST.Skip(10).ToList();
                double _CHECK_ITEM_TOTAL = 0;

                foreach (var item in _CHECK_ITEM_TOP10_LIST)
                {
                    _CHECK_ITEM_TOTAL += Math.Round(item.Count() / (double)list.Count * 100, 1);
                    OOC_PLATO_CHART_BY_CHECK_ITEM.Add(new { X = item.Key, NG = item.Count(), Y = Math.Round(_CHECK_ITEM_TOTAL, 1) });
                }

                if (_CHECK_ITEM_OTHER_LIST != null && _CHECK_ITEM_OTHER_LIST.Any())
                {
                    OOC_PLATO_CHART_BY_CHECK_ITEM.Add(new { X = "其他", NG = _CHECK_ITEM_OTHER_LIST.Sum(t => t.Count()), Y = 100 });
                }

                #endregion

                fr.Datas = new { OOC_TREND_CHART, OOC_BY_PROCESS, OOC_BY_FACTORY, OOC_BY_WORKSHOP, OOC_BY_LINE, OOC_BY_DEVICE_TYPE, OOC_BY_DEVICE_CODE, OOC_BY_ITEM_TYPE, OOC_BY_ITEM_CODE, OOC_PLATO_CHART_BY_ITEM_CODE, OOC_PLATO_CHART_BY_CHECK_ITEM };
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 处理异常点
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateViolatingPoint(TBL_SPC_EXCEPTION_ACTION model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_SPC_EXCEPTION_ACTION>().FirstAsync(t => t.CCHART_ID == model.CCHART_ID && t.CDATA_ID == model.CDATA_ID);
                if (data != null)
                {
                    data.CUSER_CREATED = CurrentUserName;
                    data.CDATETIME_MODIFIED = DateTime.Now;
                    data.CIS_LOP = model.CIS_LOP;
                    data.CHANDLED_CONTENT = model.CHANDLED_CONTENT;
                    data.CDESC = model.CDESC;

                    await DBProvider.MainDB.Updateable(data).ExecuteCommandAsync();
                }
                else
                {
                    await DBProvider.MainDB.Insertable(model).ExecuteCommandAsync();
                }
                rst.Content = "提交成功";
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
