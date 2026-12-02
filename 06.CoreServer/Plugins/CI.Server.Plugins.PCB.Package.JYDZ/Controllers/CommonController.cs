using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using System.IO;
using CI.Server.Plugins.PCB.Package.JYDZ.Bll;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using System.Diagnostics;

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 公共服务
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class CommonController : BaseRepository<TBL_BD_ITEM>
    {
        public CommonController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取产品档案
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CITEM_ID = a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_VERSION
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
        /// 获取工单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMoDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM,TBL_MO> ((a, b) => new object[] {
                    JoinType.Inner, a.CID ==b.CITEM_ID})
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CITEM_NO, "")+ SqlFunc.IsNull(a.CITEM_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select((a,b) => new
                {
                    CITEM_ID = a.CID,
                    b.CMO_ID,
                    b.CORDER_NO,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_VERSION
                }).Distinct().ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 获取所有工序信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetAllProcessDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CPROCESS_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    a.CPROCESS_NAME
                }).ToList();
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
        /// 获取所有客户信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetAllCustomerDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_CUSTOMER>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CUSTOMER_NO, "") + SqlFunc.IsNull(a.CUSTOMER_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CUSTOMER_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CUSTOMER_ID = a.CID,
                    a.CUSTOMER_NO,
                    a.CUSTOMER_NAME
                }).ToList();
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
        /// 包装根据产品型号查询工单列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetOrderByItemDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<VW_SFC_PACKAGE_MO_QTY>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select((a) => new
                {
                    a.CORDER_NO,
                    a.CITEM_NO,
                    CITEM_NAME = a.CITEM_NO,
                    a.CITEM_VERSION,
                    a.CQTY,
                    a.SaleOrderNo
                }).Distinct().ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 根据产品编号，取内箱包装初始化信息
        /// </summary>
        /// <param name="itemNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInPkgInitInfo(string itemNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ErpDataSource source = new ErpDataSource(db, Logger);

                    InPkgInitDto dto = await source.GetOrderAndBalanceByItemNo(itemNo);

                    // 获取包装规则
                    string fullItemNo = dto.OrderList.Rows[0]["ITEM_NO"].ToString();
                    string custCode = dto.OrderList.Rows[0]["CUST_CODE"].ToString();

                    PKgCommon common = new PKgCommon(db);
                    dto.PkgRuleInfo = await common.GetPkgRuleInfo(fullItemNo, custCode);

                    rst.Datas = dto;
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据工单编号，取内箱包装初始化信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInPkgInitInfoByOrderNo(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ErpDataSource source = new ErpDataSource(db, Logger);

                    InPkgInitDto dto = await source.GetOrderAndBalanceByOrderNo(orderNo);

                    // 获取包装规则
                    string fullItemNo = dto.OrderList.Rows[0]["ITEM_NO"].ToString();
                    string custCode = dto.OrderList.Rows[0]["CUST_CODE"].ToString();



                    PKgCommon common = new PKgCommon(db);
                    dto.PkgRuleInfo = await common.GetPkgRuleInfo(fullItemNo, custCode);

                    rst.Datas = dto;
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据工单，取通用包装信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetCommonPkgInitInfoByOrderNo(string orderNo)
        {
            return await GetCommonPkgInitInfo(orderNo, "01");
        }

        /// <summary>
        /// 根据产品编号，取通用包装信息
        /// </summary>
        /// <param name="itemNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetCommonPkgInitInfoByItemNo(string itemNo)
        {
            return await GetCommonPkgInitInfo(itemNo, "02");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        private async Task<FunctionResult> GetCommonPkgInitInfo(string key ,string kind)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    ErpDataSource source = new ErpDataSource(db, Logger);

                    InPkgInitDto dto = null;
                    if (kind == "01")
                    {
                        dto = await source.GetOrderAndBalanceByOrderNo(key);
                    }
                    else
                    {
                        dto = await source.GetOrderAndBalanceByItemNo(key);
                    }

                    // 基本信息

                    string fullItemNo = "";
                    string custCode = "";
                    string PO_NUMBER = "";
                    string CUSTOMER_MATL_DESC = "";

                    if (dto.OrderList != null)
                    {
                        fullItemNo = dto.OrderList.Rows[0]["ITEM_NO"].ToString();
                        custCode = dto.OrderList.Rows[0]["CUST_CODE"].ToString();
                        PO_NUMBER = dto.OrderList.Rows[0]["PO_NUMBER"].ToString();
                        CUSTOMER_MATL_DESC = dto.OrderList.Rows[0]["CUSTOMER_MATL_DESC"].ToString();
                    }



                    PKgCommon common = new PKgCommon(db);

                    // 取内包标签
                    long templateId = 0;
                    // 获取绑定的标签模板编号
                    string templateNo = common.GetLabelTemplate("PackageInner", fullItemNo, custCode, out templateId);

                    CommonPkgInitDto result = new CommonPkgInitDto();

                    VM_PACKAGE tmpPkg = common.TransferPackage(dto.OrderList);
                    tmpPkg.CTEMP_ID = templateId;
                    tmpPkg.CTEMP_NO = templateNo;
                    // 包装规则
                    result.PkgRuleInfo = await common.GetPkgRuleInfo(fullItemNo, custCode);

                    //内箱标签
                    result.InPkgTagList = await common.GetTemplateTags(tmpPkg,-1);
                    // 外箱标签
                    templateId = 0;
                    templateNo = common.GetLabelTemplate("PackageOuter", fullItemNo, custCode, out templateId);

                    tmpPkg.CTEMP_ID = templateId;
                    tmpPkg.CTEMP_NO = templateNo;
                    //外箱标签列表
                    result.OutPkgTagList = await common.GetTemplateTags(tmpPkg,-1);

                    // 要手工录入的标签列表
                    result.InputTagList = common.UnionInputTag(result.InPkgTagList[0].TagList, result.OutPkgTagList[0].TagList);

                    if (dto.BalanceInfo != null && dto.BalanceInfo.Rows.Count > 0 && dto.BalanceInfo.Rows[0]["QTY_BACKLOG"] != DBNull.Value)
                    {
                        result.BalanceQty = int.Parse(dto.BalanceInfo.Rows[0]["QTY_BACKLOG"].ToString());
                    }
                    else
                    {
                        result.BalanceQty = 0;
                    }

                    //result.ItemNo = fullItemNo;
                    //result.CustomerCode = custCode;
                    //result.PO_NUMBER = PO_NUMBER;
                    //result.CUSTOMER_MATL_DESC = CUSTOMER_MATL_DESC;
                    result.BaseInfoList = dto.OrderList;


                    rst.Datas = result;
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public async Task<FunctionResult> GetOutPkgRule(string itemNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                   
                    PKgCommon common = new PKgCommon(db);
                    rst.Datas= await common.GetPkgRuleInfo(itemNo,"");

                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取编码
        /// </summary>
        /// <param name="ruleCode"></param>
        /// <param name="qty"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult BuildCode(string ruleCode, int qty)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                   
                    PKgCommon common = new PKgCommon(db);
                    List<string> codeList = common.BuildCode(ruleCode, qty);

                    rst.Datas = codeList;
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

		


		public class VW_SFC_PACKAGE_MO_QTY
        {
            public string CORDER_NO { get; set; }
            public string CITEM_NO { get; set; }
            public int CQTY { get; set; }
            public string CITEM_VERSION { get; set; }

            public string SaleOrderNo { get; set; }
        }


    }
}
