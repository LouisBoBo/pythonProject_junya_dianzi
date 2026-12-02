using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 产品规则
    /// </summary>
    [Route("api/jydz/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class ItemRuleController : BaseRepository<TBL_BD_ITEM>
    {
        public ItemRuleController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
           // PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 物料规则信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .Where(a => (a.CITEM_NO + SqlFunc.IsNull(a.CITEM_NAME, "") + SqlFunc.IsNull(a.CITEM_SPEC, "")).Contains(condition))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new TBL_BD_ITEM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// <summary>
        /// 更新物料规则信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult UpdateData(TBL_BD_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CID).First();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"ID{model.CID}在系统不存在!";
                    return rst;
                }
                item.CUSER_MODIFIED = CurrentUserName;
                item.CDATETIME_MODIFIED = DateTime.Now;
                item.CLEN = model.CLEN;
                item.CWIDTH = model.CWIDTH;
                item.CHEIGHT = model.CHEIGHT;
                item.CPACKAGE_QTY = model.CPACKAGE_QTY;
                item.CBOX_QTY = model.CBOX_QTY;
                item.CITEM_WEIGHT = model.CITEM_WEIGHT;
                item.CPLATE_WEIGHT = model.CPLATE_WEIGHT;
                var result = DBProvider.MainDB.Updateable<TBL_BD_ITEM>(item).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "修改数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "修改成功！";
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
