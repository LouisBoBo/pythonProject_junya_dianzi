using CI.Server.Infrastructure;
using CI.Server.Plugins.Common;
using CI.Server.Plugins.SPC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// SPC预警通知
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class WarningNoticeController : BaseRepository<TBL_UD_DF_WARNING_MESSAGE>
    {
        public WarningNoticeController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取SPC预警通知日志
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        /// <param name="msgType">消息类型(0:全部,1:站内消息,10:企业邮箱,20:致信)</param>
        /// <param name="module">模块(null:全部,0:SPC,1:中间品,2:成品,3:来料,4:设计产能,5:认证产能)</param>
        /// <param name="status">发送状态(0:全部,1:待发送,2:已发送,3:发送失败)</param>
        /// <param name="isRead">是否已读(null:全部,0:未读,1:已读)</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, int start, int length, int msgType, string module, int status, int? isRead, DateTime? startTime, DateTime? endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_UD_DF_WARNING_MESSAGE, TBL_UD_DF_WARNING_MESSAGE_USER, TBL_SYS_USER, TBL_UD_DF_WARNING_MODULE, TBL_UD_DF_WARNING_SOLUTION, TBL_SYS_USER>();

                exp.And((a, b, c, d, e, f) => a.CSTATE == "A");

                if (!string.IsNullOrWhiteSpace(condition))
                {
                    exp.And((a, b, c, d, e, f) => a.CTITLE.Contains(condition) || a.CSUB_TITLE.Contains(condition) || a.CCONTENT.Contains(condition) || c.CDISPLAY_NAME.Contains(condition) || f.CDISPLAY_NAME.Contains(condition) || e.CREASON.Contains(condition) || e.CSOLUTION.Contains(condition));
                }
                if (msgType > 0)
                {
                    exp.And((a, b, c, d, e, f) => a.CMESSAGE_TYPE == msgType);
                }
                if (!string.IsNullOrWhiteSpace(module))
                {
                    exp.And((a, b, c, d, e, f) => a.CMODULE == module);
                }
                if (status > 0)
                {
                    exp.And((a, b, c, d, e, f) => b.CSTATUS == status);
                }
                if (isRead != null)
                {
                    exp.And((a, b, c, d, e, f) => b.CIS_READ == status);
                }
                if (startTime != null && endTime != null)
                {
                    exp.And((a, b, c, d, e, f) => a.CDATETIME_CREATED.Date >= startTime.Value.Date && a.CDATETIME_CREATED.Date <= endTime.Value.Date);
                }

                RefAsync<int> totalNumber = 0;

                var list = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING_MESSAGE>()
                    .LeftJoin<TBL_UD_DF_WARNING_MESSAGE_USER>((a, b) => a.CID == b.CMESSAGE_ID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c) => b.CUSER_ID == c.CID)
                    .LeftJoin<TBL_UD_DF_WARNING_MODULE>((a, b, c, d) => a.CMODULE == d.CCODE)
                    .LeftJoin<TBL_UD_DF_WARNING_SOLUTION>((a, b, c, d, e) => a.CID == e.CMESSAGE_ID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f) => e.CREPLIED_BY == f.CID)
                    .Where(exp.ToExpression())
                    .GroupBy((a, b, c, d, e, f) => new { a.CID, a.CDATETIME_CREATED, b.CSTATUS, a.CTITLE, a.CSUB_TITLE, a.CCONTENT, a.CMESSAGE_TYPE, a.CMODULE, d.CNAME, b.CDESC, f.CDISPLAY_NAME, e.CREPLIED_DATE, e.CREASON, e.CSOLUTION })
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f) => new
                    {
                        a.CID,
                        CDISPLAY_NAME = SqlFunc.Subqueryable<TBL_SYS_USER>().InnerJoin<TBL_UD_DF_WARNING_MESSAGE_USER>((t1, t2) => t1.CID == t2.CUSER_ID).Where((t1, t2) => t2.CMESSAGE_ID == a.CID && t2.CSTATUS == b.CSTATUS).SelectStringJoin((t1, t2) => t1.CDISPLAY_NAME, ","),
                        CSEND_TIME = a.CDATETIME_CREATED,
                        b.CSTATUS,
                        a.CTITLE,
                        a.CSUB_TITLE,
                        a.CCONTENT,
                        a.CMESSAGE_TYPE,
                        a.CMODULE,
                        CMODULE_NAME = d.CNAME,
                        b.CDESC,
                        CREPLIED_BY = f.CDISPLAY_NAME,
                        e.CREPLIED_DATE,
                        e.CREASON,
                        e.CSOLUTION
                    })
                    .ToOffsetPageAsync(start, length, totalNumber);

                rst.TotalRows = totalNumber;
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据用户获取SPC预警消息列表
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        /// <param name="msgType">消息类型(0:全部,1:站内消息,10:企业邮箱,20:致信)</param>
        [HttpGet]
        public async Task<FunctionResult> GetListByUser(string condition, int start, int length, int msgType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentUserName) || CurrentUserName == "UNKNOWN")
                {
                    throw new Exception("找不到用户账号信息！");
                }

                RefAsync<int> totalNumber = 0;
                var list = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING_MESSAGE_USER>()
                    .InnerJoin<TBL_SYS_USER>((a, b) => a.CUSER_ID == b.CID)
                    .InnerJoin<TBL_UD_DF_WARNING_MESSAGE>((a, b, c) => a.CMESSAGE_ID == c.CID)
                    .LeftJoin<TBL_UD_DF_WARNING_MODULE>((a, b, c, d) => c.CMODULE == d.CCODE)
                    .Where((a, b, c, d) => a.CSTATE == "A" && a.CSTATUS == 2 && a.CIS_READ == 0 && b.CUSER_NAME == CurrentUserName && (msgType == 0 || c.CMESSAGE_TYPE == msgType) && (c.CTITLE.Contains(condition) || c.CSUB_TITLE.Contains(condition) || c.CCONTENT.Contains(condition) || b.CDISPLAY_NAME.Contains(condition)))
                    .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .OrderBy((a, b, c, d) => a.CSEND_TIME, OrderByType.Desc)
                    .Select((a, b, c, d) => new
                    {
                        a.CID,
                        b.CDISPLAY_NAME,
                        CSEND_TIME = a.CDATETIME_CREATED.ToString("HH:mm"),
                        a.CSTATUS,
                        a.CIS_READ,
                        c.CTITLE,
                        c.CSUB_TITLE,
                        c.CCONTENT,
                        c.CMESSAGE_TYPE,
                        c.CMODULE,
                        CMODULE_NAME = d.CNAME
                    })
                    .ToOffsetPageAsync(start, length, totalNumber);

                rst.TotalRows = totalNumber;
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新已读消息
        /// </summary>
        /// <param name="model">消息实体</param>
        [HttpPost]
        public async Task<FunctionResult> UpdateReadMessageByUser(TBL_UD_DF_WARNING_MESSAGE_USER model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                model.CIS_READ = 1;
                model.CDATETIME_MODIFIED = DateTime.Now;
                await DBProvider.MainDB.Updateable(model).UpdateColumns(t => new { t.CIS_READ, t.CDATETIME_MODIFIED }).ExecuteCommandAsync();

                rst.Content = "更新成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取SPC预警通知日志
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="msgType">消息类型(0:全部,1:站内消息,10:企业邮箱,20:致信)</param>
        /// <param name="module">模块(null:全部,0:SPC,1:中间品,2:成品,3:来料,4:设计产能,5:认证产能)</param>
        /// <param name="status">发送状态(0:全部,1:待发送,2:已发送,3:发送失败)</param>
        /// <param name="isRead">是否已读(null:全部,0:未读,1:已读)</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        [HttpGet]
        public async Task<ActionResult> DownloadFile(string condition, int msgType, string module, int status, int? isRead, DateTime? startTime, DateTime? endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_UD_DF_WARNING_MESSAGE, TBL_UD_DF_WARNING_MESSAGE_USER, TBL_SYS_USER, TBL_UD_DF_WARNING_MODULE>();

                exp.And((a, b, c, d) => a.CSTATE == "A");

                if (!string.IsNullOrWhiteSpace(condition))
                {
                    exp.And((a, b, c, d) => a.CTITLE.Contains(condition) || a.CSUB_TITLE.Contains(condition) || a.CCONTENT.Contains(condition) || c.CDISPLAY_NAME.Contains(condition));
                }
                if (msgType > 0)
                {
                    exp.And((a, b, c, d) => a.CMESSAGE_TYPE == msgType);
                }
                if (!string.IsNullOrWhiteSpace(module))
                {
                    exp.And((a, b, c, d) => a.CMODULE == module);
                }
                if (status > 0)
                {
                    exp.And((a, b, c, d) => b.CSTATUS == status);
                }
                if (isRead != null)
                {
                    exp.And((a, b, c, d) => b.CIS_READ == status);
                }
                if (startTime != null && endTime != null)
                {
                    exp.And((a, b, c, d) => a.CDATETIME_CREATED.Date >= startTime.Value.Date && a.CDATETIME_CREATED.Date <= endTime.Value.Date);
                }

                var list = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING_MESSAGE>()
                    .LeftJoin<TBL_UD_DF_WARNING_MESSAGE_USER>((a, b) => a.CID == b.CMESSAGE_ID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c) => b.CUSER_ID == c.CID)
                    .LeftJoin<TBL_UD_DF_WARNING_MODULE>((a, b, c, d) => a.CMODULE == d.CCODE)
                    .Where(exp.ToExpression())
                    .GroupBy((a, b, c, d) => new { a.CID, a.CDATETIME_CREATED, b.CSTATUS, a.CTITLE, a.CSUB_TITLE, a.CCONTENT, a.CMESSAGE_TYPE, a.CMODULE, d.CNAME, b.CDESC })
                    .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d) => new
                    {
                        模块 = d.CNAME,
                        标题 = a.CTITLE,
                        正文 = a.CCONTENT,
                        接收人 = SqlFunc.Subqueryable<TBL_SYS_USER>().InnerJoin<TBL_UD_DF_WARNING_MESSAGE_USER>((t1, t2) => t1.CID == t2.CUSER_ID).Where((t1, t2) => t2.CMESSAGE_ID == a.CID).SelectStringJoin((t1, t2) => t1.CDISPLAY_NAME, ","),
                        消息类型 = SqlFunc.IIF(a.CMESSAGE_TYPE == 10, "邮件", SqlFunc.IIF(a.CMESSAGE_TYPE == 20, "致信", "站内")),
                        消息状态 = SqlFunc.IIF(b.CSTATUS == 2, "发送成功", SqlFunc.IIF(b.CSTATUS == 3, "发送失败", "待发送")),
                        发送时间 = a.CDATETIME_CREATED,
                        备注 = b.CDESC
                    })
                    .ToListAsync();

                Dictionary<int, int> columnWidth = new Dictionary<int, int>
                {
                    { 0, 12 * 256 },
                    { 1, 20 * 256 },
                    { 2, 30 * 256 },
                    { 3, 12 * 256 },
                    { 4, 12 * 256 },
                    { 5, 12 * 256 },
                    { 6, 20 * 256 },
                    { 7, 30 * 256 }
                };

                var bytes = ExcelHelper.ExportToFile(list, columnWidth);

                // .xlsx文件对应的Mime信息
                var mime = new FileExtensionContentTypeProvider().Mappings[".xlsx"];

                return File(bytes, mime, $"预警通知日志-{DateTime.Now:yyyyMMdd}.xlsx");
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return Json(rst);
        }

        /// <summary>
        /// 保存SPC预警原因分析和改善措施
        /// </summary>
        /// <param name="model">参数实体</param>
        [HttpPost]
        public async Task<FunctionResult> SaveSolution(EarlyWarnSolutionRequestModel model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_MESSAGE>().AnyAsync(t => t.CID == model.CID))
                {
                    throw new Exception("找不到预警消息记录");
                }
                var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().FirstAsync(t => t.CUSER_NAME == CurrentUserName);
                if (user == null)
                {
                    throw new Exception("找不到用户信息");
                }

                var solution = await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_SOLUTION>().FirstAsync(t => t.CMESSAGE_ID == model.CID);

                if (solution == null)
                {
                    solution = new TBL_UD_DF_WARNING_SOLUTION
                    {
                        CMESSAGE_ID = model.CID,
                        CREPLIED_BY = user.CID,
                        CREPLIED_DATE = DateTime.Now,
                        CREASON = model.CREASON,
                        CSOLUTION = model.CSOLUTION
                    };
                    await DBProvider.MainDB.Insertable(solution).ExecuteCommandAsync();
                }
                else
                {
                    solution.CREPLIED_BY = user.CID;
                    solution.CREPLIED_DATE = DateTime.Now;
                    solution.CREASON = model.CREASON;
                    solution.CSOLUTION = model.CSOLUTION;
                    await DBProvider.MainDB.Updateable(solution).ExecuteCommandAsync();
                }

                rst.Content = "保存成功";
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
