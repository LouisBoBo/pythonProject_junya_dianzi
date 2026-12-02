using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CI.Server.Plugins.UD.JYDZ.Models;
using SqlSugar;
using Nest;
using CI.Server.Infrastructure.Attributes;
using Consul.Filtering;
using System.Security.Cryptography;
using CI.Server.Infrastructure.BASE;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/UD/MO/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class UserAttendanceController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public UserAttendanceController(IUnitOfWork unitOfWork,
          IHttpContextAccessor httpContext,
          IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }
        /// <summary>
        /// 修改员工姓名
        /// </summary>
        /// <param name="condition">员工姓名</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> UserChange(string condition)
        {
            //SELECT CDISPLAY_NAME FROM dbo.TBL_SYS_USER WHERE CUSER_NAME='YWB'

            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_USER_INFO>()
               .Where(a => a.CUSER_NAME == condition).Select(a => new 
               {
                   a.CID,
                   a.CUSER_NAME,
                   a.CDISPLAY_NAME,
               }).FirstAsync();

                if (datas == null)
                {
                    await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "用户不存在！";
                    return functionResult;
                }

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = 1;
                functionResult.Datas = datas;

            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 员工下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUserData(string condition)
        {
            //SELECT CDISPLAY_NAME FROM dbo.TBL_SYS_USER WHERE CUSER_NAME='YWB'

            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_USER_INFO>()
               .WhereIF(!string.IsNullOrEmpty(condition),a => a.CUSER_NAME == condition).Select(a => new
               {
                   a.CID,
                   a.CUSER_NAME,
                   a.CDISPLAY_NAME,
               }).ToListAsync();

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = datas.Count;
                functionResult.Datas = datas;

            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }


        /// <summary>
        /// 部门下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUserWc(string condition)
        {
            /*部门下拉框：
            SELECT A.CID, A.CWC_NAME
            FROM dbo.TBL_BD_WC A
            INNER JOIN dbo.TBL_SYS_DICTIONARY B ON A.CWC_TYPE = B.CID
            WHERE B.CDIC_CODE = 'WORKSHOP'*/
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[]
                {JoinType.Left, a.CWC_TYPE == b.CID})
                .WhereIF(!string.IsNullOrEmpty(condition),(a,b)=>(SqlFunc.IsNull(a.CWC_NAME,"")+ SqlFunc.IsNull(a.CWC_NO, "")).Contains(condition))
               .Where((a, b) => b.CDIC_CODE == "WORKSHOP").Select(a => new
               {
                   a.CID,
                   a.CWC_NAME,
               }).ToListAsync();

                if (datas == null)
                {
                    await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "部门不存在！";
                    return functionResult;
                }

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = 1;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 上下班提交
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddAttendance(TBL_BD_USER_ATTENDANCE data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();
              
                data.CDATETIME_MODIFIED = DateTime.Now;
                data.CUSER_MODIFIED = CurrentUserName;

                if (data.CWORK_TIME != null)
                {
                    data.CDATETIME_CREATED = DateTime.Now;
                    data.CUSER_CREATED = CurrentUserName;
                    //日期
                    data.CDATE = Convert.ToDateTime(data.CWORK_TIME).ToString("yyyy-MM-dd");

                    if (DBProvider.MainDB.Queryable<TBL_BD_USER_ATTENDANCE>()
                        .Where(a => a.CUSER_NAME == data.CUSER_NAME && a.CDATE == data.CDATE && a.CSHIFT == data.CSHIFT && a.CWORK_TIME != null)
                        .Any())
                    {
                        functionResult.Success = false;
                        functionResult.Content = $"{data.CDATE}{data.CSHIFT}已打上班卡，不能重复打卡";
                        return functionResult;
                    }
                    string[] arr = data.CQUALIFICATION.Split(',');
                    foreach (var item in arr)
                    {
                        if(item.Trim()== "关键岗位")
                        {
                            data.CKEY_POSITIONS = 1;
                        }
                        if (item.Trim() == "招聘专业化")
                        {
                            data.CRECRUIT = 1;
                        }
                        if (item.Trim() == "培训专业化")
                        {
                            data.CTRAIN = 1;
                        }
                        if (item.Trim() == "任职专业化")
                        {
                            data.CAPPOINTMENT = 1;
                        }
                    }
                    //上班
                    var insertWork = await DBProvider.MainDB.Insertable<TBL_BD_USER_ATTENDANCE>(data).ExecuteCommandAsync();
                    functionResult.Success = true;
                    functionResult.Content = "上班打卡成功！";
                }
                if (data.COFF_TIME != null)
                {
                    //日期
                    data.CDATE = Convert.ToDateTime(data.COFF_TIME).ToString("yyyy-MM-dd");
                    if (data.CSHIFT.Trim() == "晚班")
                    {
                        data.CDATE = Convert.ToDateTime(data.CDATE).AddDays(-1).ToString("yyyy-MM-dd");
                    }
                    if (DBProvider.MainDB.Queryable<TBL_BD_USER_ATTENDANCE>()
                        .Where(a => a.CUSER_NAME == data.CUSER_NAME && a.CDATE == data.CDATE && a.COFF_TIME != null)
                        .Any())
                    {
                        functionResult.Success = false;
                        functionResult.Content = $"{data.CDATE}{data.CSHIFT}已打下班卡，不能重复打卡";
                        return functionResult;
                    }
                    //获取上班卡
                    var datas = await DBProvider.MainDB.Queryable<TBL_BD_USER_ATTENDANCE>()
                        .Where(a => a.CUSER_NAME == data.CUSER_NAME && a.CDATE == data.CDATE)
                        .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc).FirstAsync();

                    string[] arr = data.CQUALIFICATION.Split(',');
                    foreach (var item in arr)
                    {
                        if (item.Trim() == "关键岗位")
                        {
                            data.CKEY_POSITIONS = 1;
                        }
                        if (item.Trim() == "招聘专业化")
                        {
                            data.CRECRUIT = 1;
                        }
                        if (item.Trim() == "培训专业化")
                        {
                            data.CTRAIN = 1;
                        }
                        if (item.Trim() == "任职专业化")
                        {
                            data.CAPPOINTMENT = 1;
                        }
                    }
                    if (datas != null)
                    {
                        //更新下班卡
                        datas.CWC_ID = data.CWC_ID;
                        datas.CQUALIFICATION = data.CQUALIFICATION;
                        datas.COFF_TIME = data.COFF_TIME;
                        datas.CREMARK = data.CREMARK;
                        if (data.CKEY_POSITIONS == 1)
                            datas.CKEY_POSITIONS = 1;
                        if (data.CRECRUIT == 1)
                            datas.CRECRUIT = 1;
                        if (data.CTRAIN == 1)
                            datas.CTRAIN = 1;
                        if (data.CAPPOINTMENT == 1)
                            datas.CAPPOINTMENT = 1;

                        var updateOff = await DBProvider.MainDB.Updateable<TBL_BD_USER_ATTENDANCE>(datas).ExecuteCommandAsync();
                    }
                    else
                    {
                        //上班缺卡
                        data.CDATETIME_CREATED = DateTime.Now;
                        data.CUSER_CREATED = CurrentUserName;
                        var insertOff = await DBProvider.MainDB.Insertable<TBL_BD_USER_ATTENDANCE>(data).ExecuteCommandAsync();
                    }
                    functionResult.Success = true;
                    functionResult.Content = "下班打卡成功！";
                }
                await DBProvider.EAPDB.CommitTranAsync();
               
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 上下班详情查询
        /// </summary>
        /// <param name="wcName"></param>
        /// <param name="userName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAttendanceDatas(string wcName,string userName, int pageIndex, int pageSize,DateTime? startTime, DateTime? endTime)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_USER_ATTENDANCE, TBL_BD_WC, TBL_SYS_USER_INFO>((a, b, c) => new object[]
                {JoinType.Left, a.CWC_ID == b.CID,JoinType.Left, a.CUSER_NAME == c.CUSER_NAME})
                .WhereIF(!string.IsNullOrEmpty(wcName), (a, b, c) => b.CWC_NAME.Contains(wcName))
                .WhereIF(!string.IsNullOrEmpty(userName), (a, b, c) => a.CUSER_NAME.Contains(userName))
                .WhereIF(startTime != null, (a, b, c) => SqlFunc.IsNull(a.CWORK_TIME, a.COFF_TIME) >= startTime)
                .WhereIF(endTime != null, (a, b, c) => SqlFunc.IsNull(a.COFF_TIME, a.CWORK_TIME) <= endTime)
                .Select((a, b, c) => new TBL_BD_USER_ATTENDANCE
                {
                    //员工账号、员工姓名、部门、资格证、上班时间、下班时间、
                    CID = a.CID,
                    CUSER_NAME = a.CUSER_NAME,
                    CUSER_ID = c.CID,
                    CDISPLAY_NAME = c.CDISPLAY_NAME,
                    CWC_ID = b.CID,
                    CWC_NAME = b.CWC_NAME,
                    CQUALIFICATION = a.CQUALIFICATION,
                    CWORK_TIME = a.CWORK_TIME,
                    COFF_TIME = a.COFF_TIME,
                })
               .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                if (datas == null)
                {
                    await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "未查询到数据！";
                    return functionResult;
                }

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = totalCount;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 获取资格证
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetQualification()
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                .Where(a => a.CPARENT == "RYGL").Select(a => new
                {
                    a.CDIC_NAME
                }).ToListAsync();
                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }
        /// <summary>
        /// 人员考勤报表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAttendanceReport(string condition, int pageIndex, int pageSize, DateTime startTime, DateTime endTime)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                endTime = Convert.ToDateTime(endTime).AddDays(1);
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_USER_ATTENDANCE, TBL_BD_WC, TBL_SYS_USER_INFO>((a, b, c) => new object[]
                {JoinType.Left, a.CWC_ID == b.CID,JoinType.Left, a.CUSER_NAME == c.CUSER_NAME})
                .WhereIF(!string.IsNullOrEmpty(condition), (a, b, c) => (SqlFunc.IsNull(a.CUSER_NAME, "") + SqlFunc.IsNull(c.CDISPLAY_NAME, "") + SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(condition))
                .Where((a, b, c) => SqlFunc.IsNull(a.CWORK_TIME, a.CDATETIME_CREATED) >= startTime && SqlFunc.IsNull(a.COFF_TIME, a.CDATETIME_CREATED) <= endTime)
                .Select((a, b, c) => new TBL_BD_USER_ATTENDANCE
                {
                    //员工账号、员工姓名、部门、资格证、上班时间、下班时间、
                    CID=a.CID,
                    CUSER_NAME=a.CUSER_NAME,
                    CUSER_ID = c.CID,
                    CDISPLAY_NAME=c.CDISPLAY_NAME,
                    CWC_ID = b.CID,
                    CWC_NO=b.CWC_NO,
                    CWC_NAME=b.CWC_NAME,
                    CQUALIFICATION=a.CQUALIFICATION,
                    CWORK_TIME=a.CWORK_TIME,
                    COFF_TIME=a.COFF_TIME,
                    CKEY_POSITIONS=a.CKEY_POSITIONS,
                    CRECRUIT=a.CRECRUIT,
                    CTRAIN = a.CTRAIN,
                    CAPPOINTMENT = a.CAPPOINTMENT,
                    CSHIFT=a.CSHIFT,
                    CDATE=a.CDATE
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                if (datas == null)
                {
                    await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "未查询到数据！";
                    return functionResult;
                }

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = totalCount;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }
    }
}
