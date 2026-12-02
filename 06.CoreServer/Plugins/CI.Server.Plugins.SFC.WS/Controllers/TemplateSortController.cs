using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class TemplateSortController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public TemplateSortController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 通过车间获取模板数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateInfo(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == wcNo).FirstAsync();
                if (wc == null)
                {
                    rst.Success = false;
                    rst.Content = $"车间编码{wcNo}不存在";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_LINK, TBL_BD_WC>((a, b, c) => new object[] {
                        JoinType.Inner, a.CID==b.CTEMPLATE_ID, JoinType.Inner, b.CWC_ID==c.CID })
                .Where((a, b, c) => a.CTEMPLATE_TYPE_ID == 1 && c.CPARENT == wc.CID && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + SqlFunc.IsNull(a.CTEMPLATE_DESC, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select((a, b, c) => new
                {
                    a.CID,
                    a.CTEMPLATE_CODE,
                    a.CTEMPLATE_NAME,
                    a.CTEMPLATE_VERSION
                }).GroupBy(a => a.CID).GroupBy(a => a.CTEMPLATE_CODE).GroupBy(a => a.CTEMPLATE_NAME).GroupBy(a => a.CTEMPLATE_VERSION)
                .OrderBy(a => a.CTEMPLATE_CODE, OrderByType.Asc).ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 通过车间获取模板顺序
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateSort(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == wcNo).FirstAsync();
                if (wc == null)
                {
                    rst.Success = false;
                    rst.Content = $"车间编码{wcNo}不存在";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_WS_ORDER, TBL_NP_TEMPLATE>((a, b) => new object[] {
                        JoinType.Inner, a.CTEMPLATE_ID==b.CID })
                .Where((a, b) => b.CTEMPLATE_TYPE_ID == 1 && a.CWC_ID == wc.CID)
                .Select((a, b) => new
                {
                    a.CID,
                    a.CTEMPLATE_ID,
                    b.CTEMPLATE_NAME,
                    a.CSEQ
                })
                .OrderBy(a => a.CSEQ, OrderByType.Asc).ToListAsync();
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
        public async Task<FunctionResult> Save(List<TBL_SFC_WS_ORDER> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == list[0].CWC_NO).FirstAsync();
                if (wc == null)
                {
                    rst.Success = false;
                    rst.Content = $"车间编码{list[0].CWC_NO}不存在";
                    return rst;
                }
                foreach (var item in list)
                {
                    if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == item.CTEMPLATE_ID).AnyAsync())
                    {
                        rst.Success = false;
                        rst.Content = $"模板Id{item.CTEMPLATE_ID}不存在";
                        return rst;
                    }
                    item.CWC_ID = wc.CID;
                }
                await DBProvider.MainDB.Deleteable<TBL_SFC_WS_ORDER>().Where(x => x.CWC_ID == wc.CID).ExecuteCommandAsync();
                await DBProvider.MainDB.Insertable<TBL_SFC_WS_ORDER>(list).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = $"保存成功";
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
