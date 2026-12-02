using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class TipController : BaseRepository<TBL_SFC_WS_TIP>
    {
        public TipController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public async Task<FunctionResult> GetWsTip(long wcId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP, TBL_BD_WC, TBL_SYS_USER, TBL_BD_ITEM>((a, b, c, d) => new object[] {
                        JoinType.Left,  a.CWC_ID==b.CID, JoinType.Left,  a.CUSER_CREATED==c.CUSER_NAME, JoinType.Left,  a.CITEM_ID==d.CID})
                .With(SqlWith.NoLock)
                .Where((a, b, c, d) => a.CSTATE == "A")
                .WhereIF(wcId != 0, (a, b, c, d) => a.CWC_ID == wcId)
                .WhereIF(condition != "", (a, b, c, d) => (SqlFunc.IsNull(a.CTIP_CONTENT, "") + SqlFunc.IsNull(d.CITEM_NO, "") + SqlFunc.IsNull(a.CCUSTOMER_NO, "")).Contains(condition))
                 .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, d) => new
                {
                    a.CID,
                    a.CDATETIME_CREATED,
                    a.CWC_ID,
                    a.CITEM_ID,
                    b.CWC_NO,
                    b.CWC_NAME,
                    a.CCUSTOMER_NO,
                    d.CITEM_NO,
                    a.CTIP_CONTENT,
                    c.CDISPLAY_NAME
                })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        public async Task<FunctionResult> GetTipImages(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP_IMAGE>()
                .With(SqlWith.NoLock)
                .Where(a => a.CWS_TIP_ID == id)
                .Select(a => new
                {
                    a.CID,
                    a.CIMAGE_NAME,
                    a.CIMAGE_CONTENT
                }).ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_SFC_WS_TIP model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC process = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == model.CWC_ID).FirstAsync();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"车间Id{model.CWC_ID}不存在";
                    return rst;
                }
                model.CUSER_CREATED = CurrentUserName;
                await DBProvider.MainDB.Insertable<TBL_SFC_WS_TIP>(model).ExecuteCommandAsync();

                List<TBL_SFC_WS_TIP_IMAGE> list = new List<TBL_SFC_WS_TIP_IMAGE>();
                foreach (var item in model.CIMAGE)
                {
                    TBL_SFC_WS_TIP_IMAGE image = new TBL_SFC_WS_TIP_IMAGE();
                    image.CWS_TIP_ID = model.CID;
                    image.CIMAGE_NAME = item.CIMAGE_NAME;
                    image.CIMAGE_CONTENT = item.CIMAGE_CONTENT;
                    list.Add(image);
                }
                if (list.Count > 0)
                {
                    await DBProvider.MainDB.Insertable<TBL_SFC_WS_TIP_IMAGE>(list).ExecuteCommandAsync();
                }
                rst.Success = true;
                rst.Content = $"新增成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_SFC_WS_TIP model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!await DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(x => x.CID == model.CID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"Id{model.CID}不存在，请刷新后重试";
                    return rst;
                }
                TBL_BD_WC process = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == model.CWC_ID).FirstAsync();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"车间Id{model.CWC_ID}不存在";
                    return rst;
                }
                model.CUSER_MODIFIED = CurrentUserName;
                await DBProvider.MainDB.Updateable<TBL_SFC_WS_TIP>(model).ExecuteCommandAsync();
                await DBProvider.MainDB.Deleteable<TBL_SFC_WS_TIP_IMAGE>().Where(a => a.CWS_TIP_ID == model.CID).ExecuteCommandAsync();

                List<TBL_SFC_WS_TIP_IMAGE> list = new List<TBL_SFC_WS_TIP_IMAGE>();
                foreach (var item in model.CIMAGE)
                {
                    TBL_SFC_WS_TIP_IMAGE image = new TBL_SFC_WS_TIP_IMAGE();
                    image.CWS_TIP_ID = model.CID;
                    image.CIMAGE_NAME = item.CIMAGE_NAME;
                    image.CIMAGE_CONTENT = item.CIMAGE_CONTENT;
                    list.Add(image);
                }
                if (list.Count > 0)
                {
                    await DBProvider.MainDB.Insertable<TBL_SFC_WS_TIP_IMAGE>(list).ExecuteCommandAsync();
                }
                rst.Success = true;
                rst.Content = $"更新成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public override async Task<FunctionResult> Delete(TBL_SFC_WS_TIP model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!await DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(x => x.CID == model.CID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"Id{model.CID}不存在，请刷新后重试";
                    return rst;
                }
                model.CUSER_MODIFIED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CSTATE = "D";
                await DBProvider.MainDB.Updateable<TBL_SFC_WS_TIP>(model).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = $"删除成功";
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
