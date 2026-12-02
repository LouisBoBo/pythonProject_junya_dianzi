using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Spire.Doc.Documents;

//using Spire.Doc.Fields;
using SqlSugar;
using System.Data;
using System.Security.Cryptography;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "AVI")]
    public class AviController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public AviController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        /// <summary>
        /// AVI设备下拉框
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAviWc(string condition)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                var datas = await DBProvider.EAPDB.Queryable<TBL_BD_WC>().Where(a => a.CWC_NO.Contains("LNDZ-AVI") && (a.CWC_NO + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition)).Select(a =>
                new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToListAsync();
                functionResult.Success = true;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// AVI不良记录查询接口
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllAviDetectionRecordData(string LotNo, string ItemNo, string OrderNO, string SetNo, string VrsSetNo, string VrsConfirm, string MachineType, string dataType, string ngContent, DateTime staDate, DateTime endDate, int PageIndex, int PageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@lotNo", LotNo);
                var p2 = new SugarParameter("@itemNo", ItemNo);
                var p3 = new SugarParameter("@orderNo", OrderNO);
                var p4 = new SugarParameter("@setNo", SetNo);
                var p5 = new SugarParameter("@vrsSetNo", VrsSetNo);
                var p6 = new SugarParameter("@vrsConfirm", VrsConfirm);
                var p7 = new SugarParameter("@machineType", MachineType);
                var p8 = new SugarParameter("@result", dataType);
                var p81 = new SugarParameter("@ngContent", ngContent);
                var p9 = new SugarParameter("@sDate", staDate);
                var p10 = new SugarParameter("@eDate", endDate);
                var p11 = new SugarParameter("@pageIndex", PageIndex);
                var p12 = new SugarParameter("@pageSize", PageSize);
                var p13 = new SugarParameter("@totalRows", 0, true);
                var datas = DBProvider.EAPDB.Ado.UseStoredProcedure().GetDataTable("[SP_RPT_AVI_DEFECT]", p1, p2, p3, p4, p5, p6, p7, p8, p81, p9, p10, p11, p12, p13);
                if (p13.Value != DBNull.Value)
                {
                    rst.TotalRows = Convert.ToInt32(p13.Value);
                }
                rst.Datas = datas;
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
        /// AVI检验结果查询接口
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllAviDetectionResultData(string LotNo, string ItemNo, string OrderNO, string SetNo, string VrsSetNo, string VrsConfirm, string MachineType, string dataType, DateTime staDate, DateTime endDate, int PageIndex, int PageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@lotNo", LotNo);
                var p2 = new SugarParameter("@itemNo", ItemNo);
                var p3 = new SugarParameter("@orderNo", OrderNO);
                var p4 = new SugarParameter("@setNo", SetNo);
                var p5 = new SugarParameter("@vrsSetNo", VrsSetNo);
                var p6 = new SugarParameter("@vrsConfirm", VrsConfirm);
                var p7 = new SugarParameter("@machineType", MachineType);
                var p8 = new SugarParameter("@result", dataType);
                var p9 = new SugarParameter("@sDate", staDate);
                var p10 = new SugarParameter("@eDate", endDate);
                var p11 = new SugarParameter("@pageIndex", PageIndex);
                var p12 = new SugarParameter("@pageSize", PageSize);
                var p13 = new SugarParameter("@totalRows", 0, true);
                var datas = DBProvider.EAPDB.Ado.UseStoredProcedure().GetDataTable("[SP_RPT_AVI_DATA]", p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13);
                if (p13.Value != DBNull.Value)
                {
                    rst.TotalRows = Convert.ToInt32(p13.Value);
                }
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
        /// AVI详情
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllAviDefectsData(long cid, DateTime testTime)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                var datas = GetDefectData(cid, testTime);
                functionResult.Success = true;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }
        /// <summary>
        /// AVI缺陷详情
        /// </summary>
        /// <param name="aviId"></param>
        /// <param name="testDate"></param>
        /// <returns></returns>
        private DataTable GetDefectData(long aviId, DateTime testDate)
        {
            string tabName = "[192.168.64.81].[cimom_eap].dbo.TBL_EAP_AVI_DEFECTS_DATA";
            DateTime testDay = new DateTime(testDate.Year, testDate.Month, testDate.Day);
            DateTime startDay = DateTime.Parse("2024-07-01");

            if (testDay <= DateTime.Today.AddDays(-5))
            {
                //if (testDay < startDay)
                //{
                //    tabName = "[192.168.64.81].[cimom_eap].dbo.TBL_EAP_AVI_DEFECTS_DATA_2023";
                //}
                //else
                //{
                    // 5天前，查月份表
                    tabName = $"{tabName}_{testDay.ToString("yyyyMM")}";
                //}
            }
            string sql = $@"select CID,CSTATE, COORDINATE,CPOSITION,CNG_NO,CDEFECT_TYPE,CDEFECT_NO,
                        CPIC_IS_UPLOAD,CNG_CONTENT,CIS_FLAG
                        ,REPLACE(CIMG_PATH, 'LNDZ-FQC-AVI', 'LNDZ-AVI') as CIMG_PATH,CLAYER
                        ,REPLACE(CMACHINE_CODE, 'LNDZ-FQC-AVI', 'LNDZ-AVI') as CMACHINE_CODE
                        from {tabName} where CAVI_DATA_ID='{aviId}' order by CLAYER,CDEFECT_NO
                        ";
            //var datas = Context.GetDB().Queryable<TBL_EAP_AVI_DEFECTS_DATA>().Where(a => a.CAVI_DATA_ID == condition)
            //    .Select(a => new TBL_EAP_AVI_DEFECTS_DATA
            //    {
            //        COORDINATE = a.COORDINATE,
            //        CPOSITION = a.CPOSITION,
            //        CNG_NO = a.CNG_NO,
            //        CDEFECT_TYPE = a.CDEFECT_TYPE,
            //        CDEFECT_NO = a.CDEFECT_NO,
            //        CPIC_IS_UPLOAD = a.CPIC_IS_UPLOAD,
            //        CNG_CONTENT = a.CNG_CONTENT,
            //        CIS_FLAG = a.CIS_FLAG,
            //        //CIS_FLAGSTR = SqlFunc.IIF(a.CIS_FLAG == 0, "假点", "真点"),
            //        CIMG_PATH = a.CIMG_PATH, //by:czh
            //        CLAYER = a.CLAYER
            //    }).OrderBy(" CLAYER,CDEFECT_NO").ToList();
            DataTable dt = DBProvider.EAPDB.Ado.GetDataTable(sql);
            return dt;
        }
    }
}
