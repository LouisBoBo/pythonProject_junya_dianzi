using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Spire.Doc;
using SqlSugar;
using System.Data;
using System.Diagnostics;

namespace CI.Server.Plugins.SFC.Controllers
{
    /// <summary>
    /// 信息中心 物理实验室
    /// </summary>
    public partial class InfoCenterController
    {
        /// <summary>
        /// 关键参数
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("eap/record")]
        public async Task<FunctionResult> GetEapRecordAsync(string condition)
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
                DataTable dt = await sp.QueryData(6, condition, db);
                if (dt != null)
                {
                    //返回存储过程数据
                    rst.Success = true;
                    rst.Datas = dt;
                    return rst;
                }

                var datas = await db.Queryable<TBL_SFC_WS_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC_EAP_DEVICE>
                    ((a, b, c, h, w) => new object[] {
                    JoinType.Left,  a.CPROCESS_ID==b.CID,
                    JoinType.Left,  a.CWC_ID==c.CID,
                    JoinType.Left,(c.CPARENT_WC_ID == h.CID || c.CPARENT==h.CID),
                    JoinType.Inner,  a.CWC_ID==w.CWC_ID})
                .Where((a, b, c, h, w) => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO)
                .OrderBy((a, b, c, h, w) => a.CSTART_TIME, OrderByType.Asc)
                .Select((a, b, c, h, w) => new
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
                    CPARENT_WC_NAME = h.CWC_NAME,
                    CMO_LOT = a.CMO_LOT,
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
        /// 获取EAP采集数据
        /// </summary>
        /// <param name="wcId"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        [HttpGet("eap/datas")]
        public async Task<FunctionResult> GetEAPDatasAsync(long wcId, DateTime dateTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime startTime = dateTime.AddMinutes(-30);
                //var datas = await db.Queryable<VW_EAP_TAG_VALUE, TBL_BD_WC_EAP_DEVICE>
                //    ((a, b) => new object[] {
                //        JoinType.Inner, a.CDEVICE_ID == b.CDEVICE_ID
                //    })
                //.Where((a, b) => b.CWC_ID == wcId && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= dateTime)
                //.OrderBy((a, b) => a.CDATETIME_CREATED, OrderByType.Asc)
                //.Select((a, b) => new
                //{
                //    a.CDEVICE_NAME,
                //    a.CTAG_NAME,
                //    a.CGROUP_NAME,
                //    a.CVALUE_STRING,
                //    a.CDATETIME_CREATED
                //}).ToListAsync();

                var p1 = new SugarParameter("@CDEVICE_ID", wcId);
                var p2 = new SugarParameter("@STARTTIME", startTime);
                var p3 = new SugarParameter("@ENDTIME", dateTime);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync($"SP_EAP_DATA_QUERY", p1, p2, p3);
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

    }
}
