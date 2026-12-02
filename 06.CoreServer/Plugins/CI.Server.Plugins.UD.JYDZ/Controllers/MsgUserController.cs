using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 消息推送人员管理
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class MsgUserController : BaseRepository<TBL_MSG_USER>
    {
        public MsgUserController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        [HttpGet]
        public async Task<FunctionResult> GetMsgUserList(string account, string userName, string userType, int pageIndex, int pageSize)
        {
            var rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MSG_USER, TBL_SYS_USER>((a, b) => new object[]
                    { JoinType.Left, a.CUSER_ID == b.CID })
                    .Where(a => a.CSTATE == "A")
                    .WhereIF(!string.IsNullOrWhiteSpace(account), (a, b) => a.CACCOUNT.Contains(account))
                    .WhereIF(!string.IsNullOrWhiteSpace(userName), (a, b) => a.CUSER_NAME.Contains(userName))
                    .WhereIF(!string.IsNullOrWhiteSpace(userType), (a, b) => a.CUSER_TYPE == userType)
                    .OrderBy((a, b) => a.CACCOUNT)
                    .Select((a, b) => new TBL_MSG_USER
                    {
                        CID = a.CID,
                        CACCOUNT = a.CACCOUNT,
                        CUSER_NAME = a.CUSER_NAME,
                        CUSER_TYPE = a.CUSER_TYPE,
                        CUSER_ID = a.CUSER_ID,
                        CSYS_USER_NAME = b.CDISPLAY_NAME
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public async Task<FunctionResult> GetMsgUserOptions()
        {
            var rst = new FunctionResult();
            try
            {
                var types = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                    .Where(a => a.CSTATE == "A" && a.CPARENT == "MSG_TYPE")
                    .OrderBy(a => a.CSEQ)
                    .Select(a => new { value = a.CDIC_CODE, label = a.CDIC_NAME })
                    .ToListAsync();
                var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                    .Where(a => a.CSTATE == "A")
                    .OrderBy(a => a.CDISPLAY_NAME)
                    .Select(a => new { value = a.CID, label = a.CDISPLAY_NAME })
                    .ToListAsync();
                rst.Success = true;
                rst.Datas = new { types, users };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpPost]
        public async Task<FunctionResult> AddMsgUser(TBL_MSG_USER model)
        {
            var rst = new FunctionResult();
            try
            {
                var validation = await ValidateModel(model, null);
                if (validation != null) return validation;
                model.CID = YitIdHelper.NextId();
                model.CSTATE = "A";
                model.CDATETIME_CREATED = DateTime.Now;
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                await DBProvider.MainDB.Insertable(model).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpPost]
        public async Task<FunctionResult> UpdateMsgUser(TBL_MSG_USER model)
        {
            var rst = new FunctionResult();
            try
            {
                var item = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => a.CID == model.CID && a.CSTATE == "A").FirstAsync();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = "推送人员不存在或已删除！";
                    return rst;
                }
                var validation = await ValidateModel(model, model.CID);
                if (validation != null) return validation;
                item.CACCOUNT = model.CACCOUNT.Trim();
                item.CUSER_NAME = model.CUSER_NAME.Trim();
                item.CUSER_TYPE = model.CUSER_TYPE;
                item.CUSER_ID = model.CUSER_ID;
                item.CUSER_MODIFIED = CurrentUserName;
                item.CDATETIME_MODIFIED = DateTime.Now;
                await DBProvider.MainDB.Updateable(item).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = "修改成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpPost]
        public async Task<FunctionResult> DeleteMsgUser(TBL_MSG_USER model)
        {
            var rst = new FunctionResult();
            try
            {
                var count = await DBProvider.MainDB.Updateable<TBL_MSG_USER>()
                    .SetColumns(a => new TBL_MSG_USER { CSTATE = "D", CUSER_MODIFIED = CurrentUserName, CDATETIME_MODIFIED = DateTime.Now })
                    .Where(a => a.CID == model.CID && a.CSTATE == "A")
                    .ExecuteCommandAsync();
                rst.Success = count > 0;
                rst.Content = count > 0 ? "删除成功！" : "删除失败！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        private async Task<FunctionResult> ValidateModel(TBL_MSG_USER model, long? excludeId)
        {
            if (string.IsNullOrWhiteSpace(model.CACCOUNT)) return Failure("推送账号不能为空！");
            if (string.IsNullOrWhiteSpace(model.CUSER_NAME)) return Failure("姓名不能为空！");
            if (string.IsNullOrWhiteSpace(model.CUSER_TYPE)) return Failure("类型不能为空！");
            model.CACCOUNT = model.CACCOUNT.Trim();
            model.CUSER_NAME = model.CUSER_NAME.Trim();
            var accountQuery = DBProvider.MainDB.Queryable<TBL_MSG_USER>()
                .Where(a => a.CSTATE == "A" && a.CACCOUNT == model.CACCOUNT)
                .WhereIF(excludeId.HasValue, a => a.CID != excludeId.Value);
            if (await accountQuery.AnyAsync())
                return Failure($"推送账号[{model.CACCOUNT}]已存在！");

            if (model.CUSER_ID.HasValue)
            {
                var userQuery = DBProvider.MainDB.Queryable<TBL_MSG_USER>()
                    .Where(a => a.CSTATE == "A" && a.CUSER_ID == model.CUSER_ID)
                    .WhereIF(excludeId.HasValue, a => a.CID != excludeId.Value);
                if (await userQuery.AnyAsync())
                    return Failure("该系统账号已关联其他推送账号！");
            }
            return null;
        }

        private static FunctionResult Failure(string content) => new FunctionResult { Success = false, Content = content };
    }
}
