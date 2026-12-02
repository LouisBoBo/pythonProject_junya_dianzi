using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using SqlSugar.DbConvert;
using System.Data;

namespace CI.Server.Plugins.SFC.Controllers
{
    /// <summary>
    /// 信息中心 IPQC 
    /// </summary> 
    public partial class InfoCenterController
    {
        /// <summary>
        /// 获取IPQC检验记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("ipqc/inspect/record")]
        public async Task<FunctionResult> GetIPQCInspectRecordAsync(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Content = $"流程卡号不能为空";
                    rst.Success = false;
                    return rst;
                }

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }
                DataTable dt = await sp.QueryData(2, condition, db);
                if (dt != null)
                {
                    //返回存储过程数据
                    rst.Success = true;
                    rst.Datas = dt;
                    return rst;
                }

                var datas = await db.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS, TBL_BD_ITEM, VM_ALL_USER, TBL_SYS_USER, TBL_NP_TEMPLATE>((a, b, c, d, e, f) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID==f.CID})
                    .Where(a => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO)
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f) => new
                    {
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        a.CUSTOMER_CODE,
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
                        CMO_LOT = a.CMO_LOT
                    }).ToListAsync();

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
        /// 获取IPQC检验记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("ipqc/inspect/recordJYDZ")]
        public async Task<FunctionResult> GetIPQCInspectRecordAsyncJYDZ(string condition)
        {
            //由于信息中心品质检查tab出现不同工单编号，这里加上工单编号过滤
            var orderNo = GetOrderInfoNo(condition);

            string OrderInfo = GetOrderInfoNoByAssay(condition);

            if (!string.IsNullOrEmpty(OrderInfo))
            {
                condition = OrderInfo;
            }

            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(condition))
                {
                    rst.Content = $"流程卡号不能为空";
                    rst.Success = false;
                    return rst;
                }

                //var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                //if (moInfo == null)
                //{
                //    rst.Success = false;
                //    rst.Content = $"流程卡号{condition}在系统不存在";
                //    return rst;
                //}

                var datas = await db.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS, TBL_BD_ITEM, VM_ALL_USER, TBL_SYS_USER, TBL_NP_TEMPLATE, TBL_MO>((a, b, c, d, e, f, g) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID==f.CID,
                        JoinType.Left, a.CMO_LOT==g.CORDER_NO})
                       //.Where((a,b,c) => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO)
                       .Where((a, b, c) => a.CSTATE == "A" && c.CITEM_NO == condition)
                       .WhereIF(!string.IsNullOrWhiteSpace(orderNo), (a, b, c) =>a.CMO_LOT== orderNo)
                    .OrderBy((a, b, c, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        a.CUSTOMER_CODE,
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
                        CMO_LOT = a.CMO_LOT,
                        CUST_CODE = g.CUST_CODE
                    }).ToListAsync();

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
        /// 获取IPQC检验详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("ipqc/inspect/details/{id}")]
        public async Task<FunctionResult> GetIPQCInspectDetailsAsync(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<TBL_QM_INSPECTION_RECORD_ITEM> datas = await db.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b, c) => new object[] {
                        JoinType.Left, a.CTEMPLATE_ITEM_ID==b.CID,
                        JoinType.Left, b.CCHECK_CONTENT==c.CID})
                    .Where((a, b, c) => a.CINSPECTION_RECORD_ID == id)
                    .OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc)
                    .Select((a, b, c) => new TBL_QM_INSPECTION_RECORD_ITEM
                    {
                        CID = a.CID,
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
                        CINPUT_VALUE = a.CINPUT_VALUE,
                        CRESULT = a.CRESULT,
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
                    }).ToListAsync();

                foreach (var item in datas)
                {
                    item.CFILE_LIST = await db.Queryable<TBL_QM_INSPECT_RECORD_FILE>().Where(a => a.CINSPECT_RECORD_ITEM_ID == item.CID).ToListAsync();
                }

                rst.Datas = datas;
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
