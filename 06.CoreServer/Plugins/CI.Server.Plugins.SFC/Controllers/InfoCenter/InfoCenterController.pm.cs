using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.SFC.Controllers
{
    /// <summary>
    /// 信息中心 设备点检
    /// </summary>
    public partial class InfoCenterController
    {

        /// <summary>
        /// 获取设备点检记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("pm/inspect/record")]
        public async Task<FunctionResult> GetPMInspectRecordAsync(string condition)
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
                condition = condition.Trim();
                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }

                DataTable dt = await sp.QueryData(5, condition, db);
                if (dt != null)
                {
                    //返回存储过程数据
                    rst.Success = true;
                    rst.Datas = dt;
                    return rst;
                }

                List<TBL_SFC_WS_LOG> wsLog = await db.Queryable<TBL_SFC_WS_LOG>()
                        .Where(a => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO).With(SqlWith.NoLock)
                        .OrderBy(a => a.CSTART_TIME, OrderByType.Asc)
                        .Select(a => new TBL_SFC_WS_LOG
                        {
                            CWC_ID = a.CWC_ID,
                            CSTART_TIME = a.CSTART_TIME
                        }).ToListAsync();


                List<PM_OBJ> datas = new List<PM_OBJ>();

                foreach (var item in wsLog)
                {
                    //获取设备点检数据
                    List<PM_OBJ> list = await db.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC>((a, b, c) => new object[] {
                        JoinType.Inner, a.CWC_ID == b.CID,
                        JoinType.Left, b.CPARENT == c.CID }).With(SqlWith.NoLock)
                         .Where((a, b) => a.CWC_ID == item.CWC_ID && a.CTASK_STATUS == 1 && a.CTASK_STAND_TIME_S <= item.CSTART_TIME && a.CTASK_STAND_TIME_E >= item.CSTART_TIME)
                         .Select((a, b, c) => new PM_OBJ
                         {
                             CID = a.CID,
                             CWC_NO = b.CWC_NO,
                             CWC_NAME = b.CWC_NAME,
                             CWC_PROCESS_NAME = c.CWC_NAME,
                             CTEMP_NAME = a.CTEMP_NAME,
                             CTASK_TAG = a.CTASK_TAG,
                             CEMPOLYEE_NAME = a.CEMPOLYEE_NAME,
                             CINSPECTION_TIME = a.CINSPECTION_TIME,
                             CTASK_STAND_TIME_S = a.CTASK_STAND_TIME_S,
                             CTASK_STAND_TIME_E = a.CTASK_STAND_TIME_E
                         }).ToListAsync();

                    datas.AddRange(list);
                }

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
        /// 获取设备点检记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("pm/inspect/recordJYDZ")]
        public async Task<FunctionResult> GetPMInspectRecordAsyncJYDZ(string condition)
        {
            string OrderInfo = GetOrderInfoNo(condition);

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

                var moInfo = await db.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).FirstAsync();
                if (moInfo == null)
                {
                    rst.Success = false;
                    rst.Content = $"流程卡号{condition}在系统不存在";
                    return rst;
                }

                List<TBL_SFC_WS_LOG> wsLog = await db.Queryable<TBL_SFC_WS_LOG>()
                        .Where(a => a.CSTATE == "A" && a.CSCAN_BARCODE == moInfo.CORDER_NO).With(SqlWith.NoLock)
                        .OrderBy(a => a.CSTART_TIME, OrderByType.Asc)
                        .Select(a => new TBL_SFC_WS_LOG
                        {
                            CWC_ID = a.CWC_ID,
                            CSTART_TIME = a.CSTART_TIME
                        }).ToListAsync();


                List<PM_OBJ> datas = new List<PM_OBJ>();

                foreach (var item in wsLog)
                {
                    //获取设备点检数据
                    List<PM_OBJ> list = await db.Queryable<TBL_EAM_PM_INSPECTION_H, TBL_BD_WC, TBL_BD_WC>((a, b, c) => new object[] {
                        JoinType.Inner, a.CWC_ID == b.CID,
                        JoinType.Left, b.CPARENT == c.CID }).With(SqlWith.NoLock)
                         .Where((a, b) => a.CWC_ID == item.CWC_ID && a.CTASK_STATUS == 1 && a.CINSPECTION_TIME <= Convert.ToDateTime(item.CSTART_TIME).AddHours(8) && a.CINSPECTION_TIME >= Convert.ToDateTime(item.CSTART_TIME).AddHours(-8))
                         .Select((a, b, c) => new PM_OBJ
                         {
                             CID = a.CID,
                             CWC_NO = b.CWC_NO,
                             CWC_NAME = b.CWC_NAME,
                             CWC_PROCESS_NAME = c.CWC_NAME,
                             CTEMP_NAME = a.CTEMP_NAME,
                             CTASK_TAG = a.CTASK_TAG,
                             CEMPOLYEE_NAME = a.CEMPOLYEE_NAME,
                             CINSPECTION_TIME = a.CINSPECTION_TIME,
                             CTASK_STAND_TIME_S = a.CTASK_STAND_TIME_S,
                             CTASK_STAND_TIME_E = a.CTASK_STAND_TIME_E
                         }).ToListAsync();

                    datas.AddRange(list);
                }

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
        /// 获取设备点检详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("pm/inspect/details/{id}")]
        public async Task<FunctionResult> GetPMInspectDetailsAsync(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var Drstdatas = await db.Queryable<TBL_EAM_PM_INSPECTION_D>().Where((a) => a.CHID == id).ToListAsync();
                foreach (var item in Drstdatas)
                {
                    var imglist = await DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_FILE_MAP>().Where(x => x.CHID == id && x.CDID == item.CID).ToListAsync();
                    item.FileLists = imglist;
                }

                rst.TotalRows = Drstdatas.Count;
                rst.Datas = Drstdatas.OrderBy(x => x.CSEQ).ToList();
                rst.Success = true;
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
