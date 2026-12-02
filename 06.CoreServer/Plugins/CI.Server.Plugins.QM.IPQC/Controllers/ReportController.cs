using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class ReportController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {
        public ReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// Web检验记录查询
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="orderNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="cmoLot"></param>
        /// <param name="cshift"></param>
        /// <param name="templateId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="processid"></param>
        /// <param name="cresult">检验结果：-1全部、1合格、2不合格</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPageData(long typeId, string orderNo, string itemNo, string cmoLot, string cshift, long templateId, string startTime, string endTime, int pageIndex, int pageSize, long processid = 0, int cresult=-1)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);

                string userName = CurrentUserName;//当前登录用户
                long userId = 0;
                var UserModel = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == userName).FirstAsync();
                if (UserModel != null)
                {
                    userId = UserModel.CID;
                }
                //用户是否有关联工序
                var UserOrgModel = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS_USER_LINK>().Where(x => x.CUSER_ID == userId).FirstAsync();
                if (UserOrgModel == null)
                {
                    //用户没有关联工序，则查所有工序的数据
                    userId = 0;
                }                
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS, TBL_BD_ITEM,
                    VM_ALL_USER, TBL_SYS_USER, TBL_NP_TEMPLATE, TBL_MO, TBL_BD_PROCESS_USER_LINK>((a, b, c, d, e, f, g, u) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID, JoinType.Left, a.CITEM_ID == c.CID, JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,JoinType.Left, a.CTEMPLATE_ID==f.CID,JoinType.Left,a.CSCAN_BARCODE==g.CORDER_NO
                        ,JoinType.Left,a.CPROCESS_ID==u.CPROCESS_ID})
                    .With(SqlWith.NoLock)
                    .Where(a => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processid != 0, a => a.CPROCESS_ID == processid)
                    .WhereIF(templateId != 0, (a, b, c, d, e, f) => f.CID == templateId && f.CTEMPLATE_TYPE_ID == 3)
                    .WhereIF(cresult != -1, (a, b, c, d, e, f) => a.CRESULT == cresult)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, e, f) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(cmoLot != "", (a, b, c, d, e, f) => (SqlFunc.IsNull(a.CMO_LOT, "")).Contains(cmoLot))
                    .WhereIF(userId != 0, (a, b, c, d, e, f, g, u) => u.CUSER_ID == userId)//用户有关联工序，则只查用户关联工序的数据
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        //CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, g.CUST_CODE),
                        a.CSHIFT,
                        a.CINSPECT_QTY,
                        a.CSUBMIT_QTY,
                        a.CINSPECT_TIME,
                        a.CRESULT,
                        a.CREMARK,
                        a.CCHECK_TIME,
                        a.CSTATUS,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = c.CITEM_NO,
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        CCHECK_DISPLAY_NAME = e.CDISPLAY_NAME,
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,
                        CMO_LOT = SqlFunc.IsNull(a.CMO_LOT, a.CSCAN_BARCODE)
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// IPQC检验项目
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetInspectItem(long inspectId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b, c) => new object[] {
                JoinType.Left, a.CTEMPLATE_ITEM_CODE==b.CTEMPLATE_ITEM_CODE ,JoinType.Left, b.CCHECK_CONTENT==c.CID})
                    .Where((a, b, c) => a.CINSPECTION_RECORD_ID == inspectId)
                    .Select((a, b, c) => new TBL_QM_INSPECTION_RECORD_ITEM
                    {
                        CID = a.CID,
                        CINSPECTION_RECORD_ID = a.CINSPECTION_RECORD_ID,
                        CTEMPLATE_ITEM_ID = a.CTEMPLATE_ITEM_ID,
                        CTEMPLATE_ITEM_CODE = a.CTEMPLATE_ITEM_CODE,
                        CTEMPLATE_ITEM_NAME = a.CTEMPLATE_ITEM_NAME,
                        CTEMPLATE_ITEM_DESC = a.CTEMPLATE_ITEM_DESC,
                        CSEQ = a.CSEQ,
                        CTEMPLATE_ITEM_TAG = a.CTEMPLATE_ITEM_TAG,
                        CSTANDARD_VALUE = a.CSTANDARD_VALUE,
                        CUNIT = a.CUNIT,
                        CSTANDARD_MIN_VALUE = a.CSTANDARD_MIN_VALUE,
                        CSTANDARD_MAX_VALUE = a.CSTANDARD_MAX_VALUE,
                        CALARM_MIN_VALUE = a.CALARM_MIN_VALUE,
                        CALARM_MAX_VALUE = a.CALARM_MAX_VALUE,
                        CINPUT_VALUE = SqlFunc.IIF(a.CINPUT_VALUE == "" || a.CINPUT_VALUE == null, "/", SqlFunc.ToString(a.CINPUT_VALUE)),
                        CRESULT = a.CINPUT_VALUE =="REJ"?2: a.CRESULT,
                        CINPUT_TYPE = b.CINPUT_TYPE,
                        CSTANDARD_VALUE_TYPE = b.CSTANDARD_VALUE_TYPE,
                        CIS_SHOW_STANDARD = b.CIS_SHOW_STANDARD,
                        CDEFAULT_VALUE_TYPE = b.CDEFAULT_VALUE_TYPE,
                        CDEFAULT_VALUE = b.CDEFAULT_VALUE,
                        CLIST_SOURCE_TYPE = b.CLIST_SOURCE_TYPE,
                        CLIST_SOURCE = b.CLIST_SOURCE,
                        CIS_MUST = b.CIS_MUST,
                        CIS_CHECK_RESULT = b.CIS_CHECK_RESULT,
                        CCHECK_WAY = b.CCHECK_WAY,
                        CREGEX_NAME = c.CREGEX_NAME,
                        UPPER_TOLERANCE = a.UPPER_TOLERANCE,
                        LOWER_TOLERANCE = a.LOWER_TOLERANCE,
                        CDATETIME_CREATED = a.CDATETIME_CREATED,
                        CALARM_MAX_VALUE_NAME = SqlFunc.IIF(a.CALARM_MAX_VALUE == 0 || a.CALARM_MAX_VALUE == null, "/", SqlFunc.ToString(a.CALARM_MAX_VALUE)),
                        CSTANDARD_MAX_VALUE_NAME = SqlFunc.IIF(a.CSTANDARD_MAX_VALUE == 0 || a.CSTANDARD_MAX_VALUE == null, "/", SqlFunc.ToString(a.CSTANDARD_MAX_VALUE)),
                        CALARM_MIN_VALUE_NAME = SqlFunc.IIF(a.CALARM_MIN_VALUE == 0 || a.CALARM_MIN_VALUE == null, "/", SqlFunc.ToString(a.CALARM_MIN_VALUE)),
                        CSTANDARD_MIN_VALUE_NAME = SqlFunc.IIF(a.CSTANDARD_MIN_VALUE == 0 || a.CSTANDARD_MIN_VALUE == null, "/", SqlFunc.ToString(a.CSTANDARD_MIN_VALUE)),
                        CCOLOR = ""
                    }).OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToListAsync();

                var datas1 = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM_INSPECTION_STANDARD>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CTEMP_ID && a.CITEM_ID == b.CITEM_ID && a.CPROCESS_ID == b.CPROCESS_ID })
                    .Where((a, b) => a.CID == inspectId).Select((a, b) => new TBL_BD_ITEM_INSPECTION_STANDARD { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();

                if (datas1.Count > 0)
                {
                    foreach (var item in datas)
                    {
                        var data1 = datas1.FirstOrDefault(x => x.CTEMP_ITEM_ID == item.CTEMPLATE_ITEM_ID);
                        if (data1 != null)
                        {
                            item.CSTANDARD_MAX_VALUE = data1.CMAX_STANDARD;
                            item.CSTANDARD_MIN_VALUE = data1.CMIN_STANDARD;
                            item.CALARM_MAX_VALUE = data1.CMAX_WARN;
                            item.CALARM_MIN_VALUE = data1.CMIN_WARN;
                            item.UPPER_TOLERANCE = data1.CMAX_TOLERANCE;
                            item.LOWER_TOLERANCE = data1.CMIN_TOLERANCE;
                            if (data1.CTYPE == 2)
                            {
                                if (data1.CCOMPARE_SYMBOL == "＞" || data1.CCOMPARE_SYMBOL == "≥")
                                {
                                    item.CSTANDARD_MAX_VALUE_NAME = "∞";
                                    item.CALARM_MAX_VALUE_NAME = "∞";
                                    item.CALARM_MIN_VALUE_NAME = "/";
                                    item.CSTANDARD_MIN_VALUE_NAME = "/";
                                }
                                if (data1.CCOMPARE_SYMBOL == "＜" || data1.CCOMPARE_SYMBOL == "≤")
                                {
                                    item.CSTANDARD_MAX_VALUE_NAME = "/";
                                    item.CALARM_MAX_VALUE_NAME = "/";
                                    item.CSTANDARD_MIN_VALUE = 0;
                                    item.CALARM_MIN_VALUE = 0;
                                    item.CALARM_MIN_VALUE_NAME = "/";
                                    item.CSTANDARD_MIN_VALUE_NAME = "/";
                                }
                            }
                            else
                            {
                                item.CALARM_MAX_VALUE_NAME = (data1.CMAX_WARN == 0 || data1.CMAX_WARN == null) ? "/" : data1.CMAX_WARN.ToString();
                                item.CSTANDARD_MAX_VALUE_NAME = (data1.CMAX_STANDARD == 0 || data1.CMAX_STANDARD == null) ? "/" : data1.CMAX_STANDARD.ToString();
                                item.CALARM_MIN_VALUE_NAME = (data1.CMIN_WARN == 0 || data1.CMIN_WARN == null) ? "/" : data1.CMIN_WARN.ToString();
                                item.CSTANDARD_MIN_VALUE_NAME = (data1.CMIN_STANDARD == 0 || data1.CMIN_STANDARD == null) ? "/" : data1.CMIN_STANDARD.ToString();
                            }
                        }
                    }
                }

                foreach (var item in datas)
                {
                    if (item.CRESULT == 0)
                    {
                        //不合格红色
                        item.CCOLOR = "#FF0000";
                    }
                    else
                    {
                        //合格黑色
                        item.CCOLOR = "#000000";
                        //超出预警值深卡其色
                        if (item.CINPUT_TYPE == 1)
                        {
                            if (!string.IsNullOrEmpty(item.CINPUT_VALUE))
                            {
                                if (item.CINPUT_VALUE.Contains(";"))
                                {
                                    var aa = item.CINPUT_VALUE.Split(';');
                                    foreach (var item1 in aa)
                                    {
                                        if (!string.IsNullOrEmpty(item1.Trim()))
                                        {
                                            decimal a = 0;
                                            if (decimal.TryParse(item1, out a))
                                            {
                                                //var a = Convert.ToDecimal(item1);
                                                if (a < item.CALARM_MIN_VALUE || a > item.CALARM_MAX_VALUE)
                                                {
                                                    item.CCOLOR = "#BDB76B";
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    decimal a = 0;
                                    if (decimal.TryParse(item.CINPUT_VALUE, out a))
                                    {
                                        //var a = Convert.ToDecimal(item.CINPUT_VALUE);
                                        if (a < item.CALARM_MIN_VALUE || a > item.CALARM_MAX_VALUE)
                                        {
                                            item.CCOLOR = "#BDB76B";
                                        }
                                    }
                                }
                            }
                        }
                    }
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
        /// 删除未审核数据
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> DeleteData(long cid)
        {
            FunctionResult rst = new FunctionResult();
            var data = await DBProvider.MainDB.Deleteable<TBL_QM_INSPECT_RECORD>().Where(x => x.CID == cid).ExecuteCommandAsync();
            if (data < 1)
            {
                rst.Success = false;
                rst.Content = "删除失败";
                return rst;
            }
            rst.Content = "删除成功";
            return rst;
        }

        /// <summary>
        /// IPQC检验项目查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInspectItemData(long typeId, string orderNo, string itemNo, string cmoLot, string cshift, long templateId, int cresult, long processId, string itemName, string startTime, string endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                string userName = CurrentUserName;//当前登录用户
                long userId = 0;
                var UserModel = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == userName).FirstAsync();
                if (UserModel != null)
                {
                    userId = UserModel.CID;
                }
                //用户是否有关联工序
                var UserOrgModel = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS_USER_LINK>().Where(x => x.CUSER_ID == userId).FirstAsync();
                if (UserOrgModel == null)
                {
                    //用户没有关联工序，则查所有工序的数据
                    userId = 0;
                }
                //用户有关联工序，则只查用户关联工序的数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS,
                    TBL_SYS_USER, TBL_SYS_USER, TBL_NP_TEMPLATE, TBL_QM_INSPECTION_RECORD_ITEM, TBL_BD_ITEM, TBL_MO, TBL_BD_PROCESS_USER_LINK>((a, b, d, e, f, g, h, i, u) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID, JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                    JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,JoinType.Left, a.CTEMPLATE_ID==f.CID, JoinType.Left, a.CID==g.CINSPECTION_RECORD_ID,
                        JoinType.Left,a.CITEM_ID==h.CID,JoinType.Left,a.CSCAN_BARCODE==i.CORDER_NO,JoinType.Left,a.CPROCESS_ID==u.CPROCESS_ID})
                    .With(SqlWith.NoLock)
                    .Where(a => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(templateId != 0, (a, b, d, e, f) => f.CID == templateId && f.CTEMPLATE_TYPE_ID == 3)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(cresult != 0, a => a.CRESULT == cresult)
                    .WhereIF(itemNo != "", (a, b, d, e, f, g, h) => h.CITEM_NO.Contains(itemNo))
                    .WhereIF(cmoLot != "", (a, b, d, e, f) => (SqlFunc.IsNull(a.CMO_LOT, "")).Contains(cmoLot))
                    .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(userId != 0, (a, b, d, e, f, g, h, i, u) => u.CUSER_ID == userId)//用户有关联工序，则只查用户关联工序的数据
                    .WhereIF(itemName != "", (a, b, d, e, f, g) => (SqlFunc.IsNull(g.CTEMPLATE_ITEM_NAME, "")).Contains(itemName))
                    .OrderBy((a, b, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, d, e, f, g, h, i) => new
                    {
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, i.CUST_CODE),
                        a.CSHIFT,
                        a.CINSPECT_QTY,
                        a.CSUBMIT_QTY,
                        a.CINSPECT_TIME,
                        a.CRESULT,
                        a.CREMARK,
                        a.CCHECK_TIME,
                        a.CSTATUS,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = h.CITEM_NO,
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        CCHECK_DISPLAY_NAME = e.CDISPLAY_NAME,
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,
                        CMO_LOT = a.CMO_LOT,
                        g.CTEMPLATE_ITEM_NAME,
                        g.CINPUT_VALUE
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// 获取工序下拉框数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Inner, a.CPROCESS_ID == b.CID })
                    .Where((a, b) => (b.CPROCESS_NO + b.CPROCESS_NAME).Contains(condition))
                    .Select((a, b) => new
                    {
                        a.CPROCESS_ID,
                        b.CPROCESS_NAME
                    })
                    .MergeTable()
                    .GroupBy(a => a.CPROCESS_ID).GroupBy(a => a.CPROCESS_NAME).ToListAsync();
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
        /// 获取IPQC模板关联的工序
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetQMLinkProcessList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Inner, a.CPROCESS_ID == b.CID })
                    .Where((a, b) => (b.CPROCESS_NO + b.CPROCESS_NAME).Contains(condition))
                    .Select((a, b) => new
                    {
                        a.CPROCESS_ID,
                        b.CPROCESS_NO,
                        b.CPROCESS_NAME
                    })
                    .MergeTable()
                    .Distinct().ToListAsync();
                rst.Datas = datas.OrderBy(x => x.CPROCESS_NO).ToList();
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 检验记录审核修改
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> EditItems(List<TBL_QM_INSPECTION_RECORD_ITEM> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var re = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().FirstAsync(x => x.CID == list[0].CINSPECTION_RECORD_ID);
                if (re == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到该检验数据！";
                    return rst;
                }
                if (list.Any(x => x.CRESULT != 1))
                {
                    re.CRESULT = 1;
                }
                else
                {
                    re.CRESULT = 2;
                }
                re.CUSER_MODIFIED = CurrentUserName;
                re.CDATETIME_MODIFIED = DateTime.Now;
                re.CREMARK = "检验记录审核页面修改！";

                var db = DBProvider.MainDB;
                db.BeginTran();
                try
                {
                    var result = db.Updateable<TBL_QM_INSPECT_RECORD>(re).ExecuteCommand();
                    if (result < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "更新检验记录表数据失败！";
                        return rst;
                    }
                    var result1 = db.Updateable<TBL_QM_INSPECTION_RECORD_ITEM>(list).ExecuteCommand();
                    if (result1 < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "更新检验记录项目表数据失败！";
                        return rst;
                    }
                }
                catch (Exception ex)
                {
                    db.RollbackTran();
                    rst.Success = false;
                    rst.Content = ex.Message;
                    return rst;
                }
                db.CommitTran();

                rst.Success = true;
                rst.Content = "修改数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 检验记录报表
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="cmoLot"></param>
        /// <param name="orderNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="cshift"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetReport(string templateId, string cmoLot, string orderNo, string itemNo, string cshift, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@templateId", templateId);
                var p2 = new SugarParameter("@cmoLot", cmoLot);
                var p3 = new SugarParameter("@itemNo", itemNo);
                var p4 = new SugarParameter("@orderNo", orderNo);
                var p5 = new SugarParameter("@cshift", cshift);
                var p6 = new SugarParameter("@startDt", startDt);
                var p7 = new SugarParameter("@endDt", endDt);
                var p8 = new SugarParameter("@pageIndex", pageIndex);
                var p9 = new SugarParameter("@pageSize", pageSize);
                var p10 = new SugarParameter("@totalCount", 0, true);//设置为output
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_IPQC_REPORT", p1, p2, p3, p4, p5, p6, p7, p8, p9, p10);//返回dt

                if (p10.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p10.Value);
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
        /// IPQC员工检验不良率
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="condition"></param>
        /// <param name="shift"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetInspectNgRate(string year, string month, string condition, string shift)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@year", year);
                var p2 = new SugarParameter("@month", month);
                var p3 = new SugarParameter("@shift", shift);
                var p4 = new SugarParameter("@condition", condition);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_IPQC_NG_RATE", p1, p2, p3, p4);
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
		/// IPQC首件合格率
		/// </summary>
		/// <param name="processId"></param>
		/// <param name="result"></param>
		/// <param name="startTime"></param>
		/// <param name="endTime"></param>
		/// <returns></returns>
		[HttpGet]
        public dynamic FirstRate(long processId,int result, DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p0 = new SugarParameter("@processId", processId);
				var p00 = new SugarParameter("@result", result);
				var p1 = new SugarParameter("@startDate", startTime);
                var p2 = new SugarParameter("@endDate", endTime);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_IPQC_FIRST_RATE", p0, p00, p1, p2);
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
		/// IPQC巡检合格率
		/// </summary>
		/// <param name="processId"></param>
		/// <param name="result"></param>
		/// <param name="startTime"></param>
		/// <param name="endTime"></param>
		/// <returns></returns>
		[HttpGet]
        public dynamic PatrolRate(long processId,int result, DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p0 = new SugarParameter("@processId", processId);
				var p00 = new SugarParameter("@result", result);
				var p1 = new SugarParameter("@startDate", startTime);
                var p2 = new SugarParameter("@endDate", endTime);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_IPQC_PATROL_RATE", p0, p00, p1, p2);
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        #region 深圳博敏额外要求界面，查询流程卡过数记录，当信息中心开发以后去掉

        /// <summary>
        /// 获取产品下拉框数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItems(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CITEM_NO.Contains(condition))
                    .Select(x => new { x.CID, x.CITEM_NO }).Take(number).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取流程卡下拉框数据
        /// </summary>
        /// <param name="condition">关键词</param>
        /// <param name="number">条数</param>
        /// <param name="itemId">产品ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMos(string condition, int number, long? itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .WhereIF(itemId != null, x => x.CITEM_ID == itemId)
                    .Where(x => (SqlFunc.IsNull(x.CORDER_NO, "") + SqlFunc.IsNull(x.CMO_LOT, "")).Contains(condition))
                    .Select(x => new { x.CID, x.CMO_LOT }).Take(number).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 查询过数数据接口
        /// </summary>
        /// <param name="condition">关键词</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessFlowInfos(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync($@" exec SP_ERP_HOLDINGTIME '{condition}'");
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        #endregion
    }
}
