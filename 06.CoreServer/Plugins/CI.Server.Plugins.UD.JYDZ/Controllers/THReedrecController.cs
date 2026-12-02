using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;
using System.Collections.Generic;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/EAP/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EAP")]
    public class THReedrecController : BaseRepository<TBL_BD_THREEDREPORT>
    {
        private readonly ISqlSugarClient db;
        public THReedrecController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            db = DBProvider.MainDB;
        }


        /// <summary>
        /// 三次元数据导入
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveThreed_Data(TBL_BD_THREEDREPORT_List data)
        {
            FunctionResult functionResult = new FunctionResult();

            if (data.FourList.Count <= 0 && data.SixList.Count <= 0 && data.EightList.Count <= 0 && data.TenList.Count <= 0 && data.EwelveList.Count <= 0)
            {
                functionResult.Success = false;
                functionResult.Content = "上传失败,当前无数据";
            }

            try
            {
                List<TBL_BD_THREEDREPORT> FourList = new List<TBL_BD_THREEDREPORT>();//四层板
                List<TBL_BD_THREEDREPORT> SixList = new List<TBL_BD_THREEDREPORT>();//六层板
                List<TBL_BD_THREEDREPORT> EightList = new List<TBL_BD_THREEDREPORT>();//八层板
                List<TBL_BD_THREEDREPORT> TenList = new List<TBL_BD_THREEDREPORT>();//十层板
                List<TBL_BD_THREEDREPORT> EwelveList = new List<TBL_BD_THREEDREPORT>();//十二层板

                if (data.FourList.Count > 0)
                {
                    //四层板集合
                    foreach (var item in data.FourList)
                    {
                        TBL_BD_THREEDREPORT itemData = new TBL_BD_THREEDREPORT()
                        {
                            CID = YitIdHelper.NextId(),
                            CDATETIME_CREATED = DateTime.Now,
                            CUSER_CREATED = CurrentUserName,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CUSER_MODIFIED = CurrentUserName,
                            THREED_DATETIME = item.THREED_DATETIME,
                            CSHIFT_NO = item.CSHIFT_NO,
                            CJOB_NAME = item.CJOB_NAME,
                            CLAYER = item.CLAYER,
                            RTD_SIDE = item.RTD_SIDE,
                            RTD_DISTANCE = item.RTD_DISTANCE,
                            ATD_LONG = item.ATD_LONG,
                            ATD_SHORT = item.ATD_SHORT,
                            CDEVIATION_LONG = item.CDEVIATION_LONG,
                            CDEVIATION_SHORT = item.CDEVIATION_SHORT,
                            CTOLERANCE = item.CTOLERANCE,
                            LAYER_LONG = item.LAYER_LONG,
                            LAYER_SHORT = item.LAYER_SHORT,
                            CORE_LONG = item.CORE_LONG,
                            CORE_SHORT = item.CORE_SHORT,
                            DIAGONAL_MAX = item.DIAGONAL_MAX,
                            DIAGONAL_MIN = item.DIAGONAL_MIN,
                            CDEVIATION_VALUE = item.CDEVIATION_VALUE,
                            LAYER_LEFT = item.LAYER_LEFT,
                            LAYER_RIGHT = item.LAYER_RIGHT,
                            CORE_LEFT = item.CORE_LEFT,
                            CORE_RIGHT = item.CORE_RIGHT,
                            CINITIAL_NG = item.CINITIAL_NG,
                            LAYER_TYPE=item.LAYER_TYPE
                        };
                        FourList.Add(itemData);
                    }
                }


                if (data.SixList.Count > 0)
                {
                    //六层板集合
                    foreach (var item in data.SixList)
                    {
                        TBL_BD_THREEDREPORT itemData = new TBL_BD_THREEDREPORT()
                        {
                            CID = YitIdHelper.NextId(),
                            CDATETIME_CREATED = DateTime.Now,
                            CUSER_CREATED = CurrentUserName,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CUSER_MODIFIED = CurrentUserName,
                            THREED_DATETIME = item.THREED_DATETIME,
                            CSHIFT_NO = item.CSHIFT_NO,
                            CJOB_NAME = item.CJOB_NAME,
                            CLAYER = item.CLAYER,
                            RTD_SIDE = item.RTD_SIDE,
                            RTD_DISTANCE = item.RTD_DISTANCE,
                            ATD_LONG = item.ATD_LONG,
                            ATD_SHORT = item.ATD_SHORT,
                            CDEVIATION_LONG = item.CDEVIATION_LONG,
                            CDEVIATION_SHORT = item.CDEVIATION_SHORT,
                            CTOLERANCE = item.CTOLERANCE,
                            LAYER_LONG = item.LAYER_LONG,
                            LAYER_SHORT = item.LAYER_SHORT,
                            CORE_LONG = item.CORE_LONG,
                            CORE_SHORT = item.CORE_SHORT,
                            DIAGONAL_MAX = item.DIAGONAL_MAX,
                            DIAGONAL_MIN = item.DIAGONAL_MIN,
                            CDEVIATION_VALUE = item.CDEVIATION_VALUE,
                            LAYER_LEFT = item.LAYER_LEFT,
                            LAYER_RIGHT = item.LAYER_RIGHT,
                            CORE_LEFT = item.CORE_LEFT,
                            CORE_RIGHT = item.CORE_RIGHT,
                            CINITIAL_NG = item.CINITIAL_NG,
                            LAYER_TYPE = item.LAYER_TYPE
                        };
                        SixList.Add(itemData);
                    }
                }


                if (data.EightList.Count > 0)
                {
                    //八层板集合
                    foreach (var item in data.EightList)
                    {
                        TBL_BD_THREEDREPORT itemData = new TBL_BD_THREEDREPORT()
                        {
                            CID = YitIdHelper.NextId(),
                            CDATETIME_CREATED = DateTime.Now,
                            CUSER_CREATED = CurrentUserName,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CUSER_MODIFIED = CurrentUserName,
                            THREED_DATETIME = item.THREED_DATETIME,
                            CSHIFT_NO = item.CSHIFT_NO,
                            CJOB_NAME = item.CJOB_NAME,
                            CLAYER = item.CLAYER,
                            RTD_SIDE = item.RTD_SIDE,
                            RTD_DISTANCE = item.RTD_DISTANCE,
                            ATD_LONG = item.ATD_LONG,
                            ATD_SHORT = item.ATD_SHORT,
                            CDEVIATION_LONG = item.CDEVIATION_LONG,
                            CDEVIATION_SHORT = item.CDEVIATION_SHORT,
                            CTOLERANCE = item.CTOLERANCE,
                            LAYER_LONG = item.LAYER_LONG,
                            LAYER_SHORT = item.LAYER_SHORT,
                            CORE_LONG = item.CORE_LONG,
                            CORE_SHORT = item.CORE_SHORT,
                            DIAGONAL_MAX = item.DIAGONAL_MAX,
                            DIAGONAL_MIN = item.DIAGONAL_MIN,
                            CDEVIATION_VALUE = item.CDEVIATION_VALUE,
                            LAYER_LEFT = item.LAYER_LEFT,
                            LAYER_RIGHT = item.LAYER_RIGHT,
                            CORE_LEFT = item.CORE_LEFT,
                            CORE_RIGHT = item.CORE_RIGHT,
                            CINITIAL_NG = item.CINITIAL_NG,
                            LAYER_TYPE = item.LAYER_TYPE
                        };
                        EightList.Add(itemData);
                    }
                }


                if (data.TenList.Count > 0)
                {

                    //十层板集合
                    foreach (var item in data.TenList)
                    {
                        TBL_BD_THREEDREPORT itemData = new TBL_BD_THREEDREPORT()
                        {
                            CID = YitIdHelper.NextId(),
                            CDATETIME_CREATED = DateTime.Now,
                            CUSER_CREATED = CurrentUserName,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CUSER_MODIFIED = CurrentUserName,
                            THREED_DATETIME = item.THREED_DATETIME,
                            CSHIFT_NO = item.CSHIFT_NO,
                            CJOB_NAME = item.CJOB_NAME,
                            CLAYER = item.CLAYER,
                            RTD_SIDE = item.RTD_SIDE,
                            RTD_DISTANCE = item.RTD_DISTANCE,
                            ATD_LONG = item.ATD_LONG,
                            ATD_SHORT = item.ATD_SHORT,
                            CDEVIATION_LONG = item.CDEVIATION_LONG,
                            CDEVIATION_SHORT = item.CDEVIATION_SHORT,
                            CTOLERANCE = item.CTOLERANCE,
                            LAYER_LONG = item.LAYER_LONG,
                            LAYER_SHORT = item.LAYER_SHORT,
                            CORE_LONG = item.CORE_LONG,
                            CORE_SHORT = item.CORE_SHORT,
                            DIAGONAL_MAX = item.DIAGONAL_MAX,
                            DIAGONAL_MIN = item.DIAGONAL_MIN,
                            CDEVIATION_VALUE = item.CDEVIATION_VALUE,
                            LAYER_LEFT = item.LAYER_LEFT,
                            LAYER_RIGHT = item.LAYER_RIGHT,
                            CORE_LEFT = item.CORE_LEFT,
                            CORE_RIGHT = item.CORE_RIGHT,
                            CINITIAL_NG = item.CINITIAL_NG,
                            LAYER_TYPE = item.LAYER_TYPE
                        };
                        TenList.Add(itemData);
                    }
                }


                if (data.EwelveList.Count > 0)
                {

                    //十二层板集合
                    foreach (var item in data.EwelveList)
                    {
                        TBL_BD_THREEDREPORT itemData = new TBL_BD_THREEDREPORT()
                        {
                            CID = YitIdHelper.NextId(),
                            CDATETIME_CREATED = DateTime.Now,
                            CUSER_CREATED = CurrentUserName,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CUSER_MODIFIED = CurrentUserName,
                            THREED_DATETIME = item.THREED_DATETIME,
                            CSHIFT_NO = item.CSHIFT_NO,
                            CJOB_NAME = item.CJOB_NAME,
                            CLAYER = item.CLAYER,
                            RTD_SIDE = item.RTD_SIDE,
                            RTD_DISTANCE = item.RTD_DISTANCE,
                            ATD_LONG = item.ATD_LONG,
                            ATD_SHORT = item.ATD_SHORT,
                            CDEVIATION_LONG = item.CDEVIATION_LONG,
                            CDEVIATION_SHORT = item.CDEVIATION_SHORT,
                            CTOLERANCE = item.CTOLERANCE,
                            LAYER_LONG = item.LAYER_LONG,
                            LAYER_SHORT = item.LAYER_SHORT,
                            CORE_LONG = item.CORE_LONG,
                            CORE_SHORT = item.CORE_SHORT,
                            DIAGONAL_MAX = item.DIAGONAL_MAX,
                            DIAGONAL_MIN = item.DIAGONAL_MIN,
                            CDEVIATION_VALUE = item.CDEVIATION_VALUE,
                            LAYER_LEFT = item.LAYER_LEFT,
                            LAYER_RIGHT = item.LAYER_RIGHT,
                            CORE_LEFT = item.CORE_LEFT,
                            CORE_RIGHT = item.CORE_RIGHT,
                            CINITIAL_NG = item.CINITIAL_NG,
                            LAYER_TYPE = item.LAYER_TYPE
                        };
                        EwelveList.Add(itemData);
                    }
                }

                var datas4 = await db.Insertable<TBL_BD_THREEDREPORT>(FourList).ExecuteCommandAsync();//插入四层板
                var datas6 = await db.Insertable<TBL_BD_THREEDREPORT>(SixList).ExecuteCommandAsync();//插入六层板
                var datas8 = await db.Insertable<TBL_BD_THREEDREPORT>(EightList).ExecuteCommandAsync();//插入八层板
                var datas10 = await db.Insertable<TBL_BD_THREEDREPORT>(TenList).ExecuteCommandAsync();//插入十层板
                var datas12 = await db.Insertable<TBL_BD_THREEDREPORT>(EwelveList).ExecuteCommandAsync();//插入十二层板

                functionResult.Success = true;
                functionResult.Content = "数据上传成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }


        /// <summary>
        /// 三次元主表查询
        /// </summary>
        /// <param name="CSHIFT_NO"></param>
        /// <param name="LAYER_TYPE"></param>
        /// <param name="THREED_DATETIME"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllTHREED_REPORT(string CSHIFT_NO, string LAYER_TYPE, string THREED_DATETIME, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_THREEDREPORT>()
                      .WhereIF(!string.IsNullOrEmpty(CSHIFT_NO), a => a.CSHIFT_NO == CSHIFT_NO)
                      .WhereIF(!string.IsNullOrEmpty(LAYER_TYPE), a => a.LAYER_TYPE == LAYER_TYPE)
                      .WhereIF(!string.IsNullOrEmpty(THREED_DATETIME), a => a.THREED_DATETIME == THREED_DATETIME)
                      .Where((a) => (SqlFunc.IsNull(a.CSHIFT_NO, "") + SqlFunc.IsNull(a.LAYER_TYPE, "")).Contains(condition))
                      .Distinct()
                      //.OrderBy((a) => a.CID, OrderByType.Asc)
                      .Select((a) => new
                       {
                           a.CSHIFT_NO,
                           CWC_NAME = "三次元1#",
                           a.LAYER_TYPE,
                           a.THREED_DATETIME,
                           CUSER_NAME = CurrentUserName,
                       }).ToPageListAsync(pageIndex, pageSize, totalCount);



                rst.TotalRows = totalCount;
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
        /// 三次元明细表查询
        /// </summary>
        /// <param name="CSHIFT_NO"></param>
        /// <param name="LAYER_TYPE"></param>
        /// <param name="THREED_DATETIME"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllTHREED_REPORT_Dtl(string CSHIFT_NO, string LAYER_TYPE, string THREED_DATETIME)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync
                    ($@" SELECT THREED_DATETIME,CJOB_NAME,CLAYER,RTD_SIDE,RTD_DISTANCE,ATD_LONG,ATD_SHORT,
                        CDEVIATION_LONG,CDEVIATION_SHORT ,CTOLERANCE,LAYER_LONG,LAYER_SHORT,
                        DIAGONAL_MAX,DIAGONAL_MIN,CORE_LONG,CORE_SHORT,CDEVIATION_VALUE,LAYER_LEFT,
                        LAYER_RIGHT,CORE_LEFT,CORE_RIGHT,CINITIAL_NG  FROM dbo.TBL_BD_THREEDREPORT
                      WHERE CSHIFT_NO='{CSHIFT_NO}' AND LAYER_TYPE='{LAYER_TYPE}' AND THREED_DATETIME='{THREED_DATETIME}'");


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


        public class TBL_BD_THREEDREPORT_List
        {

            public List<TBL_BD_THREEDREPORT> FourList { get; set; }
            public List<TBL_BD_THREEDREPORT> SixList { get; set; }
            public List<TBL_BD_THREEDREPORT> EightList { get; set; }

            public List<TBL_BD_THREEDREPORT> TenList { get; set; }
            public List<TBL_BD_THREEDREPORT> EwelveList { get; set; }


        }

        /// <summary>
        /// 三次元统计数据报表导入
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic SaveCountData(List<TBL_BD_THREEDCOUNTReport> list)
        {
            FunctionResult functionResult = new FunctionResult();
            using (var NDB = DBProvider.MainDB)
            {
                try
                {
                    NDB.BeginTran();
                    if (list.Count <= 0)
                    {
                        NDB.RollbackTran();
                        functionResult.Content = "保存失败！未上传任何数据。";
                        functionResult.Success = false;
                        return functionResult;
                    }

                    DateTime time = list[0].THREED_DATETIME;

                    var entityList = list.Where(x => Convert.ToDateTime(x.THREED_DATETIME.ToString("yyyy-MM-dd")) > Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"))).ToList();
                    if (entityList.Count > 0)
                    {
                        NDB.RollbackTran();
                        functionResult.Content = "保存失败！不能提交超过当前日期的任何数据。";
                        functionResult.Success = false;
                        return functionResult;
                    }

                    var result = NDB.Deleteable<TBL_BD_THREEDCOUNTReport>()
                            .Where(x => x.THREED_DATETIME.ToString("yyyy-MM") == time.ToString("yyyy-MM"))
                            .ExecuteCommand();

                    List<TBL_BD_THREEDCOUNTReport> datas = new List<TBL_BD_THREEDCOUNTReport>();

                    foreach (var item in list)
                    {
                        TBL_BD_THREEDCOUNTReport model = new TBL_BD_THREEDCOUNTReport();

                        model = item;
                        model.CID = YitIdHelper.NextId();
                        model.CUSER_CREATED = CurrentUserName;

                        datas.Add(model);
                    }

                    int fly = DBProvider.MainDB.Insertable<TBL_BD_THREEDCOUNTReport>(datas).ExecuteCommand();
                    if (fly < 1)
                    {
                        functionResult.Content = "保存失败！";
                        functionResult.Success = false;
                        return functionResult;
                    }

                    functionResult.Success = true;
                    functionResult.Content = "保存成功";
                    NDB.CommitTran();

                }
                catch (Exception ex)
                {
                    NDB.RollbackTran();
                    functionResult.Success = false;
                    functionResult.Content = ex.Message;
                }

            }

            return functionResult;
        }

        /// <summary>
        /// 三次元统计数据报表查询
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="cprocess_name">工序</param>
        /// <param name="count_ng_rate">总数不合格率(白班)</param>
        /// <param name="count_night_ng_rate">总数不合格率(晚班)</param>
        /// <param name="startTime">检板日期开始时间</param>
        /// <param name="endTime">检板日期结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllCountDatas(string condition, string cprocess_name, string count_ng_rate, string count_night_ng_rate, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_THREEDCOUNTReport>()
                    .Where(x => (SqlFunc.IsNull(x.CPROCESS_NAME, "") + SqlFunc.IsNull(x.COUNT_NG_RATE, "") + SqlFunc.IsNull(x.COUNT_NIGHT_NG_RATE, "")).Contains(condition))
                    .WhereIF(!string.IsNullOrWhiteSpace(cprocess_name), x => (SqlFunc.IsNull(x.CPROCESS_NAME, "")).Contains(cprocess_name))
                    .WhereIF(!string.IsNullOrWhiteSpace(count_ng_rate), x => x.COUNT_NG_RATE == count_ng_rate)
                    .WhereIF(!string.IsNullOrWhiteSpace(count_night_ng_rate), x => x.COUNT_NIGHT_NG_RATE == count_night_ng_rate)
                    .WhereIF(startTime != null, x => x.THREED_DATETIME >= startTime)
                    .WhereIF(endTime != null, x => x.THREED_DATETIME <= endTime)
                    .OrderBy(x => x.THREED_DATETIME)
                    .OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc)
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                rst.TotalRows = totalCount;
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
        /// 验孔机记录报表导入
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic SaveTHMData(List<TBL_BD_THMReport> list)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    functionResult.Content = "保存失败！未上传任何数据。";
                    functionResult.Success = false;
                    return functionResult;
                }

                List<TBL_BD_THMReport> datas = new List<TBL_BD_THMReport>();

                foreach (var item in list)
                {
                    TBL_BD_THMReport model = new TBL_BD_THMReport();

                    model = item;
                    model.CID = YitIdHelper.NextId();
                    model.CUSER_CREATED = CurrentUserName;

                    datas.Add(model);
                }

                int fly = DBProvider.MainDB.Insertable<TBL_BD_THMReport>(datas).ExecuteCommand();
                if (fly < 1)
                {
                    functionResult.Content = "保存失败！";
                    functionResult.Success = false;
                    return functionResult;
                }

                functionResult.Success = true;
                functionResult.Content = "保存成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 验孔机记录报表查询
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="cequipment_model_name">型号</param>
        /// <param name="cmo_lot">lot卡号</param>
        /// <param name="cshift_no">班次</param>
        /// <param name="startTime">报表日期开始时间</param>
        /// <param name="endTime">报表日期结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllTHMDatas(string condition, string cequipment_model_name, string cmo_lot, string cshift_no, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_THMReport>()
                    .Where(x => (SqlFunc.IsNull(x.CEQUIPMENT_MODEL_NAME, "") + SqlFunc.IsNull(x.CMO_LOT, "") + SqlFunc.IsNull(x.CSHIFT_NO, "")).Contains(condition))
                    .WhereIF(!string.IsNullOrWhiteSpace(cequipment_model_name), x => x.CEQUIPMENT_MODEL_NAME == cequipment_model_name)
                    .WhereIF(!string.IsNullOrWhiteSpace(cmo_lot), x => x.CMO_LOT == cmo_lot)
                    .WhereIF(!string.IsNullOrWhiteSpace(cshift_no), x => x.CSHIFT_NO == cshift_no)
                    .WhereIF(startTime != null, x => x.THM_DATETIME >= startTime)
                    .WhereIF(endTime != null, x => x.THM_DATETIME <= endTime)
                    .OrderBy(x => x.THM_DATETIME)
                    .OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc)
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                rst.TotalRows = totalCount;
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
        /// 验孔机记录报表主查询
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="cequipment_model_name">产品型号</param>
        /// <param name="cmo_lot">lot号</param>
        /// <param name="cshift_no">班次编号</param>
        /// <param name="startTime">报表日期开始时间</param>
        /// <param name="endTime">报表日期结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllTHMData(string condition, string cequipment_model_name, string cmo_lot, string cshift_no, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;


                var datas = await DBProvider.MainDB.Queryable<TBL_BD_THMReport>()
                    .Where(x => (SqlFunc.IsNull(x.CEQUIPMENT_MODEL_NAME, "") + SqlFunc.IsNull(x.CMO_LOT, "") + SqlFunc.IsNull(x.CSHIFT_NO, "")).Contains(condition))
                    .WhereIF(!string.IsNullOrWhiteSpace(cequipment_model_name), x => x.CEQUIPMENT_MODEL_NAME == cequipment_model_name)
                    .WhereIF(!string.IsNullOrWhiteSpace(cmo_lot), x => x.CMO_LOT == cmo_lot)
                    .WhereIF(!string.IsNullOrWhiteSpace(cshift_no), x => x.CSHIFT_NO == cshift_no)
                    .WhereIF(startTime != null, x => x.THM_DATETIME >= startTime)
                    .WhereIF(endTime != null, x => x.THM_DATETIME <= endTime)
                    .GroupBy(x=>x.CEQUIPMENT_MODEL_NAME)
                    .GroupBy(x => x.THM_DATETIME.ToString("yyyy-MM-dd"))
                    .GroupBy(x => x.CSHIFT_NO)
                    .Select(x => new {
                        x.CEQUIPMENT_MODEL_NAME,
                        x.CSHIFT_NO,  //班次编号
                        FQC_TIME = x.THM_DATETIME.ToString("yyyy-MM-dd"),
                        QTY_NUM = SqlFunc.AggregateSum(x.QTY_NUM), //不良汇总
                        QTY_RATE = SqlFunc.AggregateAvg(x.QTY_RATE), //平均不良率
                        
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);


                rst.TotalRows = totalCount;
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
}
