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
    public class ShiftController : BaseRepository<TBL_BD_SHIFT>
    {
        private readonly IConfiguration _configuration;

        public ShiftController(IUnitOfWork unitOfWork,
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
                    var datas = await db.Queryable<TBL_BD_SHIFT, TBL_SYS_DICTIONARY>((a, b) => new object[] 
                    {
                        JoinType.Left,a.CSHIFT_TYPE==b.CID
                    })
               .Where((a, b) => (SqlFunc.IsNull(a.CSHIFT_NO, "") + SqlFunc.IsNull(a.CSHIFT_NAME, "")).Contains(condition))
               .OrderBy((a, b) => a.CDATETIME_MODIFIED, SqlSugar.OrderByType.Desc)
               .Select((a, b) => new TBL_BD_SHIFT
               {
                   CSHIFT_TYPE_NAME = b.CDIC_NAME,
                   CID = SqlFunc.GetSelfAndAutoFill(a.CID)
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
    }
}
