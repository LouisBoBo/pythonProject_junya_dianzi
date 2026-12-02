using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.QM.IPQC.Utils;
using Microsoft.AspNetCore.Mvc;
using NPOI.Util;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class InspectRecordController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {
        public InspectRecordController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// IPQC首件
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetLogData(string condition, string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, view_UserInfo>((a, b, c, d) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID,
                    JoinType.Left,  a.CINSPECT_USER_NAME==d.UserID })
                .WhereIF((condition != ""), (a, b, c, d) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .WhereIF((process != ""), (a, b, c, d) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d) => a.CSTATE == "A" && a.CINSPECT_TYPE == 1 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d) => new TBL_QM_INSPECT_RECORD
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.UserName
                }).OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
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
        /// IPQC巡检
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetIpqcLogData(string condition, string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, view_UserInfo>((a, b, c, d) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID,
                    JoinType.Left,  a.CINSPECT_USER_NAME==d.UserID, JoinType.Left })
                .WhereIF((condition != ""), (a, b, c, d) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .WhereIF((process != ""), (a, b, c, d) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d) => a.CSTATE == "A" && a.CINSPECT_TYPE == 2 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d) => new TBL_QM_INSPECT_RECORD
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.UserName
                }).OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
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
        /// 获取IPQC尾检接口
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="process"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIpqcLog3Data(string condition, string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, view_UserInfo>((a, b, c, d) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID,
                    JoinType.Left,  a.CINSPECT_USER_NAME==d.UserID, JoinType.Left })
                .WhereIF((condition != ""), (a, b, c, d) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .WhereIF((process != ""), (a, b, c, d) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d) => a.CSTATE == "A" && a.CINSPECT_TYPE == 3 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d) => new TBL_QM_INSPECT_RECORD
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.UserName
                }).OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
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
        /// 通过工序ID获取模板项目(自检项目)
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateItemByProcess(long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_QM_TEMPLATE_LINK model = await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK>().Where(x => x.CPROCESS_ID == processId)
                    .OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc).FirstAsync();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "工序还未绑定模板，请先绑定模板";
                    return rst;
                }
                //去掉物理实验室的项目
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                JoinType.Left, a.CCHECK_CONTENT==b.CID})
                    .Where((a, b) => SqlFunc.IsNull(a.CIS_PHYSICS_LAB, "N") != "Y" && a.CTEMPLATE_ID == model.CTEMPLATE_ID)
                    .OrderBy((a, b) => a.CSEQ)
                    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CREGEX_NAME = b.CREGEX_NAME
                    }).ToListAsync();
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
        /// 通过工序获取模板
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateByProcess(long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK, TBL_NP_TEMPLATE>((a, b) => new object[] {
                    JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                    .Where((a, b) => a.CPROCESS_ID == processId)
                    .Select((a, b) => new
                    {
                        b.CID,
                        b.CTEMPLATE_NAME,
                        a.CDATETIME_CREATED
                    }).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Asc).ToListAsync();
                if (datas == null || datas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工序还未绑定模板，请先绑定模板";
                    return rst;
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
        /// 去掉字符串中的非数字
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string RemoveNotNumber(string key)
        {
            return System.Text.RegularExpressions.Regex.Replace(key, @"[^\d]*", "");
        }
        /// <summary>
        /// 通过模板Id获取项目
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateItemById(long templateId, string ItemNo, long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                ////去掉物理实验室的项目
                //var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                //JoinType.Left, a.CCHECK_CONTENT==b.CID})
                //    .Where((a, b) => SqlFunc.IsNull(a.CIS_PHYSICS_LAB, "N") != "Y" && a.CTEMPLATE_ID == templateId)
                //    .OrderBy((a, b) => a.CSEQ)
                //    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                //    {
                //        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                //        CREGEX_NAME = b.CREGEX_NAME
                //    }).ToListAsync();


                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                JoinType.Left, a.CCHECK_CONTENT==b.CID})
                    .Where((a, b) => a.CTEMPLATE_ID == templateId)
                    .OrderBy((a, b) => a.CSEQ)
                    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CREGEX_NAME = b.CREGEX_NAME
                    }).ToListAsync();



                var process = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().FirstAsync(x => x.CID == processId);
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到工序信息！";
                    return rst;
                }

                var standards = await DBProvider.MainDB.Queryable<TBL_BD_ITEM, TBL_BD_ITEM_INSPECTION_STANDARD>((a, b) => new object[] { JoinType.Left, a.CID == b.CITEM_ID })
                    .Where((a, b) => a.CITEM_NO == ItemNo && b.CPROCESS_ID == processId && b.CTEMP_ID == templateId)
                    .Select((a, b) => new TBL_BD_ITEM_INSPECTION_STANDARD
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToListAsync();


                string processNo = process.CPROCESS_NO;
                string filter =$" and CPROCESS_NO='{processNo}'";
				if (processNo.ToUpper().Contains("CUT"))
                {
                    // 如果是开料工序，同时取内层线路（只要取开料尺寸）
                    filter = $" and (CPROCESS_NO='{processNo}' or CPROCESS_NO='IDF01')";
                }
               


				string sql = string.Format("select CPARAM_NO,CPARAM_VALUE,CUNIT_CODE from VW_MI_PROCESS_GENERAL where CITEM_NO='{0}' {1}  and cparam_value is not null and cparam_value<>''",
								ItemNo, filter);

				DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);

				foreach (var item in datas)
                {
                    if (item.CSTANDRAD_SOURCE == "ITEM_STANDARD_SOURCE")
                    {
                        var standard = standards.FirstOrDefault(x => x.CTEMP_ITEM_ID == item.CID);
                        if (standard != null)
                        {
                            item.CSTANDARD_VALUE = standard.CSTANDARD;
                            item.CSTANDARD_MAX_VALUE = standard.CMAX_STANDARD;
                            item.CSTANDARD_MIN_VALUE = standard.CMIN_STANDARD;
                            item.UPPER_TOLERANCE = standard.CMAX_TOLERANCE;
                            item.LOWER_TOLERANCE = standard.CMIN_TOLERANCE;
                            item.CCOMPUTE_SYMBOL1 = standard.CCOMPARE_SYMBOL;
                            item.CTYPE = standard.CTYPE;
                        }
                        else
                        {
                            item.CIS_CHECK_RESULT = "N";
                        }
                    }
                    else if (item.CSTANDRAD_SOURCE == "MI_STANDARD_SOURCE")
                    {
                        //MI参数
                        string[] arr = item.CSTANDARD_VALUE.Split('$');
                        if (arr.Length > 1)
                        {
                            DataRow[] drs = dt.Select($"CPARAM_NO='{arr[1]}'");
                            if (drs.Length > 0)
                            {
                                var aa = drs[0][1].ToString();
                                //string unit = dt.Rows[0][1].ToString();
                                //if (!string.IsNullOrEmpty(unit) && unit.Equals("无"))
                                //{
                                //    unit = "";
                                //}
								// 默认值直接取标准值
								//item.CDEFAULT_VALUE = $"{aa}{unit}";
								item.CDEFAULT_VALUE =aa;
								item.CINPUT_VALUE = item.CDEFAULT_VALUE;

								if (item.CINPUT_TYPE == 1)
                                {
                                    if (aa.Contains("±"))
                                    {
                                        string[] arr1 = aa.Split("±");
                                        var a = Convert.ToDecimal(RemoveNotNumber(arr1[0]));
                                        var b = Convert.ToDecimal(RemoveNotNumber(arr1[1]));
                                        item.CSTANDARD_MAX_VALUE = a + b;
                                        item.CSTANDARD_MIN_VALUE = a - b;
                                        item.CALARM_MAX_VALUE = a + b;
                                        item.CALARM_MIN_VALUE = a - b;
                                    }
                                    else if (aa.Contains("+/-"))
                                    {
                                        var a = aa.Replace("+/-", "");
                                        var b = Convert.ToDecimal(RemoveNotNumber(a));
                                        item.CSTANDARD_MAX_VALUE = b;
                                        item.CSTANDARD_MIN_VALUE = 0 - b;
                                        item.CALARM_MAX_VALUE = b;
                                        item.CALARM_MIN_VALUE = 0 - b;
                                    }
                                    else if (aa.Contains(">") || aa.Contains("＞"))
                                    {
                                        var a = aa.Replace(">", "");
                                        var b = a.Replace("＞", "");
                                        var c = Convert.ToDecimal(RemoveNotNumber(b));
                                        item.CALARM_MIN_VALUE = c;
                                        item.CALARM_MAX_VALUE = 999999;
                                        item.CSTANDARD_MAX_VALUE = 999999;
                                        item.CSTANDARD_MIN_VALUE = c;
                                    }
                                    else if (aa.Contains(">=") || aa.Contains("≥"))
                                    {
                                        var a = aa.Replace(">=", "");
                                        var b = a.Replace("≥", "");
                                        var c = Convert.ToDecimal(RemoveNotNumber(b));
                                        item.CALARM_MIN_VALUE = c;
                                        item.CALARM_MAX_VALUE = 999999;
                                        item.CSTANDARD_MAX_VALUE = 999999;
                                        item.CSTANDARD_MIN_VALUE = c;
                                    }
                                    else if (aa.Contains("<") || aa.Contains("＜"))
                                    {
                                        var a = aa.Replace("<", "");
                                        var b = a.Replace("＜", "");
                                        var c = Convert.ToDecimal(RemoveNotNumber(b));
                                        item.CALARM_MAX_VALUE = c;
                                        item.CALARM_MIN_VALUE = -999999;
                                        item.CSTANDARD_MIN_VALUE = -999999;
                                        item.CSTANDARD_MAX_VALUE = c;
                                    }
                                    else if (aa.Contains("<=") || aa.Contains("≤"))
                                    {
                                        var a = aa.Replace("<=", "");
                                        var b = a.Replace("≤", "");
                                        var c = Convert.ToDecimal(RemoveNotNumber(b));
                                        item.CALARM_MAX_VALUE = c;
                                        item.CALARM_MIN_VALUE = -999999;
                                        item.CSTANDARD_MIN_VALUE = -999999;
                                        item.CSTANDARD_MAX_VALUE = c;
                                    }
                                    else if (aa.Contains("最大"))
                                    {
                                        var c = Convert.ToDecimal(RemoveNotNumber(aa));
                                        item.CALARM_MAX_VALUE = c;
                                        item.CALARM_MIN_VALUE = -999999;
                                        item.CSTANDARD_MIN_VALUE = -999999;
                                        item.CSTANDARD_MAX_VALUE = c;
                                    }
                                    else if (aa.Contains("最小"))
                                    {
                                        var c = Convert.ToDecimal(RemoveNotNumber(aa));
                                        item.CALARM_MIN_VALUE = c;
                                        item.CALARM_MAX_VALUE = 999999;
                                        item.CSTANDARD_MAX_VALUE = 999999;
                                        item.CSTANDARD_MIN_VALUE = c;
                                    }
                                    else if (aa.Contains("-"))
                                    {
                                        string[] arr1 = aa.Split("-");
                                        var a = Convert.ToDecimal(RemoveNotNumber(arr1[0]));
                                        var b = Convert.ToDecimal(RemoveNotNumber(arr1[1]));
                                        item.CSTANDARD_MAX_VALUE = b;
                                        item.CSTANDARD_MIN_VALUE = a;
                                        item.CALARM_MAX_VALUE = b;
                                        item.CALARM_MIN_VALUE = a;
                                    }
                                    else
                                    {
                                        var a = Convert.ToDecimal(RemoveNotNumber(aa) == "" ? 0 : RemoveNotNumber(aa));
                                        item.CALARM_MIN_VALUE = a;
                                        item.CALARM_MAX_VALUE = a;
                                        item.CSTANDARD_MAX_VALUE = a;
                                        item.CSTANDARD_MIN_VALUE = a;
                                    }
                                }
                                else
                                {
                                    item.CSTANDARD_VALUE = aa;
                                }
                            }
                            else
                            {
                                if (item.CINPUT_TYPE == 1)
                                {
                                    item.CALARM_MIN_VALUE = 0;
                                    item.CALARM_MAX_VALUE = 0;
                                    item.CSTANDARD_MAX_VALUE = 0;
                                    item.CSTANDARD_MIN_VALUE = 0;
                                }
                                else
                                {
                                    item.CSTANDARD_VALUE = "";
                                }
                            }
                        }
                        else
                        {
                            rst.Success = false;
                            rst.Content = $"{item.CSTANDARD_VALUE}参数格式错误，正确格式:$工序编码$参数编码";
                            return rst;
                        }
                    }

                    if (item.CDEFAULT_VALUE_TYPE == 1)
                    {
                        //MI参数
                        string[] arr = item.CDEFAULT_VALUE.Split('$');
                        if (arr.Length > 1)
                        {
							//string sql = string.Format("select CPARAM_VALUE from VW_MI_PROCESS_GENERAL where CITEM_NO='{0}' and CPROCESS_NO='{1}'  and CPARAM_NO='{2}'",
							//    ItemNo, process.CPROCESS_NO, arr[1].ToString().Trim());
							//DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);

							DataRow[] drs = dt.Select($"CPARAM_NO='{arr[1]}'");
							if (drs.Length > 0)
                            {
                                item.CDEFAULT_VALUE = drs[0][1].ToString();
                                item.CINPUT_VALUE = item.CDEFAULT_VALUE;
                            }
                            else
                            {
                                //rst.Success = false;
                                //rst.Content = $"{item.CDEFAULT_VALUE}参数获取失败，请检查MI视图";
                                //return rst;
                                item.CDEFAULT_VALUE = "";
                            }
                        }
                        else
                        {
                            rst.Success = false;
                            rst.Content = $"{item.CDEFAULT_VALUE}参数格式错误，正确格式:$工序编码$参数编码";
                            return rst;
                        }
                    }
                    else if (item.CDEFAULT_VALUE_TYPE == 2)
                    {
                        //存储过程
                        string[] arr = item.CDEFAULT_VALUE.Split('$');
                        if (arr.Length > 1)
                        {
                            var p1 = new SugarParameter("@processId", processId);
                            var p4 = new SugarParameter("@itemNo", ItemNo);
                            var p8 = new SugarParameter("@param", arr[2].ToString().Trim());
                            var prst = new SugarParameter("@result", "", true);
                            var table = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GET_SFC_IPQC_VALUE", p1, p4, p8, prst);
                            if (prst.Value != DBNull.Value)
                            {
                                item.CDEFAULT_VALUE = prst.Value.ToString();
                                item.CINPUT_VALUE = item.CDEFAULT_VALUE;
                            }
                            else
                            {
                                //rst.Success = false;
                                //rst.Content = $"{item.CDEFAULT_VALUE}参数获取失败，请检查存储过程SP_GET_SFC_IPQC_VALUE";
                                //return rst;
                                item.CDEFAULT_VALUE = "";
                            }
                        }
                        else
                        {
                            rst.Success = false;
                            rst.Content = $"{item.CDEFAULT_VALUE}参数格式错误，正确格式:$SP_GET_SFC_IPQC_VALUE$参数名";
                            return rst;
                        }
                    }
                    if (item.CSTANDARD_VALUE != null && item.CSTANDARD_VALUE.IndexOf("$SP") > -1)
                    {
                        //2024-11-12 如果标准数“$SP”开头，则从存储过程获取数据
                        string[] arr = item.CSTANDARD_VALUE.Split('$');
                        if (arr.Length > 1)
                        {
                            var p1 = new SugarParameter("@processId", processId);
                            var p4 = new SugarParameter("@itemNo", ItemNo);
                            var p8 = new SugarParameter("@param", arr[2].ToString().Trim());
                            var prst = new SugarParameter("@result", "", true);
                            var table = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GET_SFC_IPQC_VALUE", p1, p4, p8, prst);
                            if (prst.Value != DBNull.Value)
                            {
                                item.CSTANDARD_VALUE = prst.Value.ToString();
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
        /// IQC检验保存数据
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Save(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                string user = obj.InspectInfo.CUSER_CREATED.Trim();
                if (string.IsNullOrEmpty(user))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (obj.InspectItems == null || obj.InspectItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                if (obj.InspectOrder == null || obj.InspectOrder.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工单不能为空，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.InspectInfo.CTEMPLATE_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.InspectInfo.CPROCESS_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == user).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"员工账号[{user}]不存在，保存失败";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                int result = 0;//检验结果

                if (obj.InspectInfo.CRESULT == 0)
                {
                    if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                    {
                        result = 2;//不合格
                    }
                    else
                    {
                        result = 1;//合格
                    }
                }
                else
                {
                    result = obj.InspectInfo.CRESULT;
                }

                List<string> codeList = await GetCodeByRule("RULE_IPQC_INSPECTION", obj.InspectOrder.Count);//编码规则获取
                List<TBL_QM_INSPECT_RECORD> inspectRecordList = new List<TBL_QM_INSPECT_RECORD>();
                List<TBL_QM_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
                for (int i = 0; i < obj.InspectOrder.Count; i++)
                {
                    long? itemId = null;
                    TBL_MO moMolde = await DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == obj.InspectOrder[i].CSCAN_BARCODE).FirstAsync();
                    if (moMolde != null)
                    {
                        itemId = moMolde.CITEM_ID;
                    }
                    TBL_QM_INSPECT_RECORD inspectRecord = new TBL_QM_INSPECT_RECORD();
                    inspectRecord.CUSER_CREATED = user;
                    inspectRecord.CDATETIME_CREATED = dt;
                    inspectRecord.CUNIT = obj.InspectOrder[i].CUNIT;
                    inspectRecord.CINSPECT_CODE = codeList[i];
                    inspectRecord.CINSPECT_TYPE = obj.InspectInfo.CINSPECT_TYPE;//检验方式：1首件、2巡检
                    inspectRecord.CDECISION_MODE = obj.InspectInfo.CDECISION_MODE;//1系统自动判定、2用户人为判定
                    inspectRecord.CTEMPLATE_ID = obj.InspectInfo.CTEMPLATE_ID;
                    inspectRecord.CPROCESS_ID = obj.InspectInfo.CPROCESS_ID;
                    inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
                    inspectRecord.CNG_DISPOSAL = obj.InspectInfo.CNG_DISPOSAL;
                    inspectRecord.CSCAN_BARCODE = obj.InspectOrder[i].CSCAN_BARCODE;
                    inspectRecord.CINSPECT_QTY = obj.InspectOrder[i].CINSPECT_QTY;//检查数量
                    inspectRecord.CITEM_ID = itemId;
                    inspectRecord.CMO_LOT = moMolde.CMO_LOT;
                    if (itemId != null)
                    {
                        TBL_BD_ITEM itemModel = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == itemId).FirstAsync();
                        if (itemModel != null)
                        {
                            inspectRecord.CUSTOMER_CODE = itemModel.CUSTOMER_CODE;
                        }
                    }
                    inspectRecord.CINSPECT_TIME = dt;
                    inspectRecord.CINSPECT_USER_NAME = user;
                    inspectRecord.CSHIFT = shift;
                    //if (isLab == "Y")
                    //{
                    //    inspectRecord.CIS_LAB = "Y";
                    //    inspectRecord.CSTATUS = 0;//待检验(还需要物理实验室检验)
                    //}
                    //else
                    //{                    
                    //是否存在有送检项目
                    var isok = obj.InspectItems.Any(r => string.Equals(r.CIS_PHYSICS_LAB, "Y"));
                    inspectRecord.CIS_LAB = isok ? "Y" : "N";
                    // 1 : 已检验待审核  
                    // 0 : 待检验(还需要物理实验室检验)
                    inspectRecord.CSTATUS = isok ? 0 : 1;
                    //}
                    inspectRecord.CRESULT = result;//检验结果

                    var standards = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().Where(x => x.CITEM_ID == itemId && x.CPROCESS_ID == inspectRecord.CPROCESS_ID && x.CTEMP_ID == inspectRecord.CTEMPLATE_ID).ToListAsync();

                    //检验项目表
                    foreach (var inspectItems in obj.InspectItems)
                    {
                        TBL_QM_INSPECTION_RECORD_ITEM inspectRecordItem = new TBL_QM_INSPECTION_RECORD_ITEM();
                        inspectRecordItem.CINSPECTION_RECORD_ID = inspectRecord.CID;
                        inspectRecordItem.CTEMPLATE_ITEM_ID = inspectItems.CID;
                        inspectRecordItem.CTEMPLATE_ITEM_CODE = inspectItems.CTEMPLATE_ITEM_CODE;
                        inspectRecordItem.CTEMPLATE_ITEM_NAME = inspectItems.CTEMPLATE_ITEM_NAME;
                        inspectRecordItem.CTEMPLATE_ITEM_DESC = inspectItems.CTEMPLATE_ITEM_DESC;
                        inspectRecordItem.CSEQ = inspectItems.CSEQ;
                        inspectRecordItem.CTEMPLATE_ITEM_TAG = inspectItems.CTEMPLATE_ITEM_TAG;
                        inspectRecordItem.CSTANDARD_VALUE_TYPE = 0;
                        inspectRecordItem.CUNIT = inspectItems.CUNIT;

                        inspectRecordItem.CSTANDARD_VALUE = inspectItems.CSTANDARD_VALUE;
                        inspectRecordItem.CSTANDARD_MAX_VALUE = inspectItems.CSTANDARD_MAX_VALUE;
                        inspectRecordItem.CSTANDARD_MIN_VALUE = inspectItems.CSTANDARD_MIN_VALUE;
                        inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;
                        inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;

                        inspectRecordItem.CSTANDARD_MAX_ALLOW = "Y";
                        inspectRecordItem.CSTANDARD_MIN_ALLOW = "Y";
                        inspectRecordItem.CALARM_MAX_VALUE = inspectItems.CALARM_MAX_VALUE;
                        inspectRecordItem.CALARM_MIN_VALUE = inspectItems.CALARM_MIN_VALUE;
                        inspectRecordItem.CIS_PHYSICS_LAB = inspectItems.CIS_PHYSICS_LAB;

                        if (inspectItems.CIS_COMPUTE_ITEM == "Y")
                        {
                            var a = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_A);
                            var b = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_B);
                            if (a == null || b == null || string.IsNullOrEmpty(inspectItems.CCOMPUTE_SYMBOL))
                            {
                                inspectRecordItem.CINPUT_VALUE = null;
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(a.CINPUT_VALUE) || string.IsNullOrEmpty(a.CINPUT_VALUE))
                                {
                                    inspectRecordItem.CINPUT_VALUE = null;
                                }
                                else
                                {
                                    var aa = a.CINPUT_VALUE.Split(';');
                                    var bb = b.CINPUT_VALUE.Split(';');
                                    if (aa.Length < 1 || bb.Length < 1)
                                    {
                                        inspectRecordItem.CINPUT_VALUE = null;
                                    }
                                    else
                                    {
                                        for (int k = 0; k <= aa.Count() - 1; k++)
                                        {
                                            if (aa[k] == "")
                                            {
                                                aa[k] = "0";
                                            }
                                        }
                                        for (int k = 0; k <= bb.Count() - 1; k++)
                                        {
                                            if (bb[k] == "")
                                            {
                                                bb[k] = "0";
                                            }
                                        }
                                        var count = Math.Min(aa.Length, bb.Length);
                                        //代表单位转换常量，如果存在就赋值用户定义的，不存在就是1，表示不用转换计算后的值
                                        decimal d = 1;
                                        if (inspectItems.CUNIT_CONVERSION_CONSTANT != null && inspectItems.CUNIT_CONVERSION_CONSTANT > 0)
                                        {
                                            d = Convert.ToDecimal(inspectItems.CUNIT_CONVERSION_CONSTANT);
                                        }
                                        for (int j = 0; j <= count - 1; j++)
                                        {
                                            decimal c = 0;
                                            if (inspectItems.CCOMPUTE_SYMBOL == "+")
                                            {

                                                c = (Convert.ToDecimal(aa[j]) + Convert.ToDecimal(bb[j])) * d;
                                            }
                                            else if (inspectItems.CCOMPUTE_SYMBOL == "-")
                                            {
                                                c = (Convert.ToDecimal(aa[j]) - Convert.ToDecimal(bb[j])) * d;
                                            }
                                            else if (inspectItems.CCOMPUTE_SYMBOL == "*")
                                            {
                                                c = (Convert.ToDecimal(aa[j]) * Convert.ToDecimal(bb[j])) * d;
                                            }
                                            else if (inspectItems.CCOMPUTE_SYMBOL == "/")
                                            {
                                                c = (Convert.ToDecimal(aa[j]) / Convert.ToDecimal(bb[j])) * d;
                                            }

                                            if (string.IsNullOrEmpty(inspectRecordItem.CINPUT_VALUE))
                                            {
                                                inspectRecordItem.CINPUT_VALUE = c.ToString();
                                            }
                                            else
                                            {
                                                inspectRecordItem.CINPUT_VALUE = inspectRecordItem.CINPUT_VALUE + ";" + c.ToString();
                                            }

                                            if (inspectItems.CIS_CHECK_RESULT == "Y")
                                            {
                                                if (inspectItems.CSTANDRAD_SOURCE == "ITEM_STANDARD_SOURCE")
                                                {
                                                    var standard = standards.FirstOrDefault(x => x.CTEMP_ITEM_ID == inspectItems.CID);
                                                    if (standard != null)
                                                    {
                                                        if (standard.CTYPE < 2)
                                                        {
                                                            if (c < standard.CREAL_MIN_STANDARD && c > standard.CREAL_MAX_STANDARD)
                                                            {
                                                                inspectRecord.CRESULT = 2;//不合格
                                                                inspectItems.CRESULT = 0;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            decimal standardvalue = 0;
                                                            if (decimal.TryParse(standard.CSTANDARD, out standardvalue))
                                                            {
                                                                switch (standard.CCOMPARE_SYMBOL)
                                                                {
                                                                    case "≥":
                                                                        if (c < standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "≤":
                                                                        if (c > standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "＞":
                                                                        if (c <= standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "＜":
                                                                        if (c >= standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "=":
                                                                        if (!(c == standardvalue))
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    default:
                                                                        break;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            inspectRecordItem.CINPUT_VALUE = inspectItems.CINPUT_VALUE;
                        }
                        inspectRecordItem.CRESULT = inspectItems.CRESULT;
                        inspectRecordItem.CREMARK = inspectItems.CREMARK;
                        inspectRecordItem.CINSEPCT_WAY = 1;//1自检

                        inspectRecordItemList.Add(inspectRecordItem);
                    }
                    inspectRecordList.Add(inspectRecord);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Insertable<TBL_QM_INSPECT_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd != obj.InspectOrder.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_QM_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != (obj.InspectOrder.Count * obj.InspectItems.Count))
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验项目表新增失败，已回滚！";
                            return rst;
                        }

                        //存在送检项目  1:合格；2：不合格
                        if (inspectRecordList.Where(r => r.CSTATUS == 0 && r.CRESULT == 1).Any())
                        {
                            InspectRecordFacade inspectRecordFacade = new InspectRecordFacade(NDB);
                            var templateItemDatas = obj.InspectItems.Where(r => r.CIS_PHYSICS_LAB == "Y").ToList();


                            var insertPlRes = await inspectRecordFacade.InsertPlAsync(inspectRecordList, templateItemDatas, user);
                            if (!insertPlRes.Item1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = insertPlRes.Item2;
                                return rst;
                            }

                        }


                        rst.Success = true;
                        rst.Content = $"保存成功";
                        NDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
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
        /// APP页面IPQC检验记录修改
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Update(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                if (string.IsNullOrEmpty(obj.InspectInfo.CUSER_CREATED))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (obj.InspectItems == null || obj.InspectItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                TBL_QM_INSPECT_RECORD inspectRecord = DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().Where(x => x.CID == obj.InspectInfo.CID).First();
                if (inspectRecord == null)
                {
                    rst.Success = false;
                    rst.Content = $"检验记录Id{obj.InspectInfo.CID}在MES系统不存在";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string user = obj.InspectInfo.CUSER_CREATED;
                string shift = "白班";
                if (dt.Hour > 19)
                {
                    shift = "晚班";
                }
                int result = 0;//检验结果
                string isLab = "N";//是否需要物理实验室检验
                if (await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM>().Where(x => x.CTEMPLATE_ID == obj.InspectInfo.CTEMPLATE_ID && x.CIS_PHYSICS_LAB == "Y").AnyAsync())
                {
                    isLab = "Y";
                }
                else
                {
                    if (obj.InspectInfo.CRESULT == 0)
                    {
                        if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                        {
                            result = 2;//不合格
                        }
                        else
                        {
                            result = 1;//合格
                        }
                    }
                    else
                    {
                        result = obj.InspectInfo.CRESULT;
                    }
                }
                List<TBL_QM_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
                inspectRecord.CUSER_MODIFIED = user;
                inspectRecord.CDATETIME_MODIFIED = dt;
                inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
                inspectRecord.CNG_DISPOSAL = obj.InspectInfo.CNG_DISPOSAL;//不合格品处理方式
                inspectRecord.CINSPECT_TIME = dt;
                inspectRecord.CINSPECT_USER_NAME = user;
                inspectRecord.CSHIFT = shift;
                inspectRecord.CCHECK_REMARK = "";
                inspectRecord.CCHECK_USER_NAME = "";
                inspectRecord.CCHECK_TIME = null;
                //if (isLab == "Y")
                //{
                //    inspectRecord.CIS_LAB = "Y";
                //    inspectRecord.CSTATUS = 0;//待检验(还需要物理实验室检验)
                //}
                //else
                //{
                inspectRecord.CIS_LAB = "N";
                inspectRecord.CSTATUS = 1;//已检验待审核
                                          //}
                inspectRecord.CRESULT = result;//检验结果
                //检验项目表
                foreach (var inspectItems in obj.InspectItems)
                {
                    TBL_QM_INSPECTION_RECORD_ITEM inspectRecordItem = new TBL_QM_INSPECTION_RECORD_ITEM();
                    inspectRecordItem.CINSPECTION_RECORD_ID = inspectRecord.CID;
                    inspectRecordItem.CTEMPLATE_ITEM_ID = inspectItems.CTEMPLATE_ITEM_ID;
                    inspectRecordItem.CTEMPLATE_ITEM_CODE = inspectItems.CTEMPLATE_ITEM_CODE;
                    inspectRecordItem.CTEMPLATE_ITEM_NAME = inspectItems.CTEMPLATE_ITEM_NAME;
                    inspectRecordItem.CTEMPLATE_ITEM_DESC = inspectItems.CTEMPLATE_ITEM_DESC;
                    inspectRecordItem.CSEQ = inspectItems.CSEQ;
                    inspectRecordItem.CTEMPLATE_ITEM_TAG = inspectItems.CTEMPLATE_ITEM_TAG;
                    inspectRecordItem.CSTANDARD_VALUE_TYPE = 0;
                    inspectRecordItem.CSTANDARD_VALUE = inspectItems.CSTANDARD_VALUE;
                    inspectRecordItem.CUNIT = inspectItems.CUNIT;
                    inspectRecordItem.CSTANDARD_MAX_VALUE = inspectItems.CSTANDARD_MAX_VALUE;
                    inspectRecordItem.CSTANDARD_MAX_ALLOW = "Y";
                    inspectRecordItem.CSTANDARD_MIN_VALUE = inspectItems.CSTANDARD_MIN_VALUE;
                    inspectRecordItem.CSTANDARD_MIN_ALLOW = "Y";
                    inspectRecordItem.CALARM_MAX_VALUE = inspectItems.CALARM_MAX_VALUE;
                    inspectRecordItem.CALARM_MIN_VALUE = inspectItems.CALARM_MIN_VALUE;
                    inspectRecordItem.CINPUT_VALUE = inspectItems.CINPUT_VALUE;
                    inspectRecordItem.CRESULT = inspectItems.CRESULT;
                    inspectRecordItem.CREMARK = inspectItems.CREMARK;
                    inspectRecordItem.CINSEPCT_WAY = 1;//1自检
                    inspectRecordItemList.Add(inspectRecordItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Updateable<TBL_QM_INSPECT_RECORD>(inspectRecord).ExecuteCommandAsync();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验主表更新失败，已回滚！";
                            return rst;
                        }
                        await NDB.Deleteable<TBL_QM_INSPECTION_RECORD_ITEM>().Where(x => x.CINSPECTION_RECORD_ID == inspectRecord.CID).ExecuteCommandAsync();
                        var dadd = await NDB.Insertable<TBL_QM_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != obj.InspectItems.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验项目表更新失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"更新成功";
                        NDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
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
        /// 检验记录删除
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> DelInspectRecordById(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_QM_INSPECT_RECORD model = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().FirstAsync(x => x.CID == cid);
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "删除失败，请刷新后重试！";
                    return rst;
                }
                if (model.CSTATUS != 0 && model.CSTATUS != 1)
                {
                    rst.Success = false;
                    rst.Content = "模板已经审核，不能删除";
                    return rst;
                }
                model.CSTATE = "D";
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                int delCount = await DBProvider.MainDB.Updateable<TBL_QM_INSPECT_RECORD>(model).ExecuteCommandAsync();
                if (delCount < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                //删除模板项目
                await DBProvider.MainDB.Updateable<TBL_QM_INSPECTION_RECORD_ITEM>().SetColumns(x => new TBL_QM_INSPECTION_RECORD_ITEM() { CSTATE = "D" })
                    .Where(x => x.CINSPECTION_RECORD_ID == cid).ExecuteCommandAsync();
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取此型号上次检验结果
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="processId"></param>
        /// <param name="itemNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPreviousInspectRecord(long templateId, long processId, string itemNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_QM_INSPECTION_RECORD_ITEM, TBL_BD_ITEM, TBL_NP_TEMPLATE_ITEM>((a, b, c, n) => new object[] {
                JoinType.Left,  a.CID==b.CINSPECTION_RECORD_ID, JoinType.Left,  a.CITEM_ID==c.CID, JoinType.Left,  b.CTEMPLATE_ITEM_CODE==n.CTEMPLATE_ITEM_CODE })
                .Where((a, b, c, n) => a.CSTATE == "A" && a.CTEMPLATE_ID == templateId && a.CPROCESS_ID == processId && c.CITEM_NO == itemNo)
                .Select((a, b, c, n) => new 
                {
                    a.CDATETIME_CREATED,
                    n.CINPUT_TYPE,
                    b.CTEMPLATE_ITEM_CODE,
                    b.CINPUT_VALUE
                }).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                .ToListAsync();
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
        /// 获取此型号上次检验结果
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="processId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPreviousInspectRecord2(long templateId, long processId, string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_MO model = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == orderNo).FirstAsync();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"{orderNo}工单在系统不存在";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_QM_INSPECTION_RECORD_ITEM, TBL_NP_TEMPLATE_ITEM>((a, b, n) => new object[] {
                JoinType.Left,  a.CID==b.CINSPECTION_RECORD_ID,  JoinType.Left,  b.CTEMPLATE_ITEM_CODE==n.CTEMPLATE_ITEM_CODE })
                .Where((a, b, n) => a.CSTATE == "A" && a.CTEMPLATE_ID == templateId && a.CPROCESS_ID == processId && a.CITEM_ID == model.CITEM_ID)
                .Select((a, b, n) => new
                {
                    a.CDATETIME_CREATED,
                    n.CINPUT_TYPE,
                    b.CTEMPLATE_ITEM_CODE,
                    b.CINPUT_VALUE
                }).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                .ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }

        /// <summary>
        /// IPQC检验保存数据：无工单
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveItemData(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                string user = obj.InspectInfo.CUSER_CREATED.Trim();
                if (string.IsNullOrEmpty(user))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (obj.InspectItems == null || obj.InspectItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.InspectInfo.CTEMPLATE_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.InspectInfo.CPROCESS_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == user).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"员工账号[{user}]不存在，保存失败";
                    return rst;
                }
                TBL_BD_ITEM itemModel = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CITEM_NO == obj.InspectInfo.CITEM_NO).First();
                if (itemModel == null)
                {
                    rst.Success = false;
                    rst.Content = $"产品[{obj.InspectInfo.CITEM_NO}]不存在，保存失败";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                int result = 0;//检验结果
                if (obj.InspectInfo.CRESULT == 0)
                {
                    if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                    {
                        result = 2;//不合格
                    }
                    else
                    {
                        result = 1;//合格
                    }
                }
                else
                {
                    result = obj.InspectInfo.CRESULT;
                }
                List<string> codeList = await GetCodeByRule("RULE_IPQC_INSPECTION", 1);//编码规则获取
                List<TBL_QM_INSPECT_RECORD> inspectRecordList = new List<TBL_QM_INSPECT_RECORD>();
                List<TBL_QM_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
                TBL_QM_INSPECT_RECORD inspectRecord = new TBL_QM_INSPECT_RECORD();
                inspectRecord.CUSER_CREATED = user;
                inspectRecord.CDATETIME_CREATED = dt;
                inspectRecord.CUNIT = "";
                inspectRecord.CINSPECT_CODE = codeList[0];
                inspectRecord.CINSPECT_TYPE = obj.InspectInfo.CINSPECT_TYPE;//检验方式：1首件、2巡检
                inspectRecord.CDECISION_MODE = obj.InspectInfo.CDECISION_MODE;//1系统自动判定、2用户人为判定
                inspectRecord.CTEMPLATE_ID = obj.InspectInfo.CTEMPLATE_ID;
                inspectRecord.CPROCESS_ID = obj.InspectInfo.CPROCESS_ID;
                inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
                inspectRecord.CNG_DISPOSAL = obj.InspectInfo.CNG_DISPOSAL;
                inspectRecord.CSCAN_BARCODE = "";
                inspectRecord.CINSPECT_QTY = obj.InspectInfo.CINSPECT_QTY;//检查数量
                inspectRecord.CITEM_ID = itemModel.CID;
                inspectRecord.CMO_LOT = "";
                inspectRecord.CUSTOMER_CODE = itemModel.CUSTOMER_CODE;
                inspectRecord.CINSPECT_TIME = dt;
                inspectRecord.CINSPECT_USER_NAME = user;
                inspectRecord.CSHIFT = shift;
                inspectRecord.CSUBMIT_QTY = 0;
                //是否存在有送检项目
                var isok = obj.InspectItems.Any(r => string.Equals(r.CIS_PHYSICS_LAB, "Y"));
                inspectRecord.CIS_LAB = isok ? "Y" : "N";
                // 1 : 已检验待审核  
                // 0 : 待检验(还需要物理实验室检验)
                inspectRecord.CSTATUS = isok ? 0 : 1;
                inspectRecord.CRESULT = result;//检验结果
                var standards = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().Where(x => x.CITEM_ID == itemModel.CID && x.CPROCESS_ID == inspectRecord.CPROCESS_ID && x.CTEMP_ID == inspectRecord.CTEMPLATE_ID).ToListAsync();
                //检验项目表
                foreach (var inspectItems in obj.InspectItems)
                {
                    TBL_QM_INSPECTION_RECORD_ITEM inspectRecordItem = new TBL_QM_INSPECTION_RECORD_ITEM();
                    inspectRecordItem.CINSPECTION_RECORD_ID = inspectRecord.CID;
                    inspectRecordItem.CTEMPLATE_ITEM_ID = inspectItems.CID;
                    inspectRecordItem.CTEMPLATE_ITEM_CODE = inspectItems.CTEMPLATE_ITEM_CODE;
                    inspectRecordItem.CTEMPLATE_ITEM_NAME = inspectItems.CTEMPLATE_ITEM_NAME;
                    inspectRecordItem.CTEMPLATE_ITEM_DESC = inspectItems.CTEMPLATE_ITEM_DESC;
                    inspectRecordItem.CSEQ = inspectItems.CSEQ;
                    inspectRecordItem.CTEMPLATE_ITEM_TAG = inspectItems.CTEMPLATE_ITEM_TAG;
                    inspectRecordItem.CSTANDARD_VALUE_TYPE = 0;
                    inspectRecordItem.CUNIT = inspectItems.CUNIT;
                    inspectRecordItem.CSTANDARD_VALUE = inspectItems.CSTANDARD_VALUE;
                    inspectRecordItem.CSTANDARD_MAX_VALUE = inspectItems.CSTANDARD_MAX_VALUE;
                    inspectRecordItem.CSTANDARD_MIN_VALUE = inspectItems.CSTANDARD_MIN_VALUE;
                    inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;
                    inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;
                    inspectRecordItem.CSTANDARD_MAX_ALLOW = "Y";
                    inspectRecordItem.CSTANDARD_MIN_ALLOW = "Y";
                    inspectRecordItem.CALARM_MAX_VALUE = inspectItems.CALARM_MAX_VALUE;
                    inspectRecordItem.CALARM_MIN_VALUE = inspectItems.CALARM_MIN_VALUE;
                    inspectRecordItem.CIS_PHYSICS_LAB = inspectItems.CIS_PHYSICS_LAB;

                    if (inspectItems.CIS_COMPUTE_ITEM == "Y")
                    {
                        var a = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_A);
                        var b = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_B);
                        if (a == null || b == null || string.IsNullOrEmpty(inspectItems.CCOMPUTE_SYMBOL))
                        {
                            inspectRecordItem.CINPUT_VALUE = null;
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(a.CINPUT_VALUE) || string.IsNullOrEmpty(a.CINPUT_VALUE))
                            {
                                inspectRecordItem.CINPUT_VALUE = null;
                            }
                            else
                            {
                                var aa = a.CINPUT_VALUE.Split(';');
                                var bb = b.CINPUT_VALUE.Split(';');
                                if (aa.Length < 1 || bb.Length < 1)
                                {
                                    inspectRecordItem.CINPUT_VALUE = null;
                                }
                                else
                                {
                                    for (int k = 0; k <= aa.Count() - 1; k++)
                                    {
                                        if (aa[k] == "")
                                        {
                                            aa[k] = "0";
                                        }
                                    }
                                    for (int k = 0; k <= bb.Count() - 1; k++)
                                    {
                                        if (bb[k] == "")
                                        {
                                            bb[k] = "0";
                                        }
                                    }
                                    var count = Math.Min(aa.Length, bb.Length);
                                    //代表单位转换常量，如果存在就赋值用户定义的，不存在就是1，表示不用转换计算后的值
                                    decimal d = 1;
                                    if (inspectItems.CUNIT_CONVERSION_CONSTANT != null && inspectItems.CUNIT_CONVERSION_CONSTANT > 0)
                                    {
                                        d = Convert.ToDecimal(inspectItems.CUNIT_CONVERSION_CONSTANT);
                                    }
                                    for (int j = 0; j <= count - 1; j++)
                                    {
                                        decimal c = 0;
                                        if (inspectItems.CCOMPUTE_SYMBOL == "+")
                                        {

                                            c = (Convert.ToDecimal(aa[j]) + Convert.ToDecimal(bb[j])) * d;
                                        }
                                        else if (inspectItems.CCOMPUTE_SYMBOL == "-")
                                        {
                                            c = (Convert.ToDecimal(aa[j]) - Convert.ToDecimal(bb[j])) * d;
                                        }
                                        else if (inspectItems.CCOMPUTE_SYMBOL == "*")
                                        {
                                            c = (Convert.ToDecimal(aa[j]) * Convert.ToDecimal(bb[j])) * d;
                                        }
                                        else if (inspectItems.CCOMPUTE_SYMBOL == "/")
                                        {
                                            c = (Convert.ToDecimal(aa[j]) / Convert.ToDecimal(bb[j])) * d;
                                        }

                                        if (string.IsNullOrEmpty(inspectRecordItem.CINPUT_VALUE))
                                        {
                                            inspectRecordItem.CINPUT_VALUE = c.ToString();
                                        }
                                        else
                                        {
                                            inspectRecordItem.CINPUT_VALUE = inspectRecordItem.CINPUT_VALUE + ";" + c.ToString();
                                        }
                                        if (inspectItems.CIS_CHECK_RESULT == "Y")
                                        {
                                            if (inspectItems.CSTANDRAD_SOURCE == "ITEM_STANDARD_SOURCE")
                                            {
                                                var standard = standards.FirstOrDefault(x => x.CTEMP_ITEM_ID == inspectItems.CID);
                                                if (standard != null)
                                                {
                                                    if (standard.CTYPE < 2)
                                                    {
                                                        if (c < standard.CREAL_MIN_STANDARD && c > standard.CREAL_MAX_STANDARD)
                                                        {
                                                            inspectRecord.CRESULT = 2;//不合格
                                                            inspectItems.CRESULT = 0;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        decimal standardvalue = 0;
                                                        if (decimal.TryParse(standard.CSTANDARD, out standardvalue))
                                                        {
                                                            switch (standard.CCOMPARE_SYMBOL)
                                                            {
                                                                case "≥":
                                                                    if (c < standardvalue)
                                                                    {
                                                                        inspectRecord.CRESULT = 2;
                                                                        inspectItems.CRESULT = 0;
                                                                    }
                                                                    break;
                                                                case "≤":
                                                                    if (c > standardvalue)
                                                                    {
                                                                        inspectRecord.CRESULT = 2;
                                                                        inspectItems.CRESULT = 0;
                                                                    }
                                                                    break;
                                                                case "＞":
                                                                    if (c <= standardvalue)
                                                                    {
                                                                        inspectRecord.CRESULT = 2;
                                                                        inspectItems.CRESULT = 0;
                                                                    }
                                                                    break;
                                                                case "＜":
                                                                    if (c >= standardvalue)
                                                                    {
                                                                        inspectRecord.CRESULT = 2;
                                                                        inspectItems.CRESULT = 0;
                                                                    }
                                                                    break;
                                                                case "=":
                                                                    if (!(c == standardvalue))
                                                                    {
                                                                        inspectRecord.CRESULT = 2;
                                                                        inspectItems.CRESULT = 0;
                                                                    }
                                                                    break;
                                                                default:
                                                                    break;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        inspectRecordItem.CINPUT_VALUE = inspectItems.CINPUT_VALUE;
                    }
                    inspectRecordItem.CRESULT = inspectItems.CRESULT;
                    inspectRecordItem.CREMARK = inspectItems.CREMARK;
                    inspectRecordItem.CINSEPCT_WAY = 1;//1自检
                    inspectRecordItemList.Add(inspectRecordItem);
                }
                inspectRecordList.Add(inspectRecord);
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Insertable<TBL_QM_INSPECT_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd < 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_QM_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != obj.InspectItems.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验项目表新增失败，已回滚！";
                            return rst;
                        }
                        //存在送检项目  1:合格；2：不合格
                        if (inspectRecordList.Where(r => r.CSTATUS == 0 && r.CRESULT == 1).Any())
                        {
                            InspectRecordFacade inspectRecordFacade = new InspectRecordFacade(NDB);
                            var templateItemDatas = obj.InspectItems.Where(r => r.CIS_PHYSICS_LAB == "Y").ToList();
                            var insertPlRes = await inspectRecordFacade.InsertPlAsync(inspectRecordList, templateItemDatas, user);
                            if (!insertPlRes.Item1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = insertPlRes.Item2;
                                return rst;
                            }
                        }
                        rst.Success = true;
                        rst.Content = $"保存成功";
                        NDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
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
        /// 获取规则编码
        /// </summary>
        internal async Task<List<string>> GetCodeByRule(string RuleCode, int qty)
        {
            List<string> list = new List<string>();
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();
                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty };
                var rst = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst != null && rst.Data.Datas != null)
                {
                    for (int i = 0; i < qty; i++)
                    {
                        var code = rst.Data.Datas[i];
                        if (code != null)
                        {
                            list.Add(code);
                        }
                        else
                        {
                            list.Add(Guid.NewGuid().ToString().Replace("-", "") + qty);
                        }
                    }
                }
                else
                {
                    list = new List<string>();
                    for (int i = 0; i < qty; i++)
                    {
                        list.Add(Guid.NewGuid().ToString().Replace("-", "") + qty);
                    }
                }
            }
            catch (Exception ex)
            {
                list = new List<string>();
                for (int i = 0; i < qty; i++)
                {
                    list.Add(Guid.NewGuid().ToString().Replace("-", "") + qty);
                }
            }
            return list;
        }
    }
}
