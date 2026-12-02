using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.PCB.Package.JYDZ.Bll;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Reflection;

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 包装报表
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class ReportController : BaseRepository<TBL_BD_ITEM>
    {
        public ReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }



        /// <summary>
        /// 包装查询
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="moLot"></param>
        /// <param name="itemNo"></param>
        /// <param name="outerBox"></param>
        /// <param name="innerBox"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatas(string orderNo, string moLot, string itemNo, string outerBox, string innerBox, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_SFC_PACKAGE, TBL_BD_ITEM, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e, f) => new object[] {
                    JoinType.Left, a.CPARENT_ID==b.CID, JoinType.Left, a.CITEM_ID==c.CID, JoinType.Left, a.CSTATUS==d.CDIC_CODE, JoinType.Left, a.CUSER_CREATED==e.CUSER_NAME,JoinType.Left,a.ScrapUser==f.CUSER_NAME})
                    .Where(a => a.CSTATE == "A" && a.CLEVEL == 1 && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                    .WhereIF(orderNo != "", a => a.CORDER_NO.Contains(orderNo))
                    .WhereIF(moLot != "", a => a.CMO_LOT.Contains(moLot))
                    .WhereIF(itemNo != "", (a, b, c) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(innerBox != "", a => a.CBARCODE.Contains(innerBox))
                    .WhereIF(outerBox != "", (a, b, c) => b.CBARCODE.Contains(outerBox))
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f) => new
                    {
                        a.CID,
                        a.CPACKING_TIME,
                        INNER_BOX = a.CBARCODE,
                        OUTER_BOX = b.CBARCODE,
                        a.CQTY,
                        c.CITEM_NO,
                        a.CORDER_NO,
                        a.CMO_LOT,
                        a.CCYCLE,
                        a.CREMARK,
                        a.CBATCH_NUMBER,
                        a.CCUSTOMER_CODE,
                        CSTATUS_NAME = d.CDIC_NAME,
                        e.CDISPLAY_NAME,
                        ScrapUserName = f.CDISPLAY_NAME,
                        a.ScrapDateTime,
                        a.XOUT,
                        EXPAND1 = b.EXPAND1 + "," + a.EXPAND1

                    })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 包装查询
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="moLot"></param>
        /// <param name="itemNo"></param>
        /// <param name="outerBox"></param>
        /// <param name="innerBox"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatasJYDZ(string orderNo, string moLot, string itemNo, string outerBox, string innerBox, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_BD_ITEM, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER>((a, c, d, e, f) => new object[] {
                     JoinType.Left, a.CITEM_ID==c.CID, JoinType.Left, a.CSTATUS==d.CDIC_CODE, JoinType.Left, a.CUSER_CREATED==e.CUSER_NAME,JoinType.Left,a.ScrapUser==f.CUSER_NAME})
                    .Where(a => a.CSTATE == "A" && a.CLEVEL == 1 && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                    .WhereIF(orderNo != "", a => a.CORDER_NO.Contains(orderNo))
                    .WhereIF(moLot != "", a => a.CMO_LOT.Contains(moLot))
                    .WhereIF(itemNo != "", (a, c) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(innerBox != "", a => a.CBARCODE.Contains(innerBox))
                    //.WhereIF(outerBox != "", (a, c) => b.CBARCODE.Contains(outerBox))
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, c, d, e, f) => new
                    {
                        a.CID,
                        a.CPACKING_TIME,
                        a.CBARCODE,
                        a.CLEVEL,
                        //INNER_BOX = a.CBARCODE,
                        //OUTER_BOX = b.CBARCODE,
                        a.CQTY,
                        c.CITEM_NO,
                        a.CORDER_NO,
                        a.CMO_LOT,
                        a.CCYCLE,
                        a.CREMARK,
                        a.CBATCH_NUMBER,
                        a.CCUSTOMER_CODE,
                        CSTATUS_NAME = d.CDIC_NAME,
                        e.CDISPLAY_NAME,
                        ScrapUserName = f.CDISPLAY_NAME,
                        a.ScrapDateTime,
                        a.XOUT,
                        a.EXPAND1

                    })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 包装查询
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="moLot"></param>
        /// <param name="itemNo"></param>
        /// <param name="outerBox"></param>
        /// <param name="innerBox"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatas_WPF(string orderNo, string moLot, string itemNo, string outerBox, string innerBox, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_SFC_PACKAGE,
                    TBL_SFC_PACKAGE,
                    TBL_BD_ITEM,
                    TBL_SYS_DICTIONARY,
                    TBL_SYS_USER,
                    TBL_SYS_USER
                    >((a, b, c, d, e, f) => new object[] {
                    JoinType.Left, a.CPARENT_ID==b.CID,
                    JoinType.Left, a.CITEM_ID==c.CID,
                    JoinType.Left, a.CSTATUS==d.CDIC_CODE,
                    JoinType.Left, a.CUSER_CREATED==e.CUSER_NAME,
                    JoinType.Left,a.ScrapUser==f.CUSER_NAME
                })
                    .Where(a => a.CSTATE == "A" && a.CLEVEL == 1 && a.CSTATUS != "PACKAGE_BARCODE_STATUS_9" && SqlFunc.IsNull(a.XOUT, "") != "X-OUT" && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                    .WhereIF(orderNo != "", a => a.CORDER_NO.Contains(orderNo))
                    .WhereIF(moLot != "", a => a.CMO_LOT.Contains(moLot))
                    .WhereIF(itemNo != "", (a, b, c) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(innerBox != "", a => a.CBARCODE.Contains(innerBox))
                    .WhereIF(outerBox != "", (a, b, c) => b.CBARCODE.Contains(outerBox))
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f) => new
                    {
                        a.CID,
                        a.CPACKING_TIME,
                        INNER_BOX = a.CBARCODE.Trim(),
                        OUTER_BOX = b.CBARCODE.Trim(),
                        CQTY = Convert.ToInt32(a.CQTY),
                        OUTER_QTY = Convert.ToInt32(b.CQTY),
                        c.CITEM_NO,
                        a.CORDER_NO,
                        a.CLEVEL,
                        a.CMO_LOT,
                        CCYCLE = SqlFunc.IsNull(a.CCYCLE, a.CREMARK),
                        a.CREMARK,
                        a.CBATCH_NUMBER,
                        a.CCUSTOMER_CODE,
                        CSTATUS_NAME = d.CDIC_NAME,
                        e.CDISPLAY_NAME
                        //,
                        //ScrapUserName = f.CDISPLAY_NAME,
                        //a.ScrapDateTime

                    })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        ///  获取所有包装打印信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="CCUSTOMER_CODE"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllPackageDatas(string condition, string CCUSTOMER_CODE, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_SFC_PACKAGE_EXTEND, TBL_SYS_USER>((a, b, c) => new object[] {
                    JoinType.Left, a.CID==b.CPKG_ID, JoinType.Left, a.CUSER_CREATED==c.CUSER_NAME})
                    .Where(a => a.CSTATE == "A" && a.CLEVEL == 2 && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                   .WhereIF(condition != "", (a, b) => (SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                   .WhereIF(CCUSTOMER_CODE != "", a => a.CCUSTOMER_CODE == CCUSTOMER_CODE)

                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c) => new
                    {
                        a.CID,
                        a.CBARCODE,
                        a.CORDER_NO,
                        a.CCUSTOMER_CODE,
                        a.CSALES_ORDER,
                        a.CMO_LOT,
                        b.CITEM_NO,
                        a.CQTY,
                        b.CCUSTOMER_MODEL,
                        a.CCUSTOMER_ITEM_NO,
                        a.CPACKING_TIME,
                        PRINT_NAME = c.CDISPLAY_NAME

                    })
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 点击查看内包信息
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPackage_N(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT a.CBARCODE,a.CORDER_NO,a.CCUSTOMER_CODE,a.CSALES_ORDER,b.CLOT_NO,b.CITEM_NO,
                                       a.CQTY,b.CCUSTOMER_MODEL,a.CCUSTOMER_ITEM_NO,b.CPO_NUMBER,a.CPACKING_TIME PRINT_NAME FROM dbo.TBL_SFC_PACKAGE a 
                                       LEFT JOIN dbo.TBL_SFC_PACKAGE_EXTEND b ON a.CID=b.CPKG_ID
                                       WHERE a.CPARENT_ID={CID} ORDER BY a.CDATETIME_CREATED DESC");
                rst.Success = true;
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
        /// 点击查看Set信息
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPackage_Set(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT a.CBARCODE,a.CLOT_ID,a.CITEM_NO,a.CITEM_VERSION,a.CCUST_CODE,a.CCYCLE_CODE,a.CCLEAR_CODE,
                                        a.CTYPE,a.CDATETIME_CREATED  FROM dbo.TBL_SFC_PACKAGE_SET a WHERE a.CPKG_ID={CID}");
                rst.Success = true;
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
        /// 包装信息查询
        /// </summary>
        /// <param name="orderNo">工单号</param>
        /// <param name="itemNo">产品型号</param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="customerCode">客户编号</param>
        /// <param name="customerItemNo">客户料号</param>
        /// <param name="cycle">周期</param>
        /// <param name="barcode">条码</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="level">1内，2外</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllPacketDatas_WPF(string orderNo, string itemNo, DateTime startTime, DateTime endTime, string customerCode, string customerItemNo, string cycle, string barcode, int pageIndex, int pageSize, int level = 0)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // 只取日期部分（去除时分秒）
                DateTime startDate = startTime.Date;
                DateTime endDate = endTime.Date.AddDays(1).AddSeconds(-1); // 包含当天23:59:59

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_SFC_PACKAGE_EXTEND, TBL_SYS_USER>((a, b, c) => new object[] {
                    JoinType.Inner, a.CID == b.CPKG_ID,
                    JoinType.Left, a.CUSER_CREATED == c.CUSER_NAME
                })
                    .Where(a => a.CSTATE == "A" && a.CPACKING_TIME >= startDate && a.CPACKING_TIME <= endDate)
                    .WhereIF(!string.IsNullOrEmpty(orderNo), a => a.CORDER_NO.Contains(orderNo))
                    .WhereIF(!string.IsNullOrEmpty(itemNo), (a, b, c) => b.CITEM_NO.Contains(itemNo))
                    .WhereIF(!string.IsNullOrEmpty(customerCode), (a, b, c) => a.CCUSTOMER_CODE.Contains(customerCode))
                    .WhereIF(!string.IsNullOrEmpty(customerItemNo), (a, b, c) => a.CCUSTOMER_ITEM_NO.Contains(customerItemNo))
                    .WhereIF(!string.IsNullOrEmpty(cycle), (a, b, c) => a.CCYCLE.Contains(cycle))
                    .WhereIF(!string.IsNullOrEmpty(barcode), (a, b, c) => a.CBARCODE.Contains(barcode))
                    .WhereIF(level != 0, (a, b, c) => a.CLEVEL == level)
                    .OrderBy(a => a.CPACKING_TIME, OrderByType.Desc)
                    .Select((a, b, c) => new
                    {
                        a.CID,
                        a.CLEVEL,
                        a.CORDER_NO,
                        CMO_LOT = a.CORDER_NO,
                        b.CITEM_NO,
                        b.CITEM_VERSION,
                        a.CCUSTOMER_CODE,
                        a.CCUSTOMER_ITEM_NO,
                        a.CCYCLE,
                        a.CQTY,
                        a.CPACKING_TIME,
                        a.CBARCODE,
                        c.CDISPLAY_NAME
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

        /// <summary>
        /// 包装信息详情
        /// </summary>
        /// <param name="lever">1：内包 2：外箱</param>
        /// <param name="id">包装id</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllPacketList_WPF(int lever, long id, int pageIndex = 1, int pageSize = 10)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //外箱详情
                if (lever == 2)
                {
                    RefAsync<int> totalCount = 0;
                    var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_SFC_PACKAGE_EXTEND>((a, b) => new object[] {
                               JoinType.Inner, a.CID==b.CPKG_ID
                    })
                        .Where((a, b) => a.CPARENT_ID == id && a.CLEVEL == 1)
                        .Select((a, b) => new
                        {
                            a.CID,
                            a.CBARCODE,
                            a.CQTY,
                            b.CIS_END_BOX
                        }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                }
                else//内包
                {
                    //内包的数据
                    // var data = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_SFC_PACKAGE_EXTEND>((a, b) => new object[] {JoinType.Inner, a.CID==b.CPKG_ID}).Where((a, b) => a.CID == id && a.CLEVEL == 1).FirstAsync();
                    var data = await DBProvider.MainDB.Queryable<VM_PACKAGE>().Where(a => a.CID == id).FirstAsync();
                    //解析内包所有的标签信息
                    if (data != null)
                    {
                        List<InPkgDTO> inpkgDatas = new List<InPkgDTO>();
                        //获取关联的标签信息
                        var relevanceId = await DBProvider.MainDB.Queryable<TBL_BD_TEMPLATE_FUNCTION>().Where(n => n.CTEMPLATE_ID == data.CTEMP_ID).Select(a => a.CFUNCTION_ID).ToListAsync();
                        //解析标签信息
                        if (relevanceId.Any())
                        {
                            var functionDatas = await DBProvider.MainDB.Queryable<TBL_BD_FUNCTION>()
                                .Where(n => relevanceId.Contains(n.CID))
                                .Select(a => new
                                {
                                    a.CFUNCTION_PARAMETER,
                                    a.CFUNCTION_NAME
                                }).ToListAsync();

                            foreach (var function in functionDatas)
                            {
                                InPkgDTO dTO = new InPkgDTO();
                                // 使用反射获取Package字段值
                                string fieldValue = GetFieldValue(data, function.CFUNCTION_PARAMETER);
                                dTO.CFUNCTION_NAME = function.CFUNCTION_NAME;
                                dTO.CFUNCTION_PARAMETER = function.CFUNCTION_PARAMETER;
                                dTO.CFUNCTION_VALUE = fieldValue;
                                inpkgDatas.Add(dTO);
                            }
                        }
                        rst.Success = true;
                        rst.Datas = inpkgDatas;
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
        /// <summary>
        /// 通过反射获取对应的标签值
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        private string GetFieldValue(object obj, string fieldName)
        {
            if (obj == null || string.IsNullOrEmpty(fieldName))
                return null;

            Type type = obj.GetType();

            // 尝试获取公共实例字段
            FieldInfo fieldInfo = type.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            // 如果找不到字段，尝试获取属性
            if (fieldInfo == null)
            {
                PropertyInfo propertyInfo = type.GetProperty(fieldName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                if (propertyInfo != null)
                {
                    object value = propertyInfo.GetValue(obj);
                    return value?.ToString();
                }
            }
            else
            {
                object value = fieldInfo.GetValue(obj);
                return value?.ToString();
            }

            return " ";
        }
        /// <summary>
        /// 根据外箱或内包条码获取打印数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetOuterOrInnerPacketList_WPF(PrintOuterOrInnerDTO dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var pkgList = await db.Queryable<TBL_SFC_PACKAGE>().Where(n => dto.barCode.Contains(n.CBARCODE)).ToListAsync();
                    var cids = pkgList.Select(n => n.CID).ToList();
                    var pkgExList = await db.Queryable<TBL_SFC_PACKAGE_EXTEND>().Where(n => cids.Contains(n.CPKG_ID)).ToListAsync();
                    PKgCommon _pkgComm = new PKgCommon(db);
                    List<TemplateTagDto> tagList = await _pkgComm.GetPrinterTags(dto.printPkgType, pkgList, pkgExList, -1);
                    rst.Success = true;
                    rst.Datas = tagList;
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
        /// 查询分拣机上传记录
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFJZList(string condition, DateTime? startDate, DateTime? endDate, int pageIndex = 1, int pageSize = 20)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_FJZ>()
                    .WhereIF(startDate != null, a => a.SortingTime >= startDate)
                    .WhereIF(endDate != null, a => a.SortingTime <= endDate)
                    .WhereIF(!string.IsNullOrEmpty(condition), a =>
                        SqlFunc.IsNull(a.MachineCode, "").Contains(condition) ||
                        SqlFunc.IsNull(a.OrderNo, "").Contains(condition) ||
                        SqlFunc.IsNull(a.ItemNo, "").Contains(condition) ||
                        SqlFunc.IsNull(a.SortingQRCode, "").Contains(condition))
                    .OrderBy(a => new { a.SortingTime, a.CDATETIME_CREATED }, OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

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

        /// <summary>
        /// 查询分拣机SET码记录
        /// </summary>
        /// <param name="mainId"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFJZItemList(long mainId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_FJZ_ITEM>()
                    .Where(a => a.CMAIN_ID == mainId)
                    .WhereIF(!string.IsNullOrEmpty(condition), a => SqlFunc.IsNull(a.SETCODE, "").Contains(condition))
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .ToListAsync();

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
        /// 添加SET码
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddFJZItem(TBL_BD_FJZ_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (await DBProvider.MainDB.Queryable<TBL_BD_FJZ_ITEM>().FirstAsync(a => a.CMAIN_ID == model.CMAIN_ID && a.SETCODE == model.SETCODE) != null)
                {
                    rst.Success = false;
                    rst.Content = $"Set码【{model.SETCODE}】重复！";
                    return rst;
                }

                int result = await DBProvider.MainDB.Insertable<TBL_BD_FJZ_ITEM>(model).ExecuteCommandAsync();
                if (result > 0)
                {
                    rst.Success = true;
                    rst.Content = "添加成功！";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "添加失败！";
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