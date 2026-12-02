using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using CI.Server.Plugins.BY.Maintenance.Models;
using CI.Server.Plugins.TPM.PointInspection;
using System.Data;
using CI.Server.Plugins.BY.Maintenance.DTO;
using CI.Server.Plugins.BY.Maintenance.Bll;
using static CI.Server.Plugins.BY.Maintenance.Controllers.AreaInspectionLogController;
using System.Threading.Tasks;
using Nest;
using NetTaste;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaInspectionReportController : BaseRepository<TBL_EAM_EM_BY_INSPECTION_H>
    {
        public AreaInspectionReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration,
           ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 执行统计车间完成点检任务存储过程
        /// </summary>
        /// <param name="dateTime">日期</param>
        /// <returns>统计信息</returns>
        [HttpGet]
        public dynamic ExecCountInspTaskPro(DateTime dateTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec SP_RPT_BY_STAT_INSPECTION_TASK_FINISHED '{dateTime}'");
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
        /// 执行统计车间完成点检任务存储过程(新)
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic ExecCountInspTaskProNew(DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec SP_RPT_BY_STAT_INSPECTION_TASK_FINISHED_NEW '{startTime}','{endTime}'");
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
        /// 获取点检记录详细信息
        /// </summary>
        /// <returns>点检记录</returns>
        [HttpPost]
        public dynamic PostInspectionDetailDatas(InspectionDetailDatasFilter obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem wcToEqmToTem;

                using (var db = DBProvider.MainDB)
                {
                    wcToEqmToTem = new WcToEqmToTem(db);
                    dt = wcToEqmToTem.InspectionDetailDatasQuery(obj);
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetLogDINFO(GETLOGDINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {

                    var Drstdatas = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_D>().Where((a) => a.CHID == obj.HID).ToList();
                    foreach (var item in Drstdatas)
                    {
                        var imglist = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_FILE_MAP>().Where(x => x.CHID == obj.HID && x.CDID == item.CID)
                            .ToList();
                        item.FileLists = imglist;
                        if (item.CALARM_MIN == -9999 || item.CALARM_MIN == -99999999)
                        {
                            item.CALARM_MIN_REPLACE = "/";
                        }
                        else
                        {
                            item.CALARM_MIN_REPLACE = item.CALARM_MIN.ToString();
                        }
                        if (item.CWARM_MIN == -9999 || item.CWARM_MIN == -99999999)
                        {
                            item.CWARM_MIN_REPLACE = "/";
                        }
                        else
                        {
                            item.CWARM_MIN_REPLACE = item.CWARM_MIN.ToString();
                        }
                        if (item.CALARM_MAX == 9999 || item.CALARM_MAX == 99999999)
                        {
                            item.CALARM_MAX_REPLACE = "/";
                        }
                        else
                        {
                            item.CALARM_MAX_REPLACE = item.CALARM_MAX.ToString();
                        }
                        if (item.CWARM_MAX == 9999 || item.CWARM_MAX == 99999999)
                        {
                            item.CWARM_MAX_REPLACE = "/";
                        }
                        else
                        {
                            item.CWARM_MAX_REPLACE = item.CWARM_MAX.ToString();
                        }
                    }

                    rst.TotalRows = Drstdatas.Count;
                    rst.Datas = Drstdatas.OrderBy(x => x.CSEQ).ToList();
                    rst.Success = true;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 设备保养一览表统计报表
        /// </summary>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="Condition"></param>
        /// <param name="StartDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEQUIPMENT_MAINTAIN_REPORT(string ProcessName, string WcName, string Condition, string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_EQUIPMENT_MAINTAIN_REPORT] '{ProcessName}','{Condition}','{WcName}','{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 设备保养一览表统计报表
        /// </summary>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="Condition"></param>
        /// <param name="DateType"></param>
        /// <param name="StartDate"></param>
        /// <param name="CAREA_CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<dynamic> GetEQUIPMENT_CHECK_REPORT(string ProcessName, string WcName, string Condition, string DateType, DateTime StartDate,long? CAREA_CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var queryList = await DBProvider.MainDB.Queryable<TBL_EAM_EM_BY_TEMP_WC_LINK>()
                    .InnerJoin<TBL_EAM_EM_TEMPLATE>((a, b) => a.CTEMP_ID == b.CID)
                    .InnerJoin<TBL_BD_WC>((a, b, c) => a.CWC_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => c.CPARENT == d.CID)
                    .LeftJoin<TBL_EAM_EM_BY_INSPECTION_H>((a, b, c, d, e) => a.CTEMP_ID == e.CTEMP_ID && a.CWC_ID == e.CWC_ID)
                    .WhereIF(!string.IsNullOrEmpty(ProcessName), (a, b, c, d, e) => d.CWC_NO == ProcessName)
                     .WhereIF(!string.IsNullOrEmpty(WcName), (a, b, c, d, e) => (c.CWC_NO + c.CWC_NAME).Contains(WcName))
                     .WhereIF(!string.IsNullOrEmpty(Condition), (a, b, c, d, e) => b.CTEMP_NAME.Contains(Condition))
                     .Where((a, b, c, d, e) => e.CTASK_STAND_TIME_S.HasValue)
                     .Where((a, b, c, d, e) => e.CTASK_STAND_TIME_S.Value.Year == StartDate.Year)
                     .Where((a, b, c, d, e) => e.CTASK_STAND_TIME_S.Value.Month == StartDate.Month)
                    .WhereIF(CAREA_CID.HasValue, (a, b, c, d, e) => SqlFunc.Subqueryable<TBL_EAM_AREA_DEVICE>().Where(s => s.CDEVICE_CODE == c.CWC_NO && s.CAREA_CID == CAREA_CID).Any())
                .Select((a, b, c, d, e) => new
                {
                    WORK_SHOP=d.CWC_NAME,
                    CWC_ID=c.CID,
                         c.CWC_NO,
                         c.CWC_NAME,

                         b.CTEMP_NO,
                         b.CTEMP_NAME,

                         e.CID,
                         e.CTASK_STATUS,
                         e.CRESULT,
                         e.CINSPECTION_TIME,
                         e.CTASK_STAND_TIME_S,
                     }).ToListAsync();

                var groupList = (from m in queryList
                                 group m by new
                                 {
                                     m.WORK_SHOP,
                                     m.CWC_ID,
                                     m.CWC_NO,
                                     m.CWC_NAME,

                                     m.CTEMP_NO,
                                     m.CTEMP_NAME,
                                 } into g
                                 select g).ToList();
                List<Dictionary<string, object>> dicList = new List<Dictionary<string, object>>();
                foreach (var group in groupList)
                {
                    Dictionary<string, object> dic = new Dictionary<string, object>();
                    dic.Add("WORK_SHOP", group.Key.WORK_SHOP);
                    dic.Add("CWC_ID", group.Key.CWC_ID);
                    dic.Add("CWC_NO", group.Key.CWC_NO);
                    dic.Add("CWC_NAME", group.Key.CWC_NAME);

                    dic.Add("CTEMP_NO", group.Key.CTEMP_NO);
                    dic.Add("CTEMP_NAME", group.Key.CTEMP_NAME);

                    var days = DateTime.DaysInMonth(StartDate.Year, StartDate.Month);
                    for (int i = 1; i <= days; i++)
                    {
                        var currentDate = new DateTime(StartDate.Year, StartDate.Month, i);
                        var exist = group.ToList().FirstOrDefault(e =>
                        e.CTASK_STAND_TIME_S.HasValue
                        && e.CTASK_STAND_TIME_S.Value.Year == StartDate.Year
                        && e.CTASK_STAND_TIME_S.Value.Month == StartDate.Month
                        && e.CTASK_STAND_TIME_S.Value.Day == i
                        );

                        int status = 0;//待执行

                        if (exist != null)
                        {
                            status = exist.CTASK_STATUS;
                            if (exist.CTASK_STATUS == 1)
                            {
                                if (exist.CRESULT == "OK")
                                {
                                    status = 5;
                                }
                                else 
                                {
                                    status = -5;
                                }                                    
                            }
                        }
                        else
                        {
                            status = -10;
                        }

                        dic.Add(currentDate.ToString("yyyy-MM-dd"), status);
                    }
                    dicList.Add(dic);
                }
                rst.Success = true;
                rst.Datas = dicList;
                rst.TotalRows = dicList.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取该设备该模板该时间内的点检记录
        /// </summary>
        /// <returns>点检记录</returns>
        [HttpPost]
        public dynamic PostInspectionDatas(InspectionDetailDatasFilter obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem wcToEqmToTem;

                using (var db = DBProvider.MainDB)
                {
                    wcToEqmToTem = new WcToEqmToTem(db);
                    dt = wcToEqmToTem.InspectionDetailDatasQuery(obj);
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }



        /// <summary>
        /// 计算总的NG数、OK数、待检数
        /// </summary>
        /// <param name="StartDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEQUIPMENT_CHECK_REPORTAllCount(DateTime StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<EquipmentCheckReportCount> list = new List<EquipmentCheckReportCount>();
                var rptCount = new EquipmentCheckReportCount();
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_EQUIPMENT_BY_CHECK_REPORT_ALLCOUNT] '{StartDate.ToString("yyyy-MM-dd")}'");
                if (datas !=null && datas.Rows.Count > 0)
                { 
                    rptCount.ToBeExecutedCount = Convert.ToInt32(datas.Rows[0]["ToBeExecutedCount"]);
                    rptCount.ExecutedCount = Convert.ToInt32(datas.Rows[0]["ExecutedCount"]);
                    rptCount.NoneExecutedCount = Convert.ToInt32(datas.Rows[0]["NoneExecutedCount"]);
                    rptCount.InecutedCount = Convert.ToInt32(datas.Rows[0]["InecutedCount"]);
                    rptCount.OkCount = Convert.ToInt32(datas.Rows[0]["OkCount"]);
                }
                list.Add(rptCount);
                rst.Success = true;
                rst.Datas = list;
                rst.TotalRows = 1;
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
