using CI.Server.Infrastructure;
using CI.Server.Plugins.SFC.Models;
using CI.Server.Plugins.SFC.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.SFC.Controllers
{
    /// <summary>
    /// 信息中心 生产记录
    /// </summary>
    public partial class InfoCenterController
    {
        SpQuery sp = new SpQuery();
        /// <summary>
        /// 获取生产记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("wc/record")]
        public async Task<FunctionResult> GetWsRecordInfoAsync(string condition)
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

                string OrderInfo = GetOrderInfoNo(condition);

                if (!string.IsNullOrEmpty(OrderInfo))
                {
                    condition = OrderInfo;
                }

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }

                DataTable dt = await sp.QueryData(1, condition, db);
                if (dt != null)
                {
                    //返回存储过程数据
                    rst.Success = true;
                    rst.Datas = dt;
                    return rst;
                }

                var datas = await db.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, TBL_SYS_USER, TBL_BD_WC,
                TBL_NP_TEMPLATE, TBL_SYS_USER>((a, b, c, d, f, h, i, m) => new object[] {
                    JoinType.Left,  a.CPROCESS_ID==b.CID,
                    JoinType.Left,  a.CWC_ID==c.CID,
                    JoinType.Left,  a.CITEM_ID==d.CID,
                    JoinType.Left,  a.CSTART_USER_NAME==f.CUSER_NAME,
                    JoinType.Left,(c.CPARENT_WC_ID == h.CID || c.CPARENT==h.CID),
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                    JoinType.Left, a.CCHECK_USER_NAME==m.CUSER_NAME})
                .Where((a, b, c, d, f, h, i, m) => a.CSTATE == "A" && (a.CSCAN_BARCODE == moInfo.CORDER_NO || a.CSCAN_BARCODE == moInfo.CMO_LOT))
                .OrderBy((a, b, c, d, f, h, i, m) => a.CSTART_TIME, OrderByType.Asc)
                .Select((a, b, c, d, f, h, i, m) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    a.CWC_ID,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.CDISPLAY_NAME,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.CDISPLAY_NAME,
                    CIS_IMAGES = a.CIS_IMAGES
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
        /// 获取水平线
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("wc/horizontalJYDZ")]
        public async Task<FunctionResult> GetWsHorizontalLineQueryAsyncJYDZ(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string OrderInfo = GetOrderInfoNo(condition);

                if (!string.IsNullOrEmpty(OrderInfo))
                {
                    condition = OrderInfo;
                }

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
                var linkList = await db.Queryable<VM_TBL_EAP_DEVICE_LINK>().Select(x=>x.CDEVICE_NO).ToListAsync();

                var datas = await db.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, TBL_SYS_USER, TBL_BD_WC,
                TBL_NP_TEMPLATE, TBL_SYS_USER>((a, b, c, d, f, h, i, m) => new object[] {
                    JoinType.Left,  a.CPROCESS_ID==b.CID,
                    JoinType.Left,  a.CWC_ID==c.CID,
                    JoinType.Left,  a.CITEM_ID==d.CID,
                    JoinType.Left,  a.CSTART_USER_NAME==f.CUSER_NAME,
                    JoinType.Left,(c.CPARENT_WC_ID == h.CID || c.CPARENT==h.CID),
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                    JoinType.Left, a.CCHECK_USER_NAME==m.CUSER_NAME})
                .Where((a, b, c, d, f, h, i, m) => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO && linkList.Contains( c.CWC_NO))
                .OrderBy((a, b, c, d, f, h, i, m) => a.CSTART_TIME, OrderByType.Asc)
                .Select((a, b, c, d, f, h, i, m) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.CDISPLAY_NAME,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.CDISPLAY_NAME,
                    CIS_IMAGES = a.CIS_IMAGES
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
        /// 获取生产记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("wc/recordJYDZ")]
        public async Task<FunctionResult> GetWsRecordInfoAsyncJYDZ(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string OrderInfo = GetOrderInfoNo(condition);

                if (!string.IsNullOrEmpty(OrderInfo))
                {
                    condition = OrderInfo;
                }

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

                var datas = await db.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, TBL_SYS_USER, TBL_BD_WC,
                TBL_NP_TEMPLATE, TBL_SYS_USER,TBL_MO>((a, b, c, d, f, h, i, m,g) => new object[] {
                    JoinType.Left,  a.CPROCESS_ID==b.CID,
                    JoinType.Left,  a.CWC_ID==c.CID,
                    JoinType.Left,  a.CITEM_ID==d.CID,
                    JoinType.Left,  a.CSTART_USER_NAME==f.CUSER_NAME,
                    JoinType.Left,(c.CPARENT_WC_ID == h.CID || c.CPARENT==h.CID),
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                    JoinType.Left, a.CCHECK_USER_NAME==m.CUSER_NAME,
                    JoinType.Left,a.CSCAN_BARCODE==g.CORDER_NO})
                .Where((a, b, c, d, f, h, i, m) => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO)
                .OrderBy((a, b, c, d, f, h, i, m) => a.CSTART_TIME, OrderByType.Asc)
                .Select((a, b, c, d, f, h, i, m,g) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.CDISPLAY_NAME,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.CDISPLAY_NAME,
                    CIS_IMAGES = a.CIS_IMAGES,
                    BOARD_TYPE = a.BOARD_TYPE,
                    a=g.CUST_CODE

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
        /// 获取生产记录详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("wc/record/details/{id}")]
        public async Task<FunctionResult> GetWsRecordDetailsAsync(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await db.Queryable<TBL_SFC_WS_LOG_ITEM, TBL_SFC_WS_LOG, TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, d, b, c) => new object[] {
                        JoinType.Left,a.CWS_LOG_ID==d.CID,
                        JoinType.Left, a.CTEMPLATE_ITEM_CODE==b.CTEMPLATE_ITEM_CODE && d.CTEMPLATE_ID==b.CTEMPLATE_ID ,
                    JoinType.Left, b.CCHECK_CONTENT==c.CID})
                    .Where((a, d, b, c) => a.CWS_LOG_ID == id)
                    .OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc)
                    .Select((a, d, b, c) => new
                    {
                        a.CID,
                        a.CWS_LOG_ID,
                        a.CTEMPLATE_ITEM_CODE,
                        a.CTEMPLATE_ITEM_NAME,
                        a.CTEMPLATE_ITEM_DESC,
                        a.CSEQ,
                        a.CTEMPLATE_ITEM_TAG,
                        a.CSTANDARD_VALUE,
                        a.CUNIT,
                        a.CSTANDARD_MIN_VALUE,
                        a.CSTANDARD_MAX_VALUE,
                        a.CALARM_MIN_VALUE,
                        a.CALARM_MAX_VALUE,
                        a.CINPUT_VALUE,
                        a.CRESULT,
                        b.CINPUT_TYPE,
                        b.CSTANDARD_VALUE_TYPE,
                        b.CIS_SHOW_STANDARD,
                        b.CDEFAULT_VALUE_TYPE,
                        b.CDEFAULT_VALUE,
                        b.CLIST_SOURCE_TYPE,
                        b.CLIST_SOURCE,
                        b.CIS_MUST,
                        b.CIS_CHECK_RESULT,
                        b.CCHECK_WAY,
                        c.CREGEX_NAME,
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
        /// 获取生产记录图片
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("wc/record/images/{id}")]
        public async Task<FunctionResult> GetWsRecordImagesAsync(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await db.Queryable<TBL_SFC_WS_IMAGE>()
                .With(SqlWith.NoLock)
                .Where(a => a.CWS_LOG_ID == id)
                .Select(a => new
                {
                    a.CID,
                    a.CIMAGE_NAME,
                    a.CIMAGE_CONTENT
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
        /// 获取生产记录水平线设备的数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("wc/recordJYDZ_SPX")]
        public async Task<FunctionResult> GetWsRecordInfoAsyncJYDZ_SPX(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string OrderInfo = GetOrderInfoNo(condition);

                if (!string.IsNullOrEmpty(OrderInfo))
                {
                    condition = OrderInfo;
                }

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

                var datas = await db.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, TBL_SYS_USER, TBL_BD_WC,
                TBL_NP_TEMPLATE, TBL_SYS_USER>((a, b, c, d, f, h, i, m) => new object[] {
                    JoinType.Left,  a.CPROCESS_ID==b.CID,
                    JoinType.Left,  a.CWC_ID==c.CID,
                    JoinType.Left,  a.CITEM_ID==d.CID,
                    JoinType.Left,  a.CSTART_USER_NAME==f.CUSER_NAME,
                    JoinType.Left,(c.CPARENT_WC_ID == h.CID || c.CPARENT==h.CID),
                    JoinType.Left,a.CTEMPLATE_ID == i.CID,
                    JoinType.Left, a.CCHECK_USER_NAME==m.CUSER_NAME})
                .Where((a, b, c, d, f, h, i, m) => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO)
                .OrderBy((a, b, c, d, f, h, i, m) => a.CSTART_TIME, OrderByType.Asc)
                .Select((a, b, c, d, f, h, i, m) => new
                {
                    a.CID,
                    a.CSCAN_BARCODE,
                    a.CWORK_NUMBER,
                    a.CSTART_TIME,
                    a.CSTATUS,
                    a.CCHECK_TIME,
                    a.CCHECK_REMARK,
                    a.CREMARK,
                    CPROCESS_NO = b.CPROCESS_NO,
                    CPROCESS_NAME = b.CPROCESS_NAME,
                    CWC_NO = c.CWC_NO,
                    CWC_NAME = c.CWC_NAME,
                    CITEM_NO = d.CITEM_NO,
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CSTART_DISPLAY_NAME = f.CDISPLAY_NAME,
                    CTEMPLATE_NAME = i.CTEMPLATE_NAME,
                    CMO_LOT = a.CMO_LOT,
                    CCHECK_DISPLAY_NAME = m.CDISPLAY_NAME,
                    CIS_IMAGES = a.CIS_IMAGES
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


        public class TBL_EAP_DEVICE_SPX_VIEW
        {
            public string CDEVICE_NO { get; set; }
            public string CDEVICE_NAME { get; set; }
        }


    }
}
