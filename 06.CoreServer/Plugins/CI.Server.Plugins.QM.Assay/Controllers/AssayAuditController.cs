using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.QM.Assay
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class AssayAuditController : BaseRepository<TBL_QM_ASSAY_LOG>
    {
        public AssayAuditController(IUnitOfWork unitOfWork,
       IHttpContextAccessor httpContext,
       IConfiguration configuration,
       ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 审核列表:只获取待审核状态数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAuditData(long wcId, long mtId, int taskStatus, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            RefAsync<int> totalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CMEDICINE_TANK_ID == c.CID,
                    JoinType.Left, a.CSAMPLE_USER == d.CUSER_NAME, JoinType.Left, a.CASSAY_USER == e.CUSER_NAME })
                    .Where((a, b, c, d, e) => a.CCHECK_STATUS == 0 && a.CASSAY_TIME >= startDt && a.CASSAY_TIME <= endDt)
                    .WhereIF(wcId != 0, (a, b, c, d, e) => a.CWC_ID == wcId)
                    .WhereIF(mtId != 0, (a, b, c, d, e) => a.CMEDICINE_TANK_ID == mtId)
                    .WhereIF(taskStatus != -1, (a, b, c, d, e) => a.CTASK_STATUS == taskStatus)
                    .OrderBy((a, b, c, d, e) => b.CWC_NO, OrderByType.Asc)
                    .OrderBy((a, b, c, d, e) => a.CASSAY_TIME, OrderByType.Asc)
                    .Select((a, b, c, d, e) => new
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
                        a.CASSAY_RESULT,
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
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
        /// 化验记录审核接口
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAudit(List<TBL_QM_ASSAY_LOG> list)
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
                List<TBL_QM_ASSAY_LOG> listAdd = new List<TBL_QM_ASSAY_LOG>();//复检任务
                List<TBL_QM_ASSAY_LOG> listUpdate = new List<TBL_QM_ASSAY_LOG>();
                List<TBL_QM_ASSAY_LOG_ITEM> listItem = new List<TBL_QM_ASSAY_LOG_ITEM>();
                foreach (var obj in list)
                {
                    TBL_QM_ASSAY_LOG model = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG>().Where(a => a.CID == obj.CID).FirstAsync();
                    if (model == null)
                    {
                        rst.Content = $"化验Id{obj.CID}查询失败";
                        rst.Success = false;
                        return rst;
                    }
                    if (model.CCHECK_STATUS == 1 || model.CCHECK_STATUS == 2)
                    {
                        rst.Content = $"化验Id{obj.CID}已审核，不需要重新审核";
                        rst.Success = false;
                        return rst;
                    }
                    if (model.CASSAY_STATUS != 5)
                    {
                        rst.Content = $"化验Id{obj.CID}未化验，不能审核";
                        rst.Success = false;
                        return rst;
                    }
                    string user = CurrentUserName;
                    DateTime dt = DateTime.Now;
                    model.CCHECK_USER = user;
                    model.CCHECK_TIME = dt;
                    model.CCHECK_STATUS = obj.CCHECK_STATUS;
                    model.CCHECK_REMARK = obj.CCHECK_REMARK;
                    listUpdate.Add(model);
                    if (obj.IS_RECHECK)
                    {
                        //创建复检任务
                        TBL_QM_ASSAY_LOG itemdb = new TBL_QM_ASSAY_LOG();
                        itemdb.CUSER_CREATED = user;
                        itemdb.CDATETIME_CREATED = dt;
                        itemdb.CTASK_NO = itemdb.CID.ToString();
                        itemdb.CTASK_TYPE = 2;//手动任务
                        itemdb.CTASK_TAG = model.CTASK_TAG;
                        itemdb.CWC_ID = model.CWC_ID;
                        itemdb.CMEDICINE_TANK_ID = model.CMEDICINE_TANK_ID;
                        itemdb.CTASK_STAND_TIME_S = model.CTASK_STAND_TIME_S;
                        itemdb.CTASK_STAND_TIME_E = model.CTASK_STAND_TIME_E;
                        itemdb.CBASE_TASK_NO = model.CTASK_NO;
                        itemdb.CTASK_STATUS = 0;//待执行
                        itemdb.CASSAY_STATUS = 4;//复检待化验
                        itemdb.CCHECK_STATUS = 0;//待审核
                        itemdb.CREMARK = "";
                        itemdb.CTEMPLATE_ID = model.CTEMPLATE_ID;//模板id
                        listAdd.Add(itemdb);
                        List<TBL_QM_ASSAY_LOG_ITEM> items = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().Where(a => a.CASSAY_LOG_ID == obj.CID).ToListAsync();
                        foreach (var item in items)
                        {
                            item.CID = YitIdHelper.NextId();
                            item.CASSAY_LOG_ID = itemdb.CID;
                            item.CINPUT_VALUE = "";
                            listItem.Add(item);
                        }
                    }
                }
                using (var NDB =DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        int intUpdate = NDB.Updateable<TBL_QM_ASSAY_LOG>(listUpdate).ExecuteCommand();
                        if (intUpdate != listUpdate.Count)
                        {
                            rst.Content = "审核失败，操作已回滚";
                            rst.Success = false;
                            NDB.RollbackTran();
                            return rst;
                        }
                        int intAdd = NDB.Insertable<TBL_QM_ASSAY_LOG>(listAdd).ExecuteCommand();
                        if (intAdd != listAdd.Count)
                        {
                            rst.Content = "复检任务主表新增失败，操作已回滚";
                            rst.Success = false;
                            NDB.RollbackTran();
                            return rst;
                        }
                        int intAddItem = NDB.Insertable<TBL_QM_ASSAY_LOG_ITEM>(listItem).ExecuteCommand();
                        if (intAddItem != listItem.Count)
                        {
                            rst.Content = "复检任务项目表新增失败，操作已回滚";
                            rst.Success = false;
                            NDB.RollbackTran();
                            return rst;
                        }
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                    NDB.CommitTran();
                    rst.Success = true;
                    if (list[0].CCHECK_STATUS == 1)
                    {
                        rst.Content = $"{list.Count}条记录审核通过";
                    }
                    if (list[0].CCHECK_STATUS == 2)
                    {
                        if (list[0].IS_RECHECK)
                        {
                            rst.Content = $"{list.Count}条记录审核驳回，已创建复检任务";
                        }
                        else
                        {
                            rst.Content = $"{list.Count}条记录审核驳回";
                        }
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
    }
}
