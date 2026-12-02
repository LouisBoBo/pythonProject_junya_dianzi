using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.SFC.WS.Tools;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Nest;
using NetTaste;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using System.Data;
using System.Net;
using System.Text;

namespace CI.Server.Plugins.SFC.WS
{
    public class ProductionCount
    {
        /// <summary>
        /// 验证过数条件
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string CheckCount(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";
            // 工艺流程顺序验证
            rst = RouteOrderCheck(model, DB);
            if (rst != "")
            {
                return rst;
            }
            // 生产记录验证
            rst = SfcWsCheck(model, DB);
            if (rst != "")
            {
                return rst;
            }
            List<TBL_SFC_COUNT_CONTROL> list = DB.Queryable<TBL_SFC_COUNT_CONTROL>().Where(a => a.CPROCESS_ID == model.CPROCESS_ID)
                .OrderBy(a => a.CSEQ).ToList();
            foreach (var item in list)
            {
                if (item.CASSEMBLY_ID == 1001)
                {
                    //工单先后顺序验证
                    rst = OrderOrderCheck(model, DB);
                    if (rst != "")
                    {
                        return rst;
                    }
                }
                if (item.CASSEMBLY_ID == 1002)
                {
                    //周期验证
                    rst = CycleCheck(model, DB);
                    if (rst != "")
                    {
                        return rst;
                    }
                }
                if (item.CASSEMBLY_ID == 1003)
                {
                    //预报废验证
                    rst = ScrapCheck(model, DB);
                    if (rst != "")
                    {
                        return rst;
                    }
                }
                if (item.CASSEMBLY_ID == 1004)
                {
                    //IPQC首件验证
                    rst = IpqcFirstCheck(model, DB);
                    if (rst != "")
                    {
                        return rst;
                    }
                }
            }
            return rst;
        }
        /// <summary>
        /// 工艺流程顺序验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string RouteOrderCheck(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";
            TBL_SFC_WIP sfcWip = DB.Queryable<TBL_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Left, a.CNEXT_PROCESS_ID == b.CID })
                .Where((a, b) => b.CIS_COUNT == "Y" && a.CSCAN_BARCODE == model.CSCAN_BARCODE)
                .Select((a, b) => new TBL_SFC_WIP
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CNEXT_PROCESS_NAME = b.CPROCESS_NAME
                }).First();
            if (model.CIS_FINISH == "Y")//转出
            {
                //验证工序和工单的流程是否匹配
                VW_MO_ROUTE route = DB.Queryable<VW_MO_ROUTE>().Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CPROCESS_NO == model.CPROCESS_NO).First();
                if (route == null)
                {
                    rst = "工单不在此工艺，请核实";
                    return rst;
                }
                //if (sfcWip != null)
                //{
                //    TBL_SFC_WIP modelWip = DB.Queryable<TBL_SFC_WIP>().With(SqlWith.NoLock).Where(a => a.CSCAN_BARCODE == model.CSCAN_BARCODE && a.CPROCESS_ID == model.CPROCESS_ID).First();
                //    if (modelWip == null)
                //    {
                //        rst = $"[{model.CPROCESS_NAME}]MES还未接收，不能转出";
                //        return rst;
                //    }
                //    if (modelWip.CIS_COMPLETED == "Y")
                //    {
                //        rst = $"[{model.CPROCESS_NAME}]MES已经转出，不能重复转出";
                //        return rst;
                //    }
                //}
                if (!DB.Queryable<VW_SFC_WIP>().Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CPROCESS_NO == model.CPROCESS_NO && a.CWIP_PNL > 0).Any())
                {
                    rst = $"[{model.CPROCESS_NAME}]工艺ERP还未接收，不能转出";
                    return rst;
                }
            }
            else if (model.CIS_FINISH == "N")//接收
            {
                //if (sfcWip != null && sfcWip.CNEXT_PROCESS_ID != model.CPROCESS_ID)
                //{
                //    rst = $"MES系统此工单下一工艺[{sfcWip.CNEXT_PROCESS_NAME}]";
                //    return rst;
                //}
                VW_SFC_WIP wip = DB.Queryable<VW_SFC_WIP>().With(SqlWith.NoLock).Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CWIP_PNL > 0).First();
                if (wip == null)
                {
                    rst = $"[{model.CSCAN_BARCODE}]工单在VW_SFC_WIP不存在";
                    return rst;
                }
                //验证工序和工单的流程是否匹配
                VW_MO_ROUTE route = DB.Queryable<VW_MO_ROUTE>().With(SqlWith.NoLock).Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CPROCESS_NO == wip.CPROCESS_NO).First();
                if (route == null)
                {
                    rst = $"工单不在此工艺，请核实：[{model.CSCAN_BARCODE}]";
                    return rst;
                }
                //VW_MO_ROUTE routeNext = DB.Queryable<VW_MO_ROUTE>().With(SqlWith.NoLock).Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CSEQ > route.CSEQ).OrderBy(a => a.CSEQ).First();
                //if (routeNext != null && routeNext.CPROCESS_NO != model.CPROCESS_NO)
                //{
                //    rst = $"ERP系统此工单下一工艺[{routeNext.CPROCESS_NAME}]";
                //    return rst;
                //}
            }
            return rst;
        }
        /// <summary>
        /// 工单先后顺序验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string OrderOrderCheck(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            //同一个制造单下面的工单，必须按照ERP工单ID顺序过站
            string rst = "";
            int moId = 0;//制造单ID
            int processSeq = 0;//当前工艺节点
            int erpOrderId = 0;//ERP工单ID
            VW_SFC_WIP wip = DB.Queryable<VW_SFC_WIP>().With(SqlWith.NoLock).Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CWIP_PNL > 0).First();
            if (wip == null)
            {
                rst = $"[{model.CSCAN_BARCODE}]工单在VW_SFC_WIP不存在";
                return rst;
            }
            moId = wip.CMO_ID;
            erpOrderId = wip.CERP_ORDER_ID;
            VW_MO_ROUTE route = DB.Queryable<VW_MO_ROUTE>().With(SqlWith.NoLock).Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CPROCESS_NO == wip.CPROCESS_NO).First();
            if (route == null)
            {
                rst = $"工单不在此工艺，请核实：[{model.CSCAN_BARCODE}]";
                return rst;
            }
            processSeq = route.CSEQ;
            VW_SFC_WIP preWip = DB.Queryable<VW_SFC_WIP>().With(SqlWith.NoLock).Where(a => a.CMO_ID == moId && a.CERP_ORDER_ID < erpOrderId && a.CROUTE_SEQ <= processSeq && a.CWIP_PNL > 0).First();
            if (preWip != null)
            {
                rst = $"必须按工单顺序过数，请先过[{preWip.CORDER_NO}]";
                return rst;
            }
            return rst;
        }
        /// <summary>
        /// 周期验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string CycleCheck(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";
            VW_ERP_MO_DATE_CODE moDateCode = DB.Queryable<VW_ERP_MO_DATE_CODE>().With(SqlWith.NoLock)
                .Where(a => a.CORDER_NO == model.CSCAN_BARCODE).First();
            if (moDateCode != null && moDateCode.CDATE_CODE.Trim() == "")
            {
                rst = $"工单{model.CSCAN_BARCODE}过数前必须维护周期，请先维护周期";
                return rst;
            }
            return rst;
        }
        /// <summary>
        /// 预报废验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string ScrapCheck(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";

            return rst;
        }
        /// <summary>
        /// IPQC首件
        /// </summary>
        /// <param name="model"></param>
        /// <param name="DB"></param>
        /// <returns></returns>
        public string IpqcFirstCheck(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";
            int hour = DateTime.Now.Hour;
            DateTime dtS = DateTime.Now;//开始时间
            DateTime dtE = DateTime.Now;//结束时间
            DateTime date = DateTime.Now; // 获取当前日期
            if (hour > 7 && hour < 20)
            {
                //白班
                dtS = new DateTime(date.Year, date.Month, date.Day, 8, 0, 0);
            }
            else if (hour > 19 && hour < 24)
            {
                //晚班
                dtS = new DateTime(date.Year, date.Month, date.Day, 20, 0, 0);
            }
            else
            {
                //晚班
                date = date.AddDays(-1);
                dtS = new DateTime(date.Year, date.Month, date.Day, 20, 0, 0);
            }
            if (!DB.Queryable<TBL_QM_INSPECT_RECORD>().With(SqlWith.NoLock)
                .Where(a => a.CSTATE == "A" && a.CPROCESS_ID == model.CPROCESS_ID && a.CINSPECT_TYPE == 1 && a.CITEM_ID == model.CITEM_ID
                && a.CINSPECT_TIME >= dtS && a.CINSPECT_TIME <= dtE).Any())
            {
                rst = "过数失败：请先做IPQC首件";
                return rst;
            }
            return rst;
        }
        /// <summary>
        /// 生产记录验证
        /// </summary>
        /// <param name="model"></param>
        /// <param name="DB"></param>
        /// <returns></returns>
        public string SfcWsCheck(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";
            List<TBL_SFC_WS_COUNT_CHECK> list = DB.Queryable<TBL_SFC_WS_COUNT_CHECK>().With(SqlWith.NoLock).Where(a => a.CPROCESS_ID == model.CPROCESS_ID).OrderBy(a => a.CSEQ, OrderByType.Desc).ToList();
            if (list != null && list.Count > 0)
            {
                int? maxSeq = list[0].CSEQ;
                for (int i = 1; i <= maxSeq; i++)
                {
                    if (!DB.Queryable<TBL_SFC_WS_LOG, TBL_SFC_WS_COUNT_CHECK>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CTEMPLATE_ID }).With(SqlWith.NoLock)
                        .Where((a, b) => a.CSCAN_BARCODE == model.CSCAN_BARCODE && b.CSEQ == i).Any())
                    {
                        var tempName = DB.Queryable<TBL_SFC_WS_COUNT_CHECK, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID }).With(SqlWith.NoLock)
                            .Select((a, b) => new { b.CTEMPLATE_NAME }).First();
                        rst = $"过数失败：请先做生产记录：{tempName.CTEMPLATE_NAME}";
                    }
                    return rst;
                }
            }
            return rst;
        }
        /// <summary>
        /// 保存MES过数记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string SaveMes(TBL_SFC_WS_LOG model, SqlSugarClient DB)
        {
            string rst = "";
            DateTime dtNow = DateTime.Now;
            //验证工序和工单的流程是否匹配
            VW_MO_ROUTE route = DB.Queryable<VW_MO_ROUTE>().With(SqlWith.NoLock).Where(a => a.CORDER_NO == model.CSCAN_BARCODE && a.CPROCESS_NO == model.CPROCESS_NO).First();
            if (route == null)
            {
                rst = "过数失败：工单不在此工艺，请核实";
                return rst;
            }
            TBL_SFC_WIP sfcWip = DB.Queryable<TBL_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Left, a.CNEXT_PROCESS_ID == b.CID })
                .With(SqlWith.NoLock)
                .Where((a, b) => b.CIS_COUNT == "Y" && a.CSCAN_BARCODE == model.CSCAN_BARCODE)
                .Select((a, b) => new TBL_SFC_WIP
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CNEXT_PROCESS_NAME = b.CPROCESS_NAME
                }).First();
            long? nextProcessId = null;//下一个工序ID
            string nextProcessName = null;//下一个工序名称
            var nextProcess = DB.Queryable<VW_MO_ROUTE, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Inner, a.CPROCESS_NO == b.CPROCESS_NO })
                .With(SqlWith.NoLock)
                .Where((a, b) => b.CIS_COUNT == "Y" && a.CORDER_NO == model.CSCAN_BARCODE && a.CSEQ > route.CSEQ)
                .OrderBy((a, b) => a.CSEQ)
                .Select((a, b) => new { a.CSEQ, CNEXT_PROCESS_ID = b.CID, b.CPROCESS_NAME }).First();
            if (nextProcess != null)
            {
                nextProcessId = nextProcess.CNEXT_PROCESS_ID;//下一个工序ID
                nextProcessName = nextProcess.CPROCESS_NAME;//下一个工序名称
            }
            #region 第一次扫描此工单
            if (sfcWip == null)
            {
                //第一次扫描此工单：插入TBL_SFC_WIP、插入TBL_SFC_WIP_LOG
                TBL_SFC_WIP wip = new TBL_SFC_WIP();
                wip.CWIP_NO = model.CSCAN_BARCODE;
                wip.CSCAN_BARCODE = model.CSCAN_BARCODE;
                wip.CSTATUS = 3;//生产中
                wip.CORDER_ID = model.CORDER_ID;
                wip.CITEM_ID = model.CITEM_ID;
                wip.CPROCESS_SEQ = route.CSEQ;
                wip.CPROCESS_ID = model.CPROCESS_ID;
                wip.CNEXT_PROCESS_ID = nextProcessId;
                wip.CQTY = model.CWIP_PNL;
                wip.CSPARE_QTY = model.CWIP_PNL;
                wip.CPCS_QTY = model.CWIP_PCS;
                if (nextProcessId == null)
                {
                    wip.CIS_COMPLETED = "Y";//没有下一个工序则完工
                }
                else
                {
                    wip.CIS_COMPLETED = "N";
                }
                TBL_SFC_WIP_LOG log = new TBL_SFC_WIP_LOG();
                log.CWIP_ID = wip.CID;
                log.CWIP_NO = model.CSCAN_BARCODE;
                log.CSCAN_BARCODE = model.CSCAN_BARCODE;
                log.CORDER_ID = model.CORDER_ID;
                log.CITEM_ID = model.CITEM_ID;
                log.CITEM_NO = model.CITEM_NO;
                log.CITEM_NAME = model.CITEM_NAME;
                log.CITEM_SPEC = model.CITEM_SPEC;
                log.CPROCESS_SEQ = route.CSEQ;
                log.CPROCESS_ID = model.CPROCESS_ID;
                log.CNEXT_PROCESS_ID = nextProcessId;
                log.CQTY = model.CWIP_PNL;
                log.CSPARE_QTY = model.CWIP_PNL;
                log.CPCS_QTY = model.CWIP_PCS;
                log.CSCAN_DATE = dtNow;
                if (model.CIS_FINISH == "Y")
                {
                    log.CIS_COMPLETED = "Y";//完工：转出
                    wip.CEND_TIME = dtNow;
                    log.CDATETIME_END = dtNow;
                    log.CUSER_END = model.CUSER_CREATED;
                }
                else
                {
                    log.CIS_COMPLETED = "N";//接收
                    wip.CSTART_TIME = dtNow;
                    log.CDATETIME_START = dtNow;
                    log.CUSER_START = model.CUSER_CREATED;
                }
                DB.Insertable<TBL_SFC_WIP>(wip).ExecuteCommand();
                DB.Insertable<TBL_SFC_WIP_LOG>(log).ExecuteCommand();
            }
            #endregion
            else
            {
                if (model.CIS_FINISH == "Y")//是否完工
                {
                    //完工=转出：更新TBL_SFC_WIP、更新TBL_SFC_WIP_LOG
                    //TBL_SFC_WIP modelWip = DB.Queryable<TBL_SFC_WIP>().With(SqlWith.NoLock).Where(a => a.CSCAN_BARCODE == model.CSCAN_BARCODE && a.CPROCESS_ID == model.CPROCESS_ID).First();
                    //if (modelWip == null)
                    //{
                    //    rst = "过数失败：此工艺还未接收，不能转出";
                    //    return rst;
                    //}
                    sfcWip.CDATETIME_MODIFIED = dtNow;
                    sfcWip.CUSER_MODIFIED= model.CUSER_CREATED;
                    sfcWip.CQTY = model.CWIP_PNL;
                    sfcWip.CSPARE_QTY = model.CWIP_PNL;
                    sfcWip.CPCS_QTY = model.CWIP_PCS;
                    sfcWip.CEND_TIME = dtNow;
                    sfcWip.CPROCESS_ID = model.CPROCESS_ID;
                    DB.Updateable<TBL_SFC_WIP>(sfcWip).ExecuteCommand();
                    TBL_SFC_WIP_LOG modelLog = DB.Queryable<TBL_SFC_WIP_LOG>().With(SqlWith.NoLock).Where(a => a.CSCAN_BARCODE == model.CSCAN_BARCODE && a.CPROCESS_ID == model.CPROCESS_ID && SqlFunc.IsNull(a.CIS_COMPLETED, "N") == "N").First();
                    if (modelLog != null)
                    {
                        modelLog.CDATETIME_MODIFIED = dtNow;
                        modelLog.CUSER_MODIFIED = model.CUSER_CREATED;
                        modelLog.CQTY = model.CWIP_PNL;
                        modelLog.CSPARE_QTY = model.CWIP_PNL;
                        modelLog.CPCS_QTY = model.CWIP_PCS;
                        modelLog.CDATETIME_END = dtNow;
                        modelLog.CUSER_END = model.CUSER_CREATED;
                        modelLog.CIS_COMPLETED = "Y";//完成
                        DB.Updateable<TBL_SFC_WIP_LOG>(modelLog).ExecuteCommand();
                    }
                }
                else
                {
                    //接收：更新TBL_SFC_WIP、插入TBL_SFC_WIP_LOG
                    //if (sfcWip.CNEXT_PROCESS_ID != model.CPROCESS_ID)
                    //{
                    //    rst = $"过数失败：流程卡下一工艺[{sfcWip.CNEXT_PROCESS_NAME}]";
                    //    return rst;
                    //}
                    sfcWip.CDATETIME_MODIFIED = dtNow;
                    sfcWip.CUSER_MODIFIED = model.CUSER_CREATED;
                    sfcWip.CPRE_PROCESS_ID = sfcWip.CPROCESS_ID;
                    sfcWip.CPRE_PROCESS_SEQ = sfcWip.CPROCESS_SEQ;
                    sfcWip.CPROCESS_ID = model.CPROCESS_ID;
                    sfcWip.CPROCESS_SEQ = route.CSEQ;
                    sfcWip.CNEXT_PROCESS_ID = nextProcessId;
                    sfcWip.CQTY = model.CWIP_PNL;
                    sfcWip.CSPARE_QTY = model.CWIP_PNL;
                    sfcWip.CPCS_QTY = model.CWIP_PCS;
                    sfcWip.CSTART_TIME = dtNow;
                    sfcWip.CEND_TIME = null;
                    sfcWip.CIS_COMPLETED = "N";
                    DB.Updateable<TBL_SFC_WIP>(sfcWip).ExecuteCommand();
                    TBL_SFC_WIP_LOG preLog = DB.Queryable<TBL_SFC_WIP_LOG>().With(SqlWith.NoLock).Where(a => a.CSCAN_BARCODE == model.CSCAN_BARCODE).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc).First();
                    TBL_SFC_WIP_LOG log = new TBL_SFC_WIP_LOG();
                    log.CDATETIME_CREATED = dtNow;
                    log.CUSER_CREATED = model.CUSER_CREATED;
                    log.CWIP_ID = sfcWip.CID;
                    log.CWIP_NO = model.CSCAN_BARCODE;
                    log.CSCAN_BARCODE = model.CSCAN_BARCODE;
                    log.CORDER_ID = model.CORDER_ID;
                    log.CITEM_ID = model.CITEM_ID;
                    log.CITEM_NO = model.CITEM_NO;
                    log.CITEM_NAME = model.CITEM_NAME;
                    log.CITEM_SPEC = model.CITEM_SPEC;
                    log.CPRE_SCAN_DATETIME = preLog.CDATETIME_CREATED;
                    log.CPRE_PROCESS_ID = preLog.CPRE_PROCESS_ID;
                    log.CPRE_PROCESS_SEQ = preLog.CPRE_PROCESS_SEQ;
                    log.CPROCESS_SEQ = route.CSEQ;
                    log.CPROCESS_ID = model.CPROCESS_ID;
                    log.CNEXT_PROCESS_ID = nextProcessId;
                    log.CDATETIME_START = dtNow;
                    log.CUSER_START = model.CUSER_CREATED;
                    log.CQTY = model.CWIP_PNL;
                    log.CSPARE_QTY = model.CWIP_PNL;
                    log.CPCS_QTY = model.CWIP_PCS;
                    log.CSCAN_DATE = dtNow;
                    log.CIS_COMPLETED = "N";
                    DB.Insertable<TBL_SFC_WIP_LOG>(log).ExecuteCommand();
                }
            }
            return rst;
        }
        /// <summary>
        /// ERP过数接口
        /// </summary>
        /// <param name="model"></param>
        /// <param name="woId"></param>
        /// <param name="routeId"></param>
        /// <param name="moId"></param>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public string SaveErp(TBL_SFC_WS_LOG model, int woId, int routeId, int moId, string parentId)
        {
            string rst = "";
            string getUrl = "";
            if (model.CIS_FINISH == "Y")
            {
                //转出
                getUrl = String.Format("http://192.168.6.187:8090/turnOutAndIn/out");//转出接口
            }
            else
            {
                //接收
                getUrl = String.Format("http://192.168.6.187:8090/turnOutAndIn/in");//接收接口
            }
            //var p0 = new SugarParameter("@type", type);
            //var p1 = new SugarParameter("@woId", woId);//ERP数据库P_WO表 recId
            //var p2 = new SugarParameter("@moRoutId", routeId);//ERP数据库P_MORoute表 recId
            //var p3 = new SugarParameter("@userCode", model.CUSER_CREATED);
            //var p4 = new SugarParameter("@msg", "", true);
            //var datas = DB.Ado.UseStoredProcedure().GetDataTable("SP_ERP_SFC_COUNT", p0, p1, p2, p3, p4);

            //if (p4.Value != DBNull.Value)
            //{
            //    if (p4.Value.ToString().IndexOf("成功") == -1)
            //    {
            //        return p4.Value.ToString();//失败
            //    }
            //}

            //List<COUNT_MODEL> list=new List<COUNT_MODEL>();
            //COUNT_MODEL entity = new COUNT_MODEL();
            //entity.woId = woId;
            //entity.moRouteId = routeId;
            //entity.moId = moId;
            //entity.userCode = model.CUSER_CREATED;
            //entity.qtyPcsIntransit = model.CWIP_PCS;
            //entity.qtyPnlIntransit = model.CWIP_PNL;
            //entity.parentId = parentId;
            //list.Add(entity);

            //参数
            string param = "[{\"woId\":" + woId + ",\"moRouteId\":" + routeId + ",\"moId\":" + moId + ",\"userCode\":\"" + model.CUSER_CREATED + "\",\"qtyPcsIntransit\":" + model.CWIP_PCS + "" +
                ",\"qtyPnlIntransit\":" + model.CWIP_PNL + ",\"parentId\":\"" + parentId + "\"}]";

            string jsonText = DoPostRequest(getUrl, param);
            JObject jo = (JObject)JsonConvert.DeserializeObject(jsonText);
            if (jo == null)
            {
                return $"ERP接口调用失败:{getUrl} {param}";
            }
            if (jo["status"].ToString() != "0")
            {
                return jo["message"].ToString();
            }
            return rst;
        }
        /// <summary>
        /// 批量接收
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public string ReceiveErp(List<COUNT_MODEL> list)
        {
            string rst = "";
            string getUrl = String.Format("http://192.168.6.187:8090/turnOutAndIn/in");//接收接口
            //参数
            string param = "[";
            foreach (COUNT_MODEL model in list)
            {
                param = param + "{\"woId\":" + model.woId + ",\"moRouteId\":" + model.moRouteId + ",\"moId\":" + model.moId + ",\"userCode\":\"" + model.userCode + "\",\"qtyPcsIntransit\":" + model.qtyPcsIntransit + "" +
                    ",\"qtyPnlIntransit\":" + model.qtyPnlIntransit + ",\"parentId\":\"" + model.parentId + "\"},";
            }
            param = param.Substring(0, param.Length - 1) + "]";
            string jsonText = DoPostRequest(getUrl, param);
            JObject jo = (JObject)JsonConvert.DeserializeObject(jsonText);
            if (jo == null)
            {
                return $"ERP接口调用失败:{getUrl} {param}";
            }
            if (jo["status"].ToString() != "0")
            {
                return jo["message"].ToString();
            }
            return rst;
        }
        /// <summary>
        /// 撤回MES过数记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string SaveMesWithdraw(VW_SFC_WIP model, SqlSugarClient DB, string userName)
        {
            string rst = "";
            DateTime dtNow = DateTime.Now;
            TBL_SFC_WIP sfcWip = DB.Queryable<TBL_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Left, a.CNEXT_PROCESS_ID == b.CID })
                .With(SqlWith.NoLock)
                .Where((a, b) => b.CIS_COUNT == "Y" && a.CSCAN_BARCODE == model.CSCAN_BARCODE)
                .Select((a, b) => new TBL_SFC_WIP { CID = SqlFunc.GetSelfAndAutoFill(a.CID) }).First();

            var preProcess = DB.Queryable<VW_SFC_WIP, TBL_BD_PROCESS>((a, b) => new object[] {
                    JoinType.Inner, a.CPROCESS_NO == b.CPROCESS_NO })
            .With(SqlWith.NoLock)
            .Where((a, b) => b.CIS_COUNT == "Y" && a.CORDER_NO == model.CORDER_NO && a.CROUTE_SEQ < model.CROUTE_SEQ)
            .OrderBy((a, b) => a.CROUTE_SEQ, OrderByType.Desc)
            .Select((a, b) => new { a.CROUTE_SEQ, CPRE_PROCESS_ID = b.CID, b.CPROCESS_NAME }).First();
            if (preProcess == null)
            {
                return $"当前工序是第一个工序不能撤回";
            }
            if (sfcWip != null)
            {
                TBL_SFC_WIP_LOG wipLog = DB.Queryable<TBL_SFC_WIP_LOG>().Where(a => a.CWIP_ID == sfcWip.CID).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc).First();

                sfcWip.CDATETIME_MODIFIED = dtNow;
                sfcWip.CUSER_MODIFIED = userName;
                //sfcWip.CPRE_PROCESS_ID = sfcWip.CPROCESS_ID;
                //sfcWip.CPRE_PROCESS_SEQ = sfcWip.CPROCESS_SEQ;
                sfcWip.CPROCESS_ID = preProcess.CPRE_PROCESS_ID;
                sfcWip.CPROCESS_SEQ = preProcess.CROUTE_SEQ;
                sfcWip.CNEXT_PROCESS_ID = model.CPROCESS_ID;
                sfcWip.CQTY = model.CWIP_PNL;
                sfcWip.CSPARE_QTY = model.CWIP_PNL;
                sfcWip.CPCS_QTY = model.CWIP_PCS;
                sfcWip.CSTART_TIME = dtNow;
                sfcWip.CEND_TIME = null;
                sfcWip.CIS_COMPLETED = "N";
                DB.Updateable<TBL_SFC_WIP>(sfcWip).ExecuteCommand();

                //TBL_SFC_WIP_LOG preLog = DB.Queryable<TBL_SFC_WIP_LOG>().With(SqlWith.NoLock).Where(a => a.CSCAN_BARCODE == model.CSCAN_BARCODE).OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc).First();

                TBL_SFC_WIP_LOG log = new TBL_SFC_WIP_LOG();
                log.CDATETIME_CREATED = dtNow;
                log.CUSER_CREATED = userName;
                log.CWIP_ID = sfcWip.CID;
                log.CWIP_NO = model.CSCAN_BARCODE;
                log.CSCAN_BARCODE = model.CSCAN_BARCODE;
                log.CORDER_ID = model.CORDER_ID;
                log.CITEM_ID = model.CITEM_ID;
                log.CITEM_NO = model.CITEM_NO;
                log.CITEM_NAME = model.CITEM_NAME;
                log.CITEM_SPEC = model.CITEM_SPEC;
                //log.CPRE_SCAN_DATETIME = preLog.CDATETIME_CREATED;
                //log.CPRE_PROCESS_ID = preLog.CPRE_PROCESS_ID;
                //log.CPRE_PROCESS_SEQ = preLog.CPRE_PROCESS_SEQ;
                log.CPROCESS_SEQ = preProcess.CROUTE_SEQ;
                log.CPROCESS_ID = preProcess.CPRE_PROCESS_ID;
                log.CNEXT_PROCESS_ID = model.CPROCESS_ID;
                log.CDATETIME_START = dtNow;
                log.CUSER_START = userName;
                log.CQTY = model.CWIP_PNL;
                log.CSPARE_QTY = model.CWIP_PNL;
                log.CPCS_QTY = model.CWIP_PCS;
                log.CSCAN_DATE = dtNow;
                if (wipLog != null && wipLog.CIS_COMPLETED == "Y")
                {
                    log.CIS_COMPLETED = "Y";
                }
                else
                {
                    log.CIS_COMPLETED = "N";
                }
                DB.Insertable<TBL_SFC_WIP_LOG>(log).ExecuteCommand();
            }
            return rst;
        }

        /// <summary>
        /// 撤回ERP过数接口
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="woId"></param>
        /// <param name="routeId"></param>
        /// <param name="DB"></param>
        /// <returns></returns>
        public string SaveErpWithdraw(string userName, int woId, int routeId, SqlSugarClient DB)
        {
            string rst = "";
            var p0 = new SugarParameter("@type", 3); //type = 3，撤回
            var p1 = new SugarParameter("@woId", woId);//ERP数据库P_WO表 recId
            var p2 = new SugarParameter("@moRoutId", routeId);//ERP数据库P_MORoute表 recId
            var p3 = new SugarParameter("@userCode", userName);
            var p4 = new SugarParameter("@msg", "", true);
            var datas = DB.Ado.UseStoredProcedure().GetDataTable("SP_ERP_SFC_COUNT", p0, p1, p2, p3, p4);

            if (p4.Value != DBNull.Value)
            {
                if (p4.Value.ToString().IndexOf("成功") == -1)
                {
                    return p4.Value.ToString();//失败
                }
            }
            return rst;
        }

        /// <summary>
        /// 调用外部API接口
        /// </summary>
        /// <param name="url"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public string DoPostRequest(string url, string str)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json";
                Stream newStream = req.GetRequestStream();
                byte[] bytes = Encoding.UTF8.GetBytes(str.ToCharArray());//转化
                newStream.Write(bytes, 0, bytes.Length);//写入参数
                newStream.Close();
                HttpWebResponse response = (HttpWebResponse)req.GetResponse();
                StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                string rst = sr.ReadToEnd();
                sr.Close();
                req.Abort();
                response.Close();
                return rst;
            }
            catch (Exception e)
            {
                return "";
            }
        }
    }
}
