using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Helpers;
using MathNet.Numerics.Statistics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// SPC分析型控制图
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class SpcChartController : BaseRepository<TBL_SPC_CHART>
    {
        SpcHelper SpcHelper = new SpcHelper();
        MinioHelper MinioHelper = new MinioHelper();

        public SpcChartController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            MinioHelper.Initialize(DBProvider.MainDB);
        }

        /// <summary>
        /// 获取分析控制图列表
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
                var exp = Expressionable.Create<TBL_SPC_CHART, TBL_BD_ITEM, TBL_SPC_ITEM, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC, TBL_BD_PROCESS, TBL_SYS_USER, TBL_SPC_CHART_TYPE>();

                #region 构建高级查询条件

                exp.And((a, b, c, d, e, f, g, h, i) => a.CSTATE == "A" && a.CSPC_CLASSIFY == classify);

                if (!string.IsNullOrWhiteSpace(condition))
                {
                    condition = condition.Trim('\r', '\n', ' ');
                    if (condition.StartsWith("{") && condition.EndsWith("}") || condition.StartsWith("[") && condition.EndsWith("]"))
                    {
                        var dict = JObject.Parse(condition);
                        if (dict != null)
                        {
                            if (dict.ContainsKey("CITEM_CODE") && !string.IsNullOrEmpty(dict["CITEM_CODE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => b.CITEM_NO == dict.Value<string>("CITEM_CODE") || b.CITEM_NAME == dict.Value<string>("CITEM_CODE"));
                            }
                            if (dict.ContainsKey("CITEM_TYPE") && !string.IsNullOrEmpty(dict["CITEM_TYPE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => a.CITEM_TYPE == dict.Value<string>("CITEM_TYPE"));
                            }
                            if (dict.ContainsKey("CFACTORY_CODE") && !string.IsNullOrEmpty(dict["CFACTORY_CODE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => d.CWC_NO == dict.Value<string>("CFACTORY_CODE") || d.CWC_NAME == dict.Value<string>("CFACTORY_CODE"));
                            }
                            if (dict.ContainsKey("CWORKSHOP_CODE") && !string.IsNullOrEmpty(dict["CWORKSHOP_CODE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => e.CWC_NO == dict.Value<string>("CWORKSHOP_CODE") || e.CWC_NAME == dict.Value<string>("CWORKSHOP_CODE"));
                            }
                            if (dict.ContainsKey("CLINE_CODE") && !string.IsNullOrEmpty(dict["CLINE_CODE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => f.CWC_NO == dict.Value<string>("CLINE_CODE") || f.CWC_NAME == dict.Value<string>("CLINE_CODE"));
                            }
                            if (dict.ContainsKey("CCHARACTER_TYPE") && !string.IsNullOrEmpty(dict["CCHARACTER_TYPE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => a.CCHARACTER_TYPE == dict.Value<string>("CCHARACTER_TYPE"));
                            }
                            if (dict.ContainsKey("CCHECK_ITEM_ID") && !string.IsNullOrEmpty(dict["CCHECK_ITEM_ID"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => a.CCHECK_ITEM_ID == dict.Value<long?>("CCHECK_ITEM_ID"));
                            }
                            if (dict.ContainsKey("CCHART_CODE") && !string.IsNullOrEmpty(dict["CCHART_CODE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => a.CCHART_CODE.Contains(dict.Value<string>("CCHART_CODE") ?? ""));
                            }
                            if (dict.ContainsKey("CANALYSIS_STATE") && !string.IsNullOrEmpty(dict["CANALYSIS_STATE"]?.ToString()))
                            {
                                exp.And((a, b, c, d, e, f, g, h, i) => a.CANALYSIS_STATE == dict.Value<int>("CANALYSIS_STATE"));
                            }
                        }
                    }
                    else
                    {
                        //关键字查询
                        exp.And((a, b, c, d, e, f, g, h, i) => a.CCHART_CODE.Contains(condition) || b.CITEM_NO.Contains(condition) || b.CITEM_NAME.Contains(condition) || a.CITEM_TYPE.Contains(condition) || d.CWC_NO.Contains(condition) || d.CWC_NAME.Contains(condition) || e.CWC_NO.Contains(condition) || e.CWC_NAME.Contains(condition) || f.CWC_NO.Contains(condition) || f.CWC_NAME.Contains(condition) || a.CCHARACTER_TYPE.Contains(condition));
                    }
                }

                #endregion

                RefAsync<int> totalCount = 0;
                //获取分析型控制图列表
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g, h) => a.CMANAGER_USER_ID == h.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h, i) => a.CCHART_TYPE_ID == i.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j) => a.CDEVICE_ID == j.CID)
                    .Where(exp.ToExpression())
                    .OrderBy((a, b, c, d, e, f, g, h, i, j) => a.CANALYSIS_STATE, OrderByType.Desc)
                    .OrderBy((a, b, c, d, e, f, g, h, i, j) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, i, j) => new TBL_SPC_CHART
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO,
                        CITEM_NAME = b.CITEM_NAME,
                        CCHECK_ITEM_CODE = c.CCODE,
                        CCHECK_ITEM_NAME = c.CNAME,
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
                        CDEVICE_CODE = j.CEQUIPMENT_CODE,
                        CDEVICE_NAME = j.CEQUIPMENT_NAME
                    })
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Datas = datas;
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
        /// 获取分析控制图变更记录列表
        /// </summary>
        /// <param name="code">控制图编码</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetChangeRecord(string code, int start = 1, int length = 10000)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_SYS_USER>((a, b) => a.CMANAGER_USER_ID == b.CID)
                    .Where((a, b) => a.CSTATE == "D" && a.CCHART_CODE == code)
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Datas = datas;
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
        /// 获取分析数据列表
        /// </summary>
        /// <param name="id">分析控制图ID</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetAnalysisDataList(long id, int start, int length)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_SPC_CHART>().FirstAsync(t => t.CID == id);

                RefAsync<int> totalCount = 0;
                var list = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART_SAMPLE>()
                    .InnerJoin<TBL_SPC_CHART>((a, b) => a.CCHART_ID == b.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c) => b.CCHART_TYPE_ID == c.CID)
                    .Where((a, b, c) => a.CSTATE == "A" && b.CSTATE == "D" && b.CCHART_CODE == model.CCHART_CODE)
                    .OrderByDescending((a, b, c) => b.CCHANGE_NUM)
                    .OrderByDescending((a, b, c) => a.CSEQ)
                    .Select((a, b, c) => new
                    {
                        CID = a.CID,
                        CANALYSIS_STATE = b.CANALYSIS_STATE,
                        CCHANGE_NUM = a.CANALYSIS_NUM,
                        CPARAM_SEQ = a.CSEQ,
                        CMEAN_VALUE = a.CMEAN_VALUE ?? a.CTEST_VALUE,
                        CGROUP_STD = a.CGROUP_STD,
                        CRANGE = a.CRANGE,
                        CCHART_TYPE_NAME = c.CNAME,
                        CGROUP_SIZE = b.CGROUP_SIZE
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
        /// 获取管理阶段数据列表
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
                var exp1 = Expressionable.Create<TBL_SPC_DATA_SOURCE>();
                var exp2 = Expressionable.Create<TBL_SPC_CHART_SAMPLE>();

                exp1.And(a => a.CSTATE == "A");
                exp2.And(a => a.CSTATE == "A");

                //获取当前控制图的基本信息,用于筛选关联数据
                var model = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h) => a.CDEVICE_ID == h.CID)
                    .Where((a, b, c, d, e, f, g, h) => a.CCHART_CODE == code)
                    .Select((a, b, c, d, e, f, g, h) => new
                    {
                        CITEM_CODE = b.CITEM_NO,
                        CCHECK_ITEM_CODE = c.CCODE,
                        CFACTORY_CODE = d.CWC_NO,
                        CWORKSHOP_CODE = e.CWC_NO,
                        CLINE_CODE = f.CWC_NO,
                        CPROCESS_CODE = g.CPROCESS_NO,
                        CDEVICE_CODE = h.CEQUIPMENT_CODE,
                        a.CCHARACTER_TYPE
                    })
                    .FirstAsync();

                #region 查询筛选条件

                if (timeStart.HasValue && timeEnd.HasValue)
                {
                    exp1.And(a => a.CPRODUCTION_TIME.Date >= timeStart.Value.Date && a.CPRODUCTION_TIME.Date <= timeEnd.Value.Date);
                    exp2.And(a => a.CPRODUCTION_TIME.Date >= timeStart.Value.Date && a.CPRODUCTION_TIME.Date <= timeEnd.Value.Date);
                }

                if (!string.IsNullOrWhiteSpace(model.CFACTORY_CODE))
                {
                    exp1.And(a => a.CFACTORY_CODE == model.CFACTORY_CODE || a.CFACTORY_NAME == model.CFACTORY_CODE);
                    exp2.And(a => a.CFACTORY_CODE == model.CFACTORY_CODE || a.CFACTORY_NAME == model.CFACTORY_CODE);
                }
                if (!string.IsNullOrWhiteSpace(model.CWORKSHOP_CODE))
                {
                    exp1.And(a => a.CWORKSHOP_CODE == model.CWORKSHOP_CODE || a.CWORKSHOP_NAME == model.CWORKSHOP_CODE);
                    exp2.And(a => a.CWORKSHOP_CODE == model.CWORKSHOP_CODE || a.CWORKSHOP_NAME == model.CWORKSHOP_CODE);
                }
                if (!string.IsNullOrWhiteSpace(model.CLINE_CODE))
                {
                    exp1.And(a => a.CLINE_CODE == model.CLINE_CODE || a.CLINE_NAME == model.CLINE_CODE);
                    exp2.And(a => a.CLINE_CODE == model.CLINE_CODE || a.CLINE_NAME == model.CLINE_CODE);
                }
                if (!string.IsNullOrWhiteSpace(model.CPROCESS_CODE))
                {
                    exp1.And(a => a.CPROCESS_CODE == model.CPROCESS_CODE || a.CPROCESS_NAME == model.CPROCESS_CODE);
                    exp2.And(a => a.CPROCESS_CODE == model.CPROCESS_CODE || a.CPROCESS_NAME == model.CPROCESS_CODE);
                }
                if (!string.IsNullOrWhiteSpace(model.CDEVICE_CODE))
                {
                    exp1.And(a => a.CEM_CODE == model.CDEVICE_CODE || a.CEM_NAME == model.CDEVICE_CODE);
                    exp2.And(a => a.CEM_CODE == model.CDEVICE_CODE || a.CEM_NAME == model.CDEVICE_CODE);
                }
                if (!string.IsNullOrWhiteSpace(model.CITEM_CODE))
                {
                    exp1.And(a => a.CMA_CODE == model.CITEM_CODE || a.CMA_NAME == model.CITEM_CODE);
                    exp2.And(a => a.CMA_CODE == model.CITEM_CODE || a.CMA_NAME == model.CITEM_CODE);
                }
                if (!string.IsNullOrWhiteSpace(model.CCHECK_ITEM_CODE))
                {
                    exp1.And(a => a.CTEST_ITEM_CODE == model.CCHECK_ITEM_CODE || a.CTEST_ITEM_NAME == model.CCHECK_ITEM_CODE);
                    exp2.And(a => a.CTEST_ITEM_CODE == model.CCHECK_ITEM_CODE || a.CTEST_ITEM_NAME == model.CCHECK_ITEM_CODE);
                }

                #endregion

                //获取接入的检测数据
                var sources = DBProvider.MainDB
                    .Queryable<TBL_SPC_DATA_SOURCE>()
                    .Where(exp1.ToExpression())
                    .Select(a => new TBL_SPC_CHART_SAMPLE
                    {
                        CID = a.CID,
                        CDATETIME_CREATED = a.CDATETIME_CREATED,
                        CPRODUCTION_TIME = a.CPRODUCTION_TIME,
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
                        CBATCH_NO = a.CBATCH_NO,
                        CUNIT_NAME = a.CUNIT_NAME,
                        CSOURCE_NAME = "生产数据",
                        CCHART_CODE = "",
                        CANALYSIS_STATE = 0,
                        CMONITOR_PARAM = "",
                        CUCL_UP_LIMIT = 0,
                        CUCL_LOW_LIMIT = 0,
                        CGROUP_STD = 0,
                        CMEAN_VALUE = a.CTEST_VALUE,
                        CRANGE = 0,
                        CGROUP_SIZE = 0,
                        CCHART_TYPE_NAME = "",
                        CANALYSIS_PARAM = "",
                        CANALYSIS_NUM = 0
                    });

                //获取导入及已保存的检测数据
                var samples = DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART_SAMPLE>()
                    .LeftJoin<TBL_SPC_CHART>((a, b) => a.CCHART_ID == b.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c) => b.CCHART_TYPE_ID == c.CID)
                    .Where(exp2.ToExpression())
                    .Where((a, b, c) => a.CCHART_ID == null || b.CSTATE == "A")
                    .Select((a, b, c) => new TBL_SPC_CHART_SAMPLE
                    {
                        CID = a.CID,
                        CDATETIME_CREATED = a.CDATETIME_CREATED,
                        CPRODUCTION_TIME = a.CPRODUCTION_TIME,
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
                        CBATCH_NO = a.CBATCH_NO,
                        CUNIT_NAME = a.CUNIT_NAME,
                        CSOURCE_NAME = "导入数据",
                        CCHART_CODE = b.CCHART_CODE,
                        CANALYSIS_STATE = b.CANALYSIS_STATE,
                        CMONITOR_PARAM = b.CMONITOR_PARAM,
                        CUCL_UP_LIMIT = b.CUCL_UP_LIMIT,
                        CUCL_LOW_LIMIT = b.CUCL_LOW_LIMIT,
                        CGROUP_STD = a.CGROUP_STD,
                        CMEAN_VALUE = a.CMEAN_VALUE ?? a.CTEST_VALUE,
                        CRANGE = a.CRANGE,
                        CGROUP_SIZE = b.CGROUP_SIZE,
                        CCHART_TYPE_NAME = c.CNAME,
                        CANALYSIS_PARAM = b.CANALYSIS_PARAM,
                        CANALYSIS_NUM = a.CANALYSIS_NUM
                    });

                RefAsync<int> totalCount = 0;
                //接入数据和导入及已保存的数据合并返回
                var list = await DBProvider.MainDB
                    .UnionAll(sources, samples)
                    .OrderByDescending(t => SqlFunc.IIF(t.CCHART_CODE == code, 1, 0))
                    .OrderByDescending(t => t.CPRODUCTION_TIME)
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Data = model;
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
        /// 根据ID获取分析控制图明细
        /// </summary>
        /// <param name="id">分析控制图ID</param>
        [HttpGet]
        public override async Task<FunctionResult> GetByID(long id)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g, h) => a.CMANAGER_USER_ID == h.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h, i) => a.CCHART_TYPE_ID == i.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j) => a.CDEVICE_ID == j.CID)
                    .Where((a, b, c, d, e, f, g, h, i, j) => a.CID == id)
                    .Select((a, b, c, d, e, f, g, h, i, j) => new TBL_SPC_CHART
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO,
                        CITEM_NAME = b.CITEM_NAME,
                        CCHECK_ITEM_CODE = c.CCODE,
                        CCHECK_ITEM_NAME = c.CNAME,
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
                        CDEVICE_CODE = j.CEQUIPMENT_CODE,
                        CDEVICE_NAME = j.CEQUIPMENT_NAME,
                        CSAMPLE_DATA = SqlFunc.Subqueryable<TBL_SPC_CHART_SAMPLE>().Where(t => t.CCHART_ID == a.CID).ToList(),
                        CCHANGE_NUM_LIST = SqlFunc.Subqueryable<TBL_SPC_CHART>().Where(t => t.CSTATE == "D" && t.CCHART_CODE == a.CCHART_CODE).ToList(t => t.CCHANGE_NUM)
                    })
                    .FirstAsync();

                if (data != null)
                {
                    data.CRULES = await SpcHelper.GetChartRules(data.CID, DBProvider.MainDB);
                    if (data.CSAMPLE_DATA != null && data.CSAMPLE_DATA.Any())
                    {
                        if (DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Any(t => t.CCHART_ID == data.CID))
                        {
                            #region 获取已保存的分析数据

                            var _ChartDataList = await DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Where(t => t.CCHART_ID == data.CID).ToListAsync();
                            if (_ChartDataList != null && _ChartDataList.Any())
                            {
                                var chart_data = new JObject();
                                foreach (var items in _ChartDataList.GroupBy(t => t.CCATEGORY))
                                {
                                    var obj = new JObject();
                                    foreach (var item in items)
                                    {
                                        obj.Add(item.CKEY, JToken.Parse(item.CVALUE?.ToString() ?? ""));
                                    }
                                    chart_data.Add(items.Key, obj);
                                }
                                data.CCHART_DATA = chart_data;
                            }

                            #endregion
                        }
                        else
                        {
                            #region 重新分析检测数据

                            int index = 0;
                            //检测数据
                            var _SampleData = data.CSAMPLE_DATA
                                .OrderBy(t => t.CPRODUCTION_TIME)
                                .Select(t => new SampleDataCalcModel
                                {
                                    Id = t.CID,
                                    Batch = t.CBATCH_NO,
                                    Seq = index++,
                                    Time = t.CPRODUCTION_TIME,
                                    Value = Convert.ToDouble(t.CTEST_VALUE)
                                })
                                .ToList();
                            //分析检测数据
                            if (data.CCHART_TYPE_CODE == "XMR")
                            {
                                data.CCHART_DATA = SpcHelper.GetAnalysisChartDataXMR(_SampleData, Convert.ToDouble(data.CSPEC_UP_LIMIT), Convert.ToDouble(data.CSPEC_LOW_LIMIT), false, 0, 0, data.CRULES);
                            }
                            else if (data.CCHART_TYPE_CODE == "XR")
                            {
                                var factors = await DBProvider.MainDB
                                    .Queryable<TBL_SPC_FACTOR>()
                                    .InnerJoin<TBL_SPC_CHART_TYPE>((a, b) => a.CCHART_TYPE == b.CID)
                                    .Select((a, b) => new { a.CN, a.CFACTOR, b.CCODE })
                                    .ToListAsync();
                                var factorDict = factors.GroupBy(t => t.CCODE).ToDictionary(t1 => t1.Key, t2 => t2.ToDictionary(t3 => t3.CN ?? 0, t4 => Convert.ToDouble(t4.CFACTOR)));

                                //均值 - 极差图
                                data.CCHART_DATA = SpcHelper.GetAnalysisChartDataXR(_SampleData, Convert.ToDouble(data.CSPEC_UP_LIMIT), Convert.ToDouble(data.CSPEC_LOW_LIMIT), false, 0, 0, data.CRULES, factorDict);
                            }

                            if (data.CCHART_DATA != null)
                            {
                                //保存分析后的数据
                                await SpcHelper.SaveChartData(DBProvider.MainDB, data.CID, data.CCHART_DATA);

                                var obj = JObject.FromObject(data.CCHART_DATA);
                                if (obj != null)
                                {
                                    //更新分析后的数据
                                    data.CUCL_UP_LIMIT = Convert.ToDecimal(obj.SelectToken("X.UCL") ?? 0);
                                    data.CUCL_MIDDLE = Convert.ToDecimal(obj.SelectToken("X.CL") ?? 0);
                                    data.CUCL_LOW_LIMIT = Convert.ToDecimal(obj.SelectToken("X.LCL") ?? 0);
                                    data.CLCL_UP_LIMIT = Convert.ToDecimal(obj.SelectToken("R.UCL") ?? 0);
                                    data.CLCL_MIDDLE = Convert.ToDecimal(obj.SelectToken("R.CL") ?? 0);
                                    data.CLCL_LOW_LIMIT = Convert.ToDecimal(obj.SelectToken("R.LCL") ?? 0);
                                }
                            }

                            #endregion
                        }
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
        /// 下载文件
        /// </summary>
        /// <param name="code">模板编号</param>
        /// <param name="chartId">控制图ID</param>
        [HttpGet]
        public async Task<ActionResult> DownloadFile(string code, long chartId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var template = await DBProvider.MainDB.Queryable<TBL_SYS_IMPORT_TEMPLATE>().FirstAsync(t => t.CSTATE == "A" && t.CNO == code);
                if (template == null || string.IsNullOrWhiteSpace(template.CFILE_NAME) || string.IsNullOrWhiteSpace(template.CFILE_PATH))
                {
                    throw new Exception("找不到模板信息");
                }

                #region 获取模板文件

                //尝试从表中获取模板文件
                var content = template.CFILE_BODY;
                var extension = Path.GetExtension(template.CFILE_NAME)?.ToLower();

                if (content == null || content.Length == 0)
                {
                    //尝试从MiniIO中获取模板文件
                    if (!string.IsNullOrWhiteSpace(template.CFILE_PATH))
                    {
                        var objectName = $"import/{template.CID}{extension}";
                        using (var fileStream = await MinioHelper.DownloadFile("templates", objectName))
                        {
                            if (fileStream.Length > 0)
                            {
                                content = new byte[fileStream.Length];
                                fileStream.Read(content, 0, content.Length);
                            }
                        }
                    }
                }

                if (content == null || content.Length == 0)
                {
                    throw new Exception("找不到模板文件");
                }

                #endregion

                if (extension == ".xlsx" || extension == ".csv")
                {
                    //获取选择的控制图基础数据
                    var data = await DBProvider.MainDB
                        .Queryable<TBL_SPC_CHART>()
                        .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                        .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                        .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                        .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h) => a.CDEVICE_ID == h.CID)
                        .Where((a, b, c, d, e, f, g, h) => a.CID == chartId)
                        .Select((a, b, c, d, e, f, g, h) => new TBL_SPC_CHART
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CITEM_CODE = b.CITEM_NO,
                            CITEM_NAME = b.CITEM_NAME,
                            CCHECK_ITEM_CODE = c.CCODE,
                            CCHECK_ITEM_NAME = c.CNAME,
                            CFACTORY_CODE = d.CWC_NO,
                            CFACTORY_NAME = d.CWC_NAME,
                            CWORKSHOP_CODE = e.CWC_NO,
                            CWORKSHOP_NAME = e.CWC_NAME,
                            CLINE_CODE = f.CWC_NO,
                            CLINE_NAME = f.CWC_NAME,
                            CPROCESS_CODE = g.CPROCESS_NO,
                            CPROCESS_NAME = g.CPROCESS_NAME,
                            CDEVICE_CODE = h.CEQUIPMENT_CODE,
                            CDEVICE_NAME = h.CEQUIPMENT_NAME,
                            CITEM_TYPE_CODE = SqlFunc.Subqueryable<TBL_BD_ITEM_TYPE>().Where(t => t.CITEM_TYPE_NAME == a.CITEM_TYPE).Select(t => t.CITEM_TYPE_NO),
                            CCHARACTER_TYPE_CODE = SqlFunc.Subqueryable<TBL_SPC_ITEM_TYPE>().Where(t => t.CNAME == a.CCHARACTER_TYPE).Select(t => t.CCODE)
                        })
                        .FirstAsync();
                    //把选择的控制图基础数据填充到下载模板文件中
                    content = MiniExcelHelper.SaveAsByTemplate(content, data ?? new TBL_SPC_CHART());
                }
                else
                {
                    throw new Exception($"不支持{extension}文件格式");
                }

                return File(content, "application/octet-stream", template.CFILE_NAME);
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return Json(rst);
        }

        /// <summary>
        /// 根据ID获取分析控制图明细
        /// </summary>
        /// <param name="model">请求参数实体</param>
        [HttpPost]
        public async Task<FunctionResult> Analysis(AnalysisRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g, h) => a.CMANAGER_USER_ID == h.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h, i) => a.CCHART_TYPE_ID == i.CID)
                    .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h, i, j) => a.CDEVICE_ID == j.CID)
                    .Where((a, b, c, d, e, f, g, h, i, j) => a.CID == model.CID)
                    .OrderBy((a, b, c, d, e, f, g, h, i, j) => a.CCHART_CODE, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, i, j) => new TBL_SPC_CHART
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO,
                        CITEM_NAME = b.CITEM_NAME,
                        CCHECK_ITEM_CODE = c.CCODE,
                        CCHECK_ITEM_NAME = c.CNAME,
                        CFACTORY_CODE = d.CWC_NO,
                        CFACTORY_NAME = d.CWC_NAME,
                        CWORKSHOP_CODE = e.CWC_NO,
                        CWORKSHOP_NAME = e.CWC_NAME,
                        CLINE_CODE = f.CWC_NO,
                        CLINE_NAME = f.CWC_NAME,
                        CPROCESS_CODE = g.CPROCESS_NO,
                        CPROCESS_NAME = g.CPROCESS_NAME,
                        CMANAGER_USER_NAME = h.CDISPLAY_NAME,
                        CCHART_TYPE_CODE = i.CCODE,
                        CCHART_TYPE_NAME = i.CNAME,
                        CDEVICE_CODE = j.CEQUIPMENT_CODE,
                        CDEVICE_NAME = j.CEQUIPMENT_NAME,
                        CSAMPLE_DATA = SqlFunc.Subqueryable<TBL_SPC_CHART_SAMPLE>().Where(t => t.CCHART_ID == a.CID).ToList(),
                        CCHANGE_NUM_LIST = SqlFunc.Subqueryable<TBL_SPC_CHART>().Where(t => t.CSTATE == "D" && t.CCHART_CODE == a.CCHART_CODE).ToList(t => t.CCHANGE_NUM)
                    })
                    .FirstAsync();

                if (data != null)
                {
                    if ((data.CSPEC_UP_LIMIT == null || data.CSPEC_UP_LIMIT <= 0) && (data.CSPEC_LOW_LIMIT == null || data.CSPEC_LOW_LIMIT <= 0))
                    {
                        throw new Exception("上限值或下限值不能同时为空，且单边必须大于0！");
                    }
                    if (data.CSPEC_UP_LIMIT <= data.CSPEC_LOW_LIMIT)
                    {
                        throw new Exception("上限值必须大于下限值！");
                    }
                    if (data.CUCL_UP_LIMIT <= data.CUCL_LOW_LIMIT)
                    {
                        throw new Exception("上控制限必须大于下控制限！");
                    }

                    //获取当前控制图的判异规则
                    data.CRULES = await SpcHelper.GetChartRules(data.CID, DBProvider.MainDB);

                    //如果前端传了检测数据或者没传且数据库中也没保存过分析后的数据,则计算检测数据
                    if (model.CDATAS != null && model.CDATAS.Any() || !DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Any(t => t.CCHART_ID == data.CID))
                    {
                        var _SampleData = model.CDATAS != null && model.CDATAS.Any() ? model.CDATAS : data.CSAMPLE_DATA;

                        if (_SampleData != null && _SampleData.Any())
                        {
                            #region 分析检测数据并返回

                            int index = 0;
                            data.CANALYSIS_STATE = 10;
                            //标记当前控制图为分析中
                            await DBProvider.MainDB.Updateable(data).ExecuteCommandAsync();

                            //检测数据
                            var list = _SampleData
                                .OrderBy(t => t.CPRODUCTION_TIME)
                                .Select(t => new SampleDataCalcModel
                                {
                                    Id = t.CID,
                                    Batch = t.CBATCH_NO,
                                    Seq = index++,
                                    Time = t.CPRODUCTION_TIME,
                                    Value = Convert.ToDouble(t.CTEST_VALUE)
                                })
                                .ToList();

                            //分析检测数据
                            if (data.CCHART_TYPE_CODE == "XMR")
                            {
                                //单值-移动极差图
                                data.CCHART_DATA = SpcHelper.GetAnalysisChartDataXMR(list, Convert.ToDouble(data.CSPEC_UP_LIMIT), Convert.ToDouble(data.CSPEC_LOW_LIMIT), false, 0, 0, data.CRULES);
                            }
                            else if (data.CCHART_TYPE_CODE == "XR")
                            {
                                var factors = await DBProvider.MainDB
                                    .Queryable<TBL_SPC_FACTOR>()
                                    .InnerJoin<TBL_SPC_CHART_TYPE>((a, b) => a.CCHART_TYPE == b.CID)
                                    .Select((a, b) => new { a.CN, a.CFACTOR, b.CCODE })
                                    .ToListAsync();
                                var factorDict = factors.GroupBy(t => t.CCODE).ToDictionary(t1 => t1.Key, t2 => t2.ToDictionary(t3 => t3.CN ?? 0, t4 => Convert.ToDouble(t4.CFACTOR)));

                                //均值 - 极差图
                                data.CCHART_DATA = SpcHelper.GetAnalysisChartDataXR(list, Convert.ToDouble(data.CSPEC_UP_LIMIT), Convert.ToDouble(data.CSPEC_LOW_LIMIT), false, 0, 0, data.CRULES, factorDict);
                            }

                            if (data.CCHART_DATA != null)
                            {
                                //保存分析后的控制图数据
                                await SpcHelper.SaveChartData(DBProvider.MainDB, data.CID, data.CCHART_DATA);

                                var obj = JObject.FromObject(data.CCHART_DATA);
                                if (obj != null)
                                {
                                    //更新分析后的数据
                                    data.CUCL_UP_LIMIT = Convert.ToDecimal(obj.SelectToken("X.UCL") ?? 0);
                                    data.CUCL_MIDDLE = Convert.ToDecimal(obj.SelectToken("X.CL") ?? 0);
                                    data.CUCL_LOW_LIMIT = Convert.ToDecimal(obj.SelectToken("X.LCL") ?? 0);
                                    data.CLCL_UP_LIMIT = Convert.ToDecimal(obj.SelectToken("R.UCL") ?? 0);
                                    data.CLCL_MIDDLE = Convert.ToDecimal(obj.SelectToken("R.CL") ?? 0);
                                    data.CLCL_LOW_LIMIT = Convert.ToDecimal(obj.SelectToken("R.LCL") ?? 0);
                                }
                            }

                            #endregion
                        }
                        else
                        {
                            fr.Content = "没有样本数据！";
                        }
                    }
                    else
                    {
                        #region 获取已保存的分析数据

                        var _ChartDataList = await DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Where(t => t.CCHART_ID == data.CID).ToListAsync();
                        if (_ChartDataList != null && _ChartDataList.Any())
                        {
                            var chart_data = new JObject
                            {
                                { "USL", Convert.ToDouble(data.CSPEC_UP_LIMIT) },
                                { "LSL", Convert.ToDouble(data.CSPEC_LOW_LIMIT) }
                            };
                            foreach (var items in _ChartDataList.GroupBy(t => t.CCATEGORY))
                            {
                                var obj = new JObject();
                                foreach (var item in items)
                                {
                                    obj.Add(item.CKEY, JToken.Parse(item.CVALUE?.ToString() ?? ""));
                                }
                                chart_data.Add(items.Key, obj);
                            }
                            data.CCHART_DATA = chart_data;
                        }

                        #endregion
                    }
                }

                fr.Datas = data;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 根据ID获取分析控制图明细
        /// </summary>
        /// <param name="code">分析控制图编码</param>
        /// <param name="batchNo">变更次数</param>
        [HttpGet]
        public async Task<FunctionResult> GetByBatchNo(string code, int batchNo)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g, h) => a.CMANAGER_USER_ID == h.CID)
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b, c, d, e, f, g, h, i) => a.CCHART_TYPE_ID == i.CID)
                    .Where((a, b, c, d, e, f, g, h, i) => a.CSTATE == "D" && a.CCHART_CODE == code && a.CCHANGE_NUM == batchNo)
                    .OrderBy((a, b, c, d, e, f, g, h, i) => a.CCHART_CODE, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, i) => new TBL_SPC_CHART
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO,
                        CITEM_NAME = b.CITEM_NAME,
                        CCHECK_ITEM_CODE = c.CCODE,
                        CCHECK_ITEM_NAME = c.CNAME,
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
                        CSAMPLE_DATA = SqlFunc.Subqueryable<TBL_SPC_CHART_SAMPLE>().Where(t => t.CCHART_ID == a.CID).ToList(),
                        CCHANGE_NUM_LIST = SqlFunc.Subqueryable<TBL_SPC_CHART>().Where(t => t.CSTATE == "D" && t.CCHART_CODE == a.CCHART_CODE).ToList(t => t.CCHANGE_NUM)
                    })
                    .FirstAsync();

                if (data != null)
                {
                    data.CRULES = await SpcHelper.GetChartRules(data.CID, DBProvider.MainDB);
                    if (data.CSPEC_UP_LIMIT.HasValue || data.CSPEC_LOW_LIMIT.HasValue)
                    {
                        if (data.CSAMPLE_DATA != null && data.CSAMPLE_DATA.Any())
                        {
                            if (DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Any(t => t.CCHART_ID == data.CID))
                            {
                                #region 获取已保存的分析数据

                                var _ChartDataList = await DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Where(t => t.CCHART_ID == data.CID).ToListAsync();
                                if (_ChartDataList != null && _ChartDataList.Any())
                                {
                                    var chart_data = new JObject();
                                    foreach (var items in _ChartDataList.GroupBy(t => t.CCATEGORY))
                                    {
                                        var obj = new JObject();
                                        foreach (var item in items)
                                        {
                                            obj.Add(item.CKEY, JToken.Parse(item.CVALUE?.ToString() ?? ""));
                                        }
                                        chart_data.Add(items.Key, obj);
                                    }
                                    data.CCHART_DATA = chart_data;
                                }

                                #endregion
                            }
                            else
                            {
                                #region 重新分析检测数据

                                int index = 0;
                                //检测数据
                                var _SampleData = data.CSAMPLE_DATA
                                    .OrderBy(t => t.CPRODUCTION_TIME)
                                    .Select(t => new SampleDataCalcModel
                                    {
                                        Id = t.CID,
                                        Batch = t.CBATCH_NO,
                                        Seq = index++,
                                        Time = t.CPRODUCTION_TIME,
                                        Value = Convert.ToDouble(t.CTEST_VALUE)
                                    })
                                    .ToList();
                                //分析检测数据
                                if (data.CCHART_TYPE_CODE == "XMR")
                                {
                                    data.CCHART_DATA = SpcHelper.GetAnalysisChartDataXMR(_SampleData, Convert.ToDouble(data.CSPEC_UP_LIMIT), Convert.ToDouble(data.CSPEC_LOW_LIMIT), false, 0, 0, data.CRULES);
                                }
                                else if (data.CCHART_TYPE_CODE == "XR")
                                {
                                    var factors = await DBProvider.MainDB
                                        .Queryable<TBL_SPC_FACTOR>()
                                        .InnerJoin<TBL_SPC_CHART_TYPE>((a, b) => a.CCHART_TYPE == b.CID)
                                        .Select((a, b) => new { a.CN, a.CFACTOR, b.CCODE })
                                        .ToListAsync();
                                    var factorDict = factors.GroupBy(t => t.CCODE).ToDictionary(t1 => t1.Key, t2 => t2.ToDictionary(t3 => t3.CN ?? 0, t4 => Convert.ToDouble(t4.CFACTOR)));

                                    //均值 - 极差图
                                    data.CCHART_DATA = SpcHelper.GetAnalysisChartDataXR(_SampleData, Convert.ToDouble(data.CSPEC_UP_LIMIT), Convert.ToDouble(data.CSPEC_LOW_LIMIT), false, 0, 0, data.CRULES, factorDict);
                                }

                                if (data.CCHART_DATA != null)
                                {
                                    //保存分析后的数据
                                    await SpcHelper.SaveChartData(DBProvider.MainDB, data.CID, data.CCHART_DATA);

                                    var obj = JObject.FromObject(data.CCHART_DATA);
                                    if (obj != null)
                                    {
                                        //更新分析后的数据
                                        data.CUCL_UP_LIMIT = Convert.ToDecimal(obj.SelectToken("X.UCL") ?? 0);
                                        data.CUCL_MIDDLE = Convert.ToDecimal(obj.SelectToken("X.CL") ?? 0);
                                        data.CUCL_LOW_LIMIT = Convert.ToDecimal(obj.SelectToken("X.LCL") ?? 0);
                                        data.CLCL_UP_LIMIT = Convert.ToDecimal(obj.SelectToken("R.UCL") ?? 0);
                                        data.CLCL_MIDDLE = Convert.ToDecimal(obj.SelectToken("R.CL") ?? 0);
                                        data.CLCL_LOW_LIMIT = Convert.ToDecimal(obj.SelectToken("R.LCL") ?? 0);
                                    }
                                }

                                #endregion
                            }
                        }
                    }
                    else
                    {
                        fr.Content = "规格上限值或下限值不能为空，请输入后重新分析！";
                    }
                }

                fr.Datas = data;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 添加分析控制图
        /// </summary>
        /// <param name="model">分析控制图实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_SPC_CHART model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if ((model.CSPEC_UP_LIMIT == null || model.CSPEC_UP_LIMIT <= 0) && (model.CSPEC_LOW_LIMIT == null || model.CSPEC_LOW_LIMIT <= 0))
                {
                    throw new Exception("上限值或下限值不能同时为空，且单边必须大于0！");
                }
                if (model.CSPEC_UP_LIMIT <= model.CSPEC_LOW_LIMIT)
                {
                    throw new Exception("上限值必须大于下限值！");
                }
                if (model.CUCL_UP_LIMIT <= model.CUCL_LOW_LIMIT)
                {
                    throw new Exception("上控制限必须大于下控制限！");
                }

                if (string.IsNullOrWhiteSpace(model.CCHART_CODE))
                {
                    model.CSEQ = await DBProvider.MainDB.Ado.GetLongAsync("SELECT MAX(CAST(SUBSTRING(CCHART_CODE,14,4) AS INT))+1 FROM TBL_SPC_CHART WHERE CSTATE='A' AND CCHART_CODE IS NOT NULL");

                    if (model.CSEQ > 9999)
                    {
                        model.CSEQ = 1;
                    }
                    fr.Data = model.CSEQ;
                    model.CCHART_CODE = $"FQC-{DateTime.Now:yyyyMMdd}-{model.CSEQ:D4}";
                    fr.Content = model.CCHART_CODE;
                }
                //检查控制图编码是否重复
                if (await DBProvider.MainDB.Queryable<TBL_SPC_CHART>().AnyAsync(t => t.CSTATE == "A" && t.CCHART_CODE == model.CCHART_CODE))
                {
                    throw new Exception("添加失败，控制图编码不能重复！");
                }

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        if (model.CRULES != null)
                        {
                            //保存已选择的判异规则
                            var rules = model.CRULES
                                .Where(t => t.CIS_CHECKED)
                                .Select(t => new TBL_SPC_CHART_RULE
                                {
                                    CCHART_ID = model.CID,
                                    CRULE_ID = t.CID,
                                    CPARAM = t.CPARAM
                                })
                                .ToList();
                            await db.Insertable(rules).ExecuteCommandAsync();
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
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 更新分析控制图
        /// </summary>
        /// <param name="model">分析控制图实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_SPC_CHART model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if ((model.CSPEC_UP_LIMIT == null || model.CSPEC_UP_LIMIT <= 0) && (model.CSPEC_LOW_LIMIT == null || model.CSPEC_LOW_LIMIT <= 0))
                {
                    throw new Exception("上限值或下限值不能同时为空，且单边必须大于0！");
                }
                if (model.CSPEC_UP_LIMIT <= model.CSPEC_LOW_LIMIT)
                {
                    throw new Exception("上限值必须大于下限值！");
                }
                if (model.CUCL_UP_LIMIT <= model.CUCL_LOW_LIMIT)
                {
                    throw new Exception("上控制限必须大于下控制限！");
                }

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        model.CUSER_MODIFIED = CurrentUserName;
                        model.CDATETIME_MODIFIED = DateTime.Now;
                        model.CCHANGE_NUM = (model.CCHANGE_NUM ?? 0) + 1;

                        //获取当前控制图的样本数据
                        var _OLD_SAMPLE_DATA = db.Queryable<TBL_SPC_CHART_SAMPLE>().Where(t => t.CCHART_ID == model.CID).ToList();
                        //获取当前控制图的绘图数据
                        var _OLD_CHART_DATA = await DBProvider.MainDB.Queryable<TBL_SPC_CHART_DATA>().Where(t => t.CCHART_ID == model.CID).ToListAsync();

                        await db.Deleteable<TBL_SPC_CHART_RULE>().Where(t => t.CCHART_ID == model.CID).ExecuteCommandAsync();

                        if (model.CRULES != null)
                        {
                            //保存已选择的判异规则
                            var rules = model.CRULES
                                .Where(t => t.CIS_CHECKED)
                                .Select(t => new TBL_SPC_CHART_RULE
                                {
                                    CCHART_ID = model.CID,
                                    CRULE_ID = t.CID,
                                    CPARAM = t.CPARAM
                                })
                                .ToList();
                            await db.Insertable(rules).ExecuteCommandAsync();
                        }

                        await db.Updateable(model).ExecuteCommandAsync();

                        #region 生成变更履历

                        model.CSTATE = "D";
                        model.CID = YitIdHelper.NextId();
                        await db.Insertable(model).ExecuteCommandAsync();

                        if (model.CRULES != null)
                        {
                            //生成判异规则
                            var rules = model.CRULES
                                .Where(t => t.CIS_CHECKED)
                                .Select(t => new TBL_SPC_CHART_RULE
                                {
                                    CCHART_ID = model.CID,
                                    CRULE_ID = t.CID,
                                    CPARAM = t.CPARAM
                                })
                                .ToList();
                            await db.Insertable(rules).ExecuteCommandAsync();
                        }

                        //生成样本数据
                        if (_OLD_SAMPLE_DATA != null && _OLD_SAMPLE_DATA.Any())
                        {
                            _OLD_SAMPLE_DATA.ForEach(item =>
                            {
                                item.CID = YitIdHelper.NextId();
                                item.CCHART_ID = model.CID;
                                item.CUSER_CREATED = CurrentUserName;
                                item.CDATETIME_CREATED = DateTime.Now;
                                item.CUSER_MODIFIED = CurrentUserName;
                                item.CDATETIME_MODIFIED = DateTime.Now;
                            });
                            await db.Insertable(_OLD_SAMPLE_DATA).ExecuteCommandAsync();
                        }

                        //生成绘图数据
                        if (_OLD_CHART_DATA != null && _OLD_CHART_DATA.Any())
                        {
                            _OLD_CHART_DATA.ForEach(item =>
                            {
                                item.CID = YitIdHelper.NextId();
                                item.CCHART_ID = model.CID;
                                item.CUSER_CREATED = CurrentUserName;
                                item.CDATETIME_CREATED = DateTime.Now;
                                item.CUSER_MODIFIED = CurrentUserName;
                                item.CDATETIME_MODIFIED = DateTime.Now;
                            });
                            await db.Insertable(_OLD_CHART_DATA).ExecuteCommandAsync();
                        }

                        #endregion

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
        /// 保存分析控制图
        /// </summary>
        /// <param name="model">分析控制图实体</param>
        [HttpPost]
        public async Task<FunctionResult> Save(TBL_SPC_CHART model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if ((model.CSPEC_UP_LIMIT == null || model.CSPEC_UP_LIMIT <= 0) && (model.CSPEC_LOW_LIMIT == null || model.CSPEC_LOW_LIMIT <= 0))
                {
                    throw new Exception("上限值或下限值不能同时为空，且单边必须大于0！");
                }
                if (model.CSPEC_UP_LIMIT <= model.CSPEC_LOW_LIMIT)
                {
                    throw new Exception("上限值必须大于下限值！");
                }
                if (model.CUCL_UP_LIMIT <= model.CUCL_LOW_LIMIT)
                {
                    throw new Exception("上控制限必须大于下控制限！");
                }

                model.CCHANGE_NUM = (model.CCHANGE_NUM ?? 0) + 1;

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        //开启事务
                        await db.BeginTranAsync();

                        model.CUSER_MODIFIED = CurrentUserName;
                        model.CDATETIME_MODIFIED = DateTime.Now;

                        if (!model.IS_UPDATE)
                        {
                            //标记为分析完成
                            model.CANALYSIS_STATE = 20;
                        }
                        else
                        {
                            //如果关联了检测数据,则标记为分析中
                            model.CANALYSIS_STATE = model.CSAMPLE_DATA != null && model.CSAMPLE_DATA.Any() ? 10 : 0;
                        }

                        //更新控制图信息
                        await db.Updateable(model).ExecuteCommandAsync();

                        await db.Deleteable<TBL_SPC_CHART_RULE>().Where(t => t.CCHART_ID == model.CID).ExecuteCommandAsync();

                        //保存已选的判异规则
                        if (model.CRULES != null)
                        {
                            var rules = model.CRULES
                                .Where(t => t.CIS_CHECKED)
                                .Select(t => new TBL_SPC_CHART_RULE
                                {
                                    CCHART_ID = model.CID,
                                    CRULE_ID = t.CID,
                                    CPARAM = t.CPARAM
                                })
                                .ToList();
                            await db.Insertable(rules).ExecuteCommandAsync();
                        }

                        //更新分析后的检测数据
                        if (model.CSAMPLE_DATA != null && model.CSAMPLE_DATA.Any())
                        {
                            //计算组内标准差
                            var data = model.CSAMPLE_DATA
                                .Select(t => Convert.ToDouble(t.CTEST_VALUE))
                                .OrderBy(t => t)
                                .ToArray();
                            double mean = 0;
                            if (data.Length > 1)
                            {
                                mean = SpcHelper.CalculateMovingRange(data).Mean();
                            }
                            else
                            {
                                mean = data[0];
                            }
                            decimal group_std = Convert.ToDecimal(mean / SpcHelper.D2);

                            for (int i = 0; i < model.CSAMPLE_DATA.Count; i++)
                            {
                                model.CSAMPLE_DATA[i].CSEQ = i + 1;
                                model.CSAMPLE_DATA[i].CCHART_ID = model.CID;
                                model.CSAMPLE_DATA[i].CID = YitIdHelper.NextId();
                                model.CSAMPLE_DATA[i].CANALYSIS_NUM = (model.CSAMPLE_DATA[i].CANALYSIS_NUM ?? 0) + 1;
                                model.CSAMPLE_DATA[i].CUSER_MODIFIED = CurrentUserName;
                                model.CSAMPLE_DATA[i].CDATETIME_MODIFIED = DateTime.Now;
                                model.CSAMPLE_DATA[i].CMEAN_VALUE = model.CSAMPLE_DATA[i].CTEST_VALUE;
                                model.CSAMPLE_DATA[i].CGROUP_STD = group_std;
                                model.CSAMPLE_DATA[i].CRANGE = i > 0 ? Math.Abs((model.CSAMPLE_DATA[i].CTEST_VALUE) - (model.CSAMPLE_DATA[i - 1].CTEST_VALUE)) : 0;
                            }

                            await db.Deleteable<TBL_SPC_CHART_SAMPLE>().Where(t => t.CCHART_ID == model.CID).ExecuteCommandAsync();
                            await db.Insertable(model.CSAMPLE_DATA).ExecuteCommandAsync();
                        }

                        //保存控制图绘图数据
                        if (model.CCHART_DATA != null)
                        {
                            await SpcHelper.SaveChartData(db, model.CID, model.CCHART_DATA);
                        }

                        if (!model.IS_UPDATE)
                        {
                            #region 保存并结束分析

                            var monitor = await db.Queryable<TBL_SPC_MONITOR>().FirstAsync(t => t.CCHART_ID == model.CID);

                            if (monitor == null)
                            {
                                //生成控制型控制图
                                monitor = new TBL_SPC_MONITOR
                                {
                                    CCHART_ID = model.CID,
                                    CCHART_CODE = model.CCHART_CODE,
                                    CFACTORY_ID = model.CFACTORY_ID,
                                    CWORKSHOP_ID = model.CWORKSHOP_ID,
                                    CLINE_ID = model.CLINE_ID,
                                    CPROCESS_ID = model.CPROCESS_ID,
                                    CDEVICE_ID = model.CDEVICE_ID,
                                    CITEM_ID = model.CITEM_ID,
                                    CITEM_TYPE = model.CITEM_TYPE,
                                    CCHARACTER_TYPE = model.CCHARACTER_TYPE,
                                    CCHECK_ITEM_ID = model.CCHECK_ITEM_ID,
                                    CCHART_TYPE_ID = model.CCHART_TYPE_ID,
                                    CMANAGER_USER_ID = model.CMANAGER_USER_ID,
                                    CSPC_CLASSIFY = model.CSPC_CLASSIFY,
                                    CMONITOR_STATUS = 10,
                                    CVALID_START_TIME = DateTime.Now,
                                    CVALID_END_TIME = DateTime.Now.AddDays(3)
                                };
                                await db.Insertable(monitor).ExecuteCommandAsync();
                            }
                            else
                            {
                                //更新控制型控制图
                                monitor.CFACTORY_ID = model.CFACTORY_ID;
                                monitor.CWORKSHOP_ID = model.CWORKSHOP_ID;
                                monitor.CLINE_ID = model.CLINE_ID;
                                monitor.CPROCESS_ID = model.CPROCESS_ID;
                                monitor.CDEVICE_ID = model.CDEVICE_ID;
                                monitor.CITEM_ID = model.CITEM_ID;
                                monitor.CITEM_TYPE = model.CITEM_TYPE;
                                monitor.CCHARACTER_TYPE = model.CCHARACTER_TYPE;
                                monitor.CCHECK_ITEM_ID = model.CCHECK_ITEM_ID;
                                monitor.CCHART_TYPE_ID = model.CCHART_TYPE_ID;
                                monitor.CMANAGER_USER_ID = model.CMANAGER_USER_ID;
                                //更新控制型控制图运行状态为正常运行
                                monitor.CMONITOR_STATUS = 10;
                                //更新控制型控制图有效时间为3天
                                monitor.CVALID_START_TIME = DateTime.Now;
                                monitor.CVALID_END_TIME = DateTime.Now.AddDays(3);

                                await db.Updateable(monitor).ExecuteCommandAsync();
                            }

                            #endregion
                        }

                        #region 生成变更履历

                        model.CSTATE = "D";
                        model.CID = YitIdHelper.NextId();
                        await db.Insertable(model).ExecuteCommandAsync();

                        if (model.CRULES != null)
                        {
                            //生成判异规则
                            var rules = model.CRULES
                                .Where(t => t.CIS_CHECKED)
                                .Select(t => new TBL_SPC_CHART_RULE
                                {
                                    CCHART_ID = model.CID,
                                    CRULE_ID = t.CID,
                                    CPARAM = t.CPARAM
                                })
                                .ToList();
                            await db.Insertable(rules).ExecuteCommandAsync();
                        }

                        //生成样本数据
                        if (model.CSAMPLE_DATA != null && model.CSAMPLE_DATA.Any())
                        {
                            for (int i = 0; i < model.CSAMPLE_DATA.Count; i++)
                            {
                                model.CSAMPLE_DATA[i].CID = YitIdHelper.NextId();
                                model.CSAMPLE_DATA[i].CCHART_ID = model.CID;
                                model.CSAMPLE_DATA[i].CUSER_CREATED = CurrentUserName;
                                model.CSAMPLE_DATA[i].CDATETIME_CREATED = DateTime.Now;
                                model.CSAMPLE_DATA[i].CUSER_MODIFIED = CurrentUserName;
                                model.CSAMPLE_DATA[i].CDATETIME_MODIFIED = DateTime.Now;
                            }
                            await db.Insertable(model.CSAMPLE_DATA).ExecuteCommandAsync();
                        }

                        //保存控制图绘图数据
                        if (model.CCHART_DATA != null)
                        {
                            await SpcHelper.SaveChartData(db, model.CID, model.CCHART_DATA);
                        }

                        #endregion

                        //提交事务
                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        //回滚事务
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
        /// 重新分析样本数据
        /// </summary>
        /// <param name="model">样本数据</param>
        [HttpPost]
        public async Task<FunctionResult> AnalysisSampleData(SampleDataRequestModel model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if ((model.CUSL == null || model.CUSL <= 0) && (model.CLSL == null || model.CLSL <= 0))
                {
                    throw new Exception("上限值或下限值不能同时为空，且单边必须大于0！");
                }
                if (model.CUSL <= model.CLSL)
                {
                    throw new Exception("上限值必须大于下限值！");
                }
                if (model.CUCL <= model.CLCL)
                {
                    throw new Exception("上控制限必须大于下控制限！");
                }

                var chart = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .LeftJoin<TBL_SPC_CHART_TYPE>((a, b) => a.CCHART_TYPE_ID == b.CID)
                    .Select((a, b) => new TBL_SPC_CHART
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CCHART_TYPE_CODE = b.CCODE
                    })
                    .FirstAsync(a => a.CID == model.CID);
                if (chart == null)
                {
                    throw new Exception("找不到控制图信息！");
                }

                //检测数据列表
                List<SampleDataCalcModel> list = new List<SampleDataCalcModel>();

                if (model.CDATAS == null || !model.CDATAS.Any())
                {
                    //如果前端没有传递检测数据,则获取当前控制图关联的检测数据
                    list = await DBProvider.MainDB
                        .Queryable<TBL_SPC_CHART_SAMPLE>()
                        .Where(t => t.CCHART_ID == model.CID)
                        .Select(t => new SampleDataCalcModel { Id = t.CID, Batch = t.CBATCH_NO, Time = t.CPRODUCTION_TIME, Value = Convert.ToDouble(t.CTEST_VALUE) })
                        .ToListAsync();
                }
                else
                {
                    //使用前端传递的检测数据
                    list = model.CDATAS
                        .Select(t => new SampleDataCalcModel { Id = t.CID, Batch = t.CBATCH_NO, Time = t.CPRODUCTION_TIME, Value = Convert.ToDouble(t.CTEST_VALUE) })
                        .ToList();
                }

                if (list == null || !list.Any())
                {
                    throw new Exception("没有样本数据，请先选择样本数据！");
                }

                if (list.Any(t => t.Seq == null))
                {
                    //如果检测数据没有编排序号,则重新排序便于后面的计算
                    int index = 0;
                    foreach (var item in list.OrderBy(t => t.Time))
                    {
                        item.Seq = index++;
                    }
                }

                if (chart.CCHART_TYPE_CODE == "XMR")
                {
                    //单值-移动极差图
                    fr.Datas = SpcHelper.GetAnalysisChartDataXMR(list, model.CUSL ?? 0, model.CLSL ?? 0, model.CIS_CL, model.CUCL ?? 0, model.CLCL ?? 0, model.CRULE);
                }
                else if (chart.CCHART_TYPE_CODE == "XR")
                {
                    var factors = await DBProvider.MainDB
                        .Queryable<TBL_SPC_FACTOR>()
                        .InnerJoin<TBL_SPC_CHART_TYPE>((a, b) => a.CCHART_TYPE == b.CID)
                        .Select((a, b) => new { a.CN, a.CFACTOR, b.CCODE })
                        .ToListAsync();
                    var factorDict = factors.GroupBy(t => t.CCODE).ToDictionary(t1 => t1.Key, t2 => t2.ToDictionary(t3 => t3.CN ?? 0, t4 => Convert.ToDouble(t4.CFACTOR)));

                    //均值 - 极差图
                    fr.Datas = SpcHelper.GetAnalysisChartDataXR(list, model.CUSL ?? 0, model.CLSL ?? 0, model.CIS_CL, model.CUCL ?? 0, model.CLCL ?? 0, model.CRULE, factorDict);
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
        /// 获取控制图判异规则列表
        /// </summary>
        /// <param name="id">控制图ID</param>
        [HttpGet]
        public async Task<FunctionResult> GetRuleByID(long id)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                fr.Datas = await SpcHelper.GetChartRules(id, DBProvider.MainDB);
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 复制分析型控制图
        /// </summary>
        /// <param name="id">控制图ID</param>
        [HttpGet]
        public async Task<FunctionResult> Copy(long id)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_SPC_CHART>().SingleAsync(t => t.CID == id);

                if (model == null)
                {
                    throw new Exception("找不到控制图信息");
                }

                var newId = YitIdHelper.NextId();

                model.CSEQ = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .Where(t => t.CSTATE == "A" && !SqlFunc.IsNullOrEmpty(t.CCHART_CODE))
                    .MaxAsync(t => SqlFunc.ToInt32(SqlFunc.Substring(t.CCHART_CODE, 14, 4))) + 1;

                if (model.CSEQ > 9999)
                {
                    model.CSEQ = 1;
                }

                model.CCHART_CODE = $"FQC-{DateTime.Now:yyyyMMdd}-{model.CSEQ:D4}";

                //复制判异规则
                var rules = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART_RULE>()
                    .Where(t => t.CCHART_ID == model.CID)
                    .Select(t => new TBL_SPC_CHART_RULE
                    {
                        CCHART_ID = newId,
                        CRULE_ID = t.CID,
                        CPARAM = t.CPARAM
                    })
                    .ToListAsync();

                model.CID = newId;
                model.CCHANGE_NUM = 0;
                model.CCHANGE_DESC = "";
                model.CANALYSIS_STATE = 0;
                model.CUCL_UP_LIMIT = 0;
                model.CUCL_MIDDLE = 0;
                model.CUCL_LOW_LIMIT = 0;
                model.CLCL_UP_LIMIT = 0;
                model.CLCL_MIDDLE = 0;
                model.CLCL_LOW_LIMIT = 0;

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        if (rules != null)
                        {
                            await db.Insertable(rules).ExecuteCommandAsync();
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
        /// 导出控制图数据
        /// </summary>
        /// <param name="templateNo">模板编号</param>
        /// <param name="ids">控制图ID列表</param>
        /// <param name="classify">控制图类型(1:产品特性,2:过程特性)</param>
        [HttpGet]
        public async Task<ActionResult> ExportChart(string templateNo, long[] ids, int classify = 1)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var template = await DBProvider.MainDB.Queryable<TBL_SYS_IMPORT_TEMPLATE>().FirstAsync(t => t.CSTATE == "A" && t.CNO == templateNo);
                if (template == null || string.IsNullOrWhiteSpace(template.CFILE_NAME) || string.IsNullOrWhiteSpace(template.CFILE_PATH))
                {
                    throw new Exception("找不到模板信息");
                }

                #region 获取模板文件

                //尝试从表中获取模板文件
                var content = template.CFILE_BODY;
                var extension = Path.GetExtension(template.CFILE_NAME)?.ToLower();

                if (content == null || content.Length == 0)
                {
                    //尝试从MiniIO中获取模板文件
                    if (!string.IsNullOrWhiteSpace(template.CFILE_PATH))
                    {
                        var objectName = $"import/{template.CID}{extension}";
                        using (var fileStream = await MinioHelper.DownloadFile("templates", objectName))
                        {
                            if (fileStream.Length > 0)
                            {
                                content = new byte[fileStream.Length];
                                fileStream.Read(content, 0, content.Length);
                            }
                        }
                    }
                }

                if (content == null || content.Length == 0)
                {
                    throw new Exception("找不到模板文件");
                }

                #endregion

                if (extension == ".xlsx" || extension == ".csv")
                {
                    var exp = Expressionable.Create<TBL_SPC_CHART>();

                    exp.And(a => a.CSTATE == "A" && a.CSPC_CLASSIFY == classify);

                    if (ids != null && ids.Length > 0)
                    {
                        exp.And(a => SqlFunc.ContainsArray(ids, a.CID));
                    }

                    //获取选择的控制图基础数据
                    var data = await DBProvider.MainDB
                        .Queryable<TBL_SPC_CHART>()
                        .LeftJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                        .LeftJoin<TBL_SPC_ITEM>((a, b, c) => a.CCHECK_ITEM_ID == c.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CFACTORY_ID == d.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => a.CWORKSHOP_ID == e.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d, e, f) => a.CLINE_ID == f.CID)
                        .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e, f, g) => a.CPROCESS_ID == g.CID)
                        .LeftJoin<TBL_EAM_EQUIPMENT>((a, b, c, d, e, f, g, h) => a.CDEVICE_ID == h.CID)
                        .Where(exp.ToExpression())
                        .Select((a, b, c, d, e, f, g, h) => new TBL_SPC_CHART
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CITEM_CODE = b.CITEM_NO,
                            CITEM_NAME = b.CITEM_NAME,
                            CCHECK_ITEM_CODE = c.CCODE,
                            CCHECK_ITEM_NAME = c.CNAME,
                            CFACTORY_CODE = d.CWC_NO,
                            CFACTORY_NAME = d.CWC_NAME,
                            CWORKSHOP_CODE = e.CWC_NO,
                            CWORKSHOP_NAME = e.CWC_NAME,
                            CLINE_CODE = f.CWC_NO,
                            CLINE_NAME = f.CWC_NAME,
                            CPROCESS_CODE = g.CPROCESS_NO,
                            CPROCESS_NAME = g.CPROCESS_NAME,
                            CDEVICE_CODE = h.CEQUIPMENT_CODE,
                            CDEVICE_NAME = h.CEQUIPMENT_NAME,
                            CITEM_TYPE_CODE = SqlFunc.Subqueryable<TBL_BD_ITEM_TYPE>().Where(t => t.CITEM_TYPE_NAME == a.CITEM_TYPE).Select(t => t.CITEM_TYPE_NO),
                            CCHARACTER_TYPE_CODE = SqlFunc.Subqueryable<TBL_SPC_ITEM_TYPE>().Where(t => t.CNAME == a.CCHARACTER_TYPE).Select(t => t.CCODE)
                        })
                        .ToListAsync();
                    //把选择的控制图数据填充到模板文件中
                    content = MiniExcelHelper.SaveAsByTemplate(content, data);
                }
                else
                {
                    throw new Exception($"不支持{extension}文件格式");
                }

                return File(content, "application/octet-stream", template.CFILE_NAME);
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return Json(rst);
        }

        /// <summary>
        /// 获取物料列表
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        /// <param name="classify">控制图类型(1:产品特性,2:过程特性)</param>
        [HttpGet]
        public async Task<FunctionResult> GetMaterialList(string condition, int start, int length, int classify)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_BD_ITEM>()
                    .LeftJoin<TBL_BD_ITEM_TYPE>((a, b) => a.CITEM_TYPE_ID == b.CID)
                    .Where((a, b) => a.CSTATE == "A" && (a.CITEM_NO.Contains(condition) || a.CITEM_NAME.Contains(condition)))
                    .WhereIF(classify == 1, (a, b) => a.CREMARK == "成品")
                    .WhereIF(classify == 2, (a, b) => a.CREMARK == "半成品")
                    .OrderBy((a, b) => a.CITEM_NO)
                    .Select((a, b) => new
                    {
                        CITEM_ID = a.CID,
                        CITEM_CODE = a.CITEM_NO,
                        CITEM_NAME = a.CITEM_NAME,
                        CITEM_TYPE_CODE = b.CITEM_TYPE_NO,
                        CITEM_TYPE_NAME = b.CITEM_TYPE_NAME
                    })
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Datas = datas;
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
        /// 获取检测项目列表
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        /// <param name="classify">控制图类型(产品、过程)</param>
        [HttpGet]
        public async Task<FunctionResult> GetCheckItemList(string condition, int start, int length, string classify)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var list = new List<string>();
                if (!string.IsNullOrWhiteSpace(classify))
                {
                    list = classify.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                }
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_ITEM>()
                    .LeftJoin<TBL_SPC_ITEM_TYPE>((a, b) => a.CTYPE == b.CID)
                    .Where((a, b) => a.CSTATE == "A" && SqlFunc.ContainsArray(list, a.CDESC) && (a.CCODE.Contains(condition) || a.CNAME.Contains(condition)))
                    .OrderBy((a, b) => a.CID)
                    .Select((a, b) => new
                    {
                        CID = a.CID,
                        CTEST_ITEM_CODE = a.CCODE,
                        CTEST_ITEM_NAME = a.CNAME,
                        CTEST_ITEM_TYPE_CODE = b.CCODE,
                        CTEST_ITEM_TYPE_NAME = b.CNAME
                    })
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Datas = datas;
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
        /// 获取负责人列表
        /// </summary>
        /// <param name="condition">查询关键</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetUserList(string condition, int start, int length)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SYS_USER>()
                    .Where(a => a.CSTATE == "A" && (a.CUSER_NAME.Contains(condition) || a.CDISPLAY_NAME.Contains(condition)))
                    .OrderBy(a => a.CDISPLAY_NAME)
                    .Select(a => new
                    {
                        CUSER_ID = a.CID,
                        a.CUSER_NAME,
                        a.CDISPLAY_NAME,
                        a.CEMAIL,
                        a.CMOBILEPHONE
                    })
                    .ToOffsetPageAsync(start, length, totalCount);

                fr.Datas = datas;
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
        /// 导入控制图
        /// </summary>
        /// <param name="request">请求参数</param>
        [HttpPost]
        public async Task<FunctionResult> ImportChart([FromForm] ImportChartRequest request)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (request == null) throw new Exception("请求参数不能为空");
                if (request.File == null || request.File.Length == 0) throw new Exception("文件内容不允许为空");

                var template = await DBProvider.MainDB.Queryable<TBL_SYS_IMPORT_TEMPLATE>().SingleAsync(t => t.CNO == request.TemplateNo && t.CSTATE == "A");

                if (template == null) throw new Exception("找不到模板信息");

                var currentSuffix = Path.GetExtension(request.File.FileName)?.ToLower();
                var tableSuffix = Path.GetExtension(template.CFILE_NAME)?.ToLower();

                if (!currentSuffix.Equals(tableSuffix)) throw new Exception("文件格式不匹配");

                DataTable dataTable;

                if (currentSuffix == ".xlsx" || currentSuffix == ".csv")
                {
                    dataTable = MiniExcelHelper.QueryAsDataTable(request.File.OpenReadStream(), true, null, currentSuffix, template.CSTART_CELL);
                }
                else
                {
                    throw new Exception($"不支持{currentSuffix}文件格式");
                }

                if (dataTable == null || dataTable.Rows == null || dataTable.Rows.Count == 0) throw new Exception("导入的数据不能为空");

                var _CHART_RULES = await DBProvider.MainDB
                    .Queryable<TBL_SPC_RULE>()
                    .Where(t => t.CSTATE == "A")
                    .OrderBy(t => t.CSEQ).ToListAsync();
                var maxSeq = await DBProvider.MainDB.Queryable<TBL_SPC_CHART>().MaxAsync(t => t.CSEQ) + 1;
                var codeSeq = await DBProvider.MainDB
                    .Queryable<TBL_SPC_CHART>()
                    .Where(t => !SqlFunc.IsNullOrEmpty(t.CCHART_CODE))
                    .MaxAsync(t => SqlFunc.ToInt32(SqlFunc.Substring(t.CCHART_CODE, 14, 4))) + 1;
                if (codeSeq > 9999)
                {
                    codeSeq = 1;
                }

                var chart_datas = new List<TBL_SPC_CHART>();
                var classify = request.Classify == 1 ? "产品特性SPC" : "过程特性SPC";

                //获取导入数据
                foreach (DataRow dr in dataTable.Rows)
                {
                    try
                    {
                        if (dataTable.Columns.Cast<DataColumn>().All(t => dr.IsNull(t.ColumnName)))
                        {
                            break;
                        }

                        var chart = new TBL_SPC_CHART { CID = YitIdHelper.NextId(), CSPC_CLASSIFY = request.Classify, CCHART_CODE = $"FQC-{DateTime.Now:yyyyMMdd}-{codeSeq++:D4}", CSEQ = maxSeq++ };

                        if (dataTable.Columns.Contains("工厂") && !dr.IsNull("工厂"))
                        {
                            var factory_name = dr["工厂"]?.ToString() ?? "";
                            var factory = await DBProvider.MainDB
                                .Queryable<TBL_BD_WC>()
                                .InnerJoin<TBL_SYS_DICTIONARY>((a, b) => a.CWC_TYPE == b.CID)
                                .Where((a, b) => (a.CWC_NAME == factory_name || a.CWC_NO == factory_name || a.CWC_DESC == factory_name) && b.CDIC_CODE == "FACTORY")
                                .FirstAsync();
                            if (factory != null)
                            {
                                chart.CFACTORY_CODE = factory.CWC_NO;
                                chart.CFACTORY_ID = factory.CID;
                                chart.CFACTORY_NAME = factory.CWC_NAME;

                                if (dataTable.Columns.Contains("车间") && !dr.IsNull("车间"))
                                {
                                    var workshop_name = dr["车间"]?.ToString() ?? "";
                                    var workshop = await DBProvider.MainDB
                                        .Queryable<TBL_BD_WC>()
                                        .InnerJoin<TBL_SYS_DICTIONARY>((a, b) => a.CWC_TYPE == b.CID)
                                        .Where((a, b) => (a.CWC_NAME == workshop_name || a.CWC_NO == workshop_name) && a.CPARENT == factory.CID && b.CDIC_CODE == "WORKSHOP")
                                        .FirstAsync();
                                    if (workshop != null)
                                    {
                                        chart.CWORKSHOP_CODE = workshop.CWC_NO;
                                        chart.CWORKSHOP_ID = workshop.CID;
                                        chart.CWORKSHOP_NAME = workshop.CWC_NAME;

                                        if (dataTable.Columns.Contains("产线") && !dr.IsNull("产线"))
                                        {
                                            var line_name = dr["产线"]?.ToString() ?? "";
                                            var line = await DBProvider.MainDB
                                                .Queryable<TBL_BD_WC>()
                                                .InnerJoin<TBL_SYS_DICTIONARY>((a, b) => a.CWC_TYPE == b.CID)
                                                .Where((a, b) => (a.CWC_NAME == line_name || a.CWC_NO == line_name) && a.CPARENT == workshop.CID && b.CDIC_CODE == "LINE")
                                                .FirstAsync();
                                            if (line != null)
                                            {
                                                chart.CLINE_CODE = line.CWC_NO;
                                                chart.CLINE_ID = line.CID;
                                                chart.CLINE_NAME = line.CWC_NAME;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        if (dataTable.Columns.Contains("工序") && !dr.IsNull("工序"))
                        {
                            var process_name = dr["工序"]?.ToString() ?? "";
                            var process = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().FirstAsync(a => (a.CPROCESS_NAME == process_name || a.CPROCESS_NO == process_name));
                            if (process != null)
                            {
                                chart.CPROCESS_CODE = process.CPROCESS_NO;
                                chart.CPROCESS_ID = process.CID;
                                chart.CPROCESS_NAME = process.CPROCESS_NAME;
                            }
                        }
                        if (dataTable.Columns.Contains("设备") && !dr.IsNull("设备"))
                        {
                            var equipment_name = dr["设备"]?.ToString() ?? "";
                            var equipment = await DBProvider.MainDB.Queryable<TBL_EAM_EQUIPMENT>().FirstAsync(a => (a.CEQUIPMENT_NAME == equipment_name || a.CEQUIPMENT_CODE == equipment_name));
                            if (equipment != null)
                            {
                                chart.CDEVICE_CODE = equipment.CEQUIPMENT_CODE;
                                chart.CDEVICE_ID = equipment.CID;
                                chart.CDEVICE_NAME = equipment.CEQUIPMENT_NAME;
                            }
                        }
                        if (dataTable.Columns.Contains("负责人") && !dr.IsNull("负责人"))
                        {
                            var user_name = dr["负责人"]?.ToString() ?? "";
                            var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().FirstAsync(a => (a.CDISPLAY_NAME == user_name || a.CUSER_NAME == user_name));
                            if (user != null)
                            {
                                chart.CMANAGER_USER_NAME = user.CDISPLAY_NAME;
                                chart.CMANAGER_USER_ID = user.CID;
                            }
                        }
                        if (dataTable.Columns.Contains("物料类型") && !dr.IsNull("物料类型"))
                        {
                            var item_type_name = dr["物料类型"]?.ToString() ?? "";
                            var item_type = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_TYPE>().FirstAsync(a => (a.CITEM_TYPE_NAME == item_type_name || a.CITEM_TYPE_NO == item_type_name));
                            if (item_type != null)
                            {
                                chart.CITEM_TYPE_CODE = item_type.CITEM_TYPE_NO;
                                chart.CITEM_TYPE = item_type.CITEM_TYPE_NAME;

                                if (dataTable.Columns.Contains("物料") && !dr.IsNull("物料"))
                                {
                                    var item_name = dr["物料"]?.ToString() ?? "";
                                    var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().FirstAsync(a => (a.CITEM_NAME == item_name || a.CITEM_NO == item_name) && a.CITEM_TYPE_ID == item_type.CID);
                                    if (item != null)
                                    {
                                        chart.CITEM_CODE = item.CITEM_NO;
                                        chart.CITEM_ID = item.CID;
                                        chart.CITEM_NAME = item.CITEM_NAME;
                                    }
                                }
                            }
                        }
                        if (dataTable.Columns.Contains("检测项目") && !dr.IsNull("检测项目"))
                        {
                            var item_name = dr["检测项目"]?.ToString() ?? "";
                            var item = await DBProvider.MainDB.Queryable<TBL_SPC_ITEM>().FirstAsync(a => a.CDESC == classify && (a.CNAME == item_name || a.CCODE == item_name));
                            if (item != null)
                            {
                                chart.CCHECK_ITEM_CODE = item.CCODE;
                                chart.CCHECK_ITEM_ID = item.CID;
                                chart.CCHECK_ITEM_NAME = item.CNAME;

                                var item_type = await DBProvider.MainDB.Queryable<TBL_SPC_ITEM_TYPE>().FirstAsync(a => a.CID == item.CTYPE);
                                if (item_type != null)
                                {
                                    chart.CCHARACTER_TYPE_CODE = item_type.CCODE;
                                    chart.CCHARACTER_TYPE = item_type.CNAME;
                                }
                            }
                        }
                        if (dataTable.Columns.Contains("控制图类型") && !dr.IsNull("控制图类型"))
                        {
                            var chart_type_name = dr["控制图类型"]?.ToString() ?? "";
                            var chart_type = await DBProvider.MainDB.Queryable<TBL_SPC_CHART_TYPE>().FirstAsync(a => (a.CNAME == chart_type_name || a.CCODE == chart_type_name));
                            if (chart_type != null)
                            {
                                chart.CCHART_TYPE_CODE = chart_type.CCODE;
                                chart.CCHART_TYPE_ID = chart_type.CID;
                                chart.CCHART_TYPE_NAME = chart_type.CNAME;
                            }
                        }
                        if (dataTable.Columns.Contains("子组大小") && !dr.IsNull("子组大小"))
                        {
                            chart.CGROUP_SIZE = Convert.ToInt32(dr["子组大小"]);
                        }
                        else if (chart.CCHART_TYPE_CODE == "XMR")
                        {
                            chart.CGROUP_SIZE = 1;
                        }
                        if (dataTable.Columns.Contains("规格上限") && !dr.IsNull("规格上限"))
                        {
                            chart.CSPEC_UP_LIMIT = Convert.ToDecimal(dr["规格上限"]);
                        }
                        if (dataTable.Columns.Contains("规格下限") && !dr.IsNull("规格下限"))
                        {
                            chart.CSPEC_LOW_LIMIT = Convert.ToDecimal(dr["规格下限"]);
                        }
                        if (dataTable.Columns.Contains("Mean偏移目标线") && !dr.IsNull("Mean偏移目标线"))
                        {
                            chart.CMEAN = Convert.ToDecimal(dr["Mean偏移目标线"]);
                        }
                        if (dataTable.Columns.Contains("Cpk偏移目标线") && !dr.IsNull("Cpk偏移目标线"))
                        {
                            chart.CCPK = Convert.ToDecimal(dr["Cpk偏移目标线"]);
                        }
                        if (dataTable.Columns.Contains("COV偏移目标线") && !dr.IsNull("COV偏移目标线"))
                        {
                            chart.CCOV = Convert.ToDecimal(dr["COV偏移目标线"]);
                        }
                        if (dataTable.Columns.Contains("上控制限") && !dr.IsNull("上控制限"))
                        {
                            chart.CUCL_UP_LIMIT = Convert.ToDecimal(dr["上控制限"]);
                        }
                        if (dataTable.Columns.Contains("下控制限") && !dr.IsNull("下控制限"))
                        {
                            chart.CUCL_LOW_LIMIT = Convert.ToDecimal(dr["下控制限"]);
                        }
                        if (dataTable.Columns.Contains("判异准则") && !dr.IsNull("判异准则"))
                        {
                            var chart_rule = dr["判异准则"]?.ToString() ?? "";
                            var seqs = chart_rule.Split(',').Select(t => Convert.ToInt32(t)).ToList();
                            chart.CRULES = _CHART_RULES.Where(t => seqs.Contains(t.CSEQ ?? 0)).ToList();
                        }
                        else
                        {
                            chart.CRULES = _CHART_RULES;
                        }

                        if ((chart.CSPEC_UP_LIMIT == null || chart.CSPEC_UP_LIMIT <= 0) && (chart.CSPEC_LOW_LIMIT == null || chart.CSPEC_LOW_LIMIT <= 0))
                        {
                            throw new Exception("规格上限值或规格下限值不能同时为空，且单边必须大于0！");
                        }
                        if (chart.CSPEC_UP_LIMIT <= chart.CSPEC_LOW_LIMIT)
                        {
                            throw new Exception("规格上限值必须大于规格下限值！");
                        }
                        if (chart.CUCL_UP_LIMIT <= chart.CUCL_LOW_LIMIT)
                        {
                            throw new Exception("上控制限必须大于下控制限！");
                        }

                        chart_datas.Add(chart);
                    }
                    catch (Exception ex)
                    {
                        if (template.CERROR_PROCESS == "SKIP" || template.CERROR_PROCESS == "IGNORE")
                        {
                            continue;//跳过
                        }
                        else
                        {
                            throw ex;//终止
                        }
                    }
                }

                if (chart_datas.Any())
                {
                    var chart_rules = chart_datas
                        .Where(t => t.CRULES != null && t.CRULES.Any())
                        .SelectMany(t1 => t1.CRULES.Select(t2 => new TBL_SPC_CHART_RULE
                        {
                            CCHART_ID = t1.CID,
                            CRULE_ID = t2.CID,
                            CPARAM = t2.CPARAM
                        }))
                        .ToList();
                    using (var db = DBProvider.MainDB)
                    {
                        try
                        {
                            await db.BeginTranAsync();

                            await db.Fastest<TBL_SPC_CHART>().PageSize(500).BulkCopyAsync(chart_datas);
                            await db.Fastest<TBL_SPC_CHART_RULE>().PageSize(500).BulkCopyAsync(chart_rules);

                            await db.CommitTranAsync();
                        }
                        catch (Exception ex)
                        {
                            await db.RollbackTranAsync();
                            throw ex;
                        }
                    }
                    fr.Content = "导入成功";
                }
                else
                {
                    fr.Content = "没有导入任何数据";
                }

                fr.Datas = chart_datas;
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