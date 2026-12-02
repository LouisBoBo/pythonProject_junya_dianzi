using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.TPM.PointInspection.DTO;
using CI.Server.Plugins.TPM.PointInspection.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Nest;
using NetTaste;
using Newtonsoft.Json;
using NPOI.Util;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Ocsp;
using Spire.Doc.Interface;
using SqlSugar;
using System.Data;
using Yitter.IdGenerator;


namespace CI.Server.Plugins.TPM.PointInspection
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionLogController : BaseRepository<TBL_EAM_PM_INSPECTION_H>
    {
        public InspectionLogController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        public class INSPEC_GETLOG : TimeSpanBaseObj
        {
            private string _ProcessName = "";
            public string ProcessName
            {
                get
                {
                    return _ProcessName;
                }
                set
                {
                    if (_ProcessName != value)
                    {
                        _ProcessName = value;
                    }
                }
            }
            private string _WCName = "";
            public string WCName
            {
                get
                {
                    return _WCName;
                }
                set
                {
                    if (_WCName != value)
                    {
                        _WCName = value;
                    }
                }
            }
            private string _templateType = "";
            public string templateType
            {
                get
                {
                    return _templateType;
                }
                set
                {
                    if (_templateType != value)
                    {
                        _templateType = value;
                    }
                }
            }


            private string _CEMPOLYEE_NAME = "";
            public string CEMPOLYEE_NAME
            {
                get
                {
                    return _CEMPOLYEE_NAME;
                }
                set
                {
                    if (_CEMPOLYEE_NAME != value)
                    {
                        _CEMPOLYEE_NAME = value;
                    }
                }
            }

            //设备的父级，在现实中就是设备所在的车间
            private string _Parent_Wc_No = "";
            public string Parent_Wc_No
            {
                get
                {
                    return _Parent_Wc_No;
                }
                set
                {
                    if (_Parent_Wc_No != value)
                    {
                        _Parent_Wc_No = value;
                    }
                }
            }

            private Int32 _taskStatus = 0;
            public Int32 taskStatus
            {
                get
                {
                    return _taskStatus;
                }
                set
                {
                    if (_taskStatus != value)
                    {
                        _taskStatus = value;
                    }
                }
            }

            private string _result = "";
            public string result
            {
                get
                {
                    return _result;
                }
                set
                {
                    if (_result != value)
                    {
                        _result = value;
                    }
                }
            }
        }
        /// <summary>
        /// 点检任务查询
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult GetLog(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    int totalNumber = 0;
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                        .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                        .LeftJoin<TBL_BD_PROCESS>((a, b, c) => b.CPROCESS_ID == c.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, c, d) => b.CPARENT == d.CID)
                        .LeftJoin<TBL_SYS_USER>((a, b, c, d, e) => a.CCHECK_USER == e.CUSER_NAME)
                        .LeftJoin<TBL_EAM_PM_INSPECTION_H_CHECK>((a, b, c, d, e, f) => a.CID == f.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g) => f.CUSER_MODIFIED == g.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g, h) => a.CUSER_MODIFIED == h.CUSER_NAME)
                        .LeftJoin<TBL_EAM_PM_TEMPLATE>((a, b, c, d, e, f, g, h, t) => a.CTEMP_NO == t.CTEMP_NO)
                        .With(SqlWith.NoLock)
                        .Where((a, b, c, d, e, f, g, h) => a.CSTATE == "A" && (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(obj.StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(obj.EndTime, DateTime.Parse("9999-12-31")))
                        && ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(obj.WCName)) && ((SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(obj.ProcessName)))
                        .WhereIF(obj.taskStatus != -1, (a, b, c, d, e, f, g, h) => a.CTASK_STATUS == obj.taskStatus)
                        .WhereIF(obj.result != "", (a, b, c, d, e, f, g, h) => SqlFunc.IsNull(a.CRESULT, "") == obj.result)
                        .WhereIF(obj.Parent_Wc_No != "", (a, b, c, d, e, f, g, h) => SqlFunc.IsNull(d.CWC_NO, "") == obj.Parent_Wc_No)
                        .WhereIF(obj.templateType != "", (a, b, c, d, e, f, g, h, t) => SqlFunc.IsNull(t.CTEMPLATE_TYPE, "") == obj.templateType)
                        .OrderBy((a, b, c, d, e, f, g, h, t) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d, e, f, g, h, t) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未关联车间"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未关联车间"),
                            CCHECK_USER_NAME = e.CDISPLAY_NAME,
                            CIPQC_CHECK_TIME = f.CDATETIME_CREATED.ToString("yyyy-MM-dd HH:mm:ss"),
                            CIPQC_CHECK_USER_NAME = g.CDISPLAY_NAME,
                            CNO_PM_USER_NAME = a.CTASK_STATUS == 3 ? h.CDISPLAY_NAME : "",
                            CNO_PM_TIME = a.CTASK_STATUS == 3 ? a.CDATETIME_MODIFIED : null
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
                        item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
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

        [HttpPost]
        public FunctionResult GetLog_New(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    int totalcounts = 0;
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d) => new object[]
                     {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID
                     }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => (a.CSTATE == "A" &&
                                (
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(obj.StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(obj.EndTime, DateTime.Parse("9999-12-31")))
                                )
                                && ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(obj.WCName))
                                && ((SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(obj.ProcessName))
                                 && SqlFunc.IsNull(d.CWC_NO, "").Contains(obj.Parent_Wc_No))
                                )
                         .WhereIF((obj.Parent_Wc_No != ""), (a, b, c, d) => d.CWC_NO == obj.Parent_Wc_No)
                        .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未关联车间"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未关联车间")

                        })
                        .ToPageList(obj.PageIndex, obj.PageSize, ref totalcounts);
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    var reasonlist = toolinstance.GetUnExcuteReason();
                    foreach (var item in hdatas)
                    {
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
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
                    rst.TotalRows = totalcounts;
                    rst.Datas = hdatas;
                    rst.Success = true;
                    rst.Content = $"【{hdatas.Count}/{totalcounts}】";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetLog_APP(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    int totalcounts = 0;
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d) => new object[]
                    {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID
                    }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => (a.CSTATE == "A" && a.CTASK_STATUS > 0 &&
                                (
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(obj.StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(obj.EndTime, DateTime.Parse("9999-12-31")))
                                )
                                && ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(obj.WCName))
                                && ((SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(obj.ProcessName))
                                 //&& SqlFunc.IsNull(d.CWC_NO, "").Contains(obj.Parent_Wc_No)
                                 ))
                        .WhereIF(obj.Parent_Wc_No != "", (a, b, c, d) => SqlFunc.IsNull(d.CWC_NO, "") == (obj.Parent_Wc_No))
                        .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(d.CWC_NO, "尚未关联车间"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(d.CWC_NAME, "尚未关联车间")

                        })
                        .ToPageList(obj.PageIndex, obj.PageSize, ref totalcounts);
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    var reasonlist = toolinstance.GetUnExcuteReason();
                    foreach (var item in hdatas)
                    {
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetCheckStatusZH(item.CCHECK_STATUS, checkstatus);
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
                    rst.TotalRows = totalcounts;
                    rst.Datas = hdatas;
                    rst.Success = true;
                    rst.Content = $"【{hdatas.Count}/{totalcounts}】";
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
        /// 设备点检超时异常维护
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="parentWcNo"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetUnExecutedTasks(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string parentWcNo, int count)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d) => new object[]
                    {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID
                    }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => a.CSTATE == "A" && a.CTASK_STATUS == 2 && SqlFunc.IsNullOrEmpty(a.CREMARK) &&
                                a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(startTime, DateTime.Parse("1753-01-01")) && a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(endTime, DateTime.Parse("9999-12-31")))
                        .WhereIF(condition != "", (a, b, c, d) => (SqlFunc.IsNull(a.CTASK_NO, "") + SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(condition))
                        .WhereIF(parentWcNo != "", (a, b, c, d) => (SqlFunc.IsNull(d.CWC_NO, "") == parentWcNo))
                        .OrderBy((a, b, c, d) => d.CWC_NAME, OrderByType.Asc)
                        .OrderBy((a, b, c, d) => b.CWC_NAME, OrderByType.Asc)
                        .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWORKSHOP_NO = d.CWC_NO,
                            CWORKSHOP_NAME = d.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(c.CPROCESS_NO, "尚未配置工序"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(c.CPROCESS_NAME, "尚未配置工序"),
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

        public class SUBMIT_REMARK
        {
            public long CID
            {
                get; set;
            }

            public string CDEVICE_NO
            {
                get; set;
            }
            public string CREMARK
            {
                get; set;
            }

            public string CREAL_NAME { set; get; }
        }

        [HttpPost]
        public dynamic SubmitRemark(List<SUBMIT_REMARK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var item in list)
                {
                    if (string.IsNullOrEmpty(item.CREMARK))
                    {
                        throw new Exception("必须选择原因");
                    }

                    if (string.IsNullOrEmpty(item.CREAL_NAME))
                    {
                        throw new Exception("处理人不能为空");
                    }
                }
                //获取用户和时间
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    foreach (var item in list)
                    {
                        db.Updateable<TBL_EAM_PM_INSPECTION_H>().SetColumns(it => new TBL_EAM_PM_INSPECTION_H()
                        { CREMARK = item.CREMARK, CUSER_MODIFIED = user,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CINSPECTION_TIME = it.CTASK_STAND_TIME_S,
                            CTASK_STATUS = 3,
                            CEMPOLYEE_NAME = item.CREAL_NAME

                        }).Where(it => it.CID == item.CID).ExecuteCommand();
                    }
                }
                rst.Success = true;
                rst.Content = $"更新任务备注{list.Count}条！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        ///  设备停线，所有待检任务做停线处理
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
		[HttpPost]
        public dynamic StopDevice(SUBMIT_REMARK item)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                item.CREMARK = "UNUSED";

                if (string.IsNullOrEmpty(item.CREAL_NAME))
                {
                    throw new Exception("处理人不能为空");
                }
                //获取用户和时间
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;


                using (var db = DBProvider.MainDB)
                {
                    var deviceInfo = db.Queryable<TBL_BD_WC>().Where(p => p.CWC_NO.Equals(item.CDEVICE_NO))
                        .First();
                    if (deviceInfo == null)
                    {
                        throw new Exception($"设备编号：{item.CDEVICE_NO}不存在！");
                    }

                    //获取当前时间
                    DateTime now = DateTime.Now;
                    // 获取当天8:00和20:00的时间
                    DateTime dayShiftStart = now.Date.AddHours(8);   // 当天8:00
                    DateTime nightShiftStart = now.Date.AddHours(20); // 当天20:00
                    
                    if (dayShiftStart <= now && now < nightShiftStart)
                    {
                        //白班
                        db.Updateable<TBL_EAM_PM_INSPECTION_H>().SetColumns(it => new TBL_EAM_PM_INSPECTION_H()
                        {
                            CRESULT = "不执行",
                            CREMARK = item.CREMARK,
                            CUSER_MODIFIED = user,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CINSPECTION_TIME = it.CTASK_STAND_TIME_S,
                            CTASK_STATUS = 3,
                            CEMPOLYEE_NAME = item.CREAL_NAME,
                            CEMPOLYEE_NO = user
                        }).Where(it => it.CWC_ID == deviceInfo.CID
                        && (it.CTASK_STATUS == 0 || it.CTASK_STATUS == 2) // 只更新未录或超时的任务
                        && it.CTASK_TAG.Contains("次/班")
                        && it.CTASK_STAND_TIME_S >= DateTime.Today.AddHours(8)).ExecuteCommand();
                    }
                    else
                    {
                        //晚班
                        db.Updateable<TBL_EAM_PM_INSPECTION_H>().SetColumns(it => new TBL_EAM_PM_INSPECTION_H()
                        {
                            CRESULT = "不执行",
                            CREMARK = item.CREMARK,
                            CUSER_MODIFIED = user,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CINSPECTION_TIME = it.CTASK_STAND_TIME_S,
                            CTASK_STATUS = 3,
                            CEMPOLYEE_NAME = item.CREAL_NAME,
                            CEMPOLYEE_NO = user

                        }).Where(it => it.CWC_ID == deviceInfo.CID
                        && (it.CTASK_STATUS == 0 || it.CTASK_STATUS == 2) //只更新未录或超时的任务
                        && (it.CTASK_TAG.Contains("次/班")|| it.CTASK_TAG.Contains("次/天"))
                        && it.CTASK_STAND_TIME_S >= DateTime.Today.AddHours(8)).ExecuteCommand();
                    }

                    //db.Updateable<TBL_EAM_PM_INSPECTION_H>().SetColumns(it => new TBL_EAM_PM_INSPECTION_H()
                    //{
                    //    CRESULT = "不执行",
                    //    CREMARK = item.CREMARK,
                    //    CUSER_MODIFIED = user,
                    //    CDATETIME_MODIFIED = DateTime.Now,
                    //    CINSPECTION_TIME = it.CTASK_STAND_TIME_S,
                    //    CTASK_STATUS = 3,
                    //    CEMPOLYEE_NAME = item.CREAL_NAME,
                    //    CEMPOLYEE_NO = user

                    //}).Where(it => it.CWC_ID == deviceInfo.CID
                    //&& (it.CTASK_STATUS == 0 || it.CTASK_STATUS == 2) // 只更新未录或超时的任务
                    //&& it.CTASK_STAND_TIME_S >= DateTime.Today.AddHours(8))
                    //.ExecuteCommand();

                    //string sql = @$"update TBL_EAM_PM_INSPECTION_H set CUSER_MODIFIED='{user}',CDATETIME_MODIFIED=getdate(),
                    //       ION_TIME = CTASK_STAND_TIME_S,CTASK_STATUS = 3,CEMPOLYEE_NAME = '{item.CREAL_NAME}'
                    //       where CWC_ID= deviceInfo.CID and (CTASK_STATUS=0 or CTASK_STATUS=2) and CTASK_STAND_TIME_S>='{DateTime.Today.AddHours(8).ToString("yyyy-MM-dd")}'";
                }
                rst.Success = true;
                rst.Content = $"已处理！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        ///  设备开线
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic StartDevice(DeviceLineStartDTO item)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                //获取用户和时间
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;


                using (var db = DBProvider.MainDB)
                {
                    var deviceInfo = db.Queryable<TBL_BD_WC>().Where(p => p.CWC_NO.Equals(item.CDEVICE_NO))
                        .First();
                    if (deviceInfo == null)
                    {
                        throw new Exception($"设备编号：{item.CDEVICE_NO}不存在！");
                    }
                    var taskData = db.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(n => n.CTASK_STATUS == 3 && n.CTASK_STAND_TIME_E >= DateTime.Now&&n.CWC_ID== deviceInfo.CID).Select(n=>n.CID).ToList();
                    if (taskData.Count()>0)
                    {
                        db.Updateable<TBL_EAM_PM_INSPECTION_H>().SetColumns(it => new TBL_EAM_PM_INSPECTION_H()
                        {
                            CRESULT = "待检",
                            CREMARK = "",
                            CUSER_MODIFIED = user,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CINSPECTION_TIME = null,
                            CCHECK_STATUS = 0,//确认状态
                            CTASK_STATUS = 0,//任务状态
                            CCHECK_TIME = null,
                            CCHECK_REMARK="",
                            CEMPOLYEE_NAME = "",
                            CCHECK_USER="",
                            CCHECK_USER_NAME="",
                            CEMPOLYEE_NO = user
                        }).Where(it => taskData.Contains(it.CID))
                    .ExecuteCommand();
                    }
                    

                    //string sql = @$"update TBL_EAM_PM_INSPECTION_H set CUSER_MODIFIED='{user}',CDATETIME_MODIFIED=getdate(),
                    //       ION_TIME = CTASK_STAND_TIME_S,CTASK_STATUS = 3,CEMPOLYEE_NAME = '{item.CREAL_NAME}'
                    //       where CWC_ID= deviceInfo.CID and (CTASK_STATUS=0 or CTASK_STATUS=2) and CTASK_STAND_TIME_S>='{DateTime.Today.AddHours(8).ToString("yyyy-MM-dd")}'";
                }
                rst.Success = true;
                rst.Content = $"已处理！";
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

        [HttpPost]
        public FunctionResult GetLogDINFO(GETLOGDINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {

                    var Drstdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where((a) => a.CHID == obj.HID).ToList();
                    foreach (var item in Drstdatas)
                    {
                        var imglist = NDB.Queryable<TBL_EAM_PM_INSPECTION_FILE_MAP>().Where(x => x.CHID == obj.HID && x.CDID == item.CID)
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

        [HttpPost]
        public FunctionResult GetNoCheckLog(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    int totalcounts = 0;
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d) => new object[]
                    {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID
                    }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => (a.CSTATE == "A" && a.CTASK_STATUS == 1 && a.CCHECK_STATUS == 0
                                &&
                                (
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(obj.StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(obj.EndTime, DateTime.Parse("9999-12-31")))
                                )
                                //&& (SqlFunc.IsNullOrEmpty(module.Barcode) || a.CSCAN_BARCODE.Contains(module.Barcode))
                                //&& (SqlFunc.IsNullOrEmpty(module.ItemNO) || a.CITEM_NO.Contains(module.ItemNO))
                                && (SqlFunc.IsNullOrEmpty(obj.WCName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(obj.WCName))
                                && (SqlFunc.IsNullOrEmpty(obj.ProcessName) || (SqlFunc.IsNull(c.CPROCESS_NAME, "") + SqlFunc.IsNull(c.CPROCESS_NO, "")).Contains(obj.ProcessName))
                                 && d.CWC_NO.Contains(obj.Parent_Wc_No)
                                )
                                )
                        .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(c.CPROCESS_NO, "尚未配置工序"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(c.CPROCESS_NAME, "尚未配置工序"),
                        })
                        .ToPageList(obj.PageIndex, obj.PageSize, ref totalcounts);
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    foreach (var item in hdatas)
                    {
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                    }
                    rst.TotalRows = totalcounts;
                    rst.Datas = hdatas;
                    rst.Success = true;
                    rst.Content = $"【{hdatas.Count}/{totalcounts}】";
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
        public FunctionResult GetNoCheckTaskLog(string ProcessName, string WcName, string TempName, string StartTime, string EndTime, int pageIndex, int pageSize,string Classes)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                using (var NDB = DBProvider.MainDB)
                {
                    DateTime dts = Convert.ToDateTime(StartTime);
                    DateTime dte = Convert.ToDateTime(EndTime);
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC>((a, b, d) => new object[]
                     {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPARENT==d.CID
                     }).With(SqlWith.NoLock)
                        .Where((a, b, d) => (a.CSTATE == "A" && (a.CTASK_STATUS == 1 || a.CTASK_STATUS == 3 || a.CTASK_STATUS == 4)
                        && a.CCHECK_STATUS == 0  &&
                                (
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
                                )
                                && (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
                                && (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
                                )
                                )
                        .WhereIF(Classes != ""&& Classes=="1", (a, b, d) => a.CTASK_TAG.Contains("第1次"))//只查询第一班次
                        .WhereIF((ProcessName != ""), (a, b, d) => d.CWC_NO == ProcessName)
                        .OrderBy((a, b, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d) => new TBL_EAM_PM_INSPECTION_H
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
                            var taskquary = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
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
                            var checkcount = NDB.Updateable<TBL_EAM_PM_INSPECTION_H>(taskquary[0]).ExecuteCommand();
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
                                var dbtemp = NDB.Queryable<TBL_EAM_PM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == taskquary[0].CTEMP_NO).First();
                                if (dbtemp == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "模板已不存在，无法生成复检，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                //需要创建复检任务
                                TBL_EAM_PM_INSPECTION_H newtask = new TBL_EAM_PM_INSPECTION_H();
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
                                var dbitems = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>()
                                    .Where(x => x.CTEMP_ID == dbtemp.CID)
                                    .Select(x => new TBL_EAM_PM_INSPECTION_D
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
                                        CIS_SHOW_UPLOAD_IMG = x.CIS_SHOW_UPLOAD_IMG,
                                        CIS_MUST_UPLOAD_IMG = x.CIS_MUST_UPLOAD_IMG,
                                        CSERVICE = x.CSERVICE
                                    }).ToList();
                                var nhinsert = NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(newtask).ExecuteCommand();
                                if (nhinsert != 1)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检任务插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                var ndinsert = NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(dbitems).ExecuteCommand();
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
        /// 工艺点检确认完成
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult InspectionCheck_Process(CHEKCK_OBJ obj)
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
                            var taskquary = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                            .Where((a) => a.CID == item.HID && a.CGY_CHECK_STATUS == 0)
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
                            taskquary[0].CGY_CHECK_STATUS = obj.CheckStatus;
                            taskquary[0].CGY_CHECK_USER = CurrentUserName;
                            taskquary[0].CGY_CHECK_TIME = DateTime.Now;
                            taskquary[0].CGY_CHECK_REMARK = taskquary[0].CGY_CHECK_REMARK ?? ""
                                + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:" +
                                $"({localuser.CDISPLAY_NAME})[{checkstatuszh}]" +
                                $"{(string.IsNullOrWhiteSpace(obj.CheckRemark) ? $"{checkstatuszh}！" : obj.CheckRemark)}\n";
                            var checkcount = NDB.Updateable<TBL_EAM_PM_INSPECTION_H>(taskquary[0]).ExecuteCommand();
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
                                var dbtemp = NDB.Queryable<TBL_EAM_PM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == taskquary[0].CTEMP_NO).First();
                                if (dbtemp == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "模板已不存在，无法生成复检，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                //需要创建复检任务
                                TBL_EAM_PM_INSPECTION_H newtask = new TBL_EAM_PM_INSPECTION_H();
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
                                var dbitems = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>()
                                    .Where(x => x.CTEMP_ID == dbtemp.CID)
                                    .Select(x => new TBL_EAM_PM_INSPECTION_D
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
                                        CIS_SHOW_UPLOAD_IMG = x.CIS_SHOW_UPLOAD_IMG,
                                        CIS_MUST_UPLOAD_IMG = x.CIS_MUST_UPLOAD_IMG,
                                        CSERVICE = x.CSERVICE
                                    }).ToList();
                                var nhinsert = NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(newtask).ExecuteCommand();
                                if (nhinsert != 1)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检任务插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                var ndinsert = NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(dbitems).ExecuteCommand();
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
        /// 工艺点检确认查询
        /// </summary>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="TempName"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetNoCheckTaskLog_Process(string ProcessName, string WcName, string TempName, string StartTime, string EndTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                using (var NDB = DBProvider.MainDB)
                {
                    DateTime dts = Convert.ToDateTime(StartTime);
                    DateTime dte = Convert.ToDateTime(EndTime);
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_EAM_PM_TEMPLATE>((a, b, d, t) => new object[]
                     {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPARENT==d.CID,
                        JoinType.Inner, a.CTEMP_ID==t.CID&&t.CNEED_GY_CONFIRM==1
                     }).With(SqlWith.NoLock)
                        .Where((a, b, d) => (a.CSTATE == "A" && a.CTASK_STATUS == 1 && a.CGY_CHECK_STATUS == 0
                                &&
                                (
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
                                )
                                && (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
                                && (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
                                )
                                )
                        .WhereIF((ProcessName != ""), (a, b, d) => d.CWC_NO == ProcessName)
                        .OrderBy((a, b, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d) => new TBL_EAM_PM_INSPECTION_H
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

        #region IPQC点检确认，只针对骏亚电子和鼎泰

        /// <summary>
        /// 获取白班待品质确认列表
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
        public async Task<FunctionResult> GetNoIpqcCheckTaskLogByShiftA(string Result, string ProcessName, string WcName, string TempName, string StartTime, string EndTime, string UserName, int pageIndex, int pageSize, string Classes,string checkName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                //using (var NDB = await DBProvider.MainDB)
                //{
                DateTime dts = Convert.ToDateTime(StartTime);
                DateTime dte = Convert.ToDateTime(EndTime).AddDays(1);

                

                var hdatas = await DBProvider.MainDB.Queryable<VM_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_EAM_PM_INSPECTION_H_CHECK, TBL_EAM_PM_TEMPLATE, TBL_BD_FUNC_FOUR_CONF>((a, b, d, e, f, g) => new object[]
                 {
                        JoinType.Inner,a.CWC_ID == b.CID,JoinType.Inner,b.CPARENT==d.CID,JoinType.Left,a.CID==e.CTASK_ID,
                        JoinType.Inner,a.CTEMP_NO==f.CTEMP_NO,JoinType.Inner, d.CWC_NAME==g.WORKSHOP_NAME
                 }).With(SqlWith.NoLock)
                    .Where((a, b, d, e, f, g) => (a.CSTATE == "A" && (a.CTASK_STATUS == 1 || a.CTASK_STATUS == 3 || a.CTASK_STATUS == 4) && a.CCHECK_STATUS == 1 && e.CTASK_ID == null && f.CNEED_PZ_CONFIRM == 1 && g.CENGINEER_PZ_NO == UserName&&
                            (
                             (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S < SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
                            )
                            && (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
                            && (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
                            && (SqlFunc.IsNullOrEmpty(checkName) || (SqlFunc.IsNull(a.CEMPOLYEE_NAME, "")).Contains(checkName))
                            )
                            )
					.Where((a, b, d, e, f, g) => a.C_TASK_HOUR >= 8 && a.C_TASK_HOUR<20)
                    .WhereIF(Classes != "" && Classes == "1", (a, b, d) => a.CTASK_TAG.Contains("第1次"))//只查询第一班次
                    .WhereIF((Result != ""), (a, b, d, e, f, g) => a.CRESULT == Result)
                    .WhereIF((ProcessName != ""), (a, b, d, e, f, g) => d.CWC_NO == ProcessName)
                    .OrderBy((a, b, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, d, e, f, g) => new TBL_EAM_PM_INSPECTION_H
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
        /// 获取晚班待品质确认列表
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
		public async Task<FunctionResult> GetNoIpqcCheckTaskLogByShiftB(string Result, string ProcessName, string WcName, string TempName, string StartTime, string EndTime, string UserName, int pageIndex, int pageSize, string Classes)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				RefAsync<int> totalCount = new RefAsync<int>();

				//using (var NDB = await DBProvider.MainDB)
				//{
				DateTime dts = Convert.ToDateTime(StartTime);
				DateTime dte = Convert.ToDateTime(EndTime).AddDays(1);



				var hdatas = await DBProvider.MainDB.Queryable<VM_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_EAM_PM_INSPECTION_H_CHECK, TBL_EAM_PM_TEMPLATE>((a, b, d, e, f) => new object[]
				 {
						JoinType.Inner,a.CWC_ID == b.CID,JoinType.Inner,b.CPARENT==d.CID,JoinType.Left,a.CID==e.CTASK_ID,
						JoinType.Inner,a.CTEMP_NO==f.CTEMP_NO
				 }).With(SqlWith.NoLock)
					.Where((a, b, d, e, f) => (a.CSTATE == "A" && (a.CTASK_STATUS == 1 || a.CTASK_STATUS == 3 || a.CTASK_STATUS == 4) && a.CCHECK_STATUS == 1 && e.CTASK_ID == null
					&& f.CNEED_PZ_CONFIRM == 1 
							&&
							(
							 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(dts, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S < SqlFunc.IsNull(dte, DateTime.Parse("9999-12-31")))
							)
							&& (SqlFunc.IsNullOrEmpty(WcName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(WcName))
							&& (SqlFunc.IsNullOrEmpty(TempName) || (SqlFunc.IsNull(a.CTEMP_NAME, "")).Contains(TempName))
						  // && (SqlFunc.IsNullOrEmpty(UserName) || (SqlFunc.IsNull(a.CEMPOLYEE_NAME, "")).Contains(UserName))
							)
							)
				
					.Where((a, b, d, e, f) => a.C_TASK_HOUR < 8 || a.C_TASK_HOUR >= 20)
                    .WhereIF(Classes != "" && Classes == "1", (a, b, d) => a.CTASK_TAG.Contains("第1次"))//只查询第一班次
                    .WhereIF((Result != ""), (a, b, d, e, f) => a.CRESULT == Result)
					.WhereIF((ProcessName != ""), (a, b, d, e, f) => d.CWC_NO == ProcessName)
					.OrderBy((a, b, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
					.Select((a, b, d, e, f) => new TBL_EAM_PM_INSPECTION_H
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
                            var taskquary1 = NDB.Queryable<TBL_EAM_PM_INSPECTION_H_CHECK>()
                            .Where((a) => a.CTASK_ID == item.HID && a.CIPQC_CHECK_STATUS == 0)
                            .ToList();
                            if (taskquary1.Any())
                            {
                                rst.Success = false;
                                rst.Content = "记录已被确认，请勿重复确认，请刷新数据检查！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            var taskquary = new TBL_EAM_PM_INSPECTION_H_CHECK();
                            taskquary.CTASK_ID = item.HID;
                            taskquary.CDATETIME_MODIFIED = DateTime.Now;
                            taskquary.CUSER_MODIFIED = CurrentUserName;
                            taskquary.CIPQC_CHECK_STATUS = obj.CheckStatus;
                            taskquary.CIPQC_CHECK_REMARK = taskquary.CIPQC_CHECK_REMARK ?? "" + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:({localuser.CDISPLAY_NAME})[{checkstatuszh}]{(string.IsNullOrWhiteSpace(obj.CheckRemark) ? $"{checkstatuszh}！" : obj.CheckRemark)}\n";
                            var checkcount = NDB.Insertable<TBL_EAM_PM_INSPECTION_H_CHECK>(taskquary).ExecuteCommand();
                            if (checkcount != 1)
                            {
                                rst.Success = false;
                                rst.Content = "确认失败，操作已回滚！";
                                NDB.RollbackTran();
                                return rst;
                            }
                            if (item.CreateTask == true)
                            {
                                var task = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>().First(x => x.CID == item.HID);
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
                                var dbtemp = NDB.Queryable<TBL_EAM_PM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == task.CTEMP_NO).First();
                                if (dbtemp == null)
                                {
                                    rst.Success = false;
                                    rst.Content = "模板已不存在，无法生成复检，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                //需要创建复检任务
                                TBL_EAM_PM_INSPECTION_H newtask = new TBL_EAM_PM_INSPECTION_H();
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
                                var dbitems = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>()
                                    .Where(x => x.CTEMP_ID == dbtemp.CID)
                                    .Select(x => new TBL_EAM_PM_INSPECTION_D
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
                                        CIS_SHOW_UPLOAD_IMG = x.CIS_SHOW_UPLOAD_IMG,
                                        CIS_MUST_UPLOAD_IMG = x.CIS_MUST_UPLOAD_IMG,
                                        CSERVICE = x.CSERVICE
                                    }).ToList();
                                var nhinsert = NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(newtask).ExecuteCommand();
                                if (nhinsert != 1)
                                {
                                    rst.Success = false;
                                    rst.Content = "复检任务插入失败，操作已回滚！";
                                    NDB.RollbackTran();
                                    return rst;
                                }
                                var ndinsert = NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(dbitems).ExecuteCommand();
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
        /// 查询点检任务（只针对骏亚电子）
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
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                        .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, d) => b.CPARENT == d.CID)
                        .LeftJoin<TBL_EAM_PM_INSPECTION_H_CHECK>((a, b, d, e) => a.CID == e.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f) => a.CCHECK_USER == f.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f, g) => e.CUSER_MODIFIED == g.CUSER_NAME)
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

                        .OrderBy((a, b, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d, e, f, g) => new TBL_EAM_PM_INSPECTION_H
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
                            Minute = SqlFunc.IF(SqlFunc.DateDiff(DateType.Minute, Convert.ToDateTime(a.CTASK_STAND_TIME_S), DateTime.Now) >= 60).Return(1).End(0)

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

        #endregion
        /// <summary>
        /// 获取待点检的任务
        /// </summary>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="taskStatus"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetunfinishedList(DateTime StartTime,DateTime EndTime,int taskStatus)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    var hdatas = await NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                        .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                        .LeftJoin<TBL_BD_WC>((a, b, d) => b.CPARENT == d.CID)
                        .LeftJoin<TBL_EAM_PM_INSPECTION_H_CHECK>((a, b, d, e) => a.CID == e.CTASK_ID)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f) => a.CCHECK_USER == f.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, d, e, f, g) => e.CUSER_MODIFIED == g.CUSER_NAME)
                        .With(SqlWith.NoLock)
                        .Where((a, b, d, e, f, g) => a.CSTATE == "A" &&
                                 (a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(StartTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_S <= SqlFunc.IsNull(EndTime, DateTime.Parse("9999-12-31")))
                                 && a.CTASK_STATUS == taskStatus
                                 )
                        .OrderBy((a, b, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, d, e, f, g) => new TBL_EAM_PM_INSPECTION_H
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
        /// 抽检历史记录
        /// </summary>
        [HttpPost]
        public FunctionResult GetAlreadyInspectionLog(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    int totalcounts = 0;
                    var hdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d) => new object[]
                    {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID
                    }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => (a.CSTATE == "A" && a.CTASK_STATUS > 0 &&
                                (
                                 (a.CDATETIME_MODIFIED >= SqlFunc.IsNull(obj.StartTime, DateTime.Parse("1753-01-01"))) && (a.CDATETIME_CREATED <= SqlFunc.IsNull(obj.EndTime, DateTime.Parse("9999-12-31")))
                                )
                                && (SqlFunc.IsNullOrEmpty(obj.WCName) || (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(obj.WCName))
                                && (SqlFunc.IsNullOrEmpty(obj.ProcessName) || (SqlFunc.IsNull(c.CPROCESS_NAME, "") + SqlFunc.IsNull(c.CPROCESS_NO, "")).Contains(obj.ProcessName))
                                && d.CWC_NO.Contains(obj.Parent_Wc_No)
                                )
                                )
                        .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(c.CPROCESS_NO, "尚未配置工序"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(c.CPROCESS_NAME, "尚未配置工序")

                        })
                        .ToPageList(obj.PageIndex, obj.PageSize, ref totalcounts);
                    var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                    var taskstatus = toolinstance.GetTaskStatusList();
                    var checkstatus = toolinstance.GetCheckStatusList();
                    var reasonlist = toolinstance.GetUnExcuteReason();
                    foreach (var item in hdatas)
                    {
                        item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                        item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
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
                    rst.TotalRows = totalcounts;
                    rst.Datas = hdatas;
                    rst.Success = true;
                    rst.Content = $"【{hdatas.Count}/{totalcounts}】";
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
        /// 抽检历史记录详情
        /// </summary>
        [HttpPost]
        public FunctionResult GetAlreadyInspectionLogDtl(GETLOGDINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {

                    var Drstdatas = NDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where((a) => a.CHID == obj.HID)
                        .ToList();
                    foreach (var item in Drstdatas)
                    {
                        var imglist = NDB.Queryable<TBL_EAM_PM_INSPECTION_FILE_MAP>().Where(x => x.CHID == obj.HID && x.CDID == item.CID)
                            .ToList();
                        item.FileLists = imglist;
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
        /// 设备点检任务查询导出
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic GetExportDatas(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_PM_INSPECTION_LOG_IMPORT] '{obj.ProcessName}','{obj.WCName}','{obj.Parent_Wc_No}','{obj.StartTime}','{obj.EndTime}','{obj.taskStatus}','{obj.result}'");
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 设备点检任务查询导出
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic GetExportDatas2(INSPEC_GETLOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_PM_INSPECTION_LOG_IMPORT] '{obj.ProcessName}','{obj.WCName}','{obj.Parent_Wc_No}','{obj.StartTime}','{obj.EndTime}','{obj.taskStatus}','{obj.result}','{obj.templateType}'");
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        [HttpGet]
        public dynamic GetUnExecutedTasksReason(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string parentWcNo, int count)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d) => new object[]
                     {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID
                     }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => (a.CSTATE == "A" && a.CTASK_STATUS == 2 &&
                                ((a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(startTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_E <= SqlFunc.IsNull(endTime, DateTime.Parse("9999-12-31"))))
                                && (SqlFunc.IsNull(a.CTASK_NO, "") + SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(condition) && SqlFunc.IsNull(d.CWC_NO, "").Contains(parentWcNo))
                                && SqlFunc.IsNullOrEmpty(a.CREMARK))
                        .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(c.CPROCESS_NO, "尚未配置工序"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(c.CPROCESS_NAME, "尚未配置工序"),
                        })
                        .ToPageList(pageIndex, pageSize, ref count);
                var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                var taskstatus = toolinstance.GetTaskStatusList();
                var checkstatus = toolinstance.GetCheckStatusList();
                var reasonlist = toolinstance.GetUnExcuteReason();
                foreach (var item in datas)
                {
                    item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                    item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                    var reason = reasonlist.FirstOrDefault(x => x.Key == item.CREMARK);
                    //如果reason不为空，
                    if (reason != null)
                    {
                        item.CREMARK_ZH = reason.Value;
                    }
                    else
                    {
                        item.CREMARK_ZH = item.CREMARK;
                    }
                }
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
        /// 获取任务维护列表
        /// </summary>
        /// <param name="parentWcNo">车间</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetTaskGroupList(string parentWcNo, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_SYS_DICTIONARY>();

                exp.And((a, b, c, d) => a.CSTATE == "A" && d.CDIC_CODE == "WORKSHOP" && a.CTASK_STAND_TIME_S >= startTime && a.CTASK_STAND_TIME_E <= endTime);

                if (!string.IsNullOrWhiteSpace(parentWcNo))
                {
                    exp.And((a, b, c, d) => SqlFunc.IsNull(c.CWC_NO, "").Contains(parentWcNo));
                }

                var parameters = new List<SugarParameter>
                {
                    new SugarParameter("WcName", parentWcNo),
                    new SugarParameter("StartTime", startTime),
                    new SugarParameter("EndTime", endTime),
                    new SugarParameter("PageIndex", pageIndex),
                    new SugarParameter("PageSize", pageSize),
                    new SugarParameter("TotalNumber", 0, true)
                };

                var dataTable = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_PM_POINTINSPECTION_GROUP_TASK", parameters);

                if (dataTable != null)
                {
                    var parameter = parameters.Find(t => t.Direction == ParameterDirection.Output && t.ParameterName == "TotalNumber");
                    if (parameter != null)
                    {
                        rst.TotalRows = Convert.ToInt32(parameter.Value);
                    }
                    else
                    {
                        rst.TotalRows = dataTable.Rows.Count;
                    }
                }

                rst.Datas = dataTable;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取维护明细
        /// </summary>
        /// <param name="wcId"></param>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMaintDetails(long wcId, string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_SYS_USER>();

                exp.And((a, b, c, d) => a.CSTATE == "A" && b.CPARENT == wcId && (a.CTASK_STATUS == 3 || (a.CTASK_STATUS == 2 && !SqlFunc.IsNullOrEmpty(a.CREMARK))));

                if (!string.IsNullOrWhiteSpace(condition))
                {
                    exp.And((a, b, c, d) => (SqlFunc.IsNull(a.CTASK_NO, "") + SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(condition));
                }
                exp.And((a, b, c, d) => a.CTASK_STAND_TIME_S >= startTime && a.CTASK_STAND_TIME_S < endTime);

                RefAsync<int> count = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                    .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => b.CPARENT == c.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d) => a.CUSER_MODIFIED == d.CUSER_NAME)
                    .With(SqlWith.NoLock)
                    .Where(exp.ToExpression())
                    .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,//
                        CWC_PROCESS_NO = c.CWC_NO,
                        CWC_PROCESS_NAME = c.CWC_NAME,
                        CDISPLAY_NAME = SqlFunc.IIF(a.CCHECK_STATUS > 0, d.CDISPLAY_NAME, ""),
                        CIS_REPEAT_INSPECT = SqlFunc.IIF(a.CBASE_TASK_NO != a.CTASK_NO, "Y", "N"),
                        //CCHECK_TIME = SqlFunc.IIF(a.CCHECK_STATUS == 0, "", SqlFunc.ToString(a.CDATETIME_MODIFIED))
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, count);

                var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                var taskstatus = toolinstance.GetTaskStatusList();
                var checkstatus = toolinstance.GetCheckStatusList();
                var reasonlist = toolinstance.GetUnExcuteReason();
                foreach (var item in datas)
                {
                    item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                    item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                    var reason = reasonlist.FirstOrDefault(x => x.Key == item.CREMARK);
                    item.CREMARK_ZH = reason != null ? reason.Value : item.CREMARK;
                }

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
        /// 获取任务维护明细列表
        /// </summary>
        /// <param name="wcId">车间ID</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="condition">关键字查询</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetExecutedTaskList(long wcId, string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC, TBL_SYS_USER>();

                exp.And((a, b, c, d) => a.CSTATE == "A" && b.CPARENT == wcId);

                if (!string.IsNullOrWhiteSpace(condition))
                {
                    exp.And((a, b, c, d) => (SqlFunc.IsNull(a.CTASK_NO, "") + SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(condition));
                }
                exp.And((a, b, c, d) => a.CTASK_STAND_TIME_S >= startTime && a.CTASK_STAND_TIME_S < endTime);

                RefAsync<int> count = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                    .LeftJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => b.CPARENT == c.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d) => a.CUSER_MODIFIED == d.CUSER_NAME)
                    .With(SqlWith.NoLock)
                    .Where(exp.ToExpression())
                    .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d) => new TBL_EAM_PM_INSPECTION_H
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,//
                        CWC_PROCESS_NO = c.CWC_NO,
                        CWC_PROCESS_NAME = c.CWC_NAME,
                        CDISPLAY_NAME = SqlFunc.IIF(a.CCHECK_STATUS > 0, d.CDISPLAY_NAME, ""),
                        CIS_REPEAT_INSPECT = SqlFunc.IIF(a.CBASE_TASK_NO != a.CTASK_NO, "Y", "N"),
                        //CCHECK_TIME = SqlFunc.IIF(a.CCHECK_STATUS == 0, "", SqlFunc.ToString(a.CDATETIME_MODIFIED))
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, count);

                var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                var taskstatus = toolinstance.GetTaskStatusList();
                var checkstatus = toolinstance.GetCheckStatusList();
                var reasonlist = toolinstance.GetUnExcuteReason();
                foreach (var item in datas)
                {
                    item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                    item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
                    var reason = reasonlist.FirstOrDefault(x => x.Key == item.CREMARK);
                    item.CREMARK_ZH = reason != null ? reason.Value : item.CREMARK;
                }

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
        /// 异常维护报表
        /// </summary>
        [HttpGet]
        public dynamic GetUnExecutedReport(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string parentWcNo, int count)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_PROCESS, TBL_BD_WC, TBL_SYS_USER>((a, b, c, d, e) => new object[]
                      {
                        JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,b.CPROCESS_ID == c.CID,JoinType.Left,b.CPARENT==d.CID,
                        JoinType.Left, a.CUSER_MODIFIED == e.CUSER_NAME
                      }).With(SqlWith.NoLock)
                        .Where((a, b, c, d) => (a.CSTATE == "A" && a.CTASK_STATUS == 2 &&
                                ((a.CTASK_STAND_TIME_S >= SqlFunc.IsNull(startTime, DateTime.Parse("1753-01-01"))) && (a.CTASK_STAND_TIME_E <= SqlFunc.IsNull(endTime, DateTime.Parse("9999-12-31"))))
                                && (SqlFunc.IsNull(a.CTASK_NO, "") + SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(condition) && SqlFunc.IsNull(d.CWC_NO, "").Contains(parentWcNo))
                                 && a.CREMARK != "")
                        .OrderBy((a, b, c, d, e) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d, e) => new TBL_EAM_PM_INSPECTION_H
                        {
                            //CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CID = a.CID,
                            CTEMP_NO = a.CTEMP_NO,
                            CTEMP_NAME = a.CTEMP_NAME,
                            CTASK_TAG = a.CTASK_TAG,
                            CTASK_STAND_TIME_S = a.CTASK_STAND_TIME_S,
                            CTASK_STAND_TIME_E = a.CTASK_STAND_TIME_E,
                            CUSER_MODIFIED = e.CDISPLAY_NAME,
                            CDATETIME_MODIFIED = a.CDATETIME_MODIFIED,
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CWC_PROCESS_NO = SqlFunc.IsNull(c.CPROCESS_NO, "尚未配置工序"),
                            CWC_PROCESS_NAME = SqlFunc.IsNull(c.CPROCESS_NAME, "尚未配置工序"),
                            //CUSER_MODIFIED = e.CDISPLAY_NAME,
                        })
                        .ToPageList(pageIndex, pageSize, ref count);
                var toolinstance = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                var taskstatus = toolinstance.GetTaskStatusList();
                var checkstatus = toolinstance.GetCheckStatusList();
                var reasonlist = toolinstance.GetUnExcuteReason();
                foreach (var item in datas)
                {
                    item.CTASK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CTASK_STATUS, taskstatus);
                    item.CCHECK_STATUS_ZH = toolinstance.GetTaskStatusZH(item.CCHECK_STATUS, checkstatus);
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
        /// 获取待检任务
        /// </summary>
        [HttpGet]
        public dynamic GetWaitingTasks(string templateName, string parentWcNo, string condition, int pageIndex, int pageSize, DateTime startTime, DateTime endTime)
        {
            int count = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB
                    .Queryable<Half_Time_UnCheck>()
                    .With(SqlWith.NoLock)
                    .Where(x => x.CTEMP_NAME != "" && x.CTEMP_NO != "")
                    .WhereIF(templateName != "", x => (x.CTEMP_NAME + x.CTEMP_NO).Contains(templateName))
                    .WhereIF(condition != "", x => (x.CWC_NAME + x.CWC_NO).Contains(condition))
                     //.WhereIF(parentWcNo != "", x => SqlFunc.IsNull(x.CPARENT_WC_NO,"").Contains(parentWcNo))
                     .WhereIF(parentWcNo != "", x => SqlFunc.IsNull(x.CPARENT_WC_NO, "") == parentWcNo)

                    // .WhereIF(startTime != "" , x => SqlFunc.IsNull(x.CPARENT_WC_NO, "") == parentWcNo)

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
        /// 提交待检备注
        /// </summary>
        [HttpPost]
        public dynamic SubmitWaitingRemark(List<SUBMIT_WAITING_REMARK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //获取用户和时间
                string user = "";
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"请先选择记录";
                    return rst;
                }
                user = list[0].CUSER_NAME;
                if (string.IsNullOrEmpty(user))
                {
                    user = CurrentUserName;//如果前端没有传用户，则默认为当前登录用户
                }

                var userinfo = DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == user).First();
                if (userinfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"员工{user}在系统不存在";
                    return rst;
                }

                DateTime dt = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    List<TBL_SYS_LOG> logs = new List<TBL_SYS_LOG>();
                    foreach (var item in list)
                    {
                        db.Updateable<TBL_EAM_PM_INSPECTION_H>().SetColumns(it => new TBL_EAM_PM_INSPECTION_H()
                        {
                            CREMARK = item.CREMARK,
                            CRESULT = "不执行",
                            CTASK_STATUS = 3,
                            CUSER_MODIFIED = user,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CEMPOLYEE_NO = user,
                            CEMPOLYEE_NAME = userinfo.CDISPLAY_NAME,
                            CINSPECTION_TIME = it.CTASK_STAND_TIME_S
                        }).Where(it => it.CID == item.CID).ExecuteCommand();
                        try
                        {
                            var task = db.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => x.CID == item.CID).First();
                            var wcinfo = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == task.CWC_ID).First();
                            string logdata = $"用户({userinfo?.CUSER_NAME}){userinfo?.CDISPLAY_NAME}在{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 设置了({wcinfo.CWC_NO}){wcinfo.CWC_NAME}| {task.CTEMP_NAME}({task.CTASK_TAG}) 在{task.CTASK_STAND_TIME_S}~{task.CTASK_STAND_TIME_E}的点检任务不执行，任务ID：{item.CID}";
                            TBL_SYS_LOG log = new TBL_SYS_LOG() { CLOG_TYPE = "INSPECTIONSTATE" };
                            log.CLOG_RECORD = logdata;
                            log.CID = YitIdHelper.NextId();
                            logs.Add(log);
                        }
                        catch { }
                        if (logs.Count > 0)
                        {
                            DBProvider.MainDB.Insertable<TBL_SYS_LOG>(logs).ExecuteCommand();
                        }
                    }
                }
                rst.Success = true;
                rst.Content = $"更新任务备注{list.Count}条！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetTemplateByWorkshop(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC, TBL_EAM_PM_TEMP_WC_LINK, TBL_EAM_PM_TEMPLATE>((a, b, c, d) => new object[] {
                    JoinType.Inner, a.CID == b.CPARENT, JoinType.Inner, b.CID == c.CWC_ID, JoinType.Inner, c.CTEMP_ID == d.CID })
                    .Where((a, b, c, d) => (SqlFunc.IsNull(a.CWC_NO, "") + "|" + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .GroupBy((a, b, c, d) => new { d.CTEMP_NO, d.CTEMP_NAME })
                    .Select((a, b, c, d) => new { d.CTEMP_NO, d.CTEMP_NAME }).ToList();

                rst.Datas = datas;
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
        /// 获取设备点检模板
        /// </summary>
        /// <param name="parentWcNo">车间编码</param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateByWc(string parentWcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var userName = CurrentUserName;
                bool workshopUser = DBProvider.MainDB.Queryable<TBL_BD_WORKSHOP_USER>().Where(a => a.CUSER_NAME == userName).Any();
                if (parentWcNo != "" || workshopUser == false)
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC, TBL_EAM_PM_TEMP_WC_LINK, TBL_EAM_PM_TEMPLATE>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CID == b.CPARENT, JoinType.Inner, b.CID == c.CWC_ID, JoinType.Inner, c.CTEMP_ID == d.CID })
                    .Where((a, b, c, d) => a.CWC_NO == parentWcNo)
                     .WhereIF(condition != "", (a, b, c, d) => (d.CTEMP_NO + d.CTEMP_NAME).Contains(condition))
                    .GroupBy((a, b, c, d) => new { d.CTEMP_NO, d.CTEMP_NAME })
                    .Select((a, b, c, d) => new { d.CTEMP_NO, d.CTEMP_NAME }).ToList();
                    rst.Datas = datas;
                }
                else
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC, TBL_EAM_PM_TEMP_WC_LINK, TBL_EAM_PM_TEMPLATE, TBL_BD_WORKSHOP_USER>((a, b, c, d, k) => new object[] {
                        JoinType.Inner, a.CID == b.CPARENT_WC_ID, JoinType.Inner, b.CID == c.CWC_ID, JoinType.Inner, c.CTEMP_ID == d.CID, JoinType.Left, a.CID == k.CWC_ID })
                    .Where((a, b, c, d, k) => k.CUSER_NAME == userName)
                     .WhereIF(condition != "", (a, b, c, d) => (d.CTEMP_NO + d.CTEMP_NAME).Contains(condition))
                    .GroupBy((a, b, c, d) => new { d.CTEMP_NO, d.CTEMP_NAME })
                    .Select((a, b, c, d) => new { d.CTEMP_NO, d.CTEMP_NAME }).ToList();
                    rst.Datas = datas;
                }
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
        /// 点检记录报表查询
        /// </summary>
        /// <param name="tempid"></param>
        /// <param name="deviceid"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetRes_Inspection_Record(string tempid, long deviceid, string month)
        {
            FunctionResult rst = new FunctionResult();
            try
            {


                var p1 = new SugarParameter("@tempid", tempid);
                var p2 = new SugarParameter("@deviceid", deviceid);
                var p3 = new SugarParameter("@month", month);

                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_Res_Inspection_Record", p1, p2, p3);
                rst.Datas = datas;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        public async Task<FunctionResult> GetMonthReport(string templateNo, string yyyymm, long deviceId, string shiftNo = "")
        {

            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.MainDB)
                {
                    FormatInspectReport report = new FormatInspectReport(db);
                    rst.Datas = await report.GetInspectReport(templateNo, yyyymm, deviceId,shiftNo);
                }


                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取每月的的点检数据
        /// </summary>
        /// <param name="templateNo"></param>
        /// <param name="yyyymm"></param>
        /// <param name="deviceId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInspectionDataInMonth(string templateNo, string yyyymm, long deviceId,string shiftNo="")
        {

            FunctionResult rst = new FunctionResult();
            try
            {

                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    report.ShowKind = 2;
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId, shiftNo);
                }

                rst.Datas = dt;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpGet]

        public async Task<FunctionResult> GetInpectionDataByKind(string templateNo, string yyyymm, long deviceId, string kind,string shiftNo="")
        {
			//Log.LogInformation($"templateNo：{templateNo},yyyymm：{yyyymm},deviceId：{deviceId},kind：{kind}");
			FunctionResult rst = new FunctionResult();
            try
            {

                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId,shiftNo);
                }

                DataTable data = dt.Clone();



                DataRow[] drs;

                if (kind == "1")
                {
                    // 检验项目
                    drs = dt.Select(" GroupName='' and ItemName<>'保养结果'");
                }
                else if (kind == "2")
                {
                    // 校验项目
                    drs = dt.Select(" GroupName='calibration'");
                }
                else if (kind == "3")
                {
                    // 检验人员信息(因为热油日常保养检查表加个条件【and ItemName<>'备注'】)
                    if (templateNo== "RULE_PM_TEMP_d78b2ef95f104cea974abdb395b40183")
                    {
                        drs = dt.Select(" GroupName='Employee' and ItemName<>'备注'");
                    }
                    else
                    {
                        drs = dt.Select(" GroupName='Employee'");
                    }

                }
                else
                {
                    // 保养结果
                    drs = dt.Select(" ItemName='保养结果'");
                }

                if (drs != null && drs.Length > 0)
                {
                    foreach (var dr in drs)
                    {
                        // data.Rows.Add(dr);
                        data.ImportRow(dr);
                    }

                }

                rst.Datas = data;
                //HttpResponseMessage res = new HttpResponseMessage(HttpStatusCode.OK);
                //res.Content = new StreamContent(fStream);
                //res.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
                //res.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = report.ReportInfo.TemplateName + ".pdf"
                //};
                //return res;

                // rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }

            return rst;
        }


        [HttpGet]

        public async Task<FunctionResult> GetCalibrationData(string templateNo, string yyyymm, long deviceId, string kind, string itemName, string freq, int duty)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    dt = await report.GetInspectReport(templateNo, yyyymm, deviceId,"");
                }

                DataTable data = dt.Clone();



                DataRow[] drs = dt.Select(" GroupName='calibration'");

                if (freq == "Month")
                {
                    // 校准项目，合并所有项目到一个新表
                    data = UnionAllItemsByMonth(drs, yyyymm);
                }
                else if (freq == "Week")
                {
                    drs = dt.Select(" GroupName='calibration' and Freq='1次/周'");
                    DataRow[] empDrs = dt.Select(" GroupName='Employee'");
                    data = UnionAllItemsByWeek(drs, empDrs[0], yyyymm, report.InspectData);
                }
                else
                {
                    // 按日，必须指定项目名称和班次
                    if (string.IsNullOrEmpty(itemName))
                    {
                        throw new Exception("必须指定项目名称");
                    }

                    data = UnionAllItemsByDay(dt, itemName, freq, duty, yyyymm);
                }

                rst.Datas = data;
                //HttpResponseMessage res = new HttpResponseMessage(HttpStatusCode.OK);
                //res.Content = new StreamContent(fStream);
                //res.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
                //res.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = report.ReportInfo.TemplateName + ".pdf"
                //};
                //return res;

                // rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }

            return rst;
        }

        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> ExportDataToPdf(string templateNo, string yyyymm, long deviceId,string shiftNo="")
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

                Stream fStream = export.ExportDataToStream(dt, report.ReportInfo,shiftNo);

                string after = "";
                if (shiftNo == "A" || shiftNo == "B")
                {
                    after = "_" + shiftNo;
                }

                Stream pdfStream = ExcelHelper.ExportToPDF(fStream);
                var result = new FileStreamResult(pdfStream, "application/pdf")
                {
                    FileDownloadName = $"{report.ReportInfo.TemplateName}{after}.pdf"
                };
                //fStream.Close();
                return result;


                //HttpResponseMessage res = new HttpResponseMessage(HttpStatusCode.OK);
                //res.Content = new StreamContent(fStream);
                //res.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
                //res.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = report.ReportInfo.TemplateName + ".pdf"
                //};
                //return res;

                // rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }

            return Json(rst);
        }


        /// <summary>
        /// 设备点检一览表Excel导出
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

                ExportData export = new ExportData();
                Stream fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);

                string after = "";
                if (shiftNo == "A" || shiftNo == "B")
                {
                    after = "_" + shiftNo;
                }

                //string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{report.ReportInfo.TemplateName}.pdf";

                //using (FileStream fileStream = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                //{
                //    ms.CopyTo(fileStream);
                //}

                // Stream pdfStream = ExcelHelper.ExportToPDF(fStream);

                //return  File(pdfStream, "application/pdf", report.ReportInfo.TemplateName + ".pdf");

                return File(fStream, "application/mx-excel", report.ReportInfo.TemplateName + after + ".xlsx");

                //HttpResponseMessage res = new HttpResponseMessage(HttpStatusCode.OK);
                //res.Content = new StreamContent(ms);
                //res.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
                //res.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment") {
                //    FileName = report.ReportInfo.TemplateName+".pdf"
                //};
                //return res;

                // rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return Json(rst);
        }
        /// <summary>
        /// 生产部点检保养一览表Excel导出
        /// </summary>
        /// <param name="templateNo"></param>
        /// <param name="yyyy"></param>
        /// <param name="deviceId"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> ExportProductionDataToExcel(string templateNo, string yyyy, long deviceId, string shiftNo = "")
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int Year = int.Parse(yyyy);
                DataTable dt = new DataTable();

                FormatInspectReport report;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    //获取数据进行处理
                    dt = await report.GetProductionInspectReport(templateNo, Year, deviceId);
                }
                rst.Success = true;
                rst.Datas= dt;
                //ExportData export = new ExportData();
                //Stream fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);

                //string after = "_" + yyyy;

                //return File(fStream, "application/mx-excel", report.ReportInfo.TemplateName + after + ".xlsx");

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        //[HttpGet]
        //[Route("download")]
        //public async Task<ActionResult> ExportDataToExcel(string yyyymm, string shiftNo = "")
        //{

        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {

        //        DataTable dt = new DataTable();
        //        string fileName = "";
        //        string savePath = "";
        //        FormatInspectReport report;
        //        ExportData export = new ExportData();
        //        using (var db = DBProvider.MainDB)
        //        {
        //            report = new FormatInspectReport(db);
        //            AutoExportData exportTask = new AutoExportData(db, Log);
        //            // 取导出任务列表
        //            List<ExportTaskDto> taskList = await exportTask.GetExportTask();
        //            foreach (var item in taskList.Where(p => p.CREPORT_SHOW_KIND == "1"))
        //            {
        //                try
        //                {
        //                    fileName = $"{item.CTEMP_NAME}" + "_" + shiftNo + ".xlsx";
        //                    savePath = $@"D:\textK\{fileName}";
        //                    dt = await report.GetInspectReport(item.CTEMP_NO, yyyymm, item.CWC_ID, shiftNo);
        //                    using (Stream fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo))
        //                    {
        //                        //string after = "_" + shiftNo;

        //                        exportTask.SaveDataToExcel(fStream, savePath);
        //                        //return File(fStream, "application/mx-excel", report.ReportInfo.TemplateName + after + ".xlsx");
        //                    }
        //                }
        //                catch (Exception ex)
        //                {

        //                }

        //            }
        //            //dt = await report.GetInspectReport(templateNo, yyyymm, deviceId,shiftNo);
        //        }

        //        //ExportData export = new ExportData();
        //        //Stream fStream = export.ExportDataToStream(dt, report.ReportInfo, shiftNo);

        //        //string after = "";
        //        //if (shiftNo == "A" || shiftNo == "B")
        //        //{
        //        //	after = "_" + shiftNo;
        //        //}

        //        //return File(fStream, "application/mx-excel", report.ReportInfo.TemplateName +after + ".xlsx");

        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message.ToString();
        //    }
        //    return Json(rst);
        //}
        /// <summary>
        /// 获取模板
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetTemp(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMPLATE>()
                     .Where(x => (SqlFunc.IsNull(x.CTEMP_NO, "") + SqlFunc.IsNull(x.CTEMP_NAME, "") + SqlFunc.IsNull(x.CTEMP_DESC, "")).Contains(condition))
                    .Select(x => new { x.CID, x.CTEMP_NO, x.CTEMP_NAME })
                    .Take(number).ToListAsync();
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
        /// 根据模板获取设备
        /// </summary>
        /// <param name="tempId"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetSelectedWc(long tempId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                try
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_WC_LINK>()
                        .InnerJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                        .Where((a, b) => a.CTEMP_ID == tempId)
                        .OrderBy((a, b) => b.CWC_NO)
                        .Select((a, b) => new
                        {
                            CWC_ID = b.CID,
                            CWC_NO = b.CWC_NO,
                            CWC_NAME = b.CWC_NAME,
                            CPARENT_WC_ID = b.CPARENT
                        })
                        .ToListAsync();
                    rst.Datas = datas;
                    rst.Success = true;
                }
                catch (Exception ex)
                {
                    rst.Success = false;
                    rst.Content = ex.Message;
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
        /// 获取不合格点检项目
        /// </summary>
        /// <param name="tempId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetErrorWcItem(string WorkShopNO, DateTime stime, DateTime etime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var datas = await db.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC>((a, b, c) => new object[]
                    {
                        JoinType.Inner,a.CWC_ID == b.CID,
                        JoinType.Inner,b.CPARENT == c.CID
                    }).Where((a, b, c) => a.CTASK_TYPE == "自动任务" && a.CRESULT == "NG" && c.CWC_NO == WorkShopNO && a.CTASK_STAND_TIME_S >= stime && a.CTASK_STAND_TIME_S < etime)
                    .Select((a, b, c) => new
                    {
                        b.CWC_NO, b.CWC_NAME, CWC = b.CWC_NO + "|" + b.CWC_NAME,
                        a.CTEMP_NAME, a.CTASK_TAG, a.CINSPECTION_TIME, a.CTASK_STAND_TIME_S, a.CTASK_STAND_TIME_E
                        , CITEMS = SqlFunc.Subqueryable<TBL_EAM_PM_INSPECTION_D>().Where(x => x.CHID == a.CID && x.CRESULT == "NG")
                                   .ToList()
                    }).ToListAsync();
                    rst.Datas = datas;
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
        /// 统计设备点检任务执行比率TBL_EAM_PM_INSPECTION_D
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> StatInpectionTastDoRate(DateTime date)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@inspectDay", date);

                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_RPT_STAT_INSPECTION_TASK_DO", p1);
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
        /// 检验项修改方法
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> EditInfo(List<InspectionDTO> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                await DBProvider.MainDB.BeginTranAsync();

                List<TBL_EAM_PM_INSPECTION_D> DinspectionDatas = new List<TBL_EAM_PM_INSPECTION_D>();

                var hData = await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(n => n.CID == list[0].CHID).FirstAsync();//主表

                foreach (var item in list)
                {
                    var itemDatas= await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where(n=>n.CID==item.CID).FirstAsync();//子表
                    
                    if (!item.CINPUT_VALUE.IsNullOrEmpty())
                    {
                        //首先判断输入的结果是否合格
                        itemDatas.CINPUT_VALUE = item.CINPUT_VALUE;
                        decimal decimalValue;

                        if (itemDatas.CINPUT_TYPE== "NUMB")
                        {
                            if (!decimal.TryParse(itemDatas.CINPUT_VALUE, out decimalValue))
                            {
                                rst.Success = false;
                                rst.Content = $"输入的内容类型不正确！请检查！";
                                return rst;
                            }

                            if (decimal.Parse( itemDatas.CINPUT_VALUE)>= itemDatas.CALARM_MIN && decimal.Parse(itemDatas.CINPUT_VALUE)<= itemDatas.CALARM_MAX)
                            {
                                itemDatas.CRESULT = "OK";//合格
                            }
                            else
                            {
                                itemDatas.CRESULT = "NG";//不合格
                            }
                        }

                        if (itemDatas.CINPUT_TYPE == "CHECKBOX")
                        {
                            if (itemDatas.CINPUT_VALUE == "√")
                            {
                                itemDatas.CRESULT = "OK";//合格
                            }
                            else
                            {
                                itemDatas.CRESULT = "NG";//不合格
                            }
                        }


                        hData.CRESULT = "OK";//合格
                        hData.CTASK_STATUS = 1;//已执行
                    }
                    else
                    {
                        itemDatas.CINPUT_VALUE = item.CINPUT_VALUE;
                        itemDatas.CRESULT = "";//不校验
                        hData.CTASK_STATUS = 3;//不执行
                    }




                    //点检人
                    if (!item.Inspection.IsNullOrEmpty())
                    {
                        hData.CEMPOLYEE_NAME = item.Inspection;
                    }

                    //生产确认人
                    if (!item.Production.IsNullOrEmpty())
                    {
                        var userData = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(n => n.CDISPLAY_NAME == item.Production).FirstAsync();
                        if (userData != null)
                        {
                            hData.CCHECK_USER = userData.CUSER_NAME;
                        }
                        else
                        {
                            await DBProvider.MainDB.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = $"修改失败，输入的生产确认人{item.Production}不存在！请检查！";
                            return rst;
                        }
                    }
                    //品质确认人
                    if (!item.ConfirmQuality.IsNullOrEmpty())
                    {
                        //判断是否需要品质检验
                        if (hData.CNEED_PZ_CONFIRM==1)
                        {
                            var userData = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(n => n.CDISPLAY_NAME == item.ConfirmQuality).FirstAsync();

                            if (userData != null)
                            {
                                //查找是否存在品质检验的信息，没有则增加
                                var checkUserData = await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H_CHECK>().Where(n => hData.CID == n.CTASK_ID).FirstAsync();
                                if (checkUserData != null)
                                {
                                    checkUserData.CUSER_MODIFIED = userData.CUSER_NAME;
                                    var updateCheck = await DBProvider.MainDB.Updateable<TBL_EAM_PM_INSPECTION_H_CHECK>(checkUserData).ExecuteCommandAsync();
                                }
                                else
                                {
                                    TBL_EAM_PM_INSPECTION_H_CHECK checkUser = new TBL_EAM_PM_INSPECTION_H_CHECK();
                                    checkUser.CTASK_ID = hData.CID;//检验的数据CID
                                    checkUser.CUSER_MODIFIED = userData.CUSER_NAME;//品质人
                                    checkUser.CIPQC_CHECK_STATUS = 1;//通过
                                                                     //添加品质检验通过的信息
                                    var addCheck = await DBProvider.MainDB.Insertable<TBL_EAM_PM_INSPECTION_H_CHECK>(checkUser).ExecuteCommandAsync();
                                }
                                hData.CCHECK_USER = userData.CUSER_NAME;
                            }
                            else
                            {
                                await DBProvider.MainDB.RollbackTranAsync();
                                rst.Success = false;
                                rst.Content = $"修改失败，输入的品质确认人{item.ConfirmQuality}不存在！请检查！";
                                return rst;
                            }
                        }
                       
                    }
                    DinspectionDatas.Add(itemDatas);
                }

                //子表结果全部为OK时主表才OK
                if (DinspectionDatas.All(n=>n.CRESULT=="OK"))
                {
                    hData.CRESULT= "OK";
                }

                var Ddatas = await DBProvider.MainDB.Updateable<TBL_EAM_PM_INSPECTION_D>(DinspectionDatas).ExecuteCommandAsync();
                var Hdatas = await DBProvider.MainDB.Updateable<TBL_EAM_PM_INSPECTION_H>(hData).ExecuteCommandAsync();
                if (Ddatas < 0)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "子表数据修改失败，已回滚";
                    return rst;
                }
                if (Hdatas < 0)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "主表数据修改失败，已回滚";
                    return rst;
                }
                await DBProvider.MainDB.CommitTranAsync();
                rst.Success = true;
                rst.Content = "修改成功";
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取修改的数据
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetEditInfoByCid(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where(a=>a.CID==cid).FirstAsync();
                if (datas ==null)
                {
                    rst.Success = false;
                    rst.Content = "获取修改数据失败，请刷新重试";
                }
                rst.Success = true;
                rst.Datas= datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        private DataTable UnionAllItemsByMonth(DataRow[] drs, string yyyymm)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("yyyymm");
            //int startIndex = 8;
            for (int i = 0; i < drs.Length; i++)
            {
                // 项目名称
                dt.Columns.Add($"ItemName_{i + 1}");
                // 录入值
                dt.Columns.Add($"ItemValue_{i + 1}");
                // 时间
                dt.Columns.Add($"Time_{i + 1}");
                // 检验人
                dt.Columns.Add($"Man_{i + 1}");
            }

            DataRow dr = dt.NewRow();
            dr[0] = yyyymm;
            for (int i = 0; i < drs.Length; i++)
            {
                // 项目名称
                dr[i * 4 + 1] = drs[i][0];
                // 录入值
                dr[i * 4 + 2] = drs[i][8];
                // 时间
                dr[i * 4 + 3] = drs[i][5];
                // 检验人				
                dr[i * 4 + 4] = drs[i][7];
            }
            dt.Rows.Add(dr);

            return dt;

        }

        private DataTable UnionAllItemsByDay(DataTable data, string itemName, string freq, int duty, string yyyymm)
        {
            string filter = "GroupName='calibration'";
            string[] tmpArr = itemName.Split(';');
            if (freq == "Day")
            {
                filter += $" and Freq='1次/天'";
            }
            else
            {
                filter += $" and Freq='1次/班'";
                if (duty == 0)
                {
                    // 白班
                    filter += $" and ShiftNo='A'";
                }
                else if (duty == 1)
                {
                    filter += $" and ShiftNo='B'";
                }
            }

            //filter += " and (";

            filter += " and (";

            for (int i = 0; i < tmpArr.Length; i++)
            {
                if (i > 0)
                {
                    filter += " or ";
                }
                filter += $" ItemName='{tmpArr[i]}'";

            }

            filter += ")";

            DataRow[] drs = data.Select(filter);

            DataTable dt = new DataTable();

            dt.Columns.Add("yyyymm");
            //int startIndex = 8;
            for (int i = 0; i < data.Columns.Count; i++)
            {
                // 项目名称
                dt.Columns.Add(data.Columns[i].ColumnName);

            }

            DataRow dr;
            for (int i = 0; i < drs.Length; i++)
            {
                dr = dt.NewRow();
                dr[0] = yyyymm;

                for (int j = 0; j < data.Columns.Count; j++)
                {
                    // 项目名称
                    dr[j + 1] = drs[i][j];

                }
                dt.Rows.Add(dr);
            }

            return dt;

        }

        private DataTable UnionAllItemsByWeek(DataRow[] drs, DataRow empDr, string yyyymm, List<InpectItemDto> inspectData)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("yyyymm");
            int startIndex = 0;

            string itemName = "";
            for (int w = 1; w <= 5; w++)
            {
                for (int i = 0; i < drs.Length; i++)
                {
                    itemName = drs[i][0].ToString();
                    // 项目名称
                    dt.Columns.Add($"{itemName}_n_w{w}");
                    // 录入值
                    dt.Columns.Add($"{itemName}_v_w{w}");
                    // 时间
                    dt.Columns.Add($"{itemName}_t_w{w}");
                    // 检验人
                    dt.Columns.Add($"{itemName}_e_w{w}");
                }
            }

            DataRow dr = dt.NewRow();
            dr[0] = yyyymm;
            int colIndex = 0;
            int day = 1;

            //string inValue = "";
            DateTime inspectDay = DateTime.Today;
            for (int w = 1; w <= 5; w++)
            {
                startIndex = (w - 1) * drs.Length * 4;

                for (int i = 0; i < drs.Length; i++)
                {
                    colIndex = i * 4 + startIndex;
                    // 项目名称
                    dr[colIndex + 1] = drs[i][0];
                    // 录入值
                    dr[colIndex + 2] = FindColValue(drs[i], w, out day);
                    // 时间
                    dr[colIndex + 3] = day;
                    inspectDay = DateTime.Parse($"{yyyymm}-{day}");
                    // 检验人				
                    dr[colIndex + 4] = GetCalibrationMan(drs[i][0].ToString(), inspectDay, inspectData);
                }
            }
            dt.Rows.Add(dr);

            return dt;

        }

        private string GetCalibrationMan(string itemName, DateTime inspectDay, List<InpectItemDto> inspectData)
        {
            InpectItemDto itemData = inspectData.Find(p => p.CITEM_NAME.Equals(itemName)
                && p.CITEM_FREQ.Equals("1次/周") && p.CINSPECTION_TIME.ToString("yyyy-MM-dd") == inspectDay.ToString("yyyy-MM-dd"));

            if (itemData == null) return "";

            return itemData.CEMPOLYEE_NAME;

		}

        private string FindColValue(DataRow dr, int week,out int day)
        {
            int[] colArr = new int[7] { 0,0,0,0,0,0,0};
            int startIndex = 7;

            

            string inValue = "";
            string colName = "";
            if (week == 1)
            {
                for (int i = 1; i <= 7; i++)
                {
                    colArr[i-1] = i;
                }
            }
            else
            {
                startIndex = 7 + (week - 2) * 6;
				for (int i = 1; i <= 6; i++)
				{
                    colArr[i-1] = startIndex + i;
				}
			}

            day = colArr[0];
			for (int i = 0; i < 7; i++)
            {
                if (colArr[i] > 0) {
                    colName = $"Day-{colArr[i]}";
                    if (dr[colName] != DBNull.Value && dr[colName].ToString() != "")
                    {
                        day = colArr[i];
                        inValue = dr[colName].ToString();
                        break;
                    }
                }
            }

            return inValue;
        }

	}
}
