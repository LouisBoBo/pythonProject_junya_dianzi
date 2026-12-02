using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class TemplateController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public TemplateController(IUnitOfWork unitOfWork,
         IHttpContextAccessor httpContext,
         IConfiguration configuration,
         ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取所有模板数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            RefAsync<int> totalCount = 0;
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_SYS_USER, TBL_SYS_USER>((a, c, d) => new object[] {
                        JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME,
                        JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                        .Where(a => a.CIS_NEW == "Y" && a.CTEMPLATE_TYPE_ID == 9 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                        .Select((a, c, d) => new TBL_NP_TEMPLATE_CHANGE
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                            CAUDIT_USER_NAME = d.CDISPLAY_NAME
                        })
                        .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
                        .ToPageListAsync(pageIndex, pageSize,totalCount);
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
        /// 模板导入
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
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
                        var tempnamequery = NDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x => x.CTEMPLATE_TYPE_ID == 9 && x.CTEMPLATE_NAME.Trim() == obj.TempInfo.CTEMPLATE_NAME.Trim());
                        if (tempnamequery.Any())
                        {
                            rst.Content = "模板名称已存在，请修改名称重新导入";
                            rst.Success = false;
                            return rst;
                        }
                        //获取所有化验频次
                        List<TBL_QM_FREQUENCY> frequencyList = NDB.Queryable<TBL_QM_FREQUENCY>().ToList();
                        string user = CurrentUserName;
                        DateTime dt = DateTime.Now;
                        TBL_NP_TEMPLATE_CHANGE model = new TBL_NP_TEMPLATE_CHANGE();
                        //model.CID = YitIdHelper.NextId();             //新申明的实体不需要生成CID，声明过程中已经生成了
                        model.CTEMPLATE_CODE =await GetCodeByRule("RULE_ASSAY");//编码规则获取
                        model.CUSER_CREATED = user;
                        model.CDATETIME_CREATED = dt;
                        model.CTEMPLATE_TYPE_ID = 9;
                        model.CGROUP_ID = model.CID;
                        model.CTEMPLATE_NAME = obj.TempInfo.CTEMPLATE_NAME;
                        model.CTEMPLATE_DESC = obj.TempInfo.CTEMPLATE_DESC;
                        model.CTEMPLATE_VERSION = 1.0;
                        model.CIS_NEW = "Y";
                        model.CCHANGE_TIME = dt;
                        model.CCHANGE_USER_ID = user;
                        model.CCHANGE_REMARK = "初次创建";
                        model.CAUDIT_STATUS = 1;//待审核
                        model.CTEMP_CONTROL_CODE = obj.TempInfo.CTEMP_CONTROL_CODE;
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
                            if (string.IsNullOrWhiteSpace(item.CITEM_FREQ_PERIOD))
                            {
                                rst.Success = false;
                                rst.Content = $"第{index}行化验频次不能为空！";
                                return rst;
                            }
                            TBL_QM_FREQUENCY frequencyModel = frequencyList.Where(x => x.CREMARK == item.CITEM_FREQ_PERIOD.Trim()).First();
                            if (frequencyModel == null)
                            {
                                rst.Success = false;
                                rst.Content = $"第{index}行化验频次在系统不存在，请先维护化验频次";
                                return rst;
                            }
                            TBL_NP_TEMPLATE_CHANGE_ITEM ditem = new TBL_NP_TEMPLATE_CHANGE_ITEM();
                            ditem.CUSER_CREATED = user;
                            ditem.CDATETIME_CREATED = dt;
                            ditem.CTEMPLATE_CHANGE_ID = model.CID;
                            ditem.CTEMPLATE_ITEM_CODE = ditem.CID.ToString();//模板编码
                            ditem.CTEMPLATE_ITEM_NAME_EDIT = item.CTEMPLATE_ITEM_NAME;
                            ditem.CTEMPLATE_ITEM_DESC_EDIT = item.CTEMPLATE_ITEM_DESC;
                            ditem.CITEM_FREQ_PERIOD_ID_EDIT = frequencyModel.CID;//化验频次ID
                            ditem.CSEQ_EDIT = item.CSEQ;
                            ditem.CTEMPLATE_ITEM_TAG_EDIT = item.CTEMPLATE_ITEM_TAG ?? "";
                            ditem.CSTANDARD_VALUE_TYPE = 0;//静态数据源
                            ditem.CSTANDARD_VALUE_TYPE_EDIT = 0;
                            ditem.CSTANDARD_VALUE_EDIT = item.CSTANDARD_VALUE;
                            ditem.CUNIT_EDIT = item.CUNIT;
                            ditem.CIS_SHOW_STANDARD_EDIT = item.CIS_SHOW_STANDARD;
                            ditem.CDEVIATION_TYPE = 0;//0数值公差（上下值都是固定值）
                            ditem.CDEVIATION_TYPE_EDIT = 0;//0数值公差（上下值都是固定值）
                            ditem.CSTANDARD_MAX_VALUE_EDIT = item.CSTANDARD_MAX_VALUE;
                            ditem.CSTANDARD_MAX_ALLOW = "Y";
                            ditem.CSTANDARD_MAX_ALLOW_EDIT = "Y";
                            ditem.CSTANDARD_MIN_VALUE_EDIT = item.CSTANDARD_MIN_VALUE;
                            ditem.CSTANDARD_MIN_ALLOW = "Y";
                            ditem.CSTANDARD_MIN_ALLOW_EDIT = "Y";
                            ditem.CALARM_MAX_VALUE_EDIT = item.CALARM_MAX_VALUE;
                            ditem.CALARM_MIN_VALUE_EDIT = item.CALARM_MIN_VALUE;
                            ditem.CDEFAULT_VALUE_TYPE = 0;//静态数据
                            ditem.CDEFAULT_VALUE_TYPE_EDIT = 0;//静态数据
                            ditem.CDEFAULT_VALUE_EDIT = item.CDEFAULT_VALUE;//默认值
                            ditem.CINPUT_TYPE_EDIT = item.CINPUT_TYPE;
                            ditem.CLIST_SOURCE_TYPE_EDIT = 0;//静态数据;
                            ditem.CLIST_SOURCE_EDIT = item.CLIST_SOURCE;
                            ditem.CIS_MUST_EDIT = item.CIS_MUST;
                            ditem.CIS_CHECK_RESULT_EDIT = item.CIS_CHECK_RESULT;
                            ditem.CCHECK_WAY = 0;//0正则表达式
                            ditem.CCHECK_WAY_EDIT = 0;//0正则表达式
                            ditem.CCHECK_CONTENT_EDIT = item.CCHECK_CONTENT;
                            ditem.CFORMULA_EDIT = item.CFORMULA;//补加量公式
                            ditem.CINPUT_FORMULA_EDIT = item.CINPUT_FORMULA;//结果计算公式
                            dlist.Add(ditem);
                        }
                        NDB.BeginTran();
                        var hadd = NDB.Insertable<TBL_NP_TEMPLATE_CHANGE>(model).ExecuteCommand();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "模板新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = NDB.Insertable<TBL_NP_TEMPLATE_CHANGE_ITEM>(dlist).ExecuteCommand();
                        if (dadd != dlist.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "模板项目新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"模板【{model.CTEMPLATE_NAME}】导入成功，状态：待审核";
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
        /// 模板删除
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DelTemplateById(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                TBL_NP_TEMPLATE_CHANGE model = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>()
                        .Where(x => x.CID == cid).FirstAsync();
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
                int delCount = await DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_CHANGE>(model).ExecuteCommandAsync();
                if (delCount < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                //删除模板项目
                DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_CHANGE_ITEM>().Where(x => x.CTEMPLATE_CHANGE_ID == cid).ExecuteCommand();
                //更新前一个版本为最新模板
                TBL_NP_TEMPLATE_CHANGE modelNew = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>()
                        .Where(x => x.CGROUP_ID == model.CGROUP_ID).OrderBy(x => x.CTEMPLATE_VERSION, OrderByType.Desc).FirstAsync();
                if (modelNew != null)
                {
                    modelNew.CIS_NEW = "Y";
                    await DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE_CHANGE>(modelNew).ExecuteCommandAsync();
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
        /// <summary>
        /// 获取模板升级记录-项目信息
        /// </summary>
        /// <param name="cid">主表CID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemByMainCid(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE_ITEM, TBL_BD_REGEX, TBL_BD_REGEX, TBL_QM_FREQUENCY, TBL_QM_FREQUENCY>(
                    (a, b, c, d, e) => new object[] {
                JoinType.Left, a.CCHECK_CONTENT==b.CID, JoinType.Left, a.CCHECK_CONTENT_EDIT==c.CID,
                    JoinType.Left, a.CITEM_FREQ_PERIOD_ID==d.CID, JoinType.Left, a.CITEM_FREQ_PERIOD_ID_EDIT==e.CID})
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
        /// 模板版本升级
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> TemplateChange(IMPORT_OBJ obj)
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
                        TBL_NP_TEMPLATE_CHANGE model = await NDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x => x.CID == obj.TempInfo.CID).FirstAsync();
                        if (model == null)
                        {
                            rst.Content = "模板信息获取失败";
                            rst.Success = false;
                            return rst;
                        }
                        var tempnamequery = await NDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(x => x.CGROUP_ID != model.CGROUP_ID && x.CTEMPLATE_NAME.Trim() == obj.TempInfo.CTEMPLATE_NAME.Trim()).ToListAsync();
                        if (tempnamequery.Any())
                        {
                            rst.Content = "模板名称已存在，请修改名称重新导入";
                            rst.Success = false;
                            return rst;
                        }
                        //获取所有化验频次
                        List<TBL_QM_FREQUENCY> frequencyList = await NDB.Queryable<TBL_QM_FREQUENCY>().ToListAsync();
                        string user = CurrentUserName;
                        DateTime dt = DateTime.Now;
                        TBL_NP_TEMPLATE_CHANGE newTemplate = new TBL_NP_TEMPLATE_CHANGE();
                        List<TBL_NP_TEMPLATE_CHANGE_ITEM> list = new List<TBL_NP_TEMPLATE_CHANGE_ITEM>();
                        newTemplate.CUSER_CREATED = user;
                        newTemplate.CDATETIME_CREATED = dt;
                        newTemplate.CTEMPLATE_TYPE_ID = model.CTEMPLATE_TYPE_ID;
                        newTemplate.CGROUP_ID = model.CGROUP_ID;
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
                        int index = 0;
                        foreach (var item in obj.TempItems)
                        {
                            index++;
                            if (string.IsNullOrWhiteSpace(item.CTEMPLATE_ITEM_NAME_EDIT))
                            {
                                rst.Success = false;
                                rst.Content = $"第{index}行项目名称不能为空！";
                                return rst;
                            }
                            TBL_NP_TEMPLATE_CHANGE_ITEM entity = await NDB.Queryable<TBL_NP_TEMPLATE_CHANGE_ITEM>().Where(x => x.CID == item.CID).FirstAsync();
                            if (entity == null)
                            {
                                //新增项目
                                TBL_NP_TEMPLATE_CHANGE_ITEM dtl = new TBL_NP_TEMPLATE_CHANGE_ITEM();
                                dtl.CTEMPLATE_CHANGE_ID = newTemplate.CID;
                                dtl.CTEMPLATE_ITEM_CODE = dtl.CID.ToString();//模板编号
                                dtl.CTEMPLATE_ITEM_NAME_EDIT = item.CTEMPLATE_ITEM_NAME_EDIT;
                                dtl.CTEMPLATE_ITEM_DESC_EDIT = item.CTEMPLATE_ITEM_DESC_EDIT;
                                dtl.CITEM_FREQ_PERIOD_ID_EDIT = item.CITEM_FREQ_PERIOD_ID_EDIT;//化验频次ID
                                dtl.CSEQ_EDIT = item.CSEQ_EDIT;
                                dtl.CTEMPLATE_ITEM_TAG_EDIT = item.CTEMPLATE_ITEM_TAG_EDIT;
                                dtl.CSTANDARD_VALUE_TYPE_EDIT = item.CSTANDARD_VALUE_TYPE_EDIT;
                                dtl.CSTANDARD_VALUE_EDIT = item.CSTANDARD_VALUE_EDIT;
                                dtl.CUNIT_EDIT = item.CUNIT_EDIT;
                                dtl.CIS_SHOW_STANDARD_EDIT = item.CIS_SHOW_STANDARD_EDIT;
                                dtl.CDEVIATION_TYPE_EDIT = item.CDEVIATION_TYPE_EDIT;
                                dtl.CSTANDARD_MAX_VALUE_EDIT = item.CSTANDARD_MAX_VALUE_EDIT;
                                dtl.CSTANDARD_MAX_ALLOW_EDIT = item.CSTANDARD_MAX_ALLOW_EDIT ?? "Y";
                                dtl.CSTANDARD_MIN_VALUE_EDIT = item.CSTANDARD_MIN_VALUE_EDIT;
                                dtl.CSTANDARD_MIN_ALLOW_EDIT = item.CSTANDARD_MIN_ALLOW_EDIT ?? "Y";
                                dtl.CALARM_MAX_VALUE_EDIT = item.CALARM_MAX_VALUE_EDIT;
                                dtl.CALARM_MIN_VALUE_EDIT = item.CALARM_MIN_VALUE_EDIT;
                                dtl.CDEFAULT_VALUE_TYPE_EDIT = 0;//静态数据
                                dtl.CDEFAULT_VALUE_EDIT = item.CDEFAULT_VALUE_EDIT;
                                dtl.CINPUT_TYPE_EDIT = item.CINPUT_TYPE_EDIT;
                                dtl.CLIST_SOURCE_TYPE_EDIT = item.CLIST_SOURCE_TYPE_EDIT;
                                dtl.CLIST_SOURCE_EDIT = item.CLIST_SOURCE_EDIT;
                                dtl.CIS_MUST_EDIT = item.CIS_MUST_EDIT;
                                dtl.CIS_KEY_ITEM_EDIT = item.CIS_KEY_ITEM_EDIT;
                                dtl.CIS_CHECK_RESULT_EDIT = item.CIS_CHECK_RESULT_EDIT;
                                dtl.CCHECK_WAY_EDIT = item.CCHECK_WAY_EDIT;
                                dtl.CCHECK_CONTENT_EDIT = item.CCHECK_CONTENT_EDIT;
                                dtl.CTOOL_ID_EDIT = item.CTOOL_ID_EDIT;
                                dtl.CIS_PHYSICS_LAB_EDIT = item.CIS_PHYSICS_LAB_EDIT;
                                dtl.CIS_CHEMISTAY_LAB_EDIT = item.CIS_CHEMISTAY_LAB_EDIT;
                                dtl.CFORMULA_EDIT = item.CFORMULA_EDIT;//补加量公式
                                dtl.CINPUT_FORMULA_EDIT = item.CINPUT_FORMULA_EDIT;//结果计算公式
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
                                dtl.CITEM_FREQ_PERIOD_ID = entity.CITEM_FREQ_PERIOD_ID_EDIT;//化验频次ID
                                dtl.CITEM_FREQ_PERIOD_ID_EDIT = item.CITEM_FREQ_PERIOD_ID_EDIT;//化验频次ID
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
                                dtl.CDEVIATION_TYPE = entity.CDEVIATION_TYPE_EDIT;
                                dtl.CDEVIATION_TYPE_EDIT = item.CDEVIATION_TYPE_EDIT;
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
                                dtl.CDEFAULT_VALUE_TYPE_EDIT = 0;//静态数据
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
                                dtl.CTOOL_ID = entity.CTOOL_ID_EDIT;
                                dtl.CTOOL_ID_EDIT = item.CTOOL_ID_EDIT;
                                dtl.CIS_PHYSICS_LAB = entity.CIS_PHYSICS_LAB_EDIT;
                                dtl.CIS_PHYSICS_LAB_EDIT = item.CIS_PHYSICS_LAB_EDIT;
                                dtl.CIS_CHEMISTAY_LAB = entity.CIS_CHEMISTAY_LAB_EDIT;
                                dtl.CIS_CHEMISTAY_LAB_EDIT = item.CIS_CHEMISTAY_LAB_EDIT;
                                dtl.CFORMULA = entity.CFORMULA_EDIT;//补加量公式
                                dtl.CFORMULA_EDIT = item.CFORMULA_EDIT;
                                dtl.CINPUT_FORMULA = entity.CINPUT_FORMULA_EDIT;//结果计算公式
                                dtl.CINPUT_FORMULA_EDIT = item.CINPUT_FORMULA_EDIT;
                                list.Add(dtl);
                            }
                        }
                        await NDB.BeginTranAsync();
                        var addIndex = await NDB.Insertable<TBL_NP_TEMPLATE_CHANGE>(newTemplate).ExecuteCommandAsync();
                        if (addIndex != 1)
                        {
                            await NDB.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = "模板版本升级失败！";
                            return rst;
                        }
                        var itemCount = await NDB.Insertable<TBL_NP_TEMPLATE_CHANGE_ITEM>(list).ExecuteCommandAsync();
                        if (itemCount < 1)
                        {
                            await NDB.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = "模板项目升级失败！";
                            return rst;
                        }
                        model.CIS_NEW = "N";
                        int updateCount = await NDB.Updateable<TBL_NP_TEMPLATE_CHANGE>(model).UpdateColumns(x => new { x.CIS_NEW }).ExecuteCommandAsync();
                        if (updateCount != 1)
                        {
                            await NDB.RollbackTranAsync();
                            rst.Success = false;
                            rst.Content = "旧模板更新失败！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"模板【{newTemplate.CTEMPLATE_NAME}】升级成功，状态：待审核";
                        await NDB.CommitTranAsync();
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
        /// 模板审核列表:只获取待审核状态数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAuditData(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            RefAsync<int> totalCount = 0;
            try
            {
                
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_SYS_USER, TBL_SYS_USER>((a, c, d) => new object[] {
                     JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                    .Where(a => a.CIS_NEW == "Y" && a.CTEMPLATE_TYPE_ID == 9 && a.CAUDIT_STATUS == 1 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                    .Select((a, c, d) => new TBL_NP_TEMPLATE_CHANGE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                        CAUDIT_USER_NAME = d.CDISPLAY_NAME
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
        /// 模板审核
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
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
                    TBL_NP_TEMPLATE_CHANGE model = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE>().Where(a => a.CID == obj.CID).FirstAsync();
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
                    List<TBL_NP_TEMPLATE_ITEM> itemlist = new List<TBL_NP_TEMPLATE_ITEM>();
                    int type = 0;
                    if (model.CAUDIT_STATUS == 2)
                    {
                        //审核通过，更新TBL_NP_TEMPLATE表数据
                        entity = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(a => a.CGROUP_ID == model.CGROUP_ID).FirstAsync();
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
                            entity.CTEMP_CONTROL_CODE = model.CTEMP_CONTROL_CODE;
                        }
                        List<TBL_NP_TEMPLATE_CHANGE_ITEM> listItem = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE_ITEM>().Where(a => a.CTEMPLATE_CHANGE_ID == obj.CID).ToListAsync();

                        foreach (var item in listItem)
                        {
                            //循环所有项目
                            TBL_NP_TEMPLATE_ITEM dtl = new TBL_NP_TEMPLATE_ITEM();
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
                            dtl.CITEM_FREQ_PERIOD_ID = item.CITEM_FREQ_PERIOD_ID_EDIT;//化验频次
                            dtl.CTOOL_ID = item.CTOOL_ID_EDIT;
                            dtl.CIS_PHYSICS_LAB = item.CIS_PHYSICS_LAB_EDIT;
                            dtl.CIS_CHEMISTAY_LAB = item.CIS_CHEMISTAY_LAB_EDIT;
                            dtl.CSUM_FIELD = item.CSUM_FIELD_EDIT;//求和字段
                            dtl.CFORMULA = item.CFORMULA_EDIT;//计算公式
                            dtl.CINPUT_FORMULA = item.CINPUT_FORMULA_EDIT;//结果计算公式
                            itemlist.Add(dtl);
                        }
                    }
                    try
                    {
                        if (type != 0)
                        {
                            if (type == 1)
                            {
                                //初始版本审核
                                int intT = await DBProvider.MainDB.Insertable<TBL_NP_TEMPLATE>(entity).ExecuteCommandAsync();
                                if (intT != 1)
                                {
                                    msg = "模板主表插入失败";
                                    ngCount++;
                                    continue;
                                }
                            }
                            else if (type == 2)
                            {
                                //版本升级后审核
                                int intT = await DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE>(entity).ExecuteCommandAsync();
                                if (intT != 1)
                                {
                                    
                                    msg = "模板主表更新失败";
                                    ngCount++;
                                    continue;
                                }
                                int deleteCount = await DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_ITEM>().Where(a => a.CTEMPLATE_ID == entity.CID).ExecuteCommandAsync();
                                if (deleteCount < 1)
                                {
                                   
                                    msg = "模板项目表删除失败";
                                    ngCount++;
                                    continue;
                                }
                                var tasks = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG>().Where(x => x.CTEMPLATE_ID == entity.CID && x.CTASK_STATUS==0).ToListAsync();
                                if (tasks.Count() > 0)
                                {
                                    var taskIds = tasks.Select(x => x.CID).ToList();
                                    var task_items = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().Where(x => taskIds.Contains(x.CASSAY_LOG_ID)).ToListAsync();
                                    if (task_items.Count > 0)
                                    {
                                        var result = await DBProvider.MainDB.Deleteable<TBL_QM_ASSAY_LOG_ITEM>(task_items).ExecuteCommandAsync();
                                        if (result < 1)
                                        {
                                            rst.Success = false;
                                            rst.Content = "删除旧模板待化验任务明细数据失败！";
                                            return rst;
                                        }
                                    }
                                    var result1 = await DBProvider.MainDB.Deleteable<TBL_QM_ASSAY_LOG>(tasks).ExecuteCommandAsync();
                                    if (result1 < 1)
                                    {
                                        rst.Success = false;
                                        rst.Content = "删除旧模板待化验任务数据失败！";
                                        return rst;
                                    }
                                }
                                
                            }
                            int intD = await DBProvider.MainDB.Insertable<TBL_NP_TEMPLATE_ITEM>(itemlist).ExecuteCommandAsync();
                            if (intD < 1)
                            {
                                msg = "模板项目表插入失败";
                                ngCount++;
                                continue;
                            }
                        }
                        var index = await DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE_CHANGE>(model).ExecuteCommandAsync();
                        if (index != 1)
                        {
                            msg = "模板变更记录表更新失败";
                            ngCount++;
                            continue;
                        }
                        okCount++;
                    }
                    catch (Exception ex)
                    {
                        msg = ex.Message;
                        ngCount++;
                        continue;
                    }
                }
                rst.Content = $"{okCount}个模板审核成功，{ngCount}个模板审核失败({msg})";
                
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取模板升级记录
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetChangeLog(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_CHANGE, TBL_SYS_USER, TBL_SYS_USER>((a, c, d) => new object[] {
                      JoinType.Left, a.CCHANGE_USER_ID == c.CUSER_NAME, JoinType.Left, a.CAUDIT_USER_ID == d.CUSER_NAME })
                     .Where(a => a.CTEMPLATE_TYPE_ID == 9 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                     .Select((a, c, d) => new TBL_NP_TEMPLATE_CHANGE
                     {
                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                         CCHANGE_USER_NAME = c.CDISPLAY_NAME,
                         CAUDIT_USER_NAME = d.CDISPLAY_NAME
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
        /// 获取模板下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTemplate(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                .Where(a => a.CTEMPLATE_TYPE_ID == 9 && (a.CTEMPLATE_CODE + a.CTEMPLATE_NAME).Contains(condition))
                .OrderBy(a => a.CTEMPLATE_NAME, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    CTEMPLATE_NAME = a.CTEMPLATE_NAME
                }).Take(number).ToListAsync();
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
    public class Auto_Rule_Model
    {
        public long ruleID { get; set; }
        public Dictionary<string, string> dicParam { get; set; }
        public int qty { get; set; }
        public bool isUpdate { get; set; } = true;
    }
}
