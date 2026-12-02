using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class TimeSectionController : BaseRepository<TBL_BD_TIME_SECTION>
    {
        private readonly IConfiguration _configuration;

        public TimeSectionController(IUnitOfWork unitOfWork,
       IHttpContextAccessor httpContext,
       IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {

        }
        [HttpGet]
        public override async Task<FunctionResult> GetAll(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;
                    var datas = await db.Queryable<TBL_BD_TIME_SECTION, TBL_SYS_DICTIONARY>((a, b) => new object[] 
                    {
                        JoinType.Left, a.CTYPE == b.CID 
                    })
                    .Where((a, b) => (SqlFunc.IsNull(a.CSTART_TIME, "") + SqlFunc.IsNull(a.CEND_TIME, "")).Contains(condition))
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, SqlSugar.OrderByType.Desc)
                    .Select((a, b) => new TBL_BD_TIME_SECTION
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTYPE_CODE = b.CDIC_CODE,
                        CTYPE_NAME = b.CDIC_NAME
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                    rst.TotalRows = totalCount;
                    rst.Success = true;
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
        [HttpGet]
        public async Task<FunctionResult> GetTimeByShiftID(long shiftCID, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db= DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;
                    var datas = await db.Queryable<
                        TBL_BD_SHIFT_TIME, 
                        TBL_BD_TIME_SECTION, 
                        TBL_SYS_DICTIONARY>((a, b, c) => new object[] 
                        { 
                            JoinType.Left, a.CTIME_SECTION_ID == b.CID, 
                            JoinType.Left, b.CTYPE == c.CID 
                        })
                    .Where((a, b, c) => a.CSHIFT_ID == shiftCID)
                     .OrderBy((a, b, c) => a.CSEQ, SqlSugar.OrderByType.Asc)
                     .Select((a, b, c) => new TBL_BD_TIME_SECTION
                     {
                         CID = SqlFunc.GetSelfAndAutoFill(b.CID),
                         CSEQ = (int)a.CSEQ,
                         CTYPE_CODE = c.CDIC_CODE,
                         CTYPE_NAME = c.CDIC_NAME
                     })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                    rst.TotalRows = totalCount;
                    rst.Success = true;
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
        [HttpPost]
        public async Task<FunctionResult> AddTime(List<TBL_BD_TIME_SECTION> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    if (list.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "没有任何可添加的数据";
                    }
                    else
                    {
                        int result = 0;
                        await db.Ado.BeginTranAsync();
                        result =await db.Insertable<TBL_BD_TIME_SECTION>(list).ExecuteCommandAsync();
                        if (result > 0)
                        {
                            rst.Success = true;
                            rst.Content = "更新成功！";
                        }
                        else
                        {
                          await  db.Ado.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = "更新失败！";
                            return rst;
                        }
                       await db.Ado.CommitTranAsync();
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
        [HttpPost]
        public async Task<FunctionResult> UpdateTime(List<TBL_BD_TIME_SECTION> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    if (list.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "没有任何可更新的数据";
                    }
                    else
                    {
                        int result = 0;
                        result = await db.Updateable<TBL_BD_TIME_SECTION>(list).ExecuteCommandAsync();
                        if (result > 0)
                        {
                            rst.Success = true;
                            rst.Content = "更新成功！";
                        }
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
        [HttpGet]
        public async Task<FunctionResult> GetShiftTimeByShiftID(long shiftID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var datas =await db.Queryable<TBL_BD_SHIFT_TIME>()
                   .Where(x => x.CSHIFT_ID == shiftID)
                   .OrderBy(x => x.CSEQ, OrderByType.Asc).ToListAsync();
                    rst.Datas = datas;
                    rst.Content = "";
                    rst.Success = true;
                    rst.TotalRows = datas.Count;
                }                   
            }
            catch (Exception ex)
            {
                rst.Content = ex.Message.ToString();
                rst.Success = false;
                return rst;
            }
            return rst;
        }
        [HttpPost]
        public async Task<FunctionResult> AddShiftTime(List<TBL_BD_SHIFT_TIME> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    int result = 0;
                    await db.Ado.BeginTranAsync();
                    result =await db.Insertable<TBL_BD_SHIFT_TIME>(list).ExecuteCommandAsync();
                    rst.Success = true;
                    if (result == 0)
                    {
                        rst.Content = "添加失败！";
                        rst.Success = false;
                        await db.Ado.RollbackTranAsync();
                        return rst;
                    }
                   await db.Ado.CommitTranAsync();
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
        public async Task<FunctionResult> DeleteShiftTime(TBL_BD_SHIFT_TIME model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var ShiftTime =await db.Queryable<TBL_BD_SHIFT_TIME>().Where(x => x.CID == model.CID).ToListAsync();
                    rst.Success = true;
                    if (ShiftTime.Count < 1)
                    {
                        rst.Content = "未找到数据，删除失败！";
                        rst.Success = false;
                        return rst;
                    }
                    int result = 0;
                    await db.Ado.BeginTranAsync();
                    result = await db.Deleteable<TBL_BD_SHIFT_TIME>(model).ExecuteCommandAsync();
                    if (result == 0)
                    {
                        rst.Content = "删除失败！";
                        rst.Success = false;
                        await db.Ado.RollbackTranAsync();
                        return rst;
                    }
                    await db.Ado.CommitTranAsync();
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
