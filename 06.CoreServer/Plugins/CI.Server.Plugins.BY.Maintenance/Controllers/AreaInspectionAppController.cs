using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Plugins.BY.Maintenance.DTO;
using CI.Server.Plugins.BY.Maintenance.Models;
using CI.Server.Plugins.BY.Maintenance.Tools;
using CI.Server.Plugins.TPM.PointInspection;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaInspectionAppController : BaseRepository<TBL_EAM_AREA>
    {
        public AreaInspectionAppController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取工作中心点检模板包含频次信息
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult GetWcTempFreq(GETWCTASKINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        List<GETWCTEMPFREQ_RST> rstdata = new List<GETWCTEMPFREQ_RST>();
                        var tempinfo = NDB.Queryable<TBL_BD_WC>()
                            .LeftJoin<TBL_EAM_EM_BY_TEMP_WC_LINK>((a, b) => a.CID == b.CWC_ID)
                            .LeftJoin<TBL_EAM_EM_TEMPLATE>((a, b, c) => b.CTEMP_ID == c.CID)
                            .Where((a, b, c) => a.CWC_NO == obj.CWC_NO && c.CID!=0)
                            .Select((a, b, c) => new GETWCTEMPFREQ_RST
                            {
                                CWC_ID = a.CID,
                                CWC_STATE = a.CSTATE,
                                CWC_NO = a.CWC_NO,
                                CWC_NAME = a.CWC_NAME,
                                CLINK_ID = SqlFunc.IsNull(b.CID, CommonConstants.AbnormalValue),
                                CTEMP_ID = c.CID,
                                CTEMP_NO = c.CTEMP_NO,
                                CTEMP_NAME = c.CTEMP_NAME
                            }).ToList();
                        if (tempinfo.Count < 1)
                        {
                            rst.Success = false;
                            rst.Content = $"工作中心编号{obj.CWC_NO}不存在！";
                            return rst;
                        }
                        else
                        {
                            if (tempinfo[0].CWC_STATE == "D")
                            {
                                rst.Success = false;
                                rst.Content = $"工作中心【({tempinfo[0].CWC_NO}){tempinfo[0].CWC_NAME}】已被禁用！";
                                return rst;
                            }
                            else
                            {
                                //if (tempinfo[0].CLINK_ID == CI.Base.CommonConstants.AbnormalValue)
                                if (tempinfo.Any(x => x.CLINK_ID == CommonConstants.AbnormalValue))
                                {
                                    rst.Success = false;
                                    rst.Content = $"工作中心【({tempinfo[0].CWC_NO}){tempinfo[0].CWC_NAME}】未绑定任何点检模板！";
                                    return rst;
                                }
                                else
                                {

                                    foreach (var item1 in tempinfo)
                                    {
                                        var items = NDB.Queryable<TBL_EAM_EM_TEMPLATE_ITEMS>().Where(x => x.CTEMP_ID == item1.CTEMP_ID)
                                    .GroupBy(x => x.CITEM_FREQ)
                                    .OrderBy(x => x.CITEM_FREQ)
                                    .Select(x => new GETWCTEMPFREQ_RST.CFREQTIME
                                    {
                                        CITEM_FREQ = x.CITEM_FREQ,
                                        CFREQ_TIMES = "",
                                        STATUS_ZH = "已检"
                                    })
                                    .ToList();
                                        if (items.Count < 1)
                                        {
                                            rst.Success = false;
                                            rst.Content = $"模板【({item1.CTEMP_NO}){item1.CTEMP_NAME}】未配置任何点检项目";
                                            return rst;
                                        }
                                        else
                                        {
                                            List<GETWCTEMPFREQ_RST.CFREQTIME> NotWaitTimes = new List<GETWCTEMPFREQ_RST.CFREQTIME>();
                                            //查询任务频次对应的开始结束时间
                                            foreach (var item in items)
                                            {
                                                DateTime inspecttime = DateTime.Now;
                                                var freqtimestart = NDB.Ado.GetDataTable($"select  [dbo].FN_PM_GETFREQTIME(GETDATE(),'{item.CITEM_FREQ}','S') 'CTIME'");
                                                var freqtimeend = NDB.Ado.GetDataTable($"select  [dbo].FN_PM_GETFREQTIME(GETDATE(),'{item.CITEM_FREQ}','E') 'CTIME'");
                                                DateTime freqtimeS = (DateTime)freqtimestart.Rows[0]["CTIME"];
                                                DateTime freqtimeE = (DateTime)freqtimeend.Rows[0]["CTIME"];
                                                var freqhourqu = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR]('{item.CITEM_FREQ}',GETDATE()) 'FREQ_HOUR'");
                                                int freqhour = (int)freqhourqu.Rows[0]["FREQ_HOUR"];
                                                int freqalltimes = (int)((freqtimeE - freqtimeS).TotalHours / freqhour);
                                                for (int i = 0; i < freqalltimes; i++)
                                                {
                                                    DateTime timesstart = freqtimeS.AddHours(i * freqhour);
                                                    DateTime timesend = freqtimeS.AddHours((i + 1) * freqhour);
                                                    if (timesstart <= inspecttime && inspecttime <= timesend)
                                                    {
                                                        //item.CFREQ_TIMES = string.Format(item.TempInfo.CTASK_TAG, i + 1);
                                                        if (item.CITEM_FREQ.Contains("次/月") && item.CITEM_FREQ != "1次/月")
                                                        {
                                                            item.CFREQ_TIMES = $"{item.CITEM_FREQ}->最新任务";
                                                        }
                                                        else
                                                        {
                                                            item.CFREQ_TIMES = $"{item.CITEM_FREQ}->第{i + 1}次";
                                                        }
                                                        break;
                                                    }
                                                }
                                                var checkfreqexist = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                                                    .Where(x => (x.CTASK_STATUS == 0) && x.CWC_ID == item1.CWC_ID && x.CTEMP_NO == item1.CTEMP_NO && x.CTASK_TAG == item.CFREQ_TIMES)
                                                    .Any();
                                                var data = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                                                    .Where(x => (x.CTASK_STATUS == 1 || x.CTASK_STATUS == 3 || x.CTASK_STATUS == 4) && x.CWC_ID == item1.CWC_ID && x.CTEMP_NO == item1.CTEMP_NO
                                                    && x.CTASK_TAG == item.CFREQ_TIMES
                                                    // && x.CCHECK_STATUS == 0 
                                                    )
                                                    .OrderBy(x => x.CTASK_STAND_TIME_S, OrderByType.Desc).First();

                                                if (checkfreqexist != true)
                                                {
                                                    if (data != null)
                                                    {
                                                        // 1次/周的任务，只要任务结束时间大于当前时间，就可以重检
                                                        // 其他频次的任务，只有当任务没有审批，且结束时间大于当前时间，才可重检
                                                        // 2025-2-24 物化室点检要求
                                                        if (data.CTASK_STAND_TIME_E > DateTime.Now)
                                                        {
                                                            if (data.CTASK_TAG.Contains("次/周"))
                                                            {
                                                                NotWaitTimes.Add(item);
                                                            }
                                                            else
                                                            {
                                                                if (data.CCHECK_STATUS == 0)
                                                                {
                                                                    NotWaitTimes.Add(item);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            item1.CFREQS = NotWaitTimes;
                                            rstdata.Add(item1);
                                        }

                                    }
                                    rst.Datas = rstdata;
                                    rst.Success = true;
                                    rst.Content = "工作中心模板获取成功，请选择频次！";
                                }
                            }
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
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpGet]
        public FunctionResult GetTaskTempItems(string hids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(hids))
                {
                    rst.Success = false;
                    rst.Content = "请选择需要执行的任务！";
                    return rst;
                }
                string[] arr = hids.Split(',');
                List<WC_TEMP_IFO_RESPONSE> rstdatas = new List<WC_TEMP_IFO_RESPONSE>();

                List<VM_EAP_CURRENT_DATA> dataList = new List<VM_EAP_CURRENT_DATA>();

                bool needGetEapData = false;


                using (var db = DBProvider.MainDB)
                {
                    foreach (var item in arr)
                    {
                        long id = Convert.ToInt64(item);
                        TBL_EAM_EM_BY_INSPECTION_H tasks = db.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().Where(x => x.CID == id).First();

                        //去掉只显示未超时，x.CTASK_STATUS == 0 &&


                        if (tasks != null)
                        {
                            List<TBL_EAM_EM_BY_INSPECTION_D> taskitems = db.Queryable<TBL_EAM_EM_BY_INSPECTION_D>()
                                .Where(x => x.CHID == id).OrderBy(x => x.CSEQ).ToList();
                            foreach (var item1 in taskitems)
                            {
                                if (item1.CITEM_TAG.StartsWith("PLC-"))
                                {
                                    needGetEapData = true;
                                }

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
                            WC_TEMP_IFO_RESPONSE model = new WC_TEMP_IFO_RESPONSE();
                            model.TempInfo = tasks;
                            model.ItemsInfo = taskitems;
                            rstdatas.Add(model);
                        }
                    }

                    if (needGetEapData)
                    {
                        // 从EAP获取测点数采数据
                        dataList = GetEapCurrentDataList(long.Parse(arr[0]), db);
                    }
                }
                if (rstdatas == null || rstdatas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"任务ID:{hids}";
                    return rst;
                }

                // 初始化eap数据
                DateTime now = DateTime.Now.AddMinutes(-15);
                string tagName = "";
                if (needGetEapData)
                {
                    foreach (var data in rstdatas)
                    {
                        foreach (var item in data.ItemsInfo)
                        {
                            if (item.CITEM_TAG.StartsWith("PLC-"))
                            {
                                tagName = item.CITEM_TAG.Split("-")[1];
                                var eapData = dataList.Find(p => p.CTAG_NAME.Equals(tagName) && p.CDT >= now);

                                if (eapData != null)
                                {
                                    item.CDEFAULT_VALUE = eapData.CVALUE.ToString();
                                }
                                else
                                {
                                    item.CDEFAULT_VALUE = "";
                                }
                            }

                        }
                    }
                }
                rst.Datas = rstdatas;
                rst.Success = true;
                rst.Content = $"成功获取{rstdatas.Count}个待执行任务详细！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        private List<VM_EAP_CURRENT_DATA> GetEapCurrentDataList(long inspectId, SqlSugarClient db)
        {
            string sql = $"SELECT b.CWC_NO FROM TBL_EAM_EM_BY_INSPECTION_H a INNER JOIN dbo.TBL_BD_WC b ON a.CWC_ID=b.CID where a.CID={inspectId}";

            DataTable dt = db.Ado.GetDataTable(sql);
            List<VM_EAP_CURRENT_DATA> dataList = new List<VM_EAP_CURRENT_DATA>();
            if (dt == null || dt.Rows.Count == 0)
            {
                return dataList;
            }

            string deviceNo = dt.Rows[0][0].ToString();

            sql = $"select * from VM_EAP_CURRENT_DATA where CDEVICE_NO='{deviceNo}'";

            dataList = db.SqlQueryable<VM_EAP_CURRENT_DATA>(sql).ToList();
            return dataList;
        }
        /// <summary>
        /// 根据任务ID获取任务详细
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult GetTaskItems(GETTASKITEMS obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        if (obj.CHIDS.Count < 1)
                        {
                            rst.Success = false;
                            rst.Content = "请选择需要执行的保养任务！";
                            return rst;
                        }
                        string strHIDS = obj.CHIDS[0].ToString();
                        for (int i = 1; i < obj.CHIDS.Count; i++)
                        {

                            strHIDS = strHIDS + "," + obj.CHIDS[i].ToString();
                        }
                        List<WC_TEMP_IFO_RESPONSE> rstdatas = new List<WC_TEMP_IFO_RESPONSE>();
                        for (int i = 0; i < obj.CHIDS.Count; i++)
                        {
                            TBL_EAM_EM_BY_INSPECTION_H tasks = db.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().Where(x => x.CTASK_STATUS == 0 && x.CID == obj.CHIDS[i]).First();

                            var wc = db.Queryable<TBL_BD_WC>().First(x => x.CID == tasks.CWC_ID);
                            if (wc == null)
                            {
                                rst.Success = false;
                                rst.Content = "找不到该任务的设备！";
                                return rst;
                            }
                            if (tasks != null)
                            {
                                List<TBL_EAM_EM_BY_INSPECTION_D> taskitems = db.Queryable<TBL_EAM_EM_BY_INSPECTION_D>().Where(x => x.CHID == tasks.CID).OrderBy(x => x.CSEQ).ToList();

                                var param_scripts = db.Queryable<TBL_MI_PARAM_SCRIPT_LINK, TBL_MI_PARAM, TBL_MI_SCRIPT>((a, b, c) => new object[] 
                                { 
                                    JoinType.Inner, a.CPARAM_ID == b.CID, 
                                    JoinType.Inner, a.CSCRIPT_ID == c.CID 
                                }).Where((a, b, c) => b.CTYPE == 2)
                                  .Select((a, b, c) => new 
                                  { 
                                      b.CPARAM_CODE, 
                                      c.CSCRIPT, 
                                      c.CDB_TYPE 
                                  }).ToList();

                                foreach (var item in taskitems)
                                {
                                    if (item.CDEFAULT_VALUE.Contains("$"))
                                    {
                                        string[] arr = item.CDEFAULT_VALUE.Split('$');
                                        if (arr.Length > 1)
                                        {
                                            var code = arr[1];
                                            var param_script = param_scripts.FirstOrDefault(x => x.CPARAM_CODE == arr[1]);
                                            var script = param_script.CSCRIPT;
                                            script = script.Replace("CWC_NO", wc.CWC_NO);
                                            var defaultData = db.Ado.GetDataTable(script);
                                            item.CDEFAULT_VALUE = defaultData.Rows[0][code].ToString();
                                        }
                                        else
                                        {
                                            item.CDEFAULT_VALUE = "";
                                        }
                                    }
                                }
                                rstdatas.Add(new WC_TEMP_IFO_RESPONSE() { TempInfo = tasks, ItemsInfo = taskitems });
                            }
                        }
                        if (rstdatas == null || rstdatas.Count == 0)
                        {
                            rst.Success = false;
                            rst.Content = $"获取任务详细失败！任务ID:{strHIDS}";
                            return rst;
                        }
                        rst.Datas = rstdatas;
                        rst.Success = true;
                        rst.Content = $"成功获取{rstdatas.Count}个待执行任务详细！";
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
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取工作中心待执行任务信息
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult GetWcTaskInfo(GETWCTASKINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    GETWCTASKINFO_RST rstdata = new GETWCTASKINFO_RST();
                    var tempinfo = db.Queryable<TBL_BD_WC>()
                        .LeftJoin<TBL_EAM_EM_BY_TEMP_WC_LINK>((a, b) => a.CID == b.CWC_ID)
                        .LeftJoin<TBL_EAM_EM_TEMPLATE>((a, b, c) => b.CTEMP_ID == c.CID)
                        .Where((a, b, c) => a.CWC_NO == obj.CWC_NO)
                        .Select((a, b, c) => new GETWCTASKINFO_RST
                        {
                            CWC_ID = a.CID,
                            CWC_STATE = a.CSTATE,
                            CWC_NO = a.CWC_NO,
                            CWC_NAME = a.CWC_NAME,
                            CLINK_ID = SqlFunc.IsNull(b.CID, CommonConstants.AbnormalValue),
                            CTEMP_ID = c.CID,
                            CTEMP_NO = c.CTEMP_NO,
                            CTEMP_NAME = c.CTEMP_NAME
                        }).ToList();
                    if (tempinfo.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = $"工作中心编号{obj.CWC_NO}不存在！";
                        return rst;
                    }
                    else
                    {
                        rstdata = tempinfo[0];
                        rst.Datas = rstdata;

                        if (tempinfo[0].CWC_STATE == "D")
                        {
                            rst.Success = false;
                            rst.Content = $"工作中心【({tempinfo[0].CWC_NO}){tempinfo[0].CWC_NAME}】已被禁用！";
                            return rst;
                        }
                        else
                        {
                            if (tempinfo[0].CLINK_ID == CommonConstants.AbnormalValue)
                            {
                                rst.Success = false;
                                rst.Content = $"工作中心【({tempinfo[0].CWC_NO}){tempinfo[0].CWC_NAME}】未绑定任何点检模板！";
                                return rst;
                            }
                            else
                            {
                                var tasks = db.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                                    .Where(x => x.CTASK_STATUS == 0 && x.CWC_ID == tempinfo[0].CWC_ID && x.CTASK_STAND_TIME_S < DateTime.Now)
                                    .ToList();
                                if (tasks.Count < 0)
                                {
                                    rst.Success = true;
                                    rst.Content = $"暂无待执行任务！";
                                    return rst;
                                }
                                List<TBL_EAM_EM_BY_INSPECTION_H> list = new List<TBL_EAM_EM_BY_INSPECTION_H>();
                                var temps = tasks.Select(x => x.CTEMP_ID).Distinct().ToList();

                                //foreach (var item in temps)
                                //{
                                //    var tags = tasks.Where(x => x.CTEMP_ID == item).Select(x => x.CTASK_TAG).Distinct().ToList();
                                //    List<string> taglist = new List<string>();
                                //    foreach (var item1 in tags)
                                //    {
                                //        string[] sArray = Regex.Split(item1, "->", RegexOptions.IgnoreCase);
                                //        taglist.Add(sArray[0]);
                                //    }
                                //    foreach (var item2 in taglist)
                                //    {
                                //        var data1 = tasks.Where(x => x.CTEMP_ID == item && x.CTASK_TAG.Contains(item2)).OrderBy(x => x.CTASK_STAND_TIME_S).FirstOrDefault();
                                //        list.Add(data1);
                                //    }
                                //}

                                list.AddRange(tasks);
                                var toolser = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                                var taskstatus = toolser.GetTaskStatusList();
                                foreach (var item in list)
                                {
                                    item.CTASK_STATUS_ZH = toolser.GetTaskStatusZH(item.CTASK_STATUS);
                                    item.CTEMPLATE_TYPE = db.Queryable<TBL_EAM_EM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == item.CTEMP_NO).Select(x => x.CTEMPLATE_TYPE).First();
                                }
                                rstdata.CTASKS = list;
                                rst.Success = true;
                                rst.Content = $"成功获取{list.Count}个待执行任务！";
                                return rst;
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
        /// 点检提交接口
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult InspectionCommit(List<WC_TEMP_IFO_RESPONSE> obj)
        {
            FunctionResult rst = new FunctionResult();

            try
            {
                using (var NDB = DBProvider.MainDB)
                {

                    NDB.BeginTran();
                    try
                    {
                        rst = SaveInspectRecord(obj, 1, NDB);

                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = "点检提交成功！";

                        //return rst;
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
		/// 保存点检记录
		/// </summary>
		/// <param name="obj"></param>
		/// <param name="mode">1：正常点检 2：补录</param>
		/// <param name="NDB"></param>
		/// <returns></returns>
		private FunctionResult SaveInspectRecord(List<WC_TEMP_IFO_RESPONSE> obj, int mode, SqlSugarClient NDB)
        {
            string tempVersion = "";
            int needPzConfirm = 0;
            int reportShowKind = 1;

            FunctionResult rst = new FunctionResult();
            List<TBL_EAM_EM_BY_EXTEND> extends = new List<TBL_EAM_EM_BY_EXTEND>();

            foreach (var item in obj)
            {
                extends = new List<TBL_EAM_EM_BY_EXTEND>();
                var tempInfo = NDB.Queryable<TBL_EAM_EM_TEMPLATE>().Where(p => p.CTEMP_NO == item.TempInfo.CTEMP_NO).First();

                if (tempInfo != null)
                {
                    tempVersion = tempInfo.CTEMP_VERSION;
                    needPzConfirm = tempInfo.CNEED_PZ_CONFIRM;
                    reportShowKind = tempInfo.CREPORT_SHOW_KIND;
                }

                if (item.TempInfo.CTASK_TYPE == "主动任务")
                {
                    //主动任务说明任务信息不存在，处理任务ID后直接插入数据库即可
                    //1.处理任务ID
                    //查询任务频次对应的开始结束时间
                    DateTime inspecttime = DateTime.Now;
                    var freqtimestart = NDB.Ado.GetDataTable($"select  [dbo].FN_PM_GETFREQTIME(GETDATE(),'{item.ItemsInfo[0].CITEM_FREQ}','S') 'CTIME'");
                    var freqtimeend = NDB.Ado.GetDataTable($"select  [dbo].FN_PM_GETFREQTIME(GETDATE(),'{item.ItemsInfo[0].CITEM_FREQ}','E') 'CTIME'");
                    DateTime freqtimeS = (DateTime)freqtimestart.Rows[0]["CTIME"];
                    DateTime freqtimeE = (DateTime)freqtimeend.Rows[0]["CTIME"];
                    var freqhourqu = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR]('{item.ItemsInfo[0].CITEM_FREQ}',GETDATE()) 'FREQ_HOUR'");
                    int freqhour = (int)freqhourqu.Rows[0]["FREQ_HOUR"];
                    int freqalltimes = (int)((freqtimeE - freqtimeS).TotalHours / freqhour);
                    for (int i = 0; i < freqalltimes; i++)
                    {
                        DateTime timesstart = freqtimeS.AddHours(i * freqhour);
                        DateTime timesend = freqtimeS.AddHours((i + 1) * freqhour);
                        if (timesstart <= inspecttime && inspecttime <= timesend)
                        {
                            item.TempInfo.CTASK_TAG = string.Format(item.TempInfo.CTASK_TAG, i + 1);
                            item.TempInfo.CTASK_STAND_TIME_S = timesstart;
                            item.TempInfo.CTASK_STAND_TIME_E = timesend;
                            var firstact = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                                .Where(x => x.CTASK_STAND_TIME_S == item.TempInfo.CTASK_STAND_TIME_S
                                && x.CTASK_STAND_TIME_E == item.TempInfo.CTASK_STAND_TIME_E
                                && x.CTASK_TAG == item.TempInfo.CTASK_TAG
                                && x.CTEMP_NO == item.TempInfo.CTEMP_NO && x.CWC_ID == item.TempInfo.CWC_ID
                                ).OrderBy(x => x.CDATETIME_CREATED).First();
                            if (firstact != null)
                            {//说明有相同时间段的任务，直接将baseid赋值为第一个任务
                                item.TempInfo.CBASE_TASK_NO = firstact.CTASK_NO;
                            }
                            break;
                        }
                    }
                    //2.插入数据库
                    item.TempInfo.CINSPECTION_TIME = inspecttime;
                    item.TempInfo.CUSER_MODIFIED = CurrentUserName;
                    item.TempInfo.CEMPOLYEE_NO = CurrentUserName;
                    item.TempInfo.CTASK_CREATED_TIME = DateTime.Now;
                    item.TempInfo.CINSTANCE_ID = tempVersion;// 文件版本号

                    item.TempInfo.CNEED_PZ_CONFIRM = needPzConfirm;
                    item.TempInfo.CREPORT_SHOW_KIND = reportShowKind;

                    item.TempInfo.CTASK_STATUS = 1;
                    if (mode == 2)
                    {
                        // 补录点检记录，点检时间等于任务开始时间
                        item.TempInfo.CINSPECTION_TIME = item.TempInfo.CTASK_STAND_TIME_S;
                        item.TempInfo.CTASK_STATUS = 4;
                    }

                    var tempins = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_H>(item.TempInfo).ExecuteCommand();
                    if (tempins != 1)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = "主动任务新增失败，操作已回滚，请刷新点检任务重新点检！";
                        return rst;
                    }
                    var itemins = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_D>(item.ItemsInfo).ExecuteCommand();
                    if (itemins != item.ItemsInfo.Count)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = "主动任务项目新增失败，操作已回滚，请刷新点检任务重新点检！";
                        return rst;
                    }
                    if (item.FileInfo.Count > 0)
                    {
                        var imgins = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_FILE_MAP>(item.FileInfo).ExecuteCommand();
                        if (imgins != item.FileInfo.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "主动任务项目图片新增失败，操作已回滚，请刷新点检任务重新点检！";
                            return rst;
                        }
                    }
                }
                else
                {
                    //不是主动任务说明任务在数据库中已存在，判断一下数据库中任务的执行结果，如果是未执行的则修改其状态
                    var itemdb = NDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().Where(x => x.CTASK_NO == item.TempInfo.CTASK_NO).First();
                    if (itemdb == null)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = "提交的任务中已有任务不存在！请刷新后重新查看点检任务！";
                        return rst;
                    }
                    else
                    {

                        itemdb.CUSER_MODIFIED = CurrentUserName;
                        itemdb.CDATETIME_MODIFIED = DateTime.Now;
                        itemdb.CRESULT = item.TempInfo.CRESULT;
                        itemdb.CEMPOLYEE_NO = item.TempInfo.CEMPOLYEE_NO;
                        itemdb.CEMPOLYEE_NAME = item.TempInfo.CEMPOLYEE_NAME;
                        itemdb.CINSPECTION_TIME = DateTime.Now;
                        itemdb.CINSTANCE_ID = tempVersion;
                        itemdb.CTASK_STATUS = 1;
                        if (mode == 2)
                        {
                            // 补录点检记录，点检时间等于任务开始时间
                            itemdb.CINSPECTION_TIME = itemdb.CTASK_STAND_TIME_S;
                            itemdb.CTASK_STATUS = 4;
                        }
                        foreach (var item1 in item.ItemsInfo)
                        {
                            TBL_EAM_EM_BY_EXTEND ed = new TBL_EAM_EM_BY_EXTEND();
                            ed.CID = YitIdHelper.NextId();
                            ed.D_CID = item1.CID;
                            ed.CABNORMITY=item1.EXCEPTION;
                            ed.CSPARE_PART_SWAP = item1.CCHANGE_PART;
                            ed.PART_MODEL = item1.CACCESSORY_MODEL;
                            extends.Add(ed);
                        }

                        var updtemp = NDB.Updateable(itemdb).ExecuteCommand();
                        if (updtemp < 1)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "任务状态修改失败，操作已回滚，请刷新点检任务重新点检！";
                            return rst;
                        }
                        var upditems = NDB.Updateable<TBL_EAM_EM_BY_INSPECTION_D>(item.ItemsInfo).ExecuteCommand();
                        if (upditems != item.ItemsInfo.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "任务项目修改失败，操作已回滚，请刷新点检任务重新点检！";
                            return rst;
                        }
                        if (item.FileInfo.Count > 0)
                        {
                            var imgins = NDB.Insertable<TBL_EAM_EM_BY_INSPECTION_FILE_MAP>(item.FileInfo).ExecuteCommand();
                            if (imgins != item.FileInfo.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "任务项目图片保存失败，操作已回滚，请刷新点检任务重新点检！";
                                return rst;
                            }
                        }
                        if (extends.Count>0)
                        {
                            var imgins = NDB.Insertable<TBL_EAM_EM_BY_EXTEND>(extends).ExecuteCommand();
                            if (imgins<0)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "任务项目扩展信息保存失败，操作已回滚，请刷新点检任务重新点检！";
                                return rst;
                            }
                        }                      
                    }
                }
            }
            return rst;
        }
        [HttpPost]
        public FunctionResult UpdateTaskByCID(UpdateTaskDTO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var data = db.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().Where(n => n.CID == obj.CID).First();
                    if (data != null)
                    {
                        DateTime startOfDay = obj.Times.Date;  // 自动设置时间为 00:00:00
                        DateTime endOfDay = obj.Times.Date.AddDays(1).AddSeconds(-1);  // 23:59:59
                        data.CTASK_STAND_TIME_S = startOfDay;
                        data.CTASK_STAND_TIME_E = endOfDay;
                        var update = db.Updateable<TBL_EAM_EM_BY_INSPECTION_H>(data).ExecuteCommand();
                        if (update>0)
                        {
                            rst.Success = true;
                            rst.Content = "时间修改成功";
                            return rst;
                        }
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = "不存在该任务!请刷新重试";
                        return rst;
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

        public class GETWCTEMPFREQ_RST
        {
            public long CWC_ID { get; set; }
            public string CWC_STATE { get; set; }
            public string CWC_NO { get; set; }
            public string CWC_NAME { get; set; }
            public long CLINK_ID { get; set; }
            public long CTEMP_ID { get; set; }
            public string CTEMP_NO { get; set; }
            public string CTEMP_NAME { get; set; }
            /// <summary>
            /// 频次列表
            /// </summary>
            public List<CFREQTIME> CFREQS { get; set; }
            public class CFREQTIME
            {
                public string CITEM_FREQ { get; set; }
                public string CFREQ_TIMES { get; set; }
                public string STATUS_ZH { get; set; }
            }
        }

        public class GETTASKITEMS
        {
            /// <summary>
            /// 工作中心编号
            /// </summary>
            public string CWC_NO { get; set; }
            /// <summary>
            /// 员工编号
            /// </summary>
            public string CEMPOLYEE_NO { get; set; }
            /// <summary>
            /// 任务的CID列表  ps:一开始是任务CID，但是app前端js的数值类型的最大范围是到900开头的，2的53次方，超过这个，ID会溢出会修改掉，任务标号和ID是一样的，所以前端传过来的是CTASK_NO的值，同样可以当CID使用
            /// </summary>
            /// 
            public List<long> CHIDS { get; set; } = new List<long>();
        }
        public class GETWCTASKINFO_RST
        {
            public long CWC_ID { get; set; }
            public string CWC_STATE { get; set; }
            public string CWC_NO { get; set; }
            public string CWC_NAME { get; set; }
            public long CLINK_ID { get; set; }
            public long CTEMP_ID { get; set; }
            public string CTEMP_NO { get; set; }
            public string CTEMP_NAME { get; set; }
            /// <summary>
            /// 待执行任务列表
            /// </summary>
            public List<TBL_EAM_EM_BY_INSPECTION_H> CTASKS { get; set; } = new List<TBL_EAM_EM_BY_INSPECTION_H>();
        }
    }
}
