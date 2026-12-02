using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.NP.Template.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Nest;
using SqlSugar;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.NP.Template
{
    [Route("api/np/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "NP")]
    public class TemplateController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public TemplateController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public async Task<FunctionResult> GetAllData(long typeId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                List<long> list = new List<long>();
                string user = CurrentUserName;
                if (typeId == 0)
                {
                    List<TBL_NP_TEMPLATE_TYPE> listType = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE, TBL_NP_TEMPLATE_TYPE_PERMISSION>((a, b) => new object[] {
                    JoinType.Inner, a.CID==b.CTEMPLATE_TYPE_ID}).Where((a, b) => b.CUSER_ID == user)
                     .Select((a, b) => new TBL_NP_TEMPLATE_TYPE { CID = a.CID }).ToListAsync();
                    foreach (var item in listType)
                    {
                        list.Add(item.CID);
                    }
                    if (list.Count > 0)
                    {
                        var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CTEMPLATE_TYPE_ID == b.CID, JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                        .Where(a => a.CIS_NEW == "Y" && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME + SqlFunc.IsNull(a.CTEMPLATE_DESC, "")+ (SqlFunc.IsNull(a.CTEMP_CONTROL_CODE, ""))).Contains(condition))
                        .Where(a => list.Contains(a.CTEMPLATE_TYPE_ID))
                        .Select((a, b, c, d) => new TBL_NP_TEMPLATE_CHANGE
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME,
                            CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                            CAUDIT_USER_NAME = d.CDISPLAY_NAME
                        })
                        .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
                        .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                        rst.TotalRows = totalCount;
                        rst.Datas = datas;
                    }
                }
                else
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CTEMPLATE_TYPE_ID == b.CID, JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                    .Where(a => a.CIS_NEW == "Y" && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME + SqlFunc.IsNull(a.CTEMPLATE_DESC, "")+ (SqlFunc.IsNull(a.CTEMP_CONTROL_CODE, ""))).Contains(condition))
                    .WhereIF(typeId != 0, a => a.CTEMPLATE_TYPE_ID == typeId)
                    .Select((a, b, c, d) => new TBL_NP_TEMPLATE_CHANGE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME,
                        CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                        CAUDIT_USER_NAME = d.CDISPLAY_NAME
                    })
                    .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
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
        /// 模板导入
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Import(IMPORT_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(obj.TempInfo.CTEMPLATE_NAME))
                        {
                            rst.Content = "模板名称不能为空！";
                            rst.Success = false;
                            return rst;
                        }
                        if (obj.TempItems.Count < 1)
                        {
                            rst.Content = "模板项目不能为空！";
                            rst.Success = false;
                            return rst;
                        }
                        var tempnamequery = NDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x => x.CTEMPLATE_NAME.Trim() == obj.TempInfo.CTEMPLATE_NAME.Trim());
                        if (await tempnamequery.AnyAsync())
                        {
                            rst.Content = "模板名称已存在，请修改名称重新导入";
                            rst.Success = false;
                            return rst;
                        }
                        string user = CurrentUserName;
                        DateTime dt = DateTime.Now;
                        TBL_NP_TEMPLATE_CHANGE model = new TBL_NP_TEMPLATE_CHANGE();
                        model.CID = YitIdHelper.NextId();
                        if (obj.TempInfo.CTEMPLATE_TYPE_ID == 1)
                        {
                            model.CTEMPLATE_CODE = await GetCodeByRule("RULE_WS");//生产记录编码规则获取
                        }
                        else if (obj.TempInfo.CTEMPLATE_TYPE_ID == 1)
                        {
                            model.CTEMPLATE_CODE = await GetCodeByRule("RULE_IPQC");//IPQC编码规则获取
                        }
                        else if (obj.TempInfo.CTEMPLATE_TYPE_ID == 5)
                        {
                            model.CTEMPLATE_CODE = await GetCodeByRule("RULE_PL");//物理实验室编码规则获取
                        }
                        else if (obj.TempInfo.CTEMPLATE_TYPE_ID == 6)
                        {
                            model.CTEMPLATE_CODE = await GetCodeByRule("RULE_PRODUCT_INSPECTION");//成品检验编码规则获取  
                        }
                        else if (obj.TempInfo.CTEMPLATE_TYPE_ID == 7)
                        {
                            model.CTEMPLATE_CODE = await GetCodeByRule("RULE_IPQA");//IPQA编码规则获取
                        }
                        else if (obj.TempInfo.CTEMPLATE_TYPE_ID == 9)
                        {
                            model.CTEMPLATE_CODE = await GetCodeByRule("RULE_ASSAY");//化学实验室编码规则获取
                        }
                        else
                        {
                            model.CTEMPLATE_CODE = Guid.NewGuid().ToString("N");
                        }
                        model.CUSER_CREATED = user;
                        model.CDATETIME_CREATED = dt;
                        model.CTEMPLATE_TYPE_ID = obj.TempInfo.CTEMPLATE_TYPE_ID;
                        model.CGROUP_ID = model.CID;
                        model.CDEPARTMENT = obj.TempInfo.CDEPARTMENT;
                        model.CTEMPLATE_NAME = obj.TempInfo.CTEMPLATE_NAME;
                        model.CTEMPLATE_DESC = obj.TempInfo.CTEMPLATE_DESC;
                        model.CTEMPLATE_VERSION = 1.0;
                        model.CIS_NEW = "Y";
                        model.CCHANGE_TIME = dt;
                        model.CCHANGE_USER_ID = user;
                        model.CCHANGE_REMARK = "初次创建";
                        model.CAUDIT_STATUS = 1;//待审核
                        model.CTEMP_CONTROL_CODE = obj.TempInfo.CTEMP_CONTROL_CODE;

                        //获取所有频次
                        List<TBL_QM_FREQUENCY> frequencyList = await NDB.Queryable<TBL_QM_FREQUENCY>().ToListAsync();
                        List<TBL_NP_TEMPLATE_CHANGE_ITEM> dlist = new List<TBL_NP_TEMPLATE_CHANGE_ITEM>();
                        int index = 0;
                        foreach (var item in obj.TempItems)
                        {
                            index++;
                            if (string.IsNullOrWhiteSpace(item.CTEMPLATE_ITEM_NAME))
                            {
                                rst.Success = false;
                                rst.Content = $"第{index}行项目名称不能为空！";
                                return rst;
                            }
                            if (obj.TempInfo.CTEMPLATE_TYPE_ID == 7)//IPQA模板
                            {
                                if (string.IsNullOrWhiteSpace(item.CITEM_FREQ_PERIOD))
                                {
                                    rst.Success = false;
                                    rst.Content = $"第{index}行频次不能为空！";
                                    return rst;
                                }
                                TBL_QM_FREQUENCY frequencyModel = frequencyList.Where(x => x.CREMARK == item.CITEM_FREQ_PERIOD.Trim()).First();
                                if (frequencyModel == null)
                                {
                                    rst.Success = false;
                                    rst.Content = $"第{index}行频次在系统不存在，请先维护频次";
                                    return rst;
                                }
                            }
                            TBL_NP_TEMPLATE_CHANGE_ITEM ditem = new TBL_NP_TEMPLATE_CHANGE_ITEM();
                            ditem.CUSER_CREATED = user;
                            ditem.CDATETIME_CREATED = dt;
                            ditem.CTEMPLATE_CHANGE_ID = model.CID;
                            ditem.CTEMPLATE_ITEM_CODE = ditem.CID.ToString();//模板编码
                            ditem.CTEMPLATE_ITEM_NAME_EDIT = item.CTEMPLATE_ITEM_NAME;
                            ditem.CTEMPLATE_ITEM_DESC_EDIT = item.CTEMPLATE_ITEM_DESC;
                            ditem.CSEQ_EDIT = item.CSEQ;
                            ditem.CTEMPLATE_ITEM_TAG_EDIT = item.CTEMPLATE_ITEM_TAG ?? "";
                            ditem.CSTANDARD_VALUE_TYPE = 0;//静态数据源
                            ditem.CSTANDARD_VALUE_TYPE_EDIT = 0;
                            ditem.CSTANDARD_VALUE_EDIT = item.CSTANDARD_VALUE;
                            ditem.CUNIT_EDIT = item.CUNIT;
                            ditem.CIS_SHOW_STANDARD_EDIT = item.CIS_SHOW_STANDARD;
                            ditem.UPPER_TOLERANCE_EDIT = item.UPPER_TOLERANCE;//公差上限
                            ditem.LOWER_TOLERANCE_EDIT = item.LOWER_TOLERANCE;//公差下限
                            if (item.UPPER_TOLERANCE != null && item.LOWER_TOLERANCE != null)
                            {
                                ditem.CDEVIATION_TYPE = 1;//1浮动公差
                                ditem.CDEVIATION_TYPE_EDIT = 1;//1浮动公差
                            }
                            else
                            {
                                ditem.CDEVIATION_TYPE = 0;//0数值公差（上下值都是固定值）
                                ditem.CDEVIATION_TYPE_EDIT = 0;//0数值公差（上下值都是固定值）
                            }
                            ditem.CIS_SHOW_TOLERANCE = item.CIS_SHOW_TOLERANCE;//是否显示公差
                            ditem.CIS_SHOW_TOLERANCE_EDIT = item.CIS_SHOW_TOLERANCE;//是否显示公差
                            ditem.CSTANDARD_MAX_VALUE_EDIT = item.CSTANDARD_MAX_VALUE;
                            ditem.CSTANDARD_MAX_ALLOW = "Y";
                            ditem.CSTANDARD_MAX_ALLOW_EDIT = "Y";
                            ditem.CSTANDARD_MIN_VALUE_EDIT = item.CSTANDARD_MIN_VALUE;
                            ditem.CSTANDARD_MIN_ALLOW = "Y";
                            ditem.CSTANDARD_MIN_ALLOW_EDIT = "Y";
                            ditem.CALARM_MAX_VALUE_EDIT = item.CALARM_MAX_VALUE;
                            ditem.CALARM_MIN_VALUE_EDIT = item.CALARM_MIN_VALUE;
                            if (item.CDEFAULT_VALUE.IndexOf('$') > -1)
                            {
                                if (item.CDEFAULT_VALUE.IndexOf("$SP$") > -1)
                                {
                                    //存储过程
                                    ditem.CDEFAULT_VALUE_TYPE = 2;
                                    ditem.CDEFAULT_VALUE_TYPE_EDIT = 2;
                                }
                                else
                                {
                                    //MI参数
                                    ditem.CDEFAULT_VALUE_TYPE = 1;
                                    ditem.CDEFAULT_VALUE_TYPE_EDIT = 1;
                                }
                            }
                            else
                            {
                                ditem.CDEFAULT_VALUE_TYPE = 0;//静态数据
                                ditem.CDEFAULT_VALUE_TYPE_EDIT = 0;//静态数据
                            }

                            ditem.CDEFAULT_VALUE_EDIT = item.CDEFAULT_VALUE;//默认值
                            ditem.CINPUT_TYPE_EDIT = item.CINPUT_TYPE;
                            ditem.CLIST_SOURCE_TYPE_EDIT = 0;//静态数据;
                            ditem.CLIST_SOURCE_EDIT = item.CLIST_SOURCE;
                            ditem.CIS_MUST_EDIT = item.CIS_MUST;
                            ditem.CIS_CHECK_RESULT_EDIT = item.CIS_CHECK_RESULT;
                            ditem.CCHECK_WAY = 0;//0正则表达式
                            ditem.CCHECK_WAY_EDIT = 0;//0正则表达式
                            ditem.CCHECK_CONTENT_EDIT = item.CCHECK_CONTENT;
                            ditem.CIS_PHYSICS_LAB_EDIT = item.CIS_PHYSICS_LAB;//是否送检物理实验室
                            ditem.CSUM_FIELD_EDIT = item.CSUM_FIELD;//求和字段
                            ditem.CITEM_FREQ_PERIOD_ID_EDIT = item.CITEM_FREQ_PERIOD_ID;
                            dlist.Add(ditem);
                        }
                        await NDB.BeginTranAsync();
                        var hadd = await NDB.Insertable<TBL_NP_TEMPLATE_CHANGE>(model).ExecuteCommandAsync();
                        if (hadd != 1)
                        {
                            await NDB.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = "模板新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_NP_TEMPLATE_CHANGE_ITEM>(dlist).ExecuteCommandAsync();
                        if (dadd != dlist.Count)
                        {
                            await NDB.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = "模板项目新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"模板【{model.CTEMPLATE_NAME}】导入成功，状态：待审核";
                        await NDB.CommitTranAsync();
                        return rst;
                    }
                    catch (Exception ex)
                    {
                        await NDB.RollbackTranAsync();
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
        /// 模板版本升级
        /// </summary>
        [HttpPost]
        public FunctionResult TemplateChange(IMPORT_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(obj.TempInfo.CTEMPLATE_NAME))
                        {
                            rst.Content = "模板名称不能为空！";
                            rst.Success = false;
                            return rst;
                        }
                        if (string.IsNullOrWhiteSpace(obj.TempInfo.CCHANGE_REMARK))
                        {
                            rst.Content = "变更说明不能为空！";
                            rst.Success = false;
                            return rst;
                        }
                        TBL_NP_TEMPLATE_CHANGE model = NDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_CHANGE>((a, b) => new object[]
                        {
                            JoinType.Inner,a.CGROUP_ID == b.CGROUP_ID
                        }).Where((a,b) => a.CID == obj.TempInfo.CID && b.CIS_NEW=="Y").Select((a,b)=>b).First();
                        if (model == null)
                        {
                            rst.Content = "模板信息获取失败";
                            rst.Success = false;
                            return rst;
                        }
                        if (model.CID != obj.TempInfo.CID)
                        {
                            rst.Content = "当前模板非最新数据，请刷新后再试";
                            rst.Success = false;
                            return rst;
                        }
                        if (model.CAUDIT_STATUS == 1) 
                        {
                            rst.Content = "待审核模板为避免审核数据冲突，无法重复提交！";
                            rst.Success = false;
                            return rst;
                        }
                        var tempnamequery = NDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x => x.CGROUP_ID != model.CGROUP_ID && x.CTEMPLATE_NAME.Trim() == obj.TempInfo.CTEMPLATE_NAME.Trim());
                        if (tempnamequery.Any())
                        {
                            rst.Content = "模板名称已存在，请修改名称重新导入";
                            rst.Success = false;
                            return rst;
                        }

                        string user = CurrentUserName;
                        DateTime dt = DateTime.Now;
                        TBL_NP_TEMPLATE_CHANGE newTemplate = new TBL_NP_TEMPLATE_CHANGE();
                        List<TBL_NP_TEMPLATE_CHANGE_ITEM> list = new List<TBL_NP_TEMPLATE_CHANGE_ITEM>();
                        newTemplate.CUSER_CREATED = user;
                        newTemplate.CDATETIME_CREATED = dt;
                        newTemplate.CTEMPLATE_TYPE_ID = model.CTEMPLATE_TYPE_ID;
                        newTemplate.CGROUP_ID = model.CGROUP_ID;
                        newTemplate.CDEPARTMENT = obj.TempInfo.CDEPARTMENT;
                        newTemplate.CTEMPLATE_CODE = model.CTEMPLATE_CODE;
                        newTemplate.CTEMPLATE_NAME = obj.TempInfo.CTEMPLATE_NAME;
                        newTemplate.CTEMPLATE_DESC = obj.TempInfo.CTEMPLATE_DESC;
                        newTemplate.CTEMPLATE_VERSION = model.CTEMPLATE_VERSION + 1;
                        newTemplate.CIS_NEW = "Y";
                        newTemplate.CAUDIT_STATUS = 1;
                        newTemplate.CCHANGE_TIME = dt;
                        newTemplate.CCHANGE_USER_ID = user;
                        newTemplate.CCHANGE_REMARK = obj.TempInfo.CCHANGE_REMARK;//变更说明
                        newTemplate.CTEMP_CONTROL_CODE = obj.TempInfo.CTEMP_CONTROL_CODE;


                        foreach (var item in obj.TempItems)
                        {
                            TBL_NP_TEMPLATE_CHANGE_ITEM entity = NDB.Queryable<TBL_NP_TEMPLATE_CHANGE_ITEM>().Where(x => x.CID == item.CID).First();
                            if (entity == null)
                            {
                                //新增项目
                                TBL_NP_TEMPLATE_CHANGE_ITEM dtl = new TBL_NP_TEMPLATE_CHANGE_ITEM();
                                dtl.CTEMPLATE_CHANGE_ID = newTemplate.CID;
                                dtl.CTEMPLATE_ITEM_CODE = dtl.CID.ToString();//模板编号
                                dtl.CTEMPLATE_ITEM_NAME_EDIT = item.CTEMPLATE_ITEM_NAME_EDIT;
                                dtl.CTEMPLATE_ITEM_DESC_EDIT = item.CTEMPLATE_ITEM_DESC_EDIT;
                                dtl.CSEQ_EDIT = item.CSEQ_EDIT;
                                dtl.CTEMPLATE_ITEM_TAG_EDIT = item.CTEMPLATE_ITEM_TAG_EDIT;
                                dtl.CSTANDARD_VALUE_TYPE_EDIT = item.CSTANDARD_VALUE_TYPE_EDIT;
                                dtl.CSTANDARD_VALUE_EDIT = item.CSTANDARD_VALUE_EDIT;
                                dtl.CUNIT_EDIT = item.CUNIT_EDIT;
                                dtl.CIS_SHOW_STANDARD_EDIT = item.CIS_SHOW_STANDARD_EDIT;
                                dtl.CDEVIATION_TYPE_EDIT = item.CDEVIATION_TYPE_EDIT;

                                dtl.UPPER_TOLERANCE_EDIT = item.UPPER_TOLERANCE_EDIT;//上公差
                                dtl.LOWER_TOLERANCE_EDIT = item.LOWER_TOLERANCE_EDIT;//下公差

                                if (item.LOWER_TOLERANCE_EDIT != null && item.LOWER_TOLERANCE_EDIT != null)
                                {
                                    dtl.CDEVIATION_TYPE_EDIT = 1;//1浮动公差
                                }
                                else
                                {
                                    dtl.CDEVIATION_TYPE_EDIT = 0;//0数值公差（上下值都是固定值）
                                }
                                dtl.CIS_SHOW_TOLERANCE_EDIT = item.CIS_SHOW_TOLERANCE_EDIT;//是否显示公差

                                dtl.CSTANDARD_MAX_VALUE_EDIT = item.CSTANDARD_MAX_VALUE_EDIT;
                                dtl.CSTANDARD_MAX_ALLOW_EDIT = item.CSTANDARD_MAX_ALLOW_EDIT ?? "Y";
                                dtl.CSTANDARD_MIN_VALUE_EDIT = item.CSTANDARD_MIN_VALUE_EDIT;
                                dtl.CSTANDARD_MIN_ALLOW_EDIT = item.CSTANDARD_MIN_ALLOW_EDIT ?? "Y";
                                dtl.CALARM_MAX_VALUE_EDIT = item.CALARM_MAX_VALUE_EDIT;
                                dtl.CALARM_MIN_VALUE_EDIT = item.CALARM_MIN_VALUE_EDIT;
                                if (item.CDEFAULT_VALUE_EDIT.IndexOf('$') > -1)
                                {
                                    if (item.CDEFAULT_VALUE_EDIT.IndexOf("$SP$") > -1)
                                    {
                                        //存储过程
                                        dtl.CDEFAULT_VALUE_TYPE_EDIT = 2;
                                    }
                                    else
                                    {
                                        //MI参数
                                        dtl.CDEFAULT_VALUE_TYPE_EDIT = 1;
                                    }
                                }
                                else
                                {
                                    dtl.CDEFAULT_VALUE_TYPE_EDIT = 0;//静态数据
                                }
                                dtl.CDEFAULT_VALUE_EDIT = item.CDEFAULT_VALUE_EDIT;
                                dtl.CINPUT_TYPE_EDIT = item.CINPUT_TYPE_EDIT;
                                dtl.CLIST_SOURCE_TYPE_EDIT = item.CLIST_SOURCE_TYPE_EDIT;
                                dtl.CLIST_SOURCE_EDIT = item.CLIST_SOURCE_EDIT;
                                dtl.CIS_MUST_EDIT = item.CIS_MUST_EDIT;
                                dtl.CIS_KEY_ITEM_EDIT = item.CIS_KEY_ITEM_EDIT;
                                dtl.CIS_CHECK_RESULT_EDIT = item.CIS_CHECK_RESULT_EDIT;
                                dtl.CCHECK_WAY_EDIT = item.CCHECK_WAY_EDIT;
                                dtl.CCHECK_CONTENT_EDIT = item.CCHECK_CONTENT_EDIT;
                                dtl.CITEM_FREQ_PERIOD_ID_EDIT = item.CITEM_FREQ_PERIOD_ID_EDIT;
                                dtl.CTOOL_ID_EDIT = item.CTOOL_ID_EDIT;
                                dtl.CIS_PHYSICS_LAB_EDIT = item.CIS_PHYSICS_LAB_EDIT;
                                dtl.CIS_CHEMISTAY_LAB_EDIT = item.CIS_CHEMISTAY_LAB_EDIT;
                                dtl.CSUM_FIELD_EDIT = item.CSUM_FIELD_EDIT;//求和字段

                                dtl.CIS_COMPUTE_ITEM = item.CIS_COMPUTE_ITEM_EDIT;
                                dtl.CINPUT_COUNT = item.CINPUT_COUNT_EDIT;
                                dtl.CCOMPUTE_ITEM_A = item.CCOMPUTE_ITEM_A_EDIT;
                                dtl.CCOMPUTE_SYMBOL = item.CCOMPUTE_SYMBOL_EDIT;
                                dtl.CCOMPUTE_ITEM_B = item.CCOMPUTE_ITEM_B_EDIT;
                                dtl.CSTANDRAD_SOURCE = item.CSTANDRAD_SOURCE_EDIT;
                                dtl.CIS_COMPUTE_ITEM_EDIT = item.CIS_COMPUTE_ITEM_EDIT;
                                dtl.CINPUT_COUNT_EDIT = item.CINPUT_COUNT_EDIT;
                                dtl.CCOMPUTE_ITEM_A_EDIT = item.CCOMPUTE_ITEM_A_EDIT;
                                dtl.CCOMPUTE_SYMBOL_EDIT = item.CCOMPUTE_SYMBOL_EDIT;
                                dtl.CCOMPUTE_ITEM_B_EDIT = item.CCOMPUTE_ITEM_B_EDIT;
                                dtl.CSTANDRAD_SOURCE_EDIT = item.CSTANDRAD_SOURCE_EDIT;
                                dtl.CUNIT_CONVERSION_CONSTANT = item.CUNIT_CONVERSION_CONSTANT_EDIT;
                                dtl.CUNIT_CONVERSION_CONSTANT_EDIT = item.CUNIT_CONVERSION_CONSTANT_EDIT;
                                list.Add(dtl);
                            }
                            else
                            {
                                //更新项目
                                TBL_NP_TEMPLATE_CHANGE_ITEM dtl = new TBL_NP_TEMPLATE_CHANGE_ITEM();
                                dtl.CTEMPLATE_CHANGE_ID = newTemplate.CID;
                                dtl.CTEMPLATE_ITEM_CODE = entity.CTEMPLATE_ITEM_CODE;//模板编号
                                dtl.CTEMPLATE_ITEM_NAME = entity.CTEMPLATE_ITEM_NAME_EDIT;
                                dtl.CTEMPLATE_ITEM_NAME_EDIT = item.CTEMPLATE_ITEM_NAME_EDIT;
                                dtl.CTEMPLATE_ITEM_DESC = entity.CTEMPLATE_ITEM_DESC_EDIT;
                                dtl.CTEMPLATE_ITEM_DESC_EDIT = item.CTEMPLATE_ITEM_DESC_EDIT;
                                dtl.CSEQ = entity.CSEQ_EDIT;
                                dtl.CSEQ_EDIT = item.CSEQ_EDIT;
                                dtl.CTEMPLATE_ITEM_TAG = entity.CTEMPLATE_ITEM_TAG_EDIT;
                                dtl.CTEMPLATE_ITEM_TAG_EDIT = item.CTEMPLATE_ITEM_TAG_EDIT;
                                dtl.CSTANDARD_VALUE_TYPE = entity.CSTANDARD_VALUE_TYPE_EDIT;
                                dtl.CSTANDARD_VALUE_TYPE_EDIT = item.CSTANDARD_VALUE_TYPE_EDIT;
                                dtl.CSTANDARD_VALUE = entity.CSTANDARD_VALUE_EDIT;
                                dtl.CSTANDARD_VALUE_EDIT = item.CSTANDARD_VALUE_EDIT;
                                dtl.CUNIT = entity.CUNIT_EDIT;
                                dtl.CUNIT_EDIT = item.CUNIT_EDIT;
                                dtl.CIS_SHOW_STANDARD = entity.CIS_SHOW_STANDARD_EDIT;
                                dtl.CIS_SHOW_STANDARD_EDIT = item.CIS_SHOW_STANDARD_EDIT;

                                dtl.UPPER_TOLERANCE = entity.UPPER_TOLERANCE_EDIT;//上公差
                                dtl.UPPER_TOLERANCE_EDIT = item.UPPER_TOLERANCE_EDIT;//上公差
                                dtl.LOWER_TOLERANCE = entity.LOWER_TOLERANCE_EDIT;//下公差
                                dtl.LOWER_TOLERANCE_EDIT = item.LOWER_TOLERANCE_EDIT;//下公差
                                if (item.LOWER_TOLERANCE_EDIT != null && item.LOWER_TOLERANCE_EDIT != null)
                                {
                                    dtl.CDEVIATION_TYPE = 1;//1浮动公差
                                    dtl.CDEVIATION_TYPE_EDIT = 1;//1浮动公差
                                }
                                else
                                {
                                    dtl.CDEVIATION_TYPE = 0;
                                    dtl.CDEVIATION_TYPE_EDIT = 0;//0数值公差（上下值都是固定值）
                                }
                                dtl.CIS_SHOW_TOLERANCE = entity.CIS_SHOW_TOLERANCE;
                                dtl.CIS_SHOW_TOLERANCE_EDIT = item.CIS_SHOW_TOLERANCE_EDIT;

                                dtl.CSTANDARD_MAX_VALUE = entity.CSTANDARD_MAX_VALUE_EDIT;
                                dtl.CSTANDARD_MAX_VALUE_EDIT = item.CSTANDARD_MAX_VALUE_EDIT;
                                dtl.CSTANDARD_MAX_ALLOW = entity.CSTANDARD_MAX_ALLOW_EDIT;
                                dtl.CSTANDARD_MAX_ALLOW_EDIT = item.CSTANDARD_MAX_ALLOW_EDIT ?? "Y";
                                dtl.CSTANDARD_MIN_VALUE = entity.CSTANDARD_MIN_VALUE_EDIT;
                                dtl.CSTANDARD_MIN_VALUE_EDIT = item.CSTANDARD_MIN_VALUE_EDIT;
                                dtl.CSTANDARD_MIN_ALLOW = entity.CSTANDARD_MIN_ALLOW_EDIT;
                                dtl.CSTANDARD_MIN_ALLOW_EDIT = item.CSTANDARD_MIN_ALLOW_EDIT ?? "Y";
                                dtl.CALARM_MAX_VALUE = entity.CALARM_MAX_VALUE_EDIT;
                                dtl.CALARM_MAX_VALUE_EDIT = item.CALARM_MAX_VALUE_EDIT;
                                dtl.CALARM_MIN_VALUE = entity.CALARM_MIN_VALUE_EDIT;
                                dtl.CALARM_MIN_VALUE_EDIT = item.CALARM_MIN_VALUE_EDIT;
                                dtl.CDEFAULT_VALUE_TYPE = entity.CDEFAULT_VALUE_TYPE_EDIT;
                                if (item.CDEFAULT_VALUE_EDIT.IndexOf('$') > -1)
                                {
                                    if (item.CDEFAULT_VALUE_EDIT.IndexOf("$SP$") > -1)
                                    {
                                        //存储过程
                                        dtl.CDEFAULT_VALUE_TYPE_EDIT = 2;
                                    }
                                    else
                                    {
                                        //MI参数
                                        dtl.CDEFAULT_VALUE_TYPE_EDIT = 1;
                                    }
                                }
                                else
                                {
                                    dtl.CDEFAULT_VALUE_TYPE_EDIT = 0;//静态数据
                                }
                                dtl.CDEFAULT_VALUE = entity.CDEFAULT_VALUE_EDIT;
                                dtl.CDEFAULT_VALUE_EDIT = item.CDEFAULT_VALUE_EDIT;
                                dtl.CINPUT_TYPE = entity.CINPUT_TYPE_EDIT;
                                dtl.CINPUT_TYPE_EDIT = item.CINPUT_TYPE_EDIT;
                                dtl.CLIST_SOURCE_TYPE = entity.CLIST_SOURCE_TYPE_EDIT;
                                dtl.CLIST_SOURCE_TYPE_EDIT = item.CLIST_SOURCE_TYPE_EDIT;
                                dtl.CLIST_SOURCE = entity.CLIST_SOURCE_EDIT;
                                dtl.CLIST_SOURCE_EDIT = item.CLIST_SOURCE_EDIT;
                                dtl.CIS_MUST = entity.CIS_MUST_EDIT;
                                dtl.CIS_MUST_EDIT = item.CIS_MUST_EDIT;
                                dtl.CIS_KEY_ITEM = entity.CIS_KEY_ITEM_EDIT;
                                dtl.CIS_KEY_ITEM_EDIT = item.CIS_KEY_ITEM_EDIT;
                                dtl.CIS_CHECK_RESULT = entity.CIS_CHECK_RESULT_EDIT;
                                dtl.CIS_CHECK_RESULT_EDIT = item.CIS_CHECK_RESULT_EDIT;
                                dtl.CCHECK_WAY = entity.CCHECK_WAY_EDIT;
                                dtl.CCHECK_WAY_EDIT = item.CCHECK_WAY_EDIT;
                                dtl.CCHECK_CONTENT = entity.CCHECK_CONTENT_EDIT;
                                dtl.CCHECK_CONTENT_EDIT = item.CCHECK_CONTENT_EDIT;
                                dtl.CITEM_FREQ_PERIOD_ID = entity.CITEM_FREQ_PERIOD_ID_EDIT;
                                dtl.CITEM_FREQ_PERIOD_ID_EDIT = item.CITEM_FREQ_PERIOD_ID_EDIT;
                                dtl.CTOOL_ID = entity.CTOOL_ID_EDIT;
                                dtl.CTOOL_ID_EDIT = item.CTOOL_ID_EDIT;
                                dtl.CIS_PHYSICS_LAB = entity.CIS_PHYSICS_LAB_EDIT;
                                dtl.CIS_PHYSICS_LAB_EDIT = item.CIS_PHYSICS_LAB_EDIT;
                                dtl.CIS_CHEMISTAY_LAB = entity.CIS_CHEMISTAY_LAB_EDIT;
                                dtl.CIS_CHEMISTAY_LAB_EDIT = item.CIS_CHEMISTAY_LAB_EDIT;
                                dtl.CSUM_FIELD = entity.CSUM_FIELD_EDIT;//求和字段
                                dtl.CSUM_FIELD_EDIT = item.CSUM_FIELD_EDIT;//求和字段

                                dtl.CIS_COMPUTE_ITEM = entity.CIS_COMPUTE_ITEM_EDIT;
                                dtl.CINPUT_COUNT = entity.CINPUT_COUNT_EDIT;
                                dtl.CCOMPUTE_ITEM_A = entity.CCOMPUTE_ITEM_A_EDIT;
                                dtl.CCOMPUTE_SYMBOL = entity.CCOMPUTE_SYMBOL_EDIT;
                                dtl.CCOMPUTE_ITEM_B = entity.CCOMPUTE_ITEM_B_EDIT;
                                dtl.CSTANDRAD_SOURCE = entity.CSTANDRAD_SOURCE_EDIT;
                                dtl.CIS_COMPUTE_ITEM_EDIT = item.CIS_COMPUTE_ITEM_EDIT;
                                dtl.CINPUT_COUNT_EDIT = item.CINPUT_COUNT_EDIT;
                                dtl.CCOMPUTE_ITEM_A_EDIT = item.CCOMPUTE_ITEM_A_EDIT;
                                dtl.CCOMPUTE_SYMBOL_EDIT = item.CCOMPUTE_SYMBOL_EDIT;
                                dtl.CCOMPUTE_ITEM_B_EDIT = item.CCOMPUTE_ITEM_B_EDIT;
                                dtl.CSTANDRAD_SOURCE_EDIT = item.CSTANDRAD_SOURCE_EDIT;
                                dtl.CUNIT_CONVERSION_CONSTANT = entity.CUNIT_CONVERSION_CONSTANT_EDIT;
                                dtl.CUNIT_CONVERSION_CONSTANT_EDIT = item.CUNIT_CONVERSION_CONSTANT_EDIT;
                                list.Add(dtl);
                            }
                        }
                        ////获取删除的字段信息
                        //var tempitemms = NDB.Queryable<TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_ITEM>((a, b) => new object[]
                        //{
                        //    JoinType.Left,a.CID==b.CTEMPLATE_ID
                        //}).Where((a, b) => a.CTEMPLATE_CHANGE_ID == obj.TempInfo.CID).Select((a, b) => b).ToList();
                        //if (tempitemms.Count > 0)
                        //{
                        //    var delitemms = tempitemms.Where(x => !obj.TempItems.Any(y => x.CTEMPLATE_ITEM_CODE == y.CTEMPLATE_ITEM_CODE))
                        //        .Select(x => new TBL_NP_TEMPLATE_CHANGE_ITEM
                        //        {
                        //            CTEMPLATE_CHANGE_ID = newTemplate.CID,
                        //            CTEMPLATE_ITEM_CODE = x.CTEMPLATE_ITEM_CODE,
                        //            CTEMPLATE_ITEM_NAME = x.CTEMPLATE_ITEM_NAME,
                        //            CTEMPLATE_ITEM_DESC = x.CTEMPLATE_ITEM_DESC,
                        //            CTEMPLATE_ITEM_TAG = x.CTEMPLATE_ITEM_TAG,
                        //            CSEQ = x.CSEQ,
                        //            CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                        //            CSTANDARD_VALUE_TYPE = x.CSTANDARD_VALUE_TYPE,
                        //            CUNIT = x.CUNIT,
                        //            CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                        //            CDEVIATION_TYPE = x.CDEVIATION_TYPE,
                        //            CSTANDARD_MAX_VALUE = x.CSTANDARD_MAX_VALUE,
                        //            CSTANDARD_MAX_ALLOW = x.CSTANDARD_MAX_ALLOW,
                        //            CSTANDARD_MIN_VALUE = x.CSTANDARD_MIN_VALUE,
                        //            CSTANDARD_MIN_ALLOW = x.CSTANDARD_MIN_ALLOW,
                        //            CALARM_MAX_VALUE = x.CALARM_MAX_VALUE,
                        //            CALARM_MIN_VALUE = x.CALARM_MIN_VALUE,
                        //            CDEFAULT_VALUE_TYPE = x.CDEFAULT_VALUE_TYPE,
                        //            CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                        //            CINPUT_TYPE = x.CINPUT_TYPE,
                        //            CLIST_SOURCE_TYPE = x.CLIST_SOURCE_TYPE,
                        //            CLIST_SOURCE = x.CLIST_SOURCE,
                        //            CIS_MUST = x.CIS_MUST,
                        //            CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                        //            CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                        //            CCHECK_WAY = x.CCHECK_WAY,
                        //            CCHECK_CONTENT = x.CCHECK_CONTENT,
                        //            CITEM_FREQ_PERIOD_ID = x.CITEM_FREQ_PERIOD_ID,
                        //            CTOOL_ID = x.CTOOL_ID ?? 0,
                        //            CIS_PHYSICS_LAB = x.CIS_PHYSICS_LAB,
                        //            CFORMULA = x.CFORMULA,
                        //            CSUM_FIELD = x.CSUM_FIELD,
                        //            UPPER_TOLERANCE = x.UPPER_TOLERANCE,
                        //            LOWER_TOLERANCE = x.LOWER_TOLERANCE,
                        //            CIS_SHOW_TOLERANCE = x.CIS_SHOW_TOLERANCE,
                        //            CSTANDRAD_SOURCE = x.CSTANDRAD_SOURCE,
                        //            CINPUT_COUNT = x.CINPUT_COUNT,
                        //            CIS_COMPUTE_ITEM = x.CIS_COMPUTE_ITEM,
                        //            CCOMPUTE_ITEM_A = x.CCOMPUTE_ITEM_A,
                        //            CCOMPUTE_SYMBOL = x.CCOMPUTE_SYMBOL,
                        //            CCOMPUTE_ITEM_B = x.CCOMPUTE_ITEM_B,
                        //            CUNIT_CONVERSION_CONSTANT = x.CUNIT_CONVERSION_CONSTANT,
                        //            CSAMPLING_ID = x.CSAMPLING_ID,
                        //            CSEQ_EDIT = x.CSEQ,
                        //            //CSTANDARD_VALUE_EDIT = x.CSTANDARD_VALUE,
                        //            //CSTANDARD_VALUE_TYPE_EDIT = x.CSTANDARD_VALUE_TYPE,
                        //            //CIS_SHOW_STANDARD_EDIT = x.CIS_SHOW_STANDARD,


                        //        }).ToList();
                        //    list.AddRange(delitemms);

                        //}

                        NDB.BeginTran();
                        var index = NDB.Insertable<TBL_NP_TEMPLATE_CHANGE>(newTemplate).ExecuteCommand();
                        if (index != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "模板版本升级失败！";
                            return rst;
                        }
                        var itemCount = NDB.Insertable<TBL_NP_TEMPLATE_CHANGE_ITEM>(list).ExecuteCommand();
                        if (itemCount < 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "模板项目升级失败！";
                            return rst;
                        }
                        model.CIS_NEW = "N";
                        int updateCount = NDB.Updateable<TBL_NP_TEMPLATE_CHANGE>(model).UpdateColumns(x => new { x.CIS_NEW }).ExecuteCommand();
                        if (updateCount != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "旧模板更新失败！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"模板【{newTemplate.CTEMPLATE_NAME}】升级成功，状态：待审核";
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
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 撤销变更申请
        /// </summary>
        /// <param name="changecid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> CancelTemplateChange(long changecid) 
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB) 
                {
                    var changeinfo = await db.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x=>x.CID==changecid).FirstAsync();
                    if (changeinfo == null) 
                    {
                        fr.Success = false;
                        fr.Content = fr.msg = "变更记录不存在或已撤销！";
                        return fr;
                    }
                    //找到当前使用中的模板
                    var currTemplatechange = await db.Queryable<TBL_NP_TEMPLATE,TBL_NP_TEMPLATE_CHANGE>((a,b)=>new object[] { JoinType.Inner ,a.CTEMPLATE_CHANGE_ID == b.CID })
                        .Where((a,b)=>a.CTEMPLATE_CODE==changeinfo.CTEMPLATE_CODE).Select((a,b)=>b).FirstAsync();
                    if (currTemplatechange != null)
                    {
                        if (changeinfo.CID == currTemplatechange.CID)
                        {
                            fr.Success = false;
                            fr.Content = fr.msg = "当前模板变更已审核通过，无法撤销！";
                            return fr;
                        }
                        var del = await db.Deleteable(changeinfo).ExecuteCommandAsync();
                        var delitem = await db.Deleteable<TBL_NP_TEMPLATE_CHANGE_ITEM>().Where(x => x.CTEMPLATE_CHANGE_ID == changeinfo.CID).ExecuteCommandAsync();
                        currTemplatechange.CIS_NEW = "Y";
                        var upd = await db.Updateable(currTemplatechange).ExecuteCommandAsync();
                        fr.Success = true;
                        fr.Content = fr.msg = "撤销成功！";
                    }
                    else 
                    {
                        fr.Success = false;
                        fr.Content = fr.msg = "新导入未审核的模板无法撤销，，需要撤销请执行删除操作！";
                        return fr;
                    }
                } 
            }
            catch (Exception ex)
            { 
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        /// <summary>
        /// 获取模板升级记录
        /// </summary>
        [HttpGet]
        public dynamic GetChangeLog(long typeId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                List<long> list = new List<long>();
                string user = CurrentUserName;
                if (typeId == 0)
                {
                    List<TBL_NP_TEMPLATE_TYPE> listType = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE, TBL_NP_TEMPLATE_TYPE_PERMISSION>((a, b) => new object[] {
                    JoinType.Inner, a.CID==b.CTEMPLATE_TYPE_ID}).Where((a, b) => b.CUSER_ID == user)
                     .Select((a, b) => new TBL_NP_TEMPLATE_TYPE { CID = a.CID }).ToList();
                    foreach (var item in listType)
                    {
                        list.Add(item.CID);
                    }
                    if (list.Count > 0)
                    {
                        var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CTEMPLATE_TYPE_ID == b.CID, JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                        .Where(a => (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                        .Where(a => list.Contains(a.CTEMPLATE_TYPE_ID))
                        .Select((a, b, c, d) => new TBL_NP_TEMPLATE_CHANGE
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME,
                            CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                            CAUDIT_USER_NAME = d.CDISPLAY_NAME
                        })
                        .OrderBy(a => a.CCHANGE_TIME, SqlSugar.OrderByType.Desc)
                        .ToPageList(pageIndex, pageSize, ref totalCount);
                        rst.TotalRows = totalCount;
                        rst.Datas = datas;
                    }
                }
                else
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CTEMPLATE_TYPE_ID == b.CID, JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                    .Where(a => (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                    .WhereIF(typeId != 0, a => a.CTEMPLATE_TYPE_ID == typeId)
                    .Select((a, b, c, d) => new TBL_NP_TEMPLATE_CHANGE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME,
                        CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                        CAUDIT_USER_NAME = d.CDISPLAY_NAME
                    })
                    .OrderBy(a => a.CCHANGE_TIME, SqlSugar.OrderByType.Desc)
                    .ToPageList(pageIndex, pageSize, ref totalCount);
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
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
        /// 获取模板升级记录-项目信息
        /// </summary>
        /// <param name="cid">主表CID</param>
        [HttpGet]
        public dynamic GetItemByMainCid(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var tempnamequery = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x => x.CID== cid&&x.CAUDIT_STATUS==1);
                if (tempnamequery.Any())
                {
                    rst.Content = "请先审核或撤销后，再升级模板";
                    rst.Success = false;
                    return rst;
                }

                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE_ITEM, TBL_BD_REGEX, TBL_BD_REGEX, TBL_QM_FREQUENCY, TBL_QM_FREQUENCY>((a, b, c, d, e) => new object[] {
                JoinType.Left, a.CCHECK_CONTENT==b.CID, JoinType.Left, a.CCHECK_CONTENT_EDIT==c.CID,
                    JoinType.Left, a.CITEM_FREQ_PERIOD_ID==d.CID, JoinType.Left, a.CITEM_FREQ_PERIOD_ID_EDIT==e.CID })
                .Where(a => a.CTEMPLATE_CHANGE_ID == cid)
                .Select((a, b, c, d, e) => new TBL_NP_TEMPLATE_CHANGE_ITEM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CCHECK_CONTENT_NAME = b.CREGEX_NAME,
                    CCHECK_CONTENT_NAME_EDIT = c.CREGEX_NAME,
                    CITEM_FREQ_PERIOD = d.CREMARK,
                    CITEM_FREQ_PERIOD_EDIT = e.CREMARK
                })
                .OrderBy(a => a.CSEQ_EDIT, OrderByType.Asc)
                .ToList();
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
        /// 模板审核列表:只获取待审核状态数据
        /// </summary>
        [HttpGet]
        public dynamic GetAuditData(long typeId, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                List<long> list = new List<long>();
                string user = CurrentUserName;
                if (typeId == 0)
                {
                    List<TBL_NP_TEMPLATE_TYPE> listType = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE, TBL_NP_TEMPLATE_TYPE_PERMISSION>((a, b) => new object[] {
                    JoinType.Inner, a.CID==b.CTEMPLATE_TYPE_ID}).Where((a, b) => b.CUSER_ID == user)
                     .Select((a, b) => new TBL_NP_TEMPLATE_TYPE { CID = a.CID }).ToList();
                    foreach (var item in listType)
                    {
                        list.Add(item.CID);
                    }
                    if (list.Count > 0)
                    {
                        var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CTEMPLATE_TYPE_ID == b.CID, JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                        .Where(a => a.CIS_NEW == "Y" && a.CAUDIT_STATUS == 1 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                        .Where(a => list.Contains(a.CTEMPLATE_TYPE_ID))
                        .Select((a, b, c, d) => new TBL_NP_TEMPLATE_CHANGE
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME,
                            CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                            CAUDIT_USER_NAME = d.CDISPLAY_NAME
                        })
                        .OrderBy(a => a.CCHANGE_TIME, SqlSugar.OrderByType.Desc)
                        .ToPageList(pageIndex, pageSize, ref totalCount);
                        rst.TotalRows = totalCount;
                        rst.Datas = datas;
                    }
                }
                else
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                        JoinType.Left, a.CTEMPLATE_TYPE_ID == b.CID, JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                    .Where(a => a.CIS_NEW == "Y" && a.CAUDIT_STATUS == 1 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + SqlFunc.IsNull(a.CTEMPLATE_NAME, "")).Contains(condition))
                    .WhereIF(typeId != 0, a => a.CTEMPLATE_TYPE_ID == typeId)
                    .Select((a, b, c, d) => new TBL_NP_TEMPLATE_CHANGE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME,
                        CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                        CAUDIT_USER_NAME = d.CDISPLAY_NAME
                    })
                    .OrderBy(a => a.CCHANGE_TIME, SqlSugar.OrderByType.Desc)
                    .ToPageList(pageIndex, pageSize, ref totalCount);
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        //只用于模板版本升级中项目的新旧CID的记录使用，用于更新其他关联表里的项目ID
        public class CompareClass
        {
            //新项目ID
            public long NewID { get; set; }
            //旧项目ID
            public long OldID { get; set; }
            //模板的ID
            public long TempID { get; set; }
        }

        /// <summary>
        /// 模板审核
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveAudit(List<TBL_NP_TEMPLATE_CHANGE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = "请先勾选需要审核的模板";
                    rst.Success = false;
                    return rst;
                }
                int okCount = 0;
                int ngCount = 0;
                string msg = "";
                foreach (var obj in list)
                {
                    TBL_NP_TEMPLATE_CHANGE model = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_NP_TEMPLATE_TYPE>((a, b) => new object[]{
                        JoinType.Left,a.CTEMPLATE_TYPE_ID == b.CID
                    }).Where((a, b) => a.CID == obj.CID).Select((a, b) => new TBL_NP_TEMPLATE_CHANGE() { CID = SqlFunc.GetSelfAndAutoFill(a.CID), CTEMPLATE_TYPE_NAME = b.CTEMPLATE_TYPE_NAME }).First();
                    if (model == null)
                    {
                        msg = "模板数据查询失败";
                        ngCount++;
                        continue;
                    }
                    if (model.CAUDIT_STATUS != 1)
                    {
                        //模板已审核，不需要重新审核
                        msg = $"模板{model.CTEMPLATE_NAME}已审核，不需要重新审核";
                        ngCount++;
                        continue;
                    }
                    string user = CurrentUserName;
                    DateTime dt = DateTime.Now;
                    model.CAUDIT_USER_ID = user;
                    model.CAUDIT_TIME = dt;
                    model.CAUDIT_STATUS = obj.CAUDIT_STATUS;
                    model.CAUDIT_REMARK = obj.CAUDIT_REMARK;
                    model.CUSER_MODIFIED = user;
                    model.CDATETIME_MODIFIED = dt;
                    TBL_NP_TEMPLATE entity = null;
                    //升级后数据
                    List<TBL_NP_TEMPLATE_ITEM> itemlist = new List<TBL_NP_TEMPLATE_ITEM>();
                    //升级前数据
                    List<TBL_NP_TEMPLATE_ITEM> listItem1 = new List<TBL_NP_TEMPLATE_ITEM>();
                    //产品检验标准数据---更新前
                    List<TBL_BD_ITEM_INSPECTION_STANDARD> standards = new List<TBL_BD_ITEM_INSPECTION_STANDARD>();
                    //产品检验标准数据---更新后
                    List<TBL_BD_ITEM_INSPECTION_STANDARD> standards1 = new List<TBL_BD_ITEM_INSPECTION_STANDARD>();
                    int type = 0;

                    if (model.CAUDIT_STATUS == 2)
                    {
                        //审核通过，更新TBL_NP_TEMPLATE表数据
                        entity = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(a => a.CGROUP_ID == model.CGROUP_ID).First();
                        if (entity == null)
                        {
                            type = 1;//初始版本审核
                            entity = new TBL_NP_TEMPLATE();
                            entity.CUSER_CREATED = user;
                            entity.CDATETIME_CREATED = dt;
                            entity.CGROUP_ID = model.CGROUP_ID;
                            entity.CTEMPLATE_CHANGE_ID = model.CID;
                            entity.CTEMPLATE_TYPE_ID = model.CTEMPLATE_TYPE_ID;
                            entity.CTEMPLATE_CODE = model.CTEMPLATE_CODE;
                            entity.CTEMPLATE_NAME = model.CTEMPLATE_NAME;
                            entity.CTEMPLATE_DESC = model.CTEMPLATE_DESC;
                            entity.CTEMPLATE_VERSION = model.CTEMPLATE_VERSION;
                            entity.CDEPARTMENT = model.CDEPARTMENT;
                            entity.CTEMP_CONTROL_CODE = model.CTEMP_CONTROL_CODE;
                        }
                        else
                        {
                            type = 2;//版本升级后审核
                            entity.CUSER_MODIFIED = user;
                            entity.CDATETIME_MODIFIED = dt;
                            entity.CGROUP_ID = model.CGROUP_ID;
                            entity.CTEMPLATE_CHANGE_ID = model.CID;
                            entity.CTEMPLATE_TYPE_ID = model.CTEMPLATE_TYPE_ID;
                            entity.CTEMPLATE_CODE = model.CTEMPLATE_CODE;
                            entity.CTEMPLATE_NAME = model.CTEMPLATE_NAME;
                            entity.CTEMPLATE_DESC = model.CTEMPLATE_DESC;
                            entity.CTEMPLATE_VERSION = model.CTEMPLATE_VERSION;
                            entity.CDEPARTMENT = model.CDEPARTMENT;
                            entity.CTEMP_CONTROL_CODE = model.CTEMP_CONTROL_CODE;

                            //查询就得模板项目的数据，用于记录产品检验标准的项目ID，因为更新会删除所有的项目重新插入，导致项目的CID会变化，所以产品检验标准表的项目ID要同步更新
                            listItem1 = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM>().Where(a => a.CTEMPLATE_ID == entity.CID).ToList();
                            //查询所有这个模板下面的产品检验标准，用于后面模板项目重新插入后的更新
                            standards = DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().Where(a => a.CTEMP_ID == entity.CID).ToList();

                        }
                        List<TBL_NP_TEMPLATE_CHANGE_ITEM> listItem = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE_ITEM>().Where(a => a.CTEMPLATE_CHANGE_ID == obj.CID).ToList();


                        foreach (var item in listItem)
                        {
                            //循环所有项目
                            TBL_NP_TEMPLATE_ITEM dtl = new TBL_NP_TEMPLATE_ITEM();
                            dtl.CID = YitIdHelper.NextId();
                            dtl.CTEMPLATE_ID = entity.CID;
                            dtl.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                            dtl.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME_EDIT;
                            dtl.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC_EDIT;
                            dtl.CSEQ = item.CSEQ_EDIT;
                            dtl.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG_EDIT;
                            dtl.CSTANDARD_VALUE_TYPE = item.CSTANDARD_VALUE_TYPE_EDIT;
                            dtl.CSTANDARD_VALUE = item.CSTANDARD_VALUE_EDIT;
                            dtl.CUNIT = item.CUNIT_EDIT;
                            dtl.CIS_SHOW_STANDARD = item.CIS_SHOW_STANDARD_EDIT;
                            dtl.CDEVIATION_TYPE = item.CDEVIATION_TYPE_EDIT;

                            dtl.UPPER_TOLERANCE = item.UPPER_TOLERANCE_EDIT;//上公差
                            dtl.LOWER_TOLERANCE = item.LOWER_TOLERANCE_EDIT;//下公差
                            dtl.CIS_SHOW_TOLERANCE = item.CIS_SHOW_TOLERANCE_EDIT;//是否显示公差

                            dtl.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE_EDIT;
                            dtl.CSTANDARD_MAX_ALLOW = item.CSTANDARD_MAX_ALLOW_EDIT;
                            dtl.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE_EDIT;
                            dtl.CSTANDARD_MIN_ALLOW = item.CSTANDARD_MIN_ALLOW_EDIT;
                            dtl.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE_EDIT;
                            dtl.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE_EDIT;
                            dtl.CDEFAULT_VALUE_TYPE = item.CDEFAULT_VALUE_TYPE_EDIT;
                            dtl.CDEFAULT_VALUE = item.CDEFAULT_VALUE_EDIT;
                            dtl.CINPUT_TYPE = item.CINPUT_TYPE_EDIT;
                            dtl.CLIST_SOURCE_TYPE = item.CLIST_SOURCE_TYPE_EDIT;
                            dtl.CLIST_SOURCE = item.CLIST_SOURCE_EDIT;
                            dtl.CIS_MUST = item.CIS_MUST_EDIT;
                            dtl.CIS_KEY_ITEM = item.CIS_KEY_ITEM_EDIT;
                            dtl.CIS_CHECK_RESULT = item.CIS_CHECK_RESULT_EDIT;
                            dtl.CCHECK_WAY = item.CCHECK_WAY_EDIT;
                            dtl.CCHECK_CONTENT = item.CCHECK_CONTENT_EDIT;
                            dtl.CITEM_FREQ_PERIOD_ID = item.CITEM_FREQ_PERIOD_ID_EDIT;
                            dtl.CTOOL_ID = item.CTOOL_ID_EDIT;
                            dtl.CIS_PHYSICS_LAB = item.CIS_PHYSICS_LAB_EDIT;
                            dtl.CIS_CHEMISTAY_LAB = item.CIS_CHEMISTAY_LAB_EDIT;
                            dtl.CSUM_FIELD = item.CSUM_FIELD_EDIT;//求和字段
                            dtl.CFORMULA = item.CFORMULA_EDIT;//计算公式

                            dtl.CSTANDRAD_SOURCE = item.CSTANDRAD_SOURCE_EDIT;
                            dtl.CIS_COMPUTE_ITEM = item.CIS_COMPUTE_ITEM_EDIT;
                            dtl.CINPUT_COUNT = item.CINPUT_COUNT_EDIT;
                            dtl.CCOMPUTE_ITEM_A = item.CCOMPUTE_ITEM_A_EDIT;
                            dtl.CCOMPUTE_SYMBOL = item.CCOMPUTE_SYMBOL_EDIT;
                            dtl.CCOMPUTE_ITEM_B = item.CCOMPUTE_ITEM_B_EDIT;
                            dtl.CUNIT_CONVERSION_CONSTANT = item.CUNIT_CONVERSION_CONSTANT_EDIT;
                            dtl.CSAMPLING_ID = item.CSAMPLING_ID_EDIT;


                            itemlist.Add(dtl);
                            var olditem = listItem1.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == item.CTEMPLATE_ITEM_CODE);
                            if (olditem != null)
                            {
                                var stands = standards.Where(x => x.CTEMP_ITEM_ID == olditem.CID).ToList();
                                foreach (var item1 in stands)
                                {
                                    item1.CTEMP_ITEM_ID = dtl.CID;
                                    standards1.Add(item1);
                                }
                            }
                        }
                    }
                    else
                    {//审核驳回
                        var itemmsguser = DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                                            .Where((a, b) => a.CUSER_NAME == model.CUSER_MODIFIED)
                                            .Select((a, b) => b)
                                            .First();
                        if (itemmsguser != null)
                        {
                            SendMsg(new List<TBL_MSG_USER>() { itemmsguser }, $"{model.CTEMPLATE_TYPE_NAME}变更申请驳回！", $"模板：{model.CTEMPLATE_NAME}\r\n驳回原因：{obj.CAUDIT_REMARK}");
                        }
                    }
                    try
                    {
                        DBProvider.MainDB.BeginTran();
                        if (type != 0)
                        {
                            if (type == 1)
                            {
                                //初始版本审核
                                int intT = DBProvider.MainDB.Insertable<TBL_NP_TEMPLATE>(entity).ExecuteCommand();
                                if (intT != 1)
                                {
                                    DBProvider.MainDB.RollbackTran();
                                    //rst.Success = false;
                                    //rst.Content = "模板主表插入失败！";
                                    //return rst;
                                    msg = "模板主表插入失败";
                                    ngCount++;
                                    continue;
                                }
                            }
                            else if (type == 2)
                            {
                                //版本升级后审核
                                int intT = DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE>(entity).ExecuteCommand();
                                if (intT != 1)
                                {
                                    DBProvider.MainDB.RollbackTran();
                                    //rst.Success = false;
                                    //rst.Content = "模板主表更新失败！";
                                    //return rst;
                                    msg = "模板主表更新失败";
                                    ngCount++;
                                    continue;
                                }
                                int deleteCount = DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_ITEM>().Where(a => a.CTEMPLATE_ID == entity.CID).ExecuteCommand();
                                if (standards1.Count > 0)
                                {
                                    int updatecount = DBProvider.MainDB.Updateable<TBL_BD_ITEM_INSPECTION_STANDARD>(standards1).ExecuteCommand();
                                }
                            }
                            int intD = DBProvider.MainDB.Insertable<TBL_NP_TEMPLATE_ITEM>(itemlist).ExecuteCommand();
                            if (intD < 1)
                            {
                                DBProvider.MainDB.RollbackTran();
                                //rst.Success = false;
                                //rst.Content = "模板项目表插入失败！";
                                //return rst;
                                msg = "模板项目表插入失败";
                                ngCount++;
                                continue;
                            }
                        }
                        var index = DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE_CHANGE>(model).ExecuteCommand();
                        if (index != 1)
                        {
                            DBProvider.MainDB.RollbackTran();
                            //rst.Success = false;
                            //rst.Content = "模板审核失败！";
                            //return rst;
                            msg = "模板变更记录表更新失败";
                            ngCount++;
                            continue;
                        }
                        if (standards1.Count > 0)
                        {
                            var index2 = DBProvider.MainDB.Updateable(standards1).ExecuteCommand();
                            if (index2 < 1)
                            {
                                DBProvider.MainDB.RollbackTran();
                                msg = "产品检验标准表更新失败";
                                ngCount++;
                                continue;
                            }
                        }
                        if (model.CAUDIT_STATUS == 2) 
                        {
                            //模版项目修改触发点
                            TemplateFacade templateFacade = new TemplateFacade(DBProvider.MainDB);
                            await templateFacade.TemplateItemChangeAsync(entity.CTEMPLATE_TYPE_ID, entity.CID, listItem1, itemlist);
                        }

                        okCount++;
                        DBProvider.MainDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        DBProvider.MainDB.RollbackTran();
                        //rst.Success = false;
                        //rst.Content = ex.Message;
                        msg = ex.Message;
                        ngCount++;
                        continue;
                    }

                }
                rst.Content = $"{okCount.ToString()}个模板审核成功，{ngCount.ToString()}个模板审核失败({msg})";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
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
        /// 删除模板
        /// </summary>
        [HttpGet]
        public dynamic DelTemplateById(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_NP_TEMPLATE_CHANGE model = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>()
                        .Where(x => x.CID == cid).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "删除失败，请刷新后重试！";
                    return rst;
                }
                if (model.CAUDIT_STATUS != 0 && model.CAUDIT_STATUS != 1)
                {
                    rst.Success = false;
                    rst.Content = "模板已经审核，不能删除";
                    return rst;
                }
                int delCount = DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_CHANGE>(model).ExecuteCommand();
                if (delCount < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                //删除模板项目
                //更新前一个版本为最新模板
                TBL_NP_TEMPLATE_CHANGE modelNew = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>()
                        .Where(x => x.CGROUP_ID == model.CGROUP_ID).OrderBy(x => x.CTEMPLATE_VERSION, OrderByType.Desc).First();
                if (modelNew != null)
                {
                    modelNew.CIS_NEW = "Y";
                    DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE_CHANGE>(modelNew).ExecuteCommand();
                }
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        async Task<string> GetCodeByRule(string RuleCode)
        {
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();
                Dictionary<string, string> query = new Dictionary<string, string>
                {
                    { "ruleID", Id },
                    { "qty", 1.ToString() }
                };
                //var rst = await GetApiDataAsync<WebApiResponse<FunctionResult>>($"/api/bd/rulegenerator/BuildCode?ruleCode={RuleCode}&qty=1&parameter=");
                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = 1 };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst1 != null && rst1.Data.Datas != null)
                {
                    var test2 = rst1.Data.Datas[0];
                    if (test2 != null)
                    {
                        return test2;
                    }
                    else
                    {
                        return RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", "");
                    }
                }
                else
                {
                    return RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", "");
                }
            }
            catch (Exception ex)
            {
                return RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", "");
            }
        }

        /// <summary>
        /// Excel文件下载
        /// </summary>
        [HttpGet]
        public dynamic DownloadFile(string fileName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string filePath = System.Environment.CurrentDirectory + "\\Files\\Excel";
                var filename = filePath + "\\" + fileName;
                if (!System.IO.File.Exists(filename))
                {
                    rst.Success = false;
                    rst.Content = "文件找不到，请联系管理上传文件";
                    return rst;
                }
                var base64Str = DocumentToBase64Str(filename);
                rst.Success = true;
                rst.Datas = base64Str;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        string DocumentToBase64Str(string fileName)
        {
            FileStream filestream = new FileStream(fileName, FileMode.Open);
            byte[] bt = new byte[filestream.Length];
            //调用read读取方法
            filestream.Read(bt, 0, bt.Length);
            string base64Str = Convert.ToBase64String(bt);

            filestream.Close();
            return base64Str;
        }
        /// <summary>
        /// IPQC模板
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetIpqcTemp(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_CHANGE>((a, b) => new object[] {
                    JoinType.Left,a.CGROUP_ID == b.CGROUP_ID
                })
                    .Where((a, b) => b.CTEMPLATE_TYPE_ID == 3 && b.CIS_NEW == "Y" && b.CTEMPLATE_NAME.Contains(condition))
                    .OrderBy((a, b) => b.CCHANGE_TIME, OrderByType.Desc)
                    .Select((a, b) => new
                    {
                        CTEMPLATE_ID = a.CID,
                        CTEMPLATE_NAME = a.CTEMPLATE_NAME
                    }).Take(number).ToList();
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
        /// 更新模板状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> UpdateState(long id, string state)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>()
                    .Where(a => a.CID == id).FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = "更新失败，请刷新后重试！";
                    return rst;
                }

                await DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE_CHANGE>().SetColumns(a => new TBL_NP_TEMPLATE_CHANGE() { CSTATE = state, CUSER_MODIFIED = CurrentUserName, CDATETIME_MODIFIED = DateTime.Now }).Where(a => a.CGROUP_ID == datas.CGROUP_ID).ExecuteCommandAsync();

                await DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE>().SetColumns(a => new TBL_NP_TEMPLATE() { CSTATE = state, CUSER_MODIFIED = CurrentUserName, CDATETIME_MODIFIED = DateTime.Now }).Where(a => a.CGROUP_ID == datas.CGROUP_ID).ExecuteCommandAsync();

                rst.Success = true;
                rst.Content = "更新成功";
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetTypeFile(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE, TBL_MD_FILE>((a, b) => new object[] { JoinType.Inner, a.CID == b.CLINK_ID })
                    .Where((a, b) => (SqlFunc.IsNull(a.CTEMPLATE_TYPE_NAME, "") + SqlFunc.IsNull(a.CTEMPLATE_TYPE_CODE, "") + SqlFunc.IsNull(b.CREMARK, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        a.CTEMPLATE_TYPE_CODE,
                        a.CTEMPLATE_TYPE_NAME,
                        a.CTEMPLATE_TYPE_DESC,
                        b.CREMARK,
                        b.CID
                    }).ToList();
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
        [HttpPost]
        public dynamic UploadTemplate(TBL_MD_FILE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_MD_FILE>().Where(x => x.CLINK_ID == model.CLINK_ID).ToList();
                if (datas.Count > 0)
                {
                    DBProvider.MainDB.Deleteable<TBL_MD_FILE>(datas).ExecuteCommand();
                }
                model.CCONTENT = Convert.FromBase64String(model.Base64Str);
                var result = DBProvider.MainDB.Insertable<TBL_MD_FILE>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "上传文件失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "上传成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public dynamic DeleteTemplate(List<long> Ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_MD_FILE>().Where(x => Ids.Contains(x.CID)).ToList();
                if (datas.Count > 0)
                {
                    var result = DBProvider.MainDB.Deleteable<TBL_MD_FILE>(datas).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败！";
                        return rst;
                    }
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "未找到要删除的模板数据！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic DownTemplate(long Id)
        {
            var rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_MD_FILE>().First(x => x.CLINK_ID == Id);
                if (data == null)
                {
                    rst.Content = "未找到下载模板！请先确认是否上传了模板！";
                    rst.Success = false;
                    return rst;
                }
                string base64Str = Convert.ToBase64String(data.CCONTENT);
                rst.Datas = base64Str;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

    }

    public class Auto_Rule_Model
    {
        public long ruleID { get; set; }
        public Dictionary<string, string> dicParam { get; set; }
        public int qty { get; set; }
        public bool isUpdate { get; set; } = true;
    }
}
