using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
namespace CI.Server.Plugins.UD.LNJY
{
    [Route("api/ud/lnjy/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "LNJY")]
    public class ReportController : BaseRepository<TBL_EAM_PM_WC_DATE>
    {
        public ReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 通过车间联动模板
        /// </summary>
        /// <param name="parentWcId"></param>
        /// <param name="contition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateByWc(long parentWcId, string contition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC, TBL_NP_TEMPLATE>((A, C, Y) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID,JoinType.Left,A.CTEMPLATE_ID == Y.CID})
                  .Where((A, C, Y) => C.CPARENT == parentWcId && Y.CTEMPLATE_NAME.Contains(contition))
                .GroupBy((A, C, Y) => new { A.CTEMPLATE_ID, Y.CTEMPLATE_NAME })
               .OrderBy((A, C, Y) => A.CTEMPLATE_ID, OrderByType.Asc)
                .Select((A, C, Y) => new
                {
                    CTEMPLATE_ID = A.CTEMPLATE_ID,
                    CTEMPLATE_NAME = Y.CTEMPLATE_NAME,
                }).ToList();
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
        /// 生产记录报表 - 行转列
        /// </summary>
        /// <param name="parentWcNo"></param>
        /// <param name="templateId"></param>
        /// <param name="cmoLot"></param>
        /// <param name="itemNo"></param>
        /// <param name="wcNo"></param>
        /// <param name="customerCode"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLogAll(string parentWcNo, string templateId, string cmoLot, string itemNo, string wcNo, string customerCode, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@templateId", templateId);
                var p2 = new SugarParameter("@parentWcNo", parentWcNo);
                var p3 = new SugarParameter("@cmoLot", cmoLot);
                var pa = new SugarParameter("@itemNo", itemNo);
                var pb = new SugarParameter("@wcNo", wcNo);
                var pc = new SugarParameter("@customerCode", customerCode);
                var p4 = new SugarParameter("@startDt", startDt);
                var p5 = new SugarParameter("@endDt", endDt);
                var p6 = new SugarParameter("@pageIndex", pageIndex);
                var p7 = new SugarParameter("@pageSize", pageSize);
                var p8 = new SugarParameter("@totalCount", 0, true);//设置为output
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_LOG_NEW", p1, p2, p3, pa, pb, pc, p4, p5, p6, p7, p8);//返回dt

                if (p8.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p8.Value);
                }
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
        /// 车间下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsWc(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "WORKSHOP" && (a.CWC_NO + a.CWC_NAME).Contains(condition))
                    .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                    .Select((a, b) => new
                    {
                        CPARENT_WC_ID = a.CID,
                        Code = a.CWC_NO,
                        Name = a.CWC_NAME
                    }).Take(number).ToList();
                rst.Success = true;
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
        /// 生产记录报表：产品下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetItems(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .Where(a => a.CSTATE == "A" && a.CITEM_SOURCE == "M")
                    .WhereIF(condition != "", a => SqlFunc.IsNull(a.CITEM_NAME, "").Contains(condition))
                    .OrderBy(a => a.CITEM_NO, OrderByType.Asc)
                    .Select(a => new
                    {
                        CITEM_ID = a.CID,
                        a.CITEM_NO
                    }).Take(number).ToList();
                rst.Success = true;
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
        public dynamic GetMos(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //var datas = DBProvider.MainDB.Ado.GetDataTable($@"select top({number}) CSCAN_BARCODE from TBL_SFC_WS_LOG where CSCAN_BARCODE like '%{condition}%' group by CSCAN_BARCODE");
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"SELECT * FROM (
                            select  top({number}) CSCAN_BARCODE from TBL_SFC_WS_LOG where CSCAN_BARCODE like '%{condition}%' 
                            order by CSTART_TIME DESC)T GROUP BY CSCAN_BARCODE");
                rst.Success = true;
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
        /// 通过车间联动设备
        /// </summary>
        /// <param name="parentWcId"></param>
        /// <param name="contition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetDataByWc(long parentWcId, string contition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_WC>((A, C) => new object[] {
                JoinType.Left, A.CWC_ID==C.CID})
                 .WhereIF(contition != "", (A, C) => (C.CWC_NO + C.CWC_NAME).Contains(contition))
                 .Where((A, C) => C.CPARENT == parentWcId)
                .GroupBy((A, C) => new { A.CWC_ID, C.CWC_NO, C.CWC_NAME })
               .OrderBy((A, C) => A.CWC_ID, OrderByType.Asc)
                .Select((A, C) => new
                {
                    CWC_ID = A.CWC_ID,
                    CWC_NO = C.CWC_NO,
                    CWC_NAME = C.CWC_NAME
                }).ToList();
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
