using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class InspectEditController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {
        public InspectEditController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 检验记录编辑查询：只有审核通过的不能改，状态为2
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetEditData(long typeId, long templateId, string orderNo, string itemNo, string startTime, string endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS, TBL_BD_ITEM, view_UserInfo, TBL_SYS_USER, TBL_NP_TEMPLATE>((a, b, c, d, e, f) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID, JoinType.Left, a.CITEM_ID == c.CID, JoinType.Left, a.CINSPECT_USER_NAME == d.UserID,
                    JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME, JoinType.Left, a.CTEMPLATE_ID==f.CID })
                    .Where(a => a.CSTATUS != 2 && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    //.WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(templateId != 0, a => a.CTEMPLATE_ID == templateId)
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, e, f) => c.CITEM_NO.Contains(itemNo))
                    .Select((a, b, c, d, e, f) => new TBL_QM_INSPECT_RECORD
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = c.CITEM_NO,
                        CDISPLAY_NAME = d.UserName,
                        CCHECK_DISPLAY_NAME = e.CDISPLAY_NAME,
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME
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
        /// WEB页面检验记录修改
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateEdit(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                if (obj.InspectItems == null || obj.InspectItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                TBL_QM_INSPECT_RECORD inspectRecord = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().Where(x => x.CID == obj.InspectInfo.CID).FirstAsync();
                if (inspectRecord == null)
                {
                    rst.Success = false;
                    rst.Content = $"检验记录Id{obj.InspectInfo.CID}在MES系统不存在";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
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
    }
}
