using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.SFC.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [Route("api/sfc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC")]
    public class MoController : BaseRepository<TBL_MO>
    {
        public MoController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 工单查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMoDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM, TBL_SYS_DICTIONARY>((a, b, c) => new object[]  {
                JoinType.Inner, a.CITEM_ID==b.CID, JoinType.Left,c.CPARENT=="SFC_MO_STATUS"&& SqlFunc.ToString(a.CSTATUS)==c.CDIC_CODE})
                .Where((a, b, c) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(b.CITEM_NO, "") + SqlFunc.IsNull(b.CITEM_NAME, "") + SqlFunc.IsNull(a.CMO_LOT, "")).Contains(condition))
                .Select((a, b, c) => new
                {
                    a.CID,
                    a.CORDER_NO,
                    a.CMO_LOT,
                    a.CPLAN_QTY,
                    a.CORDER_DATETIME,
                    CSTATUS_NAME = c.CDIC_NAME,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    b.CITEM_VERSION
                })
                .OrderBy(a => a.CORDER_DATETIME, OrderByType.Desc)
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
        /// <summary>
        /// 获取工单工艺流程
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetMoRoute(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@orderNo", orderNo);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_MO_ROUTE", p1);
                rst.Datas = datas;
                rst.Success = true;

               // var model = DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[]  {
               // JoinType.Inner, a.CITEM_ID==b.CID})
               //.Where((a, b) => a.CORDER_NO == orderNo)
               //.Select((a, b) => new
               //{
               //    b.CITEM_NO,
               //    b.CITEM_VERSION
               //}).First();
               // if (model == null)
               // {
               //     rst.Success = false;
               //     rst.Content = $"{orderNo}工单在系统不存在";
               //     return rst;
               // }
               // var datas = await DBProvider.MainDB.Queryable<VW_PRODUCT_ROUTE>()
               // .Where(a => a.CITEM_NO == model.CITEM_NO && a.CITEM_VERSION == model.CITEM_VERSION)
               // .Select(a => new
               // {
               //     a.CSEQ,
               //     a.CITEM_NO,
               //     a.CPROCESS_NO,
               //     a.CPROCESS_NAME
               // })
               // .OrderBy(a => a.CSEQ, OrderByType.Asc).ToListAsync();
               // rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取工单工艺参数
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="processNo"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetMoRouteParam(string orderNo, string processNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@orderNo", orderNo);
                var p2 = new SugarParameter("@processNo", processNo);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_MO_ROUTE_PARAMS", p1, p2);
                rst.Datas = datas;
                rst.Success = true;
               // var model = DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[]  {
               // JoinType.Inner, a.CITEM_ID==b.CID})
               //.Where((a, b) => a.CORDER_NO == orderNo)
               //.Select((a, b) => new
               //{
               //    b.CITEM_NO,
               //    b.CITEM_VERSION
               //}).First();
               // if (model == null)
               // {
               //     rst.Success = false;
               //     rst.Content = $"{orderNo}工单在系统不存在";
               //     return rst;
               // }
               // var datas = await DBProvider.MainDB.Queryable<VW_PRODUCT_ROUTE_PARAMS>()
               // .Where(a => a.CITEM_NO == model.CITEM_NO && a.CITEM_VERSION == model.CITEM_VERSION)
               // .Select(a => new
               // {
               //     a.CSEQ,
               //     a.CPARAM_NO,
               //     a.CPARAM_NAME,
               //     a.CPARAM_VALUE,
               //     a.CUNIT
               // })
               // .OrderBy(a => a.CSEQ, OrderByType.Asc).ToListAsync();
               // rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取真实lot卡号
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> GetReadLotNo(string lotNo) 
        {
            try
            {
                var LotNo = new SugarParameter("@LotNo", lotNo);
                var RealLotNo = new SugarParameter("@RealLotNo", null, true);//设置为output
                var rstdata = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync($"SP_SFC_GET_REAL_LOT", LotNo, RealLotNo);
                return RealLotNo.Value.ToString();
            }
            catch (Exception ex)
            {
                return lotNo;
            }
        }
        [HttpGet]
        public async Task<FunctionResult> GetInfoByNo(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                orderNo = await GetReadLotNo(orderNo);
                string[] arr = orderNo.Split(';');
                List<TBL_MO> list = new List<TBL_MO>();
                foreach (var item in arr)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        TBL_MO model = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => SqlFunc.IsNull(a.CORDER_NO, "") == item).FirstAsync();
                        if (model == null || string.IsNullOrEmpty(model.CORDER_NO))
                        {
                            model = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => SqlFunc.IsNull(a.CMO_LOT, "") == item).FirstAsync();
                        }
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = $"工单{orderNo}不存在，请重新扫描";
                            return rst;
                        }
                        var itemModel = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).FirstAsync();
                        if (itemModel == null)
                        {
                            rst.Success = false;
                            rst.Content = $"工单{orderNo}对应产品Id不存在，请重新扫描";
                            return rst;
                        }
                        model.CITEM_NO = itemModel.CITEM_NO;
                        model.CITEM_NAME = itemModel.CITEM_NAME;
                        model.CITEM_VERSION = itemModel.CITEM_VERSION;
                        //客户料号
                        model.CCUSTOMER_MODEL = itemModel.CCUSTOMER_MODEL;


						if (string.IsNullOrEmpty(itemModel.CUSTOMER_CODE))
                        {
                            model.CUSTOMER_CODE = model.CUST_CODE;
                        }
                        else
                        {
                            model.CUSTOMER_CODE = itemModel.CUSTOMER_CODE;
                        }

						var WIPInfo = await DBProvider.MainDB.Queryable<WIP_CenterInfo>().With(SqlWith.NoLock).Where(a => a.FlowCardNo == item).FirstAsync();
						if (WIPInfo == null)
						{
							model.CurrentProcessId = 0;
                            model.CurrentProcessName = "";
						}
						else
						{
                            model.CurrentProcessId = WIPInfo.CPROCESS_ID;
                            model.CurrentProcessName = WIPInfo.CPROCESS_NAME;
						}

						list.Add(model);
                    }
                }
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpGet]
        public async Task<FunctionResult> GetLikeData(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Inner, a.CITEM_ID == b.CID })
                    .Where((a, b) => (a.CORDER_NO + a.CMO_LOT + b.CITEM_NO).Contains(condition))
                    .OrderBy((a, b) => a.CORDER_DATETIME, SqlSugar.OrderByType.Desc)
                    .Select((a, b) => new
                    {
                        a.CID,
                        a.CORDER_NO,
                        a.CMO_LOT,
                        b.CITEM_NO
                    })
                    .Take(number)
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

        [HttpGet]
        public async Task<FunctionResult> GetLikeDataByMo(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            { 
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_MO>()
                    .Where((a) => (a.CORDER_NO + a.CMO_LOT).Contains(condition))
                    .OrderBy((a) => a.CORDER_NO, SqlSugar.OrderByType.Asc)
                    .Select((a) => new
                    {
                        a.CID,
                        a.CORDER_NO,
                        a.CMO_LOT,
                    })
                    .Take(number)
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



        /// <summary>
        /// 手动同步工单
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> SyncMo(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@orderNo", orderNo);
                var prst = new SugarParameter("@result", "", true);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_IFS_MO_MANUAL", p1, prst);
                if (prst.Value != DBNull.Value)
                {
                    rst.Success = false;
                    rst.Content = prst.Value.ToString();
                }
                else
                {
                    rst.Content = $"{orderNo}工单同步成功";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取工单是否需要涂Mark点
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMoIsCheckMark(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_MO>()
                    .InnerJoin<TBL_BD_CUSTOMER>((m, c) => m.CUST_CODE == c.CUSTOMER_NO)
                    .Where((m, c) => m.CORDER_NO == orderNo)
                    .Select((m, c) => new GetMoIsCheckMark_Return { 
                     IS_CHECK_MARK=c.IS_CHECK_MARK,
                    })
                    .FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = $"未找到客户信息，工单号：{orderNo}";
                }
                else
                {
                    rst.Datas = datas;
                    rst.Success = true;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 获取工单是否需要检查OSP
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMoIsCheckOspc(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_MO>()
                    .InnerJoin<TBL_BD_CUSTOMER>((m, c) => m.CUST_CODE == c.CUSTOMER_NO)
                    .Where((m, c) => m.CORDER_NO == orderNo)
                    .Select((m, c) => new GetMoIsCheckOspc_Return
                    {
                        IS_CHECK_OSPC = c.IS_CHECK_OSPC,
                    })
                    .FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = $"未找到客户信息，工单号：{orderNo}";
                }
                else
                {
                    rst.Datas = datas;
                    rst.Success = true;
                }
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
