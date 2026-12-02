using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.EAM.PointInspection;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NetTaste;
using Newtonsoft.Json;
using SqlSugar;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.TPM.PointInspection
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionAppController : BaseRepository<TBL_EAM_PM_INSPECTION_H>
    {
        public InspectionAppController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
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
            public List<TBL_EAM_PM_INSPECTION_H> CTASKS { get; set; } = new List<TBL_EAM_PM_INSPECTION_H>();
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
                        .LeftJoin<TBL_EAM_PM_TEMP_WC_LINK>((a, b) => a.CID == b.CWC_ID)
                        .LeftJoin<TBL_EAM_PM_TEMPLATE>((a, b, c) => b.CTEMP_ID == c.CID)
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
                                var tasks = db.Queryable<TBL_EAM_PM_INSPECTION_H>()
                                    .Where(x => x.CTASK_STATUS == 0 && x.CWC_ID == tempinfo[0].CWC_ID && x.CTASK_STAND_TIME_S < DateTime.Now)
                                    .ToList();
                                if (tasks.Count < 0)
                                {
                                    rst.Success = true;
                                    rst.Content = $"暂无待执行任务！";
                                    return rst;
                                }
                                List<TBL_EAM_PM_INSPECTION_H> list = new List<TBL_EAM_PM_INSPECTION_H>();
                                var temps = tasks.Select(x => x.CTEMP_ID).Distinct().ToList();

                                foreach (var item in temps)
                                {
                                    var tags = tasks.Where(x => x.CTEMP_ID == item).Select(x => x.CTASK_TAG).Distinct().ToList();
                                    List<string> taglist = new List<string>();
                                    foreach (var item1 in tags)
                                    {
                                        string[] sArray = Regex.Split(item1, "->", RegexOptions.IgnoreCase);
                                        taglist.Add(sArray[0]);
                                    }
                                    foreach (var item2 in taglist)
                                    {
                                        var data1 = tasks.Where(x => x.CTEMP_ID == item && x.CTASK_TAG.Contains(item2)).OrderBy(x => x.CTASK_STAND_TIME_S).FirstOrDefault();
                                        list.Add(data1);
                                    }
                                }
                                var toolser = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                                var taskstatus = toolser.GetTaskStatusList();
                                foreach (var item in list)
                                {
                                    item.CTASK_STATUS_ZH = toolser.GetTaskStatusZH(item.CTASK_STATUS);
                                    item.CTEMPLATE_TYPE = db.Queryable<TBL_EAM_PM_TEMPLATE>()
                                    .Where(x => x.CTEMP_NO == item.CTEMP_NO).Select(x => x.CTEMPLATE_TYPE).First();
                                }

                                //多返回三个值：上次点检时间、下次点检时间、任务状态
                                for (int i = 0; i < list.Count; i++)
                                {
                                    if (list[i].CTASK_TAG.Contains("年") || list[i].CTASK_TAG.Contains("季") || list[i].CTASK_TAG.Contains("月"))
                                    {
                                        list[i].CUP_CHECK_TIME = list[i].CTASK_STAND_TIME_S.Value.ToString("yyyy-MM-dd");//上次点检时间
                                        list[i].CNEXT_CHECK_TIME = list[i].CTASK_STAND_TIME_E.Value.ToString("yyyy-MM-dd");//下次点检时间
                                        if (DateTime.Now > list[i].CTASK_STAND_TIME_E)
                                        {
                                            list[i].CRESULT = "超时";
                                        }
                                        else if (DateTime.Now.Date == list[i].CTASK_STAND_TIME_E.Value.Date)
                                        {
                                            list[i].CRESULT = "待检";
                                        }else if (DateTime.Now < list[i].CTASK_STAND_TIME_E)
                                        {
                                            list[i].CRESULT = "未到时间";
                                        }
                                    }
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
                            rst.Content = "请选择需要执行的任务！";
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
                            TBL_EAM_PM_INSPECTION_H tasks = db.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => x.CTASK_STATUS == 0 && x.CID == obj.CHIDS[i]).First();

                            var wc = db.Queryable<TBL_BD_WC>().First(x => x.CID == tasks.CWC_ID);
                            if (wc == null)
                            {
                                rst.Success = false;
                                rst.Content = "找不到该任务的设备！";
                                return rst;
                            }
                            if (tasks != null)
                            {
                                List<TBL_EAM_PM_INSPECTION_D> taskitems = db.Queryable<TBL_EAM_PM_INSPECTION_D>().Where(x => x.CHID == tasks.CID).OrderBy(x => x.CSEQ).ToList();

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
                        TBL_EAM_PM_INSPECTION_H tasks = db.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x =>  x.CID == id).First();

						//去掉只显示未超时，x.CTASK_STATUS == 0 &&


						if (tasks != null)
                        {
                            List<TBL_EAM_PM_INSPECTION_D> taskitems = db.Queryable<TBL_EAM_PM_INSPECTION_D>()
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

        private List<VM_EAP_CURRENT_DATA> GetEapCurrentDataList(long inspectId,SqlSugarClient db)
        {
            string sql = $"SELECT b.CWC_NO FROM TBL_EAM_PM_INSPECTION_H a INNER JOIN dbo.TBL_BD_WC b ON a.CWC_ID=b.CID where a.CID={inspectId}";

            DataTable dt = db.Ado.GetDataTable(sql);
            List<VM_EAP_CURRENT_DATA> dataList = new List<VM_EAP_CURRENT_DATA>();
            if (dt == null || dt.Rows.Count == 0)
            { 
                return dataList;
            }

            string deviceNo = dt.Rows[0][0].ToString() ;

            sql = $"select * from VM_EAP_CURRENT_DATA where CDEVICE_NO='{deviceNo}'";

            dataList = db.SqlQueryable<VM_EAP_CURRENT_DATA>(sql).ToList();
            return dataList;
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
                            .LeftJoin<TBL_EAM_PM_TEMP_WC_LINK>((a, b) => a.CID == b.CWC_ID)
                            .LeftJoin<TBL_EAM_PM_TEMPLATE>((a, b, c) => b.CTEMP_ID == c.CID)
                            .Where((a, b, c) => a.CWC_NO == obj.CWC_NO)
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
                                        var items = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>().Where(x => x.CTEMP_ID == item1.CTEMP_ID)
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
                                                        if(item.CITEM_FREQ.Contains("次/月") && item.CITEM_FREQ != "1次/月")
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
                                                var checkfreqexist = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
                                                    .Where(x => (x.CTASK_STATUS == 0 ) && x.CWC_ID == item1.CWC_ID && x.CTEMP_NO == item1.CTEMP_NO && x.CTASK_TAG == item.CFREQ_TIMES)
                                                    .Any();
                                                var data = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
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

        public class FREQS
        {
            public string CFREQS { get; set; }
            public long CTEMP_ID { get; set; }
        }

        /// <summary>
        /// 获取工作中心点检模板信息
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        /// 
        [HttpPost]
        public FunctionResult GetWcTempItems(GETWCTASKINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        if (obj.CFREQS.Count < 1)
                        {
                            rst.Success = false;
                            rst.Content = "请选择需要生成的任务频次！";
                            return rst;
                        }
                        List<FREQS> list = new List<FREQS>();
                        List<long> tempIds = new List<long>();
                        foreach (var item in obj.CFREQS)
                        {
                            var arr = item.Split(';');
                            FREQS freq = new FREQS();
                            freq.CFREQS = arr[0];
                            freq.CTEMP_ID = Convert.ToInt64(arr[1]);
                            list.Add(freq);
                            tempIds.Add(freq.CTEMP_ID);
                        }

                        List<WC_TEMP_IFO_RESPONSE> rstdata = new List<WC_TEMP_IFO_RESPONSE>();
                        var tempinfo = NDB.Queryable<TBL_BD_WC>()
                            .LeftJoin<TBL_EAM_PM_TEMP_WC_LINK>((a, b) => a.CID == b.CWC_ID)
                            .LeftJoin<TBL_EAM_PM_TEMPLATE>((a, b, c) => b.CTEMP_ID == c.CID)
                            .Where((a, b, c) => a.CWC_NO == obj.CWC_NO && tempIds.Contains(c.CID))
                            .Select((a, b, c) => new
                            {
                                CWC_ID = a.CID,
                                CWC_STATE = a.CSTATE,
                                CWC_NO = a.CWC_NO,
                                CWC_NAME = a.CWC_NAME,
                                CTASK_TYPE = "主动任务",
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
                                if (tempinfo[0].CLINK_ID == CommonConstants.AbnormalValue)
                                {
                                    rst.Success = false;
                                    rst.Content = $"工作中心【({tempinfo[0].CWC_NO}){tempinfo[0].CWC_NAME}】未绑定任何点检模板！";
                                    return rst;
                                }
                                else
                                {
                                    foreach (var freqitem in list)
                                    {
                                        var tem = tempinfo.FirstOrDefault(x => x.CTEMP_ID == freqitem.CTEMP_ID);
                                        WC_TEMP_IFO_RESPONSE item = new WC_TEMP_IFO_RESPONSE();
                                        item.TempInfo = new TBL_EAM_PM_INSPECTION_H()
                                        {
                                            CTASK_TYPE = "主动任务",
                                            CTASK_TAG = $"{freqitem.CFREQS}->第{{0}}次",
                                            CBASE_TASK_NO = "",
                                            CEMPOLYEE_NO = obj.CEMPOLYEE_NO,
                                            CEMPOLYEE_NAME = "",
                                            CWC_ID = tem.CWC_ID,
                                            CTEMP_ID = tem.CTEMP_ID,
                                            CTEMP_NO = tem.CTEMP_NO,
                                            CTEMP_NAME = tem.CTEMP_NAME,
                                            CWC_NO = tem.CWC_NO,
                                            CWC_NAME = tem.CWC_NAME,

                                        };
                                        item.TempInfo.CTASK_NO = item.TempInfo.CID.ToString();
                                        item.TempInfo.CBASE_TASK_NO = item.TempInfo.CTASK_NO;
                                        var items = NDB.Queryable<TBL_EAM_PM_TEMPLATE_ITEMS>().Where(x => x.CTEMP_ID == tem.CTEMP_ID && x.CITEM_FREQ == freqitem.CFREQS)
                                        .OrderBy(x => x.CSEQ)
                                        .Select(x => new TBL_EAM_PM_INSPECTION_D
                                        {
                                            CHID = item.TempInfo.CID,
                                            CTEMP_ID = item.TempInfo.CTEMP_ID,
                                            CITEM_ID = x.CID,
                                            CITEM_NO = x.CITEM_NO,
                                            CITEM_NAME = x.CITEM_NAME,
                                            CITEM_DESC = x.CITEM_DESC,
                                            CSEQ = x.CSEQ,
                                            CITEM_FREQ = x.CITEM_FREQ,
                                            CITEM_TAG = x.CITEM_TAG,
                                            CDEFAULT_VALUE = x.CDEFAULT_VALUE,
                                            CSTANDARD_VALUE = x.CSTANDARD_VALUE,
                                            CALARM_MAX = x.CALARM_MAX,
                                            CALARM_MIN = x.CALARM_MIN,
                                            CWARM_MAX = x.CWARM_MAX,
                                            CWARM_MIN = x.CWARM_MIN,
                                            CLIST_SOURCE = x.CLIST_SOURCE,
                                            CINPUT_TYPE = x.CINPUT_TYPE,
                                            CUNIT = x.CUNIT,
                                            CIS_SHOW_STANDARD = x.CIS_SHOW_STANDARD,
                                            CIS_KEY_ITEM = x.CIS_KEY_ITEM,
                                            CIS_MUST = x.CIS_MUST,
                                            CIS_CHECK_RESULT = x.CIS_CHECK_RESULT,
                                            CIS_REGULAR = x.CIS_REGULAR,
                                            CREGULAR = x.CREGULAR,
                                            CREGULAR_TIPS = x.CREGULAR_TIPS,
                                            CIS_SERVICE_CHECK = x.CIS_SERVICE_CHECK,
                                            CSERVICE = x.CSERVICE,
                                            CIS_MUST_UPLOAD_IMG=x.CIS_MUST_UPLOAD_IMG,
                                            CIS_SHOW_UPLOAD_IMG=x.CIS_SHOW_UPLOAD_IMG
                                        })
                                        .ToList();
                                        item.ItemsInfo = items;
                                        rstdata.Add(item);
                                    }
                                    rst.Success = true;
                                    rst.Content = "主动点检任务获取成功！";
                                    rst.Datas = rstdata;
                                    return rst;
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
                rst.Content = ex.Message.ToString();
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
		/// 补录点检记录
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		[HttpPost]
		public FunctionResult AddupInspectionRecord(List<WC_TEMP_IFO_RESPONSE> obj)
		{
			FunctionResult rst = new FunctionResult();

			try
			{
				using (var NDB = DBProvider.MainDB)
				{

					NDB.BeginTran();
					try
					{
						rst = SaveInspectRecord(obj, 2, NDB);

						NDB.CommitTran();
						rst.Success = true;
						rst.Content = "点检记录补录成功！";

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
		private FunctionResult SaveInspectRecord(List<WC_TEMP_IFO_RESPONSE> obj,int mode, SqlSugarClient NDB)
        {
			string tempVersion = "";
			int needPzConfirm = 0;
			int reportShowKind = 1;

			FunctionResult rst = new FunctionResult();

			List<TBL_EAM_PM_INSPECTION_H> NewTaskList = new List<TBL_EAM_PM_INSPECTION_H>();
			List<TBL_EAM_PM_INSPECTION_D> NewItemList = new List<TBL_EAM_PM_INSPECTION_D>();

            

			foreach (var item in obj)
			{
				var tempInfo = NDB.Queryable<TBL_EAM_PM_TEMPLATE>().Where(p => p.CTEMP_NO == item.TempInfo.CTEMP_NO).First();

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
							var firstact = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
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
						item.TempInfo.CINSPECTION_TIME = item.TempInfo.CTASK_STAND_TIME_S ;
						item.TempInfo.CTASK_STATUS = 4;
					}

					var tempins = NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(item.TempInfo).ExecuteCommand();
					if (tempins != 1)
					{
						NDB.RollbackTran();
						rst.Success = false;
						rst.Content = "主动任务新增失败，操作已回滚，请刷新点检任务重新点检！";
						return rst;
					}
					var itemins = NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(item.ItemsInfo).ExecuteCommand();
					if (itemins != item.ItemsInfo.Count)
					{
						NDB.RollbackTran();
						rst.Success = false;
						rst.Content = "主动任务项目新增失败，操作已回滚，请刷新点检任务重新点检！";
						return rst;
					}
					if (item.FileInfo.Count > 0)
					{
						var imgins = NDB.Insertable<TBL_EAM_PM_INSPECTION_FILE_MAP>(item.FileInfo).ExecuteCommand();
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
					var itemdb = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => x.CTASK_NO == item.TempInfo.CTASK_NO).First();
					if (itemdb == null)
					{
						NDB.RollbackTran();
						rst.Success = false;
						rst.Content = "提交的任务中已有任务不存在！请刷新后重新查看点检任务！";
						return rst;
					}
					else
					{
						//if (itemdb.CTASK_STATUS != 0)
						//{
						//	NDB.RollbackTran();
						//	rst.Success = false;
						//	rst.Content = "提交的任务中已有任务不是待提交状态！请刷新后重新查看点检任务！";
						//	return rst;
						//}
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


						var updtemp = NDB.Updateable(itemdb).ExecuteCommand();
						if (updtemp < 1)
						{
							NDB.RollbackTran();
							rst.Success = false;
							rst.Content = "任务状态修改失败，操作已回滚，请刷新点检任务重新点检！";
							return rst;
						}
						var upditems = NDB.Updateable<TBL_EAM_PM_INSPECTION_D>(item.ItemsInfo).ExecuteCommand();
						if (upditems != item.ItemsInfo.Count)
						{
							NDB.RollbackTran();
							rst.Success = false;
							rst.Content = "任务项目修改失败，操作已回滚，请刷新点检任务重新点检！";
							return rst;
						}
						if (item.FileInfo.Count > 0)
						{
							var imgins = NDB.Insertable<TBL_EAM_PM_INSPECTION_FILE_MAP>(item.FileInfo).ExecuteCommand();
							if (imgins != item.FileInfo.Count)
							{
								NDB.RollbackTran();
								rst.Success = false;
								rst.Content = "任务项目图片保存失败，操作已回滚，请刷新点检任务重新点检！";
								return rst;
							}
						}


						// 正常点检，需要生成下次保养任务，不是班次任务和天任务，并且是按照间隔时间生成的任务
						if (mode == 1)
                        {                            
                            if (item.TempInfo.CIS_INTERVAL == true && !item.ItemsInfo[0].CITEM_FREQ.Contains("次/班") && !item.ItemsInfo[0].CITEM_FREQ.Contains("次/天"))
                            {
                                int hours = 0;
                                if (item.ItemsInfo[0].CITEM_FREQ.Contains("次/月"))
                                {
                                    var aa = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR_NEW]('{item.ItemsInfo[0].CITEM_FREQ}') 'FREQ_HOUR'");
                                    hours = (int)aa.Rows[0]["FREQ_HOUR"];
                                }
                                else
                                {
                                    var aa = NDB.Ado.GetDataTable($"select [dbo].[FN_PM_GETTASKEXCUTEHOUR]('{item.ItemsInfo[0].CITEM_FREQ}',GETDATE()) 'FREQ_HOUR'");
                                    hours = (int)aa.Rows[0]["FREQ_HOUR"];
                                }
                                TBL_EAM_PM_INSPECTION_H task = new TBL_EAM_PM_INSPECTION_H();
                                task.CID = YitIdHelper.NextId();
                                task.CBASE_TASK_NO = YitIdHelper.NextId().ToString();//tool.GetCodeByRule("RULE_MAINTAIN_TASK").ToString();
                                task.CTASK_NO = task.CBASE_TASK_NO;
                                task.CTEMP_NAME = item.TempInfo.CTEMP_NAME;
                                task.CTEMP_NO = item.TempInfo.CTEMP_NO;
                                task.CTEMP_ID = item.TempInfo.CTEMP_ID;
                                task.CTASK_TYPE = "自动任务";
                                task.CTASK_TAG = item.TempInfo.CTASK_TAG;
                                task.CTASK_STATUS = 0;
                                task.CWC_ID = item.TempInfo.CWC_ID;
                                task.CCHECK_STATUS = 0;
                                task.CTASK_CREATED_TIME = DateTime.Now;
                                task.CTASK_STAND_TIME_S = Convert.ToDateTime(item.TempInfo.CTASK_STAND_TIME_S).AddHours(hours);
                                task.CTASK_STAND_TIME_E = Convert.ToDateTime(item.TempInfo.CTASK_STAND_TIME_E).AddHours(hours);
                                task.CIS_INTERVAL = item.TempInfo.CIS_INTERVAL;
                                task.CRESULT = "待检";
                                task.CINSTANCE_ID = tempVersion;

                                item.TempInfo.CNEED_PZ_CONFIRM = needPzConfirm;
                                item.TempInfo.CREPORT_SHOW_KIND = reportShowKind;

                                NewTaskList.Add(task);

                                foreach (var item1 in item.ItemsInfo)
                                {
                                    TBL_EAM_PM_INSPECTION_D taskitem = new TBL_EAM_PM_INSPECTION_D();
                                    taskitem.CTEMP_ID = item1.CTEMP_ID;
                                    taskitem.CHID = task.CID;
                                    taskitem.CITEM_ID = item1.CID;
                                    taskitem.CALARM_MAX = item1.CALARM_MAX;
                                    taskitem.CALARM_MIN = item1.CALARM_MIN;
                                    taskitem.CDEFAULT_VALUE = item1.CDEFAULT_VALUE;
                                    taskitem.CINPUT_TYPE = item1.CINPUT_TYPE;
                                    taskitem.CIS_CHECK_RESULT = item1.CIS_CHECK_RESULT;
                                    taskitem.CIS_KEY_ITEM = item1.CIS_KEY_ITEM;
                                    taskitem.CIS_MUST = item1.CIS_MUST;
                                    taskitem.CIS_REGULAR = item1.CIS_REGULAR;
                                    taskitem.CIS_SERVICE_CHECK = item1.CIS_SERVICE_CHECK;
                                    taskitem.CIS_SHOW_STANDARD = item1.CIS_SHOW_STANDARD;
                                    taskitem.CITEM_DESC = item1.CITEM_DESC;
                                    taskitem.CITEM_FREQ = item1.CITEM_FREQ;
                                    taskitem.CITEM_NAME = item1.CITEM_NAME;
                                    taskitem.CITEM_NO = item1.CITEM_NO;
                                    taskitem.CITEM_TAG = item1.CITEM_TAG;
                                    taskitem.CLIST_SOURCE = item1.CLIST_SOURCE;
                                    taskitem.CREGULAR = item1.CREGULAR;
                                    taskitem.CREGULAR_TIPS = item1.CREGULAR_TIPS;
                                    taskitem.CSEQ = item1.CSEQ;
                                    taskitem.CSERVICE = item1.CSERVICE;
                                    taskitem.CSTANDARD_VALUE = item1.CSTANDARD_VALUE;
                                    taskitem.CUNIT = item1.CUNIT;
                                    taskitem.CWARM_MAX = item1.CWARM_MAX;
                                    taskitem.CWARM_MIN = item1.CWARM_MIN;
                                    taskitem.CIS_INTERVAL = item1.CIS_INTERVAL;
                                    taskitem.CIS_SHOW_UPLOAD_IMG = item1.CIS_SHOW_UPLOAD_IMG;
                                    taskitem.CIS_MUST_UPLOAD_IMG = item1.CIS_MUST_UPLOAD_IMG;
                                    NewItemList.Add(taskitem);
                                }
                            }
                        }
					}
				}
			}
			if (NewTaskList.Count > 0)
			{
				NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(NewTaskList).ExecuteCommand();
				NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(NewItemList).ExecuteCommand();
			}

            return rst;
		}

        public class GET_DYNAMIC_PARAM
        {
            public long? CWC_ID { get; set; }
            public long? CTEMP_ID { get; set; }
            public string CTEMP_NO { get; set; }
            public string CITEM_FREQ { get; set; }
            public string CUSER_CODE { get; set; }
            public string CUSER_NAME { get; set; }
            public List<CPARAM_ARRAY> PARAM_ARRAY { get; set; }
        }

        public class CKEY_VALUE
        {
            public string CKEY { get; set; }
            public string CVALUE { get; set; }
        }
        public class CPARAM_ARRAY
        {
            public string CITEM_NO { get; set; }
            public string CDEFAULT_VALUE { get; set; }
        }

        [HttpPost]
        public dynamic GetDynamicParam(GET_DYNAMIC_PARAM module)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    Dictionary<string, string> rstdic = new Dictionary<string, string>();
                    string param = "";
                    for (int i = 0; i < module.PARAM_ARRAY.Count; i++)
                    {
                        if (i == 0)
                        {
                            param = $"{module.PARAM_ARRAY[i].CITEM_NO}:{module.PARAM_ARRAY[i].CDEFAULT_VALUE}";
                        }
                        else
                        {
                            param = param + $";{module.PARAM_ARRAY[i].CITEM_NO}:{module.PARAM_ARRAY[i].CDEFAULT_VALUE}";
                        }
                    }
                    var KeyValueRst = NDB.Ado.SqlQuery<CKEY_VALUE>($@"EXEC SP_PM_GET_DYNAMIC_KEY_VALUE '{module.CWC_ID}','{param}'");

                    foreach (var item in KeyValueRst)
                    {
                        rstdic.Add(item.CKEY, item.CVALUE);
                    }

                    rst.Datas = rstdic;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "获取动态数据异常：" + ex.Message.ToString();
            }
            return rst;
        }

        public class ITEM_INPUT_CHECK
        {
            public string CHECK_URL { get; set; }
            public INPUT_CHECK_PARAM CHECK_PARAM { get; set; }
        }

        public class INPUT_CHECK_PARAM
        {
            public string INPUT_VALUE { get; set; }
            public List<WC_TEMP_IFO_RESPONSE> INPUT_OBJ_JSON { get; set; }

        }

        [HttpPost]
        public dynamic ItemInputCheck(ITEM_INPUT_CHECK module)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var urlspl = module.CHECK_URL.Split(':');
                if (urlspl.Length < 2)
                {
                    rst.Success = false;
                    rst.Content = $"校验地址配置异常【{module.CHECK_URL}】,请联系管理员检查！";
                    return rst;
                }
                string realurl = module.CHECK_URL.Replace(urlspl[0] + ":", "");
                switch (urlspl[0])
                {
                    case "SP":
                        {
                            string Dstr = "";
                            if (module.CHECK_PARAM.INPUT_OBJ_JSON != null)
                            {
                                Dstr = JsonConvert.SerializeObject(module.CHECK_PARAM.INPUT_OBJ_JSON);
                            }

                            var datas = DBProvider.MainDB.Ado.GetDataTable($"EXEC {realurl} '{module.CHECK_PARAM.INPUT_VALUE}','{Dstr}','{CurrentUserName}'");
                            if (datas.Rows.Count < 1)
                            {
                                rst.Success = false;
                                rst.Content = "校验未返回任何信息！";
                                return rst;
                            }
                            if (datas.Columns.Contains("RST") && datas.Columns.Contains("MSG"))
                            {
                                rst.Content = datas.Rows[0]["MSG"].ToString();

                                if (datas.Rows[0]["RST"].ToString() == "OK")
                                {
                                    rst.Success = true;
                                }
                                else
                                {
                                    rst.Success = false;
                                }
                                if (datas.Columns.Contains("NEW_VALUE"))
                                {
                                    rst.Datas = datas.Rows[0]["NEW_VALUE"].ToString();
                                }
                                else
                                {
                                    rst.Datas = null;
                                }
                            }
                            return rst;
                        }
                        break;
                    case "WEBAPI":
                        {
                            rst.Success = false;
                            rst.Content = "WEBAPI校验方式正在开发中！";
                            return rst;
                        }
                        break;
                    default:
                        {
                            rst.Success = false;
                            rst.Content = $"校验地址配置类型无效【（{module.CHECK_URL}）{urlspl[0]}】,请联系管理员检查！";
                            return rst;
                        }
                        break;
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
        /// 抽检
        /// </summary>
        [HttpPost]
        public dynamic GetAlreadyTasks(GETWCTASKINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime? start = null;
                DateTime? end = null;
                if (DateTime.Now.Hour < 8)
                {
                    start = DateTime.Now.Date.AddDays(-1).AddHours(20);
                    end = DateTime.Now.Date.AddHours(8);
                }
                else if (DateTime.Now.Hour >= 20)
                {
                    start = DateTime.Now.Date.AddHours(20);
                    end = DateTime.Now.Date.AddDays(1).AddHours(8);
                }
                else
                {
                    start = DateTime.Now.Date.AddHours(8);
                    end = DateTime.Now.Date.AddHours(20);
                }
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"select ROW_NUMBER() over(partition by b.CBASE_TASK_NO order by b.CINSPECTION_TIME desc) as IndexCount, a.CWC_NO,a.CWC_NAME,b.CID,b.CTASK_TAG,b.CTEMP_NAME,b.CTEMP_ID,b.CINSPECTION_TIME,b.CRESULT,b.CEMPOLYEE_NAME into #table1 from TBL_BD_WC as a inner join TBL_EAM_PM_INSPECTION_H as b on a.CID=b.CWC_ID where b.CTASK_STATUS=1 and b.CINSPECTION_TIME>='{start}' and b.CINSPECTION_TIME<'{end}' and a.CWC_NO='{obj.CWC_NO}'
                  select * from #table1 where IndexCount=1");
                if (datas.Rows.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "在当前班次，此设备没有已做的点检任务！";
                    return rst;
                }
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public dynamic GetAlreadyTaskItems(GETTASKITEMS obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<WC_TEMP_IFO_RESPONSE> datas = new List<WC_TEMP_IFO_RESPONSE>();
                var tasks = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => SqlFunc.ContainsArray(obj.CHIDS, x.CID)).OrderBy(x => x.CTEMP_NAME).ToList();
                if (tasks.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未找到任何数据！";
                    return rst;
                }
                foreach (var item in tasks)
                {
                    item.CTASK_TYPE = "抽检任务";
                    var items = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_D>().Where(x => x.CHID == item.CID).OrderBy(x => x.CSEQ).ToList();
                    datas.Add(new WC_TEMP_IFO_RESPONSE { TempInfo = item, ItemsInfo = items });
                }
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public dynamic AlreadyInspectionCommit(List<WC_TEMP_IFO_RESPONSE> obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        foreach (var item in obj)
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
                                    var firstact = NDB.Queryable<TBL_EAM_PM_INSPECTION_H>()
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
                            item.TempInfo.CID = YitIdHelper.NextId();
                            item.TempInfo.CTASK_STATUS = 1;
                            item.TempInfo.CINSPECTION_TIME = inspecttime;
                            item.TempInfo.CEMPOLYEE_NO = CurrentUserName;
                            var user = NDB.Queryable<TBL_SYS_USER>().First(x => x.CUSER_NAME == CurrentUserName);
                            item.TempInfo.CEMPOLYEE_NAME = user.CDISPLAY_NAME;
                            var tempins = NDB.Insertable<TBL_EAM_PM_INSPECTION_H>(item.TempInfo).ExecuteCommand();
                            if (tempins != 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "抽检任务新增失败，操作已回滚，请刷新抽检任务重新点检！";
                                return rst;
                            }
                            foreach (var item1 in item.ItemsInfo)
                            {
                                item1.CID = YitIdHelper.NextId();
                                item1.CHID = item.TempInfo.CID;
                                item1.CDATETIME_CREATED = DateTime.Now;
                                item1.CDATETIME_MODIFIED = DateTime.Now;
                            }
                            var itemins = NDB.Insertable<TBL_EAM_PM_INSPECTION_D>(item.ItemsInfo).ExecuteCommand();
                            if (itemins != item.ItemsInfo.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "抽检任务项目新增失败，操作已回滚，请刷新抽检任务重新点检！";
                                return rst;
                            }
                            if (item.FileInfo.Count > 0)
                            {
                                var imgins = NDB.Insertable<TBL_EAM_PM_INSPECTION_FILE_MAP>(item.FileInfo).ExecuteCommand();
                                if (imgins != item.FileInfo.Count)
                                {
                                    NDB.RollbackTran();
                                    rst.Success = false;
                                    rst.Content = "抽检任务项目图片新增失败，操作已回滚，请刷新抽检任务重新点检！";
                                    return rst;
                                }
                            }
                        }
                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = "数据提交成功！";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message.ToString();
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
