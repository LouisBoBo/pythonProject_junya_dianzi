using CI.Server.Infrastructure;
using CI.Server.Plugins.TPM.PointInspection.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;
using System.Collections.Generic;
using System.Linq;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.TPM.PointInspection.Controllers
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionCheckController : BaseRepository<TBL_EAM_PM_INSPECTION_H>
    {
        public InspectionCheckController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 设备表查询
        /// </summary>
        /// <param name="condition">设备编号/设备名称</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWCDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
               .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
               .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
               .Select(a => new
               {
                   a.CID,//设备表标识符
                   a.CWC_NO,//设备编号
                   a.CWC_NAME,//设备名称
                   a.CWC_DESC,//设备描述
                   a.CWC_TYPE,//设备类型
                   a.CPARENT,//父级工作中心ID
                   a.CSOURCE_ID,//来源ID
                   a.CMAP_ID,
               }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);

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
        /// 设备点检日期查询
        /// </summary>
        /// <param name="wcId">设备表CID</param>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPmWcData(long wcId,int year,int month)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_EAM_PM_WC_DATE>((a, b) => new object[] { JoinType.Inner, a.CID == b.CWC_ID })
               .Where( (a,b) => a.CID == wcId && b.CYEAR == year && b.CMONTH == month).OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
               .Select((a,b) => new
               {
                   a.CWC_NO,//产品编号
                   a.CWC_NAME,//产品名称
                   a.CPARENT,//父级工作中心ID
                   b.CID,//设备点检日期表CID
                   b.CDATE,//日期（年月日）
                   b.CSHIFT,//班次（白班/晚班）
                   b.CSTART_DATE,//开始时间
                   b.CEND_DATE,//结束时间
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
       /// 设备点检日期新增
       /// </summary>
       /// <param name="data"></param>
       /// <returns></returns>
       [HttpPost]
        public async Task<FunctionResult> SetWcData(List<PM_WC_DATA> data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                List <TBL_EAM_PM_WC_DATE> listWcData = new List<TBL_EAM_PM_WC_DATE> ();
                foreach (var item in data)
                {



                    var delect = await DBProvider.MainDB.Deleteable<TBL_EAM_PM_WC_DATE>().Where(a => a.CWC_ID == item.CWC_ID && a.CYEAR == item.CYEAR && a.CMONTH == item.CMONTH).ExecuteCommandAsync();

                    TBL_EAM_PM_WC_DATE datas = new TBL_EAM_PM_WC_DATE()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        CWC_ID = item.CWC_ID,
                        CYEAR = item.CYEAR,
                        CMONTH = item.CMONTH,
                        CDATE = item.CDATE,
                        CSHIFT = item.CSHIFT,
                        CSTART_DATE = item.CSHIFT == "白班" ? DateTime.Parse(item.CDATE.ToString("yyyy-MM-dd") + " 08:00:00") : DateTime.Parse(item.CDATE.ToString("yyyy-MM-dd") + " 20:00:00"),
                        CEND_DATE = item.CSHIFT == "白班" ? DateTime.Parse(item.CDATE.ToString("yyyy-MM-dd") + " 20:00:00") : DateTime.Parse(item.CDATE.AddDays(1).ToString("yyyy-MM-dd") + " 08:00:00"),
                    };
                    listWcData.Add(datas);
                }
                try
                {
                var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x=>x.CUSER_NAME == CurrentUserName).FirstAsync();
                var wcinfo = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == data[0].CWC_ID).FirstAsync();
                var parentwcinfo = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == wcinfo.CID).FirstAsync();
                string logdata = $"用户({user?.CUSER_NAME}){user?.CDISPLAY_NAME}在{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} {data[0].CTYPE}了({parentwcinfo.CWC_NO}){parentwcinfo.CWC_NAME}[{data.Count}台设备] 在{data[0].CDATE} {data[0].CSHIFT}的点检任务生成";
                TBL_SYS_LOG log = new TBL_SYS_LOG() { CLOG_TYPE = "INSPECTIONSTATE" };
                log.CLOG_RECORD = logdata;
                await DBProvider.MainDB.Insertable(log).ExecuteCommandAsync();
                }catch { }

                var insert = await DBProvider.MainDB.Insertable<TBL_EAM_PM_WC_DATE>(listWcData).ExecuteCommandAsync();
                if (insert<= 0)
                {
                    await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "新增失败";
                }

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.Content = "新增成功";
                functionResult.Datas = null;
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
        /// 设备点检日期单个更新
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdWcData(PM_WC_DATA data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.MainDB.BeginTranAsync();
                if (data.CTYPE == "开启")
                {
                    var delect = await DBProvider.MainDB.Deleteable<TBL_EAM_PM_WC_DATE>().Where(a => a.CWC_ID == data.CWC_ID && a.CYEAR == data.CYEAR && a.CMONTH == data.CMONTH && a.CDATE == data.CDATE).ExecuteCommandAsync();
                    if (delect <= 0)
                    {
                        await DBProvider.MainDB.RollbackTranAsync();
                        functionResult.Success = false;
                        functionResult.Content = "开启失败，未能查询到该数据或sql执行失败";
                    }
                    await DBProvider.MainDB.CommitTranAsync();
                    functionResult.Success = true;
                    functionResult.Content = "开启成功";
                    functionResult.Datas = null;
                }
                else if (data.CTYPE == "关闭")
                {
                    TBL_EAM_PM_WC_DATE datas = new TBL_EAM_PM_WC_DATE()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        CWC_ID = data.CWC_ID,
                        CYEAR = data.CYEAR,
                        CMONTH = data.CMONTH,
                        CDATE = data.CDATE,
                        CSHIFT = data.CSHIFT,
                        CSTART_DATE = data.CSHIFT == "白班" ? DateTime.Parse(data.CDATE.ToString("yyyy-MM-dd") + " 08:00:00") : DateTime.Parse(data.CDATE.ToString("yyyy-MM-dd") + " 20:00:00"),
                        CEND_DATE = data.CSHIFT == "白班" ? DateTime.Parse(data.CDATE.ToString("yyyy-MM-dd") + " 20:00:00") : DateTime.Parse(data.CDATE.AddDays(1).ToString("yyyy-MM-dd") + " 08:00:00"),
                    };

                    var insert = await DBProvider.MainDB.Insertable<TBL_EAM_PM_WC_DATE>(datas).ExecuteCommandAsync();
                    if (insert <= 0)
                    {
                        await DBProvider.MainDB.RollbackTranAsync();
                        functionResult.Success = false;
                        functionResult.Content = "关闭失败，sql执行失败";
                    }

                    await DBProvider.MainDB.CommitTranAsync();
                    functionResult.Success = true;
                    functionResult.Content = "关闭成功";
                    functionResult.Datas = null;
                }
                else
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "类型输入失败";
                    return functionResult;
                }
                var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x=>x.CUSER_NAME == CurrentUserName).FirstAsync();
                var wcinfo = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x=>x.CID == data.CWC_ID).FirstAsync();
                string logdata = $"用户({user?.CUSER_NAME}){user?.CDISPLAY_NAME}在{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} {data.CTYPE}了设备({wcinfo.CWC_NO}){wcinfo.CWC_NAME} 在{data.CDATE} {data.CSHIFT}的点检任务生成";
                TBL_SYS_LOG log = new TBL_SYS_LOG() { CLOG_TYPE = "INSPECTIONSTATE" };
                log.CLOG_RECORD = logdata;
                await DBProvider.MainDB.Insertable(log).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

    }
}
