using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Domain.Enums;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Plugins.UD.JYDZ.DTO.TestFixture;
using CI.Server.Plugins.UD.JYDZ.Models;
using CI.Server.Plugins.UD.JYDZ.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 设备/药水异常数据
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class AbnormalDataController : BaseRepository<TBL_ABNORMAL_DATA>
    {
        private readonly IStorageService _storageService;

        public AbnormalDataController(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IStorageService storageService)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            _storageService = storageService;
        }

        /// <summary>
        /// 设备/药水异常数据分页查询：支持日期区间、异常类型、处理状态、生产料号、LOT卡号筛选，按创建时间倒序。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetAbnormalDataList(string? startDate, string? endDate, int? abnormalType,
            int? handleState, string? itemNo, string? lotNo, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildAbnormalDataQuery(db, startDate, endDate, abnormalType, handleState, itemNo, lotNo)
                    .Select(a => new AbnormalDataListDto
                    {
                        CID = a.CID,
                        abnormalType = a.CABNORMAL_TYPE,
                        abnormalDesc = a.CABNORMAL_DESC,
                        handleAccount = a.CHANDLE_BY,
                        handleUser = a.CHANDLE_BY_NAME,
                        handleDate = a.CHANDLE_DATE,
                        handleState = a.CHANDLE_STATE,
                        relateSoftwareMethod = a.CRELATE_SOFTWARE_METHOD,
                        influenceLotNo = a.CINFLUENCE_LOT_NO,
                        influenceItemNo = a.CINFLUENCE_ITEM_NO,
                        createdTime = a.CDATETIME_CREATED
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                await FillHandleUserNamesAsync(rows);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 导出用：按查询条件返回全部设备/药水异常数据（不分页），供前端生成 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetAbnormalDataListExport(string? startDate, string? endDate,
            int? abnormalType, int? handleState, string? itemNo, string? lotNo)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildAbnormalDataQuery(db, startDate, endDate, abnormalType, handleState, itemNo, lotNo)
                    .Select(a => new AbnormalDataListDto
                    {
                        CID = a.CID,
                        abnormalType = a.CABNORMAL_TYPE,
                        abnormalDesc = a.CABNORMAL_DESC,
                        handleAccount = a.CHANDLE_BY,
                        handleUser = a.CHANDLE_BY_NAME,
                        handleDate = a.CHANDLE_DATE,
                        handleState = a.CHANDLE_STATE,
                        relateSoftwareMethod = a.CRELATE_SOFTWARE_METHOD,
                        influenceLotNo = a.CINFLUENCE_LOT_NO,
                        influenceItemNo = a.CINFLUENCE_ITEM_NO,
                        createdTime = a.CDATETIME_CREATED
                    })
                    .ToListAsync();

                await FillHandleUserNamesAsync(rows);

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 处理异常数据：回填受影响生产料号、受影响LOT卡号、涉及软件评估处理方案，状态改为已处理。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> FinishHandleAbnormalData(AbnormalDataHandleRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("处理参数不能为空。");
                if (dto.id <= 0)
                    throw new Exception("异常数据不能为空。");
                if (string.IsNullOrWhiteSpace(dto.relateSoftwareMethod))
                    throw new Exception("涉及软件评估处理方案不能为空。");

                var db = DBProvider.MainDB;
                var data = await db.Queryable<TBL_ABNORMAL_DATA>()
                    .Where(x => x.CID == dto.id && x.CSTATE == "A")
                    .FirstAsync();
                if (data == null)
                    throw new Exception("异常数据不存在，请刷新列表后重试。");
                if (data.CHANDLE_STATE == 1)
                    throw new Exception("该异常数据已处理，请勿重复提交。");

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                var displayName = await GetCurrentDisplayNameAsync();
                var influenceItemNo = dto.influenceItemNo?.Trim() ?? string.Empty;
                var influenceLotNo = dto.influenceLotNo?.Trim() ?? string.Empty;
                var relateSoftwareMethod = dto.relateSoftwareMethod.Trim();

                await db.Updateable<TBL_ABNORMAL_DATA>()
                    .SetColumns(x => new TBL_ABNORMAL_DATA
                    {
                        CINFLUENCE_ITEM_NO = influenceItemNo,
                        CINFLUENCE_LOT_NO = influenceLotNo,
                        CRELATE_SOFTWARE_METHOD = relateSoftwareMethod,
                        CHANDLE_STATE = 1,
                        CHANDLE_BY = account,
                        CHANDLE_BY_NAME = displayName,
                        CHANDLE_DATE = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == data.CID)
                    .ExecuteCommandAsync();

                result.Success = true;
                result.Content = "处理成功！";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装异常数据查询：按日期区间（创建时间）、异常类型、处理状态、受影响生产料号、受影响LOT卡号筛选，
        /// 并按创建时间倒序，保证分页与导出顺序一致。
        /// </summary>
        private ISugarQueryable<TBL_ABNORMAL_DATA> BuildAbnormalDataQuery(ISqlSugarClient db, string? startDate,
            string? endDate, int? abnormalType, int? handleState, string? itemNo, string? lotNo)
        {
            var query = db.Queryable<TBL_ABNORMAL_DATA>()
                .Where(a => a.CSTATE == "A");

            if (abnormalType.HasValue)
            {
                var type = abnormalType.Value;
                query = query.Where(a => a.CABNORMAL_TYPE == type);
            }
            if (handleState.HasValue)
            {
                var state = handleState.Value;
                query = query.Where(a => a.CHANDLE_STATE == state);
            }
            if (!string.IsNullOrWhiteSpace(itemNo))
                query = query.Where(a => a.CINFLUENCE_ITEM_NO == itemNo);
            if (!string.IsNullOrWhiteSpace(lotNo))
                query = query.Where(a => a.CINFLUENCE_LOT_NO == lotNo);

            if (DateTime.TryParse(startDate, out var from))
                query = query.Where(a => a.CDATETIME_CREATED >= from.Date);
            if (DateTime.TryParse(endDate, out var to))
                query = query.Where(a => a.CDATETIME_CREATED <= to.Date.AddDays(1).AddSeconds(-1));

            return query.OrderByDescending(a => a.CDATETIME_CREATED);
        }

        /// <summary>
        /// 处理人显示名：按工号关联 TBL_SYS_USER.CUSER_NAME，关联上取 CDISPLAY_NAME，未关联上保留记录中的姓名。
        /// </summary>
        private async Task FillHandleUserNamesAsync(List<AbnormalDataListDto> rows)
        {
            if (rows == null || rows.Count == 0) return;

            var accounts = rows
                .Select(x => x.handleAccount)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!.Trim())
                .Distinct()
                .ToList();
            if (accounts.Count == 0) return;

            var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && accounts.Contains(x.CUSER_NAME))
                .Select(x => new { x.CUSER_NAME, x.CDISPLAY_NAME })
                .ToListAsync();

            var displayNames = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.CUSER_NAME) || string.IsNullOrWhiteSpace(user.CDISPLAY_NAME))
                    continue;
                var key = user.CUSER_NAME.Trim();
                if (!displayNames.ContainsKey(key))
                    displayNames[key] = user.CDISPLAY_NAME;
            }
            if (displayNames.Count == 0) return;

            foreach (var row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.handleAccount))
                    continue;
                if (displayNames.TryGetValue(row.handleAccount.Trim(), out var displayName))
                    row.handleUser = displayName;
            }
        }

        /// <summary>
        /// 获取当前登录账号并统一转为小写；未取到有效账号时使用默认账号 00000001。
        /// </summary>
        private string GetCurrentAccount()
        {
            var account = CurrentUserName?.Trim().ToLower();
            return string.IsNullOrEmpty(account) || account == "unknown" || account == "undefined" ? "00000001" : account;
        }

        /// <summary>
        /// 读取当前登录人姓名，缺少姓名声明时回退到登录账号。
        /// </summary>
        private async Task<string> GetCurrentDisplayNameAsync()
        {
            var account = GetCurrentAccount();
            var displayName = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && x.CUSER_NAME.ToLower() == account)
                .Select(x => x.CDISPLAY_NAME)
                .FirstAsync();

            return string.IsNullOrWhiteSpace(displayName) ? account : displayName;
        }

        /// <summary>
        /// 生产料号下拉：按关键字模糊匹配 TBL_BD_ITEM.CITEM_NAME，按 CITEM_NO 升序取前 number 条。
        /// 移植自 /api/sfc/ws/Report/GetItems，供本模块查询条件和处理弹窗的料号下拉使用。
        /// </summary>
        [HttpGet]
        public dynamic GetItems(string? condition, int number)
        {
            var result = new FunctionResult();
            try
            {
                var keyword = condition?.Trim() ?? string.Empty;
                var top = number <= 0 ? 100 : number;

                var datas = DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .Where(a => a.CSTATE == "A" && a.CITEM_SOURCE == "M")
                    .WhereIF(keyword != "", a => SqlFunc.IsNull(a.CITEM_NAME, "").Contains(keyword))
                    .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
                    .Select(a => new
                    {
                        CITEM_ID = a.CID,
                        a.CITEM_NO
                    })
                    .Take(top)
                    .ToList();

                result.Success = true;
                result.Datas = datas;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// LOT卡号下拉：按生产料号（TBL_MO.CITEM_ID）联动，按 CID 倒序取前 number 条，支持卡号模糊匹配。
        /// 移植自 /api/sfc/ws/Report/GetLotNoByItemId，供本模块查询条件和处理弹窗的LOT卡号下拉使用。
        /// </summary>
        [HttpGet]
        public dynamic GetLotNoByItemId(long itemId, string? condition, int number)
        {
            var result = new FunctionResult();
            try
            {
                var top = number <= 0 ? 100 : number;
                var keyword = $"%{condition?.Trim() ?? string.Empty}%";

                var datas = DBProvider.MainDB.Ado.GetDataTable(
                    $"select top({top}) CORDER_NO from TBL_MO where CITEM_ID=@itemId and CORDER_NO like @condition order by CID desc",
                    new SugarParameter[]
                    {
                        new SugarParameter("@itemId", itemId),
                        new SugarParameter("@condition", keyword)
                    });

                result.Success = true;
                result.Datas = datas;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }
    }

    /// <summary>
    /// 设备/药水异常数据处理请求
    /// </summary>
    public class AbnormalDataHandleRequestDto
    {
        /// <summary>
        /// 异常数据ID，关联TBL_ABNORMAL_DATA.CID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 受影响生产料号
        /// </summary>
        public string? influenceItemNo { get; set; }

        /// <summary>
        /// 受影响LOT卡号
        /// </summary>
        public string? influenceLotNo { get; set; }

        /// <summary>
        /// 涉及软件评估处理方案
        /// </summary>
        public string? relateSoftwareMethod { get; set; }
    }

    /// <summary>
    /// 设备/药水异常数据列表行
    /// </summary>
    public class AbnormalDataListDto
    {
        /// <summary>
        /// 异常数据ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 异常类型：0-设备异常，1-药水异常
        /// </summary>
        public int? abnormalType { get; set; }

        /// <summary>
        /// 异常简介
        /// </summary>
        public string? abnormalDesc { get; set; }

        /// <summary>
        /// 处理人工号
        /// </summary>
        public string? handleAccount { get; set; }

        /// <summary>
        /// 处理人姓名
        /// </summary>
        public string? handleUser { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        public DateTime? handleDate { get; set; }

        /// <summary>
        /// 处理状态：0-未处理，1-已处理
        /// </summary>
        public int? handleState { get; set; }

        /// <summary>
        /// 涉及软件评估处理方案
        /// </summary>
        public string? relateSoftwareMethod { get; set; }

        /// <summary>
        /// 受影响LOT号
        /// </summary>
        public string? influenceLotNo { get; set; }

        /// <summary>
        /// 受影响生产料号
        /// </summary>
        public string? influenceItemNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? createdTime { get; set; }
    }
}
