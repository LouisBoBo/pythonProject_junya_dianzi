using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.SFC.WS.Tools;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NetTaste;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using SqlSugar;
using System.Data;
using CI.Server.Infrastructure.Attributes;
using System.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class WorkSubmitController : BaseRepository<TBL_SFC_WS_LOG>
    {
        public WorkSubmitController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public dynamic GetLogData(string condition, string process, string wc, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_BD_ITEM, TBL_BD_PROCESS, TBL_BD_WC, TBL_SYS_USER, view_UserInfo, view_UserInfo>((a, b, c, d, e, f, g) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID,
                JoinType.Left,  a.CWC_ID==d.CID, JoinType.Left,  a.CUSER_CREATED==e.CUSER_NAME,
                JoinType.Left,  a.CSTART_USER_NAME==f.UserID, JoinType.Left,  a.CEND_USER_NAME==g.UserID})
                .WhereIF((condition != ""), (a, b, c, d, e) => a.CSCAN_BARCODE.Contains(condition))
                .WhereIF((process != ""), (a, b, c, d, e) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .WhereIF((wc != ""), (a, b, c, d, e) => (SqlFunc.IsNull(d.CWC_NO, "") + SqlFunc.IsNull(d.CWC_NAME, "")).Contains(wc))
                .Where((a, b, c, d, e) => a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d, e, f, g) => new TBL_SFC_WS_LOG
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CWC_NO = d.CWC_NO,
                    CWC_NAME = d.CWC_NAME,
                    CDISPLAY_NAME = e.CDISPLAY_NAME,
                    CSTART_DISPLAY_NAME = f.UserName,
                    CEND_DISPLAY_NAME = g.UserName
                })
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Asc)
                .ToSqlString();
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
        /// 生产记录提交
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult Save(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                #region 数据验证
                string username = obj.LogInfo.CUSER_CREATED.Replace('?', ' ').Trim();
                if (string.IsNullOrEmpty(username))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (string.IsNullOrEmpty(obj.LogInfo.CIS_FINISH))
                {
                    rst.Success = false;
                    rst.Content = "是否完工不能为空，保存失败";
                    return rst;
                }
                if (obj.LogItems == null || obj.LogItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.LogInfo.CTEMPLATE_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工作中心ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.LogInfo.CPROCESS_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                TBL_MO moMolde = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == obj.LogInfo.CSCAN_BARCODE || x.CMO_LOT == obj.LogInfo.CSCAN_BARCODE).First();
                if (moMolde == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号不存在，保存失败";
                    return rst;
                }
                TBL_BD_ITEM moItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == moMolde.CITEM_ID).First();
                if (moMolde.CITEM_ID == null || moItem == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号绑定的产品型号不存在，保存失败";
                    return rst;
                }
                #endregion
                //获取模板配置信息
                string isFirstCommit = "N";//是否一次报工，默认为false
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                int seTimespan = 0;//开工完工最小时间间隔（min）
                int nextTemespan = 0;//相同lot卡下一次开工最小时间间隔（min）
                string iscontrolnumber = "N";
                string level = "外层";//层数
                if (moItem.CITEM_NO.IndexOf('-') > -1)
                {
                    string[] arr = moItem.CITEM_NO.Split('-');
                    if (arr.Length > 1)
                    {
                        level = arr[1];
                    }
                }
                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                    .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).First();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                    seTimespan = modelConfig.CSE_TIMESPAN ?? 0;
                    nextTemespan = modelConfig.CNEXT_TIMESPAN ?? 0;
                    iscontrolnumber = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                }
                TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                TBL_SFC_WS_LOG updateLog = new TBL_SFC_WS_LOG();
                long wsLogId = 0;
                //验证数量管控
                if (iscontrolnumber == "Y")
                {
                    var history_wsinfos = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID })
                        .Where((a, b) => a.CSTATE == "A" && a.CIS_FINISH == "Y" && a.CSCAN_BARCODE == obj.LogInfo.CSCAN_BARCODE && a.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID && a.CPROCESS_ID == obj.LogInfo.CPROCESS_ID).ToList();

                    decimal counts = 0;
                    if (history_wsinfos.Count > 0)
                    {
                        counts = history_wsinfos.Sum(x => x.CWORK_NUMBER);
                    }
                    if (counts + obj.LogInfo.CWORK_NUMBER > moMolde.CPLAN_QTY)
                    {
                        rst.Success = false;
                        rst.Content = "当前报工数量加上之前的报工数量已经超出了工单的数量，请检查本次报工数量是否准确！";
                        return rst;
                    }
                }

                if (obj.LogInfo.CIS_FINISH == "Y")
                {
                    if (obj.LogInfo.CWORK_NUMBER <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "报工数量必须大于0，保存失败";
                        return rst;
                    }

                    //完工
                    updateLog = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CIS_FINISH == "N" && x.CSCAN_BARCODE == obj.LogInfo.CSCAN_BARCODE && x.CWC_ID == obj.LogInfo.CWC_ID).First();
                    if (updateLog != null && !string.IsNullOrEmpty(updateLog.CSCAN_BARCODE))
                    {
                        //有开工记录
                        updateLog.CREMARK = obj.LogInfo.CREMARK;
                        updateLog.CUSER_MODIFIED = username;
                        updateLog.CDATETIME_MODIFIED = dt;
                        updateLog.CEND_USER_NAME = username;
                        updateLog.CEND_TIME = dt;//完工时间
                        updateLog.CIS_FINISH = "Y";
                        updateLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                        updateLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                        updateLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                        updateLog.CUNIT = obj.LogInfo.CUNIT;//单位

                        wsLogId = updateLog.CID;
                    }
                    else
                    {
                        obj.LogInfo.CIS_FINISH = "N";//一次报工
                    }
                }
                if (obj.LogInfo.CIS_FINISH == "N")
                {
                    //开工
                    wsLogId = addLog.CID;
                    addLog.CREMARK = obj.LogInfo.CREMARK;
                    addLog.CUSER_CREATED = username;
                    addLog.CDATETIME_CREATED = dt;
                    addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                    addLog.CWC_ID = obj.LogInfo.CWC_ID;
                    addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                    addLog.CSCAN_BARCODE = obj.LogInfo.CSCAN_BARCODE;
                    addLog.CITEM_ID = moMolde.CITEM_ID;
                    addLog.CMO_LOT = moMolde.CMO_LOT;
                    addLog.CORDER_ID = moMolde.CID;
                    addLog.CUSTOMER_CODE = moItem.CUSTOMER_CODE;//客户代码
                    //addLog.CWORK_TYPE = obj.LogInfo.CWORK_TYPE;
                    addLog.CWORK_TYPE = 1;
                    addLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                    addLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                    addLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                    addLog.CSTART_USER_NAME = username;
                    addLog.CSTART_TIME = dt;//开工时间
                    string shift = "白班";
                    if (dt.Hour < 8 || dt.Hour > 19)
                    {
                        shift = "晚班";
                    }
                    addLog.CSHIFT = shift;
                    addLog.CUNIT = obj.LogInfo.CUNIT;//单位
                    addLog.CLEVEL = level;//层数
                    addLog.CIS_WIP = "N";
                    addLog.CIS_CHECK = "N";
                    addLog.CSTATUS = 0;
                    if (isFirstCommit == "Y")
                    {
                        //一次报工
                        addLog.CEND_USER_NAME = username;
                        addLog.CEND_TIME = dt.AddMinutes(firstCommitTimespan);//完工时间
                        addLog.CIS_FINISH = "Y";//是否完工
                    }
                    else
                    {
                        addLog.CIS_FINISH = "N";//是否完工
                    }
                }
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                foreach (var item in obj.LogItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = wsLogId;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        if (updateLog != null && !string.IsNullOrEmpty(updateLog.CSCAN_BARCODE))
                        {
                            var hadd = NDB.Updateable<TBL_SFC_WS_LOG>(updateLog).ExecuteCommand();
                            if (hadd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录完工失败，已回滚！";
                                return rst;
                            }
                            //删除开工填的项目
                            NDB.Deleteable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == wsLogId).ExecuteCommand();
                        }
                        if (addLog != null && !string.IsNullOrEmpty(addLog.CSCAN_BARCODE))
                        {
                            var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(addLog).ExecuteCommand();
                            if (hadd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录主表新增失败，已回滚！";
                                return rst;
                            }
                        }
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"数据提交成功";
                        NDB.CommitTran();
                        //是否需要自动过数
                        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_COUNT_AUTO>().Where(a => a.CPROCESS_ID == obj.LogInfo.CPROCESS_ID && a.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).Any())
                        {
                            ////需要过数，验证过数逻辑
                            //ProductionCount route = new ProductionCount();
                            //string checkMsg = route.CheckCount(obj.LogInfo, NDB);
                            //if (checkMsg == "")
                            //{
                            //    //验证通过，调ERP接口过数

                            //}
                            //else
                            //{
                            //    //验证不通过
                            //    rst.Content = $"数据提交成功，过数失败:{checkMsg}";
                            //}
                        }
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
        /// 生产记录修改
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult UpdateData(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                if (obj.LogItems == null || obj.LogItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                TBL_SFC_WS_LOG logModel = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CID == obj.LogInfo.CID).First();
                if (logModel == null)
                {
                    rst.Success = false;
                    rst.Content = $"生产记录Id{obj.LogInfo.CID}在MES系统不存在";
                    return rst;
                }
                TBL_BD_WC wcModel = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).First();
                if (wcModel == null)
                {
                    rst.Success = false;
                    rst.Content = $"设备Id{obj.LogInfo.CWC_ID}在MES系统不存在";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                //历史记录
                TBL_SFC_WS_LOG_H logH = new TBL_SFC_WS_LOG_H();
                logH.CWS_LOG_ID = logModel.CID;
                logH.CTEMPLATE_ID = logModel.CTEMPLATE_ID;
                logH.CWC_ID = obj.LogInfo.CWC_ID;
                logH.CPROCESS_ID = logModel.CPROCESS_ID;
                logH.CREMARK = logModel.CREMARK;
                logH.CSCAN_BARCODE = logModel.CSCAN_BARCODE;
                logH.CITEM_ID = logModel.CITEM_ID;
                logH.CWORK_TYPE = logModel.CWORK_TYPE;
                logH.CSTART_USER_NAME = logModel.CSTART_USER_NAME;
                logH.CSTART_TIME = obj.LogInfo.CSTART_TIME;
                logH.CEND_USER_NAME = logModel.CEND_USER_NAME;
                logH.CEND_TIME = obj.LogInfo.CSTART_TIME;
                logH.CWORK_NUMBER = logModel.CWORK_NUMBER;
                logH.CNG_NUMBER = logModel.CNG_NUMBER;
                logH.CSCRAP_NUMBER = logModel.CSCRAP_NUMBER;
                logH.CUNIT = logModel.CUNIT;
                logH.CIS_FINISH = logModel.CIS_FINISH;
                logH.CIS_WIP = logModel.CIS_WIP;
                logH.CIS_CHECK = logModel.CIS_CHECK;
                logH.CCHECK_TIME = logModel.CCHECK_TIME;
                logH.CCHECK_USER_NAME = logModel.CCHECK_USER_NAME;
                logH.CCHECK_REMARK = logModel.CCHECK_REMARK;
                logH.CSTATUS = logModel.CSTATUS;
                logH.CLEVEL = logModel.CLEVEL;
                logH.CUSTOMER_CODE = logModel.CUSTOMER_CODE;
                List<TBL_SFC_WS_LOG_ITEM> listItem = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == obj.LogInfo.CID).ToList();
                List<TBL_SFC_WS_LOG_ITEM_H> listH = new List<TBL_SFC_WS_LOG_ITEM_H>();
                foreach (var item in listItem)
                {
                    TBL_SFC_WS_LOG_ITEM_H itemH = new TBL_SFC_WS_LOG_ITEM_H();
                    itemH.CWS_LOG_H_ID = logH.CID;
                    itemH.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    itemH.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    itemH.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    itemH.CSEQ = item.CSEQ;
                    itemH.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    itemH.CSTANDARD_VALUE_TYPE = item.CSTANDARD_VALUE_TYPE;
                    itemH.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    itemH.CUNIT = item.CUNIT;
                    itemH.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    itemH.CSTANDARD_MAX_ALLOW = item.CSTANDARD_MAX_ALLOW;
                    itemH.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    itemH.CSTANDARD_MIN_ALLOW = item.CSTANDARD_MIN_ALLOW;
                    itemH.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    itemH.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    itemH.CINPUT_VALUE = item.CINPUT_VALUE;
                    itemH.CRESULT = item.CRESULT;
                    itemH.CREMARK = item.CREMARK;
                    listH.Add(itemH);
                }
                logModel.CUSER_MODIFIED = user;
                logModel.CDATETIME_MODIFIED = dt;
                logModel.CWC_ID = obj.LogInfo.CWC_ID;//设备ID
                logModel.CSTART_TIME = obj.LogInfo.CSTART_TIME;
                logModel.CEND_TIME = obj.LogInfo.CSTART_TIME;
                logModel.CREMARK = obj.LogInfo.CREMARK;
                //2024-11-7 Bowen 支持可以修改报工数量
                if (obj.LogInfo.CWORK_NUMBER > 0)
                {
                    if (obj.LogInfo.CWORK_NUMBER > logModel.CWORK_NUMBER)
                    {
                        rst.Success = false;
                        rst.Content = $"修改后的报工数量不能大于工单数量";
                        return rst;
                    }
                    logModel.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;
                }
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                foreach (var item in obj.LogItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = obj.LogInfo.CID;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        NDB.Insertable<TBL_SFC_WS_LOG_H>(logH).ExecuteCommand();
                        NDB.Insertable<TBL_SFC_WS_LOG_ITEM_H>(listH).ExecuteCommand();

                        var hadd = NDB.Updateable<TBL_SFC_WS_LOG>(logModel).ExecuteCommand();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录主表更新失败，已回滚！";
                            return rst;
                        }
                        NDB.Deleteable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == obj.LogInfo.CID).ExecuteCommand();
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != obj.LogItems.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目表更新失败，已回滚！";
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
        /// 生产记录提交(骏亚电子)
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult SaveJYDZ(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;

				//obj.LogInfo.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID < 0 ? 0 : obj.LogInfo.CTEMPLATE_ID;

				//Log.LogError($"SaveJYDZ 参数：{SerializeJSON<WS_OBJ>(obj)}");

				#region 数据验证
				string username = obj.LogInfo.CUSER_CREATED.Replace("?", "").Trim();
                if (string.IsNullOrEmpty(username))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (string.IsNullOrEmpty(obj.LogInfo.CIS_FINISH))
                {
                    rst.Success = false;
                    rst.Content = "是否完工不能为空，保存失败";
                    return rst;
                }

                //if (obj.LogItems == null || obj.LogItems.Count == 0)
                //{
                //    rst.Success = false;
                //    rst.Content = "模板项目不存在，保存失败";
                //    return rst;
                //}
                //if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.LogInfo.CTEMPLATE_ID).Any())
                //{
                //    rst.Success = false;
                //    rst.Content = "模板ID不存在，保存失败";
                //    return rst;
                //}
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工作中心ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.LogInfo.CPROCESS_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                TBL_MO moMolde = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == obj.LogInfo.CSCAN_BARCODE || x.CMO_LOT == obj.LogInfo.CSCAN_BARCODE).First();
                if (moMolde == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号不存在，保存失败";
                    return rst;
                }
                TBL_BD_ITEM moItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == moMolde.CITEM_ID).First();
                if (moMolde.CITEM_ID == null || moItem == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号绑定的产品型号不存在，保存失败";
                    return rst;
                }

                #endregion
                //获取模板配置信息
                string isFirstCommit = "Y";//是否一次报工，默认为false
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                int seTimespan = 0;//开工完工最小时间间隔（min）
                int nextTemespan = 0;//相同lot卡下一次开工最小时间间隔（min）
                string iscontrolnumber = "N";
                string level = "外层";//层数
                if (moItem.CITEM_NO.IndexOf('-') > -1)
                {
                    string[] arr = moItem.CITEM_NO.Split('-');
                    if (arr.Length > 1)
                    {
                        level = arr[1];
                    }
                }
                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                    .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).First();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                    seTimespan = modelConfig.CSE_TIMESPAN ?? 0;
                    nextTemespan = modelConfig.CNEXT_TIMESPAN ?? 0;
                    iscontrolnumber = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                }
                TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                TBL_SFC_WS_LOG updateLog = new TBL_SFC_WS_LOG();
                long wsLogId = 0;

                // 检测是否已报工
                bool countIsFinished = CheckHasReportWork(obj.LogInfo.CSCAN_BARCODE, obj.LogInfo.CPROCESS_ID
                    , obj.LogInfo.CUNIT, obj.LogInfo.CWORK_NUMBER);


                if (obj.LogInfo.CIS_FINISH == "Y")
                {
                    // 允许报工数量为0，只往erp数据库插入记录，用于报工完成，但没有成功插入记录到erp系统
                    //if (obj.LogInfo.CWORK_NUMBER <= 0)
                    //{
                    //    rst.Success = false;
                    //    rst.Content = "报工数量必须大于0，保存失败";
                    //    return rst;
                    //}

                    //完工
                    updateLog = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CIS_FINISH == "N" && x.CSCAN_BARCODE == obj.LogInfo.CSCAN_BARCODE && x.CWC_ID == obj.LogInfo.CWC_ID).First();
                    if (updateLog != null && !string.IsNullOrEmpty(updateLog.CSCAN_BARCODE))
                    {
                        //有开工记录
                        updateLog.CREMARK = obj.LogInfo.CREMARK;
                        updateLog.CUSER_MODIFIED = username;
                        updateLog.CDATETIME_MODIFIED = dt;
                        updateLog.CEND_USER_NAME = username;
                        updateLog.CEND_TIME = dt;//完工时间
                        updateLog.CIS_FINISH = "Y";
                        updateLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                        updateLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                        updateLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                        updateLog.CUNIT = obj.LogInfo.CUNIT;//单位

                        wsLogId = updateLog.CID;
                    }
                    else
                    {
                        obj.LogInfo.CIS_FINISH = "N";//一次报工
                    }
                }
                if (obj.LogInfo.CIS_FINISH == "N")
                {
                    //开工
                    wsLogId = addLog.CID;
                    addLog.CREMARK = obj.LogInfo.CREMARK;
                    addLog.CUSER_CREATED = username;
                    addLog.CDATETIME_CREATED = dt;
                    addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                    addLog.CWC_ID = obj.LogInfo.CWC_ID;
                    addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                    addLog.CSCAN_BARCODE = obj.LogInfo.CSCAN_BARCODE;
                    addLog.CITEM_ID = moMolde.CITEM_ID;
                    addLog.CMO_LOT = moMolde.CMO_LOT;
                    addLog.CORDER_ID = moMolde.CID;
                    addLog.CUSTOMER_CODE = moItem.CUSTOMER_CODE;//客户代码
                    //addLog.CWORK_TYPE = obj.LogInfo.CWORK_TYPE;
                    addLog.CWORK_TYPE = 1;
                    addLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                    addLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                    addLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                    addLog.CSTART_USER_NAME = username;
                    addLog.CSTART_TIME = dt;//开工时间
                    addLog.BOARD_TYPE = obj.LogInfo.BOARD_TYPE;
                    string shift = "白班";
                    if (dt.Hour < 8 || dt.Hour > 19)
                    {
                        shift = "晚班";
                    }
                    addLog.CSHIFT = shift;
                    addLog.CUNIT = obj.LogInfo.CUNIT;//单位
                    addLog.CLEVEL = level;//层数
                    addLog.CIS_WIP = "N";
                    addLog.CIS_CHECK = "N";
                    addLog.CSTATUS = 0;
                    if (isFirstCommit == "Y")
                    {
                        //一次报工
                        addLog.CEND_USER_NAME = username;
                        addLog.CEND_TIME = dt.AddMinutes(firstCommitTimespan);//完工时间
                        addLog.CIS_FINISH = "Y";//是否完工
                    }
                    else
                    {
                        addLog.CIS_FINISH = "N";//是否完工
                    }
                }
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                foreach (var item in obj.LogItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = wsLogId;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    if (obj.LogInfo.CWORK_NUMBER > 0)
                    {
                        // 插入生产记录
                        try
                        {

                            NDB.BeginTran();
                            if (updateLog != null && !string.IsNullOrEmpty(updateLog.CSCAN_BARCODE))
                            {
                                var hadd = NDB.Updateable<TBL_SFC_WS_LOG>(updateLog).ExecuteCommand();
                                if (hadd != 1)
                                {
                                    NDB.RollbackTran();
                                    rst.Success = false;
                                    rst.Content = "生产记录完工失败，已回滚！";
                                    return rst;
                                }
                                //删除开工填的项目
                                NDB.Deleteable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == wsLogId).ExecuteCommand();
                            }
                            if (addLog != null && !string.IsNullOrEmpty(addLog.CSCAN_BARCODE))
                            {
                                var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(addLog).ExecuteCommand();
                                if (hadd != 1)
                                {
                                    NDB.RollbackTran();
                                    rst.Success = false;
                                    rst.Content = "生产记录主表新增失败，已回滚！";
                                    return rst;
                                }
                            }
                            var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                            if (dadd != list.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录项目新增失败，已回滚！";
                                return rst;
                            }

                            rst.Success = true;
                            rst.Content = $"数据提交成功";
                            NDB.CommitTran();
                            //是否需要自动过数
                            // if (DBProvider.MainDB.Queryable<TBL_SFC_WS_COUNT_AUTO>().Where(a => a.CPROCESS_ID == obj.LogInfo.CPROCESS_ID && a.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).Any())
                            // {
                            ////需要过数，验证过数逻辑
                            //ProductionCount route = new ProductionCount();
                            //string checkMsg = route.CheckCount(obj.LogInfo, NDB);
                            //if (checkMsg == "")
                            //{
                            //    //验证通过，调ERP接口过数

                            //}
                            //else
                            //{
                            //    //验证不通过
                            //    rst.Content = $"数据提交成功，过数失败:{checkMsg}";
                            //}
                            // }
                        }
                        catch (Exception ex)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = ex.Message;
                        }
                    }
                    else
                    {
                        rst.Content = "数据提交成功";
                    }
                    // 插入erp系统，用于过数防呆
                    if (rst.Content == "数据提交成功")
                    {
                        if (addLog != null && !string.IsNullOrEmpty(addLog.CSCAN_BARCODE))
                        {
                            InsertErpLotPassStation(moMolde, moItem, addLog, obj, NDB);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                Log.LogError($"报工异常：{ex.Message}");
                Log.LogError($"报工异常：{ex.Message}");
                Log.LogError($"报工异常：{ex.StackTrace}");
            }
            return rst;
        }

		/// <summary>
		/// 检测是否已报工
		/// </summary>
		/// <param name="lotNo"></param>
		/// <param name="processId"></param>
		/// <param name="unit"></param>
		/// <param name="reportQty"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		private bool CheckHasReportWork(string lotNo,long processId,string unit,decimal reportQty)
        {
            DateTime dt = DateTime.Now;

            // 电子是1次报工(开工即完工)
			var history_wsinfos = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>()
					.Where(a => a.CSTATE == "A" && a.CIS_FINISH == "Y"
					&& a.CSCAN_BARCODE == lotNo && a.CPROCESS_ID == processId)
					.OrderByDescending(a => a.CID)
					.ToList();


			decimal counts = 0;
			if (history_wsinfos.Count > 0)
			{
				counts = history_wsinfos.Sum(x => x.CWORK_NUMBER);

				// 2分钟内不能重复报工

				double timeSpan = (dt - (DateTime)history_wsinfos[0].CSTART_TIME).TotalMinutes;
				if (timeSpan < 2)
				{
					throw new Exception($"工单号：{lotNo}于{((DateTime)history_wsinfos[0].CSTART_TIME).ToString("HH:mm:ss")}报工，2分钟内不允许重复报工");
				}
			}

			bool countIsFinished = false;

			int pnlQty = 0;
			int setQty = 0;
			int pcsQty = 0;
			VW_WIP_Online WIPLine = DBProvider.MainDB.Queryable<VW_WIP_Online>().Where(x => x.FlowCardNo == lotNo).First();

			if (WIPLine != null)
			{
				pcsQty = WIPLine.Wip;
				setQty = WIPLine.SETS_QTY;
				pnlQty = WIPLine.PANELS;
			}


			if (unit == "PNL")
			{
				if (counts == pnlQty)
				{
					countIsFinished = true;
				}

				if (counts + reportQty > pnlQty)
				{
                    throw new Exception("当前报工数量加上之前的报工数量已经超出了工单的数量，请检查本次报工数量是否准确！");
					
				}
			}
			else if (unit == "SET")
			{
				if (counts == setQty)
				{
					countIsFinished = true;
				}

				if (counts + reportQty > setQty)
				{
                    throw new Exception("当前报工数量加上之前的报工数量已经超出了工单的数量，请检查本次报工数量是否准确！");
				}

			}
			else if (unit == "PCS")
			{
				if (counts == pcsQty)
				{
					countIsFinished = true;
				}
				if (counts + reportQty > pcsQty)
				{
					throw new Exception( "当前报工数量加上之前的报工数量已经超出了工单的数量，请检查本次报工数量是否准确！");
					
				}
			}
            return true;
		}

        /// <summary>
        /// 生产记录提交
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult SaveLNDT(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                bool isDrProcess = false;

                DateTime dt = DateTime.Now;
                #region 数据验证
                string username = obj.LogInfo.CUSER_CREATED.Replace('?', ' ').Trim();
                if (string.IsNullOrEmpty(username))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (string.IsNullOrEmpty(obj.LogInfo.CIS_FINISH))
                {
                    rst.Success = false;
                    rst.Content = "是否完工不能为空，保存失败";
                    return rst;
                }
                if (obj.LogItems == null || obj.LogItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.LogInfo.CTEMPLATE_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工作中心ID不存在，保存失败";
                    return rst;
                }

                TBL_BD_PROCESS processInfo = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.LogInfo.CPROCESS_ID).First();
                if (processInfo ==  null)
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }

                if (processInfo.CPROCESS_NO.Equals("100080101") || processInfo.CPROCESS_NO.Equals("A07"))
                { 
                    // 钻孔工序
                    isDrProcess = true; 
                }
                TBL_MO moMolde = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == obj.LogInfo.CSCAN_BARCODE || x.CMO_LOT == obj.LogInfo.CSCAN_BARCODE).First();
                if (moMolde == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号不存在，保存失败";
                    return rst;
                }
                TBL_BD_ITEM moItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == moMolde.CITEM_ID).First();
                if (moMolde.CITEM_ID == null || moItem == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号绑定的产品型号不存在，保存失败";
                    return rst;
                }
                #endregion

                string[] tmpArr=obj.LogInfo.CSCAN_BARCODE.Split('-');

                string lotPrefix = "";
              
                int lotSeq = 0,maxLotSeq = 0;
                if (isDrProcess)
                {
                    // 钻孔工序，需按工单顺序报工
                    if (tmpArr.Length >= 3)
                    {
                        lotSeq = int.Parse(tmpArr[2]);
                        lotPrefix = $"{tmpArr[0]}-{tmpArr[1]}-";

                        // 取该工序已报工单的最大序号
                        maxLotSeq = GetMaxLotSeqInProcess(obj.LogInfo.CPROCESS_ID, lotPrefix);

                        if (lotSeq != maxLotSeq + 1)
                        {
                            rst.Success = false;
                            rst.Content = $"必须从{lotPrefix}{(maxLotSeq+1).ToString().PadLeft(3,'0')}号工单开始报工";
                            return rst;
                        }
                    }
                }


                //获取模板配置信息
                string isFirstCommit = "N";//是否一次报工，默认为false
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                int seTimespan = 0;//开工完工最小时间间隔（min）
                int nextTemespan = 0;//相同lot卡下一次开工最小时间间隔（min）
                string iscontrolnumber = "N";
                string level = "外层";//层数
                if (moItem.CITEM_NO.IndexOf('-') > -1)
                {
                    string[] arr = moItem.CITEM_NO.Split('-');
                    if (arr.Length > 1)
                    {
                        level = arr[1];
                    }
                }
                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                    .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).First();
                if (modelConfig != null)
                {
                    isFirstCommit = modelConfig.CIS_FIRST_COMMIT ?? "N";
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                    seTimespan = modelConfig.CSE_TIMESPAN ?? 0;
                    nextTemespan = modelConfig.CNEXT_TIMESPAN ?? 0;
                    iscontrolnumber = modelConfig.CIS_CONTROL_NUMBER ?? "N";
                }
                TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                
                List<TBL_SFC_WS_LOG> ListupdateLog = new List<TBL_SFC_WS_LOG>();
                List<TBL_SFC_WS_LOG> ListupdateLog_Update = new List<TBL_SFC_WS_LOG>();
                long wsLogId = 0;
                string CIS_FINISH = "N";//是否完工 Y 完工 N 未完工
                //验证数量管控
                if (iscontrolnumber == "Y")
                {
                    var history_wsinfos = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] { JoinType.Inner, a.CTEMPLATE_ID == b.CID })
                        .Where((a, b) => a.CSTATE == "A" && a.CSCAN_BARCODE == obj.LogInfo.CSCAN_BARCODE && a.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID && a.CPROCESS_ID == obj.LogInfo.CPROCESS_ID).ToList();

                    decimal counts = 0;
                    if (history_wsinfos.Count > 0)
                    {
                        counts = history_wsinfos.Sum(x => x.CWORK_NUMBER);
                    }
                    if (counts + obj.LogInfo.CWORK_NUMBER > moMolde.CPLAN_QTY)
                    {
                        rst.Success = false;
                        rst.Content = "当前报工数量加上之前的报工数量已经超出了工单的数量，请检查本次报工数量是否准确！";
                        return rst;
                    }

                    if (counts + obj.LogInfo.CWORK_NUMBER >= moMolde.CPLAN_QTY)//当前报工数量大于等于工单数量 则状态是完工
                    {
                        CIS_FINISH = "Y";//完工
                    }

                }

                if (CIS_FINISH == "Y")//完工
                {
                    if (obj.LogInfo.CWORK_NUMBER <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "报工数量必须大于0，保存失败";
                        return rst;
                    }

                    //完工 修改之前记录的状态
                    ListupdateLog = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CIS_FINISH == "N" && x.CSCAN_BARCODE == obj.LogInfo.CSCAN_BARCODE && x.CWC_ID == obj.LogInfo.CWC_ID && x.CPROCESS_ID==obj.LogInfo.CPROCESS_ID).ToList();

                    foreach (var item in ListupdateLog)
                    {
                        TBL_SFC_WS_LOG updateLog = new TBL_SFC_WS_LOG();
                        updateLog.CID = item.CID;
                        updateLog.CIS_FINISH = CIS_FINISH;
                        ListupdateLog_Update.Add(updateLog);

                    }
                   
                    //if (updateLog != null && !string.IsNullOrEmpty(updateLog.CSCAN_BARCODE))
                    //{
                    //    //有开工记录
                    //    updateLog.CREMARK = obj.LogInfo.CREMARK;
                    //    updateLog.CUSER_MODIFIED = username;
                    //    updateLog.CDATETIME_MODIFIED = dt;
                    //    updateLog.CEND_USER_NAME = username;
                    //    updateLog.CEND_TIME = dt;//完工时间
                    //    updateLog.CIS_FINISH = CIS_FINISH;
                    //    updateLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                    //    updateLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                    //    updateLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                    //    updateLog.CUNIT = obj.LogInfo.CUNIT;//单位

                    //    wsLogId = updateLog.CID;
                    //}
                    //else
                    //{
                    //    obj.LogInfo.CIS_FINISH = CIS_FINISH;//一次报工
                    //}

                    //开工
                    wsLogId = addLog.CID;
                    addLog.CREMARK = obj.LogInfo.CREMARK;
                    addLog.CUSER_CREATED = username;
                    addLog.CDATETIME_CREATED = dt;
                    addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                    addLog.CWC_ID = obj.LogInfo.CWC_ID;
                    addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                    addLog.CSCAN_BARCODE = obj.LogInfo.CSCAN_BARCODE;
                    addLog.CITEM_ID = moMolde.CITEM_ID;
                    addLog.CMO_LOT = moMolde.CMO_LOT;
                    addLog.CORDER_ID = moMolde.CID;
                    addLog.CUSTOMER_CODE = moItem.CUSTOMER_CODE;//客户代码
                    //addLog.CWORK_TYPE = obj.LogInfo.CWORK_TYPE;
                    addLog.CWORK_TYPE = 1;
                    addLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                    addLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                    addLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                    addLog.CSTART_USER_NAME = username;
                    addLog.CSTART_TIME = dt;//开工时间
                    string shift = "白班";
                    if (dt.Hour < 8 || dt.Hour > 19)
                    {
                        shift = "晚班";
                    }
                    addLog.CSHIFT = shift;
                    addLog.CUNIT = obj.LogInfo.CUNIT;//单位
                    addLog.CLEVEL = level;//层数
                    addLog.CIS_WIP = "N";
                    addLog.CIS_CHECK = "N";
                    addLog.CSTATUS = 0;
                    addLog.CIS_FINISH = CIS_FINISH;
                }


                if (CIS_FINISH == "N")
                {
                    //开工
                    wsLogId = addLog.CID;
                    addLog.CREMARK = obj.LogInfo.CREMARK;
                    addLog.CUSER_CREATED = username;
                    addLog.CDATETIME_CREATED = dt;
                    addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                    addLog.CWC_ID = obj.LogInfo.CWC_ID;
                    addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                    addLog.CSCAN_BARCODE = obj.LogInfo.CSCAN_BARCODE;
                    addLog.CITEM_ID = moMolde.CITEM_ID;
                    addLog.CMO_LOT = moMolde.CMO_LOT;
                    addLog.CORDER_ID = moMolde.CID;
                    addLog.CUSTOMER_CODE = moItem.CUSTOMER_CODE;//客户代码
                    //addLog.CWORK_TYPE = obj.LogInfo.CWORK_TYPE;
                    addLog.CWORK_TYPE = 1;
                    addLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                    addLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                    addLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                    addLog.CSTART_USER_NAME = username;
                    addLog.CSTART_TIME = dt;//开工时间
                    string shift = "白班";
                    if (dt.Hour < 8 || dt.Hour > 19)
                    {
                        shift = "晚班";
                    }
                    addLog.CSHIFT = shift;
                    addLog.CUNIT = obj.LogInfo.CUNIT;//单位
                    addLog.CLEVEL = level;//层数
                    addLog.CIS_WIP = "N";
                    addLog.CIS_CHECK = "N";
                    addLog.CSTATUS = 0;
                    addLog.CIS_FINISH = CIS_FINISH;
                    //if (isFirstCommit == "Y")
                    //{
                    //    //一次报工
                    //    addLog.CEND_USER_NAME = username;
                    //    addLog.CEND_TIME = dt.AddMinutes(firstCommitTimespan);//完工时间
                    //    addLog.CIS_FINISH = "Y";//是否完工
                    //}
                    //else
                    //{
                    //    addLog.CIS_FINISH = "N";//是否完工
                    //}
                }
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                foreach (var item in obj.LogItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = wsLogId;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        if (ListupdateLog_Update != null && ListupdateLog_Update.Count > 0)
                        {
                            //var hadd = NDB.Updateable<TBL_SFC_WS_LOG>(ListupdateLog_Update).ExecuteCommand();
                            var hadd = NDB.Updateable<TBL_SFC_WS_LOG>(ListupdateLog_Update).UpdateColumns(it => new { it.CIS_FINISH }).ExecuteCommand();
                            if (hadd < 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录完工失败，已回滚！";
                                return rst;
                            }
                            //删除开工填的项目
                            NDB.Deleteable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == wsLogId).ExecuteCommand();
                        }
                        if (addLog != null && !string.IsNullOrEmpty(addLog.CSCAN_BARCODE))
                        {
                            var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(addLog).ExecuteCommand();
                            if (hadd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录主表新增失败，已回滚！";
                                return rst;
                            }
                        }
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"数据提交成功";
                        NDB.CommitTran();
                        //是否需要自动过数
                        if (DBProvider.MainDB.Queryable<TBL_SFC_WS_COUNT_AUTO>().Where(a => a.CPROCESS_ID == obj.LogInfo.CPROCESS_ID && a.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).Any())
                        {
                            ////需要过数，验证过数逻辑
                            //ProductionCount route = new ProductionCount();
                            //string checkMsg = route.CheckCount(obj.LogInfo, NDB);
                            //if (checkMsg == "")
                            //{
                            //    //验证通过，调ERP接口过数

                            //}
                            //else
                            //{
                            //    //验证不通过
                            //    rst.Content = $"数据提交成功，过数失败:{checkMsg}";
                            //}
                        }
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


        private void InsertErpLotPassStation(TBL_MO mo, TBL_BD_ITEM item, TBL_SFC_WS_LOG wsLog, WS_OBJ obj, SqlSugarClient db)
        {
            try
            {
                string processNo = "", processName = "";
                TBL_BD_PROCESS process = db.Queryable<TBL_BD_PROCESS>().Where(p => p.CID == wsLog.CPROCESS_ID).First();
                if (process != null)
                {
                    processNo = process.CPROCESS_NO;
                    processName = process.CPROCESS_NAME;
                }

                string sql = GetSqlForInsertErpLotPassStation(mo, item, wsLog, processNo, processName);

                db.Ado.ExecuteCommand(sql);
            }
            catch (Exception ex)
            {

                Log.LogError($"保存报工记录到ERP异常：{ex.Message}");
                Log.LogError($"保存报工记录到ERP参数：{SerializeJSON<WS_OBJ>(obj)}");
                Log.LogError($"保存报工记录到ERP异常：{ex.StackTrace}");
            }
        }

        private void InsertErpLotPassStation(TBL_MO mo, TBL_BD_ITEM item, List<TBL_SFC_WS_LOG> listLog, WS_OBJ obj, SqlSugarClient db)
        {
            try
            {
                string processNo = "", processName = "";
                TBL_BD_PROCESS process = db.Queryable<TBL_BD_PROCESS>().Where(p => p.CID == listLog[0].CPROCESS_ID).First();
                if (process != null)
                {
                    processNo = process.CPROCESS_NO;
                    processName = process.CPROCESS_NAME;
                }

                List<string> sqlList = new List<string>();
                string sql = "";
                foreach (var log in listLog)
                {
                    sql = GetSqlForInsertErpLotPassStation(mo, item, log, processNo, processName);
                }

                sql = string.Join(";", sqlList);
                db.Ado.ExecuteCommand(sql);
            }
            catch (Exception ex)
            {

                Log.LogError($"保存报工记录到ERP异常：{ex.Message}");
                Log.LogError($"保存报工记录到ERP参数：{SerializeJSON<WS_OBJ>(obj)}");
                Log.LogError($"保存报工记录到ERP异常：{ex.StackTrace}");
            }
        }

        private int GetMaxLotSeqInProcess(long processId, string lotPrefix)
        {
            string lotNo = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(p => p.CPROCESS_ID == processId && p.CSCAN_BARCODE.StartsWith(lotPrefix)).OrderByDescending(p => p.CSCAN_BARCODE).Select(p=>p.CSCAN_BARCODE).First();

            if (string.IsNullOrEmpty(lotNo))
            {
                return 0;
            }

            string[] tmpArr = lotNo.Split(',');
            int lotSeq =0;
            if (tmpArr.Length >= 3)
            { 
                lotSeq = Convert.ToInt32(tmpArr[2]);
            }

            return lotSeq;
        }

        private string GetSqlForInsertErpLotPassStation(TBL_MO mo, TBL_BD_ITEM item, TBL_SFC_WS_LOG wsLog, string processNo, string processName)
        {
            string sql = $@"insert [192.168.64.8].[sj_v20_live].[dbo].TB_LotPassStation(ID,LotNo,PrNo,Ver,InspectTime,ProcessNo,ProcessName) values({wsLog.CID},'{wsLog.CSCAN_BARCODE}','{item.CITEM_NO}','{item.CITEM_VERSION}','{wsLog.CDATETIME_CREATED.ToString("yyyy-MM-dd HH:mm:ss")}','{processNo}','{processName}')";

            return sql;

        }
        /// <summary>
        /// 无工单生产记录保存数据
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult SaveNoOrderTemplate(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                #region 数据验证
                if (string.IsNullOrEmpty(obj.LogInfo.CUSER_CREATED))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (obj.LogItems == null || obj.LogItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.LogInfo.CTEMPLATE_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工作中心ID不存在，保存失败";
                    return rst;
                }
                long citemId = 0;
                if (!string.IsNullOrEmpty(obj.LogInfo.CITEM_NO))
                {
                    TBL_BD_ITEM itemModel = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CITEM_NO == obj.LogInfo.CITEM_NO).First();
                    if (itemModel == null)
                    {
                        rst.Success = false;
                        rst.Content = $"产品型号{obj.LogInfo.CITEM_NO}不存在，保存失败";
                        return rst;
                    }
                    citemId = itemModel.CID;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.LogInfo.CPROCESS_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                #endregion
                TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                long wsLogId = 0;
                wsLogId = addLog.CID;
                addLog.CREMARK = obj.LogInfo.CREMARK;
                addLog.CUSER_CREATED = obj.LogInfo.CUSER_CREATED;
                addLog.CDATETIME_CREATED = dt;
                addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                addLog.CWC_ID = obj.LogInfo.CWC_ID;
                addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                addLog.CSCAN_BARCODE = "";
                addLog.CITEM_ID = citemId;
                addLog.CWORK_TYPE = obj.LogInfo.CWORK_TYPE;
                addLog.CWORK_NUMBER = 0;
                addLog.CSTART_USER_NAME = obj.LogInfo.CUSER_CREATED;
                addLog.CSTART_TIME = dt;//开工时间
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                addLog.CSHIFT = shift;
                addLog.CUNIT = obj.LogInfo.CUNIT;//单位
                addLog.CIS_WIP = "N";
                addLog.CIS_CHECK = "N";
                addLog.CSTATUS = 0;
                //一次报工
                addLog.CEND_USER_NAME = obj.LogInfo.CUSER_CREATED;
                addLog.CEND_TIME = dt;//完工时间
                addLog.CIS_FINISH = "Y";//是否完工
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                foreach (var item in obj.LogItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = wsLogId;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        if (addLog != null)
                        {
                            var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(addLog).ExecuteCommand();
                            if (hadd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录主表新增失败，已回滚！";
                                return rst;
                            }
                        }
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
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
        /// 批量报工保存数据
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult SaveDatas(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                #region 数据验证

                //obj.LogInfo.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID < 0 ? 0 : obj.LogInfo.CTEMPLATE_ID;

                obj.LogInfo.CUSER_CREATED = obj.LogInfo.CUSER_CREATED.Replace("?", "").Trim();
                string username = obj.LogInfo.CUSER_CREATED.Replace("?", "").Trim();

                if (string.IsNullOrEmpty(username))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                //if (obj.LogItems == null || obj.LogItems.Count == 0)
                //{
                //    rst.Success = false;
                //    rst.Content = "模板项目不存在，保存失败";
                //    return rst;
                //}
                if (obj.OrderItems == null || obj.OrderItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工单不存在，保存失败";
                    return rst;
                }
                //if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.LogInfo.CTEMPLATE_ID).Any())
                //{
                //    rst.Success = false;
                //    rst.Content = "模板ID不存在，保存失败";
                //    return rst;
                //}
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工作中心ID不存在，保存失败";
                    return rst;
                }

                TBL_BD_PROCESS process = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(p => p.CID == obj.LogInfo.CPROCESS_ID).First();

                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                if (IsRepeat(obj.OrderItems))
                {
                    rst.Success = false;
                    rst.Content = "工单重复，保存失败";
                    return rst;
                }
                #endregion
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                List<TBL_SFC_WS_LOG> listLog = new List<TBL_SFC_WS_LOG>();
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();

                List<string> sqlList = new List<string>();
                foreach (var model in obj.OrderItems)
                {
                    try
                    {
                        CheckHasReportWork(model.CSCAN_BARCODE, obj.LogInfo.CPROCESS_ID,model.CUNIT,model.CWORK_NUMBER);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    TBL_MO moMolde = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == model.CSCAN_BARCODE).First();
                    if (moMolde == null)
                    {
                        rst.Success = false;
                        rst.Content = $"工单编号{model.CSCAN_BARCODE}在MES系统TBL_MO表不存在，保存失败";
                        return rst;
                    }
                    TBL_BD_ITEM moItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == moMolde.CITEM_ID).First();
                    if (moMolde.CITEM_ID == null || moItem == null)
                    {
                        rst.Success = false;
                        rst.Content = $"工单编号{model.CSCAN_BARCODE}对应的产品Id在MES系统TBL_BD_ITEM表不存在，保存失败";
                        return rst;
                    }
                    string level = "外层";//层数
                    if (moItem.CITEM_NO.IndexOf('-') > -1)
                    {
                        string[] arr = moItem.CITEM_NO.Split('-');
                        if (arr.Length > 1)
                        {
                            level = arr[1];
                        }
                    }
                    TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                    long wsLogId = 0;
                    wsLogId = addLog.CID;
                    addLog.CREMARK = obj.LogInfo.CREMARK;
                    addLog.CUSER_CREATED = username;
                    addLog.CDATETIME_CREATED = dt;
                    addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                    addLog.CWC_ID = obj.LogInfo.CWC_ID;
                    addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                    addLog.CSCAN_BARCODE = model.CSCAN_BARCODE;
                    addLog.CUSTOMER_CODE = moItem.CUSTOMER_CODE;//客户代码
                    addLog.CITEM_ID = moMolde.CITEM_ID;
                    addLog.CMO_LOT = moMolde.CMO_LOT;
                    addLog.CORDER_ID = moMolde.CID;
                    //addLog.CWORK_TYPE = obj.LogInfo.CWORK_TYPE;
                    addLog.CWORK_TYPE = 2;
                    addLog.CWORK_NUMBER = model.CWORK_NUMBER;//报工数量
                    addLog.CSTART_USER_NAME = username;
                    addLog.CSTART_TIME = dt;//开工时间
                    addLog.CSHIFT = shift;
                    addLog.CUNIT = model.CUNIT;//单位
                    addLog.CLEVEL = level;//层数
                    addLog.CIS_WIP = "N";
                    addLog.CIS_CHECK = "N";
                    addLog.CSTATUS = 0;

					addLog.BOARD_TYPE = obj.LogInfo.BOARD_TYPE;
					//一次报工
					addLog.CEND_USER_NAME = username;
                    addLog.CEND_TIME = dt;//完工时间
                    addLog.CIS_FINISH = "Y";//是否完工
                    listLog.Add(addLog);

                    sqlList.Add(GetSqlForInsertErpLotPassStation(moMolde, moItem, addLog, process.CPROCESS_NO, process.CPROCESS_NAME));

                    foreach (var item in obj.LogItems)
                    {
                        TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                        logItem.CWS_LOG_ID = wsLogId;
                        logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                        logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                        logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                        logItem.CSEQ = item.CSEQ;
                        logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                        logItem.CSTANDARD_VALUE_TYPE = 0;
                        logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                        logItem.CUNIT = item.CUNIT;
                        logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                        logItem.CSTANDARD_MAX_ALLOW = "Y";
                        logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                        logItem.CSTANDARD_MIN_ALLOW = "Y";
                        logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                        logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                        logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                        logItem.CRESULT = item.CRESULT;
                        logItem.CREMARK = item.CREMARK;
                        list.Add(logItem);
                    }
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(listLog).ExecuteCommand();
                        if (hadd != listLog.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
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

                    if (rst.Content == "保存成功")
                    {
                        if (sqlList.Count > 0)
                        {
                            string sql = string.Join(";", sqlList);
                            try
                            {
                                NDB.Ado.ExecuteCommand(sql);
                            }
                            catch (Exception ex)
                            {
                                Log.LogError($"批量报工，插入erp工单异常：{ex.Message}");
                                Log.LogError($"批量报工，插入erp工单异常sql：{sql}");
                            }
                        }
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
        /// 客户标准
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetStandard(string orderNo, string itemNo)
        {
            FunctionResult rst = new FunctionResult();
            //try
            //{
            //    //string localfilename = System.Environment.CurrentDirectory + "\\Files\\Excel\\BM-SOP-QE-54  0040最后出货检查标准.xls";
            //    DataTable data = new DataTable();
            //    string content = "";
            //    TBL_BD_ITEM model = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == itemNo).First();
            //    if (model != null)
            //    {
            //        VW_SFC_WS_CUSTOMER_STANDARD datas = DBProvider.MainDB.Queryable<VW_SFC_WS_CUSTOMER_STANDARD>().Where(a => a.CustomerID == model.CUSTOMER_CODE).First();
            //        if (datas != null)
            //        {
            //            content = datas.Require;

            //            string ftpRemotePath = @"/QACustomerRequire/" + model.CUSTOMER_CODE + "/";
            //            FTPHelper ftpClient = new FTPHelper("192.168.0.188", ftpRemotePath, "ZR_001", "LOL123");//连接FTP服务器

            //            List<string> listFile = ftpClient.GetFileDirctoryList(1, false, "");
            //            foreach (var item in listFile)
            //            {
            //                //string localfilename = item;
            //                string localfilename = System.Environment.CurrentDirectory + "\\Files\\Excel\\" + item;
            //                ftpClient.Download(localfilename, item);//下载FTP文件

            //                data = ExcelHelper.ExcelToTable(localfilename, "FQC");
            //            }
            //        }
            //    }
            //    rst.Datas = new { TEXT = content, TABLE = data };
            //}
            //catch (Exception ex)
            //{
            //    rst.Success = false;
            //    rst.Content = ex.Message;
            //}
            return rst;
        }
        /// <summary>
        /// 新增生产记录（重复提交）
        /// </summary>
        [HttpPost]
        public FunctionResult AddDatas(TBL_SFC_WS_LOG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                #region 数据验证
                if (string.IsNullOrEmpty(obj.CUSER_CREATED))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (obj.CWORK_NUMBER <= 0)
                {
                    rst.Success = false;
                    rst.Content = "报工数量必须大于0，保存失败";
                    return rst;
                }
                TBL_SFC_WS_LOG log = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG>().Where(x => x.CID == obj.CID).First();
                if (log == null)
                {
                    rst.Success = false;
                    rst.Content = $"CID{obj.CID}不存在，保存失败";
                    return rst;
                }
                #endregion
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                long wsLogId = 0;
                wsLogId = addLog.CID;
                addLog.CREMARK = log.CREMARK;
                addLog.CUSER_CREATED = log.CUSER_CREATED;
                addLog.CDATETIME_CREATED = dt;
                addLog.CTEMPLATE_ID = log.CTEMPLATE_ID;
                addLog.CWC_ID = log.CWC_ID;
                addLog.CPROCESS_ID = log.CPROCESS_ID;
                addLog.CSCAN_BARCODE = log.CSCAN_BARCODE;
                addLog.CUSTOMER_CODE = log.CUSTOMER_CODE;//客户代码
                addLog.CITEM_ID = log.CITEM_ID;
                addLog.CMO_LOT = log.CMO_LOT;
                addLog.CORDER_ID = log.CORDER_ID;
                addLog.CWORK_TYPE = log.CWORK_TYPE;
                addLog.CWORK_NUMBER = obj.CWORK_NUMBER;//报工数量
                addLog.CSTART_USER_NAME = obj.CUSER_CREATED;
                addLog.CSTART_TIME = dt;//开工时间
                addLog.CSHIFT = shift;
                addLog.CUNIT = log.CUNIT;//单位
                addLog.CLEVEL = log.CLEVEL;//层数
                addLog.CIS_WIP = "N";
                addLog.CIS_CHECK = "N";
                addLog.CSTATUS = 0;
                //一次报工
                addLog.CEND_USER_NAME = obj.CUSER_CREATED;
                addLog.CEND_TIME = dt;//完工时间
                addLog.CIS_FINISH = "Y";//是否完工
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                List<TBL_SFC_WS_LOG_ITEM> logItems = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM>().Where(x => x.CWS_LOG_ID == obj.CID).ToList();
                foreach (var item in logItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = wsLogId;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(addLog).ExecuteCommand();
                        if (hadd != 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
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
        /// 生产记录新增
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddLog(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                #region 数据验证
                if (string.IsNullOrEmpty(obj.LogInfo.CSTART_USER_NAME))
                {
                    rst.Success = false;
                    rst.Content = $"报工人员不能为空";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == obj.LogInfo.CSTART_USER_NAME).Any())
                {
                    rst.Success = false;
                    rst.Content = $"报工人员需输入员工工号";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.LogInfo.CTEMPLATE_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID == obj.LogInfo.CWC_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工作中心ID不存在，保存失败";
                    return rst;
                }
                if (!DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.LogInfo.CPROCESS_ID).Any())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                TBL_MO moMolde = DBProvider.MainDB.Queryable<TBL_MO>().With(SqlWith.NoLock).Where(x => x.CORDER_NO == obj.LogInfo.CSCAN_BARCODE || x.CMO_LOT == obj.LogInfo.CSCAN_BARCODE).First();
                if (moMolde == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号不存在，保存失败";
                    return rst;
                }
                TBL_BD_ITEM moItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().With(SqlWith.NoLock).Where(x => x.CID == moMolde.CITEM_ID).First();
                if (moMolde.CITEM_ID == null || moItem == null)
                {
                    rst.Success = false;
                    rst.Content = "工单编号绑定的产品型号不存在，保存失败";
                    return rst;
                }
                if (obj.LogInfo.CWORK_NUMBER <= 0)
                {
                    rst.Success = false;
                    rst.Content = "报工数量必须大于0，保存失败";
                    return rst;
                }
                #endregion
                DateTime dt = DateTime.Now;
                string level = "外层";//层数
                if (moItem.CITEM_NO.IndexOf('-') > -1)
                {
                    string[] arr = moItem.CITEM_NO.Split('-');
                    if (arr.Length > 1)
                    {
                        level = arr[1];
                    }
                }
                int firstCommitTimespan = 0;//一次报工自动补全时间差（min）
                TBL_SFC_WS_TEMPLATE_CONFIG modelConfig = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>()
                    .Where(x => x.CSTATE == "A" && x.CTEMPLATE_ID == obj.LogInfo.CTEMPLATE_ID).First();
                if (modelConfig != null)
                {
                    firstCommitTimespan = modelConfig.CFIRST_COMMIT_TIMESPAN ?? 0;
                }
                long wsLogId = 0;
                TBL_SFC_WS_LOG addLog = new TBL_SFC_WS_LOG();
                wsLogId = addLog.CID;
                addLog.CREMARK = obj.LogInfo.CREMARK;
                addLog.CUSER_CREATED = obj.LogInfo.CSTART_USER_NAME;
                addLog.CDATETIME_CREATED = dt;
                addLog.CTEMPLATE_ID = obj.LogInfo.CTEMPLATE_ID;
                addLog.CWC_ID = obj.LogInfo.CWC_ID;
                addLog.CPROCESS_ID = obj.LogInfo.CPROCESS_ID;
                addLog.CSCAN_BARCODE = obj.LogInfo.CSCAN_BARCODE;
                addLog.CITEM_ID = moMolde.CITEM_ID;
                addLog.CITEM_NO = moItem.CITEM_NO;
                addLog.CMO_LOT = moMolde.CMO_LOT;
                addLog.CORDER_ID = moMolde.CID;
                //addLog.CCUST_ORDER = moMolde.CCUST_ORDER;
                addLog.CUSTOMER_CODE = moItem.CUSTOMER_CODE;//客户代码
                addLog.CWORK_TYPE = 4;//通过历史记录新增的生产记录
                addLog.CWORK_NUMBER = obj.LogInfo.CWORK_NUMBER;//报工数量
                addLog.CNG_NUMBER = obj.LogInfo.CNG_NUMBER ?? 0;//不良数量
                addLog.CSCRAP_NUMBER = obj.LogInfo.CSCRAP_NUMBER ?? 0;//报废数量
                addLog.CSTART_USER_NAME = obj.LogInfo.CSTART_USER_NAME;
                addLog.CSTART_TIME = dt;//开工时间
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                addLog.CSHIFT = shift;
                addLog.CUNIT = obj.LogInfo.CUNIT;//单位
                addLog.CLEVEL = level;//层数
                addLog.CIS_WIP = "N";
                addLog.CIS_CHECK = "N";
                addLog.CSTATUS = 0;
                addLog.CEND_USER_NAME = obj.LogInfo.CSTART_USER_NAME;
                addLog.CEND_TIME = dt.AddMinutes(firstCommitTimespan);//完工时间
                addLog.CIS_FINISH = "Y";//是否完工
                List<TBL_SFC_WS_LOG_ITEM> list = new List<TBL_SFC_WS_LOG_ITEM>();
                foreach (var item in obj.LogItems)
                {
                    TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                    logItem.CWS_LOG_ID = wsLogId;
                    logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logItem.CSEQ = item.CSEQ;
                    logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                    logItem.CSTANDARD_VALUE_TYPE = 0;
                    logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                    logItem.CUNIT = item.CUNIT;
                    logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                    logItem.CSTANDARD_MAX_ALLOW = "Y";
                    logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                    logItem.CSTANDARD_MIN_ALLOW = "Y";
                    logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                    logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                    logItem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logItem.CRESULT = item.CRESULT;
                    logItem.CREMARK = item.CREMARK;
                    list.Add(logItem);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        if (addLog != null && !string.IsNullOrEmpty(addLog.CSCAN_BARCODE))
                        {
                            var hadd = NDB.Insertable<TBL_SFC_WS_LOG>(addLog).ExecuteCommand();
                            if (hadd != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "生产记录主表新增失败，已回滚！";
                                return rst;
                            }
                        }
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(list).ExecuteCommand();
                        if (dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
                            return rst;
                        }
                        //生产记录图片
                        //if (obj.LogImages != null && obj.LogImages.Count > 0)
                        //{
                        //    foreach (var item in obj.LogImages)
                        //    {
                        //        item.CWS_LOG_ID = wsLogId;
                        //    }
                        //    NDB.Insertable<TBL_SFC_WS_IMAGE>(obj.LogImages).ExecuteCommand();
                        //}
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
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public static bool IsRepeat(List<TBL_SFC_WS_LOG> array)
        {
            for (int i = 0; i < array.Count; i++)
            {
                for (int j = 0; j < array.Count; j++)
                {
                    if (j <= i)
                    {
                        continue;
                    }
                    if (array[i].CSCAN_BARCODE == array[j].CSCAN_BARCODE)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        private string SerializeJSON<T>(T data)
        {
            IsoDateTimeConverter timeConverter = new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" };
            return JsonConvert.SerializeObject(data, Formatting.Indented, timeConverter);
            //return Newtonsoft.Json.JsonConvert.SerializeObject(data);
        }

    }
}
