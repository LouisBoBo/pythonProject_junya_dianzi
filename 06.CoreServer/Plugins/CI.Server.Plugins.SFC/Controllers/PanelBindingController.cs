using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [Route("api/sfc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC")]
    public class PanelBindingController : BaseRepository<TBL_PANEL_BINDING>
    {
        public PanelBindingController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public async Task<FunctionResult> ExportData(string wcNo, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string wcName = "";
                switch (wcNo)
                {
                    case "A1": wcName = "A线热熔人工读码1"; break;
                    case "A3": wcName = "A线热熔人工读码3"; break;
                    case "B1": wcName = "1#热熔_B201"; break;
                    case "B2": wcName = "2#热熔_B201"; break;
                    case "B3": wcName = "3#热熔_B201"; break;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_PANEL_BINDING, TBL_MO, TBL_BD_ITEM>((a, b, c) => new object[]  {
                JoinType.Left, a.COUT_LOT==b.CORDER_NO, JoinType.Left, b.CITEM_ID==c.CID })
                .Where((a, b, c) => SqlFunc.IsNull(a.CUSER_CREATED, "") == wcName && a.CDATETIME_CREATED >= startDate && a.CDATETIME_CREATED <= endDate)
                .Select((a, b, c) => new
                {
                    a.CID,
                    a.CUSER_CREATED,
                    a.CDATETIME_CREATED,
                    a.CPANEL_CODE,
                    a.COUT_LOT,
                    a.CGROUP_ID,
                    a.CSEQ,
                    c.CITEM_NO
                })
                .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Asc)
                .ToListAsync();
                rst.Datas = datas;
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
