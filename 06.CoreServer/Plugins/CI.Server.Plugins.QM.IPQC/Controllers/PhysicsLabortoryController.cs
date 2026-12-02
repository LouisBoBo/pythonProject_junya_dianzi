using CI.Server.Infrastructure;
using CI.Server.Plugins.ProjectManager;
using CI.Server.Plugins.QM.IPQC.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NetTaste;
using NPOI.SS.Formula.Functions;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class PhysicsLabortoryController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {
        public PhysicsLabortoryController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 选择工单弹窗
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMoData(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_MO, TBL_BD_ITEM, TBL_BD_PROCESS>((a, b, c, d) => new object[] {
                    JoinType.Inner, a.CSCAN_BARCODE == b.CORDER_NO, JoinType.Inner, a.CITEM_ID == c.CID, JoinType.Inner, a.CPROCESS_ID == d.CID })
                .Where((a, b, c, d) => a.CSTATUS == 0 && (a.CSCAN_BARCODE + c.CITEM_NO).Contains(condition))
                .OrderBy((a, b, c, d) => a.CSCAN_BARCODE, OrderByType.Asc)
                .Select((a, b, c, d) => new
                {
                    a.CID,
                    a.CINSPECT_CODE,
                    a.CINSPECT_TIME,
                    b.CORDER_NO,
                    b.CMO_LOT,
                    c.CITEM_NO,
                    d.CPROCESS_NAME
                }).Take(number).ToListAsync();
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
        /// 根据工单获取送检信息
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetInfoByOrderNo(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[]  {
                JoinType.Left, a.CITEM_ID==b.CID})
                .Where((a, b) => SqlFunc.IsNull(a.CORDER_NO, "") == orderNo)
                .Select((a, b) => new TBL_MO
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME
                }).FirstAsync();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}在系统不存在，请重新扫描";
                    return rst;
                }
                var entity = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, TBL_SYS_USER>((a, b, c, d) => new object[] {
                    JoinType.Left, a.CITEM_ID==b.CID, JoinType.Left, a.CPROCESS_ID==c.CID,JoinType.Left, a.CINSPECT_USER_NAME==d.CUSER_NAME})
                    .Where((a, b, c, d) => a.CSCAN_BARCODE == orderNo && a.CSTATUS == 0)
                    .Select((a, b, c, d) => new
                    {
                        a.CID,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        b.CITEM_NO,
                        c.CPROCESS_NAME,
                        d.CDISPLAY_NAME,
                        a.CINSPECT_TIME
                    }).FirstAsync();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}还未送检，请重新扫描";
                    return rst;
                }
                rst.Datas = entity;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 通过送检单ID获取检验项目
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateItemByInspectId(long inspectId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_QM_INSPECT_RECORD model = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().FirstAsync(x => x.CID == inspectId);
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"送检单Id{inspectId}在系统不存在";
                    return rst;
                }
                if (model.CSTATUS != 0)
                {
                    rst.Success = false;
                    rst.Content = $"送检单Id{inspectId}已检验，不能重复检验";
                    return rst;
                }
                //只获取物理实验室的项目
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                    JoinType.Left, a.CCHECK_CONTENT==b.CID})
                    .Where((a, b) => SqlFunc.IsNull(a.CIS_PHYSICS_LAB, "N") == "Y" && a.CTEMPLATE_ID == model.CTEMPLATE_ID)
                    .OrderBy((a, b) => a.CSEQ)
                    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CREGEX_NAME = b.CREGEX_NAME
                    }).ToListAsync();
                if (datas == null || datas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"模板Id{model.CTEMPLATE_ID}未配置物理实验室检验项目";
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
        /// 物理实验室检验提交
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Save(WS_OBJ obj)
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
                TBL_QM_INSPECT_RECORD model = DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().Where(x => x.CID == obj.InspectInfo.CID).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"送检单ID{obj.InspectInfo.CID}不存在，保存失败";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string user = obj.InspectInfo.CUSER_CREATED;
                model.CLAB_INSPECT_TIME = dt;//物理实验室检验时间
                model.CLAB_INSPECT_USER_NAME = user;//物理实验室检验人
                model.CUSER_MODIFIED = user;
                model.CDATETIME_MODIFIED = dt;
                model.CSTATUS = 1;//已检验待审核
                if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                {
                    model.CRESULT = 2;//不合格
                }

                List<TBL_QM_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
                //检验项目表
                foreach (var inspectItems in obj.InspectItems)
                {
                    TBL_QM_INSPECTION_RECORD_ITEM inspectRecordItem = new TBL_QM_INSPECTION_RECORD_ITEM();
                    inspectRecordItem.CINSPECTION_RECORD_ID = model.CID;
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
                    inspectRecordItem.CINSEPCT_WAY = 2;//2物理实验室检验
                    inspectRecordItemList.Add(inspectRecordItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Updateable<TBL_QM_INSPECT_RECORD>(model).ExecuteCommandAsync();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "检验主表更新失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_QM_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != obj.InspectItems.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "检验项目表新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = "保存成功";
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
        /// 获取历史记录
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetLogData(string condition, string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, TBL_SYS_USER>((a, b, c, d) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID, JoinType.Left,  a.CUSER_CREATED==d.CUSER_NAME })
                .WhereIF((condition != ""), (a, b, c, d) => a.CSCAN_BARCODE.Contains(condition))
                .WhereIF((process != ""), (a, b, c, d) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d) => a.CIS_LAB == "Y" && a.CSTATUS > 0 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d) => new TBL_QM_INSPECT_RECORD
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.CDISPLAY_NAME
                }).OrderBy(a => a.CID, SqlSugar.OrderByType.Asc)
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
        /// 理化室检验记录查询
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
        /// <param name="org"></param>
        /// <param name="processid">工序</param>
        /// <param name="examinStatus"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPhysicalPageData(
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
            string org,
            long processid = 0,
            int examinStatus = 0)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                bool handCheck = false;//是否传递子项检验条件
                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    handCheck = true;

                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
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
                }

                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    VM_ALL_USER,
                    //TBL_SYS_USER,
                    TBL_NP_TEMPLATE,
                    TBL_MO,
                    TBL_SYS_USER,
                    TBL_SYS_USER_ORG_MAP,
                    TBL_SYS_ORGANIZATION
                    //TBL_QM_FQA_INSPECT_RECORD_ITEM
                    >((a, b, c, d, f, g,h,i,j) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        //JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID == f.CID,
                        JoinType.Left,a.CSCAN_BARCODE == g.CORDER_NO,
                        //JoinType.Left,a.CID==h.CINSPECTION_RECORD_ID
                        JoinType.Left,a.CUSER_CREATED==h.CUSER_NAME,
                        JoinType.Left,h.CID==i.CUSER_ID,
                        JoinType.Left,i.CORG_ID==j.CID
                    })
                    .Where((a, b, c, d, f, g, h, i, j) => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte && f.CTEMPLATE_TYPE_ID == 6)//6理化室模板
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processid != 0, a => a.CPROCESS_ID == processid)
                    .WhereIF(examinStatus > 0, a => a.CSTATUS == examinStatus)
                    .WhereIF(templateId != 0, (a, b, c, d, f, g, h, i, j) => f.CID == templateId)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, f, g, h, i, j) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(!string.IsNullOrEmpty(org), (a, b, c, d, f, g, h, i, j)=> org.Contains(j.CORG_NAME))
                    //.WhereIF(cmoLot != "", (a, b, c, d,  f) => (SqlFunc.IsNull(a.CSCAN_BARCODE, "")).Contains(cmoLot))
                    .WhereIF(CRESULT == 2, a => a.CRESULT != 1)
                    .WhereIF(CRESULT == 1, a => a.CRESULT == 1)
                    .WhereIF(handCheck, a => ids.Contains(a.CID))
                    .OrderBy((a, b, c, d, f, g, h, i, j) => a.CINSPECT_TIME, OrderByType.Desc)
                    .Select((a, b, c, d, f, g, h, i, j) => new TBL_QM_FQA_INSPECT_RECORD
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
                        
                        //CTEMPLATE_ITEM_NAME= SqlFunc.IIF(h.CTEMPLATE_ITEM_NAME== "返检判定", h.CINPUT_VALUE, "/"),
                        CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,//检验人姓名
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,//模板名称
                        CAPPLICATION_STATUS = a.CAPPLICATION_STATUS,//微切片检验状态
                        CDISPLAY_NAME = d.CDISPLAY_NAME,//化验人
                        Proposer =h.CDISPLAY_NAME,//申请人
                        ProposerORG=j.CORG_NAME,//申请人部门
                        JUDGE = "/",
                        DEFECT_AND_QUANTITY = "/"
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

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
        /// 理化室检验记录查询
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
        /// <param name="org"></param>
        /// <param name="processid">工序</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPhysicalPageDataForNoTestAudit(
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
            string org,
            long processid = 0)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<long> ids = new List<long>();
                List<string> types = new List<string> { "板型", "检验类型", "表面处理" };
                bool handCheck = false;//是否传递子项检验条件
                if (!model.IsNullOrEmpty() || !checkType.IsNullOrEmpty() || !surfaceTreatment.IsNullOrEmpty())
                {
                    handCheck = true;

                    var queryList = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD_ITEM>()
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
                }
                
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_FQA_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    VM_ALL_USER,
                    //TBL_SYS_USER,
                    TBL_NP_TEMPLATE,
                    TBL_MO,
                    TBL_SYS_USER,
                    TBL_SYS_USER_ORG_MAP,
                    TBL_SYS_ORGANIZATION
                    //TBL_QM_FQA_INSPECT_RECORD_ITEM
                    >((a, b, c, d, f, g, h, i, j) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        //JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID == f.CID,
                        JoinType.Left,a.CSCAN_BARCODE == g.CORDER_NO,
                        //JoinType.Left,a.CID==h.CINSPECTION_RECORD_ID
                        JoinType.Left,a.CUSER_CREATED==h.CUSER_NAME,
                        JoinType.Left,h.CID==i.CUSER_ID,
                        JoinType.Left,i.CORG_ID==j.CID
                    })
                    .Where((a, b, c, d, f, g, h, i, j) => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte && f.CTEMPLATE_TYPE_ID == 6)//6理化室模板
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processid != 0, a => a.CPROCESS_ID == processid)
                    .Where(a => a.CSTATUS == 1)
                    .Where(a => a.CAPPLICATION_STATUS ==1)
                    .WhereIF(templateId != 0, (a, b, c, d, f, g, h, i, j) => f.CID == templateId)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, f, g, h, i, j) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(!string.IsNullOrEmpty(org), (a, b, c, d, f, g, h, i, j) => org.Contains(j.CORG_NAME))
                    //.WhereIF(cmoLot != "", (a, b, c, d,  f) => (SqlFunc.IsNull(a.CSCAN_BARCODE, "")).Contains(cmoLot))
                    .WhereIF(CRESULT == 2, a => a.CRESULT != 1)
                    .WhereIF(CRESULT == 1, a => a.CRESULT == 1)
                    .WhereIF(handCheck, a => ids.Contains(a.CID))
                    .OrderBy((a, b, c, d, f, g, h, i, j) => a.CINSPECT_TIME, OrderByType.Desc)
                    .Select((a, b, c, d, f, g, h, i, j) => new TBL_QM_FQA_INSPECT_RECORD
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

                        //CTEMPLATE_ITEM_NAME= SqlFunc.IIF(h.CTEMPLATE_ITEM_NAME== "返检判定", h.CINPUT_VALUE, "/"),
                        CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,//检验人姓名
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,//模板名称
                        CAPPLICATION_STATUS = a.CAPPLICATION_STATUS,//微切片检验状态
                        CDISPLAY_NAME = d.CDISPLAY_NAME,//化验人
                        Proposer = h.CDISPLAY_NAME,//申请人
                        ProposerORG = j.CORG_NAME,//申请人部门
                        JUDGE = "/",
                        DEFECT_AND_QUANTITY = "/"
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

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
        /// 审核
        /// </summary>
        /// <param name="longs"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> PhysicalAudit(List<AuditDTO> longs)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (longs.Count<=0)
                {
                    rst.Success = false;
                    rst.Content = "请选择要审核的数据提交！";
                    return rst;
                }
                List<TBL_QM_FQA_INSPECT_RECORD> updateData = new List<TBL_QM_FQA_INSPECT_RECORD>();
                DateTime dt = DateTime.Now;
                foreach (var item in longs)
                {
                    var data = await DBProvider.MainDB.Queryable<TBL_QM_FQA_INSPECT_RECORD>().Where(n => n.CID==item.CID && n.CSTATUS == 1).FirstAsync();
                    if (data!=null)
                    {
                        data.CSTATUS = item.CSTATUS;
                        data.CCONF_DIRECTOR = item.CDISPLAY_NAME;
                        data.CCONF_DIRECTOR_TIME = dt;
                        data.CCONF_DIRECTOR_CONTENT = item.CCHECK_REMARK;
                        updateData.Add(data);
                    }                    
                }
                var audit = await DBProvider.MainDB.Updateable<TBL_QM_FQA_INSPECT_RECORD>(updateData).ExecuteCommandAsync();
                if (audit>0)
                {
                    rst.Success = true;
                    rst.Content = $"审核成功{audit}条";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = $"审核失败，请刷新重试！";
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
