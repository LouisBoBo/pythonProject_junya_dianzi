using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 公共服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class DrillHandoverController : BaseRepository<TBL_EAP_DRILL_HANDOVER>
    {
        public DrillHandoverController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpPost]
        public async Task<FunctionResult> AddDatas(TBL_EAP_DRILL_HANDOVER model)
        {
            FunctionResult rst = new FunctionResult();
            if (string.IsNullOrEmpty(model.CUSER_NAME))
            {
                rst.Success = false;
                rst.Content = "用户不能为空！";
                return rst;
            }
            string date = Convert.ToDateTime(model.CSHIFT_DATE).ToString("yyyy-MM-dd");
            if (string.IsNullOrEmpty(model.CSHIFT_NO))
            {
                rst.Success = false;
                rst.Content = "班次不能为空！";
                return rst;
            }
            var datas = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(a => a.CID == model.CWC_ID).First();
            if (datas == null)
            {
                rst.Success = false;
                rst.Content = $"{model.CWC_ID}设备ID在系统不存在！";
                return rst;
            }
            try
            {
                TBL_EAP_DRILL_HANDOVER entity = DBProvider.MainDB.Queryable<TBL_EAP_DRILL_HANDOVER>().Where(a => a.CWC_ID == model.CWC_ID && a.CSHIFT_DATE == date && a.CSHIFT_NO == model.CSHIFT_NO).First();
                if (entity == null)
                {
                    model.CUSER_CREATED = model.CUSER_NAME;
                    model.CDATETIME_CREATED = DateTime.Now;
                    var res = DBProvider.MainDB.Insertable<TBL_EAP_DRILL_HANDOVER>(model).ExecuteCommand();
                    if (res > 0)
                    {
                        rst.Content = "新增成功";
                    }
                    else
                    {
                        rst.Content = "新增失败";
                        rst.Success = false;
                    }
                }
                else
                {
                    entity.CUSER_NAME = model.CUSER_NAME;
                    entity.CUSER_MODIFIED = model.CUSER_NAME;
                    entity.CDATETIME_MODIFIED = DateTime.Now;
                    var res = DBProvider.MainDB.Updateable<TBL_EAP_DRILL_HANDOVER>(entity).ExecuteCommand();
                    if (res > 0)
                    {
                        rst.Content = "更新成功";
                    }
                    else
                    {
                        rst.Content = "更新失败";
                        rst.Success = false;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "新增失败，原因：" + ex.Message;
                throw;
            }
            return rst;
        }
        /// <summary>
        /// APP历史记录
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_DRILL_HANDOVER, TBL_BD_WC, TBL_SYS_USER>((a, b, c) => new object[] {
                    JoinType.Left, a.CWC_ID==b.CID, JoinType.Left, a.CUSER_CREATED==c.CUSER_NAME})
                    .Where((a, b, c) => SqlFunc.ToDate(a.CSHIFT_DATE) >= startTime && SqlFunc.ToDate(a.CSHIFT_DATE) <= endTime)
                    .WhereIF(condition != "", (a, b, c) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(condition))
                    .Select((a, b, c) => new
                    {
                        a.CID,
                        a.CWC_ID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        a.CSHIFT_DATE,
                        a.CSHIFT_NO,
                        c.CDISPLAY_NAME,
                        a.CREMARK
                    })
                   .OrderBy(a => a.CSHIFT_DATE, SqlSugar.OrderByType.Desc)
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
