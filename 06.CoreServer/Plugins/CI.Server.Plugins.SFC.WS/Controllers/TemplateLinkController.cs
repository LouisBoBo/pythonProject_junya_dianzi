using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using NetTaste;
using Spire.Doc;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class TemplateLinkController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public TemplateLinkController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public override async Task<FunctionResult> GetAll(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                //只查询模板类型=生产记录模板
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                .Where(a => a.CTEMPLATE_TYPE_ID == 1 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + SqlFunc.IsNull(a.CTEMPLATE_DESC, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    a.CDATETIME_CREATED,
                    a.CTEMPLATE_CODE,
                    a.CTEMPLATE_NAME,
                    a.CTEMPLATE_DESC,
                    a.CTEMPLATE_VERSION
                })
                .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 通过模板ID获取关联设备
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetItemById(long templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_BD_WC, TBL_SYS_DICTIONARY>(
                    (a, b, c) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, b.CWC_TYPE == c.CID })
                .Where(a => a.CTEMPLATE_ID == templateId)
                .Select((a, b, c) => new
                {
                    a.CWC_ID,
                    b.CWC_NO,
                    b.CWC_NAME,
                    CWC_TYPE_NAME = c.CDIC_NAME
                })
                .MergeTable().OrderBy(x => x.CWC_NO, OrderByType.Asc).ToList();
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
        /// 移除关联设备（cid=0移除全部）
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult DelItemById(long templateId, long wcId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (wcId != 0)
                {
                    TBL_SFC_WS_TEMPLATE_LINK model = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK>()
                        .Where(x => x.CTEMPLATE_ID == templateId && x.CWC_ID == wcId).First();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败，请刷新后重试！";
                        return rst;
                    }
                    int delCount = DBProvider.MainDB.Deleteable<TBL_SFC_WS_TEMPLATE_LINK>(model).ExecuteCommand();
                    if (delCount < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Content = "删除成功！";
                }
                else
                {
                    int delCount = DBProvider.MainDB.Deleteable<TBL_SFC_WS_TEMPLATE_LINK>().Where(x => x.CTEMPLATE_ID == templateId).ExecuteCommand();
                    if (delCount < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Content = "全部删除成功！";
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
        /// 获取工作中心信息
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetWcList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "") + SqlFunc.IsNull(a.CWC_DESC, "") + SqlFunc.IsNull(b.CDIC_NAME, "")).Contains(condition))
                    .OrderBy((a, b) => a.CWC_NO)
                    .Select((a, b) => new
                    {
                        CWC_ID = a.CID,
                        CWC_NO = a.CWC_NO,
                        CWC_NAME = a.CWC_NAME,
                        CPARENT_WC_ID = a.CPARENT,
                        CWC_TYPE_NAME = b.CDIC_NAME
                    }).ToList();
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
        /// 保存模板关联设备
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult Save(List<TBL_SFC_WS_TEMPLATE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据为空，保存失败！";
                    return rst;
                }
                List<TBL_SFC_WS_TEMPLATE_LINK> datas = new List<TBL_SFC_WS_TEMPLATE_LINK>();
                foreach (var item in list)
                {
                    if (!DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK>().Where(x => x.CTEMPLATE_ID == item.CTEMPLATE_ID && x.CWC_ID == item.CWC_ID).Any())
                    {
                        TBL_SFC_WS_TEMPLATE_LINK model = new TBL_SFC_WS_TEMPLATE_LINK();
                        model.CTEMPLATE_ID = item.CTEMPLATE_ID;
                        model.CWC_ID = item.CWC_ID;
                        datas.Add(model);
                    }
                }
                DBProvider.MainDB.Insertable<TBL_SFC_WS_TEMPLATE_LINK>(datas).ExecuteCommand();
                rst.Content = "保存成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 通过设备编码获取工序
        /// </summary>
        /// <param name="wcNo"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetProcessByWc(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC model = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == wcNo).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "设备编码不存在，请重新扫描";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK>().Where(x => x.CWC_ID == model.CID).Any())
                {
                    rst.Success = false;
                    rst.Content = "设备编码还未绑定模板，请先绑定模板";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC_PROCESS_LINK>().Where(x => x.CWC_ID == model.CID).Any())
                {
                    rst.Success = false;
                    rst.Content = "设备编码还未绑定工序，请先绑定工序";
                    return rst;
                }
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 通过设备编码，获取工序和模板
        /// </summary>
        /// <param name="wcNo"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetTemplateByWc(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC model = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == wcNo).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "设备编码不存在，请重新扫描";
                    return rst;
                }
                List<TBL_NP_TEMPLATE> listTemplate = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b, c) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Left, a.CTEMPLATE_ID==c.CTEMPLATE_ID})
                    .Where((a, b, c) => a.CWC_ID == model.CID)
                    .Select((a, b, c) => new TBL_NP_TEMPLATE
                    {
                        CID = b.CID,
                        CTEMPLATE_NAME = b.CTEMPLATE_NAME,
                        CIS_NO_ORDER = SqlFunc.IsNull(c.CIS_NO_ORDER, "N")
                    }).ToList();
                if (listTemplate == null || listTemplate.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "设备编码还未绑定模板，请先绑定模板";
                    return rst;
                }
                List<TBL_BD_PROCESS> listProcess = DBProvider.MainDB.Queryable<TBL_BD_WC_PROCESS_LINK, TBL_BD_PROCESS>((a, b) => new object[] {
                JoinType.Inner, a.CPROCESS_ID==b.CID})
                    .Where((a, b) => a.CWC_ID == model.CID)
                    .Select((a, b) => new TBL_BD_PROCESS
                    {
                        CID = b.CID,
                        CPROCESS_NAME = b.CPROCESS_NAME
                    }).ToList();
                if (listProcess == null || listProcess.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "设备编码还未绑定工序，请先绑定工序";
                    return rst;
                }
                model.CTEMPLATE_LIST = listTemplate;
                model.CPROCESS_LIST = listProcess;
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        ///  不需要报工模板
        /// </summary>
        /// <param name="wcNo"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetTemplateByWcWithoutTemplate(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC model = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == wcNo).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "设备编码不存在，请重新扫描";
                    return rst;
                }
                //List<TBL_NP_TEMPLATE> listTemplate = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b, c) => new object[] {
                //JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Left, a.CTEMPLATE_ID==c.CTEMPLATE_ID})
                //    .Where((a, b, c) => a.CWC_ID == model.CID)
                //    .Select((a, b, c) => new TBL_NP_TEMPLATE
                //    {
                //        CID = b.CID,
                //        CTEMPLATE_NAME = b.CTEMPLATE_NAME,
                //        CIS_NO_ORDER = SqlFunc.IsNull(c.CIS_NO_ORDER, "N")
                //    }).ToList();
                //if (listTemplate == null || listTemplate.Count == 0)
                //{
                //    rst.Success = false;
                //    rst.Content = "设备编码还未绑定模板，请先绑定模板";
                //    return rst;
                //}
                List<TBL_BD_PROCESS> listProcess = DBProvider.MainDB.Queryable<TBL_BD_WC_PROCESS_LINK, TBL_BD_PROCESS>((a, b) => new object[] {
                JoinType.Inner, a.CPROCESS_ID==b.CID})
                    .Where((a, b) => a.CWC_ID == model.CID)
                    .Select((a, b) => new TBL_BD_PROCESS
                    {
                        CID = b.CID,
                        CPROCESS_NAME = b.CPROCESS_NAME
                    }).ToList();
                if (listProcess == null || listProcess.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "设备编码还未绑定工序，请先绑定工序";
                    return rst;
                }
                model.CTEMPLATE_LIST = new List<TBL_NP_TEMPLATE>();
                model.CPROCESS_LIST = listProcess;
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 通过设备获取工序对应的工单
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetMoByWc(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "设备编码不能为空，请先扫描设备编码";
                    return rst;
                }
                //获取工序
                List<TBL_BD_PROCESS> list = DBProvider.MainDB.Queryable<TBL_BD_WC_PROCESS_LINK, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c) => new object[]  {
                JoinType.Inner, a.CPROCESS_ID==b.CID, JoinType.Inner, a.CWC_ID==c.CID})
                    .Where((a, b, c) => c.CWC_NO == wcNo)
                    .Select((a, b, c) => new TBL_BD_PROCESS
                    {
                        CPROCESS_NO = b.CPROCESS_NO
                    })
                    .ToList();
                List<string> arr = new List<string>();
                foreach (var item in list)
                {
                    arr.Add(item.CPROCESS_NO);
                }
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}还未绑定工序，请先绑定工序";
                    return rst;
                }
                List<MO_DATA> list1 = new List<MO_DATA>();
                var datas = DBProvider.MainDB.Queryable<TBL_MO, VW_WIP_Online>((a, b) => new object[]  {
                JoinType.Left, a.CMO_LOT==b.FlowCardNo})
                    .WhereIF(arr.Count > 0, (a, b) => arr.Contains(b.ProcessID))
                .Where((a, b) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(b.ProductID, "")).Contains(condition))
                .OrderBy(a => a.CORDER_NO)//升序
                .Select((a, b) => new MO_DATA
                {
                    CID=a.CID,
                    CMO_LOT = a.CORDER_NO,
                    CLOT = a.CMO_LOT,
                    CITEM_NO = b.ProductID,
                    CPLAN_QTY=a.CPLAN_QTY,
                    CSTATUS=0
                }).ToList();
                var datas1 = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_MO, TBL_BD_ITEM, TBL_BD_WC>((a, b, c, d) => new object[] { 
                    JoinType.Inner, a.CSCAN_BARCODE == b.CORDER_NO, JoinType.Inner, b.CITEM_ID == c.CID, JoinType.Inner, a.CWC_ID == d.CID })
                    .Where((a, b, c, d) => d.CWC_NO == wcNo && a.CIS_FINISH == "N" && (SqlFunc.IsNull(b.CORDER_NO, "") + SqlFunc.IsNull(b.CMO_LOT, "") + SqlFunc.IsNull(c.CITEM_NO, "")).Contains(condition))
                    .OrderBy((a,b,c,d)=>a.CSTART_TIME,OrderByType.Desc)
                    .Select((a, b, c, d) => new MO_DATA
                    {
                        CID=b.CID,
                        CMO_LOT = b.CORDER_NO,
                        CLOT = b.CMO_LOT,
                        CITEM_NO=c.CITEM_NO,
                        CPLAN_QTY=b.CPLAN_QTY,
                        CSTATUS = 1
                    }).Take(10).ToList();
                list1.AddRange(datas1);
                list1.AddRange(datas);
                if (list1.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未在该工作中心找到工单数据！";
                    return rst;
                }
                rst.Datas = list1;
               
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        

        public class MO_DATA
        {
            public long CID { get; set; }
            public string CMO_LOT { get; set; }
            public string CLOT { get; set; }
            public string CITEM_NO { get; set; }
            public decimal? CPLAN_QTY { get; set; }
            //工单状态，0代表未做生产记录的工单，1代表已开工但未完工的工单
            public int CSTATUS { get; set; }

            public int CIS_FINISH { get; set; }
        }

        /// <summary>
        /// 获取所有在制工单
        /// </summary>
        [HttpGet]
        public FunctionResult GetAllWorkMo(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "设备编码不能为空，请先扫描设备编码";
                    return rst;
                }
                var datas = DBProvider.MainDB.Queryable<TBL_MO, VW_WIP_Online>((a, b) => new object[]  {
                JoinType.Left, a.CMO_LOT==b.FlowCardNo})
                .Where((a, b) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(b.ProductID, "")).Contains(condition))
                .OrderBy(a => a.CORDER_NO)//升序
                .Select((a, b) => new
                {
                    a.CID,
                    CMO_LOT = a.CORDER_NO,
                    CLOT = a.CMO_LOT,
                    CITEM_NO = b.ProductID,
                    a.CPLAN_QTY
                }).ToList();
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
        /// 批量报工，工单弹窗获取数据
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="condition"></param>
        /// <param name="templateId"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetMoByProcessId(long processId, string condition, long? templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (processId == 0)
                {
                    rst.Success = false;
                    rst.Content = "工序Id不能为空，请先选择工序";
                    return rst;
                }
                //获取工序
                TBL_BD_PROCESS model = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CID == processId).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序Id{processId}在MES系统不存在";
                    return rst;
                }
                //var datas = DBProvider.MainDB.Queryable<TBL_MO, VW_WIP_Online>((a, b) => new object[]  {
                //JoinType.Inner, a.CMO_LOT==b.FlowCardNo})
                //.With(SqlWith.NoLock)
                //.Where((a, b) => b.ProcessID == model.CPROCESS_NO &&
                //(SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(b.ProductID, "")).Contains(condition))
                //.OrderBy(a => a.CORDER_NO)//升序
                //.Select((a, b) => new
                //{
                //    a.CID,
                //    CMO_LOT = a.CORDER_NO,
                //    CLOT = a.CMO_LOT,
                //    CITEM_NO = b.ProductID,
                //    CPLAN_QTY = b.Wip
                //}).Take(50).ToList();

                //2024-07-02 Bowen：通过存储过程获取数据
                var p1 = new SugarParameter("@processNo", model.CPROCESS_NO);
                var p2 = new SugarParameter("@wcNo", "");
                var p3 = new SugarParameter("@condition", condition);
                var p4 = new SugarParameter("@templateId", templateId);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_MO_POPUP_DATA", p1, p2, p3, p4);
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
        /// 通过工单获取数据
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="orderNo"></param>
        /// <param name="type">类型：1生产记录、2检验生产记录</param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetInfoByNo(string wcNo, string orderNo, int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var wcP = new SugarParameter("@wcNo", wcNo);
                var orderP = new SugarParameter("@orderNo", orderNo);
                var typeP = new SugarParameter("@type", type);
                var msg = new SugarParameter("@msg", null, true);//设置为output
                var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_SCAN_MO", wcP, orderP, typeP, msg);
                if (!string.IsNullOrEmpty(msg.Value.ToString()))
                {
                    rst.Success = false;
                    rst.Content = msg.Value.ToString();
                    return rst;
                }
                if (dt == null || dt.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工单工艺流程和设备绑定的工序不匹配";
                    return rst;
                }
                long cwcId = Convert.ToInt64(dt.Rows[0]["CWC_ID"].ToString());

                //获取生产记录模板
                //var listTemplate = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b, c) => new object[]  {
                //JoinType.Inner, a.CTEMPLATE_ID==b.CID, JoinType.Left, a.CTEMPLATE_ID==c.CTEMPLATE_ID})
                //.Where((a, b, c) => a.CWC_ID == cwcId)
                //.OrderBy((a) => a.CWC_ID)
                //.Select((a, b, c) => new MODEL_TEMPLATE
                //{
                //    CTEMPLATE_ID = b.CID,
                //    CTEMPLATE_NAME = b.CTEMPLATE_NAME,
                //    CIS_FINISH = SqlFunc.IsNull(c.CIS_FIRST_COMMIT, "N"),
                //    CIS_AUTO_GET_NUMBER = SqlFunc.IsNull(c.CIS_AUTO_GET_NUMBER,"N"),
                //    CIS_LOCK_NUMBER= SqlFunc.IsNull(c.CIS_LOCK_NUMBER, "N"),
                //    CIS_CONTROL_NUMBER = SqlFunc.IsNull(c.CIS_CONTROL_NUMBER, "N")
                //}).ToList();                
                var wcIdP = new SugarParameter("@wcId", cwcId);
                var orderNoP = new SugarParameter("@orderNo", orderNo);
                var msgTemp = new SugarParameter("@msg", null, true);//设置为output
                var listTemplate = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_SCAN_MO_TEMPLATE", wcIdP, orderNoP, msgTemp);
                if (!string.IsNullOrEmpty(msgTemp.Value.ToString()))
                {
                    rst.Success = false;
                    rst.Content = msg.Value.ToString();
                    return rst;
                }
                if (listTemplate == null || listTemplate.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}还未绑定模板，请先绑定模板";
                    return rst;
                }
                for (int i = 0; i < listTemplate.Rows.Count; i++)
                {
                    long templateId = Convert.ToInt64(listTemplate.Rows[i]["CTEMPLATE_ID"].ToString());
                    if (listTemplate.Rows[i]["CIS_FINISH"].ToString() == "N")
                    {
                        //判断是否有开工记录
                        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                            JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                            .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "N" && a.CSCAN_BARCODE == orderNo && a.CWC_ID == cwcId && a.CTEMPLATE_ID == templateId).Any())
                        {
                            //存在开工记录
                            listTemplate.Rows[i]["CIS_FINISH"] = "Y";
                        }
                    }

                }
                string isFirstCommit = "N";//是否一次报工，默认为false
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                int seTimespan = 0;//开工完工最小时间间隔（min）
                int nextTemespan = 0;//相同lot卡下一次开工最小时间间隔（min）
                string iscontrolnumber = "N";
                string is_pm = "N";
                string is_ipqc_first = "N";

                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                   .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == Convert.ToInt64(listTemplate.Rows[0]["CTEMPLATE_ID"])).First();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                    seTimespan = modelConfig.CSE_TIMESPAN ?? 0;
                    nextTemespan = modelConfig.CNEXT_TIMESPAN ?? 0;
                    iscontrolnumber = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                    is_pm = modelConfig.CIS_PM ?? "N";
                    is_ipqc_first = modelConfig.CIS_IPQC_FIRST ?? "N";
                }

                //foreach (var item in listTemplate)
                //{
                //    var sumQty = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                //        .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == item.CTEMPLATE_ID && x.CSCAN_BARCODE == orderNo && x.CWC_ID == cwcId && x.CIS_FINISH == "Y")
                //        .Select(x => SqlFunc.AggregateSum(x.CWORK_NUMBER)).First();
                //    if (sumQty > 0)
                //    {
                //        //获取已报工数量
                //        item.CFINISH_QTY = sumQty;
                //    }
                //    if (item.CIS_FINISH == "N")
                //    {
                //        //判断是否有开工记录
                //        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                //        JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                //            .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "N" && a.CSCAN_BARCODE == orderNo && a.CWC_ID == cwcId && a.CTEMPLATE_ID == item.CTEMPLATE_ID).Any())
                //        {
                //            //存在开工记录
                //            item.CIS_FINISH = "Y";
                //        }
                //    }
                //}
                List<MODEL_QTY> listQty = new List<MODEL_QTY>();
                List<IMAGE_OBJECT> listImg = new List<IMAGE_OBJECT>();
                MODEL_PROCESS defaultProcess = new MODEL_PROCESS();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    long processId = Convert.ToInt64(dt.Rows[i]["CPROCESS_ID"].ToString());
                    long tempProcessId = Convert.ToInt64(dt.Rows[i]["CDEFAULT_PROCESS"].ToString());
                    string customerCode = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                    //string itemNo = dt.Rows[i]["CITEM_NO"].ToString();
                    long itemId = Convert.ToInt64(dt.Rows[i]["CITEM_ID"].ToString());
                    long parentWcId = 0;
                    if (long.TryParse(dt.Rows[i]["CPARENT_WC_ID"].ToString(), out var result))
                    {
                        parentWcId = result;
                    }
                    decimal planQty = Convert.ToDecimal(dt.Rows[i]["CPLAN_QTY"].ToString());
                    decimal setPcsQty = Convert.ToInt32(dt.Rows[i]["SETperPCS"].ToString());
                    //获取提示信息
                    TBL_SFC_WS_TIP tipModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(a => a.CCUSTOMER_NO == customerCode && a.CWC_ID == parentWcId).First();
                    if (tipModel == null)
                    {
                        tipModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(a => a.CITEM_ID == itemId && a.CWC_ID == parentWcId).First();
                    }
                    if (tipModel != null)
                    {
                        if (!string.IsNullOrEmpty(tipModel.CTIP_CONTENT))
                        {
                            dt.Rows[i]["CPROMPT"] = tipModel.CTIP_CONTENT;
                        }
                        List<TBL_SFC_WS_TIP_IMAGE> imgList = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP_IMAGE>().Where(a => a.CWS_TIP_ID == tipModel.CID).ToList();
                        foreach (var item in imgList)
                        {
                            IMAGE_OBJECT img = new IMAGE_OBJECT();
                            img.CIMAGE_CONTENT = item.CIMAGE_CONTENT;
                            listImg.Add(img);
                        }
                    }
                    if (type == 2)
                    {
                        if (processId == tempProcessId && listTemplate.Rows.Count == 0)
                        {
                            string unit = listTemplate.Rows[0]["CUNIT"].ToString();//单位，默认PCS
                            defaultProcess.CPROCESS_ID = tempProcessId;
                            defaultProcess.CWC_ID = Convert.ToInt64(dt.Rows[i]["CWC_ID"].ToString());
                            defaultProcess.CPROCESS_NAME = dt.Rows[i]["CPROCESS_NAME"].ToString();
                            defaultProcess.CITEM_NO = dt.Rows[i]["CITEM_NO"].ToString();
                            if (!string.IsNullOrEmpty(unit) && unit.Trim() == "SET")
                            {
                                defaultProcess.CPLAN_QTY = planQty / setPcsQty;
                            }
                            else
                            {
                                defaultProcess.CPLAN_QTY = planQty;
                            }
                            defaultProcess.CMO_LOT = dt.Rows[i]["CMO_LOT"].ToString();
                            defaultProcess.CUNIT = dt.Rows[i]["CUNIT"].ToString();
                            defaultProcess.CPROMPT = dt.Rows[i]["CPROMPT"].ToString();
                            defaultProcess.CUSTOMER_CODE = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                        }
                    }
                    else
                    {
                        if (processId == tempProcessId)
                        {
                            defaultProcess.CPROCESS_ID = tempProcessId;
                            defaultProcess.CWC_ID = Convert.ToInt64(dt.Rows[i]["CWC_ID"].ToString());
                            defaultProcess.CPROCESS_NAME = dt.Rows[i]["CPROCESS_NAME"].ToString();
                            defaultProcess.CITEM_NO = dt.Rows[i]["CITEM_NO"].ToString();
                            defaultProcess.CPLAN_QTY = planQty;
                            defaultProcess.CMO_LOT = dt.Rows[i]["CMO_LOT"].ToString();
                            defaultProcess.CUNIT = dt.Rows[i]["CUNIT"].ToString();
                            defaultProcess.CPROMPT = dt.Rows[i]["CPROMPT"].ToString();
                            defaultProcess.CUSTOMER_CODE = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                        }
                    }
                    for (int j = 0; j < listTemplate.Rows.Count; j++)
                    {
                        long templateId = Convert.ToInt64(listTemplate.Rows[j]["CTEMPLATE_ID"].ToString());
                        string unit = listTemplate.Rows[j]["CUNIT"].ToString();//单位，默认PCS
                        MODEL_QTY qtyModel = new MODEL_QTY();
                        qtyModel.CPROCESS_ID = processId;
                        qtyModel.CTEMPLATE_ID = templateId;
                        var sumQty = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                        .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == templateId && x.CSCAN_BARCODE == orderNo && x.CPROCESS_ID == processId && x.CIS_FINISH == "Y")
                        .Select(x => SqlFunc.AggregateSum(x.CWORK_NUMBER)).First();
                        if (sumQty > 0)
                        {
                            //获取已报工数量
                            qtyModel.CFINISH_QTY = sumQty;
                        }
                        if (!string.IsNullOrEmpty(unit) && unit.Trim() == "SET")
                        {
                            qtyModel.CPLAN_QTY = planQty / setPcsQty;
                        }
                        else
                        {
                            qtyModel.CPLAN_QTY = planQty;
                        }
                        listQty.Add(qtyModel);
                    }
                }
                rst.Datas = new { PROCESS = dt, TEMPLATE = listTemplate, QTY = listQty, DEFAULT_PROCESS = defaultProcess, IMAGES = listImg };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 通过工单获取数据 骏亚电子
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="orderNo"></param>
        /// <param name="type">类型：1生产记录、2检验生产记录</param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetInfoByNoJYDZ(string wcNo, string orderNo, int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var wcP = new SugarParameter("@wcNo", wcNo);
                var orderP = new SugarParameter("@orderNo", orderNo);
                var typeP = new SugarParameter("@type", type);
                var msg = new SugarParameter("@msg", null, true);//设置为output
                var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_SCAN_MO", wcP, orderP, typeP, msg);
                if (!string.IsNullOrEmpty(msg.Value.ToString()))
                {
                    rst.Success = false;
                    rst.Content = msg.Value.ToString();
                    return rst;
                }
                if (dt == null || dt.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工单工艺流程和设备绑定的工序不匹配";
                    return rst;
                }
                long cwcId = Convert.ToInt64(dt.Rows[0]["CWC_ID"].ToString());

                DataTable listTemplate = new DataTable();

                //获取生产记录模板
                //var listTemplate = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b, c) => new object[]  {
                //JoinType.Inner, a.CTEMPLATE_ID==b.CID, JoinType.Left, a.CTEMPLATE_ID==c.CTEMPLATE_ID})
                //.Where((a, b, c) => a.CWC_ID == cwcId)
                //.OrderBy((a) => a.CWC_ID)
                //.Select((a, b, c) => new MODEL_TEMPLATE
                //{
                //    CTEMPLATE_ID = b.CID,
                //    CTEMPLATE_NAME = b.CTEMPLATE_NAME,
                //    CIS_FINISH = SqlFunc.IsNull(c.CIS_FIRST_COMMIT, "N"),
                //    CIS_AUTO_GET_NUMBER = SqlFunc.IsNull(c.CIS_AUTO_GET_NUMBER,"N"),
                //    CIS_LOCK_NUMBER= SqlFunc.IsNull(c.CIS_LOCK_NUMBER, "N"),
                //    CIS_CONTROL_NUMBER = SqlFunc.IsNull(c.CIS_CONTROL_NUMBER, "N")
                //}).ToList();
                //
                /*
                var wcIdP = new SugarParameter("@wcId", cwcId);
                var orderNoP = new SugarParameter("@orderNo", orderNo);
                var msgTemp = new SugarParameter("@msg", null, true);//设置为output
                var listTemplate = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_SCAN_MO_TEMPLATE", wcIdP, orderNoP, msgTemp);
                if (!string.IsNullOrEmpty(msgTemp.Value.ToString()))
                {
                    rst.Success = false;
                    rst.Content = msg.Value.ToString();
                    return rst;
                }
                if (listTemplate == null || listTemplate.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}还未绑定模板，请先绑定模板";
                    return rst;
                }
                for (int i = 0; i < listTemplate.Rows.Count; i++)
                {
                    long templateId = Convert.ToInt64(listTemplate.Rows[i]["CTEMPLATE_ID"].ToString());
                    if (listTemplate.Rows[i]["CIS_FINISH"].ToString() == "N")
                    {
                        //判断是否有开工记录
                        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                            JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                            .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "N" && a.CSCAN_BARCODE == orderNo && a.CWC_ID == cwcId && a.CTEMPLATE_ID == templateId).Any())
                        {
                            //存在开工记录
                            listTemplate.Rows[i]["CIS_FINISH"] = "Y";
                        }
                    }

                }
                
                string isFirstCommit = "N";//是否一次报工，默认为false
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                int seTimespan = 0;//开工完工最小时间间隔（min）
                int nextTemespan = 0;//相同lot卡下一次开工最小时间间隔（min）
                string iscontrolnumber = "N";
                string is_pm = "N";
                string is_ipqc_first = "N";

                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                   .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == Convert.ToInt64(listTemplate.Rows[0]["CTEMPLATE_ID"])).First();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                    seTimespan = modelConfig.CSE_TIMESPAN ?? 0;
                    nextTemespan = modelConfig.CNEXT_TIMESPAN ?? 0;
                    iscontrolnumber = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                    is_pm = modelConfig.CIS_PM ?? "N";
                    is_ipqc_first = modelConfig.CIS_IPQC_FIRST ?? "N";
                }
                */
                //foreach (var item in listTemplate)
                //{
                //    var sumQty = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                //        .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == item.CTEMPLATE_ID && x.CSCAN_BARCODE == orderNo && x.CWC_ID == cwcId && x.CIS_FINISH == "Y")
                //        .Select(x => SqlFunc.AggregateSum(x.CWORK_NUMBER)).First();
                //    if (sumQty > 0)
                //    {
                //        //获取已报工数量
                //        item.CFINISH_QTY = sumQty;
                //    }
                //    if (item.CIS_FINISH == "N")
                //    {
                //        //判断是否有开工记录
                //        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                //        JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                //            .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "N" && a.CSCAN_BARCODE == orderNo && a.CWC_ID == cwcId && a.CTEMPLATE_ID == item.CTEMPLATE_ID).Any())
                //        {
                //            //存在开工记录
                //            item.CIS_FINISH = "Y";
                //        }
                //    }
                //}
                List<MODEL_QTY> listQty = new List<MODEL_QTY>();
                List<IMAGE_OBJECT> listImg = new List<IMAGE_OBJECT>();
                MODEL_PROCESS defaultProcess = new MODEL_PROCESS();

                string unit = "PNL";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    long processId = Convert.ToInt64(dt.Rows[i]["CPROCESS_ID"].ToString());
                    long tempProcessId = Convert.ToInt64(dt.Rows[i]["CDEFAULT_PROCESS"].ToString());
                    string customerCode = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                    //string itemNo = dt.Rows[i]["CITEM_NO"].ToString();
                    long itemId = Convert.ToInt64(dt.Rows[i]["CITEM_ID"].ToString());
                    long parentWcId = 0;
                    if (long.TryParse(dt.Rows[i]["CPARENT_WC_ID"].ToString(), out var result))
                    {
                        parentWcId = result;
                    }
                    decimal planQty = Convert.ToDecimal(dt.Rows[i]["CPLAN_QTY"].ToString());
                    decimal setPcsQty = Convert.ToInt32(dt.Rows[i]["SETperPCS"].ToString());
                    //获取提示信息
                    TBL_SFC_WS_TIP tipModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(a => a.CCUSTOMER_NO == customerCode && a.CWC_ID == parentWcId).First();
                    if (tipModel == null)
                    {
                        tipModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(a => a.CITEM_ID == itemId && a.CWC_ID == parentWcId).First();
                    }
                    if (tipModel != null)
                    {
                        if (!string.IsNullOrEmpty(tipModel.CTIP_CONTENT))
                        {
                            dt.Rows[i]["CPROMPT"] = tipModel.CTIP_CONTENT;
                        }
                        List<TBL_SFC_WS_TIP_IMAGE> imgList = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP_IMAGE>().Where(a => a.CWS_TIP_ID == tipModel.CID).ToList();
                        foreach (var item in imgList)
                        {
                            IMAGE_OBJECT img = new IMAGE_OBJECT();
                            img.CIMAGE_CONTENT = item.CIMAGE_CONTENT;
                            listImg.Add(img);
                        }
                    }
                    if (type == 2)
                    {
                        if (processId == tempProcessId && listTemplate.Rows.Count == 0)
                        {
                            //string unit = listTemplate.Rows[0]["CUNIT"].ToString();//单位，默认PCS
                            defaultProcess.CPROCESS_ID = tempProcessId;
                            defaultProcess.CWC_ID = Convert.ToInt64(dt.Rows[i]["CWC_ID"].ToString());
                            defaultProcess.CPROCESS_NAME = dt.Rows[i]["CPROCESS_NAME"].ToString();
                            defaultProcess.CITEM_NO = dt.Rows[i]["CITEM_NO"].ToString();
                            if (!string.IsNullOrEmpty(unit) && unit.Trim() == "SET")
                            {
                                defaultProcess.CPLAN_QTY = planQty / setPcsQty;
                            }
                            else
                            {
                                defaultProcess.CPLAN_QTY = planQty;
                            }
                            defaultProcess.CMO_LOT = dt.Rows[i]["CMO_LOT"].ToString();
                            defaultProcess.CUNIT = dt.Rows[i]["CUNIT"].ToString();
                            defaultProcess.CPROMPT = dt.Rows[i]["CPROMPT"].ToString();
                            defaultProcess.CUSTOMER_CODE = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                        }
                    }
                    else
                    {
                        if (processId == tempProcessId)
                        {
                            defaultProcess.CPROCESS_ID = tempProcessId;
                            defaultProcess.CWC_ID = Convert.ToInt64(dt.Rows[i]["CWC_ID"].ToString());
                            defaultProcess.CPROCESS_NAME = dt.Rows[i]["CPROCESS_NAME"].ToString();
                            defaultProcess.CITEM_NO = dt.Rows[i]["CITEM_NO"].ToString();
                            defaultProcess.CPLAN_QTY = planQty;
                            defaultProcess.CMO_LOT = dt.Rows[i]["CMO_LOT"].ToString();
                            defaultProcess.CUNIT = dt.Rows[i]["CUNIT"].ToString();
                            defaultProcess.CPROMPT = dt.Rows[i]["CPROMPT"].ToString();
                            defaultProcess.CUSTOMER_CODE = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                            defaultProcess.BOARD_TYPE = dt.Rows[i]["BOARD_TYPE"].ToString();
                        }
                    }

                    // long templateId = Convert.ToInt64(listTemplate.Rows[j]["CTEMPLATE_ID"].ToString());
                    // string unit = listTemplate.Rows[j]["CUNIT"].ToString();//单位，默认PCS

                    long templateId = 0;
                  
                    MODEL_QTY qtyModel = new MODEL_QTY();
                    qtyModel.CPROCESS_ID = processId;
                    qtyModel.CTEMPLATE_ID = templateId;
                    var sumQty = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                    .Where(x => x.CSTATE == "A" && x.CSCAN_BARCODE == orderNo && x.CPROCESS_ID == processId && x.CIS_FINISH == "Y") //&& x.CTEMPLATE_ID == templateId
                    .Select(x => SqlFunc.AggregateSum(x.CWORK_NUMBER)).First();
                    if (sumQty > 0)
                    {
                        //获取已报工数量
                        qtyModel.CFINISH_QTY = sumQty;
                    }
                    if (!string.IsNullOrEmpty(unit) && unit.Trim() == "SET")
                    {
                        qtyModel.CPLAN_QTY = planQty / setPcsQty;
                    }
                    else
                    {
                        qtyModel.CPLAN_QTY = planQty;
                    }
                    listQty.Add(qtyModel);
                }
                rst.Datas = new { PROCESS = dt, TEMPLATE = listTemplate, QTY = listQty, DEFAULT_PROCESS = defaultProcess, IMAGES = listImg };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 通过工单获取数据
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="orderNo"></param>
        /// <param name="type">类型：1生产记录、2检验生产记录</param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetInfoByNoLNDT(string wcNo, string orderNo, int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var wcP = new SugarParameter("@wcNo", wcNo);
                var orderP = new SugarParameter("@orderNo", orderNo);
                var typeP = new SugarParameter("@type", type);
                var msg = new SugarParameter("@msg", null, true);//设置为output
                var dt = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_SCAN_MO", wcP, orderP, typeP, msg);
                if (!string.IsNullOrEmpty(msg.Value.ToString()))
                {
                    rst.Success = false;
                    rst.Content = msg.Value.ToString();
                    return rst;
                }
                if (dt == null || dt.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工单工艺流程和设备绑定的工序不匹配";
                    return rst;
                }
                long cwcId = Convert.ToInt64(dt.Rows[0]["CWC_ID"].ToString());

                //获取生产记录模板
                //var listTemplate = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b, c) => new object[]  {
                //JoinType.Inner, a.CTEMPLATE_ID==b.CID, JoinType.Left, a.CTEMPLATE_ID==c.CTEMPLATE_ID})
                //.Where((a, b, c) => a.CWC_ID == cwcId)
                //.OrderBy((a) => a.CWC_ID)
                //.Select((a, b, c) => new MODEL_TEMPLATE
                //{
                //    CTEMPLATE_ID = b.CID,
                //    CTEMPLATE_NAME = b.CTEMPLATE_NAME,
                //    CIS_FINISH = SqlFunc.IsNull(c.CIS_FIRST_COMMIT, "N"),
                //    CIS_AUTO_GET_NUMBER = SqlFunc.IsNull(c.CIS_AUTO_GET_NUMBER,"N"),
                //    CIS_LOCK_NUMBER= SqlFunc.IsNull(c.CIS_LOCK_NUMBER, "N"),
                //    CIS_CONTROL_NUMBER = SqlFunc.IsNull(c.CIS_CONTROL_NUMBER, "N")
                //}).ToList();                
                var wcIdP = new SugarParameter("@wcId", cwcId);
                var orderNoP = new SugarParameter("@orderNo", orderNo);
                var msgTemp = new SugarParameter("@msg", null, true);//设置为output
                var listTemplate = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SFC_WS_SCAN_MO_TEMPLATE", wcIdP, orderNoP, msgTemp);
                if (!string.IsNullOrEmpty(msgTemp.Value.ToString()))
                {
                    rst.Success = false;
                    rst.Content = msg.Value.ToString();
                    return rst;
                }
                if (listTemplate == null || listTemplate.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}还未绑定模板，请先绑定模板";
                    return rst;
                }
                for (int i = 0; i < listTemplate.Rows.Count; i++)
                {
                    long templateId = Convert.ToInt64(listTemplate.Rows[i]["CTEMPLATE_ID"].ToString());
                    if (listTemplate.Rows[i]["CIS_FINISH"].ToString() == "N")
                    {
                        //判断是否有开工记录
                        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                            JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                            .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "N" && a.CSCAN_BARCODE == orderNo && a.CWC_ID == cwcId && a.CTEMPLATE_ID == templateId).Any())
                        {
                            //存在开工记录
                            listTemplate.Rows[i]["CIS_FINISH"] = "Y";
                        }
                    }

                }
                string isFirstCommit = "N";//是否一次报工，默认为false
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                int seTimespan = 0;//开工完工最小时间间隔（min）
                int nextTemespan = 0;//相同lot卡下一次开工最小时间间隔（min）
                string iscontrolnumber = "N";
                string is_pm = "N";
                string is_ipqc_first = "N";

                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                   .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == Convert.ToInt64(listTemplate.Rows[0]["CTEMPLATE_ID"])).First();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                    seTimespan = modelConfig.CSE_TIMESPAN ?? 0;
                    nextTemespan = modelConfig.CNEXT_TIMESPAN ?? 0;
                    iscontrolnumber = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                    is_pm = modelConfig.CIS_PM ?? "N";
                    is_ipqc_first = modelConfig.CIS_IPQC_FIRST ?? "N";
                }

                //foreach (var item in listTemplate)
                //{
                //    var sumQty = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                //        .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == item.CTEMPLATE_ID && x.CSCAN_BARCODE == orderNo && x.CWC_ID == cwcId && x.CIS_FINISH == "Y")
                //        .Select(x => SqlFunc.AggregateSum(x.CWORK_NUMBER)).First();
                //    if (sumQty > 0)
                //    {
                //        //获取已报工数量
                //        item.CFINISH_QTY = sumQty;
                //    }
                //    if (item.CIS_FINISH == "N")
                //    {
                //        //判断是否有开工记录
                //        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                //        JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                //            .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "N" && a.CSCAN_BARCODE == orderNo && a.CWC_ID == cwcId && a.CTEMPLATE_ID == item.CTEMPLATE_ID).Any())
                //        {
                //            //存在开工记录
                //            item.CIS_FINISH = "Y";
                //        }
                //    }
                //}
                List<MODEL_QTY> listQty = new List<MODEL_QTY>();
                List<IMAGE_OBJECT> listImg = new List<IMAGE_OBJECT>();
                MODEL_PROCESS defaultProcess = new MODEL_PROCESS();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    long processId = Convert.ToInt64(dt.Rows[i]["CPROCESS_ID"].ToString());
                    long tempProcessId = Convert.ToInt64(dt.Rows[i]["CDEFAULT_PROCESS"].ToString());
                    string customerCode = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                    //string itemNo = dt.Rows[i]["CITEM_NO"].ToString();
                    long itemId = Convert.ToInt64(dt.Rows[i]["CITEM_ID"].ToString());
                    long parentWcId = 0;
                    if (long.TryParse(dt.Rows[i]["CPARENT_WC_ID"].ToString(), out var result))
                    {
                        parentWcId = result;
                    }
                    decimal planQty = Convert.ToDecimal(dt.Rows[i]["CPLAN_QTY"].ToString());
                    decimal setPcsQty = Convert.ToInt32(dt.Rows[i]["SETperPCS"].ToString());
                    //获取提示信息
                    TBL_SFC_WS_TIP tipModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(a => a.CCUSTOMER_NO == customerCode && a.CWC_ID == parentWcId).First();
                    if (tipModel == null)
                    {
                        tipModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP>().Where(a => a.CITEM_ID == itemId && a.CWC_ID == parentWcId).First();
                    }
                    if (tipModel != null)
                    {
                        if (!string.IsNullOrEmpty(tipModel.CTIP_CONTENT))
                        {
                            dt.Rows[i]["CPROMPT"] = tipModel.CTIP_CONTENT;
                        }
                        List<TBL_SFC_WS_TIP_IMAGE> imgList = DBProvider.MainDB.Queryable<TBL_SFC_WS_TIP_IMAGE>().Where(a => a.CWS_TIP_ID == tipModel.CID).ToList();
                        foreach (var item in imgList)
                        {
                            IMAGE_OBJECT img = new IMAGE_OBJECT();
                            img.CIMAGE_CONTENT = item.CIMAGE_CONTENT;
                            listImg.Add(img);
                        }
                    }
                    if (type == 2)
                    {
                        if (processId == tempProcessId && listTemplate.Rows.Count == 0)
                        {
                            string unit = listTemplate.Rows[0]["CUNIT"].ToString();//单位，默认PCS
                            defaultProcess.CPROCESS_ID = tempProcessId;
                            defaultProcess.CWC_ID = Convert.ToInt64(dt.Rows[i]["CWC_ID"].ToString());
                            defaultProcess.CPROCESS_NAME = dt.Rows[i]["CPROCESS_NAME"].ToString();
                            defaultProcess.CITEM_NO = dt.Rows[i]["CITEM_NO"].ToString();
                            if (!string.IsNullOrEmpty(unit) && unit.Trim() == "SET")
                            {
                                defaultProcess.CPLAN_QTY = planQty / setPcsQty;
                            }
                            else
                            {
                                defaultProcess.CPLAN_QTY = planQty;
                            }
                            defaultProcess.CMO_LOT = dt.Rows[i]["CMO_LOT"].ToString();
                            defaultProcess.CUNIT = dt.Rows[i]["CUNIT"].ToString();
                            defaultProcess.CPROMPT = dt.Rows[i]["CPROMPT"].ToString();
                            defaultProcess.CUSTOMER_CODE = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                        }
                    }
                    else
                    {
                        if (processId == tempProcessId)
                        {
                            defaultProcess.CPROCESS_ID = tempProcessId;
                            defaultProcess.CWC_ID = Convert.ToInt64(dt.Rows[i]["CWC_ID"].ToString());
                            defaultProcess.CPROCESS_NAME = dt.Rows[i]["CPROCESS_NAME"].ToString();
                            defaultProcess.CITEM_NO = dt.Rows[i]["CITEM_NO"].ToString();
                            defaultProcess.CPLAN_QTY = planQty;
                            defaultProcess.CMO_LOT = dt.Rows[i]["CMO_LOT"].ToString();
                            defaultProcess.CUNIT = dt.Rows[i]["CUNIT"].ToString();
                            defaultProcess.CPROMPT = dt.Rows[i]["CPROMPT"].ToString();
                            defaultProcess.CUSTOMER_CODE = dt.Rows[i]["CUSTOMER_CODE"].ToString();
                        }
                    }
                    for (int j = 0; j < listTemplate.Rows.Count; j++)
                    {
                        long templateId = Convert.ToInt64(listTemplate.Rows[j]["CTEMPLATE_ID"].ToString());
                        string unit = listTemplate.Rows[j]["CUNIT"].ToString();//单位，默认PCS
                        MODEL_QTY qtyModel = new MODEL_QTY();
                        qtyModel.CPROCESS_ID = processId;
                        qtyModel.CTEMPLATE_ID = templateId;

                        var sumQty = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                        .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == templateId && x.CSCAN_BARCODE == orderNo && x.CPROCESS_ID == processId)
                        .Select(x => SqlFunc.AggregateSum(x.CWORK_NUMBER)).First();
                        if (sumQty > 0)
                        {
                            //获取已报工数量
                            qtyModel.CFINISH_QTY = sumQty;
                        }
                        if (!string.IsNullOrEmpty(unit) && unit.Trim() == "SET")
                        {
                            qtyModel.CPLAN_QTY = planQty / setPcsQty;
                        }
                        else
                        {
                            qtyModel.CPLAN_QTY = planQty;
                        }
                        listQty.Add(qtyModel);
                    }
                }
                rst.Datas = new { PROCESS = dt, TEMPLATE = listTemplate, QTY = listQty, DEFAULT_PROCESS = defaultProcess, IMAGES = listImg };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据模板获取项目
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateItem(long templateId, string orderNo, string itemNo, string processId, int qty, string unit, string machineCode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == templateId).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"模板Id{templateId}不存在，请重新扫描设备";
                    return rst;
                }
                long id = Convert.ToInt64(processId);
                TBL_BD_PROCESS process = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == id).FirstAsync();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序Id{processId}不存在，请重新选择工序";
                    return rst;
                }
                TBL_BD_WC wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == machineCode).FirstAsync();
                if (wc == null)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{machineCode}不存在，请重新扫描";
                    return rst;
                }
                List<TBL_NP_TEMPLATE_ITEM> list = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                    JoinType.Left, a.CCHECK_CONTENT==b.CID })
                    .Where((a, b) => a.CTEMPLATE_ID == templateId)
                    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CREGEX_NAME = b.CREGEX_NAME
                    }).OrderBy(a => a.CSEQ).ToListAsync();
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板不存在项目，请重新升级模板";
                    return rst;
                }
                //是否有开工记录
                TBL_SFC_WS_LOG log = await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CIS_FINISH == "N" && x.CSCAN_BARCODE == orderNo && x.CWC_ID == wc.CID && x.CTEMPLATE_ID == templateId).FirstAsync();
                foreach (var item in list)
                {
                    bool isData = false;
                    if (log != null && log.CID != 0)
                    {
                        TBL_SFC_WS_LOG_ITEM logItem = await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == log.CID && x.CTEMPLATE_ITEM_CODE == item.CTEMPLATE_ITEM_CODE).FirstAsync();
                        if (logItem != null && !string.IsNullOrEmpty(logItem.CINPUT_VALUE))
                        {
                            isData = true;
                            item.CDEFAULT_VALUE = logItem.CINPUT_VALUE;
                        }
                    }
                    if (!isData)
                    {
                        if (item.CDEFAULT_VALUE_TYPE == 1)
                        {
                            //MI参数
                            string[] arr = item.CDEFAULT_VALUE.Split('$');
                            if (arr.Length > 1)
                            {
                                string sql = string.Format("select CPARAM_VALUE from VW_MI_PROCESS_GENERAL where CITEM_NO='{0}' and CPROCESS_NO='{1}'  and CPARAM_NO='{2}'",
                                    itemNo, process.CPROCESS_NO, arr[1].ToString().Trim());
                                DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    item.CDEFAULT_VALUE = dt.Rows[0][0].ToString();
                                    if (item.CSTANDARD_VALUE != null && item.CSTANDARD_VALUE.IndexOf('$') > -1)
                                    {
                                        item.CSTANDARD_VALUE = dt.Rows[0][0].ToString();
                                    }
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
                            if (arr.Length > 2)
                            {
                                var p1 = new SugarParameter("@processId", processId);
                                var p2 = new SugarParameter("@templateId", templateId);
                                var p3 = new SugarParameter("@orderNo", orderNo);
                                var p4 = new SugarParameter("@itemNo", itemNo);
                                var p5 = new SugarParameter("@qty", qty);
                                var p6 = new SugarParameter("@unit", unit);
                                var p7 = new SugarParameter("@machineCode", machineCode);
                                var p8 = new SugarParameter("@param", arr[2].ToString().Trim());
                                var prst = new SugarParameter("@result", "", true);
                                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GET_SFC_WS_VALUE", p1, p2, p3, p4, p5, p6, p7, p8, prst);
                                if (prst.Value != DBNull.Value)
                                {
                                    item.CDEFAULT_VALUE = prst.Value.ToString();
                                    if (item.CSTANDARD_VALUE != null && item.CSTANDARD_VALUE.IndexOf('$') > -1)
                                    {
                                        item.CSTANDARD_VALUE = prst.Value.ToString();
                                    }
                                }
                                else
                                {
                                    //rst.Success = false;
                                    //rst.Content = $"{item.CDEFAULT_VALUE}参数获取失败，请检查存储过程SP_GET_SFC_WS_VALUE";
                                    //return rst;
                                    item.CDEFAULT_VALUE = "";
                                }
                            }
                            else
                            {
                                rst.Success = false;
                                rst.Content = $"{item.CDEFAULT_VALUE}参数格式错误，正确格式:$SP_GET_SFC_WS_VALUE$参数名";
                                return rst;
                            }
                        }
                    }
                }
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 无工单生产记录获取项目
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetNoOrderTemplateItem(long templateId, string processId, string machineCode, string itemNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == templateId).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"模板Id{templateId}不存在，请重新扫描设备";
                    return rst;
                }
                long id = Convert.ToInt64(processId);
                TBL_BD_PROCESS process = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == id).FirstAsync();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序{processId}不存在，请重新选择工序";
                    return rst;
                }
                List<TBL_NP_TEMPLATE_ITEM> list = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                    JoinType.Left, a.CCHECK_CONTENT==b.CID })
                    .Where((a, b) => a.CTEMPLATE_ID == templateId)
                    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CREGEX_NAME = b.CREGEX_NAME
                    }).OrderBy(a => a.CSEQ).ToListAsync();
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板不存在项目，请重新升级模板";
                    return rst;
                }
                foreach (var item in list)
                {
                    if (item.CDEFAULT_VALUE_TYPE == 1)
                    {
                        //MI参数
                        string[] arr = item.CDEFAULT_VALUE.Split('$');
                        if (arr.Length > 1)
                        {
                            string sql = string.Format("select CPARAM_VALUE from VW_MI_PROCESS_GENERAL where CITEM_NO='{0}' and CPROCESS_NO='{1}'  and CPARAM_NO='{2}'",
                                itemNo, process.CPROCESS_NO, arr[1].ToString().Trim());
                            DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                item.CDEFAULT_VALUE = dt.Rows[0][0].ToString();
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
                        if (arr.Length > 2)
                        {
                            var p1 = new SugarParameter("@processId", processId);
                            var p2 = new SugarParameter("@templateId", templateId);
                            var p3 = new SugarParameter("@orderNo", "");
                            var p4 = new SugarParameter("@itemNo", itemNo);
                            var p5 = new SugarParameter("@qty", 0);
                            var p6 = new SugarParameter("@unit", "");
                            var p7 = new SugarParameter("@machineCode", machineCode);
                            var p8 = new SugarParameter("@param", arr[2].ToString().Trim());
                            var prst = new SugarParameter("@result", "", true);
                            var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GET_SFC_WS_VALUE", p1, p2, p3, p4, p5, p6, p7, p8, prst);
                            if (prst.Value != DBNull.Value)
                            {
                                item.CDEFAULT_VALUE = prst.Value.ToString();
                            }
                            else
                            {
                                item.CDEFAULT_VALUE = "";
                            }
                        }
                        else
                        {
                            rst.Success = false;
                            rst.Content = $"{item.CDEFAULT_VALUE}参数格式错误，正确格式:$SP_GET_SFC_WS_VALUE$参数名";
                            return rst;
                        }
                    }
                }
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 批量报工：通过工单获取数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDatasByOrderNo(string orderNo, long processId, long templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(orderNo))
                {
                    rst.Success = false;
                    rst.Content = "请先扫描工单";
                    return rst;
                }
                //获取工序
                TBL_BD_PROCESS process = await DBProvider.MainDB
                    .Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CID == processId)
                    .FirstAsync();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序Id{processId}在MES系统不存在";
                    return rst;
                }
                //获取模板配置
                string isFirstCommit = "Y";//是否一次报工，默认为false
                string isAutoGetQty = "N";
                string isLockNumber = "N";
                string isControlQty = "N";
                string unit = "PNL";//单位默认PNL
                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = await DBProvider.MainDB
                    .Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                    .Where(a => a.CSTATE == "A" && a.CTEMPLATE_ID == templateId)
                    .FirstAsync();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    isAutoGetQty = modelConfig.CIS_AUTO_GET_NUMBER ?? "N";
                    isLockNumber = modelConfig.CIS_LOCK_NUMBER ?? "N";
                    isControlQty = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                    if(!string.IsNullOrEmpty(modelConfig.CUNIT))
                    {
                        unit = modelConfig.CUNIT;
                    }
                }
                string[] arr = orderNo.Split(';');
                List<TBL_MO> list = new List<TBL_MO>();
                foreach (var item in arr)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        string lotNo = await GetReadLotNo(item.Trim());//工单转换存储过程
                        TBL_MO model = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == lotNo).FirstAsync();
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = $"工单{lotNo}在MES系统TBL_MO表不存在";
                            return rst;
                        }
                        TBL_BD_ITEM entity = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).FirstAsync();
                        if (entity == null)
                        {
                            rst.Success = false;
                            rst.Content = $"工单{lotNo}对应产品在MES系统TBL_MO表不存在";
                            return rst;
                        }
                        //根据华远的数据问题暂时注释掉，数据问题解决后要打开注释
                        //VW_WIP_Online wip = await DBProvider.MainDB.Queryable<VW_WIP_Online>().Where(a => a.FlowCardNo == model.CMO_LOT && a.ProcessID == process.CPROCESS_NO).FirstAsync();
                        //if (wip == null)
                        //{
                        //    wip = await DBProvider.MainDB.Queryable<VW_WIP_Online>().Where(a => a.FlowCardNo == model.CMO_LOT).FirstAsync();
                        //}
                        //if (wip == null)
                        //{
                        //    rst.Success = false;
                        //    rst.Content = $"流程卡{model.CMO_LOT}在VW_WIP_Online不存在";
                        //    return rst;
                        //}
                        //骏亚电子需注释此部分代码
                        //VW_PRODUCT_LAYOUT product = await DBProvider.MainDB.Queryable<VW_PRODUCT_LAYOUT>().Where(a => a.ProductID == wip.ProductID && a.LayoutFor == wip.LayoutFor).FirstAsync();
                        //if (product == null)
                        //{
                        //    rst.Success = false;
                        //    rst.Content = $"产品{wip.ProductID}在VW_PRODUCT_LAYOUT不存在";
                        //    return rst;
                        //}
                        //if (wip.Unit == "U")
                        //{
                        //    model.CUNIT = "SET";
                        //    model.CPLAN_QTY = wip.Wip / product.SETperPCS;
                        //}
                        //else
                        //{
                        //    model.CUNIT = "PNL";
                        //    model.CPLAN_QTY = wip.Wip;
                        //}

                        //根据华远的数据问题暂时注释掉，数据问题解决后要打开注释
                        model.CUNIT = unit;
                        if (model.CUNIT.Trim().ToUpper() == "PCS")
                        {
                            //将PNL数量转化为PCS数量
                            model.CPLAN_QTY = Math.Ceiling(Convert.ToDecimal(model.CPLAN_QTY / entity.CLOT_QTY));
                        }
                        model.CITEM_NO = entity.CITEM_NO;
                        model.CPROCESS_ID = processId;
                        model.CTEMPLATE_ID = templateId;
                        model.CIS_AUTO_GET_NUMBER = isAutoGetQty;
                        model.CIS_LOCK_NUMBER = isLockNumber;
                        model.CIS_CONTROL_NUMBER = isControlQty;
                        model.CUST_CODE = entity.CUSTOMER_CODE;
                        if (isFirstCommit == "Y")//一次报工
                        {
                            model.CIS_FINISH = "完工";
                        }
                        else
                        {
                            //是否有开工记录
                            if (await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(a => a.CIS_FINISH == "N" && a.CSCAN_BARCODE == lotNo
                            && a.CPROCESS_ID == processId && a.CTEMPLATE_ID == templateId).AnyAsync())
                            {
                                model.CIS_FINISH = "完工";
                            }
                            else
                            {
                                model.CIS_FINISH = "开工";
                            }
                        }

						// && a.CTEMPLATE_ID == templateId
						var modelQty = await DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
                            .Where(a => a.CIS_FINISH == "Y"  && a.CSCAN_BARCODE == lotNo && a.CPROCESS_ID == processId)
                            .Select(a => new { SUMQTY = SqlFunc.AggregateSum(a.CWORK_NUMBER) }).FirstAsync();
                        if (modelQty != null)
                        {
                            model.CFINISH_QTY = Convert.ToDecimal(modelQty.SUMQTY);//已报工数量
                        }
                        else
                        {
                            model.CFINISH_QTY = 0;
                        }
                        list.Add(model);
                    }
                }
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 选择设备弹窗
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetQmMachineList(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                   .Where((a, b) => b.CDIC_CODE == "EQUIPMENT" && (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "") + SqlFunc.IsNull(a.CWC_DESC, "")).Contains(condition))
                   .OrderBy((a, b) => a.CWC_NO)
                   .Select((a, b) => new
                   {
                       CWC_ID = a.CID,
                       CWC_NO = a.CWC_NO,
                       CWC_NAME = a.CWC_NAME,
                       CPARENT_WC_ID = a.CPARENT_WC_ID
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
        /// 生产记录顺序验证
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> CheckInfo(long templateId, string orderNo, string itemNo, string processId, string machineCode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@processId", processId);
                var p2 = new SugarParameter("@templateId", templateId);
                var p3 = new SugarParameter("@orderNo", orderNo);
                var p4 = new SugarParameter("@itemNo", itemNo);
                var p5 = new SugarParameter("@machineCode", machineCode);
                var prst = new SugarParameter("@result", "", true);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_WS_CHECK", p1, p2, p3, p4, p5, prst);
                if (prst.Value != DBNull.Value)
                {
                    rst.Success = false;
                    rst.Content = prst.Value.ToString();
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
        /// 导入模板关联信息
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> ImportWsTemplate(List<TBL_SFC_WS_TEMPLATE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有任何数据，新增数据失败！";
                    return rst;
                }
                List<TBL_SFC_WS_TEMPLATE_LINK> datass = new List<TBL_SFC_WS_TEMPLATE_LINK>();
                foreach (var item in list)
                {
                    TBL_NP_TEMPLATE model = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                        .Where(x => x.CTEMPLATE_TYPE_ID == 1 && x.CTEMPLATE_CODE == item.CTEMPLATE_CODE).FirstAsync();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = $"模板编码{item.CTEMPLATE_CODE}不存在!";
                        return rst;
                    }
                    TBL_BD_WC modelwc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == item.CWC_NO).FirstAsync();
                    if (modelwc == null)
                    {
                        rst.Success = false;
                        rst.Content = $"工作中心编码{item.CWC_NO}不存在!";
                        return rst;
                    }

                    TBL_NP_TEMPLATE m = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                       .Where(x => x.CTEMPLATE_TYPE_ID == 1 && x.CTEMPLATE_CODE == item.CTEMPLATE_CODE).First();
                    TBL_BD_WC C = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == item.CWC_NO).First();
                    if (!DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK>().Where(x => x.CTEMPLATE_ID == m.CID && x.CWC_ID == C.CID).Any())
                    {
                        TBL_SFC_WS_TEMPLATE_LINK modelA = new TBL_SFC_WS_TEMPLATE_LINK();
                        modelA.CTEMPLATE_ID = item.CTEMPLATE_ID;
                        modelA.CWC_ID = item.CWC_ID;
                        datass.Add(modelA);
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = $"工作中心编码{item.CWC_NO}重复!";
                        return rst;
                    }

                    item.CTEMPLATE_ID = model.CID;
                    item.CWC_ID = modelwc.CID;
                    item.CUSER_CREATED = CurrentUserName;
                    item.CUSER_MODIFIED = CurrentUserName;
                }

                var result = await DBProvider.MainDB.Insertable<TBL_SFC_WS_TEMPLATE_LINK>(list).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = "导入成功！";
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 无工单通过设备编码获取工序和模板
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetNoOrderTemplateByWc(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_WC model = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == wcNo).FirstAsync();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}不存在，请重新扫描";
                    return rst;
                }
                List<TBL_NP_TEMPLATE> listTemplate = await DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b, c) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID, JoinType.Inner, b.CID==c.CTEMPLATE_ID})
                    .Where((a, b, c) => c.CIS_NO_ORDER == "Y" && a.CWC_ID == model.CID)
                    .Select((a, b,c) => new TBL_NP_TEMPLATE
                    {
                        CID = b.CID,
                        CTEMPLATE_NAME = b.CTEMPLATE_NAME,
                        CIS_PM=c.CIS_PM
                    }).ToListAsync();
                if (listTemplate == null || listTemplate.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}还未绑定模板或者未配置无工单报工!";
                    return rst;
                }
                List<TBL_BD_PROCESS> listProcess = await DBProvider.MainDB.Queryable<TBL_BD_WC_PROCESS_LINK, TBL_BD_PROCESS>((a, b) => new object[] {
                JoinType.Inner, a.CPROCESS_ID==b.CID})
                    .Where((a, b) => a.CWC_ID == model.CID)
                    .Select((a, b) => new TBL_BD_PROCESS
                    {
                        CID = b.CID,
                        CPROCESS_NAME = b.CPROCESS_NAME
                    }).ToListAsync();
                if (listProcess == null || listProcess.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "设备编码还未绑定工序，请先绑定工序";
                    return rst;
                }

                if (listTemplate[0].CIS_PM == "Y")
                {
                    var wcP = new SugarParameter("@wcNo", wcNo);
                    var msg = new SugarParameter("@msg", null, true);//设置为output
                    var dt = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_WS_PM_CONTROL", wcP, msg);
                    if (!string.IsNullOrEmpty(msg.Value.ToString()))
                    {
                        rst.Success = false;
                        rst.Content = msg.Value.ToString();
                        return rst;
                    }
                }
                model.CTEMPLATE_LIST = listTemplate;
                model.CPROCESS_LIST = listProcess;
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 检验生产记录：通过设备获取工序对应的工单
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMoByWcQm(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "设备编码不能为空，请先扫描设备编码";
                    return rst;
                }
                //获取工序
                List<TBL_BD_PROCESS> list = await DBProvider.MainDB.Queryable<TBL_BD_WC_PROCESS_LINK, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c) => new object[]  {
                JoinType.Inner, a.CPROCESS_ID==b.CID, JoinType.Inner, a.CWC_ID==c.CID})
                    .Where((a, b, c) => c.CWC_NO == wcNo)
                    .Select((a, b, c) => new TBL_BD_PROCESS
                    {
                        CPROCESS_NO = b.CPROCESS_NO
                    })
                    .ToListAsync();
                List<string> arr = new List<string>();
                foreach (var item in list)
                {
                    arr.Add(item.CPROCESS_NO);
                }
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{wcNo}还未绑定工序，请先绑定工序";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MO, VW_WIP_Online_Current>((a, b) => new object[]  {
                JoinType.Inner, a.CMO_LOT==b.FlowCardNo})
                    .WhereIF(arr.Count > 0, (a, b) => arr.Contains(b.ProcessID))
                .Where((a, b) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(b.ProductID, "")).Contains(condition))
                .OrderBy(a => a.CORDER_NO)//升序
                .Select((a, b) => new
                {
                    a.CID,
                    CMO_LOT = a.CORDER_NO,
                    CLOT = a.CMO_LOT,
                    CITEM_NO = b.ProductID,
                    a.CPLAN_QTY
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
        /// 检验生产记录：获取所有在制工单
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetAllWorkMoQm(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "设备编码不能为空，请先扫描设备编码";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MO, VW_WIP_Online_Current>((a, b) => new object[]  {
                JoinType.Inner, a.CMO_LOT==b.FlowCardNo}).With(SqlWith.NoLock)
                .Where((a, b) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(b.ProductID, "")).Contains(condition))
                .OrderBy(a => a.CORDER_NO)//升序
                .Select((a, b) => new
                {
                    a.CID,
                    CMO_LOT = a.CORDER_NO,
                    CLOT = a.CMO_LOT,
                    CITEM_NO = b.ProductID,
                    a.CPLAN_QTY
                }).Take(100).ToListAsync();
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
        /// 获取真实lot卡号
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> GetReadLotNo(string lotNo)
        {
            try
            {
                var LotNo = new SugarParameter("@LotNo", lotNo);
                var RealLotNo = new SugarParameter("@RealLotNo", null, true);//设置为output
                var rstdata = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync($"SP_SFC_GET_REAL_LOT", LotNo, RealLotNo);
                return RealLotNo.Value.ToString();
            }
            catch (Exception ex)
            {
                return lotNo;
            }
        }

        /// <summary>
        /// PC端：生产记录录入，获取工单信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetOrderData(string orderNo, long processId, long templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(orderNo))
                {
                    rst.Success = false;
                    rst.Content = "请先扫描工单";
                    return rst;
                }
                string[] arr = orderNo.Split(';');
                List<TBL_MO> list = new List<TBL_MO>();
                foreach (var item in arr)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        var p1 = new SugarParameter("@orderNo", item);
                        var p2 = new SugarParameter("@processId", processId);
                        var p3 = new SugarParameter("@templateId", templateId);
                        var pMsg = new SugarParameter("@msg", null, true);//设置为output
                        var rstdata = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync($"SP_SFC_WS_ORDER_DATA", p1, p2, p3, pMsg);
                        if (pMsg.Value != DBNull.Value)
                        {
                            rst.Success = false;
                            rst.Content = pMsg.Value.ToString();
                            return rst;
                        }
                        TBL_MO mo = new TBL_MO();
                        mo.CID = Convert.ToInt64(rstdata.Rows[0]["CID"]);
                        mo.CFINISH_QTY = Convert.ToDecimal(rstdata.Rows[0]["CFINISH_QTY"]);
                        mo.CPLAN_QTY = Convert.ToDecimal(rstdata.Rows[0]["CPLAN_QTY"].ToString());
                        mo.CIS_AUTO_GET_NUMBER = rstdata.Rows[0]["CIS_AUTO_GET_NUMBER"].ToString();
                        mo.CIS_CONTROL_NUMBER = rstdata.Rows[0]["CIS_CONTROL_NUMBER"].ToString();
                        mo.CIS_FINISH = rstdata.Rows[0]["CIS_FINISH"].ToString();
                        mo.CIS_LOCK_NUMBER = rstdata.Rows[0]["CIS_LOCK_NUMBER"].ToString();
                        mo.CITEM_ID = Convert.ToInt64(rstdata.Rows[0]["CITEM_ID"]);
                        mo.CITEM_NO = rstdata.Rows[0]["CITEM_NO"].ToString();
                        mo.CMO_LOT = rstdata.Rows[0]["CMO_LOT"].ToString();
                        mo.CORDER_NO = rstdata.Rows[0]["CORDER_NO"].ToString();
                        mo.CTEMPLATE_ID = Convert.ToInt64(rstdata.Rows[0]["CTEMPLATE_ID"]);
                        mo.CPROCESS_ID = Convert.ToInt64(rstdata.Rows[0]["CPROCESS_ID"]);
                        mo.CUNIT = rstdata.Rows[0]["CUNIT"].ToString();
                        mo.CUST_CODE = rstdata.Rows[0]["CUST_CODE"].ToString();
                        list.Add(mo);
                    }
                }
                rst.Datas = list;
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
