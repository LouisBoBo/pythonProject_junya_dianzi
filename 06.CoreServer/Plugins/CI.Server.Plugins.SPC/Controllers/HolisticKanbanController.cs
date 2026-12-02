using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// SPC异常整体看板
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class HolisticKanbanController : BaseRepository<TBL_SPC_EXCEPTION>
    {
        SpcHelper SpcHelper = new SpcHelper();

        public HolisticKanbanController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 查询异常整体看板
        /// </summary>
        /// <param name="model">查询参数</param>
        [HttpPost]
        public async Task<FunctionResult> SearchChart(SearchChartRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_SPC_EXCEPTION, TBL_SPC_MONITOR, TBL_SPC_DATA, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC, TBL_BD_ITEM>();

                exp.And((a, b, c, d, e, f, g) => c.CSTATE == "A" && b.CSPC_CLASSIFY == model.CalcDim);

                #region 时间范围

                switch (model.TimeType)
                {
                    case 1:
                        exp.And((a, b, c, d, e, f, g) => c.CCHECK_TIME.Year == DateTime.Now.Year);
                        break;
                    case 2:
                        exp.And((a, b, c, d, e, f, g) => (c.CCHECK_TIME.Month - 1) / 3 + 1 == (DateTime.Now.Month - 1) / 3 + 1);
                        break;
                    case 3:
                        exp.And((a, b, c, d, e, f, g) => c.CCHECK_TIME.ToString("yyyy-MM") == DateTime.Now.ToString("yyyy-MM"));
                        break;
                    case 4:
                        exp.And((a, b, c, d, e, f, g) => SqlFunc.DateIsSame(c.CCHECK_TIME, DateTime.Now));
                        break;
                    case 5:
                        exp.And((a, b, c, d, e, f, g) => c.CDATETIME_CREATED.Date >= model.CustomTime.StartDate.Date && c.CCHECK_TIME.Date <= model.CustomTime.EndDate.Date);
                        break;
                }

                #endregion

                #region 生产信息

                if (!string.IsNullOrEmpty(model.IncomeInfo.Factory))
                {
                    var factory = model.IncomeInfo.Factory.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(factory, b.CFACTORY_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Workshop))
                {
                    var workshop = model.IncomeInfo.Workshop.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(workshop, b.CWORKSHOP_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Line))
                {
                    var line = model.IncomeInfo.Line.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(line, b.CLINE_ID));
                }
                if (!string.IsNullOrEmpty(model.IncomeInfo.Device))
                {
                    var device = model.IncomeInfo.Device.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(device, b.CDEVICE_ID));
                }

                #endregion

                #region 物料信息

                if (!string.IsNullOrEmpty(model.ItemInfo.Process))
                {
                    var process = model.ItemInfo.Process.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(process, b.CPROCESS_ID));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemType))
                {
                    //注意:这里前端实际传的是物料类型名称
                    var itemType = model.ItemInfo.ItemType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(itemType, b.CITEM_TYPE));
                }
                if (!string.IsNullOrEmpty(model.ItemInfo.ItemCode))
                {
                    //注意:这里前端实际传的是ID,而不是编码
                    var itemCode = model.ItemInfo.ItemCode.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(itemCode, b.CITEM_ID));
                }

                #endregion

                #region 检测信息

                if (!string.IsNullOrEmpty(model.CheckInfo.CheckType))
                {
                    //注意:这里前端实际传的是特性类型名称
                    var checkType = model.CheckInfo.CheckType.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(checkType, b.CCHARACTER_TYPE));
                }
                if (!string.IsNullOrEmpty(model.CheckInfo.CheckItem))
                {
                    var checkItem = model.CheckInfo.CheckItem.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => Convert.ToInt64(t)).ToList();
                    exp.And((a, b, c, d, e, f, g) => SqlFunc.ContainsArray(checkItem, b.CCHECK_ITEM_ID));
                }

                #endregion

                var list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_EXCEPTION>()
                    .InnerJoin<TBL_SPC_MONITOR>((a, b) => a.CCHART_ID == b.CID)
                    .InnerJoin<TBL_SPC_DATA>((a, b, c) => a.CDATA_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => b.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => b.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => b.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_ITEM>((a, b, c, d, e, f, g) => b.CITEM_ID == g.CID)
                    .Where(exp.ToExpression())
                    .OrderBy((a, b, c, d, e, f, g) => c.CCHECK_TIME, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        c.CCHECK_TIME,
                        CFACTORY_CODE = d.CWC_NO,
                        CWORKSHOP_CODE = e.CWC_NO,
                        CLINE_CODE = f.CWC_NO,
                        CMA_TYPE_NAME = b.CITEM_TYPE,
                        CMA_CODE = g.CITEM_NO
                    })
                    .ToListAsync();

                //SPC异常整体看板数据
                var datas = list
                   //根据时间分组
                   .GroupBy(t => SpcHelper.DateTime2Dimension(model.TimeDim[0], t.CCHECK_TIME))
                   .Select(t1 => new
                   {
                       TIME = t1.Key,
                       //根据空间分组
                       DATA = t1.GroupBy(t2 => SpcHelper.Space2Dimension(model.TimeDim[1], t2.CFACTORY_CODE, t2.CWORKSHOP_CODE, t2.CLINE_CODE, t2.CMA_TYPE_NAME, t2.CMA_CODE))
                                .Select(t2 => new { KEY = t2.Key, VALUE = t2.Count() })
                                .ToList()
                   })
                   .ToList();

                int index = 0;
                if (model.PageIndex > 0)
                {
                    index = model.PageIndex - 1;
                }
                fr.Datas = datas.Skip(index).Take(model.PageSize).ToList();
                fr.TotalRows = datas?.Count ?? 0;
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
