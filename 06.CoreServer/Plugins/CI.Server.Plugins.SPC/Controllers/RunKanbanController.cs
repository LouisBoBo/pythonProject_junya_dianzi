using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 控制图全局看板
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class RunKanbanController : BaseRepository<TBL_SPC_EXCEPTION>
    {
        SpcHelper SpcHelper = new SpcHelper();

        public RunKanbanController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 查询全局看板
        /// </summary>
        /// <param name="model">查询参数</param>
        [HttpPost]
        public async Task<FunctionResult> SearchChart(SearchChartRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_SPC_MONITOR, TBL_SPC_CHART, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC>();

                exp.And((a, b, c, d, e) => a.CSTATE == "A" && a.CSPC_CLASSIFY == model.CalcDim);

                #region 生产信息

                if (!string.IsNullOrEmpty(model.IncomeInfo.Factory))
                {
                    var factory = model.IncomeInfo.Factory.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(factory, a.CFACTORY_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Workshop))
                {
                    var workshop = model.IncomeInfo.Workshop.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(workshop, a.CWORKSHOP_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Line))
                {
                    var line = model.IncomeInfo.Line.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(line, a.CLINE_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Device))
                {
                    var device = model.IncomeInfo.Device.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(device, a.CDEVICE_ID));
                }

                #endregion

                #region 物料信息

                if (!string.IsNullOrEmpty(model.ItemInfo.Process))
                {
                    var process = model.ItemInfo.Process.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(process, a.CPROCESS_ID));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemType))
                {
                    //注意:这里前端实际传的是物料类型名称
                    var itemType = model.ItemInfo.ItemType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(itemType, a.CITEM_TYPE));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemCode))
                {
                    //注意:这里前端实际传的是ID,而不是编码
                    var itemCode = model.ItemInfo.ItemCode.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(itemCode, a.CITEM_ID));
                }

                #endregion

                #region 检测信息

                if (!string.IsNullOrEmpty(model.CheckInfo.CheckType))
                {
                    //注意:这里前端实际传的是特性类型名称
                    var checkType = model.CheckInfo.CheckType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(checkType, a.CCHARACTER_TYPE));
                }
                if (!string.IsNullOrEmpty(model.CheckInfo.CheckItem))
                {
                    var checkItem = model.CheckInfo.CheckItem.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e) => SqlFunc.ContainsArray(checkItem, a.CCHECK_ITEM_ID));
                }

                #endregion

                #region 检查是否有需要更新的监控状态

                var update_list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .Where(a => a.CSTATE == "A" && a.CSPC_CLASSIFY == model.CalcDim && a.CMONITOR_STATUS != (a.CVALID_END_TIME == null ? 0 : a.CVALID_END_TIME > DateTime.Now ? 10 : 20))
                    .Select(a => new TBL_SPC_MONITOR
                    {
                        CID = a.CID,
                        CMONITOR_STATUS = a.CVALID_END_TIME == null ? 0 : a.CVALID_END_TIME > DateTime.Now ? 10 : 20,
                        CDATETIME_MODIFIED = SqlFunc.GetDate()
                    })
                    .ToListAsync();

                if (update_list != null && update_list.Any())
                {
                    await DBProvider.MainDB.Updateable(update_list).UpdateColumns(t => new { t.CMONITOR_STATUS, t.CDATETIME_MODIFIED }).ExecuteCommandAsync();
                }

                #endregion

                //线根据查询条件筛选数据
                var list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .InnerJoin<TBL_SPC_CHART>((a, b) => a.CCHART_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => a.CFACTORY_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CWORKSHOP_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CLINE_ID == e.CID)
                    .Where(exp.ToExpression())
                    .Select((a, b, c, d, e) => new
                    {
                        a.CFACTORY_ID,
                        CFACTORY_CODE = c.CWC_NO,
                        CFACTORY_NAME = SqlFunc.IsNull(c.CWC_DESC, c.CWC_NAME),
                        a.CWORKSHOP_ID,
                        CWORKSHOP_CODE = d.CWC_NO,
                        CWORKSHOP_NAME = d.CWC_NAME,
                        a.CLINE_ID,
                        CLINE_CODE = e.CWC_NO,
                        CLINE_NAME = e.CWC_NAME,
                        a.CMONITOR_STATUS
                    })
                    .ToListAsync();

                var datas = new List<object>();
                int _NOT_NUM, _STOP_NUM, _IN_NUM;

                foreach (var item1 in list.GroupBy(t => new { t.CFACTORY_ID, t.CFACTORY_CODE, t.CFACTORY_NAME }))
                {
                    var workshops = new List<object>();
                    //获取当前工厂的车间数据
                    foreach (var item2 in item1.GroupBy(t => new { t.CWORKSHOP_ID, t.CWORKSHOP_CODE, t.CWORKSHOP_NAME }))
                    {
                        var lines = new List<object>();
                        //获取当前车间的产线数据
                        foreach (var item3 in item2.GroupBy(t => new { t.CLINE_ID, t.CLINE_CODE, t.CLINE_NAME }))
                        {
                            _IN_NUM = item3.Count(t => t.CMONITOR_STATUS == 10);
                            _STOP_NUM = item3.Count(t => t.CMONITOR_STATUS == 20);
                            _NOT_NUM = item3.Count(t => (t.CMONITOR_STATUS ?? 0) == 0);
                            var line = new
                            {
                                item1.Key.CFACTORY_ID,
                                item2.Key.CWORKSHOP_ID,
                                item3.Key.CLINE_ID,
                                CCODE = item3.Key.CLINE_CODE,
                                CNAME = item3.Key.CLINE_NAME,
                                CTOTAL = item3.Count(),
                                CNOT_NUM = _NOT_NUM,
                                CIN_NUM = _IN_NUM,
                                CSTOP_NUM = _STOP_NUM,
                                CSTATUS_COLOR = SpcHelper.StatusToColor(_NOT_NUM, _STOP_NUM, _IN_NUM),
                            };
                            lines.Add(line);
                        }
                        _IN_NUM = item2.Count(t => t.CMONITOR_STATUS == 10);
                        _STOP_NUM = item2.Count(t => t.CMONITOR_STATUS == 20);
                        _NOT_NUM = item2.Count(t => (t.CMONITOR_STATUS ?? 0) == 0);
                        var workshop = new
                        {
                            item1.Key.CFACTORY_ID,
                            item2.Key.CWORKSHOP_ID,
                            CLINE_ID = 0,
                            CCODE = item2.Key.CWORKSHOP_CODE,
                            CNAME = item2.Key.CWORKSHOP_NAME,
                            CTOTAL = item2.Count(),
                            CNOT_NUM = _NOT_NUM,
                            CIN_NUM = _IN_NUM,
                            CSTOP_NUM = _STOP_NUM,
                            CSTATUS_COLOR = SpcHelper.StatusToColor(_NOT_NUM, _STOP_NUM, _IN_NUM),
                            CDATAS = lines
                        };
                        workshops.Add(workshop);
                    }
                    _IN_NUM = item1.Count(t => t.CMONITOR_STATUS == 10);
                    _STOP_NUM = item1.Count(t => t.CMONITOR_STATUS == 20);
                    _NOT_NUM = item1.Count(t => (t.CMONITOR_STATUS ?? 0) == 0);
                    var factory = new
                    {
                        item1.Key.CFACTORY_ID,
                        CWORKSHOP_ID = 0,
                        CLINE_ID = 0,
                        CCODE = item1.Key.CFACTORY_CODE,
                        CNAME = item1.Key.CFACTORY_NAME,
                        CTOTAL = item1.Count(),
                        CNOT_NUM = _NOT_NUM,
                        CIN_NUM = _IN_NUM,
                        CSTOP_NUM = _STOP_NUM,
                        CSTATUS_COLOR = SpcHelper.StatusToColor(_NOT_NUM, _STOP_NUM, _IN_NUM),
                        CDATAS = workshops
                    };
                    datas.Add(factory);
                }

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
        /// 获取控制图清单
        /// 前端需要传控制图运行状态、工厂、车间、产线
        /// </summary>
        /// <param name="model">查询参数</param>
        [HttpPost]
        public async Task<FunctionResult> GetChartList(SearchChartRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_SPC_MONITOR, TBL_SPC_CHART, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC>();

                exp.And((a, b, c, d, e) => a.CSTATE == "A" && a.CSPC_CLASSIFY == model.CalcDim);

                #region 运行状态

                switch (model.Status)
                {
                    case 1: exp.And((a, b, c, d, e) => a.CMONITOR_STATUS == null || a.CMONITOR_STATUS == 0); break;//未运行
                    case 2: exp.And((a, b, c, d, e) => a.CMONITOR_STATUS == 20); break;//停止运行
                    case 3: exp.And((a, b, c, d, e) => a.CMONITOR_STATUS == 10); break;//正在运行
                }

                #endregion

                #region 生产信息

                if (Convert.ToInt64(model.IncomeInfo.Factory) > 0)
                {
                    exp.And((a, b, c, d, e) => a.CFACTORY_ID == Convert.ToInt64(model.IncomeInfo.Factory));
                }
                if (Convert.ToInt64(model.IncomeInfo.Workshop) > 0)
                {
                    exp.And((a, b, c, d, e) => a.CWORKSHOP_ID == Convert.ToInt64(model.IncomeInfo.Workshop));
                }
                if (Convert.ToInt64(model.IncomeInfo.Line) > 0)
                {
                    exp.And((a, b, c, d, e) => a.CLINE_ID == Convert.ToInt64(model.IncomeInfo.Line));
                }

                #endregion

                //根据查询条件筛选数据
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_MONITOR>()
                    .InnerJoin<TBL_SPC_CHART>((a, b) => a.CCHART_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => a.CFACTORY_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CWORKSHOP_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CLINE_ID == e.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f) => a.CPROCESS_ID == f.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g) => a.CDEVICE_ID == g.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c, d, e, f, g, h) => a.CITEM_ID == h.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c, d, e, f, g, h, i) => a.CCHECK_ITEM_ID == i.CID)
                    .Where(exp.ToExpression())
                    .Select((a, b, c, d, e, f, g, h, i) => new
                    {
                        a.CID,
                        b.CCHART_CODE,
                        a.CMONITOR_STATUS,
                        a.CLAST_MONITOR_TIME,
                        CFACTORY_CODE = c.CWC_NO,
                        CWORKSHOP_CODE = d.CWC_NO,
                        CLINE_CODE = e.CWC_NO,
                        CPROCESS_CODE = f.CPROCESS_NO,
                        CDEVICE_CODE = g.CEQUIPMENT_CODE,
                        a.CITEM_TYPE,
                        CITEM_CODE = h.CITEM_NO,
                        a.CCHARACTER_TYPE,
                        CCHECK_ITEM_CODE = i.CCODE
                    })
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
    }
}
