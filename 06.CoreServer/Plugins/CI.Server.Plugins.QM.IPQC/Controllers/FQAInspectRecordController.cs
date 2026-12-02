using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.Common;
using CI.Server.Plugins.QM.IPQC.DTO;
using CI.Server.Plugins.QM.IPQC.Models;
using CI.Server.Plugins.QM.IPQC.Utils;
using Elasticsearch.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using NPOI.Util;
using SharpYaml;
using SqlSugar;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class FQAInspectRecordController : BaseRepository<TBL_QM_FQA_INSPECT_RECORD>
    {
        public FQAInspectRecordController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        
        /// <summary>
        /// 去掉字符串中的非数字
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string RemoveNotNumber(string key)
        {
            return System.Text.RegularExpressions.Regex.Replace(key, @"[^\d]*", "");
        }

        /// <summary>
        /// 通过模板Id获取项目
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="ItemNo"></param>
        /// <param name="processId"></param>
        /// <param name="CITEM_VERSION"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateItemById(long templateId, string ItemNo, long processId,string CITEM_VERSION)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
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
                if (process == null && processId>0)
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


                string processNo = process?.CPROCESS_NO;
                string filter =$" and CPROCESS_NO='{processNo}'";
                


				string sql = string.Format("select CPARAM_NO,CPARAM_VALUE,CUNIT_CODE from VW_MI_PROCESS_GENERAL where CITEM_NO='{0}' {1} and CCP_REV like '%{2}%'   and cparam_value is not null and cparam_value<>''",
								ItemNo, filter, CITEM_VERSION);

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
        /// 通过模板Id获取项目（特殊模板使用）
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetTemplateItemData(long templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] 
                {
                    JoinType.Left, a.CCHECK_CONTENT==b.CID
                })
                   .Where((a, b) => a.CTEMPLATE_ID == templateId)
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
        /// FQA检验保存数据（无LOT）
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveNoOrder(FQAInfoDTO obj)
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
                if (!await DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == user).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"员工账号[{user}]不存在，保存失败";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string shift = "白班";//白班
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";//晚班
                }

                int result = 0;//检验结果
                if (obj.InspectInfo.CRESULT == 0)
                {
                    if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                    {
                        result = 0;//不合格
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
                List<TBL_QM_FQA_INSPECT_RECORD> inspectRecordList = new List<TBL_QM_FQA_INSPECT_RECORD>();
                List<TBL_QM_FQA_INSPECT_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_FQA_INSPECT_RECORD_ITEM>();

                TBL_QM_FQA_INSPECT_RECORD inspectRecord = new TBL_QM_FQA_INSPECT_RECORD();
                inspectRecord.CUSER_CREATED = user;
                inspectRecord.CDATETIME_CREATED = dt;
                inspectRecord.CINSPECT_CODE = "";
                inspectRecord.CINSPECT_TYPE = 1;//1:通用模板 2：自定义模板
                inspectRecord.CTEMPLATE_ID = obj.InspectInfo.CTEMPLATE_ID;
                inspectRecord.CPROCESS_ID = obj.InspectInfo.CPROCESS_ID;
                inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
                inspectRecord.CSCAN_BARCODE ="";
                inspectRecord.CINSPECT_QTY = 0;//检查数量
                inspectRecord.CUSTOMER_CODE = "";
                inspectRecord.CITEM_NO = obj.InspectOrder.CITEM_NO;
                inspectRecord.CITEM_VERSION = "";
                inspectRecord.CITEM_ID = 0;
                inspectRecord.CINSPECT_TIME = dt;
                inspectRecord.CINSPECT_DATE = dt.Hour < 8 ? DateTime.Today.AddDays(-1) : DateTime.Today;
                inspectRecord.CINSPECT_USER_NAME = user;
                inspectRecord.CSHIFT = shift;
                inspectRecord.CCUSTOMER_NAME = "";
                var isok = obj.InspectItems.Any(r => string.Equals(r.CIS_PHYSICS_LAB, "Y"));
                inspectRecord.CRESULT = result;//检验结果

                //检验项目表
                foreach (var inspectItems in obj.InspectItems)
                {
                    TBL_QM_FQA_INSPECT_RECORD_ITEM inspectRecordItem = new TBL_QM_FQA_INSPECT_RECORD_ITEM();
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

                    //是否计算项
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
                                                //var standard = standards.FirstOrDefault(x => x.CTEMP_ITEM_ID == inspectItems.CID);
                                                //if (standard != null)
                                                //{
                                                //    if (standard.CTYPE < 2)
                                                //    {
                                                //        if (c < standard.CREAL_MIN_STANDARD && c > standard.CREAL_MAX_STANDARD)
                                                //        {
                                                //            inspectRecord.CRESULT = 2;//不合格
                                                //            inspectItems.CRESULT = 0;
                                                //        }
                                                //    }
                                                //    else
                                                //    {
                                                //        decimal standardvalue = 0;
                                                //        if (decimal.TryParse(standard.CSTANDARD, out standardvalue))
                                                //        {
                                                //            switch (standard.CCOMPARE_SYMBOL)
                                                //            {
                                                //                case "≥":
                                                //                    if (c < standardvalue)
                                                //                    {
                                                //                        inspectRecord.CRESULT = 2;
                                                //                        inspectItems.CRESULT = 0;
                                                //                    }
                                                //                    break;
                                                //                case "≤":
                                                //                    if (c > standardvalue)
                                                //                    {
                                                //                        inspectRecord.CRESULT = 2;
                                                //                        inspectItems.CRESULT = 0;
                                                //                    }
                                                //                    break;
                                                //                case "＞":
                                                //                    if (c <= standardvalue)
                                                //                    {
                                                //                        inspectRecord.CRESULT = 2;
                                                //                        inspectItems.CRESULT = 0;
                                                //                    }
                                                //                    break;
                                                //                case "＜":
                                                //                    if (c >= standardvalue)
                                                //                    {
                                                //                        inspectRecord.CRESULT = 2;
                                                //                        inspectItems.CRESULT = 0;
                                                //                    }
                                                //                    break;
                                                //                case "=":
                                                //                    if (!(c == standardvalue))
                                                //                    {
                                                //                        inspectRecord.CRESULT = 2;
                                                //                        inspectItems.CRESULT = 0;
                                                //                    }
                                                //                    break;
                                                //                default:
                                                //                    break;
                                                //            }
                                                //        }
                                                //    }
                                                //}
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
                        var hadd = await NDB.Insertable<TBL_QM_FQA_INSPECT_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd <1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_QM_FQA_INSPECT_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd <1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验项目表新增失败，已回滚！";
                            return rst;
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
        /// FQA检验保存数据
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
                if (obj.InspectInfo.CTEMPLATE_ID != 281524974280774 && obj.InspectInfo.CTEMPLATE_ID != 278256105144390)
                {
                    if (obj.InspectOrder == null || obj.InspectOrder.Count == 0)
                    {
                        rst.Success = false;
                        rst.Content = "工单不能为空，保存失败";
                        return rst;
                    }
                }
                
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.InspectInfo.CTEMPLATE_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                //if (!await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.InspectInfo.CPROCESS_ID).AnyAsync())
                //{
                //    rst.Success = false;
                //    rst.Content = "工序ID不存在，保存失败";
                //    return rst;
                //}
                if (!await DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == user).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"员工账号[{user}]不存在，保存失败";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
               
                string shift = "白班";//白班
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";//晚班
                }

                int result = 0;//检验结果
                if (obj.InspectInfo.CRESULT == 0)
                {
                    if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                    {
                        result = 0;//不合格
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
                List<TBL_QM_FQA_INSPECT_RECORD> inspectRecordList = new List<TBL_QM_FQA_INSPECT_RECORD>();
                List<TBL_QM_FQA_INSPECT_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_FQA_INSPECT_RECORD_ITEM>();

                for (int i = 0; i < obj.InspectOrder.Count; i++)
                {
					if (string.IsNullOrEmpty(obj.InspectOrder[i].CITEM_NO))
					{
						rst.Success = false;
						rst.Content = "扫描的工单号所属的产品编号不能为空";
						return rst;
					}

					TBL_QM_FQA_INSPECT_RECORD inspectRecord = new TBL_QM_FQA_INSPECT_RECORD();
                    
                    inspectRecord.CUSER_CREATED = user;
                    inspectRecord.CDATETIME_CREATED = dt;
                 
                    inspectRecord.CINSPECT_CODE = codeList[i];
                    inspectRecord.CINSPECT_TYPE = 1;//1:通用模板 2：自定义模板

					inspectRecord.CTEMPLATE_ID = obj.InspectInfo.CTEMPLATE_ID;
                    inspectRecord.CPROCESS_ID = obj.InspectInfo.CPROCESS_ID;
                    inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
                    
                    inspectRecord.CSCAN_BARCODE = obj.InspectOrder[i].CSCAN_BARCODE;
                    if (obj.InspectOrder[i].CINSPECT_QTY != null)
                    { 
                        inspectRecord.CINSPECT_QTY = obj.InspectOrder[i].CINSPECT_QTY.Value;//检查数量
                    }


                    inspectRecord.CUSTOMER_CODE = obj.InspectOrder[i].CUSTOMER_CODE;
                    inspectRecord.CITEM_NO = obj.InspectOrder[i].CITEM_NO;
                    inspectRecord.CITEM_VERSION = obj.InspectOrder[i].CITEM_VERSION;
                    inspectRecord.CITEM_ID = obj.InspectOrder[i].CITEM_ID;

                    inspectRecord.CINSPECT_TIME = dt;
                    inspectRecord.CINSPECT_DATE = dt.Hour < 8 ? DateTime.Today.AddDays(-1) : DateTime.Today;
                    inspectRecord.CINSPECT_USER_NAME = user;
                    inspectRecord.CSHIFT = shift;
                    inspectRecord.CCUSTOMER_NAME = "";

                    //是否存在有送检项目
                    var isok = obj.InspectItems.Any(r => string.Equals(r.CIS_PHYSICS_LAB, "Y"));
                    

                    inspectRecord.CRESULT = result;//检验结果

                    var standards = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().Where(x => x.CITEM_ID == obj.InspectOrder[i].CITEM_ID && x.CPROCESS_ID == inspectRecord.CPROCESS_ID && x.CTEMP_ID == inspectRecord.CTEMPLATE_ID).ToListAsync();

                    //检验项目表
                    foreach (var inspectItems in obj.InspectItems)
                    {
                        TBL_QM_FQA_INSPECT_RECORD_ITEM inspectRecordItem = new TBL_QM_FQA_INSPECT_RECORD_ITEM();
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
                        var hadd = await NDB.Insertable<TBL_QM_FQA_INSPECT_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd != obj.InspectOrder.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_QM_FQA_INSPECT_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != (obj.InspectOrder.Count * obj.InspectItems.Count))
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验项目表新增失败，已回滚！";
                            return rst;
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
        /// FQA修改获取数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="process"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetLogData(string condition,string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize, long? templateId = null)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD, 
                    TBL_BD_ITEM, 
                    TBL_BD_PROCESS, 
                    view_UserInfo, 
                    TBL_MO
                    >((a, b, c, d, e) => new object[] 
                    {
                        JoinType.Left,  a.CITEM_ID==b.CID,
                        JoinType.Left,  a.CPROCESS_ID==c.CID,
                        JoinType.Left,  a.CINSPECT_USER_NAME==d.UserID,
                        JoinType.Left,a.CSCAN_BARCODE==e.CORDER_NO 
                    })
                .WhereIF((condition != ""), (a, b, c, d, e) => (SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .WhereIF(templateId!=null && templateId !=0, (a, b, c, d, e) => a.CTEMPLATE_ID== templateId)
                .WhereIF((process != ""), (a, b, c, d, e) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d, e) => a.CSTATE == "A" && a.CINSPECT_TYPE == 1 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d, e) => new TBL_QM_FQA_INSPECT_RECORD
                {
                    CID = a.CID,
                    CITEM_NO = SqlFunc.IIF(SqlFunc.IsNullOrEmpty(b.CITEM_NO),a.CITEM_NO, b.CITEM_NO),
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.UserName,
                    CUSER_ID=d.UserID,
                    CINSPECT_TIME = a.CINSPECT_TIME,
                    CSTATUS = a.CSTATUS,
                    CMO_LOT=a.CSCAN_BARCODE,
                    CUST_CODE = e.CUST_CODE,
                    CRESULT=a.CRESULT,
                    CRE_CHK_RESULT =a.CRE_CHK_RESULT//FQA用检验结果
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
        /// FQA检验记录修改
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateFQAData(WS_OBJ obj)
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
                TBL_QM_FQA_INSPECT_RECORD inspectRecord = DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD>().Where(x => x.CID == obj.InspectInfo.CID).First();
                if (inspectRecord == null)
                {
                    rst.Success = false;
                    rst.Content = $"检验记录Id{obj.InspectInfo.CID}在MES系统不存在";
                    return rst;
                }
                //查找模板
                TBL_NP_TEMPLATE tBL = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(n => n.CID == inspectRecord.CTEMPLATE_ID).FirstAsync();
                #endregion
                DateTime dt = DateTime.Now;
                string user = obj.InspectInfo.CUSER_CREATED;
                string shift = "白班";
                if (dt.Hour > 19 || dt.Hour<8)
                {
                    shift = "晚班";
                }
                int result = 0;//检验结果

                if (obj.InspectInfo.CRESULT == 0)
                {
                    if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                    {
                        result = 0;//不合格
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

                List<TBL_QM_FQA_INSPECT_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_FQA_INSPECT_RECORD_ITEM>();
                inspectRecord.CID= obj.InspectInfo.CID;
                inspectRecord.CUSER_MODIFIED = user;
                inspectRecord.CDATETIME_MODIFIED = dt;
                inspectRecord.CREMARK = obj.InspectInfo.CREMARK;              
				inspectRecord.CINSPECT_USER_NAME = user;
                inspectRecord.CSHIFT = shift;
                inspectRecord.CSTATUS = 1;//已检验待审核
                inspectRecord.CRESULT = result;//检验结果
                if (inspectRecord.CTEMPLATE_ID == 281050171867206 || tBL.CTEMPLATE_TYPE_ID == 6)//微切片模板或者理化室类型的模板
                {
                    inspectRecord.CAPPLICATION_STATUS = 1;//实验室完成检验
                }
                //检验项目表
                foreach (var inspectItems in obj.InspectItems)
                {
					TBL_QM_FQA_INSPECT_RECORD_ITEM inspectRecordItem = new TBL_QM_FQA_INSPECT_RECORD_ITEM();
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
                        var hadd = await NDB.Updateable<TBL_QM_FQA_INSPECT_RECORD>(inspectRecord).ExecuteCommandAsync();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "检验主表更新失败，已回滚！";
                            return rst;
                        }
                        await NDB.Deleteable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(x => x.CINSPECTION_RECORD_ID == inspectRecord.CID).ExecuteCommandAsync();
                        var dadd = await NDB.Insertable<TBL_QM_FQA_INSPECT_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != obj.InspectItems.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "检验项目表更新失败，已回滚！";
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
                TBL_QM_FQA_INSPECT_RECORD model = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD>().FirstAsync(x => x.CID == cid);
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "删除失败，请刷新后重试！";
                    return rst;
                }
                if (model.CSTATUS == 2)
                {
                    rst.Success = false;
                    rst.Content = "检验记录已经审核，不能删除";
                    return rst;
                }
                model.CSTATE = "D";
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                int delCount = await DBProvider.MainDB.Updateable<TBL_QM_FQA_INSPECT_RECORD>(model).ExecuteCommandAsync();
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
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD, TBL_QM_INSPECTION_RECORD_ITEM, TBL_BD_ITEM, TBL_NP_TEMPLATE_ITEM>((a, b, c, n) => new object[] {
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
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD, TBL_QM_INSPECTION_RECORD_ITEM, TBL_NP_TEMPLATE_ITEM>((a, b, n) => new object[] {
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

        /// <summary>
        /// 检验记录报表
        /// </summary>
        /// <param name="templateId">模板ID</param>
        /// <param name="cmoLot">流程卡号</param>
        /// <param name="orderNo">产品型号</param>
        /// <param name="itemNo">工单</param>
        /// <param name="cshift">班次</param>
        /// <param name="startDt">开始日期</param>
        /// <param name="endDt">结束日期</param>
        /// <param name="CRESULT">检验结果</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">输出参数，返回总记录数</param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetReport(string templateId, string cmoLot, string orderNo, string itemNo, string cshift,
            DateTime startDt, DateTime endDt, long CRESULT, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@templateId", templateId);//模板ID
                var p2 = new SugarParameter("@cmoLot", cmoLot);//流程卡号
                var p3 = new SugarParameter("@itemNo", itemNo);//产品型号
                var p4 = new SugarParameter("@orderNo", orderNo);//工单
                var p5 = new SugarParameter("@cshift", cshift);//班次
                var p6 = new SugarParameter("@startDt", startDt);//开始日期
                var p7 = new SugarParameter("@endDt", endDt);//结束日期
                var p7_1 = new SugarParameter("@CRESULT", CRESULT);//检验结果
                var p8 = new SugarParameter("@pageIndex", pageIndex);// 页码
                var p9 = new SugarParameter("@pageSize", pageSize);//每页大小
                var p10 = new SugarParameter("@totalCount", 0, true);//输出参数，返回总记录数
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_FQA_REPORT", p1, p2, p3, p4, p5, p6, p7, p7_1, p8, p9, p10);//返回dt

                if (p10.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p10.Value);
                }

                //将检验日期和检验时间放到送检时间后  时间：2024-8-26
                if (datas != null && datas.Rows.Count > 0 && datas.Columns.Contains("送检时间"))
                {
                    int index = datas.Columns["送检时间"].Ordinal;

                    datas.Columns["检验日期"].SetOrdinal(index);
                    datas.Columns["检验时间"].SetOrdinal(index + 2);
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
        /// FQA检验记录查询
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="orderNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="cshift"></param>
        /// <param name="cmoLot"></param>
        /// <param name="templateId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="CRESULT"></param>
        /// <param name="model">版型</param>
        /// <param name="checkType">检验类型</param>
        /// <param name="surfaceTreatment">表面处理</param>
        /// <param name="processid">工序</param>
        /// <param name="examinStatus"></param>
        /// <param name="CREMARK"></param>
        /// <param name="CUST_CODE"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFQAPageData(
            long typeId, 
            string orderNo, 
            string itemNo, 
            string cshift,
            string cmoLot,
            long templateId, 
            string startTime, 
            string endTime, 
            int pageIndex, 
            int pageSize, 
            long CRESULT,
            string model,
            string checkType,
            string surfaceTreatment,
            long processid = 0, 
            int examinStatus = 0,
            string CREMARK="",
            string CUST_CODE="")
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<long> ids =new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                bool handCheck = false;//是否传递子项检验条件
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                RefAsync<int> totalCount = 0;
                
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD, 
                    TBL_BD_PROCESS, 
                    TBL_BD_ITEM,
                    VM_ALL_USER, 
                    //TBL_SYS_USER,
                    TBL_NP_TEMPLATE, 
                    TBL_MO
                    //TBL_QM_FQA_INSPECT_RECORD_ITEM
                    >((a, b, c, d,  f, g) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        //JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID == f.CID,
                        JoinType.Left,a.CSCAN_BARCODE == g.CORDER_NO,
                        //JoinType.Left,a.CID==h.CINSPECTION_RECORD_ID
                    })
                    .Where(a => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processid != 0, a => a.CPROCESS_ID == processid)
                    .WhereIF(examinStatus > 0, a => a.CSTATUS == examinStatus)
                    .WhereIF(templateId != 0, (a, b, c, d, f) => f.CID == templateId && f.CTEMPLATE_TYPE_ID == 11)//11是FQC记录
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d,  f) => c.CITEM_NO.Contains(itemNo))
                    //.WhereIF(cmoLot != "", (a, b, c, d,  f) => (SqlFunc.IsNull(a.CSCAN_BARCODE, "")).Contains(cmoLot))
                    .WhereIF(CRESULT == 2, a =>a.CRESULT!=1)
                    .WhereIF(CRESULT == 1, a => a.CRESULT == 1)
                    .WhereIF(!string.IsNullOrWhiteSpace(CREMARK), a => a.CREMARK.Contains(CREMARK))
                    .WhereIF(!string.IsNullOrWhiteSpace(CUST_CODE), (a, b, c, d, f, g) => SqlFunc.IsNull(a.CUSTOMER_CODE, g.CUST_CODE).Contains(CUST_CODE))
                    //.WhereIF(handCheck, a=> ids.Contains(a.CID))
                    .OrderBy((a, b, c, d,  f) => a.CINSPECT_TIME, OrderByType.Desc)
                    .Select((a, b, c, d,f, g) => new TBL_QM_FQA_INSPECT_RECORD
                    {
                        CID=a.CID,
                        CINSPECT_TYPE=a.CINSPECT_TYPE,//1:通用模板 2：自定义模板
                        CINSPECT_CODE= a.CINSPECT_CODE,
                        CSCAN_BARCODE= a.CSCAN_BARCODE,//工单号
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, g.CUST_CODE),//客户编号
                        CCUSTOMER_NAME=a.CCUSTOMER_NAME,//客户名称
                        CSHIFT= a.CSHIFT,// 班次
                        CINSPECT_QTY=a.CINSPECT_QTY,//抽检数量(只对FQA抽检有用)
                        CBATCH_QTY=a.CBATCH_QTY,//批量数
                        CINSPECT_TIME=a.CINSPECT_TIME,//抽检时间
                        CINSPECT_DATE= a.CINSPECT_DATE,//检验日期
                        CRESULT=a.CRESULT,//1:ACC 2:REJ
                        CRE_CHK_RESULT=a.CRE_CHK_RESULT,//返检结果 1:ACC 2:REJ（只对FAQ抽检有用）
                        CCONF_GROUP_LEADER= a.CCONF_GROUP_LEADER,//组长姓名
                        CCONF_GROUP_LEADER_TIME= a.CCONF_GROUP_LEADER_TIME,//组长确认时间
                        CCONF_GROUP_LEADER_CONTENT=a.CCONF_GROUP_LEADER_CONTENT,//组长确认内容
                        CCONF_PRODUCT=a.CCONF_PRODUCT,//生产确认部门
                        CCONF_PRODUCT_TIME= a.CCONF_PRODUCT_TIME,//生产确认时间
                        CCONF_PRODUCT_CONTENT= a.CCONF_PRODUCT_CONTENT,//生产确认内容
                        CCONF_DIRECTOR= a.CCONF_DIRECTOR,//主管确认
                        CCONF_DIRECTOR_TIME=a.CCONF_DIRECTOR_TIME,//主管确认时间
                        CCONF_DIRECTOR_CONTENT=a.CCONF_DIRECTOR_CONTENT,//主管确认内容
                        CITEM_VERSION=a.CITEM_VERSION,//版本号
                        CREMARK=a.CREMARK,//备注
                        CSTATUS= a.CSTATUS,// 0：不需要审核 1:待审核 2：已审核
                        CPROCESS_NAME = b.CPROCESS_NAME,//工序
                        CITEM_NO = SqlFunc.IsNullOrEmpty(c.CITEM_NO) ? a.CITEM_NO : c.CITEM_NO,//产品型号
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        //CTEMPLATE_ITEM_NAME= SqlFunc.IIF(h.CTEMPLATE_ITEM_NAME== "返检判定", h.CINPUT_VALUE, "/"),
                        CINSPECT_USER_NAME=a.CINSPECT_USER_NAME,//检验人姓名
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,//模板名称
                        CAPPLICATION_STATUS= a.CAPPLICATION_STATUS,//微切片检验状态
                        JUDGE="/",
                        DEFECT_AND_QUANTITY="/"
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    //handCheck = true;

                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
                        .Where(it => it.CSTATE == "A" && it.CDATETIME_CREATED >= dts && it.CDATETIME_CREATED <= dte)
                        .Where(it => types.Contains(it.CTEMPLATE_ITEM_NAME))
                        .Where(it => it.CINPUT_VALUE != "")
                        .Select(it => new {
                            it.CINSPECTION_RECORD_ID,
                            it.CTEMPLATE_ITEM_NAME,
                            it.CINPUT_VALUE
                        }).ToListAsync();

                    // 处理
                    var query = queryList
                        .Where(a =>
                            // 处理 板型 条件
                            (model.IsNullOrEmpty() || queryList
                                .Where(b => b.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && b.CINPUT_VALUE == model)
                                .Any())
                            &&
                            // 处理 检验类型 条件
                            (checkType.IsNullOrEmpty() || queryList
                                .Where(c => c.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && c.CINPUT_VALUE == checkType)
                                .Any())
                            &&
                            // 处理 表面处理 条件
                            (surfaceTreatment.IsNullOrEmpty() || queryList
                                .Where(d => d.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && d.CINPUT_VALUE == surfaceTreatment)
                                .Any())
                        )
                        .Select(a => a.CINSPECTION_RECORD_ID)
                        .Distinct();
                    foreach (var item in query)
                    {
                        ids.Add((long)item);
                    }

                    datas = datas.Where(n => ids.Contains(n.CID)).ToList();
                }




                for (global::System.Int32 i = 0; i < datas.Count; i++)
                {
                    long id = datas[i].CID;
                    //返检判定
                    var items1 = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(n => n.CINSPECTION_RECORD_ID == id && n.CTEMPLATE_ITEM_NAME == "返检判定").FirstAsync();
                    //缺陷名称及数量
                    var items2 = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(n => n.CINSPECTION_RECORD_ID == id && n.CTEMPLATE_ITEM_NAME.Contains("缺陷")).FirstAsync();
                    if (items1 != null)
                    {
                        datas[i].JUDGE = items1.CINPUT_VALUE.IsNullOrEmpty() ? "/" : items1.CINPUT_VALUE;
                    }
                    if (items2 != null)
                    {
                        datas[i].DEFECT_AND_QUANTITY = items2.CINPUT_VALUE.IsNullOrEmpty() ? "/" : items2.CINPUT_VALUE;
                    }
                }
                //List<long> idList = datas.Select(n => n.CID).ToList();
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
        /// FQA检验记录查询(信息中心)
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFQARecordForInfoCenter(string condition)
        {
            FunctionResult rst = new FunctionResult();

            string orderInfo = GetOrderInfoNo(condition);

            if (!string.IsNullOrEmpty(orderInfo))
            {
                condition = orderInfo;
            }

            if (string.IsNullOrWhiteSpace(condition))
            {
                rst.Content = $"流程卡号不能为空";
                rst.Success = false;
                return rst;
            }

            try
            {
                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                bool handCheck = false;//是否传递子项检验条件                

                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    VM_ALL_USER,
                    //TBL_SYS_USER,
                    TBL_NP_TEMPLATE,
                    TBL_MO
                    //TBL_QM_FQA_INSPECT_RECORD_ITEM
                    >((a, b, c, d, f, g) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        //JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID == f.CID,
                        JoinType.Left,a.CSCAN_BARCODE == g.CORDER_NO,
                        //JoinType.Left,a.CID==h.CINSPECTION_RECORD_ID
                    })
                    .Where(a => a.CSTATE == "A")
                    .WhereIF(condition != "", a => a.CSCAN_BARCODE.Contains(condition))
                    .OrderBy((a, b, c, d, f) => a.CINSPECT_TIME, OrderByType.Desc)
                    .Select((a, b, c, d, f, g) => new TBL_QM_FQA_INSPECT_RECORD
                    {
                        CID = a.CID,
                        CINSPECT_TYPE = a.CINSPECT_TYPE,//1:通用模板 2：自定义模板
                        CINSPECT_CODE = a.CINSPECT_CODE,
                        CSCAN_BARCODE = a.CSCAN_BARCODE,//工单号
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, g.CUST_CODE),//客户编号
                        CCUSTOMER_NAME = a.CCUSTOMER_NAME,//客户名称
                        CSHIFT = a.CSHIFT,// 班次
                        CINSPECT_QTY = a.CINSPECT_QTY,//抽检数量(只对FQA抽检有用)
                        CBATCH_QTY = a.CBATCH_QTY,//批量数
                        CINSPECT_TIME = a.CINSPECT_TIME,//抽检时间
                        CINSPECT_DATE = a.CINSPECT_DATE,//检验日期
                        CRESULT = a.CRESULT,//1:ACC 2:REJ
                        CRE_CHK_RESULT = a.CRE_CHK_RESULT,//返检结果 1:ACC 2:REJ（只对FAQ抽检有用）
                        CCONF_GROUP_LEADER = a.CCONF_GROUP_LEADER,//组长姓名
                        CCONF_GROUP_LEADER_TIME = a.CCONF_GROUP_LEADER_TIME,//组长确认时间
                        CCONF_GROUP_LEADER_CONTENT = a.CCONF_GROUP_LEADER_CONTENT,//组长确认内容
                        CCONF_PRODUCT = a.CCONF_PRODUCT,//生产确认部门
                        CCONF_PRODUCT_TIME = a.CCONF_PRODUCT_TIME,//生产确认时间
                        CCONF_PRODUCT_CONTENT = a.CCONF_PRODUCT_CONTENT,//生产确认内容
                        CCONF_DIRECTOR = a.CCONF_DIRECTOR,//主管确认
                        CCONF_DIRECTOR_TIME = a.CCONF_DIRECTOR_TIME,//主管确认时间
                        CCONF_DIRECTOR_CONTENT = a.CCONF_DIRECTOR_CONTENT,//主管确认内容
                        CITEM_VERSION = a.CITEM_VERSION,//版本号
                        CREMARK = a.CREMARK,//备注
                        CSTATUS = a.CSTATUS,// 0：不需要审核 1:待审核 2：已审核
                        CPROCESS_NAME = b.CPROCESS_NAME,//工序
                        CITEM_NO = SqlFunc.IsNullOrEmpty(c.CITEM_NO) ? a.CITEM_NO : c.CITEM_NO,//产品型号
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        //CTEMPLATE_ITEM_NAME= SqlFunc.IIF(h.CTEMPLATE_ITEM_NAME== "返检判定", h.CINPUT_VALUE, "/"),
                        CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,//检验人姓名
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,//模板名称
                        CAPPLICATION_STATUS = a.CAPPLICATION_STATUS,//微切片检验状态
                        JUDGE = "/",
                        DEFECT_AND_QUANTITY = "/"
                    }).ToListAsync();

                for (global::System.Int32 i = 0; i < datas.Count; i++)
                {
                    long id = datas[i].CID;
                    //返检判定
                    var items1 = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(n => n.CINSPECTION_RECORD_ID == id && n.CTEMPLATE_ITEM_NAME == "返检判定").FirstAsync();
                    //缺陷名称及数量
                    var items2 = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(n => n.CINSPECTION_RECORD_ID == id && n.CTEMPLATE_ITEM_NAME.Contains("缺陷")).FirstAsync();
                    if (items1 != null)
                    {
                        datas[i].JUDGE = items1.CINPUT_VALUE.IsNullOrEmpty() ? "/" : items1.CINPUT_VALUE;
                    }
                    if (items2 != null)
                    {
                        datas[i].DEFECT_AND_QUANTITY = items2.CINPUT_VALUE.IsNullOrEmpty() ? "/" : items2.CINPUT_VALUE;
                    }
                }
                //List<long> idList = datas.Select(n => n.CID).ToList();
                rst.TotalRows = datas.Count;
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
        /// 根据条件逐级查询 工单、PNL表、SET表 对应的工单号
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public string GetOrderInfoNo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            string OrderNo = "";
            var moInfo = DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(a => a.CSTATE == "A" && (a.CMO_LOT == condition || a.CORDER_NO == condition)).First();

            if (moInfo == null)//如果工单为空 则查PNL表
            {

                var moInfo2 = DBProvider.MainDB.Queryable<TBL_SFC_PCB_PNL>().Where(a => a.CSCAN_BARCODE == condition).First();
                if (moInfo2 != null)
                {
                    OrderNo = moInfo2.CORDER_NO;
                }
                else//如果PNL为空 则查SET码
                {
                    var moInfo3 = DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().Where(a => a.CBARCODE == condition).First();
                    if (moInfo3 != null)
                    {
                        OrderNo = moInfo3.CLOT_ID;
                    }
                    else
                    {
                        OrderNo = "";
                    }
                }
            }
            else
            {
                OrderNo = moInfo.CORDER_NO;

            }




            return OrderNo;


        }

        /// <summary>
        /// FQA检验项目详情
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetInspectItem(long inspectId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD_ITEM,
                    TBL_NP_TEMPLATE_ITEM, 
                    TBL_BD_REGEX>((a, b, c) => new object[] 
                    {
                        JoinType.Left, a.CTEMPLATE_ITEM_CODE==b.CTEMPLATE_ITEM_CODE,
                        JoinType.Left, b.CCHECK_CONTENT==c.CID
                    })
                    .Where((a, b, c) => a.CINSPECTION_RECORD_ID == inspectId)
                    .Select((a, b, c) => new TBL_QM_FQA_INSPECT_RECORD_ITEM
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
                        CRESULT = a.CINPUT_VALUE == "REJ" ? 2 : a.CRESULT,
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
                        CCOLOR = "",
                        CINPUT_COUNT=b.CINPUT_COUNT,
                        CIS_PHYSICS_LAB=b.CIS_PHYSICS_LAB
                    }).OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToListAsync();

                var datas1 = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD, 
                    TBL_BD_ITEM_INSPECTION_STANDARD
                    >((a, b) => new object[] 
                    { 
                        JoinType.Inner, a.CTEMPLATE_ID == b.CTEMP_ID && a.CITEM_ID == b.CITEM_ID && a.CPROCESS_ID == b.CPROCESS_ID 
                    })
                    .Where((a, b) => a.CID == inspectId)
                    .Select((a, b) => new TBL_BD_ITEM_INSPECTION_STANDARD 
                    { 
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID) 
                    }).ToListAsync();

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
        /// 微切片报告编辑获取详情（已审核的不可编辑）
        /// </summary>
        /// <param name="inspectId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInspectEditItem(long inspectId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var verify = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD>().Where(n => n.CID == inspectId).FirstAsync();
                if (verify==null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该条数据，请刷新重试";
                    return rst;
                }
                if (verify.CTEMPLATE_ID == 281050171867206 && verify.CSTATUS == 2)
                {
                    rst.Success = false;
                    rst.Content = "该微切片数据已审核，不可进行编辑";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD_ITEM,
                    TBL_NP_TEMPLATE_ITEM,
                    TBL_BD_REGEX>((a, b, c) => new object[]
                    {
                        JoinType.Left, a.CTEMPLATE_ITEM_CODE==b.CTEMPLATE_ITEM_CODE ,
                        JoinType.Left, b.CCHECK_CONTENT==c.CID
                    })
                    .Where((a, b, c) => a.CINSPECTION_RECORD_ID == inspectId)
                    .Select((a, b, c) => new TBL_QM_FQA_INSPECT_RECORD_ITEM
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
                        CINPUT_VALUE = SqlFunc.IIF(a.CINPUT_VALUE == "" || a.CINPUT_VALUE == null, "", SqlFunc.ToString(a.CINPUT_VALUE)),
                        CRESULT = a.CINPUT_VALUE == "REJ" ? 2 : a.CRESULT,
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
                        CALARM_MAX_VALUE_NAME = SqlFunc.IIF(a.CALARM_MAX_VALUE == 0 || a.CALARM_MAX_VALUE == null, "", SqlFunc.ToString(a.CALARM_MAX_VALUE)),
                        CSTANDARD_MAX_VALUE_NAME = SqlFunc.IIF(a.CSTANDARD_MAX_VALUE == 0 || a.CSTANDARD_MAX_VALUE == null, "", SqlFunc.ToString(a.CSTANDARD_MAX_VALUE)),
                        CALARM_MIN_VALUE_NAME = SqlFunc.IIF(a.CALARM_MIN_VALUE == 0 || a.CALARM_MIN_VALUE == null, "", SqlFunc.ToString(a.CALARM_MIN_VALUE)),
                        CSTANDARD_MIN_VALUE_NAME = SqlFunc.IIF(a.CSTANDARD_MIN_VALUE == 0 || a.CSTANDARD_MIN_VALUE == null, "", SqlFunc.ToString(a.CSTANDARD_MIN_VALUE)),
                        CCOLOR = "",
                        CINPUT_COUNT = b.CINPUT_COUNT
                    }).OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToListAsync();

                var datas1 = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_ITEM_INSPECTION_STANDARD
                    >((a, b) => new object[]
                    {
                        JoinType.Inner, a.CTEMPLATE_ID == b.CTEMP_ID && a.CITEM_ID == b.CITEM_ID && a.CPROCESS_ID == b.CPROCESS_ID
                    })
                    .Where((a, b) => a.CID == inspectId)
                    .Select((a, b) => new TBL_BD_ITEM_INSPECTION_STANDARD
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToListAsync();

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
                                    item.CALARM_MIN_VALUE_NAME = "";
                                    item.CSTANDARD_MIN_VALUE_NAME = "";
                                }
                                if (data1.CCOMPARE_SYMBOL == "＜" || data1.CCOMPARE_SYMBOL == "≤")
                                {
                                    item.CSTANDARD_MAX_VALUE_NAME = "";
                                    item.CALARM_MAX_VALUE_NAME = "";
                                    item.CSTANDARD_MIN_VALUE = 0;
                                    item.CALARM_MIN_VALUE = 0;
                                    item.CALARM_MIN_VALUE_NAME = "";
                                    item.CSTANDARD_MIN_VALUE_NAME = "";
                                }
                            }
                            else
                            {
                                item.CALARM_MAX_VALUE_NAME = (data1.CMAX_WARN == 0 || data1.CMAX_WARN == null) ? "" : data1.CMAX_WARN.ToString();
                                item.CSTANDARD_MAX_VALUE_NAME = (data1.CMAX_STANDARD == 0 || data1.CMAX_STANDARD == null) ? "" : data1.CMAX_STANDARD.ToString();
                                item.CALARM_MIN_VALUE_NAME = (data1.CMIN_WARN == 0 || data1.CMIN_WARN == null) ? "" : data1.CMIN_WARN.ToString();
                                item.CSTANDARD_MIN_VALUE_NAME = (data1.CMIN_STANDARD == 0 || data1.CMIN_STANDARD == null) ? "" : data1.CMIN_STANDARD.ToString();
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
        /// FQA审核列表:只获取待审核状态数据
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetAuditData(long typeId, long templateId, string orderNo, string itemNo, long? processId, string startTime, string endTime, int pageIndex, int pageSize, string auditUserType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                if (processId == null)
                    processId = 0;
                if (auditUserType=="1")//从生产部审核开始
                {
                    var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    view_UserInfo,
                    TBL_NP_TEMPLATE
                    >((a, b, c, d, e) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        //JoinType.Left, a.CINSPECT_USER_NAME == d.UserID,
                        JoinType.Left, a.CINSPECT_USER_NAME==d.UserID,
                        JoinType.Left, a.CTEMPLATE_ID==e.CID
                    })
                    .Where(a => a.CSTATUS == 1 && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte && string.IsNullOrEmpty( a.CCONF_PRODUCT))//1待审核,2已审核
                    .Where((a, b, c, d, e) => e.CINSTANCE_ID == auditUserType)//审核开始用户角色：1生产部审核，2组长/主管审核
                    .WhereIF(typeId != 0, (a, b, c, d, e) => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processId != 0, (a, b, c, d, e) => a.CPROCESS_ID == processId)
                    .WhereIF(templateId != 0, (a, b, c, d, e) => e.CID == templateId && e.CTEMPLATE_TYPE_ID == 11)//FQA
                    .WhereIF(orderNo != "", (a, b, c, d, e) => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, e) => c.CITEM_NO.Contains(itemNo) || a.CITEM_NO.Contains(itemNo))
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Asc)
                    .Select((a, b, c, d, e) => new TBL_QM_FQA_INSPECT_RECORD
                    {
                        CID =a.CID,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CRESULT = a.CRESULT,
                        CITEM_NO = SqlFunc.IsNullOrEmpty(c.CITEM_NO) ? a.CITEM_NO : c.CITEM_NO,//产品型号
                        CDISPLAY_NAME = d.UserName,//检验人姓名
                        CSCAN_BARCODE=a.CSCAN_BARCODE,
                        CINSPECT_TIME = a.CINSPECT_TIME,
                        CINSPECT_DATE = a.CINSPECT_DATE,
                        //CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,
                        CTEMPLATE_NAME = e.CTEMPLATE_NAME
                    })
                    
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                    return rst;
                }
                else if (auditUserType == "2")//组长
                {
                    var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    view_UserInfo,
                    TBL_NP_TEMPLATE
                    >((a, b, c, d, e) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        //JoinType.Left, a.CINSPECT_USER_NAME == d.UserID,
                        JoinType.Left, a.CINSPECT_USER_NAME==d.UserID,
                        JoinType.Left, a.CTEMPLATE_ID==e.CID
                    })
                    .Where((a, b, c, d, e) => e.CINSTANCE_ID == auditUserType || !string.IsNullOrEmpty(a.CCONF_PRODUCT))//审核开始用户角色：1生产部审核，2组长/主管审核
                    .Where((a, b, c, d, e) => a.CSTATUS == 1 && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte && string.IsNullOrEmpty(a.CCONF_GROUP_LEADER))//1待审核,2已审核
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(templateId != 0, (a, b, c, d, e) => e.CID == templateId && e.CTEMPLATE_TYPE_ID == 11)//FQA
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                     .WhereIF(itemNo != "", (a, b, c, d, e) => c.CITEM_NO.Contains(itemNo) || a.CITEM_NO.Contains(itemNo))
                    .Select((a, b, c, d, e) => new TBL_QM_FQA_INSPECT_RECORD
                    {
                        CID = a.CID,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CRESULT = a.CRESULT,
                        CITEM_NO = SqlFunc.IsNullOrEmpty(c.CITEM_NO) ? a.CITEM_NO : c.CITEM_NO,//产品型号
                        CSCAN_BARCODE = a.CSCAN_BARCODE,
                        CINSPECT_TIME=a.CINSPECT_TIME,
                        CINSPECT_DATE = a.CINSPECT_DATE,
                        //CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,//检验人姓名
                        CDISPLAY_NAME = d.UserName,//检验人姓名
                        CTEMPLATE_NAME = e.CTEMPLATE_NAME
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Asc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                    return rst;
                }
                else if (auditUserType == "3")
                {
                    var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    view_UserInfo,
                    TBL_NP_TEMPLATE
                    >((a, b, c, d, e) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        //JoinType.Left, a.CINSPECT_USER_NAME == d.UserID,
                        JoinType.Left, a.CINSPECT_USER_NAME==d.UserID,
                        JoinType.Left, a.CTEMPLATE_ID==e.CID
                    })
                     .Where((a, b, c, d, e) => (e.CINSTANCE_ID !="0" && !string.IsNullOrEmpty(a.CCONF_GROUP_LEADER))|| e.CINSTANCE_ID== auditUserType)
                    .Where((a, b, c, d, e) => a.CSTATUS == 1 && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte )//1待审核,2已审核
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(templateId != 0, (a, b, c, d, e) => e.CID == templateId && e.CTEMPLATE_TYPE_ID == 11)//FQA
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                     .WhereIF(itemNo != "", (a, b, c, d, e) => c.CITEM_NO.Contains(itemNo) || a.CITEM_NO.Contains(itemNo))
                    .Select((a, b, c, d, e) => new TBL_QM_FQA_INSPECT_RECORD
                    {
                        CID =a.CID,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CRESULT = a.CRESULT,
                        CITEM_NO = SqlFunc.IsNullOrEmpty(c.CITEM_NO) ? a.CITEM_NO : c.CITEM_NO,//产品型号
                        CSCAN_BARCODE = a.CSCAN_BARCODE,
                        CINSPECT_TIME = a.CINSPECT_TIME,
                        CINSPECT_DATE=a.CINSPECT_DATE,
                        //CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,//检验人姓名
                        CDISPLAY_NAME = d.UserName,//检验人姓名
                        CTEMPLATE_NAME = e.CTEMPLATE_NAME
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Asc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                    return rst;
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
        /// FQA检验记录审核
        /// </summary>
        /// <param name="list">记录列表</param>
        [HttpPost]
        public async Task<FunctionResult> SaveAudit(List<TBL_QM_FQA_INSPECT_RECORD> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = "请先勾选需要审核的记录";
                    rst.Success = false;
                    return rst;
                }
                int okCount = 0;
                int ngCount = 0;
                string msg = "";


                if (string.IsNullOrEmpty(CurrentUserName) || CurrentUserName == "undefined")
                {
                    rst.Content = "请先登录";
                    rst.Success = false;
                    return rst;
                }
                foreach (var obj in list)
                {
                    TBL_QM_FQA_INSPECT_RECORD model = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD>().Where(a => a.CID == obj.CID).FirstAsync();
                    
                    if (model == null)
                    {
                        msg = "检验记录数据查询失败";
                        ngCount++;
                        continue;
                    }
                    if (model.CSTATUS == 2 || model.CSTATUS == 3)
                    {
                        msg = $"检验单号{model.CINSPECT_CODE}已审核，不需要重新审核";
                        ngCount++;
                        continue;
                    }
                    string user = CurrentUserName;
                    DateTime dt = DateTime.Now;
                    //判断：1生产部审核，2组长审核，3主管审核
                    if (obj.CINSTANCE_ID=="1")//生产部审核
                    {
                        model.CCONF_PRODUCT = obj.CDISPLAY_NAME;
                        model.CCONF_PRODUCT_TIME = dt;
                        model.CCONF_PRODUCT_CONTENT = obj.CCHECK_REMARK;
                    }else if (obj.CINSTANCE_ID == "2")//组长审核
                    {
                        model.CCONF_GROUP_LEADER= obj.CDISPLAY_NAME;
                        model.CCONF_GROUP_LEADER_TIME = dt;
                        model.CCONF_GROUP_LEADER_CONTENT = obj.CCHECK_REMARK;
                    }
                    else
                    {
                        model.CCONF_DIRECTOR= obj.CDISPLAY_NAME;
                        model.CCONF_DIRECTOR_TIME = dt;
                        model.CCONF_DIRECTOR_CONTENT= obj.CCHECK_REMARK;
                        model.CSTATUS= obj.CSTATUS;//审核状态
                        
                    }
                    
                    int intT = await DBProvider.MainDB.Updateable<TBL_QM_FQA_INSPECT_RECORD>(model).ExecuteCommandAsync();
                    if (intT != 1)
                    {
                        msg = $"检验单号{model.CINSPECT_CODE}审核失败";
                        ngCount++;
                        continue;
                    }
                    okCount++;
                }
                rst.Content = $"{okCount.ToString()}条记录审核成功，{ngCount.ToString()}条记录审核失败({msg})";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// FQA日报表 
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="templateId">模板ID</param>
        /// <param name="CSHIFT">班别</param>
        /// <param name="model"></param>
        /// <param name="checkType"></param>
        /// <param name="surfaceTreatment"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRepairDetails_Day(string startTime, string endTime,string templateId,string CSHIFT, string model, string checkType, string surfaceTreatment)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // 标准化时间（开始日8:00，结束日次日8:00）
                DateTime standardizedStartTime = DateTime.Parse(startTime).AddHours(8);
                DateTime standardizedEndTime = DateTime.Parse(endTime).AddDays(1).AddHours(8);
                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
                        .Where(n=>n.CDATETIME_MODIFIED>= standardizedStartTime && n.CDATETIME_MODIFIED< standardizedEndTime)
                        .Where(it => types.Contains(it.CTEMPLATE_ITEM_NAME))
                        .Where(it => it.CINPUT_VALUE != "")
                        .Select(it => new {
                            it.CINSPECTION_RECORD_ID,
                            it.CTEMPLATE_ITEM_NAME,
                            it.CINPUT_VALUE
                        }).ToListAsync();

                    // 处理
                    var query = queryList
                        .Where(a =>
                            // 处理 板型 条件
                            (model.IsNullOrEmpty() || queryList
                                .Where(b => b.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && b.CINPUT_VALUE == model)
                                .Any())
                            &&
                            // 处理 检验类型 条件
                            (checkType.IsNullOrEmpty() || queryList
                                .Where(c => c.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && c.CINPUT_VALUE == checkType)
                                .Any())
                            &&
                            // 处理 表面处理 条件
                            (surfaceTreatment.IsNullOrEmpty() || queryList
                                .Where(d => d.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && d.CINPUT_VALUE == surfaceTreatment)
                                .Any())
                        )
                        .Select(a => a.CINSPECTION_RECORD_ID)
                        .Distinct()
                        .ToArray();
                    foreach (var item in query)
                    {
                        ids.Add((long)item);
                    }
                }
                string result = string.Join(",", ids);
                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);
                var p3 = new SugarParameter("@CTEMPLATE_CID", templateId);
                var p4 = new SugarParameter("@CSHIFT", CSHIFT);
                var p5 = new SugarParameter("@CIDList", result);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetFQARepairDetails_Day", p1, p2, p3, p4, p5);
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
        /// FQA周报表
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="templateId">模板ID</param>
        /// <param name="CSHIFT">班别</param>
        /// <param name="model"></param>
        /// <param name="checkType"></param>
        /// <param name="surfaceTreatment"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRepairDetails_Week(string startTime, string endTime, string templateId, string CSHIFT, string model, string checkType, string surfaceTreatment)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // 标准化时间（开始日8:00，结束日次日8:00）
                DateTime standardizedStartTime = DateTime.Parse(startTime).AddHours(8);
                DateTime standardizedEndTime = DateTime.Parse(endTime).AddDays(1).AddHours(8);
                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
                         .Where(n => n.CDATETIME_MODIFIED >= standardizedStartTime && n.CDATETIME_MODIFIED < standardizedEndTime)
                           .Where(it => types.Contains(it.CTEMPLATE_ITEM_NAME))
                           .Where(it => it.CINPUT_VALUE != "")
                           .Select(it => new {
                               it.CINSPECTION_RECORD_ID,
                               it.CTEMPLATE_ITEM_NAME,
                               it.CINPUT_VALUE
                           }).ToListAsync();

                    // 处理
                    var query = queryList
                        .Where(a =>
                            // 处理 板型 条件
                            (model.IsNullOrEmpty() || queryList
                                .Where(b => b.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && b.CINPUT_VALUE == model)
                                .Any())
                            &&
                            // 处理 检验类型 条件
                            (checkType.IsNullOrEmpty() || queryList
                                .Where(c => c.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && c.CINPUT_VALUE == checkType)
                                .Any())
                            &&
                            // 处理 表面处理 条件
                            (surfaceTreatment.IsNullOrEmpty() || queryList
                                .Where(d => d.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && d.CINPUT_VALUE == surfaceTreatment)
                                .Any())
                        )
                        .Select(a => a.CINSPECTION_RECORD_ID)
                        .Distinct()
                        .ToArray();
                    foreach (var item in query)
                    {
                        ids.Add((long)item);
                    }
                }
                string result = string.Join(",", ids);
                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);
                var p3 = new SugarParameter("@CTEMPLATE_CID", templateId);
                var p4 = new SugarParameter("@CSHIFT", CSHIFT);
                var p5 = new SugarParameter("@CIDList", result);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetFQARepairDetails_Cycle", p1, p2, p3, p4, p5);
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
        /// FQA月报表
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="templateId">模板ID</param>
        /// <param name="CSHIFT">班别</param>
        /// <param name="model">版型</param>
        /// <param name="checkType">检验类型</param>
        /// <param name="surfaceTreatment">表面处理</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRepairDetails_Month(string startTime, string endTime, string templateId, string CSHIFT, string model, string checkType, string surfaceTreatment)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // 标准化时间（开始日8:00，结束日次日8:00）
                DateTime standardizedStartTime = DateTime.Parse(startTime).AddHours(8);
                DateTime standardizedEndTime = DateTime.Parse(endTime).AddDays(1).AddHours(8);
                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
                         .Where(n => n.CDATETIME_MODIFIED >= standardizedStartTime && n.CDATETIME_MODIFIED < standardizedEndTime)
                           .Where(it => types.Contains(it.CTEMPLATE_ITEM_NAME))
                           .Where(it => it.CINPUT_VALUE != "")
                           .Select(it => new {
                               it.CINSPECTION_RECORD_ID,
                               it.CTEMPLATE_ITEM_NAME,
                               it.CINPUT_VALUE
                           }).ToListAsync();

                    // 处理
                    var query = queryList
                        .Where(a =>
                            // 处理 板型 条件
                            (model.IsNullOrEmpty() || queryList
                                .Where(b => b.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && b.CINPUT_VALUE == model)
                                .Any())
                            &&
                            // 处理 检验类型 条件
                            (checkType.IsNullOrEmpty() || queryList
                                .Where(c => c.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && c.CINPUT_VALUE == checkType)
                                .Any())
                            &&
                            // 处理 表面处理 条件
                            (surfaceTreatment.IsNullOrEmpty() || queryList
                                .Where(d => d.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && d.CINPUT_VALUE == surfaceTreatment)
                                .Any())
                        )
                        .Select(a => a.CINSPECTION_RECORD_ID)
                        .Distinct()
                        .ToArray();
                    foreach (var item in query)
                    {
                        ids.Add((long)item);
                    }
                }
                string result = string.Join(",", ids);
                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);
                var p3 = new SugarParameter("@CTEMPLATE_CID", templateId);
                var p4 = new SugarParameter("@CSHIFT", CSHIFT);
                var p5 = new SugarParameter("@CIDList", result);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetFQARepairDetails_Month", p1, p2, p3, p4, p5);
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
        /// 查看批退率详情
        /// </summary>
        /// <param name="classes"></param>
        /// <param name="time"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="templateName"></param>
        /// <param name="CSHIFT"></param>
        /// <param name="model"></param>
        /// <param name="checkType"></param>
        /// <param name="surfaceTreatment"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="CRESULT"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecordDetails(string classes, string time, DateTime startTime, DateTime endTime, string templateName, string CSHIFT, string model, string checkType, string surfaceTreatment, string CRESULT,int pageIndex=1,int pageSize=50)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                endTime= endTime.AddHours(23).AddMinutes(59).AddSeconds(59);              
                //存储需要查询的日期
                DateTime strDate = new DateTime();
                DateTime lastDate = new DateTime();
                //判断传过来的是月、周期、日，进行处理
                switch (classes)
                {
                    case "Day"://日
                        int nowYear = DateTime.Now.Year; // 使用当前年份                        
                        DateTime date = DateTime.ParseExact(time, "MM-dd", CultureInfo.InvariantCulture);// 解析输入为月份和日期，并设置年份
                        strDate = new DateTime(nowYear, date.Month, date.Day, 8, 0, 0); // 设置时间为 08:00:00
                        lastDate = new DateTime(date.Year, date.Month, date.Day, 8, 0, 0).AddDays(1); // 设置时间为次日 08:00:00
                        break;
                    case "Week"://周期
                        // 解析输入为年份和周数
                        int year = 2000 + int.Parse(time.Substring(0, 2)); // 前两位是年份
                        int week = int.Parse(time.Substring(2, 2)); // 后两位是周数
                                                                    // 获取该周的第一天（周一）和最后一天（周日）
                                                                    //DateTime firstDayOfWeek = FirstDateOfWeek(year, week).Date;
                                                                    //DateTime lastDayOfWeek = firstDayOfWeek.AddDays(6).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                        DateTime firstDayOfWeek =new DateTime();
                        DateTime lastDayOfWeek = new DateTime();
                        GetWeekRange(year, week, out firstDayOfWeek, out lastDayOfWeek);
                        if (firstDayOfWeek >= startTime && lastDayOfWeek <= endTime)
                        {
                            strDate = firstDayOfWeek;
                            lastDate = lastDayOfWeek;
                        }
                        else if (firstDayOfWeek <= startTime && lastDayOfWeek >= endTime)
                        {
                            strDate = startTime;
                            lastDate = endTime;
                        }
                        else if (firstDayOfWeek <= startTime && lastDayOfWeek <= endTime)
                        {
                            strDate = startTime;
                            lastDate = lastDayOfWeek;
                        }
                        else if (firstDayOfWeek >= startTime && lastDayOfWeek >= endTime)
                        {
                            strDate = firstDayOfWeek;
                            lastDate = endTime;
                        }
                        break;
                    case "Month"://月
                        // 解析输入为年份和月份
                        DateTime firstDayOfMonth = DateTime.ParseExact(time, "yyyy-MM", CultureInfo.InvariantCulture);
                        // 获取该月的最后一天
                        DateTime lastDayOfMonth = new DateTime(firstDayOfMonth.Year, firstDayOfMonth.Month, 1)
                            .AddMonths(1) // 下个月的第一天
                            .AddSeconds(-1); // 减去1秒，得到当前月的最后一天 23:59:59
                        if (firstDayOfMonth >= startTime && lastDayOfMonth<= endTime)
                        {
                            strDate = firstDayOfMonth;
                            lastDate = lastDayOfMonth;
                        }
                        else if (firstDayOfMonth <= startTime && lastDayOfMonth >= endTime)
                        {
                            strDate = startTime;
                            lastDate = endTime;
                        }
                        else if (firstDayOfMonth <= startTime && lastDayOfMonth <= endTime)
                        {
                            strDate = startTime;
                            lastDate = lastDayOfMonth;
                        }
                        else if (firstDayOfMonth >= startTime && lastDayOfMonth >= endTime)
                        {
                            strDate = firstDayOfMonth;
                            lastDate = endTime;
                        }
                        break;
                    default:
                        break;
                }

                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
                        .Where(n => n.CDATETIME_MODIFIED >= strDate && n.CDATETIME_MODIFIED < lastDate)
                           .Where(it => types.Contains(it.CTEMPLATE_ITEM_NAME))
                           .Where(it => it.CINPUT_VALUE != "")
                           .Select(it => new
                           {
                               it.CINSPECTION_RECORD_ID,
                               it.CTEMPLATE_ITEM_NAME,
                               it.CINPUT_VALUE
                           }).ToListAsync();

                    // 处理
                    var query = queryList
                        .Where(a =>
                            // 处理 板型 条件
                            (model.IsNullOrEmpty() || queryList
                                .Where(b => b.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && b.CINPUT_VALUE == model)
                                .Any())
                            &&
                            // 处理 检验类型 条件
                            (checkType.IsNullOrEmpty() || queryList
                                .Where(c => c.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && c.CINPUT_VALUE == checkType)
                                .Any())
                            &&
                            // 处理 表面处理 条件
                            (surfaceTreatment.IsNullOrEmpty() || queryList
                                .Where(d => d.CINSPECTION_RECORD_ID == a.CINSPECTION_RECORD_ID
                                    && d.CINPUT_VALUE == surfaceTreatment)
                                .Any())
                        )
                        .Select(a => a.CINSPECTION_RECORD_ID)
                        .Distinct()
                        .ToArray();
                    foreach (var item in query)
                    {
                        ids.Add((long)item);
                    }

                }
                RefAsync<int> totalCount = 0;
                //筛选
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD, 
                    TBL_NP_TEMPLATE,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    VM_ALL_USER,
                    TBL_MO
                    >((a, b,c,d,e,f) => new object[]
                {
                    JoinType.Left,a.CTEMPLATE_ID == b.CID,
                    JoinType.Left, a.CPROCESS_ID == c.CID,
                    JoinType.Left, a.CITEM_ID == d.CID,
                    JoinType.Left, a.CINSPECT_USER_NAME == e.CUSER_NAME,
                    JoinType.Left,a.CSCAN_BARCODE==f.CORDER_NO
                })
                    .Where((a, b) => b.CTEMPLATE_TYPE_ID == 11)
                    .Where((a, b) => a.CSTATE == "A" && a.CINSPECT_TIME >= strDate && a.CINSPECT_TIME <= lastDate)
                    .WhereIF(CRESULT!="1"&& !CRESULT.IsNullOrEmpty(), (a,b)=>a.CRESULT!=1)//不合格
                    .WhereIF(CRESULT == "1", (a, b) => a.CRESULT == 1)//合格
                    .WhereIF(!templateName.IsNullOrEmpty(),(a,b)=>b.CTEMPLATE_NAME== templateName)
                    .WhereIF(!CSHIFT.IsNullOrEmpty(),(a,b)=> a.CSHIFT== CSHIFT)
                    .WhereIF(ids.Count > 0, (a, b) => ids.Contains(a.CID))
                    .Select((a, b, c,d,e,f) => new TBL_QM_FQA_INSPECT_RECORD
                    {
                        CID = a.CID,
                        CINSPECT_TYPE = a.CINSPECT_TYPE,//1:通用模板 2：自定义模板
                        CINSPECT_CODE = a.CINSPECT_CODE,
                        CSCAN_BARCODE = a.CSCAN_BARCODE,//工单号
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, f.CUST_CODE),//客户编号
                        CCUSTOMER_NAME = a.CCUSTOMER_NAME,//客户名称
                        CSHIFT = a.CSHIFT,// 班次
                        CINSPECT_QTY = a.CINSPECT_QTY,//抽检数量(只对FQA抽检有用)
                        CBATCH_QTY = a.CBATCH_QTY,//批量数
                        CINSPECT_TIME = a.CINSPECT_TIME,//抽检时间
                        CINSPECT_DATE = a.CINSPECT_DATE,//检验日期
                        CRESULT = a.CRESULT,//1:ACC 2:REJ
                        CRE_CHK_RESULT = a.CRE_CHK_RESULT,//返检结果 1:ACC 2:REJ（只对FAQ抽检有用）
                        CCONF_GROUP_LEADER = a.CCONF_GROUP_LEADER,//组长姓名
                        CCONF_GROUP_LEADER_TIME = a.CCONF_GROUP_LEADER_TIME,//组长确认时间
                        CCONF_GROUP_LEADER_CONTENT = a.CCONF_GROUP_LEADER_CONTENT,//组长确认内容
                        CCONF_PRODUCT = a.CCONF_PRODUCT,//生产确认部门
                        CCONF_PRODUCT_TIME = a.CCONF_PRODUCT_TIME,//生产确认时间
                        CCONF_PRODUCT_CONTENT = a.CCONF_PRODUCT_CONTENT,//生产确认内容
                        CCONF_DIRECTOR = a.CCONF_DIRECTOR,//主管确认
                        CCONF_DIRECTOR_TIME = a.CCONF_DIRECTOR_TIME,//主管确认时间
                        CCONF_DIRECTOR_CONTENT = a.CCONF_DIRECTOR_CONTENT,//主管确认内容
                        CITEM_VERSION = a.CITEM_VERSION,//版本号
                        CREMARK = a.CREMARK,//备注
                        CSTATUS = a.CSTATUS,// 0：不需要审核 1:待审核 2：已审核
                        CPROCESS_NAME = c.CPROCESS_NAME,//工序
                        CITEM_NO = SqlFunc.IsNullOrEmpty(d.CITEM_NO) ? a.CITEM_NO : d.CITEM_NO,//产品型号
                        CDISPLAY_NAME = e.CDISPLAY_NAME,
                        //CTEMPLATE_ITEM_NAME= SqlFunc.IIF(h.CTEMPLATE_ITEM_NAME== "返检判定", h.CINPUT_VALUE, "/"),
                        CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,//检验人姓名
                        CTEMPLATE_NAME = b.CTEMPLATE_NAME,//模板名称
                        CAPPLICATION_STATUS = a.CAPPLICATION_STATUS,//微切片检验状态
                        JUDGE = "/",
                        DEFECT_AND_QUANTITY = "/"
                    }).ToPageListAsync(pageIndex,pageSize, totalCount);
                for (global::System.Int32 i = 0; i < datas.Count; i++)
                {
                    long id = datas[i].CID;
                    //返检判定
                    var items1 = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(n => n.CINSPECTION_RECORD_ID == id && n.CTEMPLATE_ITEM_NAME== "返检判定").FirstAsync();
                    //缺陷名称及数量
                    var items2 = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>().Where(n => n.CINSPECTION_RECORD_ID == id && n.CTEMPLATE_ITEM_NAME.Contains("缺陷")).FirstAsync();
                    if (items1 != null)
                    {
                        datas[i].JUDGE = items1.CINPUT_VALUE.IsNullOrEmpty() ? "/" : items1.CINPUT_VALUE;
                    }
                    if (items2 != null)
                    {
                        datas[i].DEFECT_AND_QUANTITY = items2.CINPUT_VALUE.IsNullOrEmpty() ? "/" : items2.CINPUT_VALUE;
                    }
                }
                //不合格数
               // int unqualifiedCount = datas.Select(n => n.CRESULT != 1).Count();
                rst.Datas = new { datas };
                rst.TotalRows = totalCount;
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
        /// 获取检验主表记录详情
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRecordItem(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
                .Where(n => n.CINSPECTION_RECORD_ID == cid)
                .ToListAsync();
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
        // 根据年份和周数获取该周的第一天（周一）
        static DateTime FirstDateOfWeek(int year, int week)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;

            DateTime firstMonday = jan1.AddDays(daysOffset);
            int firstWeek = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(jan1, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            if (firstWeek <= 1)
            {
                week -= 1;
            }

            return firstMonday.AddDays((week - 1) * 7);
        }
        public static void GetWeekRange(int year, int week, out DateTime startDate, out DateTime endDate)
        {
            // 根据ISO 8601标准，确定给定年份和周数的开始和结束日期
            var jan1 = new DateTime(year, 1, 1);

            // 计算第一个星期四（ISO 8601 规定第一周必须包含该年的第一个星期四）
            int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;
            var firstThursday = jan1.AddDays(daysOffset);

            // 使用ISO 8601的日历获取第一周
            var cal = CultureInfo.InvariantCulture.Calendar;
            int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            // 调整周数，因为第一周可能在上一年
            int weekNum = week;
            if (firstWeek == 1)
            {
                weekNum -= 1;
            }

            // 计算开始日期（周一）
            startDate = firstThursday.AddDays(-3); // 回溯到周一
            startDate = startDate.AddDays(weekNum * 7);

            // 结束日期是开始日期后的6天（周日）
            endDate = startDate.AddDays(6).AddHours(23).AddMinutes(59).AddSeconds(59);
        }
        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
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
