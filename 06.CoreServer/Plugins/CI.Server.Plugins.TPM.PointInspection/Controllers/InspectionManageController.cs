using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Dm.filter.rw;
using Microsoft.AspNetCore.Mvc;
using NetTaste;
using Spire.Xls.Core.Spreadsheet.Charts;
using SqlSugar;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.TPM.PointInspection
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionManageController : BaseRepository<TBL_EAM_PM_TEMPLATE>
    {
        public InspectionManageController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 导入模板项目到审核列表中
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Import(IMPORT_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // 验证频率是否正确
                foreach (var item in obj.TempItems)
                {
                    if (string.IsNullOrWhiteSpace(item.CITEM_FREQ) || item.CITEM_FREQ == "1班/次")
                    {
                        item.CITEM_FREQ = "1次/班";
                    }
                    else
                    {
                        rst = freqCheck(item.CITEM_FREQ);
                        if (rst.Success == false)
                        {
                            throw new Exception($"{item.CITEM_NAME}的频率：{item.CITEM_FREQ}异常，{rst.Content}");
                        }
                    }
                }

                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        obj.TempInfo.CRST = true;
                        obj.TempInfo.CRST_ZH = "";
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }
                        List<ModelKeyValue> InputTypes = GetInputTypes();
                        TBL_EAM_PM_TEMP_CHANGE_H hinfo = new TBL_EAM_PM_TEMP_CHANGE_H();
                        hinfo.CTEMP_ID = YitIdHelper.NextId();
                        if (string.IsNullOrWhiteSpace(obj.TempInfo.CTEMP_NAME))
                        {
                            obj.TempInfo.CRST_ZH = "模板名称不能为空！";
                            obj.TempInfo.CRST = false;
                        }
                        if (obj.TempItems.Count < 1)
                        {
                            obj.TempInfo.CRST = false;
                            obj.TempInfo.CRST_ZH = "模板项目不能为空！";
                        }
                        var tempnamequery = NDB.Queryable<TBL_EAM_PM_TEMPLATE>().Where(x => x.CTEMP_NAME.Trim() == obj.TempInfo.CTEMP_NAME.Trim());
                        if (tempnamequery.Any())
                        {
                            obj.TempInfo.CRST_ZH = "模板名称已存在，请不要给多个模板起同样的名字！";
                            obj.TempInfo.CRST = false;
                        }
                        else
                        {
                            var chnamequery = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>().Where(x => x.CTEMP_NAME == obj.TempInfo.CTEMP_NAME);
                            if (chnamequery.Any())
                            {
                                obj.TempInfo.CRST_ZH = "已存在审核中的相同模板名称，请不要给多个模板起同样的名字！";
                                obj.TempInfo.CRST = false;
                            }
                        }
                        var tool = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                        hinfo.CAUDIT_STATUS = 1;
                        hinfo.CTEMPLATE_TYPE = obj.TempInfo.CTEMPLATE_TYPE;
                        hinfo.CTEMP_NAME = obj.TempInfo.CTEMP_NAME;
                        hinfo.CTEMP_DESC = obj.TempInfo.CTEMP_DESC;
                        hinfo.CTEMP_NO = await tool.GetCodeByRule("RULE_PM_TEMP");//编码规则获取
                        hinfo.CCHANGE_TIME = DateTime.Now;
                        hinfo.CCHANGE_USER_NO = CurrentUserName;
                        hinfo.CTEMP_VERSION = obj.TempInfo.CTEMP_VERSION;
                        hinfo.CCHANGE_REMARK = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}({localuser.CDISPLAY_NAME}):新增模板\r\n";
                        hinfo.CTYPE = obj.TempInfo.CTYPE;//点检类型
                        hinfo.CNEED_GY_CONFIRM = obj.TempInfo.CNEED_GY_CONFIRM;//是否工艺确认
                        hinfo.CNEED_MAINTENANCE= obj.TempInfo.CNEED_MAINTENANCE;//是否保养表
                        List <TBL_EAM_PM_TEMP_CHANGE_D> dlist = new List<TBL_EAM_PM_TEMP_CHANGE_D>();
                        foreach (var item in obj.TempItems)
                        {
                            item.CRST = true;
                            item.CRST_ZH = "";
                            TBL_EAM_PM_TEMP_CHANGE_D ditem = new TBL_EAM_PM_TEMP_CHANGE_D();

                            ditem.CHID = hinfo.CID;
                            ditem.CTEMP_ID = hinfo.CTEMP_ID;
                            ditem.CITEM_ID = YitIdHelper.NextId();
                            ditem.CITEM_NO = await tool.GetCodeByRule("RULE_PM_ITEM"); //编码规则获取
                            ditem.CITEM_NAME = item.CITEM_NAME;
                            ditem.CITEM_DESC = item.CITEM_DESC;
                            ditem.CITEM_FREQ = item.CITEM_FREQ;
                            ditem.CSEQ = item.CSEQ;
                            ditem.CITEM_TAG = item.CITEM_TAG ?? "";
                            ditem.CDEFAULT_VALUE = item.CDEFAULT_VALUE ?? "";
                            ditem.CSTANDARD_VALUE = item.CSTANDARD_VALUE ?? "";
                            ditem.CALARM_MIN = item.CALARM_MIN;
                            ditem.CALARM_MAX = item.CALARM_MAX;
                            ditem.CWARM_MIN = item.CWARM_MIN;
                            ditem.CWARM_MAX = item.CWARM_MAX;
                            ditem.CLIST_SOURCE = item.CLIST_SOURCE;
                            ditem.CINPUT_TYPE = item.CINPUT_TYPE;
                            ditem.CUNIT = item.CUNIT;
                            ditem.CIS_SHOW_STANDARD = item.CIS_SHOW_STANDARD;
                            ditem.CIS_KEY_ITEM = item.CIS_KEY_ITEM;
                            ditem.CIS_MUST = item.CIS_MUST;
                            ditem.CIS_CHECK_RESULT = item.CIS_CHECK_RESULT;
                            ditem.CIS_REGULAR = item.CIS_REGULAR;
                            ditem.CREGULAR = item.CREGULAR;
                            ditem.CREGULAR_TIPS = item.CREGULAR_TIPS;
                            ditem.CIS_SERVICE_CHECK = item.CIS_SERVICE_CHECK;
                            ditem.CSERVICE = item.CSERVICE;
                            ditem.CIS_MUST_UPLOAD_IMG=item.CIS_MUST_UPLOAD_IMG;
                            ditem.CIS_SHOW_UPLOAD_IMG = item.CIS_SHOW_UPLOAD_IMG;

                            if (string.IsNullOrWhiteSpace(item.CITEM_NAME))
                            {
                                item.CRST = false;
                                item.CRST_ZH = "项目名称不能为空！";
                                continue;
                            }
                            ditem.CITEM_NAME_EDIT = item.CITEM_NAME;
                            ditem.CITEM_DESC_EDIT = item.CITEM_DESC;
                            //if (string.IsNullOrWhiteSpace(item.CITEM_FREQ) || item.CITEM_FREQ== "1班/次")
                            //{
                            //    item.CITEM_FREQ = "1次/班";
                            //}
                            //else
                            //{
                            //    var freqrst = freqCheck(item.CITEM_FREQ);
                            //    if (freqrst.Success == false)
                            //    {
                            //        item.CRST = false;
                            //        item.CRST_ZH = freqrst.Content;
                            //        continue;
                            //    }
                            //}
                            ditem.CITEM_FREQ_EDIT = item.CITEM_FREQ;
                            ditem.CSEQ_EDIT = item.CSEQ;
                            ditem.CITEM_TAG_EDIT = item.CITEM_TAG ?? "";
                            ditem.CDEFAULT_VALUE_EDIT = item.CDEFAULT_VALUE ?? "";
                            if (item.CIS_CHECK_RESULT == true)
                            {
                                if (!string.IsNullOrEmpty(item.CSTANDARD_VALUE))
                                {
                                    var checkstand = StandardCheck(item.CSTANDARD_VALUE);
                                    if (checkstand.Success == true)
                                    {
                                        item.CWARM_MAX = item.CWARM_MAX == 0 ? ((MINMAXNUMB)checkstand.Datas).MaxNumb : item.CWARM_MAX;
                                        item.CWARM_MIN = item.CWARM_MIN == 0 ? ((MINMAXNUMB)checkstand.Datas).MinNumb : item.CWARM_MIN;
                                    }
                                    else
                                    {
                                        item.CRST = false;
                                        item.CRST_ZH = checkstand.Content;
                                        continue;
                                    }
                                }
                                else
                                {
                                    if(item.CWARM_MAX==null && item.CWARM_MIN == null)
                                    {
                                        item.CRST = false;
                                        item.CRST_ZH = "是否校验结果为是时，标准值必须要有值，并且只能是±1，≥1，≤10或者0这种类似数值的值！";
                                    }
                                }
                            }
                            ditem.CSTANDARD_VALUE_EDIT = item.CSTANDARD_VALUE ?? "";
                            ditem.CALARM_MIN_EDIT = item.CALARM_MIN;
                            ditem.CALARM_MAX_EDIT = item.CALARM_MAX;
                            ditem.CWARM_MIN_EDIT = item.CWARM_MIN;
                            ditem.CWARM_MAX_EDIT = item.CWARM_MAX;
                            ditem.CLIST_SOURCE_EDIT = item.CLIST_SOURCE;
                            if (GetInputTypeByKey(item.CINPUT_TYPE, InputTypes) == null)
                            {
                                item.CRST = false;
                                item.CRST_ZH = $"请选择正确的录入控件{GetInputsStr(InputTypes)}中的一个";
                                continue;
                            }
                            //if (item.CINPUT_TYPE == "CHECKBOX") 
                            //{
                            //    item.CLIST_SOURCE = "true;false";
                            //}
                            ditem.CINPUT_TYPE_EDIT = item.CINPUT_TYPE;
                            ditem.CUNIT_EDIT = item.CUNIT;
                            ditem.CIS_SHOW_STANDARD_EDIT = item.CIS_SHOW_STANDARD;
                            ditem.CIS_KEY_ITEM_EDIT = item.CIS_KEY_ITEM;
                            ditem.CIS_MUST_EDIT = item.CIS_MUST;
                            ditem.CIS_CHECK_RESULT_EDIT = item.CIS_CHECK_RESULT;
                            if (item.CIS_REGULAR == true && (string.IsNullOrEmpty(item.CREGULAR) || string.IsNullOrWhiteSpace(item.CREGULAR_TIPS)))
                            {
                                item.CRST = false;
                                item.CRST_ZH = "需要正则校验请输入有效的正则校验表达式以及校验错误提示！";
                                continue;
                            }
                            ditem.CIS_REGULAR_EDIT = item.CIS_REGULAR;
                            ditem.CREGULAR_EDIT = item.CREGULAR;
                            ditem.CREGULAR_TIPS_EDIT = item.CREGULAR_TIPS;
                            if (item.CIS_SERVICE_CHECK == true && string.IsNullOrEmpty(item.CSERVICE))
                            {
                                item.CRST = false;
                                item.CRST_ZH = "需要服务校验请输入有效的校验服务！";
                                continue;
                            }
                            ditem.CIS_SERVICE_CHECK_EDIT = item.CIS_SERVICE_CHECK;
                            ditem.CSERVICE_EDIT = item.CSERVICE;
                            ditem.CIS_MUST_UPLOAD_IMG_EDIT = item.CIS_MUST_UPLOAD_IMG;
                            ditem.CIS_SHOW_UPLOAD_IMG_EDIT = item.CIS_SHOW_UPLOAD_IMG;
                            dlist.Add(ditem);
                        }
                        if (obj.TempInfo.CRST == false || obj.TempItems.Where(x => x.CRST == false).Any())
                        {
                            rst.Success = false;
                            rst.Content = "新增失败！请查看返回的异常数据提示！";
                            rst.Datas = obj;
                            return rst;
                        }
                        NDB.BeginTran();
                        var hadd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_H>(hinfo).ExecuteCommand();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "模板新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D>(dlist).ExecuteCommand();
                        if (dadd != dlist.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "项目新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"模板【{hinfo.CTEMP_NAME}】导入成功，状态：待审核";
                        NDB.CommitTran();
                        return rst;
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
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        FunctionResult freqCheck(string inputstr)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                //string pattern = @"^[0-9]+(小时|班|天|周|月)+(\/)+[0-9]+(次)$";
                string pattern = @"^[0-9]+(次)+(\/)+([0-9]?(小时|班|天|周|月|季|年))$";
                RegexOptions options = RegexOptions.Singleline;
                var mach = Regex.Match(inputstr, pattern);
                if (mach.Success == true)
                {
                    fr.Success = true;
                }
                else
                {
                    fr.Success = false;
                    fr.Content = "频率格式：\nn次/小时\\班\\天\\周\\月\\季\\年\n例：1次/班";
                }

            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        public class MINMAXNUMB
        {
            public decimal MinNumb { get; set; }
            public decimal MaxNumb { get; set; }
        }

        FunctionResult StandardCheck(string inputstr)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var splarr = inputstr.Split('±');
                if (splarr.Length == 2)
                {
                    decimal basenumb = 0;
                    decimal addsubnumb = 0;
                    var basestr = splarr[0];
                    var addsubstr = splarr[1];
                    try
                    {
                        basenumb = Convert.ToDecimal(basestr);
                    }
                    catch (Exception)
                    {
                        fr.Success = false;
                        fr.Content = $"{basestr}无法转换成数字！";
                        return fr;
                    }
                    try
                    {
                        addsubnumb = Convert.ToDecimal(addsubstr);
                    }
                    catch (Exception)
                    {
                        fr.Success = false;
                        fr.Content = $"{addsubstr}无法转换成数字！";
                        return fr;
                    }
                    fr.Datas = new MINMAXNUMB { MinNumb = basenumb - addsubnumb, MaxNumb = basenumb + addsubnumb };
                    fr.Success = true;
                    return fr;
                }
                else
                {
                    if (inputstr.Contains("≥"))
                    {
                        decimal minnumb = 0;
                        decimal maxnumb = 9999;
                        var minstr = inputstr.Replace("≥", "");
                        try
                        {
                            minnumb = Convert.ToDecimal(minstr);
                        }
                        catch (Exception)
                        {
                            fr.Success = false;
                            fr.Content = $"{minstr}无法转换成数字！";
                            return fr;
                        }
                        fr.Datas = new MINMAXNUMB { MinNumb = minnumb, MaxNumb = maxnumb };
                        fr.Success = true;
                        return fr;
                    }
                    if (inputstr.Contains("≤"))
                    {
                        decimal minnumb = -9999;
                        decimal maxnumb = 0;
                        var maxstr = inputstr.Replace("≤", "");
                        try
                        {
                            maxnumb = Convert.ToDecimal(maxstr);
                        }
                        catch (Exception)
                        {
                            fr.Success = false;
                            fr.Content = $"{maxstr}无法转换成数字！";
                            return fr;
                        }
                        fr.Datas = new MINMAXNUMB { MinNumb = minnumb, MaxNumb = maxnumb };
                        fr.Success = true;
                        return fr;
                    }
                }
                fr.Datas = new MINMAXNUMB { MinNumb = 0, MaxNumb = 0 };
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 开始操作模板版本变更，获取模板及项目信息
        /// </summary>
        [HttpGet]
        public FunctionResult BeginTempVersionChange(long? TempID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        var tempcgquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c) => a.CAUDIT_USER_NO == c.CUSER_NAME)
                            .Where((a, b, c) => a.CTEMP_ID == TempID)
                            .Select((a, b, c) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = b.CDISPLAY_NAME,
                                CAUDIT_USER_NAME = c.CDISPLAY_NAME,
                            })
                            .ToList();
                        TEMP_VERSION_CHANGE_RESPONSE rstdata = new TEMP_VERSION_CHANGE_RESPONSE();
                        if (tempcgquary.Any())
                        {
                            //版本变跟记录中存在，说明存在新增、变更记录，直接获取变更表即可
                            rstdata.TempInfo = tempcgquary.FirstOrDefault();
                            rstdata.TempInfo.CAUDIT_STATUS_ZH = GetAuditStateZH(rstdata.TempInfo.CAUDIT_STATUS);
                            var items= NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == rstdata.TempInfo.CID).ToList();
                            foreach (var item1 in items)
                            {
                                if (item1.CALARM_MIN == -9999 || item1.CALARM_MIN == -99999999)
                                {
                                    item1.CALARM_MIN_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CALARM_MIN_REPLACE = item1.CALARM_MIN.ToString();
                                }
                                if (item1.CWARM_MIN == -9999 || item1.CWARM_MIN == -99999999)
                                {
                                    item1.CWARM_MIN_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CWARM_MIN_REPLACE = item1.CWARM_MIN.ToString();
                                }
                                if (item1.CALARM_MAX == 9999 || item1.CALARM_MAX == 99999999)
                                {
                                    item1.CALARM_MAX_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CALARM_MAX_REPLACE = item1.CALARM_MAX.ToString();
                                }
                                if (item1.CWARM_MAX == 9999 || item1.CWARM_MAX == 99999999)
                                {
                                    item1.CWARM_MAX_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CWARM_MAX_REPLACE = item1.CWARM_MAX.ToString();
                                }
                            }
                            rstdata.TempItems = items;
                            rst.Datas = rstdata;
                            rst.Success = true;
                            rst.Content = "已获取到变更中的记录！";
                            return rst;
                        }
                        else
                        {
                            var tempquery = NDB.Queryable<TBL_EAM_PM_TEMPLATE>().Where(x => x.CID == TempID).ToList();
                            if (!tempquery.Any())
                            {
                                rst.Success = false;
                                rst.Content = $"模板ID【{TempID}】不存在";
                                return rst;
                            }
                            //版本便跟记录中不存在，说明是新变更，需要从模板表转换成变更表
                            TBL_EAM_PM_TEMP_CHANGE_H tinfo = //new TBL_EAM_PM_TEMP_CHANGE_H();
                            tempquery.Select(x => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = x.CID,
                                CTEMP_ID = x.CID,
                                CTEMP_NO = x.CTEMP_NO,
                                CTEMP_NAME = x.CTEMP_NAME,
                                CTEMP_DESC = x.CTEMP_DESC,
                                CTEMP_VERSION = x.CTEMP_VERSION,
                                CCHANGE_TIME = DateTime.Now,
                                CAUDIT_STATUS = 0,
                                CNEED_PZ_CONFIRM=x.CNEED_PZ_CONFIRM,
                                CTYPE = x.CTYPE,
                                CNEED_GY_CONFIRM = x.CNEED_GY_CONFIRM,//是否工艺确认
                                CNEED_MAINTENANCE = x.CNEED_MAINTENANCE,//是否保养表
                                CAUDIT_STATUS_ZH = "未变更"//GetAuditStateZH(0)
                            }).FirstOrDefault();
                            rstdata.TempInfo = tinfo;
                            var items= NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>().Where(x => x.CTEMP_ID == TempID).OrderBy(x => x.CSEQ, OrderByType.Asc)
                                .Select(x => new TBL_EAM_PM_TEMP_CHANGE_D
                                {
                                    CID = x.CID,
                                    CHID = tinfo.CID,
                                    CTEMP_ID = tinfo.CTEMP_ID,
                                    CITEM_ID = x.CID,
                                    CITEM_NO = x.CITEM_NO,
                                    CITEM_NAME = x.CITEM_NAME,
                                    CITEM_NAME_EDIT = x.CITEM_NAME,
                                    CITEM_DESC = x.CITEM_DESC,
                                    CITEM_DESC_EDIT = x.CITEM_DESC,
                                    CSEQ = x.CSEQ,
                                    CSEQ_EDIT = x.CSEQ,
                                    CITEM_FREQ = x.CITEM_FREQ,
                                    CITEM_FREQ_EDIT = x.CITEM_FREQ,
                                    CITEM_TAG = x.CITEM_TAG,
                                    CITEM_TAG_EDIT = x.CITEM_TAG,
                                    CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                                    CDEFAULT_VALUE_EDIT = x.CDEFAULT_VALUE,
                                    CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                                    CSTANDARD_VALUE_EDIT = x.CSTANDARD_VALUE,
                                    CALARM_MAX = x.CALARM_MAX,
                                    CALARM_MAX_EDIT = x.CALARM_MAX,
                                    CALARM_MIN = x.CALARM_MIN,
                                    CALARM_MIN_EDIT = x.CALARM_MIN,
                                    CWARM_MAX = x.CWARM_MAX,
                                    CWARM_MAX_EDIT = x.CWARM_MAX,
                                    CWARM_MIN = x.CWARM_MIN,
                                    CWARM_MIN_EDIT = x.CWARM_MIN,
                                    CLIST_SOURCE = x.CLIST_SOURCE,
                                    CLIST_SOURCE_EDIT = x.CLIST_SOURCE,
                                    CINPUT_TYPE = x.CINPUT_TYPE,
                                    CINPUT_TYPE_EDIT = x.CINPUT_TYPE,
                                    CUNIT = x.CUNIT,
                                    CUNIT_EDIT = x.CUNIT,
                                    CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                                    CIS_SHOW_STANDARD_EDIT = x.CIS_SHOW_STANDARD,
                                    CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                                    CIS_KEY_ITEM_EDIT = x.CIS_KEY_ITEM,
                                    CIS_MUST = x.CIS_MUST,
                                    CIS_MUST_EDIT = x.CIS_MUST,
                                    CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                                    CIS_CHECK_RESULT_EDIT = x.CIS_CHECK_RESULT,
                                    CIS_REGULAR = x.CIS_REGULAR,
                                    CIS_REGULAR_EDIT = x.CIS_REGULAR,
                                    CREGULAR = x.CREGULAR,
                                    CREGULAR_EDIT = x.CREGULAR,
                                    CREGULAR_TIPS = x.CREGULAR_TIPS,
                                    CREGULAR_TIPS_EDIT = x.CREGULAR_TIPS,
                                    CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                                    CIS_SERVICE_CHECK_EDIT = x.CIS_SERVICE_CHECK,
                                    CSERVICE = x.CSERVICE,
                                    CSERVICE_EDIT = x.CSERVICE,
                                    CIS_MUST_UPLOAD_IMG=x.CIS_MUST_UPLOAD_IMG,
                                    CIS_MUST_UPLOAD_IMG_EDIT=x.CIS_MUST_UPLOAD_IMG,
                                    CIS_SHOW_UPLOAD_IMG=x.CIS_SHOW_UPLOAD_IMG,
                                    CIS_SHOW_UPLOAD_IMG_EDIT=x.CIS_SHOW_UPLOAD_IMG,
                                    CIS_INTERVAL=x.CIS_INTERVAL,
                                    CIS_INTERVAL_EDIT=x.CIS_INTERVAL
                                }).ToList();
                            foreach (var item1 in items)
                            {
                                if (item1.CALARM_MIN == -9999 || item1.CALARM_MIN == -99999999)
                                {
                                    item1.CALARM_MIN_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CALARM_MIN_REPLACE = item1.CALARM_MIN.ToString();
                                }
                                if (item1.CWARM_MIN == -9999 || item1.CWARM_MIN == -99999999)
                                {
                                    item1.CWARM_MIN_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CWARM_MIN_REPLACE = item1.CWARM_MIN.ToString();
                                }
                                if (item1.CALARM_MAX == 9999 || item1.CALARM_MAX == 99999999)
                                {
                                    item1.CALARM_MAX_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CALARM_MAX_REPLACE = item1.CALARM_MAX.ToString();
                                }
                                if (item1.CWARM_MAX == 9999 || item1.CWARM_MAX == 99999999)
                                {
                                    item1.CWARM_MAX_REPLACE = "/";
                                }
                                else
                                {
                                    item1.CWARM_MAX_REPLACE = item1.CWARM_MAX.ToString();
                                }
                            }
                            rstdata.TempItems = items;

                            rst.Success = true;
                            rst.Content = "已获取到未变更的数据！";
                            rst.Datas = rstdata;
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 保存模板变更信息，不提交审核
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveTempVersionChangeAsync(TEMP_VERSION_CHANGE_RESPONSE obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        var tool = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                        //先判断记录是否存在
                        var tempcgquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Where((a, b) => a.CTEMP_ID == obj.TempInfo.CTEMP_ID)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CCHANGE_USER_NO)
                            })
                            .ToList();
                        if (tempcgquary.Any())
                        {
                            if (tempcgquary.First().CCHANGE_USER_NO != CurrentUserName)
                            {
                                rst.Success = false;
                                rst.Content = $"当前模板已存在【{tempcgquary.First().CCHANGE_USER_NAME}】的变更操作，无法跨账号操作！";
                                return rst;
                            }
                            //版本变更记录中存在，说明保存的是以前的记录，判断记录是否待审核
                            if (tempcgquary.First().CAUDIT_STATUS == 1)
                            {
                                rst.Success = false;
                                rst.Content = "待审核记录无法再变更保存！";
                                return rst;
                            }
                            //允许保存
                            obj.TempInfo.CAUDIT_STATUS = 0;
                            obj.TempInfo.CCHANGE_USER_NO = CurrentUserName;
                            foreach (var item in obj.TempItems)
                            {
                                if (string.IsNullOrEmpty(item.CITEM_NO))
                                {
                                    item.CITEM_NO = await tool.GetCodeByRule("RULE_PM_ITEM"); //编码规则获取
                                }
                            }
                            NDB.BeginTran();
                            var tupd = NDB.Updateable<TBL_EAM_PM_TEMP_CHANGE_H>(obj.TempInfo).ExecuteCommand();
                            if (tupd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "模板变更保存失败，已回滚";
                            }
                            var deloldd = NDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == obj.TempInfo.CID).ExecuteCommand();
                            var dupd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D>(obj.TempItems).ExecuteCommand();
                            if (dupd != obj.TempItems.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "项目变更保存失败，已回滚";
                            }
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = "保存成功！";
                            return rst;
                        }
                        else
                        {
                            //版本变跟记录中不存在，说明是新变更,直接保存即可
                            obj.TempInfo.CAUDIT_STATUS = 0;
                            obj.TempInfo.CCHANGE_USER_NO = CurrentUserName;
                            NDB.BeginTran();
                            var tupd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_H>(obj.TempInfo).ExecuteCommand();
                            if (tupd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "模板变更保存失败，已回滚";
                            }
                            var dupd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D>(obj.TempItems).ExecuteCommand();
                            if (dupd != obj.TempItems.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "项目变更保存失败，已回滚";
                            }
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = "保存成功！";
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        [HttpGet]
        public FunctionResult TestFreq(string freq)
        {
            FunctionResult rst = new FunctionResult();
            rst = freqCheck(freq);
            return rst;
        }

        /// <summary>
        /// 将模板变更信息提交审核
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> CommitAuditTempVersionChangeAsync(TEMP_VERSION_CHANGE_RESPONSE obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //验证频率是否正确

                foreach (var item in obj.TempItems)
                {
                    if (string.IsNullOrEmpty(item.CITEM_FREQ))
                    {
                        item.CITEM_FREQ = "1次/班";
                    }
                    else
                    {
                        rst = freqCheck(item.CITEM_FREQ);
                        if (!rst.Success)
                        {
                            throw new Exception($"{item.CITEM_NAME}的频率：{item.CITEM_FREQ}异常,{rst.Content}");
                        }
                    }
                }

                var tool = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                foreach (var item in obj.TempItems)
                {
                    if (string.IsNullOrEmpty(item.CITEM_NO))
                    {
                        item.CITEM_NO = await tool.GetCodeByRule("RULE_PM_ITEM"); //编码规则获取
                        item.CITEM_ID =  YitIdHelper.NextId();
                        item.CTEMP_ID = obj.TempInfo.CTEMP_ID;
                    }
                }

                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }
                        if (string.IsNullOrWhiteSpace(obj.TempInfo.CCHANGE_REMARK))
                        {
                            rst.Content = "请填写变更原因！";
                            rst.Success = false;
                            return rst;
                        }
                        obj.TempInfo.CCHANGE_TIME = DateTime.Now;
                        obj.TempInfo.CCHANGE_USER_NO = CurrentUserName;
                        
                        //先判断记录是否存在
                        var tempcgquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Where((a, b) => a.CTEMP_ID == obj.TempInfo.CTEMP_ID)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CCHANGE_USER_NO)
                            })
                            .ToList();
                        if (tempcgquary.Any())
                        {
                            if (tempcgquary.First().CCHANGE_USER_NO != CurrentUserName)
                            {
                                rst.Success = false;
                                rst.Content = $"当前模板已存在【{tempcgquary.First().CCHANGE_USER_NAME}】的变更操作，无法跨账号操作！";
                                return rst;
                            }
                            //版本变更记录中存在，说明保存的是以前的记录，判断记录是否待审核
                            if (tempcgquary.First().CAUDIT_STATUS == 1)
                            {
                                rst.Success = false;
                                rst.Content = "待审核记录无法重复提交审核！";
                                return rst;
                            }
                            //允许保存
                            obj.TempInfo.CAUDIT_STATUS = 1;
                            
                            NDB.BeginTran();
                            var tupd = NDB.Updateable<TBL_EAM_PM_TEMP_CHANGE_H>(obj.TempInfo).ExecuteCommand();
                            if (tupd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "模板变更提交失败，已回滚";
                            }
                            var deloldd = NDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == obj.TempInfo.CID).ExecuteCommand();
                            var dupd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D>(obj.TempItems).ExecuteCommand();
                            if (dupd != obj.TempItems.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "项目变更提交失败，已回滚";
                            }
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = "保存成功！";
                            return rst;
                        }
                        else
                        {
                            //版本变跟记录中不存在，说明是新变更,直接保存即可
                            obj.TempInfo.CAUDIT_STATUS = 1;
                            NDB.BeginTran();
                            var tupd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_H>(obj.TempInfo).ExecuteCommand();
                            if (tupd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "模板变更提交失败，已回滚";
                            }
                            var dupd = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D>(obj.TempItems).ExecuteCommand();
                            if (dupd != obj.TempItems.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "项目变更提交失败，已回滚";
                            }
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = "保存成功！";
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取进行中的变更记录信息
        /// </summary>
        [HttpPost]
        public dynamic GetChangingTemp()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> statulist = GetAuditStatusList();
                        var rstdata = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = b.CDISPLAY_NAME
                            })
                            .ToList();
                        foreach (var item in rstdata)
                        {
                            item.CAUDIT_STATUS_ZH = GetAuditStateZH(1, statulist);
                        }
                        rst.Datas = rstdata;
                        rst.Success = true;
                        rst.Content = $"获取到{rstdata.Count}条待审核信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取指定模板的变更记录
        /// </summary>
        /// <param name="TempNo">模板编号</param>
        [HttpGet]
        public dynamic GetTempChangeList(string TempNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        var datas = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H_LOG>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Where((a, b) => a.CTEMP_NO == TempNo)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H_LOG
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CCHANGE_USER_NO)
                            })
                            .ToList();
                        rst.Datas = datas;
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取指定模板的变更记录详情
        /// </summary>
        /// <param name="CTEMP_ID">变更模板ID</param>
        [HttpGet]
        public FunctionResult GetTempChangeDetailsList(long CTEMP_ID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.Datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_D_LOG>().Where(x => x.CTEMP_ID == CTEMP_ID).ToList();
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //搜索待审核模板，搜索模板编号
        //CTEMP_NAME
        public class INSPEC_Search : TimeSpanBaseObj
        {
            private string _CTEMP_NO = "";
            public string CTEMP_NO
            {
                get
                {
                    return _CTEMP_NO;
                }
                set
                {
                    if (_CTEMP_NO != value)
                    {
                        _CTEMP_NO = value;
                    }
                }
            }

            private string _CTEMP_NAME = "";
            private string CTEMP_NAME
            {
                get
                {
                    return _CTEMP_NAME;
                }
                set
                {
                    if (_CTEMP_NAME != value)
                    {
                        _CTEMP_NAME = value;
                    }
                }
            }
        }

        //搜索待审核模板，搜索模板名称
        //CTEMP_NAME
        [HttpPost]
        public FunctionResult SearchWaitAuditTemp(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> statulist = GetAuditStatusList();
                        int totalcount = 0;
                        var list = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                           //.Where(x => x.CTEMP_NAME.Contains(obj.Condition))
                           //.Where(x =>x.CAUDIT_STATUS == 1).ToList();
                           .Where((a, b) => a.CTEMP_NAME.Contains(obj.Condition))
                                                       .Where((a, b) => a.CAUDIT_STATUS == 1)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = b.CDISPLAY_NAME
                            })
                            .ToList();
                        foreach (var item in list)
                        {
                            item.CAUDIT_STATUS_ZH = GetAuditStateZH(1, statulist);
                        }
                        totalcount = list.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = list;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取待审核模板
        /// </summary>
        [HttpPost]
        public dynamic GetWaitAuditTemp()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> statulist = GetAuditStatusList();
                        var rstdata = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Where((a, b) => a.CAUDIT_STATUS == 1)//&& a.CNEED_GY_CONFIRM!=1
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = b.CDISPLAY_NAME
                            })
                            .ToList();
                        foreach (var item in rstdata)
                        {
                            item.CAUDIT_STATUS_ZH = GetAuditStateZH(1, statulist);
                        }
                        rst.Datas = rstdata;
                        rst.Success = true;
                        rst.Content = $"获取到{rstdata.Count}条待审核信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取工艺待审核模板
        /// </summary>
        [HttpPost]
        public dynamic GetGYWaitAuditTemp()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> statulist = GetAuditStatusList();
                        var rstdata = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Where((a, b) => a.CAUDIT_STATUS == 1 && a.CNEED_GY_CONFIRM == 1)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = b.CDISPLAY_NAME
                            })
                            .ToList();
                        foreach (var item in rstdata)
                        {
                            item.CAUDIT_STATUS_ZH = GetAuditStateZH(1, statulist);
                        }
                        rst.Datas = rstdata;
                        rst.Success = true;
                        rst.Content = $"获取到{rstdata.Count}条待审核信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取变更记录模板详细
        /// </summary>
        [HttpGet]
        public dynamic GetAuditTempDtl(long HID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> typelist = GetInputTypes();

                        var rstdata = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == HID).ToList();
                        foreach (var item in rstdata)
                        {
                            item.CINPUT_TYPE_ZH = GetInputTypeByKey(item.CINPUT_TYPE, typelist)?.Value;
                            item.CINPUT_TYPE_EDIT_ZH = GetInputTypeByKey(item.CINPUT_TYPE_EDIT, typelist)?.Value;
                        }
                        rst.Datas = rstdata.OrderBy(x => x.CSEQ).ToList();
                        rst.Success = true;
                        rst.Content = $"获取到{rstdata.Count}条详细信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 模板变更审核通过
        /// </summary>
        [HttpPost]
        public FunctionResult TempVersionChangeAuditOK(List<TBL_EAM_PM_TEMP_CHANGE_H> list)//AUDIT_OBJ obj
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }
                        //if (obj.HidArr.Length > 5) 
                        //{
                        //    rst.Success = false;
                        //    rst.Content = "批量确认不能超过5条数据！";
                        //    return rst;
                        //}
                        var auditstates = GetAuditStatusList();
                        List<TEMP_VERSION_CHANGE_RESPONSE> auditoklist = new List<TEMP_VERSION_CHANGE_RESPONSE>();
                        foreach (var item in list)//obj.HidArr
                        {
                            var tempcgquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .Where((a) => a.CID == item.CID)
                            .ToList();
                            if (!tempcgquary.Any())
                            {
                                rst.Success = false;
                                rst.Content = "变更记录不存在！";
                                return rst;
                            }
                            var updateitem = tempcgquary.First();
                            if (updateitem.CAUDIT_STATUS != 1)
                            {
                                rst.Success = false;
                                rst.Content = $"变更记录非待审核状态，模板：{updateitem.CTEMP_NAME}，状态：{GetAuditStateZH(updateitem.CAUDIT_STATUS, auditstates)}！";
                                return rst;
                            }
                            updateitem.CAUDIT_TIME = DateTime.Now;
                            updateitem.CAUDIT_USER_NO = CurrentUserName;
                            updateitem.CAUDIT_REMARK = updateitem.CAUDIT_REMARK + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:({localuser.CDISPLAY_NAME})[通过]{(string.IsNullOrWhiteSpace(item.CAUDIT_REMARK) ? "审核通过！" : item.CAUDIT_REMARK)}\n";
                            updateitem.CAUDIT_STATUS = 2;

                           
                            //updateitem.CTEMP_VERSION = updateitem.CTEMP_VERSION;
                            
                            var tempitemquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_D>()
                            .Where((a) => a.CHID == updateitem.CID)
                            .ToList();
                            auditoklist.Add(new TEMP_VERSION_CHANGE_RESPONSE() { TempInfo = updateitem, TempItems = tempitemquary });
                        }
                        if (auditoklist.Count > 0)
                        {
                            NDB.BeginTran();
                            try
                            {
                                foreach (var item in auditoklist)
                                {

                                    var itemrst = TempVersionChange(item, NDB);
                                    if (itemrst.Success == false)
                                    {
                                        NDB.RollbackTran();
                                        rst.Success = false;
                                        rst.Content = itemrst.Content + ",操作已回滚！";
                                        return rst;
                                    }
                                }
                            }
                            catch (Exception exxx)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = exxx.Message;
                            }
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = $"审核完成，成功变更{auditoklist.Count}个模板,模板将在新任务中生效！";
                            return rst;
                        }
                        else
                        {
                            rst.Success = false;
                            rst.Content = "提交内容不能为空！";
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 模板变更审核驳回
        /// </summary>
        [HttpPost]
        public FunctionResult TempVersionChangeAuditNG(List<TBL_EAM_PM_TEMP_CHANGE_H> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        TBL_SYS_USER localuser = new TBL_SYS_USER() { CUSER_NAME = "UNKNOWN", CDISPLAY_NAME = "未知账户" };
                        var users = NDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == CurrentUserName).ToList();
                        if (users.Count > 0)
                        {
                            localuser = users[0];
                        }
                        //if (string.IsNullOrWhiteSpace(obj.AuditRemark))
                        //{
                        //    rst.Success = false;
                        //    rst.Content = $"驳回申请请输入驳回原因！";
                        //    return rst;
                        //}
                        //if (obj.HidArr.Length > 5)
                        //{
                        //    rst.Success = false;
                        //    rst.Content = "批量确认不能超过5条数据！";
                        //    return rst;
                        //}
                        var auditstates = GetAuditStatusList();
                        List<TBL_EAM_PM_TEMP_CHANGE_H> auditoklist = new List<TBL_EAM_PM_TEMP_CHANGE_H>();
                        foreach (var item in list)
                        {
                            var tempcgquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .Where((a) => a.CID == item.CID)
                            .ToList();
                            if (!tempcgquary.Any())
                            {
                                rst.Success = false;
                                rst.Content = "变更记录不存在！";
                                return rst;
                            }
                            var updateitem = tempcgquary.First();
                            if (updateitem.CAUDIT_STATUS != 1)
                            {
                                rst.Success = false;
                                rst.Content = $"变更记录非待审核状态，模板：{updateitem.CTEMP_NAME}，状态：{GetAuditStateZH(updateitem.CAUDIT_STATUS, auditstates)}！";
                                return rst;
                            }

                            updateitem.CAUDIT_TIME = DateTime.Now;
                            updateitem.CAUDIT_USER_NO = CurrentUserName;
                            updateitem.CAUDIT_REMARK = updateitem.CAUDIT_REMARK + $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}:({localuser.CDISPLAY_NAME})[驳回]{item.CAUDIT_REMARK}\n";
                            updateitem.CAUDIT_STATUS = 3;
                            updateitem.CTEMP_VERSION = item.CTEMP_VERSION;
                            auditoklist.Add(updateitem);
                        }
                        if (auditoklist.Count > 0)
                        {
                            NDB.BeginTran();
                            try
                            {
                                var updcount = NDB.Updateable<TBL_EAM_PM_TEMP_CHANGE_H>(auditoklist).ExecuteCommand();
                                if (updcount != auditoklist.Count)
                                {
                                    NDB.RollbackTran();
                                    rst.Success = false;
                                    rst.Content = $"修改申请状态失败，操作已回滚！";
                                    return rst;
                                }
                                else
                                {
                                    foreach (var item in auditoklist)
                                    {
                                        var itemmsguser = NDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                                            .Where((a, b) => a.CUSER_NAME == item.CCHANGE_USER_NO)
                                            .Select((a, b) => b)
                                            .First();
                                        if (itemmsguser != null)
                                        {
                                            SendMsg(new List<TBL_MSG_USER>() { itemmsguser }, "设备点检模板变更申请驳回！", $"模板：{item.CTEMP_NAME}\r\n驳回原因：{item.CAUDIT_REMARK}");
                                        }
                                    }
                                }
                            }
                            catch (Exception exxx)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = exxx.Message;
                            }
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = $"操作成功，成功驳回{auditoklist.Count}个模板！";
                            return rst;
                        }
                        else
                        {
                            rst.Success = false;
                            rst.Content = "提交内容不能为空！";
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        public class TEMPID_OBJ
        {
            public long TempID { get; set; }
        }
        /// <summary>
        /// 发送消息推送
        /// </summary>
        /// <param name="users"></param>
        /// <param name="title"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        [NonAction]
        public async Task<FunctionResult> SendMsg(List<TBL_MSG_USER> users, string title, string content)
        {
            FunctionResult fr = new FunctionResult();
            try
            {


                Push_Message pm = new Push_Message();
                pm.users = users;
                pm.title = title;
                pm.content = content;
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
                if (rst1 != null && rst1.Success == false)
                {
                    fr.Success = false;
                    fr.Content = "推送指派消息失败！" + rst1?.Content + rst1?.msg;
                    return fr;
                }
                else
                {
                    fr.Success = true;
                    fr.Content = "推送成功！";
                }
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.msg = ex.Message;
            }
            return fr;
        }
        /// <summary>
        /// 撤销模板变更记录
        /// </summary>
        [HttpPost]
        public FunctionResult DelTempVersionChange(TEMPID_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        //先判断记录是否存在
                        var tempcgquary = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .Where((a, b) => a.CTEMP_ID == obj.TempID)
                            .Select((a, b) => new TBL_EAM_PM_TEMP_CHANGE_H
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CCHANGE_USER_NO)
                            })
                            .ToList();
                        if (tempcgquary.Any())
                        {
                            if (tempcgquary.First().CCHANGE_USER_NO != CurrentUserName)
                            {
                                rst.Success = false;
                                rst.Content = $"当前模板由【{tempcgquary.First().CCHANGE_USER_NAME}】提交的变更操作，无法跨账号操作！";
                                return rst;
                            }
                            //版本变更记录中存在，说明保存的是以前的记录，判断记录是否待审核
                            if (tempcgquary.First().CAUDIT_STATUS == 1)
                            {
                                rst.Success = false;
                                rst.Content = "待审核记录无法撤销！";
                                return rst;
                            }
                            //删除
                            NDB.BeginTran();
                            var tupd = NDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_H>(tempcgquary.First()).ExecuteCommand();
                            if (tupd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "变更撤销失败，已回滚";
                            }
                            var deloldd = NDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == tempcgquary.First().CID).ExecuteCommand();
                            NDB.CommitTran();
                            rst.Success = true;
                            rst.Content = "撤销成功！";
                            return rst;
                        }
                        else
                        {
                            //版本变跟记录中不存在 
                            rst.Success = false;
                            rst.Content = "申请已不存在！";
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 审核通过执行转换逻辑
        /// </summary>
        FunctionResult TempVersionChange(TEMP_VERSION_CHANGE_RESPONSE item, SqlSugarClient NDB)
        {
            FunctionResult fr = new FunctionResult();
            try
            {

                //操作变更模板信息
                //1.先判断模板ID是否存在
                var tempqu = NDB.Queryable<TBL_EAM_PM_TEMPLATE>().Where(x => x.CID == item.TempInfo.CTEMP_ID).ToList();
                if (tempqu.Any())
                {
                    //模板ID已存在，说明是修改的模板
                    var oldtemp = tempqu.First();
                    var oldtempitems = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>().Where(x => x.CTEMP_ID == oldtemp.CID).ToList();
                    //先将原有模板信息删除
                    var oldtempdelrst = NDB.Deleteable<TBL_EAM_PM_TEMPLATE>(oldtemp).ExecuteCommand();
                    if (oldtempdelrst != 1)
                    {
                        fr.Success = false;
                        fr.Content = "旧模板删除失败！";
                        return fr;
                    }
                    var olditemdelrst = NDB.Deleteable<TBL_EAM_PM_TEMPLATE_ITEMS>(oldtempitems).ExecuteCommand();
                    if (olditemdelrst != oldtempitems.Count)
                    {
                        fr.Success = false;
                        fr.Content = "旧模板项目删除失败！";
                        return fr;
                    }
                    //将旧模板待检任务删除
                    var oldtasks = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => x.CTASK_STATUS == 0 && x.CTEMP_NO == oldtemp.CTEMP_NO).ToList();
                    if (oldtasks.Count > 0)
                    {
                        var oldtask = NDB.Deleteable<TBL_EAM_PM_INSPECTION_H>(oldtasks).ExecuteCommand();
                        if (oldtask < 1)
                        {
                            fr.Success = false;
                            fr.Content = "旧模板待检任务删除失败！";
                            return fr;
                        }
                    }

                    //将旧模板待检任务项目删除
                    var Hids = oldtasks.Select(x => x.CID).ToList();
                    var oldtaskitems = NDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where(x => Hids.Contains(x.CHID)).ToList();
                    if (oldtaskitems.Count > 0)
                    {
                        var oldtaskitem = NDB.Deleteable<TBL_EAM_PM_INSPECTION_D>(oldtaskitems).ExecuteCommand();
                        if (oldtaskitem < 1)
                        {
                            fr.Success = false;
                            fr.Content = "旧模板待检任务删除失败！";
                            return fr;
                        }

                    }
                    //添加新版本模板
                    TBL_EAM_PM_TEMPLATE newtemp = new TBL_EAM_PM_TEMPLATE();
                    newtemp.CTEMP_NO = item.TempInfo.CTEMP_NO;
                    newtemp.CTEMP_NAME = item.TempInfo.CTEMP_NAME;
                    newtemp.CTEMP_DESC = item.TempInfo.CTEMP_DESC;
                    newtemp.CTEMP_VERSION = item.TempInfo.CTEMP_VERSION;
                    newtemp.CNEED_PZ_CONFIRM = item.TempInfo.CNEED_PZ_CONFIRM;
                    newtemp.CID= item.TempInfo.CTEMP_ID;
                    newtemp.CTEMPLATE_TYPE = item.TempInfo.CTEMPLATE_TYPE;
                    newtemp.CTYPE = item.TempInfo.CTYPE;
                    newtemp.CNEED_GY_CONFIRM = item.TempInfo.CNEED_GY_CONFIRM;//是否工艺确认
                    newtemp.CNEED_MAINTENANCE = item.TempInfo.CNEED_MAINTENANCE;//是否保养表
                    List<TBL_EAM_PM_TEMPLATE_ITEMS> newtemplist = item.TempItems.Select(x => new TBL_EAM_PM_TEMPLATE_ITEMS
                    {
                        CID = x.CITEM_ID,
                        CTEMP_ID = newtemp.CID,
                        CITEM_NO = x.CITEM_NO,
                        CITEM_NAME = x.CITEM_NAME_EDIT,
                        CITEM_DESC = x.CITEM_DESC_EDIT,
                        CSEQ = x.CSEQ_EDIT,
                        CITEM_FREQ = x.CITEM_FREQ_EDIT,
                        CITEM_TAG = x.CITEM_TAG_EDIT,
                        CDEFAULT_VALUE = x.CDEFAULT_VALUE_EDIT,
                        CSTANDARD_VALUE = x.CSTANDARD_VALUE_EDIT,
                        CALARM_MAX = x.CALARM_MAX_EDIT,
                        CALARM_MIN = x.CALARM_MIN_EDIT,
                        CWARM_MAX = x.CWARM_MAX_EDIT,
                        CWARM_MIN = x.CWARM_MIN_EDIT,
                        CLIST_SOURCE = x.CLIST_SOURCE_EDIT,
                        CINPUT_TYPE = x.CINPUT_TYPE_EDIT,
                        CUNIT = x.CUNIT_EDIT,
                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD_EDIT,
                        CIS_KEY_ITEM = x.CIS_KEY_ITEM_EDIT,
                        CIS_MUST = x.CIS_MUST_EDIT,
                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT_EDIT,
                        CIS_REGULAR = x.CIS_REGULAR_EDIT,
                        CREGULAR = x.CREGULAR_EDIT,
                        CREGULAR_TIPS = x.CREGULAR_TIPS_EDIT,
                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK_EDIT,
                        CSERVICE = x.CSERVICE_EDIT,
                        CIS_MUST_UPLOAD_IMG = x.CIS_MUST_UPLOAD_IMG_EDIT,
                        CIS_SHOW_UPLOAD_IMG = x.CIS_SHOW_UPLOAD_IMG_EDIT,
                        CIS_INTERVAL = x.CIS_INTERVAL_EDIT
                    }).ToList();
                    var newtemprst = NDB.Insertable<TBL_EAM_PM_TEMPLATE>(newtemp).ExecuteCommand();
                    if (newtemprst != 1)
                    {
                        fr.Success = false;
                        fr.Content = "模板数据新增失败！";
                        return fr;
                    }
                    var newitemrst = NDB.Insertable<TBL_EAM_PM_TEMPLATE_ITEMS>(newtemplist).ExecuteCommand();
                    if (newitemrst != newtemplist.Count)
                    {
                        fr.Success = false;
                        fr.Content = "模板项目数据新增失败！";
                        return fr;
                    }
                   

                    //将旧模板的工作中心关联修改成新模板
                    NDB.Updateable<TBL_EAM_PM_TEMP_WC_LINK>().SetColumns(x => new TBL_EAM_PM_TEMP_WC_LINK { CTEMP_ID = newtemp.CID })
                        .Where(x => x.CTEMP_ID == oldtemp.CID).ExecuteCommand();

                    //将新模板按时间间隔的任务生成

                    var taskitems = newtemplist.Where(x => x.CIS_INTERVAL == true && !x.CITEM_FREQ.Contains("次/班") && !x.CITEM_FREQ.Contains("次/天")).ToList();
                    if (taskitems.Count > 0)
                    {
                        List<TBL_EAM_PM_INSPECTION_H> tasklist = new List<TBL_EAM_PM_INSPECTION_H>();
                        List<TBL_EAM_PM_INSPECTION_D> itemlist = new List<TBL_EAM_PM_INSPECTION_D>();
                        var freqs = taskitems.Select(x => x.CITEM_FREQ).Distinct().ToList();


                        var wclist = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_WC_LINK, TBL_BD_WC>((a, b) => new object[] { JoinType.Inner, a.CWC_ID == b.CID })
                            .Where((a, b) => a.CTEMP_ID == newtemp.CID)
                            .Select((a, b) => new { a.CWC_ID, a.CTEMP_ID, b.CWC_NO, b.CWC_NAME })
                            .ToList();
                        foreach (var freq in freqs)
                        {
                            //遍历频率将任务时间计算出来,并生成任务。大于班次和天的点检周期，执行点检任务的任务时间为一个班次12个小时，并且都在白班执行
                            int hours = 0;
                            if (freq.Contains("次/月"))
                            {
                                var aa = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR_NEW]('{freq}') 'FREQ_HOUR'");
                                hours = (int)aa.Rows[0]["FREQ_HOUR"];
                            }
                            else
                            {
                                var aa = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR]('{freq}',GETDATE()) 'FREQ_HOUR'");
                                hours = (int)aa.Rows[0]["FREQ_HOUR"];
                            }
                            //计算出间隔时间的一半时间，设置一半时间所在日期的上午8点为执行任务开始时间，晚上20点为任务结束时间
                            var halfhour = hours / 2;
                            var startTime = DateTime.Now.AddHours(halfhour).Date.AddHours(8);
                            var endTime = startTime.AddHours(12);

                            foreach (var w in wclist)
                            {
                                var items1 = taskitems.Where(x => x.CITEM_FREQ == freq).ToList();
                                var task = new TBL_EAM_PM_INSPECTION_H();
                                task.CID = YitIdHelper.NextId();
                                task.CBASE_TASK_NO = task.CID.ToString();//await tool.GetCodeByRule("RULE_MAINTAIN_TASK");
                                task.CTASK_NO = task.CBASE_TASK_NO;
                                task.CTEMP_NAME = newtemp.CTEMP_NAME;
                                task.CTEMP_NO = newtemp.CTEMP_NO;
                                task.CTEMP_ID = newtemp.CID;
                                task.CTASK_TYPE = "自动任务";
                                task.CTASK_TAG = w.CWC_NO + "->" + freq + "--点检任务";
                                task.CTASK_STATUS = 0;
                                task.CWC_ID = w.CWC_ID;
                                task.CCHECK_STATUS = 0;
                                task.CTASK_CREATED_TIME = DateTime.Now;
                                task.CTASK_STAND_TIME_S = startTime;
                                task.CTASK_STAND_TIME_E = endTime;
                                task.CIS_INTERVAL = true;
                                task.CRESULT = "待检";
                                task.CDATETIME_CREATED = DateTime.Now;
                                task.CDATETIME_MODIFIED = DateTime.Now;
                                tasklist.Add(task);

                                foreach (var item3 in items1)
                                {
                                    var taskitem = new TBL_EAM_PM_INSPECTION_D();
                                    taskitem.CTEMP_ID = item3.CTEMP_ID;
                                    taskitem.CHID = task.CID;
                                    taskitem.CITEM_ID = item3.CID;
                                    taskitem.CALARM_MAX = item3.CALARM_MAX;
                                    taskitem.CALARM_MIN = item3.CALARM_MIN;
                                    taskitem.CDEFAULT_VALUE = item3.CDEFAULT_VALUE;
                                    taskitem.CINPUT_TYPE = item3.CINPUT_TYPE;
                                    taskitem.CIS_CHECK_RESULT = item3.CIS_CHECK_RESULT;
                                    taskitem.CIS_KEY_ITEM = item3.CIS_KEY_ITEM;
                                    taskitem.CIS_MUST = item3.CIS_MUST;
                                    taskitem.CIS_REGULAR = item3.CIS_REGULAR;
                                    taskitem.CIS_SERVICE_CHECK = item3.CIS_SERVICE_CHECK;
                                    taskitem.CIS_SHOW_STANDARD = item3.CIS_SHOW_STANDARD;
                                    taskitem.CITEM_DESC = item3.CITEM_DESC;
                                    taskitem.CITEM_FREQ = item3.CITEM_FREQ;
                                    taskitem.CITEM_NAME = item3.CITEM_NAME;
                                    taskitem.CITEM_NO = item3.CITEM_NO;
                                    taskitem.CITEM_TAG = item3.CITEM_TAG;
                                    taskitem.CLIST_SOURCE = item3.CLIST_SOURCE;
                                    taskitem.CREGULAR = item3.CREGULAR;
                                    taskitem.CREGULAR_TIPS = item3.CREGULAR_TIPS;
                                    taskitem.CSEQ = item3.CSEQ;
                                    taskitem.CSERVICE = item3.CSERVICE;
                                    taskitem.CSTANDARD_VALUE = item3.CSTANDARD_VALUE;
                                    taskitem.CUNIT = item3.CUNIT;
                                    taskitem.CWARM_MAX = item3.CWARM_MAX;
                                    taskitem.CWARM_MIN = item3.CWARM_MIN;
                                    taskitem.CIS_INTERVAL = item3.CIS_INTERVAL;
                                    taskitem.CIS_MUST_UPLOAD_IMG = item3.CIS_MUST_UPLOAD_IMG;
                                    taskitem.CIS_SHOW_UPLOAD_IMG = item3.CIS_SHOW_UPLOAD_IMG;
                                    itemlist.Add(taskitem);
                                }
                            }
                        }
                        if (tasklist.Count > 0)
                        {
                            NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(tasklist).ExecuteCommand();
                            NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(itemlist).ExecuteCommand();
                        }
                    }

                    //1.将记录添加到版本变更日志中去
                    TBL_EAM_PM_TEMP_CHANGE_H_LOG hlog = new TBL_EAM_PM_TEMP_CHANGE_H_LOG();
                    hlog.CTEMP_ID = item.TempInfo.CTEMP_ID;
                    hlog.CTEMP_NO = item.TempInfo.CTEMP_NO;
                    hlog.CTEMP_NAME = item.TempInfo.CTEMP_NAME;
                    hlog.CTEMP_DESC = item.TempInfo.CTEMP_DESC;
                    hlog.CCHANGE_TIME = item.TempInfo.CCHANGE_TIME;
                    hlog.CCHANGE_USER_NO = item.TempInfo.CCHANGE_USER_NO;
                    hlog.CCHANGE_REMARK = item.TempInfo.CCHANGE_REMARK;
                    hlog.CAUDIT_TIME = item.TempInfo.CAUDIT_TIME;
                    hlog.CAUDIT_REMARK = item.TempInfo.CAUDIT_REMARK;
                    hlog.CAUDIT_STATUS = item.TempInfo.CAUDIT_STATUS;
                    hlog.CAUDIT_USER_NO = item.TempInfo.CAUDIT_USER_NO;
                    hlog.CTEMP_VERSION = item.TempInfo.CTEMP_VERSION;
                    List<TBL_EAM_PM_TEMP_CHANGE_D_LOG> dlist = item.TempItems.Select(x => new TBL_EAM_PM_TEMP_CHANGE_D_LOG
                    {
                        CHID = hlog.CID,
                        CTEMP_ID = item.TempInfo.CTEMP_ID,
                        CITEM_ID = x.CID,
                        CITEM_NO = x.CITEM_NO,
                        CITEM_NAME = x.CITEM_NAME,
                        CITEM_NAME_EDIT = x.CITEM_NAME_EDIT,
                        CITEM_DESC = x.CITEM_DESC,
                        CITEM_DESC_EDIT = x.CITEM_DESC_EDIT,
                        CSEQ = x.CSEQ,
                        CSEQ_EDIT = x.CSEQ_EDIT,
                        CITEM_FREQ = x.CITEM_FREQ,
                        CITEM_FREQ_EDIT = x.CITEM_FREQ_EDIT,
                        CITEM_TAG = x.CITEM_TAG,
                        CITEM_TAG_EDIT = x.CITEM_TAG_EDIT,
                        CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                        CDEFAULT_VALUE_EDIT = x.CDEFAULT_VALUE_EDIT,
                        CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                        CSTANDARD_VALUE_EDIT = x.CSTANDARD_VALUE_EDIT,
                        CALARM_MAX = x.CALARM_MAX,
                        CALARM_MAX_EDIT = x.CALARM_MAX_EDIT,
                        CALARM_MIN = x.CALARM_MIN,
                        CALARM_MIN_EDIT = x.CALARM_MIN_EDIT,
                        CWARM_MAX = x.CWARM_MAX,
                        CWARM_MAX_EDIT = x.CWARM_MAX_EDIT,
                        CWARM_MIN = x.CWARM_MIN,
                        CWARM_MIN_EDIT = x.CWARM_MIN_EDIT,
                        CLIST_SOURCE = x.CLIST_SOURCE,
                        CLIST_SOURCE_EDIT = x.CLIST_SOURCE_EDIT,
                        CINPUT_TYPE = x.CINPUT_TYPE,
                        CINPUT_TYPE_EDIT = x.CINPUT_TYPE_EDIT,
                        CUNIT = x.CUNIT,
                        CUNIT_EDIT = x.CUNIT_EDIT,
                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                        CIS_SHOW_STANDARD_EDIT = x.CIS_SHOW_STANDARD_EDIT,
                        CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                        CIS_KEY_ITEM_EDIT = x.CIS_KEY_ITEM_EDIT,
                        CIS_MUST = x.CIS_MUST,
                        CIS_MUST_EDIT = x.CIS_MUST_EDIT,
                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                        CIS_CHECK_RESULT_EDIT = x.CIS_CHECK_RESULT_EDIT,
                        CIS_REGULAR = x.CIS_REGULAR,
                        CIS_REGULAR_EDIT = x.CIS_REGULAR_EDIT,
                        CREGULAR = x.CREGULAR,
                        CREGULAR_EDIT = x.CREGULAR_EDIT,
                        CREGULAR_TIPS = x.CREGULAR_TIPS,
                        CREGULAR_TIPS_EDIT = x.CREGULAR_TIPS,
                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                        CIS_SERVICE_CHECK_EDIT = x.CIS_SERVICE_CHECK_EDIT,
                        CSERVICE = x.CSERVICE,
                        CSERVICE_EDIT = x.CSERVICE_EDIT,
                        CIS_MUST_UPLOAD_IMG=x.CIS_MUST_UPLOAD_IMG,
                        CIS_MUST_UPLOAD_IMG_EDIT=x.CIS_MUST_UPLOAD_IMG_EDIT,
                        CIS_SHOW_UPLOAD_IMG=x.CIS_SHOW_UPLOAD_IMG,
                        CIS_SHOW_UPLOAD_IMG_EDIT=x.CIS_SHOW_UPLOAD_IMG_EDIT,
                        CIS_INTERVAL= x.CIS_INTERVAL,
                        CIS_INTERVAL_EDIT=x.CIS_INTERVAL_EDIT
                    }).ToList();
                    var hlogrst = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_H_LOG>(hlog).ExecuteCommand();
                    if (hlogrst != 1)
                    {
                        fr.Success = false;
                        fr.Content = "模板变更日志保存失败！";
                        return fr;
                    }
                    var dlogrst = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D_LOG>(dlist).ExecuteCommand();
                    if (dlogrst != dlist.Count)
                    {
                        fr.Success = false;
                        fr.Content = "模板项目变更日志保存失败！";
                        return fr;
                    }

                    fr.Success = true;
                    fr.Content = "模板新增成功！";
                }
                else
                {
                    //模板ID不存在，说明是新增的模板
                    TBL_EAM_PM_TEMPLATE newtemp = new TBL_EAM_PM_TEMPLATE();
                    newtemp.CID = item.TempInfo.CTEMP_ID;
                    newtemp.CTEMP_NO = item.TempInfo.CTEMP_NO;
                    newtemp.CTEMP_NAME = item.TempInfo.CTEMP_NAME;
                    newtemp.CTEMP_DESC = item.TempInfo.CTEMP_DESC;
                    newtemp.CTEMP_VERSION = item.TempInfo.CTEMP_VERSION;
                    newtemp.CNEED_PZ_CONFIRM = item.TempInfo.CNEED_PZ_CONFIRM;
                    newtemp.CTEMPLATE_TYPE = item.TempInfo.CTEMPLATE_TYPE;
                    newtemp.CTYPE = item.TempInfo.CTYPE;
                    newtemp.CNEED_GY_CONFIRM = item.TempInfo.CNEED_GY_CONFIRM;//是否工艺确认
                    newtemp.CNEED_MAINTENANCE = item.TempInfo.CNEED_MAINTENANCE;//是否保养表
                    List<TBL_EAM_PM_TEMPLATE_ITEMS> newtemplist = item.TempItems.Select(x => new TBL_EAM_PM_TEMPLATE_ITEMS
                    {
                        CTEMP_ID = newtemp.CID,
                        CITEM_NO = x.CITEM_NO,
                        CITEM_NAME = x.CITEM_NAME_EDIT,
                        CITEM_DESC = x.CITEM_DESC_EDIT,
                        CSEQ = x.CSEQ_EDIT,
                        CITEM_FREQ = x.CITEM_FREQ_EDIT,
                        CITEM_TAG = x.CITEM_TAG_EDIT,
                        CDEFAULT_VALUE = x.CDEFAULT_VALUE_EDIT,
                        CSTANDARD_VALUE = x.CSTANDARD_VALUE_EDIT,
                        CALARM_MAX = x.CALARM_MAX_EDIT,
                        CALARM_MIN = x.CALARM_MIN_EDIT,
                        CWARM_MAX = x.CWARM_MAX_EDIT,
                        CWARM_MIN = x.CWARM_MIN_EDIT,
                        CLIST_SOURCE = x.CLIST_SOURCE_EDIT,
                        CINPUT_TYPE = x.CINPUT_TYPE_EDIT,
                        CUNIT = x.CUNIT_EDIT,
                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD_EDIT,
                        CIS_KEY_ITEM = x.CIS_KEY_ITEM_EDIT,
                        CIS_MUST = x.CIS_MUST_EDIT,
                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT_EDIT,
                        CIS_REGULAR = x.CIS_REGULAR_EDIT,
                        CREGULAR = x.CREGULAR_EDIT,
                        CREGULAR_TIPS = x.CREGULAR_TIPS_EDIT,
                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK_EDIT,
                        CSERVICE = x.CSERVICE_EDIT,
                        CIS_MUST_UPLOAD_IMG = x.CIS_MUST_UPLOAD_IMG_EDIT,
                        CIS_SHOW_UPLOAD_IMG = x.CIS_SHOW_UPLOAD_IMG_EDIT,
                        CIS_INTERVAL = x.CIS_INTERVAL_EDIT
                    }).ToList();
                    //直接保存即可
                    var newtemprst = NDB.Insertable<TBL_EAM_PM_TEMPLATE>(newtemp).ExecuteCommand();
                    if (newtemprst != 1)
                    {
                        fr.Success = false;
                        fr.Content = "模板数据新增失败！";
                        return fr;
                    }
                    var newitemrst = NDB.Insertable<TBL_EAM_PM_TEMPLATE_ITEMS>(newtemplist).ExecuteCommand();
                    if (newitemrst != newtemplist.Count)
                    {
                        fr.Success = false;
                        fr.Content = "模板项目数据新增失败！";
                        return fr;
                    }

                    //1.将记录添加到版本变更日志中去
                    TBL_EAM_PM_TEMP_CHANGE_H_LOG hlog = new TBL_EAM_PM_TEMP_CHANGE_H_LOG();
                    hlog.CTEMP_ID = item.TempInfo.CTEMP_ID;
                    hlog.CTEMP_NO = item.TempInfo.CTEMP_NO;
                    hlog.CTEMP_NAME = item.TempInfo.CTEMP_NAME;
                    hlog.CTEMP_DESC = item.TempInfo.CTEMP_DESC;
                    hlog.CCHANGE_TIME = item.TempInfo.CCHANGE_TIME;
                    hlog.CCHANGE_USER_NO = item.TempInfo.CCHANGE_USER_NO;
                    hlog.CCHANGE_REMARK = item.TempInfo.CCHANGE_REMARK;
                    hlog.CAUDIT_REMARK = item.TempInfo.CAUDIT_REMARK;
                    hlog.CAUDIT_STATUS = item.TempInfo.CAUDIT_STATUS;
                    hlog.CAUDIT_USER_NO = item.TempInfo.CAUDIT_USER_NO;
                    hlog.CTEMP_VERSION = item.TempInfo.CTEMP_VERSION;
                    List<TBL_EAM_PM_TEMP_CHANGE_D_LOG> dlist = item.TempItems.Select(x => new TBL_EAM_PM_TEMP_CHANGE_D_LOG
                    {
                        CHID = hlog.CID,
                        CTEMP_ID = x.CTEMP_ID,
                        CITEM_ID = x.CITEM_ID,
                        CITEM_NO = x.CITEM_NO,
                        CITEM_NAME = x.CITEM_NAME,
                        CITEM_NAME_EDIT = x.CITEM_NAME_EDIT,
                        CITEM_DESC = x.CITEM_DESC,
                        CITEM_DESC_EDIT = x.CITEM_DESC_EDIT,
                        CSEQ = x.CSEQ,
                        CSEQ_EDIT = x.CSEQ_EDIT,
                        CITEM_FREQ = x.CITEM_FREQ,
                        CITEM_FREQ_EDIT = x.CITEM_FREQ_EDIT,
                        CITEM_TAG = x.CITEM_TAG,
                        CITEM_TAG_EDIT = x.CITEM_TAG_EDIT,
                        CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                        CDEFAULT_VALUE_EDIT = x.CDEFAULT_VALUE_EDIT,
                        CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                        CSTANDARD_VALUE_EDIT = x.CSTANDARD_VALUE_EDIT,
                        CALARM_MAX = x.CALARM_MAX,
                        CALARM_MAX_EDIT = x.CALARM_MAX_EDIT,
                        CALARM_MIN = x.CALARM_MIN,
                        CALARM_MIN_EDIT = x.CALARM_MIN_EDIT,
                        CWARM_MAX = x.CWARM_MAX,
                        CWARM_MAX_EDIT = x.CWARM_MAX_EDIT,
                        CWARM_MIN = x.CWARM_MIN,
                        CWARM_MIN_EDIT = x.CWARM_MIN_EDIT,
                        CLIST_SOURCE = x.CLIST_SOURCE,
                        CLIST_SOURCE_EDIT = x.CLIST_SOURCE_EDIT,
                        CINPUT_TYPE = x.CINPUT_TYPE,
                        CINPUT_TYPE_EDIT = x.CINPUT_TYPE_EDIT,
                        CUNIT = x.CUNIT,
                        CUNIT_EDIT = x.CUNIT_EDIT,
                        CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                        CIS_SHOW_STANDARD_EDIT = x.CIS_SHOW_STANDARD_EDIT,
                        CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                        CIS_KEY_ITEM_EDIT = x.CIS_KEY_ITEM_EDIT,
                        CIS_MUST = x.CIS_MUST,
                        CIS_MUST_EDIT = x.CIS_MUST_EDIT,
                        CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                        CIS_CHECK_RESULT_EDIT = x.CIS_CHECK_RESULT_EDIT,
                        CIS_REGULAR = x.CIS_REGULAR,
                        CIS_REGULAR_EDIT = x.CIS_REGULAR_EDIT,
                        CREGULAR = x.CREGULAR,
                        CREGULAR_EDIT = x.CREGULAR_EDIT,
                        CREGULAR_TIPS = x.CREGULAR_TIPS,
                        CREGULAR_TIPS_EDIT = x.CREGULAR_TIPS,
                        CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                        CIS_SERVICE_CHECK_EDIT = x.CIS_SERVICE_CHECK_EDIT,
                        CSERVICE = x.CSERVICE,
                        CSERVICE_EDIT = x.CSERVICE_EDIT,
                        CIS_MUST_UPLOAD_IMG=x.CIS_MUST_UPLOAD_IMG,
                        CIS_MUST_UPLOAD_IMG_EDIT=x.CIS_MUST_UPLOAD_IMG_EDIT,
                        CIS_SHOW_UPLOAD_IMG=x.CIS_SHOW_UPLOAD_IMG,
                        CIS_SHOW_UPLOAD_IMG_EDIT=x.CIS_SHOW_UPLOAD_IMG_EDIT,
                        CIS_INTERVAL=x.CIS_INTERVAL,
                        CIS_INTERVAL_EDIT=x.CIS_INTERVAL_EDIT
                    }).ToList();
                    var hlogrst = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_H_LOG>(hlog).ExecuteCommand();
                    if (hlogrst != 1)
                    {
                        fr.Success = false;
                        fr.Content = "模板变更日志保存失败！";
                        return fr;
                    }
                    var dlogrst = NDB.Insertable<TBL_EAM_PM_TEMP_CHANGE_D_LOG>(dlist).ExecuteCommand();
                    if (dlogrst != dlist.Count)
                    {
                        fr.Success = false;
                        fr.Content = "模板项目变更日志保存失败！";
                        return fr;
                    }

                    fr.Success = true;
                    fr.Content = "模板新增成功！";
                }

                NDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_H>().Where(x => x.CID == item.TempInfo.CID).ExecuteCommand();
                NDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == item.TempInfo.CID).ExecuteCommand();
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        string GetAuditStateZH(int Code, List<ModelKeyValue> lists = null)
        {
            if (lists == null || lists.Count < 1)
            {
                lists = GetAuditStatusList();
            }
            if (lists.Where(x => x.Key == Code.ToString()).Any())
            {
                return lists.First(x => x.Key == Code.ToString()).Value;
            }
            else
                return Code.ToString();
        }

        List<ModelKeyValue> GetAuditStatusList()
        {
            return new List<ModelKeyValue>
            {
                new ModelKeyValue { Key = "0", Value = "待提交" },
                new ModelKeyValue { Key = "1", Value = "待审核" },
                new ModelKeyValue { Key = "2", Value = "已通过" },
                new ModelKeyValue { Key = "3", Value = "已驳回" }
            };
        }

        [HttpGet]
        public List<ModelKeyValue> GetInputTypes()
        {
            List<ModelKeyValue> returnlist = new List<ModelKeyValue>();
            returnlist.Add(new ModelKeyValue() { Key = "TEXT", Value = "文本" });
            returnlist.Add(new ModelKeyValue() { Key = "NUMB", Value = "数字" });
            returnlist.Add(new ModelKeyValue() { Key = "CHECKBOX", Value = "复选框" });
            returnlist.Add(new ModelKeyValue() { Key = "COMBOX", Value = "下拉框" });
            returnlist.Add(new ModelKeyValue() { Key = "COMBOX_ADD", Value = "可新增下拉框" });
            returnlist.Add(new ModelKeyValue() { Key = "MULTYCOMBOX", Value = "多选下拉框" });
            returnlist.Add(new ModelKeyValue() { Key = "MULTYCOMBOX_ADD", Value = "可新增多选下拉框" });
            return returnlist;
        }

        string GetInputsStr(List<ModelKeyValue> lists = null)
        {
            if (lists == null || lists.Count < 1)
            {
                lists = GetInputTypes();
            }
            return string.Join(",", lists.Select(x => x.Value).ToArray());
        }

        ModelKeyValue GetInputTypeByKey(string Code, List<ModelKeyValue> lists = null)
        {
            if (lists == null || lists.Count < 1)
            {
                lists = GetInputTypes();
            }
            if (lists.Where(x => x.Key == Code).Any())
            {
                return lists.First(x => x.Key == Code);
            }
            else
                return null;//new ModelKeyValue();
        }

        public class GETALLTEMP_OBJ
        {
            public long? CTEMP_ID { get; set; }
            public string CTEMP_NO { get; set; }
            public string CTEMP_NAME { get; set; }
            public string CTEMP_DESC { get; set; }
            public string CTEMP_VERSION { get; set; }
            public string CWC_NO { get; set; }
            public string CWC_NAME { get; set; }
            public int CWC_NUMBER { get; set; }
            public string CPROCESS_NO { get; set; }
            public string CPROCESS_NAME { get; set; }
            public int CAUDIT_STATUS { get; set; }
            public string CTEMP_STATE { get; set; }
            public DateTime CDATETIME_CREATED { get; set; }
            public string CTEMPLATE_TYPE { get; set; }

            /// <summary>
            /// 品质确认 1：需要 0：不需要
            /// </summary>
            public int CNEED_PZ_CONFIRM { get; set; }
            /// <summary>
            /// 0设备点检，1生产部点检，默认0
            /// </summary>
            public int CTYPE { get; set; } 
        }

        /// <summary>
        /// 获取所有模板
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic GetAllTemp(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        var statulist = GetAuditStatusList();
                        int totalcount = 0;
                        var notexistlink = NDB
                            .Queryable<TBL_EAM_PM_TEMP_WC_LINK>()
                            .InnerJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                            .InnerJoin<TBL_EAM_PM_TEMPLATE>((a, b, c) => a.CTEMP_ID == c.CID)
                            .Where((a, b, c) => SqlFunc.IsNullOrEmpty(b.CWC_NO) || SqlFunc.IsNullOrEmpty(c.CTEMP_NO))
                            .Select((a, b, c) => a.CID)
                            .ToArray();
                        if (notexistlink.Length > 0)
                        {
                            NDB.Deleteable<TBL_EAM_PM_TEMP_WC_LINK>().Where(x => SqlFunc.ContainsArray(notexistlink, x.CID)).ExecuteCommand();
                        }

                        long cwcId = 0;
                        if (obj.Workshop != "")
                        {
                            var data = NDB.Queryable<TBL_BD_WC>().Where(it => it.CWC_NO == obj.Workshop).ToList();
                            cwcId = data[0].CID;
                        }

                        var list = NDB.Queryable<TBL_EAM_PM_TEMPLATE>()
                            .LeftJoin<TBL_EAM_PM_TEMP_CHANGE_H>((a, b) => a.CID == b.CTEMP_ID)
                            .LeftJoin<TBL_SYS_DICTIONARY>((a, b, c) => a.CTEMPLATE_TYPE == c.CDIC_CODE)

                            // 增加车间过滤条件
                            .LeftJoin<TBL_EAM_PM_TEMP_WC_LINK>((a, b, c, d) => a.CID == d.CTEMP_ID)
                            .LeftJoin<TBL_BD_WC>((a, b, c, d, e) => e.CID == d.CWC_ID)
                            .WhereIF(obj.Status?.Count > 0, (a, b, c, d, e) => SqlFunc.ContainsArray(obj.Status, SqlFunc.IsNull(b.CAUDIT_STATUS, -1)))
                            .Where((a, b, c, d, e) => a.CTEMP_NAME.Contains(obj.Condition) || a.CTEMP_NO.Contains(obj.Condition))
                            .WhereIF(obj.TemplateType != "", (a, b, c, d, e) => a.CTEMPLATE_TYPE == obj.TemplateType)
                            // 车间编码过滤条件
                            .WhereIF(cwcId != 0, (a, b, c, d, e) => e.CPARENT == cwcId)
                            .GroupBy((a, b, c) => new {a.CID, a.CTEMP_NO, a.CTEMP_NAME, a.CTEMP_DESC, c.CDIC_NAME, a.CTEMP_VERSION, a.CNEED_PZ_CONFIRM, a.CTYPE, b.CAUDIT_STATUS, a.CDATETIME_CREATED})
                            .Select((a, b, c, d, e) => new GETALLTEMP_OBJ
                            {
                                CTEMP_ID = a.CID,
                                CTEMP_NO = a.CTEMP_NO,
                                CTEMP_NAME = a.CTEMP_NAME,
                                CTEMP_DESC = a.CTEMP_DESC,
                                CTEMPLATE_TYPE = c.CDIC_NAME,
                                CTEMP_VERSION = a.CTEMP_VERSION,
                                CAUDIT_STATUS = SqlFunc.IsNull(b.CAUDIT_STATUS, -1),
                                CTEMP_STATE = "已发布",
                                CNEED_PZ_CONFIRM = a.CNEED_PZ_CONFIRM,
                                CTYPE = a.CTYPE,
                                CWC_NUMBER = SqlFunc.Subqueryable<TBL_EAM_PM_TEMP_WC_LINK>().Where(s => s.CTEMP_ID == a.CID).Count()
                            })
                            .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                            .ToPageList(obj.PageIndex, obj.PageSize, ref totalcount);

                        var newdatas = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>()
                            .LeftJoin<TBL_EAM_PM_TEMPLATE>((a, b) => a.CTEMP_ID == b.CID)
                            .Where((a, b) => b.CID == null)
                            .Select((a, b) => new GETALLTEMP_OBJ
                            {
                                CTEMP_ID = a.CTEMP_ID,
                                CTEMP_NO = a.CTEMP_NO,
                                CTEMP_NAME = a.CTEMP_NAME,
                                CTEMP_DESC = a.CTEMP_DESC,
                                CTEMP_VERSION = a.CTEMP_VERSION,
                                CNEED_PZ_CONFIRM = a.CNEED_PZ_CONFIRM,
                                CWC_NO = "尚未关联",
                                CWC_NAME = "尚未关联",
                                CPROCESS_NO = "尚未关联",
                                CPROCESS_NAME = "尚未关联",
                                CAUDIT_STATUS = a.CAUDIT_STATUS,
                                CTEMP_STATE = "新导入，审核中",
                                CTYPE = b.CTYPE,
                            }).ToList();
                        list.AddRange(newdatas);

                        foreach (var item in list)
                        {
                            if (item.CAUDIT_STATUS != -1)
                            {
                                if (item.CTEMP_STATE == "已发布")
                                {
                                    item.CTEMP_STATE += $"  存在变更：{GetAuditStateZH(item.CAUDIT_STATUS, statulist)}";
                                }
                                else
                                {
                                    item.CTEMP_STATE += $"  审核结果：{GetAuditStateZH(item.CAUDIT_STATUS, statulist)}";
                                }
                            }
                        }

                        rst.TotalRows = totalcount;
                        rst.Datas = list;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取所有工作中心
        /// </summary>
        [HttpPost]
        public dynamic GetAllWc(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var datas = NDB.Queryable<TBL_BD_WC>()
                                            .LeftJoin<TBL_BD_PROCESS>((a, b) => a.CPROCESS_ID == b.CID)
                                            .Where((a, b) =>
                                                    a.CWC_NO.Contains(obj.Condition) || a.CWC_NAME.Contains(obj.Condition)
                                                    )
                                            .OrderBy((a, b) => a.CWC_NO)
                                            .Select((a, b) => new
                                            {
                                                CID = a.CID,
                                                CWC_NO = a.CWC_NO,
                                                CWC_NAME = a.CWC_NAME,
                                                CPROCESS_NO = SqlFunc.IsNull(b.CPROCESS_NO, "尚未关联"),
                                                CPROCESS_NAME = SqlFunc.IsNull(b.CPROCESS_NAME, "尚未关联")
                                            })
                                            .ToPageList(obj.PageIndex, obj.PageSize, ref totalcount);
                        rst.TotalRows = totalcount;
                        rst.Datas = datas;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetTempWorkingDtl(long TempID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        if (!NDB.Queryable<TBL_EAM_PM_TEMPLATE>().Where(x => x.CID == TempID).Any())
                        {
                            rst.Success = false;
                            rst.Content = "当前模板无已发布版本！";
                            return rst;
                        }
                        List<ModelKeyValue> typelist = GetInputTypes();
                        var rstdata = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>().Where(x => x.CTEMP_ID == TempID).ToList();
                        foreach (var item in rstdata)
                        {
                            var ty = GetInputTypeByKey(item.CINPUT_TYPE, typelist);
                            item.CINPUT_TYPE_ZH = ty == null ? "" : ty.Value;

                        }
                        rst.Datas = rstdata.OrderBy(x => x.CSEQ).ToList();
                        rst.Success = true;
                        rst.Content = $"获取到{rstdata.Count}条详细信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetTempVersionLog(string TempNO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> statulist = GetAuditStatusList();
                        var newdatas = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H_LOG>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CCHANGE_USER_NO == b.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c) => a.CAUDIT_USER_NO == c.CUSER_NAME)
                            .Where((a) => a.CTEMP_NO == TempNO)
                            .Select((a, b, c) => new TBL_EAM_PM_TEMP_CHANGE_H_LOG
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CCHANGE_USER_NAME = b.CDISPLAY_NAME,
                                CAUDIT_USER_NAME = c.CDISPLAY_NAME
                            }).ToList();
                        if (newdatas.Count < 1)
                        {
                            rst.Success = false;
                            rst.Content = "当前模板暂无变更记录！";
                            return rst;
                        }
                        foreach (var item in newdatas)
                        {
                            item.CAUDIT_STATUS_ZH = GetAuditStateZH(item.CAUDIT_STATUS, statulist);
                        }
                        rst.TotalRows = newdatas.Count;
                        rst.Datas = newdatas;
                        rst.Content = $"查询到{newdatas.Count}条变更记录！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetTempVersionLogDtl(long HID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<ModelKeyValue> typelist = GetInputTypes();

                        var rstdata = NDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_D_LOG>().Where(x => x.CHID == HID).ToList();
                        foreach (var item in rstdata)
                        {
                            var ty = GetInputTypeByKey(item.CINPUT_TYPE, typelist);
                            item.CINPUT_TYPE_ZH = ty == null ? "" : ty.Value;
                            var tye = GetInputTypeByKey(item.CINPUT_TYPE_EDIT, typelist);
                            item.CINPUT_TYPE_EDIT_ZH = tye == null ? "" : tye.Value;
                        }
                        rst.Datas = rstdata.OrderBy(x => x.CSEQ).ToList();
                        rst.Success = true;
                        rst.Content = $"获取到{rstdata.Count}条详细信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 批量绑定模板设备
        /// </summary>
        [HttpPost]
        public dynamic UpdateTempWc(UPDATE_TEMP_WC obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        if (obj.WC_ID.Length < 1)
                        {
                            rst.Success = false;
                            rst.Content = "绑定工作中心不能为空！";
                            return rst;
                        }
                        var olds = NDB.Queryable<TBL_EAM_PM_TEMP_WC_LINK>().Where(x => x.CTEMP_ID == obj.TEMP_ID).ToList();

                        //var delold = NDB.Deleteable<TBL_EAM_PM_TEMP_WC_LINK>()
                        //    .Where(x => x.CTEMP_ID==obj.TEMP_ID).ExecuteCommand();
                        List<TBL_EAM_PM_TEMP_WC_LINK> linklists = new List<TBL_EAM_PM_TEMP_WC_LINK>();
                        foreach (var item in obj.WC_ID)
                        {
                            var old = olds.FirstOrDefault(x => x.CWC_ID == item);
                            if (old == null)
                            {
                                TBL_EAM_PM_TEMP_WC_LINK additem = new TBL_EAM_PM_TEMP_WC_LINK();
                                additem.CWC_ID = item;
                                additem.CTEMP_ID = obj.TEMP_ID;
                                linklists.Add(additem);
                            }
                        }
                        NDB.Insertable<TBL_EAM_PM_TEMP_WC_LINK>(linklists).ExecuteCommand();

                        //新增模板任务

                        var items = NDB.Queryable<TBL_EAM_PM_TEMPLATE, TBL_EAM_PM_TEMPLATE_ITEMS>((a, b) => new object[] { JoinType.Inner, a.CID == b.CTEMP_ID })
                            .Where((a, b) => a.CID == obj.TEMP_ID && !b.CITEM_FREQ.Contains("次/班") && !b.CITEM_FREQ.Contains("次/天") && b.CIS_INTERVAL == true)
                            .Select((a, b) => new TBL_EAM_PM_TEMPLATE_ITEMS
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(b.CID),
                                CTEMP_NO = a.CTEMP_NO,
                                CTEMP_NAME = a.CTEMP_NAME
                            }).ToList();

                        if (items.Count > 0)
                        {
                            var wcIds = linklists.Select(x => x.CWC_ID).ToList();
                            var wcList = NDB.Queryable<TBL_BD_WC>().Where(x => wcIds.Contains(x.CID)).ToList();
                            var tool = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                            var freqs = items.Select(x => x.CITEM_FREQ).Distinct().ToList();
                            List<TBL_EAM_PM_INSPECTION_H> tasklist = new List<TBL_EAM_PM_INSPECTION_H>();
                            List<TBL_EAM_PM_INSPECTION_D> itemlist = new List<TBL_EAM_PM_INSPECTION_D>();

                            foreach (var freq in freqs)
                            {
                                //遍历频率将任务时间计算出来,并生成任务。大于班次和天的保养周期，执行保养任务的任务时间为一个班次12个小时，并且都在白班执行
                                int hours = 0;
                                if (freq.Contains("次/月"))
                                {
                                    var aa = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR_NEW]('{freq}') 'FREQ_HOUR'");
                                    hours = (int)aa.Rows[0]["FREQ_HOUR"];
                                }
                                else
                                {
                                    var aa = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR]('{freq}',GETDATE()) 'FREQ_HOUR'");
                                    hours = (int)aa.Rows[0]["FREQ_HOUR"];
                                }
                                //计算出间隔时间的一半时间，设置一半时间所在日期的上午8点为执行任务开始时间，晚上20点为任务结束时间
                                var halfhour = hours / 2;
                                var startTime = DateTime.Now.AddHours(halfhour).Date.AddHours(8);
                                var endTime = startTime.AddHours(12);

                                foreach (var w in wcIds)
                                {
                                    var wc = wcList.FirstOrDefault(x => x.CID == w);
                                    var items1 = items.Where(x => x.CITEM_FREQ == freq).ToList();
                                    var task = new TBL_EAM_PM_INSPECTION_H();
                                    task.CID = YitIdHelper.NextId();
                                    task.CBASE_TASK_NO = YitIdHelper.NextId().ToString();//await tool.GetCodeByRule("RULE_MAINTAIN_TASK");
                                    task.CTASK_NO = task.CBASE_TASK_NO;
                                    task.CTEMP_NAME = items1[0].CTEMP_NAME;
                                    task.CTEMP_NO = items1[0].CTEMP_NO;
                                    task.CTEMP_ID = items1[0].CTEMP_ID;
                                    task.CTASK_TYPE = "自动任务";
                                    task.CTASK_TAG = wc.CWC_NO + "->" + freq + "--点检任务";
                                    task.CTASK_STATUS = 0;
                                    task.CWC_ID = w;
                                    task.CCHECK_STATUS = 0;
                                    task.CTASK_CREATED_TIME = DateTime.Now;
                                    task.CTASK_STAND_TIME_S = startTime;
                                    task.CTASK_STAND_TIME_E = endTime;
                                    task.CIS_INTERVAL = true;
                                    task.CRESULT = "待检";
                                    tasklist.Add(task);

                                    foreach (var item in items1)
                                    {
                                        var taskitem = new TBL_EAM_PM_INSPECTION_D();
                                        taskitem.CTEMP_ID = item.CTEMP_ID;
                                        taskitem.CHID = task.CID;
                                        taskitem.CITEM_ID = item.CID;
                                        taskitem.CALARM_MAX = item.CALARM_MAX;
                                        taskitem.CALARM_MIN = item.CALARM_MIN;
                                        taskitem.CDEFAULT_VALUE = item.CDEFAULT_VALUE;
                                        taskitem.CINPUT_TYPE = item.CINPUT_TYPE;
                                        taskitem.CIS_CHECK_RESULT = item.CIS_CHECK_RESULT;
                                        taskitem.CIS_KEY_ITEM = item.CIS_KEY_ITEM;
                                        taskitem.CIS_MUST = item.CIS_MUST;
                                        taskitem.CIS_REGULAR = item.CIS_REGULAR;
                                        taskitem.CIS_SERVICE_CHECK = item.CIS_SERVICE_CHECK;
                                        taskitem.CIS_SHOW_STANDARD = item.CIS_SHOW_STANDARD;
                                        taskitem.CITEM_DESC = item.CITEM_DESC;
                                        taskitem.CITEM_FREQ = item.CITEM_FREQ;
                                        taskitem.CITEM_NAME = item.CITEM_NAME;
                                        taskitem.CITEM_NO = item.CITEM_NO;
                                        taskitem.CITEM_TAG = item.CITEM_TAG;
                                        taskitem.CLIST_SOURCE = item.CLIST_SOURCE;
                                        taskitem.CREGULAR = item.CREGULAR;
                                        taskitem.CREGULAR_TIPS = item.CREGULAR_TIPS;
                                        taskitem.CSEQ = item.CSEQ;
                                        taskitem.CSERVICE = item.CSERVICE;
                                        taskitem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                                        taskitem.CUNIT = item.CUNIT;
                                        taskitem.CWARM_MAX = item.CWARM_MAX;
                                        taskitem.CWARM_MIN = item.CWARM_MIN;
                                        taskitem.CIS_INTERVAL = item.CIS_INTERVAL;
                                        taskitem.CIS_SHOW_UPLOAD_IMG = item.CIS_SHOW_UPLOAD_IMG;
                                        taskitem.CIS_MUST_UPLOAD_IMG = item.CIS_MUST_UPLOAD_IMG;
                                        itemlist.Add(taskitem);
                                    }
                                }
                            }

                            if (tasklist.Count > 0)
                            {
                                NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(tasklist).ExecuteCommand();
                                NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(itemlist).ExecuteCommand();
                            }
                        }

                        rst.Success = true;
                        rst.Content = $"成功更新{obj.WC_ID.Length}台设备的模板信息！";
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 更具模板获取工作中心的数据
        /// </summary>
        [HttpPost]
        public dynamic GetWcByTempId(PageObj1 obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int count = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_WC_LINK, TBL_BD_WC, TBL_BD_WC_PROCESS_LINK, TBL_BD_PROCESS>((a, b, c, d) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, b.CID == c.CWC_ID && c.CSEQ == 1, JoinType.Left, c.CPROCESS_ID == d.CID })
                    .Where((a, b, c, d) => a.CTEMP_ID == obj.TempId && (b.CWC_NO + b.CWC_NAME + SqlFunc.IsNull(d.CPROCESS_NAME, "")).Contains(obj.Condition))
                    .Select((a, b, c, d) => new
                    {
                        CID = b.CID,
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,
                        CPROCESS_NO = SqlFunc.IsNull(d.CPROCESS_NO, "尚未关联"),
                        CPROCESS_NAME = SqlFunc.IsNull(d.CPROCESS_NAME, "尚未关联")
                    }).ToPageList(obj.PageIndex, obj.PageSize, ref count);
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 批量解绑模板设备
        /// </summary>
        [HttpPost]
        public dynamic UnBindingTempWc(UPDATE_TEMP_WC obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas1 = new List<TBL_EAM_PM_INSPECTION_H>();
                var datas2 = new List<TBL_EAM_PM_INSPECTION_D>();
                var datas3 = new List<TBL_SYS_LOG>();
                foreach (var item in obj.WC_ID)
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => x.CTEMP_ID == obj.TEMP_ID && x.CWC_ID == item && x.CTASK_STATUS == 0).ToList();
                    datas1.AddRange(datas);
                    TBL_SYS_LOG log = new TBL_SYS_LOG();
                    log.CUSER_CREATED = CurrentUserName;
                    log.CUSER_MODIFIED = CurrentUserName;
                    log.CLOG_OBJECT = "设备点检解绑";
                    log.CLOG_TYPE = "pm";
                    log.CLOG_RECORD = "设备点检解绑";
                    log.CLOG_REMARK = item.ToString();
                    datas3.Add(log);
                }
                if (datas1.Count > 0)
                {
                    var IDs = datas1.Select(x => x.CID).Distinct().ToList();
                    foreach (var item in IDs)
                    {
                        var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where(x => x.CHID == item).ToList();
                        datas2.AddRange(datas);
                    }
                }
                var result = DBProvider.MainDB.Deleteable<TBL_EAM_PM_TEMP_WC_LINK>().Where(x => x.CTEMP_ID == obj.TEMP_ID && obj.WC_ID.Contains(x.CWC_ID)).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "解除绑定失败！";
                    return rst;
                }
                if (datas1.Count > 0)
                {
                    var result1 = DBProvider.MainDB.Deleteable<TBL_EAM_PM_INSPECTION_H>(datas1).ExecuteCommand();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除要解绑设备的未点检任务失败！";
                        return rst;
                    }
                }
                if (datas2.Count > 0)
                {
                    var result1 = DBProvider.MainDB.Deleteable<TBL_EAM_PM_INSPECTION_D>(datas2).ExecuteCommand();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除要解绑设备的未点检任务项目详细数据失败！";
                        return rst;
                    }
                }
                if (datas3.Count > 0)
                {
                    var result1 = DBProvider.MainDB.Insertable<TBL_SYS_LOG>(datas3).ExecuteCommand();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "插入日志失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "解除绑定成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 未选设备
        /// </summary>
        [HttpGet]
        public dynamic GetNotSelectedWc(long tempId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY, TBL_EAM_PM_TEMP_WC_LINK>((a, b, c) => new object[] {
                            JoinType.Left, a.CWC_TYPE == b.CID, JoinType.Left, (a.CID == c.CWC_ID&&c.CTEMP_ID==tempId) })
                        .Where((a, b, c) => SqlFunc.IsNull(c.CTEMP_ID, 0) == 0 && b.CDIC_CODE== "EQUIPMENT" && (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "") + SqlFunc.IsNull(a.CWC_DESC, "")).Contains(condition))
                        .OrderBy((a, b, c) => a.CWC_NO)
                        .Select((a, b, c) => new
                        {
                            CWC_ID = a.CID,
                            CWC_NO = a.CWC_NO,
                            CWC_NAME = a.CWC_NAME,
                            CPARENT_WC_ID = a.CPARENT,
                            CWC_TYPE_NAME = b.CDIC_NAME
                        }).ToList();
                        rst.Datas = datas;
                        rst.Success = true;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 已选设备
        /// </summary>
        [HttpGet]
        public dynamic GetSelectedWc(long tempId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        var datas = NDB
                            .Queryable<TBL_EAM_PM_TEMP_WC_LINK>()
                            .InnerJoin<TBL_BD_WC>((a, b) => a.CWC_ID == b.CID)
                            .LeftJoin<TBL_SYS_DICTIONARY>((a, b, c) => b.CWC_TYPE == c.CID)
                            .Where((a, b, c) => a.CTEMP_ID == tempId && (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(b.CWC_DESC, "")).Contains(condition))
                            .OrderBy((a, b, c) => b.CWC_NO)
                            .Select((a, b, c) => new
                            {
                                CWC_ID = b.CID,
                                CWC_NO = b.CWC_NO,
                                CWC_NAME = b.CWC_NAME,
                                CPARENT_WC_ID = b.CPARENT,
                                CWC_TYPE_NAME = c.CDIC_NAME
                            })
                            .ToList();
                        rst.Datas = datas;
                        rst.Success = true;
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 模板绑定设备
        /// </summary>
        [HttpPost]
        public dynamic SaveTempWc(UPDATE_TEMP_WC obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        NDB.Deleteable<TBL_EAM_PM_TEMP_WC_LINK>().Where(x => x.CTEMP_ID == obj.TEMP_ID).ExecuteCommand();
                        List<TBL_EAM_PM_TEMP_WC_LINK> linklists = new List<TBL_EAM_PM_TEMP_WC_LINK>();
                        foreach (var item in obj.WC_ID)
                        {
                            TBL_EAM_PM_TEMP_WC_LINK model = new TBL_EAM_PM_TEMP_WC_LINK();
                            model.CTEMP_ID = obj.TEMP_ID;
                            model.CWC_ID = item;
                            model.CUSER_CREATED = CurrentUserName;
                            linklists.Add(model);
                        }
                        NDB.Insertable<TBL_EAM_PM_TEMP_WC_LINK>(linklists).ExecuteCommand();
                        rst.Success = true;
                        rst.Content = "保存成功";
                        NDB.CommitTran();
                        return rst;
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
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 添加模板绑定设备
        /// </summary>
        [HttpPost]
        public dynamic AddTempWc(UPDATE_TEMP_WC obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var linklists = obj.WC_ID
                            .Select(t => new TBL_EAM_PM_TEMP_WC_LINK
                            {
                                CTEMP_ID = obj.TEMP_ID,
                                CWC_ID = t,
                                CUSER_CREATED = CurrentUserName
                            })
                            .ToList();
                        NDB.Insertable(linklists).ExecuteCommand();
                        rst.Success = true;
                        rst.Content = "添加成功";
                        NDB.CommitTran();
                        return rst;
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
        /// 删除模板绑定设备
        /// </summary>
        [HttpPost]
        public dynamic DeleteTempWc(UPDATE_TEMP_WC obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        NDB.Deleteable<TBL_EAM_PM_TEMP_WC_LINK>().Where(t => t.CTEMP_ID == obj.TEMP_ID && SqlFunc.ContainsArray(obj.WC_ID, t.CWC_ID)).ExecuteCommand();
                        rst.Success = true;
                        rst.Content = "删除成功";
                        NDB.CommitTran();
                        return rst;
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
        /// 模板删除
        /// </summary>
        [HttpGet]
        public dynamic DeleteTemp(long tempId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMPLATE>().Where(x => x.CID == tempId).Any())
                {
                    rst.Content = $"模板已经发布过，不能删除";
                    rst.Success = false;
                    return rst;
                }
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_CHANGE_H>().Where(x => x.CTEMP_ID == tempId).First();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到ID为" + tempId + "的模板，不能删除！";
                    return rst;
                }
                var del = DBProvider.MainDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_D>().Where(x => x.CHID == datas.CID).ExecuteCommand();
                if (del < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                var delCount = DBProvider.MainDB.Deleteable<TBL_EAM_PM_TEMP_CHANGE_H>().Where(x => x.CTEMP_ID == tempId).ExecuteCommand();
                if (delCount < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                rst.Content = "删除成功";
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
        /// 修改工作中心表状态禁止生成点检任务
        /// </summary>
        [HttpPost]
        public dynamic UpdateWcState(TBL_BD_WC model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == model.CID).First();
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "未在系统中找到该设备！";
                    return rst;
                }
                if (model.CSTATE != "S")
                {
                    data.CSTATE = "S";
                    data.CROWREMARK = CurrentUserName + "--" + DateTime.Now + "：修改此设备生成点检状态";
                }
                else
                {
                    data.CSTATE = "A";
                    data.CROWREMARK = CurrentUserName + "--" + DateTime.Now + "：修改此设备生成点检状态";
                }
                data.CDATETIME_MODIFIED = DateTime.Now;
                var result = DBProvider.MainDB.Updateable<TBL_BD_WC>(data).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "更新数据成功！";

            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
