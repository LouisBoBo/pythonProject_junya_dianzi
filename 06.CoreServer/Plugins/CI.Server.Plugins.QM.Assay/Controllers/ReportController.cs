using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.QM.Assay.Enums;
using CI.Server.Plugins.QM.Assay.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SqlSugar;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.QM.Assay.Models;

namespace CI.Server.Plugins.QM.Assay.Controllers
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class ReportController : BaseRepository<TBL_QM_ASSAY_LOG>
    {
        public ReportController(IUnitOfWork unitOfWork,
  IHttpContextAccessor httpContext,
  IConfiguration configuration,
  ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// web/app  化验任务查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(long wcId, long mtId, int taskStatus, string template, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_SYS_USER
                    , TBL_SYS_USER, TBL_SYS_USER, TBL_NP_TEMPLATE>((a, b, c, d, e, f, g) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CSAMPLE_USER == d.CUSER_NAME, JoinType.Left, a.CASSAY_USER == e.CUSER_NAME
                    , JoinType.Left, a.CCHECK_USER == f.CUSER_NAME,JoinType.Left,a.CTEMPLATE_ID == g.CID }).With(SqlWith.NoLock)
                    .Where((a, b, c, d, e, f) => a.CTASK_STAND_TIME_E > startDt && a.CTASK_STAND_TIME_S < endDt)
                    .WhereIF(wcId != 0, (a, b, c, d, e, f) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d, e, f) => a.CMEDICINE_TANK_ID == mtId)
                    .WhereIF(taskStatus != -1, (a, b, c, d, e, f) => a.CTASK_STATUS == taskStatus)
                   .WhereIF(template != "" && template != "0", (a, b, c, d, e, f, g) => (g.CTEMPLATE_CODE + g.CTEMPLATE_NAME).Contains(template))
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        a.CID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_TAG,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        CSAMPLE_USER_NAME = d.CDISPLAY_NAME,
                        a.CSAMPLE_TIME,
                        a.CASSAY_STATUS,
                        CASSAY_USER_NAME = SqlFunc.IIF(e.CDISPLAY_NAME == null, a.CASSAY_USER, e.CDISPLAY_NAME),
                        a.CASSAY_TIME,
                        a.CDATETIME_CREATED,
                        f.CDISPLAY_NAME,
                        a.CCHECK_TIME,
                        a.CCHECK_STATUS,
                        a.CCHECK_REMARK,
                        CRESULT = a.CASSAY_RESULT,
                        g.CTEMPLATE_NAME,
                        CREMARK = SqlFunc.IsNull(a.CREMARK, "")
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// APP药水化验历史记录查询
        /// </summary>
        /// <param name="wcId"></param>
        /// <param name="mtId"></param>
        /// <param name="taskStatus"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAppLogData(long wcId, long mtId, int taskStatus, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_SYS_USER
                    , TBL_SYS_USER, TBL_SYS_USER, TBL_NP_TEMPLATE>((a, b, c, d, e, f, g) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CSAMPLE_USER == d.CUSER_NAME, JoinType.Left, a.CASSAY_USER == e.CUSER_NAME
                    , JoinType.Left, a.CCHECK_USER == f.CUSER_NAME,JoinType.Left,a.CTEMPLATE_ID == g.CID })
                    .Where((a, b, c, d, e, f) => a.CTASK_STAND_TIME_E >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d, e, f) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d, e, f) => a.CMEDICINE_TANK_ID == mtId)
                    .WhereIF(taskStatus != -1, (a, b, c, d, e, f) => a.CTASK_STATUS == taskStatus)
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        a.CID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_TAG,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        CSAMPLE_USER_NAME = d.CDISPLAY_NAME,
                        a.CSAMPLE_TIME,
                        a.CASSAY_STATUS,
                        CASSAY_USER_NAME = e.CDISPLAY_NAME,
                        a.CASSAY_TIME,
                        a.CDATETIME_CREATED,
                        f.CDISPLAY_NAME,
                        a.CCHECK_TIME,
                        a.CCHECK_STATUS,
                        a.CCHECK_REMARK,
                        CRESULT = a.CASSAY_RESULT,
                        g.CTEMPLATE_NAME,
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// 化验项目详情
        /// </summary>
        /// <param name="assayId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAssayLogItem(long assayId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM, TBL_QM_FREQUENCY>((a, b) => new object[] {
                    JoinType.Left, a.CITEM_FREQ_ID==b.CID})
                    .Where((a, b) => a.CASSAY_LOG_ID == assayId)
                    .Select((a, b) => new TBL_QM_ASSAY_LOG_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_FREQ_NAME = b.CREMARK
                    })
                .OrderBy(a => a.CSEQ, OrderByType.Asc).ToListAsync();

                var resultDatas = datas.Select(r => new
                {
                    r.CID,
                    r.CITEM_FREQ_NAME,
                    r.CALARM_MAX_VALUE,
                    r.CALARM_MIN_VALUE,
                    r.CASSAY_LOG_ID,
                    r.CCHECK_CONTENT,
                    r.CCHECK_WAY,
                    r.CCORRECTIVE_ACTION,
                    r.CDATETIME_CREATED,
                    r.CDATETIME_MODIFIED,
                    r.CEND_VALUE,
                    r.CENTERPRISE_CODE,
                    r.CFORMULA,
                    r.CINPUT_TYPE,
                    r.CINPUT_VALUE,
                    r.CINSTANCE_ID,
                    r.CIS_CHECK_RESULT,
                    r.CIS_MUST,
                    r.CITEM_FREQ_ID,
                    r.CLIST_SOURCE,
                    r.CLIST_SOURCE_TYPE,
                    r.CORG_CODE,
                    r.CPROCESS_INFO,
                    r.CREGEX_NAME,
                    r.CREMARK,
                    r.CREPLENISHMENT,
                    r.CRESULT,
                    r.CRETEST_RESULT,
                    r.CRETEST_TIME,
                    r.CRETEST_USER,
                    r.CRETEST_VALUE,
                    r.CROWREMARK,
                    r.CSEQ,
                    r.CSTANDARD_MAX_ALLOW,
                    r.CSTANDARD_MAX_VALUE,
                    r.CSTANDARD_MIN_ALLOW,
                    r.CSTANDARD_MIN_VALUE,
                    r.CSTANDARD_VALUE,
                    r.CSTANDARD_VALUE_TYPE,
                    r.CSTART_VALUE,
                    r.CSTATE,
                    r.CSTATE_BOOL,
                    r.CTEMPLATE_ITEM_CODE,
                    r.CTEMPLATE_ITEM_DESC,
                    r.CTEMPLATE_ITEM_NAME,
                    r.CTEMPLATE_ITEM_TAG,
                    r.CTIME,
                    r.CTITRATION_VALUE,
                    r.CUNIT,
                    r.CUSER_CREATED,
                    r.CUSER_MODIFIED,
                    r.IS_READONLY,
                    r.IS_UPDATE,
                    CRESULTSTATUS = r.CINPUT_TYPE == 1 ? ConvertStatus((string.IsNullOrWhiteSpace(r.CRETEST_VALUE) ? null : Convert.ToDecimal(r.CRETEST_VALUE)), (string.IsNullOrWhiteSpace(r.CINPUT_VALUE) ? null : Convert.ToDecimal(r.CINPUT_VALUE)), r.CRESULT, r.CALARM_MIN_VALUE, r.CALARM_MAX_VALUE, r.CSTANDARD_MIN_VALUE, r.CSTANDARD_MAX_VALUE) : ResultStatus.黑色
                }).ToList();

                rst.Datas = resultDatas;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        #region 化验项目查询

        /// <summary>
        /// 化验项目查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemData(long wcId, long mtId, int result, string shift, string itemName, string cisOpenLine, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<VW_QM_ASSAY_ITEM>()
                        .Where(a => a.CASSAY_TIME >= startDt && a.CASSAY_TIME <= endDt)
                        .WhereIF(wcId != 0, a => a.CWC_ID == wcId)
                        .WhereIF(mtId != 0, a => a.CMEDICINE_TANK_ID == mtId)

                        .WhereIF(result != -1, a => SqlFunc.IsNull(a.CRETEST_RESULT, a.CRESULT)  == result)

                        .WhereIF(shift != "", a => a.CSHIFT == shift)
                        .WhereIF(itemName != "", a => a.CTEMPLATE_ITEM_NAME.Contains(itemName))
                        .WhereIF(cisOpenLine == "1", a => a.CIS_OPEN_LINE == "N")
                        .WhereIF(cisOpenLine == "2", a => a.CIS_OPEN_LINE == "Y")
                        .Select((a) => new
                        {
                            a.CID,
                            a.CWC_NO,
                            a.CWC_NAME,
                            a.CMEDICINE_TANK_NO,
                            a.CMEDICINE_TANK_NAME,
                            a.CTASK_STATUS,
                            a.CTASK_STAND_TIME_S,
                            a.CTASK_STAND_TIME_E,
                            a.CASSAY_USER_NAME,
                            a.CASSAY_STATUS,
                            a.CASSAY_TIME,
                            a.CSHIFT,
                            a.CTEMPLATE_ITEM_NAME,
                            a.CINPUT_VALUE,
                            a.CRETEST_VALUE,
                            a.CSTANDARD_VALUE,
                            a.CSTANDARD_MIN_VALUE,
                            a.CSTANDARD_MAX_VALUE,
                            a.CALARM_MIN_VALUE,
                            a.CALARM_MAX_VALUE,
                            a.CRESULT,
                            a.CREPLENISHMENT,
                            a.CSTART_VALUE,
                            a.CEND_VALUE,
                            a.CTITRATION_VALUE,
                            a.CREMARK,
                            a.CPROCESS_INFO,
                            a.CCORRECTIVE_ACTION,
                            a.CCHECK_STATUS,
                            a.CCHECK_USER,
                            a.CCHECK_TIME,
                            a.CUNIT,
                            a.CFORMULA,
                            a.CINPUT_FORMULA,
                            a.CINPUT_TYPE,
                            a.CRETEST_USER,
                            a.CRETEST_TIME,
                            a.CRETEST_RESULT,
                            a.CSEQ
                            //a.CUNIT_2                            
                        })
                        .OrderBy(a => a.CASSAY_TIME, OrderByType.Desc)
                        .OrderBy(a => a.CMEDICINE_TANK_NO, OrderByType.Asc)
                        .OrderBy(a => a.CSEQ)
                        .ToPageListAsync(pageIndex, pageSize, totalCount);

                var resultDatas = datas.Select(r => new
                {
                    r.CID,
                    r.CWC_NO,
                    r.CWC_NAME,
                    r.CMEDICINE_TANK_NO,
                    r.CMEDICINE_TANK_NAME,
                    r.CTASK_STATUS,
                    r.CTASK_STAND_TIME_S,
                    r.CTASK_STAND_TIME_E,
                    r.CASSAY_USER_NAME,
                    r.CASSAY_STATUS,
                    r.CASSAY_TIME,
                    r.CSHIFT,
                    r.CTEMPLATE_ITEM_NAME,
                    r.CINPUT_VALUE,
                    r.CRETEST_VALUE,
                    r.CSTANDARD_VALUE,
                    r.CSTANDARD_MIN_VALUE,
                    r.CSTANDARD_MAX_VALUE,
                    r.CALARM_MIN_VALUE,
                    r.CALARM_MAX_VALUE,
                    r.CRESULT,
                    r.CREPLENISHMENT,
                    r.CSTART_VALUE,
                    r.CEND_VALUE,
                    r.CTITRATION_VALUE,
                    r.CREMARK,
                    r.CPROCESS_INFO,
                    r.CCORRECTIVE_ACTION,
                    r.CCHECK_STATUS,
                    r.CCHECK_USER,
                    r.CCHECK_TIME,
                    r.CUNIT,
                    r.CFORMULA,
                    r.CINPUT_FORMULA,
                    r.CINPUT_TYPE,
                    r.CRETEST_USER,
                    r.CRETEST_TIME,
                    r.CRETEST_RESULT,
                    r.CSEQ,
                    CRESULTSTATUS = r.CINPUT_TYPE == 1 ? ConvertStatus((string.IsNullOrWhiteSpace(r.CRETEST_VALUE) ? null : Convert.ToDecimal(r.CRETEST_VALUE)), (string.IsNullOrWhiteSpace(r.CINPUT_VALUE) ? null : Convert.ToDecimal(r.CINPUT_VALUE)), r.CRESULT, r.CALARM_MIN_VALUE, r.CALARM_MAX_VALUE, r.CSTANDARD_MIN_VALUE, r.CSTANDARD_MAX_VALUE) : ResultStatus.黑色
                }).ToList();

                rst.TotalRows = totalCount;
                rst.Datas = resultDatas;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 状态转换
        /// </summary>
        /// <param name="retestValue">复测值</param>
        /// <param name="inputValue">化验值</param>
        /// <param name="result">结果</param>
        /// <param name="alarmMinValue">警示最小值</param>
        /// <param name="alarmMaxValue">警示最大值</param>
        /// <param name="standardMinValue">工艺最小值</param>
        /// <param name="standardMaxValue">工艺最大值</param>
        /// <returns></returns>
        private ResultStatus ConvertStatus(decimal? retestValue, decimal? inputValue, int? result, decimal? alarmMinValue, decimal? alarmMaxValue, decimal? standardMinValue, decimal? standardMaxValue)
        {
            ResultStatus value = ResultStatus.黑色;
            if (alarmMinValue != null && alarmMaxValue != null && standardMinValue != null && standardMaxValue != null)
            {
                //复测值不为空
                if (retestValue.HasValue)
                {
                    //不在警示范围内
                    if (retestValue < alarmMinValue || retestValue > alarmMaxValue)
                    {
                        value = ResultStatus.橙色;
                        // value = ResultStatus.红色;
                    }

                    //不在标准范围
                    if (retestValue < standardMinValue || retestValue > standardMaxValue)
                    {
                        value = ResultStatus.红色;
                        // value = ResultStatus.橙色;
                    }
                    return value;
                }

                //化验值不为空
                if (inputValue.HasValue)
                {
                    //不在警示范围内
                    if (inputValue < alarmMinValue || inputValue > alarmMaxValue)
                    {
                        value = ResultStatus.橙色;
                        //value = ResultStatus.红色;
                    }

                    //不在标准范围
                    if (inputValue < standardMinValue || inputValue > standardMaxValue)
                    {
                        value = ResultStatus.红色;
                        //value = ResultStatus.橙色;
                    }
                    return value;
                }

                return value;

            }

            return result == 1 ? ResultStatus.黑色 : ResultStatus.红色;
        }

        /// <summary>
        /// 获取超管控、超工艺检验详情
        /// </summary>
        /// <param name="wc_no"></param>
        /// <param name="type">1、超管控范围，2、超工艺范围</param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDetailItem(string wc_no, int type, string date)
        {
            int count = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@type", type);
                var p2 = new SugarParameter("@WC_NO", wc_no);
                var p3 = new SugarParameter("@Date", date);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_ASSAY_DETAIL", p1, p2, p3);//返回dt
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        #endregion

        /// <summary>
        /// 药水取样查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSampleData(long wcId, long mtId, int status, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG, TBL_QM_MEDICINE_TANK, TBL_BD_WC, TBL_SYS_USER>((a, b, c, d) => new object[] {
                     JoinType.Left, a.CMEDICINE_TANK_ID == b.CID,JoinType.Left, b.CWC_ID == c.CID, JoinType.Left, a.CSAMPLE_USER == d.CUSER_NAME })
                    .Where((a, b, c, d) => a.CSAMPLE_TIME >= startDt && a.CSAMPLE_TIME <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d) => b.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d) => a.CMEDICINE_TANK_ID == mtId)
                    .WhereIF(status != 0, (a, b, c, d) => a.CSTATUS == status)
                    .Select((a, b, c, d) => new
                    {
                        a.CID,
                        c.CWC_NO,
                        c.CWC_NAME,
                        b.CMEDICINE_TANK_NO,
                        b.CMEDICINE_TANK_NAME,
                        a.CSAMPLE_BARCODE,
                        a.CSTATUS,
                        a.CSAMPLE_TIME,
                        CSAMPLE_USER_NAME = d.CDISPLAY_NAME
                    })
                    .OrderBy(a => a.CSAMPLE_TIME, OrderByType.Desc)
                        .ToPageListAsync(pageIndex, pageSize, totalCount);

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
        /// 药水化验列表：只获取待执行的任务
        /// </summary>
        /// <param name="wcId"></param>
        /// <param name="mtId"></param>
        /// <param name="template"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWaitAssayData(long wcId, long mtId, string template, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取未执行数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_SYS_USER, TBL_SYS_USER, TBL_NP_TEMPLATE>((a, b, c, d, r, g) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CASSAY_USER == d.CUSER_NAME,
                    JoinType.Left, a.CSAMPLE_USER == r.CUSER_NAME ,JoinType.Left, a.CTEMPLATE_ID == g.CID})
                    .Where((a, b, c, d, r) => a.CTASK_STATUS == 0 && a.CTASK_STAND_TIME_E >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d, r) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d, r) => a.CMEDICINE_TANK_ID == mtId)
                    .WhereIF(template != "", (a, b, c, d, r, g) => (g.CTEMPLATE_CODE + g.CTEMPLATE_NAME).Contains(template))
                    .OrderBy((a, b, c, d, r, g) => c.CMEDICINE_TANK_NAME, OrderByType.Asc)
                    .Select((a, b, c, d, r, g) => new
                    {
                        a.CID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        CASSAY_USER_NAME = d.CDISPLAY_NAME,
                        a.CASSAY_STATUS,
                        a.CASSAY_TIME,
                        a.CSHIFT,
                        a.CSAMPLE_TIME,
                        CSAMPLE_USER_NAME = r.CDISPLAY_NAME,
                        g.CTEMPLATE_NAME,
                        a.CTASK_TAG
                    })
                    //.OrderBy((a) => a.CASSAY_TIME, OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        //化验未执行
        [HttpGet]
        public async Task<FunctionResult> GetUnAssayData(long wcId, long mtId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取未化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,JoinType.Left,a.CTEMPLATE_ID==d.CID})
                    //.Where((a, b, c, d) => a.CTASK_STATUS == 2 && SqlFunc.IsNull(a.CREMARK, "") == "" && a.CTASK_STAND_TIME_S >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .Where((a, b, c, d) => a.CTASK_STATUS == 2 && (SqlFunc.IsNull(a.CREMARK, "") != "放假" && SqlFunc.IsNull(a.CREMARK, "") != "未生产" && SqlFunc.IsNull(a.CREMARK, "") != "保养") && a.CTASK_STAND_TIME_S >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d) => a.CMEDICINE_TANK_ID == mtId)
                    .Select((a, b, c, d) => new
                    {
                        a.CID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        a.CASSAY_STATUS,
                        a.CASSAY_TIME,
                        a.CSHIFT,
                        a.CSAMPLE_TIME,
                        a.CTASK_TAG,
                        d.CTEMPLATE_NAME
                    })
                    .OrderBy(a => a.CASSAY_TIME, OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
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

        //提交化验未执行备注
        [HttpPost]
        public async Task<FunctionResult> SubmitRemark(List<SUBMIT_REMARK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    foreach (var item in list)
                    {
                        db.Updateable<TBL_QM_ASSAY_LOG>().SetColumns(it => new TBL_QM_ASSAY_LOG()
                        { CREMARK = item.CREMARK, CUSER_MODIFIED = user, CTASK_STATUS=2, CDATETIME_MODIFIED = DateTime.Now })
                            .Where(it => it.CID == item.CID).ExecuteCommand();
                    }
                }
                rst.Success = true;
                rst.Content = $"更新任务备注{list.Count}条！";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        //化验异常维护报表
        [HttpGet]
        public async Task<FunctionResult> GetAnomalyData(long wcId, long mtId, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取未化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_SYS_USER>((a, b, c, d) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CUSER_MODIFIED == d.CUSER_NAME})
                    .Where((a, b, c, d) => a.CTASK_STATUS == 2 && SqlFunc.IsNull(a.CREMARK, "") != "" && a.CTASK_STAND_TIME_S >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d) => a.CMEDICINE_TANK_ID == mtId)
                    .Select((a, b, c, d) => new
                    {
                        a.CID,
                        a.CUSER_MODIFIED,
                        CSAMPLE_TIME = a.CDATETIME_MODIFIED,
                        a.CREMARK,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        CSAMPLE_USER_NAME = d.CDISPLAY_NAME,
                        a.CASSAY_STATUS,
                        a.CASSAY_TIME,
                        a.CSHIFT,
                        a.CTASK_TAG
                    })
                    .OrderBy(a => a.CASSAY_TIME, OrderByType.Desc)
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        public class SUBMIT_REMARK
        {
            public long CID
            {
                get; set;
            }
            public string CREMARK
            {
                get; set;
            }
        }
        /// <summary>
        /// 药水分析统计
        /// </summary>
        /// <param name="wcNo">0表示所有车间</param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="CIS_OPEN_LINE">0:查询所有 1:常规分析(N) 2:开线前分析(Y)</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMedicineReport(string wcNo, DateTime StartTime, DateTime EndTime, string CIS_OPEN_LINE)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var p1 = new SugarParameter("@wcNo", wcNo);
                var p2 = new SugarParameter("@StartTime", StartTime);
                var p3 = new SugarParameter("@EndTime", EndTime);
                var p4 = new SugarParameter("@CIS_OPEN_LINE", CIS_OPEN_LINE);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_QM_ASSAY_MEDICINE_ANALYSIS", p1, p2, p3, p4);//返回dt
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
        /// 保存复测结果
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveRetest(TBL_QM_ASSAY_LOG_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string user = CurrentUserName;
                if (!model.CRETEST_TIME.HasValue)
                {
                    rst.Content = "复测时间不能为空";
                    rst.Success = false;
                    return rst;
                }
                TBL_QM_ASSAY_LOG_ITEM entity = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().FirstAsync(x => x.CID == model.CID);
                if (entity == null)
                {
                    rst.Content = $"数据不存在，请刷新后重试";
                    rst.Success = false;
                    return rst;
                }
                entity.CRETEST_VALUE = model.CRETEST_VALUE;
                entity.CRETEST_USER = user;
                entity.CRETEST_TIME = model.CRETEST_TIME;
                var value1 = Convert.ToDecimal(model.CRETEST_VALUE);


                TBL_SYS_SYSTEM_INIT Sysentity = await DBProvider.MainDB.Queryable<TBL_SYS_SYSTEM_INIT>().FirstAsync(x => x.CDIC_CODE == "Assay_Process_Scope");

                if (Sysentity != null && Sysentity.CDIC_VALUE == "1")//根据工艺值判断结果
                {
                    //经过复测 检验结果以复测结果为准
                    if (value1 > entity.CSTANDARD_MAX_VALUE || value1 < entity.CSTANDARD_MIN_VALUE)
                    {
                        entity.CRETEST_RESULT = 0;//复测结果

                    }
                    else
                    {
                        entity.CRETEST_RESULT = 1;//复测结果
                    }
                }
                else //根据管控值判断结果
                {
                    if (value1 < entity.CALARM_MIN_VALUE || value1 > entity.CALARM_MAX_VALUE)
                    {
                        entity.CRETEST_RESULT = 0;//复测结果

                    }
                    else
                    {
                        entity.CRETEST_RESULT = 1;//复测结果
                    }
                }


                //decimal value = 0;
                //int result = 1;
                //if (decimal.TryParse(model.CRETEST_VALUE, out value))
                //{
                //    decimal valueMin = 0;
                //    if (decimal.TryParse(entity.CSTANDARD_MIN_VALUE.ToString(), out valueMin))
                //    {
                //        if (value < valueMin)
                //        {
                //            result = 0;
                //        }
                //    }
                //    decimal valueMax = 0;
                //    if (decimal.TryParse(entity.CSTANDARD_MAX_VALUE.ToString(), out valueMax))
                //    {
                //        if (value > valueMax)
                //        {
                //            result = 0;
                //        }
                //    }
                //}
                //entity.CRESULT = result;

                DBProvider.MainDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(entity).ExecuteCommand();
                //保存复测记录
                TBL_QM_ASSAY_RETEST retest = new TBL_QM_ASSAY_RETEST();
                retest.CASSAY_LOG_ITEM_ID = entity.CID;
                retest.CRETEST_VALUE = model.CRETEST_VALUE;
                retest.CRETEST_USER = user;
                retest.CRETEST_TIME = model.CRETEST_TIME;
                //经过复测 检验结果以复测结果为准
                if (Sysentity != null && Sysentity.CDIC_VALUE == "1")//根据工艺值判断结果
                {
                    //经过复测 检验结果以复测结果为准
                    if (value1 > entity.CSTANDARD_MAX_VALUE || value1 < entity.CSTANDARD_MIN_VALUE)
                    {
                        retest.CRETEST_RESULT = 0;//复测结果

                    }
                    else
                    {
                        retest.CRETEST_RESULT = 1;//复测结果
                    }
                }
                else //根据管控值判断结果
                {
                    if (value1 < entity.CALARM_MIN_VALUE || value1 > entity.CALARM_MAX_VALUE)
                    {
                        retest.CRETEST_RESULT = 0;//复测结果

                    }
                    else
                    {
                        retest.CRETEST_RESULT = 1;//复测结果
                    }
                }



                await DBProvider.MainDB.Insertable<TBL_QM_ASSAY_RETEST>(retest).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = $"保存成功";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 化验记录修改
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetEditData(long wcId, long mtId, int result, string shift, string itemName, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, VM_ALL_USER, TBL_QM_ASSAY_LOG_ITEM, TBL_SYS_USER>((a, b, c, d, e, f) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CASSAY_USER == d.CUSER_NAME, JoinType.Left, a.CID == e.CASSAY_LOG_ID, JoinType.Left, a.CCHECK_USER == f.CUSER_NAME }).With(SqlWith.NoLock)
                    .Where((a, b, c, d, e) => e.CINPUT_VALUE != null && a.CASSAY_STATUS == 5 && a.CTASK_STAND_TIME_S >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d, e) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d, e) => a.CMEDICINE_TANK_ID == mtId)
                    .WhereIF(result != -1, (a, b, c, d, e) => e.CRESULT == result)
                    .WhereIF(shift != "", (a, b, c, d, e) => a.CSHIFT == shift)
                    .WhereIF(itemName != "", (a, b, c, d, e) => e.CTEMPLATE_ITEM_NAME.Contains(itemName))
                    .Select((a, b, c, d, e, f) => new
                    {
                        e.CID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        c.CMEDICINE_TANK_NO,
                        c.CMEDICINE_TANK_NAME,
                        a.CTASK_STATUS,
                        a.CTASK_STAND_TIME_S,
                        a.CTASK_STAND_TIME_E,
                        CASSAY_USER_NAME = d.CDISPLAY_NAME,
                        a.CASSAY_STATUS,
                        a.CASSAY_TIME,
                        a.CSHIFT,
                        e.CTEMPLATE_ITEM_NAME,
                        e.CINPUT_VALUE,
                        e.CRETEST_VALUE,
                        e.CSTANDARD_VALUE,
                        e.CSTANDARD_MIN_VALUE,
                        e.CSTANDARD_MAX_VALUE,
                        e.CALARM_MIN_VALUE,
                        e.CALARM_MAX_VALUE,
                        e.CRESULT,
                        e.CREPLENISHMENT,
                        e.CSTART_VALUE,
                        e.CEND_VALUE,
                        a.CREMARK,
                        e.CPROCESS_INFO,
                        e.CCORRECTIVE_ACTION,
                        a.CCHECK_STATUS,
                        CCHECK_USER = f.CDISPLAY_NAME,
                        a.CCHECK_TIME
                    })
                    .OrderBy(a => a.CASSAY_TIME, OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// 化验记录修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveEditData(TBL_QM_ASSAY_LOG_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                TBL_QM_ASSAY_LOG_ITEM entity = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().FirstAsync(x => x.CID == model.CID);
                if (entity == null)
                {
                    rst.Content = $"数据不存在，请刷新后重试";
                    rst.Success = false;
                    return rst;
                }
                entity.CSTART_VALUE = model.CSTART_VALUE;
                entity.CTITRATION_VALUE = model.CTITRATION_VALUE;
                entity.CEND_VALUE = model.CEND_VALUE;
                entity.CREPLENISHMENT = model.CREPLENISHMENT;
                entity.CINPUT_VALUE = model.CINPUT_VALUE;
                entity.CUSER_MODIFIED = user;
                entity.CDATETIME_MODIFIED = dt;
                entity.CREMARK = model.CREMARK;

                decimal value = 0;
                int result = 1;
                if (decimal.TryParse(model.CINPUT_VALUE, out value))
                {
                    decimal valueMin = 0;
                    if (decimal.TryParse(entity.CSTANDARD_MIN_VALUE.ToString(), out valueMin))
                    {
                        if (value < valueMin)
                        {
                            result = 0;
                        }
                    }
                    decimal valueMax = 0;
                    if (decimal.TryParse(entity.CSTANDARD_MAX_VALUE.ToString(), out valueMax))
                    {
                        if (value > valueMax)
                        {
                            result = 0;
                        }
                    }
                }
                entity.CRESULT = result;
                await DBProvider.MainDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(entity).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = $"保存成功";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 药水分析走势图
        /// </summary>
        /// <param name="itemCode"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        ///  /// <param name="cisOpenLine">0:查询所有 1:常规分析(N) 2:开线前分析(Y)</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAssayItemReport(string itemCode, DateTime startDt, DateTime endDt, string cisOpenLine)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_QM_ASSAY_LOG_ITEM, TBL_NP_TEMPLATE_ITEM>((a, e, c) => new object[] {
                    JoinType.Left, a.CID == e.CASSAY_LOG_ID, JoinType.Left, e.CTEMPLATE_ITEM_CODE == c.CTEMPLATE_ITEM_CODE }).With(SqlWith.NoLock)
                    .Where((a, e) => e.CTEMPLATE_ITEM_CODE == itemCode && e.CINPUT_VALUE != null && a.CTASK_STATUS == 1 && a.CASSAY_STATUS == 5 && a.CTASK_STAND_TIME_S >= startDt && a.CTASK_STAND_TIME_S <= endDt)
                    .WhereIF(cisOpenLine == "1", (a, e, c) => a.CIS_OPEN_LINE == "N")
                    .WhereIF(cisOpenLine == "2", (a, e, c) => a.CIS_OPEN_LINE == "Y")
                    .Select((a, e, c) => new TBL_QM_ASSAY_LOG_ITEM
                    {
                        CTIME = SqlFunc.ToDate(a.CASSAY_TIME).ToString("yyyy-MM-dd HH:mm"),
                        CINPUT_VALUE = SqlFunc.IIF(e.CRETEST_VALUE != null, e.CRETEST_VALUE, e.CINPUT_VALUE),
                        CALARM_MAX_VALUE = e.CALARM_MAX_VALUE,
                        CALARM_MIN_VALUE = e.CALARM_MIN_VALUE,
                        CSTANDARD_MAX_VALUE = e.CSTANDARD_MAX_VALUE,
                        CSTANDARD_MIN_VALUE = e.CSTANDARD_MIN_VALUE,
                        CALARM_MAX_VALUE_NOW = c.CALARM_MAX_VALUE,
                        CALARM_MIN_VALUE_NOW = c.CALARM_MIN_VALUE,
                        CSTANDARD_MAX_VALUE_NOW = c.CSTANDARD_MAX_VALUE,
                        CSTANDARD_MIN_VALUE_NOW = c.CSTANDARD_MIN_VALUE,
                    }).MergeTable().OrderBy(a => a.CTIME)
                    .ToListAsync();
                if (datas == null || datas.Count == 0)
                {
                    rst.Content = $"未查询到数据，请修改查询条件重试";
                    rst.Success = false;
                    return rst;
                }
                decimal maxData = -1;
                decimal minData = -1;
                decimal centreData = -1;
                decimal maxData1 = -1;
                decimal minData1 = -1;
                decimal.TryParse(datas[0].CSTANDARD_MAX_VALUE_NOW.ToString(), out maxData1);
                decimal.TryParse(datas[0].CSTANDARD_MIN_VALUE_NOW.ToString(), out minData1);
                if (decimal.TryParse(datas[0].CALARM_MAX_VALUE_NOW.ToString(), out maxData) && decimal.TryParse(datas[0].CALARM_MIN_VALUE_NOW.ToString(), out minData))
                {
                    centreData = minData + (maxData - minData) / 2;
                }
                //rst.Datas = datas;
                rst.Datas = new { ChartsDatas = datas, MaxData = maxData, MinData = minData, CentreData = centreData, MaxData1 = maxData1, MinData1 = minData1 };

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 药水分析走势图
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetAssayLineReport(GET_ASSAY_LINE_REPORT data)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_QM_ASSAY_LOG_ITEM, TBL_NP_TEMPLATE_ITEM>((a, e, c) => new object[] {
                    JoinType.Left, a.CID == e.CASSAY_LOG_ID, JoinType.Left, e.CTEMPLATE_ITEM_CODE == c.CTEMPLATE_ITEM_CODE }).With(SqlWith.NoLock)
                    .Where((a, e) => e.CTEMPLATE_ITEM_CODE == data.itemCode && e.CINPUT_VALUE != null && a.CASSAY_STATUS == 5 && a.CTASK_STAND_TIME_S >= data.startDt && a.CTASK_STAND_TIME_S <= data.endDt)
                    .WhereIF(data.cisOpenLine == "1", (a, e, c) => a.CIS_OPEN_LINE == "N")
                    .WhereIF(data.cisOpenLine == "2", (a, e, c) => a.CIS_OPEN_LINE == "Y")
                    .WhereIF(data.wcID.Length > 0, (a, e, c) => data.wcID.Contains(a.CWC_ID))
                    .Select((a, e, c) => new TBL_QM_ASSAY_LOG_ITEM
                    {
                        CTIME = SqlFunc.ToDate(a.CASSAY_TIME).ToString("yyyy-MM-dd HH:mm"),
                        CINPUT_VALUE = SqlFunc.IIF(e.CRETEST_VALUE != null, e.CRETEST_VALUE, e.CINPUT_VALUE),
                        CALARM_MAX_VALUE = e.CALARM_MAX_VALUE,
                        CALARM_MIN_VALUE = e.CALARM_MIN_VALUE,
                        CSTANDARD_MAX_VALUE = e.CSTANDARD_MAX_VALUE,
                        CSTANDARD_MIN_VALUE = e.CSTANDARD_MIN_VALUE,
                        CALARM_MAX_VALUE_NOW = c.CALARM_MAX_VALUE,
                        CALARM_MIN_VALUE_NOW = c.CALARM_MIN_VALUE,
                        CSTANDARD_MAX_VALUE_NOW = c.CSTANDARD_MAX_VALUE,
                        CSTANDARD_MIN_VALUE_NOW = c.CSTANDARD_MIN_VALUE,
                    }).MergeTable().OrderBy(a => a.CTIME)
                    .ToListAsync();
                if (datas == null || datas.Count == 0)
                {
                    rst.Content = $"未查询到数据，请修改查询条件重试";
                    rst.Success = false;
                    return rst;
                }
                decimal maxData = -1;
                decimal minData = -1;
                decimal centreData = -1;
                decimal maxData1 = -1;
                decimal minData1 = -1;
                decimal.TryParse(datas[0].CSTANDARD_MAX_VALUE_NOW.ToString(), out maxData1);
                decimal.TryParse(datas[0].CSTANDARD_MIN_VALUE_NOW.ToString(), out minData1);
                if (decimal.TryParse(datas[0].CALARM_MAX_VALUE_NOW.ToString(), out maxData) && decimal.TryParse(datas[0].CALARM_MIN_VALUE_NOW.ToString(), out minData))
                {
                    centreData = minData + (maxData - minData) / 2;
                }
                //rst.Datas = datas;
                rst.Datas = new { ChartsDatas = datas, MaxData = maxData, MinData = minData, CentreData = centreData, MaxData1 = maxData1, MinData1 = minData1 };
                
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取线体编码
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetLineData(string condition)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
               .WhereIF(condition != "", (a, b) => (SqlFunc.IsNull(b.CDIC_CODE, "") + SqlFunc.IsNull(a.CWC_NO, "")).Contains(condition))
               .Select(a => new
               {
                   a.CID,
                   a.CWC_NO,//线别编码
                   a.CWC_NAME,//线别名称
               }).ToListAsync();

                if (datas == null)
                {
                    await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Success = false;
                    functionResult.Content = "线体编码不存在！";
                    return functionResult;
                }

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = totalCount;
                functionResult.Datas = datas;

            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }



        /// <summary>
        /// 复测记录查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRetestList(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RETEST, TBL_SYS_USER>((a, b) => new object[] { JoinType.Left, a.CRETEST_USER == b.CUSER_NAME })
                    .Where((a, b) => a.CASSAY_LOG_ITEM_ID == id && a.CROWREMARK != "复审")
                    .Select((a, b) => new
                    {
                        a.CRETEST_TIME,
                        b.CDISPLAY_NAME,
                        a.CRETEST_VALUE,
                        a.CRETEST_RESULT
                    }).OrderBy(a => a.CRETEST_TIME)
                    .ToListAsync();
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
        /// 通过药水缸ID获取化验项目
        /// </summary>
        /// <param name="medicineTankId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAssayItem(long medicineTankId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                List<TBL_NP_TEMPLATE_ITEM> list = new List<TBL_NP_TEMPLATE_ITEM>();
                TBL_QM_MEDICINE_TANK model = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(x => x.CID == medicineTankId);
                if (model != null)
                {
                    list = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM>().Where(x => x.CTEMPLATE_ID == model.CTEMPLATE_ID).ToListAsync();
                }
                rst.Datas = list;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 药水分析合格率
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetPassRate(long medicineTankId, DateTime startTime, DateTime endTime, int assayType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var pW = new SugarParameter("@medicineTankId", medicineTankId);
                var p1 = new SugarParameter("@startDate", startTime);
                var p2 = new SugarParameter("@endDate", endTime);
                var p3 = new SugarParameter("@assayType", assayType);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_QM_ASSAY_PASS_RATE", pW, p1, p2, p3);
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
        /// 药水分析不合格项目详细
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetNGRateItem(long medicineTankId, DateTime Date, int assayType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var pW = new SugarParameter("@medicineTankId", medicineTankId);
                var p1 = new SugarParameter("@Date", Date);
                var p3 = new SugarParameter("@assayType", assayType);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_QM_ASSAY_PASS_RATE_NG_ITEM", pW, p1, p3);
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
        /// 药水分析合格率
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetPassRateJYDZ(long medicineTankId, DateTime startTime, DateTime endTime, int assayType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var pW = new SugarParameter("@medicineTankId", medicineTankId);
                var p1 = new SugarParameter("@startDate", startTime);
                var p2 = new SugarParameter("@endDate", endTime);
                var p3 = new SugarParameter("@assayType", assayType);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_QM_ASSAY_PASS_RATEJYDZ", pW, p1, p2, p3);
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
        /// 保存审核复测结果
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveRetest_Again(TBL_QM_ASSAY_LOG_ITEM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                TBL_QM_ASSAY_LOG_ITEM entity = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().FirstAsync(x => x.CID == model.CID);
                if (entity == null)
                {
                    rst.Content = $"数据不存在，请刷新后重试";
                    rst.Success = false;
                    return rst;
                }
                //entity.CINPUT_VALUE = model.CINPUT_VALUE;//检验值
                entity.CRETEST_VALUE = model.CRETEST_VALUE;//复测值
                entity.CRETEST_USER = user;
                entity.CRETEST_TIME = dt;
                var value1 = Convert.ToDecimal(model.CRETEST_VALUE);
                if (value1 < entity.CALARM_MIN_VALUE || value1 > entity.CALARM_MAX_VALUE || value1 > entity.CSTANDARD_MAX_VALUE || value1 < entity.CSTANDARD_MIN_VALUE)
                {
                    entity.CRESULT = 0;
                }
                else
                {
                    entity.CRESULT = 1;
                }

                DBProvider.MainDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(entity).ExecuteCommand();
                //保存复测记录
                TBL_QM_ASSAY_RETEST retest = new TBL_QM_ASSAY_RETEST();
                retest.CASSAY_LOG_ITEM_ID = entity.CID;
                retest.CRETEST_VALUE = model.CRETEST_VALUE;//复测值
                retest.CRETEST_USER = user;
                retest.CRETEST_TIME = dt;
                retest.CROWREMARK = "复审";
                await DBProvider.MainDB.Insertable<TBL_QM_ASSAY_RETEST>(retest).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = $"保存成功";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 审核复测记录查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRetestList_Again(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                //只获取已化验数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RETEST, TBL_SYS_USER>((a, b) => new object[] { JoinType.Left, a.CRETEST_USER == b.CUSER_NAME })
                    .Where((a, b) => a.CASSAY_LOG_ITEM_ID == id && a.CROWREMARK == "复审")
                    .Select((a, b) => new
                    {
                        a.CRETEST_TIME,
                        b.CDISPLAY_NAME,
                        a.CRETEST_VALUE
                    }).OrderBy(a => a.CRETEST_TIME)
                    .ToListAsync();
                rst.Datas = datas;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        public class TBL_SYS_SYSTEM_INIT
        {
            public string CDIC_CODE { get; set; }
            public string CDIC_VALUE { get; set; }
        }

        /// <summary>
        /// 药水添加确认
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(long wcId, long mtId, string shift, string itemName, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只获取已化验数据并且化验值在管控范围外的
                var datas = await DBProvider.MainDB.Queryable<VW_QM_ASSAY_ITEM>()
                        .Where(a => a.CASSAY_TIME >= startDt && a.CASSAY_TIME <= endDt && !SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE)   && a.CASSAY_STATUS==5  && a.CROWREMARK!= "已确认添加")
                        //.Where(a=> (SqlFunc.ToDecimal(a.CINPUT_VALUE) < a.CALARM_MIN_VALUE || SqlFunc.ToDecimal(a.CINPUT_VALUE) > a.CALARM_MAX_VALUE)) && a.CRESULT==0
                        .WhereIF(wcId != 0, a => a.CWC_ID == wcId)
                        .WhereIF(mtId != 0, a => a.CMEDICINE_TANK_ID == mtId)
                        .WhereIF(shift != "", a => a.CSHIFT == shift)
                        .WhereIF(itemName != "", a => a.CTEMPLATE_ITEM_NAME.Contains(itemName))
                        .Select((a) => new
                        {
                            a.CID,
                            a.CWC_NO,
                            a.CWC_NAME,
                            a.CMEDICINE_TANK_NO,
                            a.CMEDICINE_TANK_NAME,
                            a.CTASK_STATUS,
                            a.CTASK_STAND_TIME_S,
                            a.CTASK_STAND_TIME_E,
                            a.CASSAY_USER_NAME,
                            a.CASSAY_STATUS,
                            a.CASSAY_TIME,
                            a.CSHIFT,
                            a.CTEMPLATE_ITEM_NAME,
                            a.CINPUT_VALUE,
                            a.CRETEST_VALUE,
                            a.CSTANDARD_VALUE,
                            a.CSTANDARD_MIN_VALUE,
                            a.CSTANDARD_MAX_VALUE,
                            a.CALARM_MIN_VALUE,
                            a.CALARM_MAX_VALUE,
                            a.CRESULT,
                            a.CREPLENISHMENT,
                            a.CSTART_VALUE,
                            a.CEND_VALUE,
                            a.CTITRATION_VALUE,
                            a.CREMARK,
                            a.CPROCESS_INFO,
                            a.CCORRECTIVE_ACTION,
                            a.CCHECK_STATUS,
                            a.CCHECK_USER,
                            a.CCHECK_TIME,
                            a.CUNIT,
                            a.CFORMULA,
                            a.CINPUT_FORMULA,
                            a.CINPUT_TYPE,
                            a.CRETEST_USER,
                            a.CRETEST_TIME,
                            a.CRETEST_RESULT,
                            a.CSEQ,
                            a.CROWREMARK
                        })
                        .OrderBy(a => a.CASSAY_TIME, OrderByType.Desc)
                        .OrderBy(a => a.CMEDICINE_TANK_NO, OrderByType.Asc)
                        .OrderBy(a => a.CSEQ)
                        .ToPageListAsync(1, 10000, totalCount);
                datas=datas.Where(x=> (SqlFunc.ToDecimal(x.CINPUT_VALUE) < x.CALARM_MIN_VALUE || SqlFunc.ToDecimal(x.CINPUT_VALUE) > x.CALARM_MAX_VALUE)).Skip((pageIndex-1)*pageSize).Take(pageSize).ToList();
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
        /// 药水添加确认接口
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> CheckItems(List<VW_QM_ASSAY_ITEM> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未提交任何数据！";
                    return rst;
                }
                var msg = "";
                foreach (var item in list)
                {
                    var msg1 = item.CWC_NAME + "--" + item.CMEDICINE_TANK_NAME + "--" + item.CTEMPLATE_ITEM_NAME;
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = msg1;
                    }
                    else
                    {
                        msg = msg + "；" + msg1;
                    }
                }
                msg = msg + "已添加药水完成！";
                var users = await DBProvider.MainDB.Queryable<TBL_MSG_GROUP,TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b,c) => new object[] { JoinType.Inner, a.CID == b.CGROUP_ID,JoinType.Inner,b.CUSER_ID==c.CID })
                   .Where((a, b,c) => a.CGROUP_CODE == "HYS")
                   .Select((a, b,c) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(c.CID) }).ToListAsync();

                if (users.Count < 1)
                {
                    throw new Exception("未找到推送人员！");
                }
                Push_Message para= new Push_Message();
                para.users = users;
                para.content = msg;
                para.title = "药水添加确认推送！";
                var para1=JsonConvert.SerializeObject(para);
               WebApiResponse<FunctionResult> tempRst = await PostApiDataAsync<WebApiResponse<FunctionResult>>($@"/api/msg/MsgEvent/PushMessage", para);
                if(tempRst.Data.Success==false)
                {
                    throw new Exception(tempRst.Data.Content);
                }

                var ids = list.Select(x => x.CID).ToList();
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().Where(x => ids.Contains(x.CID)).ToListAsync();
                foreach (var item in datas)
                {
                    item.CROWREMARK = "已确认添加";
                }
                var result = DBProvider.MainDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(datas).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新化验任务明细数据失败！";
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

    }
    public class Push_Message
    {
        public List<TBL_MSG_USER> users { get; set; }
        public string content { get; set; }
        public string title { get; set; }
    }
}
