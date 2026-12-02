using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Controllers
{
    /// <summary>
    /// 信息中心 物理实验室
    /// </summary>
    public partial class InfoCenterController
    {
        /// <summary>
        /// 获取物理实验室记录
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet("pl/inspect/record")]
        public async Task<FunctionResult> GetPLInspectRecordAsync(string condition)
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

                var datas = await db.Queryable<TBL_QM_PL_LOG, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, VM_ALL_USER, VM_ALL_USER>
                    ((a, b, c, f, h, j) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CWC_ID == c.CID,
                        JoinType.Left,a.CITEM_ID == f.CID,
                        JoinType.Left,a.CSUBMIT_USER==h.CUSER_NAME,
                        JoinType.Left,a.CINSPECT_USER==j.CUSER_NAME
                    })
                .Where(a => a.CSCAN_BARCODE == moInfo.CORDER_NO)
                .OrderBy((a, b, c, f, h, j) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, f, h, j) => new
                {
                    a.CID,
                    a.CDATETIME_CREATED,
                    a.CINSPECT_TYPE,
                    a.CINSPECT_CODE,
                    a.CSCAN_BARCODE,
                    a.CSUBMIT_QTY,
                    a.CSUBMIT_TIME,
                    a.CSUBMIT_USER,
                    CSUBMIT_USER_NAME = h.CDISPLAY_NAME,
                    a.CSUBMIT_REMARK,
                    a.CUSTOMER_CODE,
                    a.CRESULT,
                    a.CINSPECT_QTY,
                    a.CINSPECT_USER,
                    CINSPECT_USER_NAME = j.CDISPLAY_NAME,
                    a.CINSPECT_TIME,
                    a.CINSPECT_REMARK,
                    a.CSHIFT,
                    a.CUNIT,
                    a.CSTATUS,
                    b.CPROCESS_NAME,
                    c.CWC_NAME,
                    CITEM_NAME = a.CTEST_ITEM_NAME,
                    a.CMO_LOT,
                    f.CITEM_NO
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
        /// 获取物理实验室详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("pl/inspect/details/{id}")]
        public async Task<FunctionResult> GetPLInspectDetailsAsync(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await db.Queryable<TBL_QM_PL_LOG_ITEM>().Where(a => a.CPL_LOG_ID == id).OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToListAsync();
                foreach (var item in datas)
                {
                    var imglist = await db.Queryable<TBL_QM_PL_IMAGE>().Where(x => x.CPL_LOG_ITEM_ID == item.CID).ToListAsync();
                    if (imglist != null && imglist.Any())
                    {
                        item.CIMAGE = $"{imglist.Count.ToString()}张图片";
                    }
                    else
                    {
                        item.CIMAGE = "0张图片";
                    }
                    item.FileLists = imglist;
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

    }
}
