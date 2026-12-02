using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure;
using CI.Server.Plugins.TPM.PointInspection;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using CI.Server.Plugins.BY.Maintenance.DTO;
using CI.Server.Plugins.BY.Maintenance.Models;
using CI.Server.Plugins.BY.Maintenance.Tools;
using CI.Server.Plugins.BY.Maintenance.Bll;
using System.Data;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaInspectionLogController : BaseRepository<TBL_EAM_EM_BY_INSPECTION_H>
    {
        public AreaInspectionLogController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 查询保养点检任务（骏亚电子）
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult GetLogIpqc(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    int totalNumber = 0;
                    var hdatas = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                        .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, d) => b.CPARENT == d.CID)
                        .LeftJoin<TBL_EAM_EM_BY_INSPECTION_H_CHECK>((a, b, d, e) => a.CID == e.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f) => a.CCHECK_USER == f.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f, g) => e.CUSER_MODIFIED == g.CUSER_NAME)
                        .LeftJoin<TBL_BD_WC>((a, b, d, e, f, g,h) => a.CWC_ID==h.CID)
                        .LeftJoin<TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK>((a, b, d, e, f, g, h,i) => a.CID == i.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f, g, h, i,j) => i.CUSER_MODIFIED == j.CUSER_NAME)
                        .With(SqlWith.NoLock)
                        .Where((a, b, d, e, f, g) => a.CSTATE == "A" &&
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(obj.StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(obj.EndTime, DateTime.Parse("9999-12-31")))
                                && ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(obj.WCName))
                                && ((SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(obj.ProcessName))
                                 //&& a.CTASK_STATUS == obj.taskStatus 
                                 && SqlFunc.IsNull(d.CWC_NO, "").Contains(obj.Parent_Wc_No)
                                )
                        .WhereIF(obj.taskStatus != -1, (a, b, d, e, f, g) => a.CTASK_STATUS == obj.taskStatus)
                         .WhereIF(obj.result != "", (a, b, d, e, f, g) => a.CRESULT == obj.result)
                         .WhereIF(obj.CAREA_CID.HasValue,(a, b, d, e, f, g,h) =>SqlFunc.Subqueryable<TBL_EAM_AREA_DEVICE>().Where(s=>s.CDEVICE_CODE==h.CWC_NO && s.CAREA_CID==obj.CAREA_CID).Any())
                        .OrderBy((a, b, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d, e, f, g, h, i,j) => new TBL_EAM_EM_BY_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未关联车间"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未关联车间"),
                            //CCHECK_TIME = a.CDATETIME_MODIFIED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CIPQC_CHECK_TIME = e.CDATETIME_MODIFIED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CIPQC_CHECK_STATUS = e.CIPQC_CHECK_STATUS,
                            CIPQC_CHECK_REMARK = e.CIPQC_CHECK_REMARK,
                            CCHECK_USER_NAME = f.CDISPLAY_NAME,
                            CIPQC_CHECK_USER_NAME = g.CDISPLAY_NAME,
                            Minute = SqlFunc.IF(SqlFunc.DateDiff(DateType.Minute, Convert.ToDateTime(a.CTASK_STAND_TIME_S), DateTime.Now) >= 60).Return(1).End(0),
                            CENGINEERING_CHECK_USER = j.CDISPLAY_NAME,
                            CENGINEERING_CHECK_TIME=i.CDATETIME_MODIFIED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CENGINEERING_CHECK_STATUS=i.CENGINEERING_CHECK_STATUS,

                        })
                        .ToPageList(obj.PageIndex, obj.PageSize, ref totalNumber);
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    var reasonlist = toolinstance.GetUnExcuteReason();
                    foreach (var item in hdatas)
                    {
                        //任务状态（0待执行,1已执行,2已关闭(未执行)）
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CCHECK_STATUS, checkstatus);
                        item.CIPQC_CHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CIPQC_CHECK_STATUS, checkstatus);

                        item.CENGINEERING_CHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CENGINEERING_CHECK_STATUS, checkstatus);

                        var reason = reasonlist.FirstOrDefault(x => x.Key == item.CREMARK);
                        if (reason != null)
                        {
                            item.CREMARK_ZH = reason.Value;
                        }
                        else
                        {
                            item.CREMARK_ZH = item.CREMARK;
                        }
                    }
                    rst.TotalRows = totalNumber;
                    rst.Datas = hdatas;
                    rst.Success = true;
                    rst.Content = $"【{hdatas.Count}/{totalNumber}】";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        public class GETLOGDINFO
        {
            public long HID
            {
                get; set;
            }
        }
        /// <summary>
        /// 保养任务详情
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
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
                        var imglist = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_FILE_MAP>().Where(x => x.CHID == obj.HID && x.CDID == item.CID).ToList();
                        var extends = NDB.Queryable<TBL_EAM_EM_BY_EXTEND>().Where(x => x.D_CID == item.CID).First();
                        if (extends!=null)
                        {
                            item.CABNORMITY = extends.CABNORMITY;
                            item.CSPARE_PART_SWAP=extends.CSPARE_PART_SWAP;
                            item.PART_MODEL=extends.PART_MODEL;
                        }
                        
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
        /// 获取待检任务
        /// </summary>
        /// <param name="templateName"></param>
        /// <param name="parentWcNo"></param>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWaitingTasks(string templateName, string parentWcNo, string condition, int pageIndex, int pageSize, DateTime startTime, DateTime endTime)
        {
            int count = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB
                    .Queryable<VIEW_EAM_EM_BY_INSPECTION_H>()
                    .With(SqlWith.NoLock)
                    .Where(x => x.CTEMP_NAME != "" && x.CTEMP_NO != "")
                    .WhereIF(templateName != "", x => (x.CTEMP_NAME + x.CTEMP_NO).Contains(templateName))
                    .WhereIF(condition != "", x => (x.CWC_NAME + x.CWC_NO).Contains(condition))
                    .WhereIF(parentWcNo != "", x => SqlFunc.IsNull(x.CPARENT_WC_NO, "") == parentWcNo)
                    .WhereIF(Convert.ToString(startTime) != "" && Convert.ToString(endTime) != "", a => (a.CTASK_STAND_TIME_S >= startTime) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(endTime, DateTime.Parse("9999-12-31"))))
                    .GroupBy(x => new
                    {
                        x.CID,
                        x.CTASK_TAG,
                        x.CTASK_STAND_TIME_S,
                        x.CTASK_STAND_TIME_E,
                        x.CWC_NO,
                        x.CWC_NAME,
                        x.CTEMP_NAME,
                        x.CTEMP_NO,
                        x.CPARENT_WC_NO,
                        x.CSTATUS
                    })
                    .OrderBy(x => x.CSTATUS, OrderByType.Desc)
                    .Select(x => new
                    {
                        CID = x.CID,
                        CTASK_TAG = x.CTASK_TAG,
                        CTASK_STAND_TIME_S = x.CTASK_STAND_TIME_S,
                        CTASK_STAND_TIME_E = x.CTASK_STAND_TIME_E,
                        CWC_NO = x.CWC_NO,
                        CWC_NAME = x.CWC_NAME,
                        CTEMP_NAME = x.CTEMP_NAME,
                        CTEMP_NO = x.CTEMP_NO,
                        CPARENT_WC_NO = x.CPARENT_WC_NO,
                        CSTATUS = x.CSTATUS
                    })
                    .ToPageList(pageIndex, pageSize, ref count);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 设备保养一览表Excel导出
        /// </summary>
        /// <param name="templateNo"></param>
        /// <param name="yyyymm"></param>
        /// <param name="deviceId"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("download")]
        public async Task<ActionResult> ExportDataToExcel(string templateNo, string yyyymm, long deviceId, string shiftNo = "")
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId, shiftNo);
                }

                var CTEMP_VERSION = await DBProvider.MainDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                    .Where(t => t.CTEMP_NO == templateNo)
                    .Select(e => e.CTEMP_VERSION)
                    .FirstAsync();
                if (CTEMP_VERSION != null)
                {
                    report.ReportInfo.TemplateNo = CTEMP_VERSION;
                }

                ExportData export = new ExportData();
                Stream fStream;
                var device = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .FirstAsync(e => e.CID == deviceId);
                if (device != null && device.CWC_NAME.Contains("钻机"))
                {
                    fStream = export.ExportDataToStreamForZuanji(dt, report.ReportInfo, shiftNo);
                }
                else if (device != null && device.CWC_NAME.Contains("锣机"))
                {
                    fStream = export.ExportDataToStreamForLuoji(dt, report.ReportInfo, shiftNo);
                }
                else
                {
                    fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);
                }
                return File(fStream, "application/mx-excel", report.ReportInfo.TemplateName +  ".xlsx");


            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return Json(rst);
        }

        /// <summary>
        /// 设备保养一览表Excel导出
        /// </summary>
        /// <param name="templateNo"></param>
        /// <param name="yyyymm"></param>
        /// <param name="deviceId"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("download")]
        public async Task<ActionResult> ExportDataToExcelAuto(ExportDataToPdfAuto dto)
        {
            string templateNo = dto.templateNo;
            string yyyymm = dto.yyyymm;
            long deviceId = dto.deviceId;
            string shiftNo = dto.shiftNo;
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId, shiftNo);
                }

                var CTEMP_VERSION = await DBProvider.MainDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                    .Where(t => t.CTEMP_NO == templateNo)
                    .Select(e => e.CTEMP_VERSION)
                    .FirstAsync();
                if (CTEMP_VERSION != null)
                {
                    report.ReportInfo.TemplateNo = CTEMP_VERSION;
                }

                ExportData export = new ExportData();
                Stream fStream;
                var device = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .FirstAsync(e => e.CID == deviceId);
                if (device != null && device.CWC_NAME.Contains("钻机"))
                {
                    fStream = export.ExportDataToStreamForZuanji(dt, report.ReportInfo, shiftNo);
                }
                else if (device != null && device.CWC_NAME.Contains("锣机"))
                {
                    fStream = export.ExportDataToStreamForLuoji(dt, report.ReportInfo, shiftNo);
                }
                else
                {
                    fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);
                }
                return File(fStream, "application/mx-excel", report.ReportInfo.TemplateName + ".xlsx");


            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return Json(rst);
        }

        /// <summary>
        /// 设备保养一览表PDF导出
        /// </summary>
        /// <param name="templateNo"></param>
        /// <param name="yyyymm"></param>
        /// <param name="deviceId"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> ExportDataToPdf(string templateNo, string yyyymm, long deviceId, string shiftNo = "")
        {

            FunctionResult rst = new FunctionResult();

            try
            {
                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId, shiftNo);
                }

                ExportData export = new ExportData();

                var CTEMP_VERSION=await DBProvider.MainDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                    .Where(t => t.CTEMP_NO == templateNo)
                    .Select(e => e.CTEMP_VERSION)
                    .FirstAsync();
                if (CTEMP_VERSION!=null)
                {
                    report.ReportInfo.TemplateNo = CTEMP_VERSION;
                }


                Stream fStream;
                var device = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .FirstAsync(e => e.CID == deviceId);
                if (device != null && device.CWC_NAME.Contains("钻机"))
                {
                    fStream = export.ExportDataToStreamForZuanji(dt, report.ReportInfo, shiftNo);
                }
                else if (device != null && device.CWC_NAME.Contains("锣机"))
                {
                    fStream = export.ExportDataToStreamForLuoji(dt, report.ReportInfo, shiftNo);
                }
                else
                {
                    fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);
                }

                Stream pdfStream = ExcelHelper.ExportToPDF(fStream);
                var result = new FileStreamResult(pdfStream, "application/pdf")
                {
                    FileDownloadName = $"{report.ReportInfo.TemplateName}.pdf"
                };
                return result;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return Json(rst);
        }

        /// <summary>
        /// 设备保养一览表PDF导出
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("download")]
        public async Task<IActionResult> ExportDataToPdfAuto(ExportDataToPdfAuto dto)
        {
            string templateNo = dto.templateNo;
            string yyyymm = dto.yyyymm;
            long deviceId = dto.deviceId;
            string shiftNo = dto.shiftNo;
            FunctionResult rst = new FunctionResult();

            try
            {
                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId, shiftNo);
                }

                ExportData export = new ExportData();

                var CTEMP_VERSION = await DBProvider.MainDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                    .Where(t => t.CTEMP_NO == templateNo)
                    .Select(e => e.CTEMP_VERSION)
                    .FirstAsync();
                if (CTEMP_VERSION != null)
                {
                    report.ReportInfo.TemplateNo = CTEMP_VERSION;
                }


                Stream fStream;
                var device = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .FirstAsync(e => e.CID == deviceId);
                if (device != null && device.CWC_NAME.Contains("钻机"))
                {
                    fStream = export.ExportDataToStreamForZuanji(dt, report.ReportInfo, shiftNo);
                }
                else if (device != null && device.CWC_NAME.Contains("锣机"))
                {
                    fStream = export.ExportDataToStreamForLuoji(dt, report.ReportInfo, shiftNo);
                }
                else
                {
                    fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);
                }

                Stream pdfStream = ExcelHelper.ExportToPDF(fStream);
                var result = new FileStreamResult(pdfStream, "application/pdf")
                {
                    FileDownloadName = $"{report.ReportInfo.TemplateName}.pdf"
                };
                return result;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return Json(rst);
        }

        /// <summary>
        /// 获取待保养的任务
        /// </summary>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="taskStatus"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetNotMaintainedList(DateTime StartTime, DateTime EndTime, int taskStatus)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    var hdatas = await NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                        .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, d) => b.CPARENT == d.CID)
                        .LeftJoin<TBL_EAM_EM_BY_INSPECTION_H_CHECK>((a, b, d, e) => a.CID == e.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f) => a.CCHECK_USER == f.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f, g) => e.CUSER_MODIFIED == g.CUSER_NAME)
                        .LeftJoin<TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK>((a, b, d, e, f, g,h) => a.CID == h.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f,g,h,m) => h.CUSER_MODIFIED == m.CUSER_NAME)
                        .With(SqlWith.NoLock)
                        .Where((a, b, d, e, f, g, h, m) => a.CSTATE == "A" &&
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(EndTime, DateTime.Parse("9999-12-31")))
                                 && a.CTASK_STATUS == taskStatus
                                 )
                        .OrderBy((a, b, d, e, f, g, h, m) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d, e, f, g, h, m) => new TBL_EAM_EM_BY_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未关联车间"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未关联车间"),
                            //CCHECK_TIME = a.CDATETIME_MODIFIED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CIPQC_CHECK_TIME = e.CDATETIME_MODIFIED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CIPQC_CHECK_STATUS = e.CIPQC_CHECK_STATUS,
                            CIPQC_CHECK_REMARK = e.CIPQC_CHECK_REMARK,
                            CCHECK_USER_NAME = f.CDISPLAY_NAME,
                            CIPQC_CHECK_USER_NAME = g.CDISPLAY_NAME,
                            CENGINEERING_CHECK_USER= m.CDISPLAY_NAME,
                            CENGINEERING_CHECK_TIME = h.CDATETIME_MODIFIED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CENGINEERING_CHECK_STATUS=h.CENGINEERING_CHECK_STATUS,
                            Minute = SqlFunc.IF(SqlFunc.DateDiff(DateType.Minute, Convert.ToDateTime(a.CTASK_STAND_TIME_S), DateTime.Now) >= 60).Return(1).End(0)
                        })
                        .ToListAsync();
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    var reasonlist = toolinstance.GetUnExcuteReason();
                    foreach (var item in hdatas)
                    {
                        //任务状态（0待执行,1已执行,2已关闭(未执行)）
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CCHECK_STATUS, checkstatus);
                        item.CIPQC_CHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CIPQC_CHECK_STATUS, checkstatus);
                        item.CENGINEERING_CHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CENGINEERING_CHECK_STATUS, checkstatus);
                        var reason = reasonlist.FirstOrDefault(x => x.Key == item.CREMARK);
                        if (reason != null)
                        {
                            item.CREMARK_ZH = reason.Value;
                        }
                        else
                        {
                            item.CREMARK_ZH = item.CREMARK;
                        }
                    }
                    rst.Datas = hdatas;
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
        /// 生产确认查询
        /// </summary>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="TempName"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="Classes">班次：0全部，1第一班</param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetNoCheckTaskLog(string ProcessName, string WcName, string TempName, string StartTime, string EndTime, int pageIndex, int pageSize, string Classes)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                using (var NDB = DBProvider.MainDB)
                {
                    DateTime dts = Convert.ToDateTime(StartTime);
                    DateTime dte = Convert.ToDateTime(EndTime);
                    var hdatas = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H, TBL_BD_WC, TBL_BD_WC>((a, b, d) => new object[]
                     {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPARENT==d.CID
                     }).With(SqlWith.NoLock)
                        .Where((a, b, d) => (a.CSTATE == "A" && (a.CTASK_STATUS == 1 || a.CTASK_STATUS == 3 || a.CTASK_STATUS == 4)
                        && a.CCHECK_STATUS == 0 &&
                                (
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
                                )
                                && (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
                                && (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
                                )
                                )
                        .WhereIF(Classes != "" && Classes == "1", (a, b, d) => a.CTASK_TAG.Contains("第1次"))//只查询第一班次
                        .WhereIF((ProcessName != ""), (a, b, d) => d.CWC_NO == ProcessName)
                        .OrderBy((a, b, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d) => new TBL_EAM_EM_BY_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未配置车间"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未配置车间"),
                        }).ToPageList(pageIndex, pageSize, ref totalCount);
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    foreach (var item in hdatas)
                    {
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                    }
                    rst.Datas = hdatas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                    //rst.Content = $"【{hdatas.Count}/{totalcounts}】";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        public class CHEKCK_OBJ
        {
            public int CheckStatus
            {
                get; set;
            }
            public string CheckRemark
            {
                get; set;
            }
            public CHECK_H[] HidArr { get; set; } = new CHECK_H[0];
            public class CHECK_H
            {
                public long? HID
                {
                    get; set;
                }
                public bool CreateTask
                {
                    get; set;
                }
            }
        }

        /// <summary>
        /// 点检确认
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult InspectionCheck(CHEKCK_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }

                        var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                        var checkstates = toolinstance.GetCheckStatusList();
                        var checkstatuszh = toolinstance.GetCheckStatusZH(obj.CheckStatus, checkstates);
                        foreach (var item in obj.HidArr)
                        {
                            var taskquary = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                            .Where((a) => a.CID == item.HID && a.CCHECK_STATUS == 0)
                            .ToList();
                            if (!taskquary.Any())
                            {
                                rst.Success = false;
                                rst.Content = "记录已被确认，请勿重复确认，请刷新数据检查！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            taskquary[0].CDATETIME_MODIFIED = DateTime.Now;
                            taskquary[0].CUSER_MODIFIED = CurrentUserName;
                            taskquary[0].CCHECK_STATUS = obj.CheckStatus;
                            taskquary[0].CCHECK_USER = CurrentUserName;
                            taskquary[0].CCHECK_TIME = DateTime.Now;
                            taskquary[0].CCHECK_REMARK = taskquary[0].CCHECK_REMARK ?? "" + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:({localuser.CDISPLAY_NAME})[{checkstatuszh}]{(string.IsNullOrWhiteSpace(obj.CheckRemark) ? $"{checkstatuszh}！" : obj.CheckRemark)}\n";
                            var checkcount = NDB.Updateable<TBL_EAM_EM_BY_INSPECTION_H>(taskquary[0]).ExecuteCommand();
                            if (checkcount != 1)
                            {
                                rst.Success = false;
                                rst.Content = "确认失败，操作已回滚！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            if (item.CreateTask == true)
                            {
                                if (taskquary[0].CTASK_STAND_TIME_E < DateTime.Now)
                                {
                                    rst.Success = true;
                                    rst.Content = "操作成功，但是任务点检时间已过，无法生成复检任务，请使用新任务点检";
                                    NDB.CommitTran();
                                    return rst;
                                }
                                //通过模板编号查询最新的模板ID
                                var dbtemp = NDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == taskquary[0].CTEMP_NO).First();
                                if (dbtemp == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "模板已不存在，无法生成复检，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                //需要创建复检任务
                                TBL_EAM_EM_BY_INSPECTION_H newtask = new TBL_EAM_EM_BY_INSPECTION_H();
                                newtask.CTASK_NO = newtask.CID.ToString();
                                newtask.CBASE_TASK_NO = taskquary[0].CBASE_TASK_NO;
                                newtask.CTASK_TYPE = "手动任务";
                                newtask.CTASK_TAG = taskquary[0].CTASK_TAG;
                                newtask.CTASK_CREATED_TIME = DateTime.Now;
                                newtask.CTASK_STAND_TIME_S = taskquary[0].CTASK_STAND_TIME_S;
                                newtask.CTASK_STAND_TIME_E = taskquary[0].CTASK_STAND_TIME_E;
                                newtask.CWC_ID = taskquary[0].CWC_ID;
                                newtask.CTEMP_ID = dbtemp.CID;
                                newtask.CTEMP_NO = dbtemp.CTEMP_NO;
                                newtask.CTEMP_NAME = dbtemp.CTEMP_NAME;
                                newtask.CRESULT = "复检待检";
                                newtask.CCHECK_STATUS = 0;
                                var dbitems = NDB.Queryable<TBL_EAM_EM_TEMPLATE_ITEMS>()
                                    .Where(x => x.CTEMP_ID == dbtemp.CID)
                                    .Select(x => new TBL_EAM_EM_BY_INSPECTION_D
                                    {
                                        CHID = newtask.CID,
                                        CTEMP_ID = newtask.CTEMP_ID,
                                        CITEM_ID = x.CID,
                                        CITEM_NO = x.CITEM_NO,
                                        CITEM_NAME = x.CITEM_NAME,
                                        CITEM_DESC = x.CITEM_DESC,
                                        CSEQ = x.CSEQ,
                                        CITEM_FREQ = x.CITEM_FREQ,
                                        CITEM_TAG = x.CITEM_TAG,
                                        CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                                        CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                                        CALARM_MAX = x.CALARM_MAX,
                                        CALARM_MIN = x.CALARM_MIN,
                                        CWARM_MAX = x.CWARM_MAX,
                                        CWARM_MIN = x.CWARM_MIN,
                                        CLIST_SOURCE = x.CLIST_SOURCE,
                                        CINPUT_TYPE = x.CINPUT_TYPE,
                                        CUNIT = x.CUNIT,
                                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                                        CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                                        CIS_MUST = x.CIS_MUST,
                                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                                        CIS_REGULAR = x.CIS_REGULAR,
                                        CREGULAR = x.CREGULAR,
                                        CREGULAR_TIPS = x.CREGULAR_TIPS,
                                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                                        CSERVICE = x.CSERVICE,
                                    }).ToList();
                                var nhinsert = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_H>(newtask).ExecuteCommand();
                                if (nhinsert != 1)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检任务插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                var ndinsert = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_D>(dbitems).ExecuteCommand();
                                if (ndinsert != dbitems.Count)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检项目插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                            }
                        }
                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = $"确认完成！{(obj.HidArr.Where(x => x.CreateTask == true).Any() ? $"新增{obj.HidArr.Where(x => x.CreateTask == true).Count()}个复检任务！" : "")}";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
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
        /// 获取待品质确认列表
        /// </summary>		
        /// <param name="Result"></param>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="TempName"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="Classes"></param>
        /// <param name="UserName"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetNoIpqcCheckTaskLog(string Result, string ProcessName, string WcName, string TempName, string StartTime, string EndTime, string UserName, int pageIndex, int pageSize, string Classes, string checkName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                //using (var NDB = await DBProvider.MainDB)
                //{
                DateTime dts = Convert.ToDateTime(StartTime);
                DateTime dte = Convert.ToDateTime(EndTime).AddDays(1);

                var hdatas = await DBProvider.MainDB.Queryable<VM_EAM_BY_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_EAM_EM_BY_INSPECTION_H_CHECK, TBL_EAM_EM_TEMPLATE, TBL_BD_FUNC_FOUR_CONF>((a, b, d, e, f, g) => new object[]
                 {
                        JoinType.Inner,a.CWC_ID == b.CID,JoinType.Inner,b.CPARENT==d.CID,JoinType.Left,a.CID==e.CTASK_ID,
                        JoinType.Inner,a.CTEMP_NO==f.CTEMP_NO,JoinType.Inner, d.CWC_NAME==g.WORKSHOP_NAME
                 }).With(SqlWith.NoLock)
                    .Where((a, b, d, e, f, g) => (a.CSTATE == "A" && (a.CTASK_STATUS == 1 || a.CTASK_STATUS == 3 || a.CTASK_STATUS == 4) && a.CCHECK_STATUS == 1 && e.CTASK_ID == null && f.CNEED_PZ_CONFIRM == 1 && g.CENGINEER_PZ_NO == UserName &&
                            (
                             (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S < SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
                            )
                            && (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
                            && (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
                            && (SqlFunc.IsNullOrEmpty(checkName) || (SqlFunc.IsNull(a.CEMPOLYEE_NAME, "")).Contains(checkName))
                            )
                            )
                    //.Where((a, b, d, e, f, g) => a.C_TASK_HOUR >= 8 && a.C_TASK_HOUR < 20)
                    .WhereIF(Classes != "" && Classes == "1", (a, b, d) => a.CTASK_TAG.Contains("第1次"))//只查询第一班次
                    .WhereIF((Result != ""), (a, b, d, e, f, g) => a.CRESULT == Result)
                    .WhereIF((ProcessName != ""), (a, b, d, e, f, g) => d.CWC_NO == ProcessName)
                    .OrderBy((a, b, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, d, e, f, g) => new TBL_EAM_EM_BY_INSPECTION_H
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,
                        CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未配置车间"),
                        CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未配置车间"),
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
                var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                var taskstatus = toolinstance.GetTaskStatusList();
                var checkstatus = toolinstance.GetCheckStatusList();
                foreach (var item in hdatas)
                {
                    item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                    item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                }
                rst.Datas = hdatas;
                rst.Success = true;
                //rst.Content = $"【{hdatas.Count}/{totalcounts}】";
                rst.TotalRows = totalCount;
                //  }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
		/// 提交IPQC点检确认接口
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		[HttpPost]
        public FunctionResult IpqcInspectionCheck(CHEKCK_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }

                        var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                        var checkstates = toolinstance.GetCheckStatusList();
                        var checkstatuszh = toolinstance.GetCheckStatusZH(obj.CheckStatus, checkstates);
                        foreach (var item in obj.HidArr)
                        {
                            var taskquary1 = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H_CHECK>()
                            .Where((a) => a.CTASK_ID == item.HID && a.CIPQC_CHECK_STATUS == 0)
                            .ToList();
                            if (taskquary1.Any())
                            {
                                rst.Success = false;
                                rst.Content = "记录已被确认，请勿重复确认，请刷新数据检查！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            var taskquary = new TBL_EAM_EM_BY_INSPECTION_H_CHECK();
                            taskquary.CTASK_ID = item.HID;
                            taskquary.CDATETIME_MODIFIED = DateTime.Now;
                            taskquary.CUSER_MODIFIED = CurrentUserName;
                            taskquary.CIPQC_CHECK_STATUS = obj.CheckStatus;
                            taskquary.CIPQC_CHECK_REMARK = taskquary.CIPQC_CHECK_REMARK ?? "" + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:({localuser.CDISPLAY_NAME})[{checkstatuszh}]{(string.IsNullOrWhiteSpace(obj.CheckRemark) ? $"{checkstatuszh}！" : obj.CheckRemark)}\n";
                            var checkcount = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_H_CHECK>(taskquary).ExecuteCommand();
                            if (checkcount != 1)
                            {
                                rst.Success = false;
                                rst.Content = "确认失败，操作已回滚！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            if (item.CreateTask == true)
                            {
                                var task = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().First(x => x.CID == item.HID);
                                if (task == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "找不到该点检任务！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                if (task.CTASK_STAND_TIME_E < DateTime.Now)
                                {
                                    rst.Success = true;
                                    rst.Content = "操作成功，但是任务点检时间已过，无法生成复检任务，请使用新任务点检";
                                    NDB.CommitTran();
                                    return rst;
                                }
                                //通过模板编号查询最新的模板ID
                                var dbtemp = NDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == task.CTEMP_NO).First();
                                if (dbtemp == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "模板已不存在，无法生成复检，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                //需要创建复检任务
                                TBL_EAM_EM_BY_INSPECTION_H newtask = new TBL_EAM_EM_BY_INSPECTION_H();
                                newtask.CTASK_NO = newtask.CID.ToString();
                                newtask.CBASE_TASK_NO = task.CBASE_TASK_NO;
                                newtask.CTASK_TYPE = "手动任务";
                                newtask.CTASK_TAG = task.CTASK_TAG;
                                newtask.CTASK_CREATED_TIME = DateTime.Now;
                                newtask.CTASK_STAND_TIME_S = task.CTASK_STAND_TIME_S;
                                newtask.CTASK_STAND_TIME_E = task.CTASK_STAND_TIME_E;
                                newtask.CWC_ID = task.CWC_ID;
                                newtask.CTEMP_ID = dbtemp.CID;
                                newtask.CTEMP_NO = dbtemp.CTEMP_NO;
                                newtask.CTEMP_NAME = dbtemp.CTEMP_NAME;
                                newtask.CRESULT = "复检待检";
                                newtask.CCHECK_STATUS = 0;
                                var dbitems = NDB.Queryable<TBL_EAM_EM_TEMPLATE_ITEMS>()
                                    .Where(x => x.CTEMP_ID == dbtemp.CID)
                                    .Select(x => new TBL_EAM_EM_BY_INSPECTION_D
                                    {
                                        CHID = newtask.CID,
                                        CTEMP_ID = newtask.CTEMP_ID,
                                        CITEM_ID = x.CID,
                                        CITEM_NO = x.CITEM_NO,
                                        CITEM_NAME = x.CITEM_NAME,
                                        CITEM_DESC = x.CITEM_DESC,
                                        CSEQ = x.CSEQ,
                                        CITEM_FREQ = x.CITEM_FREQ,
                                        CITEM_TAG = x.CITEM_TAG,
                                        CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                                        CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                                        CALARM_MAX = x.CALARM_MAX,
                                        CALARM_MIN = x.CALARM_MIN,
                                        CWARM_MAX = x.CWARM_MAX,
                                        CWARM_MIN = x.CWARM_MIN,
                                        CLIST_SOURCE = x.CLIST_SOURCE,
                                        CINPUT_TYPE = x.CINPUT_TYPE,
                                        CUNIT = x.CUNIT,
                                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                                        CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                                        CIS_MUST = x.CIS_MUST,
                                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                                        CIS_REGULAR = x.CIS_REGULAR,
                                        CREGULAR = x.CREGULAR,
                                        CREGULAR_TIPS = x.CREGULAR_TIPS,
                                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                                        CSERVICE = x.CSERVICE,
                                    }).ToList();
                                var nhinsert = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_H>(newtask).ExecuteCommand();
                                if (nhinsert != 1)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检任务插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                var ndinsert = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_D>(dbitems).ExecuteCommand();
                                if (ndinsert != dbitems.Count)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检项目插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                            }
                        }
                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = $"确认完成！{(obj.HidArr.Where(x => x.CreateTask == true).Any() ? $"新增{obj.HidArr.Where(x => x.CreateTask == true).Count()}个复检任务！" : "")}";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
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
        /// 获取待工艺确认列表
        /// </summary>		
        /// <param name="Result"></param>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="TempName"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="Classes"></param>
        /// <param name="UserName"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetGyNoCheckTaskLog(string Result, string ProcessName, string WcName, string TempName, string StartTime, string EndTime, string UserName, int pageIndex, int pageSize, string Classes, string checkName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                //using (var NDB = await DBProvider.MainDB)
                //{
                DateTime dts = Convert.ToDateTime(StartTime);
                DateTime dte = Convert.ToDateTime(EndTime).AddDays(1);

                var hdatas = await DBProvider.MainDB.Queryable<VM_EAM_BY_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK, TBL_EAM_EM_TEMPLATE, TBL_BD_FUNC_FOUR_CONF>((a, b, d, e, f, g) => new object[]
                 {
                        JoinType.Inner,a.CWC_ID == b.CID,JoinType.Inner,b.CPARENT==d.CID,JoinType.Left,a.CID==e.CTASK_ID,
                        JoinType.Inner,a.CTEMP_NO==f.CTEMP_NO,JoinType.Inner, d.CWC_NAME==g.WORKSHOP_NAME
                 }).With(SqlWith.NoLock)
                    .Where((a, b, d, e, f, g) => (a.CSTATE == "A" && (a.CTASK_STATUS == 1 || a.CTASK_STATUS == 3 || a.CTASK_STATUS == 4) && a.CCHECK_STATUS == 1 && e.CTASK_ID == null && f.CNEED_GY_CONFIRM == 1 && g.CENGINEER_GY_NO == UserName &&
                            (
                             (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S < SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
                            )
                            && (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
                            && (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
                            && (SqlFunc.IsNullOrEmpty(checkName) || (SqlFunc.IsNull(a.CEMPOLYEE_NAME, "")).Contains(checkName))
                            )
                            )
                    //.Where((a, b, d, e, f, g) => a.C_TASK_HOUR >= 8 && a.C_TASK_HOUR < 20)
                    .WhereIF(Classes != "" && Classes == "1", (a, b, d) => a.CTASK_TAG.Contains("第1次"))//只查询第一班次
                    .WhereIF((Result != ""), (a, b, d, e, f, g) => a.CRESULT == Result)
                    .WhereIF((ProcessName != ""), (a, b, d, e, f, g) => d.CWC_NO == ProcessName)
                    .OrderBy((a, b, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, d, e, f, g) => new TBL_EAM_EM_BY_INSPECTION_H
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,
                        CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未配置车间"),
                        CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未配置车间"),
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
                var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                var taskstatus = toolinstance.GetTaskStatusList();
                var checkstatus = toolinstance.GetCheckStatusList();
                foreach (var item in hdatas)
                {
                    item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                    item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                }
                rst.Datas = hdatas;
                rst.Success = true;
                //rst.Content = $"【{hdatas.Count}/{totalcounts}】";
                rst.TotalRows = totalCount;
                //  }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
		/// 提交工艺点检确认接口
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		[HttpPost]
        public FunctionResult GyInspectionCheck(CHEKCK_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }

                        var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                        var checkstates = toolinstance.GetCheckStatusList();
                        var checkstatuszh = toolinstance.GetCheckStatusZH(obj.CheckStatus, checkstates);
                        foreach (var item in obj.HidArr)
                        {
                            var taskquary1 = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK>()
                            .Where((a) => a.CTASK_ID == item.HID && a.CENGINEERING_CHECK_STATUS == 0)
                            .ToList();
                            if (taskquary1.Any())
                            {
                                rst.Success = false;
                                rst.Content = "记录已被确认，请勿重复确认，请刷新数据检查！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            var taskquary = new TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK();
                            taskquary.CTASK_ID = item.HID;
                            taskquary.CDATETIME_MODIFIED = DateTime.Now;
                            taskquary.CUSER_MODIFIED = CurrentUserName;
                            taskquary.CENGINEERING_CHECK_STATUS = obj.CheckStatus;
                            taskquary.CENGINEERING_CHECK_REMARK = taskquary.CENGINEERING_CHECK_REMARK ?? "" + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:({localuser.CDISPLAY_NAME})[{checkstatuszh}]{(string.IsNullOrWhiteSpace(obj.CheckRemark) ? $"{checkstatuszh}！" : obj.CheckRemark)}\n";
                            var checkcount = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK>(taskquary).ExecuteCommand();
                            if (checkcount != 1)
                            {
                                rst.Success = false;
                                rst.Content = "确认失败，操作已回滚！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            if (item.CreateTask == true)
                            {
                                var task = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().First(x => x.CID == item.HID);
                                if (task == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "找不到该点检任务！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                if (task.CTASK_STAND_TIME_E < DateTime.Now)
                                {
                                    rst.Success = true;
                                    rst.Content = "操作成功，但是任务点检时间已过，无法生成复检任务，请使用新任务点检";
                                    NDB.CommitTran();
                                    return rst;
                                }
                                //通过模板编号查询最新的模板ID
                                var dbtemp = NDB.Queryable<TBL_EAM_EM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == task.CTEMP_NO).First();
                                if (dbtemp == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "模板已不存在，无法生成复检，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                //需要创建复检任务
                                TBL_EAM_EM_BY_INSPECTION_H newtask = new TBL_EAM_EM_BY_INSPECTION_H();
                                newtask.CTASK_NO = newtask.CID.ToString();
                                newtask.CBASE_TASK_NO = task.CBASE_TASK_NO;
                                newtask.CTASK_TYPE = "手动任务";
                                newtask.CTASK_TAG = task.CTASK_TAG;
                                newtask.CTASK_CREATED_TIME = DateTime.Now;
                                newtask.CTASK_STAND_TIME_S = task.CTASK_STAND_TIME_S;
                                newtask.CTASK_STAND_TIME_E = task.CTASK_STAND_TIME_E;
                                newtask.CWC_ID = task.CWC_ID;
                                newtask.CTEMP_ID = dbtemp.CID;
                                newtask.CTEMP_NO = dbtemp.CTEMP_NO;
                                newtask.CTEMP_NAME = dbtemp.CTEMP_NAME;
                                newtask.CRESULT = "复检待检";
                                newtask.CCHECK_STATUS = 0;
                                var dbitems = NDB.Queryable<TBL_EAM_EM_TEMPLATE_ITEMS>()
                                    .Where(x => x.CTEMP_ID == dbtemp.CID)
                                    .Select(x => new TBL_EAM_EM_BY_INSPECTION_D
                                    {
                                        CHID = newtask.CID,
                                        CTEMP_ID = newtask.CTEMP_ID,
                                        CITEM_ID = x.CID,
                                        CITEM_NO = x.CITEM_NO,
                                        CITEM_NAME = x.CITEM_NAME,
                                        CITEM_DESC = x.CITEM_DESC,
                                        CSEQ = x.CSEQ,
                                        CITEM_FREQ = x.CITEM_FREQ,
                                        CITEM_TAG = x.CITEM_TAG,
                                        CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                                        CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                                        CALARM_MAX = x.CALARM_MAX,
                                        CALARM_MIN = x.CALARM_MIN,
                                        CWARM_MAX = x.CWARM_MAX,
                                        CWARM_MIN = x.CWARM_MIN,
                                        CLIST_SOURCE = x.CLIST_SOURCE,
                                        CINPUT_TYPE = x.CINPUT_TYPE,
                                        CUNIT = x.CUNIT,
                                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                                        CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                                        CIS_MUST = x.CIS_MUST,
                                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                                        CIS_REGULAR = x.CIS_REGULAR,
                                        CREGULAR = x.CREGULAR,
                                        CREGULAR_TIPS = x.CREGULAR_TIPS,
                                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                                        CSERVICE = x.CSERVICE,
                                    }).ToList();
                                var nhinsert = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_H>(newtask).ExecuteCommand();
                                if (nhinsert != 1)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检任务插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                var ndinsert = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_D>(dbitems).ExecuteCommand();
                                if (ndinsert != dbitems.Count)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检项目插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                            }
                        }
                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = $"确认完成！{(obj.HidArr.Where(x => x.CreateTask == true).Any() ? $"新增{obj.HidArr.Where(x => x.CreateTask == true).Count()}个复检任务！" : "")}";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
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
