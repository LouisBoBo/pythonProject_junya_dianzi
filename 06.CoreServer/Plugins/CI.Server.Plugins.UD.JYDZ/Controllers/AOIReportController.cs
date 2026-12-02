using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{

    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class AOIReportController : BaseRepository<TBL_BD_AOIReport>
    {
        public AOIReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// AOI检板生产日报表查询
        /// </summary>
        /// <param name="condition">关键字</param>
        /// <param name="cproduct_model">产品型号</param>
        /// <param name="user_no">用户提交编号</param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="cmo_lot">lot号</param>
        /// <param name="cdevice_no">设备编号</param>
        /// <param name="cshift_no">班别</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatas(string condition, string cshift_no, string cmo_lot, string cproduct_model, string cdevice_no, int? user_no, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var data = await DBProvider.MainDB.Queryable<TBL_BD_AOIReport>()
                     .Where(x => (SqlFunc.IsNull(x.CPRODUCT_MODEL, "") 
                     + SqlFunc.IsNull(x.CMO_LOT, "") 
                     + SqlFunc.IsNull(x.CDEVICE_NAME, "") 
                     + SqlFunc.IsNull(x.CCLASS, "") 
                     + SqlFunc.IsNull(x.CDEVICE_NO, "")
                     /*+ SqlFunc.IsNull(x.CUSER_NO, 1)*/).Contains(condition))
                     .WhereIF(!string.IsNullOrWhiteSpace(cproduct_model), x => x.CPRODUCT_MODEL == cproduct_model)
                     .WhereIF(!string.IsNullOrWhiteSpace(cshift_no),x=>x.CCLASS==cshift_no)
                     .WhereIF(!string.IsNullOrWhiteSpace(cmo_lot), x => x.CMO_LOT == cmo_lot)
                     .WhereIF(!string.IsNullOrWhiteSpace(cdevice_no), x => x.CDEVICE_NO == cdevice_no)
                     .WhereIF(startTime != null, x => x.AOI_TIME >= startTime)
                     .WhereIF(endTime != null, x => x.AOI_TIME <= endTime)
                     .GroupBy(x => new { x.AOI_TIME.Date, x.CUSER_NO, x.CCLASS, x.CDEVICE_NO, x.CDEVICE_NAME })
                     .OrderBy(x => x.AOI_TIME.Date, OrderByType.Desc)
                     .Select(x => new DailySummaryDto
                     {
                         CUSER_NO = x.CUSER_NO,
                         AOI_TIME = x.AOI_TIME.Date,
                         CCLASS = x.CCLASS,
                         CDEVICE_NAME = x.CDEVICE_NAME,
                         CDEVICE_NO = x.CDEVICE_NO,
                         CREPAIR_QTY = SqlFunc.AggregateSum(x.CREPAIR_QTY),
                         CQUALIFIED_QTY = SqlFunc.AggregateSum(x.CQUALIFIED_QTY),
                         BAD_COUNT = SqlFunc.AggregateSum(x.CTOTAL_DEFECT_QTY),
                         CCPANEL_QUANTITY=SqlFunc.AggregateSum(x.CCPANEL_QUANTITY),
                         //OTHER_CAREA = SqlFunc.AggregateSum(x.COTHER_CAREA), //面积汇总
                         CSAMPLE = SqlFunc.AggregateMax(x.CSAMPLE), //样品
                     })
                     .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Datas = data;
                rst.TotalRows = totalCount;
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
        /// 获取同一天，同一批次，同一设备的详情
        /// </summary>
        /// <param name="condition">关键字</param>
        /// <param name="cmo_lot">LOT号</param>
        /// <param name="cproduct_model">产品型号</param>
        /// <param name="cdevice_no">设备编号</param>
        /// <param name="user_no"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="cshift_no">班别</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Getdetails(string condition, string  cshift_no, string cmo_lot, string cproduct_model, string cdevice_no, int? user_no, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var data = await DBProvider.MainDB.Queryable<TBL_BD_AOIReport>()
                     .Where(x => (SqlFunc.IsNull(x.CPRODUCT_MODEL, "") + SqlFunc.IsNull(x.CMO_LOT, "") + SqlFunc.IsNull(x.CDEVICE_NAME, "") + SqlFunc.IsNull(x.CCLASS, "") + SqlFunc.IsNull(x.CDEVICE_NO, "")).Contains(condition))
                     .WhereIF(!string.IsNullOrWhiteSpace(cproduct_model), x => x.CPRODUCT_MODEL == cproduct_model)
                     .WhereIF(!string.IsNullOrWhiteSpace(cshift_no),x=>x.CCLASS == cshift_no)
                     .WhereIF(user_no != null, x => x.CUSER_NO == user_no)
                     .WhereIF(!string.IsNullOrWhiteSpace(cmo_lot), x => x.CMO_LOT == cmo_lot)
                     .WhereIF(!string.IsNullOrWhiteSpace(cdevice_no), x => x.CDEVICE_NO == cdevice_no)
                     .WhereIF(startTime != null, x => x.AOI_TIME >= startTime)
                     .WhereIF(endTime != null, x => x.AOI_TIME <= endTime)
                     .OrderBy(x => x.AOI_TIME)
                     .OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc)
                     .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Datas = data;
                rst.TotalRows = totalCount;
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
        /// 上传AOI检板生产日报表数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<dynamic> AddAOIReportItem(List<TBL_BD_AOIReport> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count <= 0)
                {
                    rst.Success = false;
                    rst.Content = "保存失败！未上传任何数据";
                    return rst;
                }

                var groupbyList = list
                     .GroupBy(x => new { x.CCLASS, x.CDEVICE_NAME, x.CDEVICE_NO, x.CUSER_NO, FQC_TIME = x.AOI_TIME.ToString("yyyy-MM-dd") })
                     .Select(x => new TBL_BD_AOIReport
                     {
                         CDEVICE_NO = x.Key.CDEVICE_NO,  //设备编号
                         CDEVICE_NAME = x.Key.CDEVICE_NAME, //设备名称
                         CCLASS = x.Key.CCLASS,  //班次编号
                         CUSER_NO = x.Key.CUSER_NO, //编号(用户提交编号)
                         AOI_TIME = DateTime.Parse(x.Key.FQC_TIME), //检板日期
                     })
                     .ToList();

                foreach (var item in groupbyList.ToList())
                {
                    //同一天，同一设备，同一班次 不允许第二次提交
                    DateTime startTime = item.AOI_TIME.Date;
                    DateTime endTime = item.AOI_TIME.Date.AddDays(1);

                    var info = await DBProvider.MainDB.Queryable<TBL_BD_AOIReport>().Where(x => x.CDEVICE_NO == item.CDEVICE_NO && x.CDEVICE_NAME == item.CDEVICE_NAME && x.CCLASS == item.CCLASS && x.CUSER_NO == item.CUSER_NO && (x.AOI_TIME >= startTime && x.AOI_TIME < endTime)).ToListAsync();

                    if (info.Count > 0)
                    {
                        rst.Content = "保存失败！设备同一天同一班次不允许第二次提交。";
                        rst.Success = false;
                        return rst;
                    }
                }

                List<TBL_BD_AOIReport> datas = new List<TBL_BD_AOIReport>();

                foreach (var item in list)
                {
                    TBL_BD_AOIReport model = new TBL_BD_AOIReport();

                    model = item;
                    model.CID = YitIdHelper.NextId();
                    model.CUSER_CREATED = CurrentUserName;
                    model.CUSER_MODIFIED = CurrentUserName;
                    datas.Add(model);
                }

                int count = DBProvider.MainDB.Insertable<TBL_BD_AOIReport>(datas).ExecuteCommand();
                if (count < 1)
                {
                    rst.Content = "保存失败！";
                    rst.Success = false;
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }

            return rst;
        }

        public class DailySummaryDto
        {

            /// <summary>
            /// 样品
            /// </summary>
            public string? CSAMPLE { get; set; }

            /// <summary>
            /// 编号(用户提交编号)
            /// </summary>
            public int? CUSER_NO { get; set; }

            /// <summary>
            /// 捡板日期
            /// </summary>
            public DateTime AOI_TIME { get; set; }

            /// <summary>
            /// 班别
            /// </summary>
            public string? CCLASS { get; set; }

            /// <summary>
            /// 工序
            /// </summary>
            public string? CPROCESS { get; set; }

            /// <summary>
            /// 设备名称
            /// </summary>
            public string? CDEVICE_NAME { get; set; }

            /// <summary>
            /// 设备编号
            /// </summary>
            public string? CDEVICE_NO { get; set; }

            /// <summary>
            /// 拼板数量
            /// </summary>
            public int? CCPANEL_QUANTITY { get; set; }

            /// <summary>
            /// 检修数
            /// </summary>
            public int? CREPAIR_QTY { get; set; }

            /// <summary>
            /// 合格数量
            /// </summary>
            public int? CQUALIFIED_QTY { get; set; }

            /// <summary>
            /// 不良数量
            /// </summary>
            public int? BAD_COUNT { get; set; }

            /// <summary>
            /// 面积
            /// </summary>
            public decimal? OTHER_CAREA { get; set; }
        }

    }
}