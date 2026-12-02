using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using System.Diagnostics.Metrics;
using System.Net;

namespace CI.Server.Plugins.PCB.SPC
{
    /// <summary>
    /// SPC图服务
    /// </summary>
    [Route("api/spc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class ChartController : BaseRepository<TBL_BD_ITEM>
    {
        public ChartController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 日期格式化
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public string ChangeDate(DateTime time)
        {
            var str = "";
            var date = time.Date;
            var line1 = Convert.ToDateTime(date.ToString("yyyy-MM-dd") + " 08:00:00");
            var line2 = Convert.ToDateTime(date.ToString("yyyy-MM-dd") + " 20:00:00");
            if (time >= line1 && time < line2)
            {
                //str = date.ToString("yyyy-MM-dd") + "/白";
                str = date.Month.ToString() + "/" + date.Day.ToString();
            }
            if (time < line1)
            {
                //str = date.AddDays(-1).ToString("yyyy-MM-dd") + "/晚";
                //date = date.AddDays(-1);
                str = date.Month.ToString() + "/" + date.Day.ToString() + "-N";
            }
            if (time >= line2)
            {
                //str = date.ToString("yyyy-MM-dd") + "/晚";
                str = date.Month.ToString() + "/" + date.Day.ToString() + "-N";
            }
            //str = time.ToString("yyyy-MM-dd HH:mm");
            return str;
        }
        /// <summary>
        /// 管控特性验证
        /// </summary>
        /// <param name="cvariableId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public dynamic GetLimitId(long cvariableId, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            if (cvariableId == 0)
            {
                rst.Success = false;
                rst.Content = "请先选择管制特性！";
                return rst;
            }
            try
            {
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(a => a.CVARIABLE_ID == cvariableId).Any())
                {
                    rst.Success = false;
                    rst.Content = "管制特性还未关联项目，请先关联项目";
                    return rst;
                }
                List<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT> limitList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CVARIABLE_ID == cvariableId).ToList();
                if (limitList == null || limitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置上下限！";
                    return rst;
                }
                var updateTable = DBProvider.MainDB.Ado.GetDataTable($@"SELECT CDATETIME_CREATED FROM TBL_SPC_CONTROL_CHARACTERISTIC_LOG WHERE CUPDATE_TYPE=1 AND CVARIABLE_ID={cvariableId} AND CONVERT(varchar(10), CDATETIME_CREATED, 120)>='{startDate.AddDays(1).ToString("yyyy-MM-dd")}' AND CONVERT(varchar(10), CDATETIME_CREATED, 120)<='{endDate.ToString("yyyy-MM-dd")}'");
                if (updateTable != null && updateTable.Rows.Count > 0)
                {
                    string date = Convert.ToDateTime(updateTable.Rows[0][0]).ToString("yyyy-MM-dd");
                    rst.Success = false;
                    rst.Content = $"{date}更改了管制线，不能跨日期查询，只能查{date}之前或之后的数据";
                    return rst;
                }
                long limitId = 0;
                if (limitList.Count == 1)
                {
                    limitId = limitList[0].CID;
                }
                else
                {
                    var limitTable = DBProvider.MainDB.Ado.GetDataTable($@"SELECT TOP 1 CID FROM TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT WHERE CVARIABLE_ID={cvariableId} AND CONVERT(varchar(10), CDATETIME_CREATED, 120)<='{startDate.ToString("yyyy-MM-dd")}' ORDER BY CDATETIME_CREATED DESC");
                    if (limitTable == null || limitTable.Rows.Count == 0)
                    {
                        TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT tempLimit = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CVARIABLE_ID == cvariableId).OrderBy(a => a.CDATETIME_CREATED).First();
                        limitId = tempLimit.CID;
                    }
                    else
                    {
                        limitId = Convert.ToInt64(limitTable.Rows[0][0].ToString());
                    }
                }
                rst.Datas = limitId;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// SPC单值图
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic Get_IMR_Datas(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (startDate >= DateTime.Now)
                {
                    rst.Content = "开始日期必须小于当前日期";
                    rst.Success = false;
                    return rst;
                }
                if (startDate >= endDate)
                {
                    rst.Content = "开始日期必须小于结束日期·";
                    rst.Success = false;
                    return rst;
                }
                //获取查询时间段设置的上下限
                //FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                //if (!rstLimit.Success)
                //{
                //    rst.Success = false;
                //    rst.Content = rstLimit.Content;
                //    return rst;
                //}
                //long limitId = Convert.ToInt64(rstLimit.Datas);

                //每次获取最新的上下限
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(a => a.CVARIABLE_ID == Id).Any())
                {
                    rst.Success = false;
                    rst.Content = "管制特性还未关联项目，请先关联项目";
                    return rst;
                }
                List<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT> limitList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == Id).ToList();
                if (limitList == null || limitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置上下限！";
                    return rst;
                }
                long limitId = limitList[0].CID;

                endDate = endDate.AddDays(1);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_WC>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID && b.CID==limitId, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, d.CPARENT == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       a.CSTATUS,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CWC_NAME, "/")
                   }).First();
                if (characteristic == null)
                {
                    rst.Content = "管控限制未维护管控上下限值";
                    rst.Success = false;
                    return rst;
                }
                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE_OF_DISSENT>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 1 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE_OF_DISSENT
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();
                if (rules == null || rules.Count == 0)
                {
                    rst.Content = "管控限制未关联判异规则";
                    rst.Success = false;
                    return rst;
                }
                var datas = new List<DATA>();
                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;
                var real_data = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>()
                    .Where(x => x.CVARIABLE_ID == characteristic.CID && x.CINPUT_TIME >= startDate && x.CINPUT_TIME <= endDate && x.CTYPE == 1)
                    .OrderBy(x => x.CINPUT_TIME, OrderByType.Asc).ToList();
                //if (real_data != null && real_data.Count > 0)
                //{
                //    startDate1 = real_data.OrderByDescending(x => x.CINPUT_TIME).FirstOrDefault().CINPUT_TIME;
                //    startDate1 = startDate1.AddSeconds(1);
                //}
                //else
                //{
                //    if (!DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(x => x.CVARIABLE_ID == characteristic.CID).Any())
                //    {
                //        startDate1 = dt;//第一次跑图
                //    }
                //    else
                //    {
                //        rst.Content = "未查询到任何数据，请修改时间重新查询";
                //        rst.Success = false;
                //        return rst;
                //    }
                //}

                if (characteristic.CTYPE == "1")//化学实验室
                {
                    var table = DBProvider.MainDB.Ado.GetDataTable($@"
                    select isnull(a.CRETEST_VALUE,a.CINPUT_VALUE) as CINPUT_VALUE,b.CASSAY_TIME,a.CID,c.CMEDICINE_TANK_NAME,a.CTEMPLATE_ITEM_NAME 
                    from TBL_QM_ASSAY_LOG_ITEM as a
                    inner join TBL_QM_ASSAY_LOG as b on a.CASSAY_LOG_ID=b.CID
                    inner join TBL_QM_MEDICINE_TANK as c on b.CMEDICINE_TANK_ID=c.CID
                    where  b.CASSAY_TIME >= '{startDate}' and b.CASSAY_TIME <= '{endDate}' and b.CTASK_STATUS=1 and a.CINPUT_VALUE!='' and a.CINPUT_VALUE is not null
                    and a.CTEMPLATE_ITEM_CODE = '{characteristic.CITEM_NO}' and c.CMEDICINE_TANK_NO = '{characteristic.CTEMP_NO}'");
                    foreach (DataRow item in table.Rows)
                    {
                        DATA data = new DATA();
                        data.CID = Convert.ToInt64(item["CID"]);
                        data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                        data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                        data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                        data.CTIME = Convert.ToDateTime(item["CASSAY_TIME"]);
                        datas.Add(data);
                    }
                }
                else if (characteristic.CTYPE == "2")//物理实验室
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_NP_TEMPLATE>((a, b, c) => new object[] {
                        JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate
                        && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/")
                        }).ToList();
                }
                else if (characteristic.CTYPE == "3")//IPQC
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CSTATE == "A" && a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/")
                        }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                    .Where((a, b, c) => a.CSTATE == "A" && a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                    .Select((a, b, c) => new DATA
                    {
                        CINPUT_VALUE = a.CINPUT_VALUE,
                        CTIME = b.CINSPECT_TIME,
                        CID = a.CID,
                        CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"),
                        CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/")
                    }).ToList();
                }

                //foreach (var item in real_data)
                //{
                //    var data = new DATA();
                //    data.CITEM_NAME = item.CITEM_NAME;
                //    data.CTEMP_NAME = item.CTEMP_NAME;
                //    data.CINPUT_VALUE = item.CINPUT_VALUE1.ToString();
                //    data.CTIME = item.CINPUT_TIME;
                //    data.CREAL_DATA_ID = item.CID;
                //    data.CIS_NG = item.CIS_NG;//是否异常
                //    data.CNG_REASON = item.CNG_REASON;//异常原因
                //    data.CQUALITY_AUDIT_STATUS = item.CQUALITY_AUDIT_STATUS;//异常是否审核
                //    datas.Add(data);
                //}
                if (datas == null || datas.Count == 0)
                {
                    rst.Content = "未查询到任何数据，请修改时间重新查询";
                    rst.Success = false;
                    return rst;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;
                //上控制图中心线
                double up_middleCL = 0;
                //上控制图上限
                double up_upCL = 0;
                //上控制图下限
                double up_lowCL = 0;
                //规格上限
                double u_sl = 0;
                //规格下限
                double l_sl = 0;
                if (characteristic.CSPECIFICATION_UP_LIMIT.ToString().Trim() != "/")
                {
                    u_sl = Convert.ToDouble(characteristic.CSPECIFICATION_UP_LIMIT);//规格上限
                }
                if (characteristic.CSPECIFICATION_LOW_LIMIT.ToString().Trim() != "/")
                {
                    l_sl = Convert.ToDouble(characteristic.CSPECIFICATION_LOW_LIMIT);//规格下限
                }
                //up_lowCL = Convert.ToDouble(characteristic.CUCL_CONTROL_LOW_LIMIT);//上控制图管制下限
                //up_middleCL = Convert.ToDouble(characteristic.CUCL_CONTROL_MIDDLE);//上控制图管制中线
                //up_upCL = Convert.ToDouble(characteristic.CUCL_CONTROL_UP_LIMIT);//上控制图管制上限


                datas = datas.OrderBy(x => x.CTIME).ToList();
                var list = new List<AVERAGE_AND_RANGE>();
                for (var i = 0; i < datas.Count; i++)
                {
                    decimal value = 0;
                    if (!decimal.TryParse(datas[i].CINPUT_VALUE, out value))
                    {
                        rst.Content = "图表生成失败，查询数据集中存在非数字格式";
                        rst.Success = false;
                        return rst;
                    }
                    AVERAGE_AND_RANGE data = new AVERAGE_AND_RANGE();
                    //单值图的均值就是他本身
                    data.X = Convert.ToDouble(datas[i].CINPUT_VALUE);//1,2
                    list.Add(data);
                }

				// 计算上下限
				double[] limitArr = Common.CalcualteLimitInUpBySingleVallue(list.Select(p => p.X).ToArray());
				up_upCL = limitArr[0];
				up_middleCL = limitArr[1];
				up_lowCL = limitArr[2];

				//总平均值
				var X2 = list.Sum(x => x.X) / list.Count();
                double S = 0;
                double S1 = 0;
                var count = datas.Count;
                if (count > 1)
                {
                    foreach (var item in datas)
                    {
                        var a1 = Math.Round(Convert.ToDouble(item.CINPUT_VALUE) - X2, 8, MidpointRounding.AwayFromZero);//检验值-总平均值
                        var a2 = Math.Round(a1 * a1, 8, MidpointRounding.AwayFromZero);//(检验值-总平均值)平方
                        S = S + a2;
                    }
                    var b = Math.Round(S / (list.Count() - 1), 8, MidpointRounding.AwayFromZero);
                    S1 = Math.Round(Math.Sqrt(b), 8, MidpointRounding.AwayFromZero);
                }
                double CPK = 0;
                if (u_sl != 0 && l_sl != 0)
                {
                    double CPU = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                    double CPL = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                    //CPK的值是min(CPU,CPL)
                    CPK = Math.Min(CPU, CPL);
                }
                else if (u_sl != 0)
                {
                    CPK = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                }
                else if (l_sl != 0)
                {
                    CPK = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                }
                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();
                returnData.usl_list = new List<string>();
                returnData.lsl_list = new List<string>();

                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;//规格上限
                double lsl = 0;//规格下限
                double usl_2 = 0;//2倍规格上限
                double lsl_2 = 0;//2倍规格下限
                //规格下限（1倍标准差）
                lsl = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                //规格上限（1倍标准差）
                usl = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                //2倍规格上限（2倍标准差）
                usl_2 = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3), 3, MidpointRounding.AwayFromZero);
                //2倍规格下限（2倍标准差）
                lsl_2 = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
                List<TBL_SPC_DATA_REAL> real_list = new List<TBL_SPC_DATA_REAL>();
                for (var i = 0; i < datas.Count; i++)
                {
                    if (!string.IsNullOrEmpty(datas[i].CTIME.ToString()))
                    {
                        string date = ChangeDate(Convert.ToDateTime(datas[i].CTIME));
                        List<string> dateList = returnData.NameList.Where(x => x == date).ToList();
                        if (dateList.Count > 0)
                        {
                            date = date + "*" + (dateList.Count + 1).ToString();
                        }
                        string Name = date;
                        returnData.NameList.Add(Name);
                        returnData.low_sl.Add(lsl);
                        returnData.up_sl.Add(usl);
                        returnData.up_sl_2.Add(usl_2);
                        returnData.low_sl_2.Add(lsl_2);
                        //管控下限
                        returnData.low_cl.Add(up_lowCL);
                        //管控中线
                        returnData.mI_cl.Add(up_middleCL);
                        //管控上限
                        returnData.up_cl.Add(up_upCL);
                        if (characteristic.CSPECIFICATION_UP_LIMIT.ToString().Trim() != "/")
                        {
                            returnData.usl_list.Add(u_sl.ToString());//规格上限
                        }
                        if (characteristic.CSPECIFICATION_LOW_LIMIT.ToString().Trim() != "/")
                        {
                            returnData.lsl_list.Add(l_sl.ToString());//规格下限
                        }
                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.CID = datas[i].CID;
                        data.Name = date;
                        data.dateTime = Convert.ToDateTime(datas[i].CTIME);
                        data.Value = Convert.ToDouble(datas[i].CINPUT_VALUE);
                        data.CPROCESS_NAME = characteristic.CPROCESS_NAME;
                        data.CWC_NAME = characteristic.CWC_NAME;
                        data.CITEM_NAME = characteristic.CVARIABLE_NAME;
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > up_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        TBL_SPC_DATA_REAL real = new TBL_SPC_DATA_REAL();
                        real.CID = Convert.ToInt64("1" + real.CID.ToString().Substring(1, real.CID.ToString().Length - 1));
                        real.CSOURCE = datas[i].CID;
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CTYPE == 1)
                            {
                                if (data.Value > up_upCL || data.Value < up_lowCL)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CTYPE == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (datas1.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (datas1.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < datas1.Count; j++)
                                    {
                                        if (datas1[j].up_or_down != datas1[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 5)   //连续3个点，有2个点远离中心线2倍标准差
                            {
                                if (i >= 2)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                    var counts = datas1.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                    if (data.Value > usl_2 || data.Value < lsl_2)
                                    {
                                        counts = counts + 1;
                                    }
                                    if (counts >= 2)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 6)    //连续5个点，有4个点远离中心线1倍标准差
                            {
                                if (i >= 4)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                    var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts = counts + 1;
                                    }
                                    if (counts >= 4)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 7)  //连续n点在中心线在1倍标准差之内
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    var counts = datas1.Where(x => x.Value < usl && x.Value > lsl).Count();
                                    if (data.Value < usl && data.Value > lsl)
                                    {
                                        counts = counts + 1;
                                    }
                                    if (counts == Convert.ToInt32(item1.CCOUNT))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之内<br>";
                                    }
                                }
                            }
                            else    //连续n点在中心线的1倍标准差之外
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    var counts = datas1.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts = counts + 1;
                                    }
                                    if (counts == Convert.ToInt32(item1.CCOUNT))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之外<br>";
                                    }
                                }
                            }
                        }
                        real.CVARIABLE_ID = characteristic.CID;
                        real.CVALUE = Convert.ToDecimal(data.Value);
                        real.CINPUT_VALUE1 = Convert.ToDecimal(data.Value);
                        if (data.Color == "(255,0,0)")
                        {
                            real.CIS_NG = "Y";
                            real.CNG_REASON = data.error;
                        }
                        real.CITEM_NAME = datas[i].CITEM_NAME;
                        real.CTEMP_NAME = datas[i].CTEMP_NAME;
                        real.CTYPE = 1;
                        real.CINPUT_TIME = Convert.ToDateTime(datas[i].CTIME);
                        real.CUSER_CREATED = CurrentUserName;
                        if (real.CIS_NG == "Y")
                        {
                            if (real_data != null && real_data.Count > 0)
                            {
                                var dataReal = real_data.Where(x => x.CSOURCE == datas[i].CID).FirstOrDefault();
                                if (dataReal == null)
                                {
                                    real_list.Add(real);
                                }
                                else
                                {
                                    var ngData = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e) => new object[] {
                                    JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME })
                                    .Where((a, b, c, d, e) => a.CID == dataReal.CID)
                                     .Select((a, b, c, d, e) => new TBL_SPC_DATA_REAL
                                     {
                                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME
                                     }).First();
                                    if (ngData != null)
                                    {
                                        data.CCRAFT_AUDIT_TIME = ngData.CCRAFT_AUDIT_TIME;
                                        data.CCRAFT_AUDIT_MAN_NAME = ngData.CCRAFT_AUDIT_MAN_NAME;
                                        data.CCRAFT_AUDIT_STATUS = ngData.CCRAFT_AUDIT_STATUS;
                                        data.CIPQA_AUDIT_TIME = ngData.CIPQA_AUDIT_TIME;
                                        data.CIPQA_AUDIT_MAN_NAME = ngData.CIPQA_AUDIT_MAN_NAME;
                                        data.CIPQA_AUDIT_STATUS = ngData.CIPQA_AUDIT_STATUS;
                                        data.CQA_AUDIT_TIME = ngData.CQA_AUDIT_TIME;
                                        data.CQA_AUDIT_MAN_NAME = ngData.CQA_AUDIT_MAN_NAME;
                                        data.CQA_AUDIT_STATUS = ngData.CQA_AUDIT_STATUS;
                                        data.CQUALITY_AUDIT_TIME = ngData.CQUALITY_AUDIT_TIME;
                                        data.CQUALITY_AUDIT_MAN_NAME = ngData.CQUALITY_AUDIT_MAN_NAME;
                                        data.CQUALITY_AUDIT_STATUS = ngData.CQUALITY_AUDIT_STATUS;
                                        data.CREASON_ANALYSIS = ngData.CREASON_ANALYSIS;
                                        data.CREDRESS_MEASURE = ngData.CREDRESS_MEASURE;
                                    }
                                }
                            }
                            else
                            {
                                real_list.Add(real);
                            }
                        }
                        returnData.value_data.Add(data);
                        value_data_list.Add(data);
                    }
                }
                if (real_list.Count > 0 && characteristic.CSTATUS == 1)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_DATA_REAL>(real_list).ExecuteCommand();
                }
                returnData.CPK = CPK.ToString();
                if (characteristic.CSPECIFICATION_UP_LIMIT.ToString().Trim() == "/")
                {
                    returnData.USL = "";
                }
                else
                {
                    returnData.USL = u_sl.ToString();
                }
                if (characteristic.CSPECIFICATION_LOW_LIMIT.ToString().Trim() == "/")
                {
                    returnData.LSL = "";
                }
                else
                {
                    returnData.LSL = l_sl.ToString();
                }
                returnData.U_UCL = up_upCL.ToString();
                returnData.U_LCL = up_lowCL.ToString();
                returnData.U_MIDDLE = up_middleCL.ToString();
                returnData.L_LCL = characteristic.CLCL_CONTROL_LOW_LIMIT.ToString();
                returnData.L_UCL = characteristic.CLCL_CONTROL_UP_LIMIT.ToString();
                returnData.L_MIDDLE = characteristic.CLCL_CONTROL_MIDDLE.ToString();
                returnData.CPROCESS_NAME = process_name;
                returnData.CWC_NAME = wc_name;
                returnData.CTEMP_NAME = characteristic.CVARIABLE_NAME;
                returnData.CITEM_NAME = "";
                rst.Datas = returnData;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                return rst;
            }
            return rst;
        }
        /// <summary>
        /// SPC单值差值图
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic Get_IMR_Datas1(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (startDate >= DateTime.Now)
                {
                    rst.Content = "开始日期必须小于当前日期";
                    rst.Success = false;
                    return rst;
                }
                if (startDate >= endDate)
                {
                    rst.Content = "开始日期必须小于结束日期·";
                    rst.Success = false;
                    return rst;
                }
                //FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                //if (!rstLimit.Success)
                //{
                //    rst.Success = false;
                //    rst.Content = rstLimit.Content;
                //    return rst;
                //}
                //long limitId = Convert.ToInt64(rstLimit.Datas);

                //每次获取最新的上下限
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(a => a.CVARIABLE_ID == Id).Any())
                {
                    rst.Success = false;
                    rst.Content = "管制特性还未关联项目，请先关联项目";
                    return rst;
                }
                List<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT> limitList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == Id).ToList();
                if (limitList == null || limitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置上下限！";
                    return rst;
                }
                long limitId = limitList[0].CID;

                endDate = endDate.AddDays(1);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_WC>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID && b.CID==limitId, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, d.CPARENT == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       a.CSTATUS,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CWC_NAME, "/")
                   }).First();
                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "管控限制未维护管控上下限值";
                    return rst;
                }
                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE_OF_DISSENT>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 2 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE_OF_DISSENT
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();
                if (rules == null || rules.Count == 0)
                {
                    rst.Content = "管控限制未关联判异规则";
                    rst.Success = false;
                    return rst;
                }
                var datas = new List<DATA>();
                string temp_name = "/";
                string item_name = "/";
                //DateTime dt = Convert.ToDateTime("2023-08-01");
                var real_data = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>()
                    .Where(x => x.CVARIABLE_ID == characteristic.CID && x.CINPUT_TIME >= startDate && x.CINPUT_TIME <= endDate && x.CTYPE == 2)
                    .OrderBy(x => x.CINPUT_TIME, OrderByType.Asc).ToList();
                //if (real_data != null && real_data.Count > 0)
                //{
                //    startDate1 = real_data.OrderByDescending(x => x.CINPUT_TIME).FirstOrDefault().CINPUT_TIME;
                //    startDate1 = startDate1.AddSeconds(1);
                //}
                //else
                //{
                //    if (!DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(x => x.CVARIABLE_ID == characteristic.CID && x.CTYPE == 2).Any())
                //    {
                //        startDate1 = dt;//第一次跑图
                //    }
                //    else
                //    {
                //        rst.Content = "未查询到任何数据，请修改时间重新查询";
                //        rst.Success = false;
                //        return rst;
                //    }
                //}
                if (characteristic.CTYPE == "1")
                {
                    var table = DBProvider.MainDB.Ado.GetDataTable($@"
                    select isnull(a.CRETEST_VALUE,a.CINPUT_VALUE) as CINPUT_VALUE,b.CASSAY_TIME,a.CID,c.CMEDICINE_TANK_NAME,a.CTEMPLATE_ITEM_NAME 
                    from TBL_QM_ASSAY_LOG_ITEM as a
                    inner join TBL_QM_ASSAY_LOG as b on a.CASSAY_LOG_ID=b.CID
                    inner join TBL_QM_MEDICINE_TANK as c on b.CMEDICINE_TANK_ID=c.CID
                    where  b.CASSAY_TIME >= '{startDate}' and b.CASSAY_TIME <= '{endDate}' and b.CTASK_STATUS=1 and a.CINPUT_VALUE!='' and a.CINPUT_VALUE is not null
                    and a.CTEMPLATE_ITEM_CODE = '{characteristic.CITEM_NO}' and c.CMEDICINE_TANK_NO = '{characteristic.CTEMP_NO}'");
                    foreach (DataRow item in table.Rows)
                    {
                        DATA data = new DATA();
                        data.CID = Convert.ToInt64(item["CID"]);
                        data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                        data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                        data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                        data.CTIME = Convert.ToDateTime(item["CASSAY_TIME"]);
                        datas.Add(data);
                    }
                }
                else if (characteristic.CTYPE == "2")
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }
                else
                {
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_NP_TEMPLATE>((a, b, c) => new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Left, b.CTEMPLATE_ID == c.CID })
                        .Where((a, b, c) => a.CSTATE == "A" && a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c) => new DATA { CINPUT_VALUE = a.CINPUT_VALUE, CTIME = b.CINSPECT_TIME, CID = a.CID, CTEMP_NAME = SqlFunc.IsNull(c.CTEMPLATE_NAME, "/"), CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/") }).ToList();
                }
                //foreach (var item in real_data)
                //{
                //    var data = new DATA();
                //    data.CITEM_NAME = item.CITEM_NAME;
                //    data.CTEMP_NAME = item.CTEMP_NAME;
                //    data.CINPUT_VALUE = item.CINPUT_VALUE1.ToString();
                //    data.CTIME = item.CINPUT_TIME;
                //    data.CREAL_DATA_ID = item.CID;
                //    data.CIS_NG = item.CIS_NG;//是否异常
                //    data.CNG_REASON = item.CNG_REASON;//异常原因
                //    data.CQUALITY_AUDIT_STATUS = item.CQUALITY_AUDIT_STATUS;//异常是否审核
                //    datas.Add(data);
                //}
                if (datas == null || datas.Count == 0)
                {
                    rst.Content = "未查询到任何数据，请修改时间重新查询";
                    rst.Success = false;
                    return rst;
                }
                temp_name = datas[0].CTEMP_NAME;
                item_name = datas[0].CITEM_NAME;
                //下控制图中心线
                double low_middleCL = 0;
                //下控制图上限
                //double low_upCL = 0;
                //下控制图下限
                double low_lowCL = 0;
                //low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);//下控制图管制下限
                //low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);//下控制图管制中线
                //low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);//下控制图管制上限
                datas = datas.OrderBy(x => x.CTIME).ToList();
                var list = new List<AVERAGE_AND_RANGE>();
                for (var i = 0; i < datas.Count; i++)
                {
                    decimal value = 0;
                    if (!decimal.TryParse(datas[i].CINPUT_VALUE, out value))
                    {
                        rst.Content = "图表生成失败，查询数据集中存在非数字格式";
                        rst.Success = false;
                        return rst;
                    }
                    AVERAGE_AND_RANGE data = new AVERAGE_AND_RANGE();
                    //均值，单值图的均值就是他本身
                    data.X = Convert.ToDouble(datas[i].CINPUT_VALUE);
                    //极差，单值的极差就是本身减去前一个
                    data.R = 0.0;
                    if (i > 0)
                    {
                        data.R = Math.Abs(Convert.ToDouble(datas[i].CINPUT_VALUE) - Convert.ToDouble(datas[i - 1].CINPUT_VALUE));
                    }
                    data.CTIME = datas[i].CTIME;
                    data.CITEM_NAME = datas[i].CITEM_NAME;
                    data.CTEMP_NAME = datas[i].CTEMP_NAME;
                    data.CIS_NG = datas[i].CIS_NG;
                    data.CNG_REASON = datas[i].CNG_REASON;
                    data.CQUALITY_AUDIT_STATUS = datas[i].CQUALITY_AUDIT_STATUS;
                    //data.CREAL_DATA_ID = datas[i].CREAL_DATA_ID;
                    list.Add(data);
                }
                //总平均值
                var X2 = list.Sum(x => x.X) / list.Count;
                //平均差值
                var R2 = list.Sum(x => x.R) / (list.Count - 1);
                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();
                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;

				double[] limitArr = Common.CalcualteLimitInDownBySingleVallue(list.Select(p => p.X).ToArray());

				// 下图中心线是极差平均值   
				low_middleCL = limitArr[1];

				//规格下限
				lsl = Math.Round(low_middleCL * 0.24333, 3, MidpointRounding.AwayFromZero);
                //规格上限
                usl = Math.Round(low_middleCL * 1.75667, 3, MidpointRounding.AwayFromZero);
                //2倍规格上限
                usl_2 = Math.Round(low_middleCL * 2.51333, 3, MidpointRounding.AwayFromZero);
                //2倍规格下限
                lsl_2 = Math.Round(low_lowCL + ((low_middleCL - low_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
				//管控上限
				//var upcl = Math.Round(low_middleCL * 3.27, 3, MidpointRounding.AwayFromZero);
				var upcl = limitArr[0];

				List<TBL_SPC_DATA_REAL> real_list = new List<TBL_SPC_DATA_REAL>();
                for (var i = 0; i < list.Count; i++)
                {
                    if (!string.IsNullOrEmpty(list[i].CTIME.ToString()))
                    {
                        var date = ChangeDate(Convert.ToDateTime(list[i].CTIME));
                        List<string> dateList = returnData.NameList.Where(x => x == date).ToList();
                        if (dateList.Count > 0)
                        {
                            date = date + "*" + (dateList.Count + 1).ToString();
                        }
                        returnData.NameList.Add(date);
                        //规格下限
                        returnData.low_sl.Add(lsl);
                        //规格上限
                        returnData.up_sl.Add(usl);
                        //2倍规格上限
                        returnData.up_sl_2.Add(usl_2);
                        //2倍规格下限
                        returnData.low_sl_2.Add(lsl_2);
                        //管控下限
                        returnData.low_cl.Add(0.0);
                        //管控中线
                        returnData.mI_cl.Add(low_middleCL);
                        //管控上限
                        returnData.up_cl.Add(upcl);
                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.CID = datas[i].CID;
                        data.Name = date;
                        data.dateTime = Convert.ToDateTime(datas[i].CTIME);
                        data.Value = Math.Round(list[i].R, 3);
                        data.CPROCESS_NAME = characteristic.CPROCESS_NAME;
                        data.CWC_NAME = characteristic.CWC_NAME;
                        data.CITEM_NAME = characteristic.CVARIABLE_NAME;
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > low_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        TBL_SPC_DATA_REAL real = new TBL_SPC_DATA_REAL();
                        real.CID = Convert.ToInt64("2" + real.CID.ToString().Substring(1, real.CID.ToString().Length - 1));
                        real.CSOURCE = datas[i].CID;
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CTYPE == 1)
                            {
                                if (data.Value > upcl || data.Value < 0.0)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CTYPE == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (datas1.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (datas1.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var datas1 = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < datas1.Count; j++)
                                    {
                                        if (datas1[j].up_or_down != datas1[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                        }
                        real.CVARIABLE_ID = characteristic.CID;
                        real.CVALUE = Convert.ToDecimal(data.Value);
                        real.CINPUT_VALUE1 = Convert.ToDecimal(list[i].X);
                        if (data.Color == "(255,0,0)")
                        {
                            real.CIS_NG = "Y";
                            real.CNG_REASON = data.error;
                        }
                        real.CITEM_NAME = list[i].CITEM_NAME;
                        real.CTEMP_NAME = list[i].CTEMP_NAME;
                        real.CTYPE = 2;
                        real.CINPUT_TIME = Convert.ToDateTime(list[i].CTIME);
                        real.CUSER_CREATED = CurrentUserName;
                        if (real.CIS_NG == "Y")
                        {
                            if (real_data != null && real_data.Count > 0)
                            {
                                var dataReal = real_data.Where(x => x.CSOURCE == datas[i].CID).FirstOrDefault();
                                if (dataReal == null)
                                {
                                    real_list.Add(real);
                                }
                                else
                                {
                                    var ngData = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER>((a, b, c, d, e) => new object[] {
                                    JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME })
                                    .Where((a, b, c, d, e) => a.CID == dataReal.CID)
                                     .Select((a, b, c, d, e) => new TBL_SPC_DATA_REAL
                                     {
                                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME
                                     }).First();
                                    if (ngData != null)
                                    {
                                        data.CCRAFT_AUDIT_TIME = ngData.CCRAFT_AUDIT_TIME;
                                        data.CCRAFT_AUDIT_MAN_NAME = ngData.CCRAFT_AUDIT_MAN_NAME;
                                        data.CCRAFT_AUDIT_STATUS = ngData.CCRAFT_AUDIT_STATUS;
                                        data.CIPQA_AUDIT_TIME = ngData.CIPQA_AUDIT_TIME;
                                        data.CIPQA_AUDIT_MAN_NAME = ngData.CIPQA_AUDIT_MAN_NAME;
                                        data.CIPQA_AUDIT_STATUS = ngData.CIPQA_AUDIT_STATUS;
                                        data.CQA_AUDIT_TIME = ngData.CQA_AUDIT_TIME;
                                        data.CQA_AUDIT_MAN_NAME = ngData.CQA_AUDIT_MAN_NAME;
                                        data.CQA_AUDIT_STATUS = ngData.CQA_AUDIT_STATUS;
                                        data.CQUALITY_AUDIT_TIME = ngData.CQUALITY_AUDIT_TIME;
                                        data.CQUALITY_AUDIT_MAN_NAME = ngData.CQUALITY_AUDIT_MAN_NAME;
                                        data.CQUALITY_AUDIT_STATUS = ngData.CQUALITY_AUDIT_STATUS;
                                        data.CREASON_ANALYSIS = ngData.CREASON_ANALYSIS;
                                        data.CREDRESS_MEASURE = ngData.CREDRESS_MEASURE;
                                    }
                                }
                            }
                            else
                            {
                                real_list.Add(real);
                            }
                        }
                        returnData.value_data.Add(data);
                        value_data_list.Add(data);
                    }
                }
                if (real_list.Count > 0 && characteristic.CSTATUS == 1)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_DATA_REAL>(real_list).ExecuteCommand();
                }
                rst.Datas = returnData;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 单值图：通过ID获取数据
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetSpcNgDataById(long Id, int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC>((a, s, b, c, d, e, g, h) => new object[] {
                    JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT==h.CID })
                    .Where((a, s, b, c, d, e, g, h) => a.CTYPE == type && a.CSOURCE == Id)
                     .Select((a, s, b, c, d, e, g, h) => new TBL_SPC_DATA_REAL
                     {
                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                         CPROCESS_NAME = h.CWC_NAME,
                         CWC_NAME = g.CWC_NAME
                     }).First();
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
        /// 单值图：更新异常点
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UpdateNgDatas(TBL_SPC_DATA_REAL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SPC_DATA_REAL entity = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(a => a.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = "记录不存在，请刷新后重试！";
                    return rst;
                }
                entity.CUSER_MODIFIED = CurrentUserName;
                entity.CDATETIME_MODIFIED = DateTime.Now;
                entity.CREASON_ANALYSIS = model.CREASON_ANALYSIS;
                entity.CREDRESS_MEASURE = model.CREDRESS_MEASURE;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_REAL>(entity).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据到数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// SPC均值图
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic Get_Xbar_Datas(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (startDate >= DateTime.Now)
                {
                    rst.Content = "开始日期必须小于当前日期";
                    rst.Success = false;
                    return rst;
                }
                if (startDate >= endDate)
                {
                    rst.Content = "开始日期必须小于结束日期";
                    rst.Success = false;
                    return rst;
                }
                //FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                //if (!rstLimit.Success)
                //{
                //    rst.Success = false;
                //    rst.Content = rstLimit.Content;
                //    return rst;
                //}
                //long limitId = Convert.ToInt64(rstLimit.Datas);

                //每次获取最新的上下限
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(a => a.CVARIABLE_ID == Id).Any())
                {
                    rst.Success = false;
                    rst.Content = "管制特性还未关联项目，请先关联项目";
                    return rst;
                }
                List<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT> limitList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == Id).ToList();
                if (limitList == null || limitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置上下限！";
                    return rst;
                }
                long limitId = limitList[0].CID;

                endDate = endDate.AddDays(1);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_WC>((a, b, c, d, e) => new object[] {
                    JoinType.Left, a.CID == b.CVARIABLE_ID&&b.CID==limitId, JoinType.Left, a.CID == c.CVARIABLE_ID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, d.CPARENT == e.CID })
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,//规格下限
                       a.CSPECIFICATION_UP_LIMIT,//规格上限
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       a.CSTATUS,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CWC_NAME, "/")
                   }).First();
                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "管控限制未维护管控上下限值";
                    return rst;
                }
                string wc_name = "/";
                string process_name = "/";
                string temp_name = "/";
                string item_name = "/";
                wc_name = characteristic.CWC_NAME;
                process_name = characteristic.CPROCESS_NAME;
                //DateTime dt = Convert.ToDateTime("2023-08-01");
                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE_OF_DISSENT>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 1 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE_OF_DISSENT
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();
                if (rules == null || rules.Count == 0)
                {
                    rst.Content = "管控限制未关联判异规则";
                    rst.Success = false;
                    return rst;
                }
                //关联料号表
                var Items = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>().Where(x => x.CVARIABLE_ID == characteristic.CID).ToList();
                if (Items.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "该管控限制没有关联料号，找不到数据计算SPC！";
                    return rst;
                }
                var real_data= DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>()
                    .Where(x => x.CVARIABLE_ID == characteristic.CID && x.CINPUT_TIME >= startDate && x.CINPUT_TIME <= endDate && x.CTYPE == 3)
                    .OrderBy(x => x.CINPUT_TIME, OrderByType.Asc).ToList();
                //if (real_data != null && real_data.Count > 0)
                //{
                //    startDate1 = real_data.OrderByDescending(x => x.CINPUT_TIME).FirstOrDefault().CINPUT_TIME;
                //    startDate1 = Convert.ToDateTime(startDate1.ToString("yyyy-MM-dd")).AddDays(1);//均值图一天只有一条数据，这天数据已经跑完了，所以开始时间要+1天
                //}
                //else
                //{
                //    if (!DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(x => x.CVARIABLE_ID == characteristic.CID).Any())
                //    {
                //        startDate1 = dt;//第一次跑图
                //    }
                //    else
                //    {
                //        rst.Content = "未查询到任何数据，请修改时间重新查询";
                //        rst.Success = false;
                //        return rst;
                //    }
                //}
                var datas = new List<DATA1>();
                if (characteristic.CTYPE == "2")
                {
                    //物理实验室
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE, TBL_BD_ITEM>((a, b, c, d, e) => new object[] {
                        JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Inner,c.CVARIABLE_ID == characteristic.CID && b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID, JoinType.Left, b.CITEM_ID == e.CID })
                        .Where((a, b, c, d, e) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d, e) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CITEM_ID = b.CITEM_ID,
                            CITEM_NO=e.CITEM_NO,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = SqlFunc.IsNull(c.CSEQ, 999)
                        }).MergeTable().OrderBy(x => x.CTIME).ToList();
                }
                else
                {
                    //IPQC
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE, TBL_BD_ITEM>((a, b, c, d, e) => new object[] {
                        JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Inner,c.CVARIABLE_ID == characteristic.CID && b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID, JoinType.Left, b.CITEM_ID == e.CID })
                        .Where((a, b, c, d, e) => a.CSTATE == "A" && a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d,e) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CITEM_ID = b.CITEM_ID,
                            CITEM_NO = e.CITEM_NO,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = SqlFunc.IsNull(c.CSEQ, 999)
                        }).MergeTable()
                        .OrderBy(x => x.CTIME).ToList();
                }
                var datas1 = new List<DATA1>();
                if (datas != null && datas.Count > 0)
                {
                    var datasDistinct = datas.Select(x => x.Date).Distinct().ToList();
                    foreach (var item in datasDistinct)
                    {
                        var data = datas.Where(x => x.Date == item).OrderBy(x => x.CSEQ).FirstOrDefault();//按料号优先级取第一条记录
                        datas1.Add(data);
                    }
                }
                //foreach (var item in real_data)
                //{
                //    DATA1 data1 = new DATA1();
                //    data1.CIS_NG = item.CIS_NG;
                //    data1.CREAL_DATA_ID = item.CID;
                //    data1.CNG_REASON = item.CNG_REASON;
                //    data1.CITEM_NAME = item.CITEM_NAME;
                //    data1.CQUALITY_AUDIT_STATUS = item.CQUALITY_AUDIT_STATUS;
                //    data1.CTEMP_NAME = item.CTEMP_NAME;
                //    //data1.CINPUT_VALUE = item.CINPUT_VALUE1.ToString() + "/" + item.CINPUT_VALUE2.ToString() + "/" + item.CINPUT_VALUE3.ToString() + "/" + item.CINPUT_VALUE4.ToString() + "/" + item.CINPUT_VALUE5.ToString();
                //    data1.CINPUT_VALUE = item.CINPUT_VALUE1.ToString();
                //    if (item.CINPUT_VALUE2 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE2.ToString();
                //    }
                //    if (item.CINPUT_VALUE3 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE3.ToString();
                //    }
                //    if (item.CINPUT_VALUE4 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE4.ToString();
                //    }
                //    if (item.CINPUT_VALUE5 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE5.ToString();
                //    }
                //    if (item.CINPUT_VALUE6 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE6.ToString();
                //    }
                //    data1.CTIME = item.CINPUT_TIME;
                //    data1.Date = item.CINPUT_TIME.ToShortDateString();
                //    datas1.Add(data1);
                //}
                if (datas1 == null || datas1.Count == 0)
                {
                    rst.Content = "未查询到任何数据，请修改时间重新查询";
                    rst.Success = false;
                    return rst;
                }
                temp_name = datas1[0].CTEMP_NAME;
                item_name = datas1[0].CITEM_NAME;
                datas1 = datas1.OrderBy(x => x.CTIME).ToList();
                //上控制图中心线
                double up_middleCL = 0;
                //上控制图上限
                double up_upCL = 0;
                //上控制图下限
                double up_lowCL = 0;
                //规格上限
                double u_sl = 0;
                //规格下限
                double l_sl = 0;
                if (characteristic.CSPECIFICATION_UP_LIMIT != "/")
                {
                    u_sl = Convert.ToDouble(characteristic.CSPECIFICATION_UP_LIMIT);//规格上限
                }
                if (characteristic.CSPECIFICATION_LOW_LIMIT != "/")
                {
                    l_sl = Convert.ToDouble(characteristic.CSPECIFICATION_LOW_LIMIT);//规格下限
                }
                up_lowCL = Convert.ToDouble(characteristic.CUCL_CONTROL_LOW_LIMIT);
                up_middleCL = Convert.ToDouble(characteristic.CUCL_CONTROL_MIDDLE);
                up_upCL = Convert.ToDouble(characteristic.CUCL_CONTROL_UP_LIMIT);
                List<XBar_Value> ValueDatas = new List<XBar_Value>();
                //分割出所有的数值
                foreach (var item in datas1)
                {
                    var values = item.CINPUT_VALUE.Split(new char[] { '/', ';' });
                    if (values.Count() > 0)
                    {
                        foreach (var item1 in values)
                        {
                            double temp = 0;
                            if (Double.TryParse(item1, out temp))
                            {
                                XBar_Value value = new XBar_Value();
                                value.CDATE = item.Date;
                                value.CVALUE = temp;
                                value.CTIME = item.CTIME;
                                value.CTEMP_NAME = item.CTEMP_NAME;
                                value.CITEM_NAME = item.CITEM_NAME;
                                value.CIS_NG = item.CIS_NG;
                                value.CNG_REASON = item.CNG_REASON;
                                value.CREAL_DATA_ID = item.CREAL_DATA_ID;
                                value.CQUALITY_AUDIT_STATUS = item.CQUALITY_AUDIT_STATUS;
                                value.CITEM_ID = item.CITEM_ID;
                                value.CID = item.CID;
                                value.CITEM_NO = item.CITEM_NO;
                                ValueDatas.Add(value);
                            }
                        }
                    }
                }
                var dates = ValueDatas.OrderBy(x => x.CTIME).Select(x => x.CDATE).Distinct().ToList();
                var list = new List<AVERAGE_AND_RANGE1>();
                for (var i = 0; i < dates.Count; i++)
                {
                    AVERAGE_AND_RANGE1 data = new AVERAGE_AND_RANGE1();
                    var values = ValueDatas.Where(x => x.CDATE == dates[i]).ToList();
                    //均值
                    data.X = values.Sum(x => Convert.ToDouble(x.CVALUE)) / values.Count();
                    //极差，均值的极差是子组中的最大值减去最小值
                    var max = values.Max(x => Convert.ToDouble(x.CVALUE));
                    var min = values.Min(x => Convert.ToDouble(x.CVALUE));
                    data.R = max - min;
                    data.CDATE = dates[i];
                    data.CTIME = values[0].CTIME;
                    data.CTEMP_NAME = values[0].CTEMP_NAME;
                    data.CITEM_NAME = values[0].CITEM_NAME;
                    data.CIS_NG = values[0].CIS_NG;
                    data.CNG_REASON = values[0].CNG_REASON;
                    data.CREAL_DATA_ID = values[0].CREAL_DATA_ID;
                    data.CQUALITY_AUDIT_STATUS = values[0].CQUALITY_AUDIT_STATUS;
                    data.CITEM_ID = values[0].CITEM_ID;
                    data.CID = values[0].CID;
                    data.CITEM_NO = values[0].CITEM_NO;
                    list.Add(data);
                }
                var counts = ValueDatas.Count();
                if (counts == 0)
                {
                    rst.Content = "未查询到任何数据，请修改时间重新查询1";
                    rst.Success = false;
                    return rst;
                }
                //总平均值,博敏这边总平均值是所有数值加起来除以所有数值的个数，而不是所有子组平均值加起来在除以子组的个数
                var X2 = ValueDatas.Sum(x => Convert.ToDouble(x.CVALUE)) / counts;
                //计算CPU，博敏这边的CPU计算公式为：(USL-X2)/(3*S),CPL的计算公式是：（X2-LSL）/(3*S)；这里S值得是标准差,所以我们要先算标准差
                //标准差的计算方式是，（每个数值-总平均值）的绝对值再平方一下除以（数据总个数-1），然后累加起来后再开平方
                if (counts < 2)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据，至少需要2条数据才能生成图";
                    return rst;
                }
                double S = 0;
                double S1 = 0;
                if (counts > 1)
                {
                    foreach (var item in ValueDatas)
                    {
                        var a1 = Math.Round(Convert.ToDouble(item.CVALUE) - X2, 8, MidpointRounding.AwayFromZero);
                        //检验值-总平均值
                        var a2 = Math.Round(a1 * a1, 8, MidpointRounding.AwayFromZero);//(检验值-总平均值)平方
                        S = S + a2;
                    }
                    var b = Math.Round(S / (counts - 1), 8, MidpointRounding.AwayFromZero);
                    S1 = Math.Round(Math.Sqrt(b), 8, MidpointRounding.AwayFromZero);
                }
                double CPK = 0;
                if (u_sl != 0 && l_sl != 0)
                {
                    double CPU = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                    double CPL = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                    //CPK的值是min(CPU,CPL)
                    CPK = Math.Min(CPU, CPL);
                }
                else if (u_sl != 0)
                {
                    CPK = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                }
                else if (l_sl != 0)
                {
                    CPK = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                }
                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();
                returnData.usl_list = new List<string>();
                returnData.lsl_list = new List<string>();
                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                //规格下限
                lsl = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                //规格上限
                usl = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3) * 2, 3, MidpointRounding.AwayFromZero);
                //2倍规格上限
                usl_2 = Math.Round(up_upCL - ((up_upCL - up_middleCL) / 3), 3, MidpointRounding.AwayFromZero);
                //2倍规格下限
                lsl_2 = Math.Round(up_lowCL + ((up_middleCL - up_lowCL) / 3), 3, MidpointRounding.AwayFromZero);
                List<TBL_SPC_DATA_REAL> real_list = new List<TBL_SPC_DATA_REAL>();
                for (var i = 0; i < list.Count; i++)
                {
                    if (!string.IsNullOrEmpty(list[i].CDATE.ToString()))
                    {
                        returnData.NameList.Add(list[i].CDATE);
                        returnData.low_sl.Add(lsl);
                        returnData.up_sl.Add(usl);
                        returnData.up_sl_2.Add(usl_2);
                        returnData.low_sl_2.Add(lsl_2);
                        //管控下限
                        returnData.low_cl.Add(up_lowCL);
                        //管控中线
                        returnData.mI_cl.Add(up_middleCL);
                        //管控上限
                        returnData.up_cl.Add(up_upCL);
                        if (characteristic.CSPECIFICATION_UP_LIMIT.ToString().Trim() != "/")
                        {
                            returnData.usl_list.Add(u_sl.ToString());//规格上限
                        }
                        if (characteristic.CSPECIFICATION_LOW_LIMIT.ToString().Trim() != "/")
                        {
                            returnData.lsl_list.Add(l_sl.ToString());//规格下限
                        }
                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.CID = list[i].CID;
                        data.Name = list[i].CDATE;
                        data.dateTime = Convert.ToDateTime(list[i].CTIME);
                        data.Value = Math.Round(list[i].X, 4, MidpointRounding.AwayFromZero);
                        data.CPROCESS_NAME = characteristic.CPROCESS_NAME;
                        data.CWC_NAME = characteristic.CWC_NAME;
                        data.CITEM_NAME = characteristic.CVARIABLE_NAME;
                        data.CITEM_NO = list[i].CITEM_NO;
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > up_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        TBL_SPC_DATA_REAL real = new TBL_SPC_DATA_REAL();
                        real.CID = Convert.ToInt64("3" + real.CID.ToString().Substring(1, real.CID.ToString().Length - 1));
                        real.CITEM_ID = list[i].CITEM_ID;
                        real.CSOURCE = list[i].CID;
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CTYPE == 1)
                            {
                                if (data.Value > up_upCL || data.Value < up_lowCL)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CTYPE == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (value_Datas.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (value_Datas.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < value_Datas.Count; j++)
                                    {
                                        if (value_Datas[j].up_or_down != value_Datas[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 5)   //连续3个点，有2个点远离中心线2倍标准差
                            {
                                if (i >= 2)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 2) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl_2 || x.Value < lsl_2).Count();
                                    if (data.Value > usl_2 || data.Value < lsl_2)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 >= 2)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续3个点，有2个点远离中心线2倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 6)    //连续5个点，有4个点远离中心线1倍标准差
                            {
                                if (i >= 4)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - 4) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 >= 4)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续5个点，有4个点远离中心线1倍标准差<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 7)  //连续n点在中心线在1倍标准差之内
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value < usl && x.Value > lsl).Count();
                                    if (data.Value < usl && data.Value > lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 == Convert.ToInt32(item1.CCOUNT))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之内<br>";
                                    }
                                }
                            }
                            else    //连续n点在中心线的1倍标准差之外
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var value_Datas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    var counts1 = value_Datas.Where(x => x.Value > usl || x.Value < lsl).Count();
                                    if (data.Value > usl || data.Value < lsl)
                                    {
                                        counts1 = counts1 + 1;
                                    }
                                    if (counts1 == Convert.ToInt32(item1.CCOUNT))
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "点在中心线在1倍标准差之外<br>";
                                    }
                                }
                            }
                        }

                        var values = ValueDatas.Where(x => x.CDATE == data.Name).ToList();

                        real.CVARIABLE_ID = characteristic.CID;
                        real.CVALUE = Convert.ToDecimal(data.Value);
                        if (data.Color == "(255,0,0)")
                        {
                            real.CIS_NG = "Y";
                            real.CNG_REASON = data.error;
                        }
                        real.CITEM_NAME = list[i].CITEM_NAME;
                        real.CTEMP_NAME = list[i].CTEMP_NAME;
                        real.CTYPE = 3;
                        real.CINPUT_TIME = Convert.ToDateTime(list[i].CTIME);
                        if (values.Count > 0)
                        {
                            for (int j = 1; j <= values.Count; j++)
                            {
                                if (j == 1)
                                {
                                    real.CINPUT_VALUE1 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 2)
                                {
                                    real.CINPUT_VALUE2 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 3)
                                {
                                    real.CINPUT_VALUE3 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 4)
                                {
                                    real.CINPUT_VALUE4 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 5)
                                {
                                    real.CINPUT_VALUE5 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 6)
                                {
                                    real.CINPUT_VALUE6 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        real.CUSER_CREATED = CurrentUserName;
                        if (real.CIS_NG == "Y")
                        {
                            if (real_data != null && real_data.Count > 0)
                            {
                                var dataReal = real_data.Where(x => x.CSOURCE == datas[i].CID).FirstOrDefault();
                                if (dataReal == null)
                                {
                                    real_list.Add(real);
                                }
                                else
                                {
                                    var ngData = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_ITEM>((a, b, c, d, e, f) => new object[] {
                                    JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CITEM_ID == f.CID })
                                    .Where((a, b, c, d, e, f) => a.CID == dataReal.CID)
                                     .Select((a, b, c, d, e, f) => new TBL_SPC_DATA_REAL
                                     {
                                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                         CITEM_NO=f.CITEM_NO,
                                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME
                                     }).First();
                                    if (ngData != null)
                                    {
                                        data.CCRAFT_AUDIT_TIME = ngData.CCRAFT_AUDIT_TIME;
                                        data.CCRAFT_AUDIT_MAN_NAME = ngData.CCRAFT_AUDIT_MAN_NAME;
                                        data.CCRAFT_AUDIT_STATUS = ngData.CCRAFT_AUDIT_STATUS;
                                        data.CIPQA_AUDIT_TIME = ngData.CIPQA_AUDIT_TIME;
                                        data.CIPQA_AUDIT_MAN_NAME = ngData.CIPQA_AUDIT_MAN_NAME;
                                        data.CIPQA_AUDIT_STATUS = ngData.CIPQA_AUDIT_STATUS;
                                        data.CQA_AUDIT_TIME = ngData.CQA_AUDIT_TIME;
                                        data.CQA_AUDIT_MAN_NAME = ngData.CQA_AUDIT_MAN_NAME;
                                        data.CQA_AUDIT_STATUS = ngData.CQA_AUDIT_STATUS;
                                        data.CQUALITY_AUDIT_TIME = ngData.CQUALITY_AUDIT_TIME;
                                        data.CQUALITY_AUDIT_MAN_NAME = ngData.CQUALITY_AUDIT_MAN_NAME;
                                        data.CQUALITY_AUDIT_STATUS = ngData.CQUALITY_AUDIT_STATUS;
                                        data.CREASON_ANALYSIS = ngData.CREASON_ANALYSIS;
                                        data.CREDRESS_MEASURE = ngData.CREDRESS_MEASURE;
                                        data.CITEM_NO = ngData.CITEM_NO;
                                    }
                                }
                            }
                            else
                            {
                                real_list.Add(real);
                            }
                        }
                        returnData.value_data.Add(data);
                        value_data_list.Add(data);
                    }
                }
                if (real_list.Count > 0 && characteristic.CSTATUS == 1)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_DATA_REAL>(real_list).ExecuteCommand();
                }
                returnData.CPK = CPK.ToString();
                if (characteristic.CSPECIFICATION_UP_LIMIT.ToString().Trim() == "/")
                {
                    returnData.USL = "";
                }
                else
                {
                    returnData.USL = u_sl.ToString();
                }
                if (characteristic.CSPECIFICATION_LOW_LIMIT.ToString().Trim() == "/")
                {
                    returnData.LSL = "";
                }
                else
                {
                    returnData.LSL = l_sl.ToString();
                }
                returnData.U_UCL = up_upCL.ToString();
                returnData.U_LCL = up_lowCL.ToString();
                returnData.U_MIDDLE = up_middleCL.ToString();
                returnData.L_LCL = characteristic.CLCL_CONTROL_LOW_LIMIT.ToString();
                returnData.L_UCL = characteristic.CLCL_CONTROL_UP_LIMIT.ToString();
                returnData.L_MIDDLE = characteristic.CLCL_CONTROL_MIDDLE.ToString();
                returnData.CPROCESS_NAME = process_name;
                returnData.CWC_NAME = wc_name;
                returnData.CTEMP_NAME = characteristic.CVARIABLE_NAME;
                returnData.CITEM_NAME = "";
                rst.Success = true;
                rst.Datas = returnData;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// SPC均值极差图
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic Get_Xbar_Datas1(long Id, DateTime startDate, DateTime endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (startDate >= DateTime.Now)
                {
                    rst.Content = "开始日期必须小于当前日期";
                    rst.Success = false;
                    return rst;
                }
                if (startDate >= endDate)
                {
                    rst.Content = "开始日期必须小于结束日期·";
                    rst.Success = false;
                    return rst;
                }
                //FunctionResult rstLimit = GetLimitId(Id, startDate, endDate);
                //if (!rstLimit.Success)
                //{
                //    rst.Success = false;
                //    rst.Content = rstLimit.Content;
                //    return rst;
                //}
                //long limitId = Convert.ToInt64(rstLimit.Datas);

                //每次获取最新的上下限
                if (!DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>().Where(a => a.CVARIABLE_ID == Id).Any())
                {
                    rst.Success = false;
                    rst.Content = "管制特性还未关联项目，请先关联项目";
                    return rst;
                }
                List<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT> limitList = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT>().Where(a => a.CSTATE == "A" && a.CVARIABLE_ID == Id).ToList();
                if (limitList == null || limitList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "管控限制还未设置上下限！";
                    return rst;
                }
                long limitId = limitList[0].CID;

                endDate = endDate.AddDays(1);
                var characteristic = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SPC_CONTROL_CHARACTERISTIC_LIMIT, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_BD_WC, TBL_BD_WC>((a, b, c, d, e) => new object[] {
                    JoinType.Inner, a.CID == b.CVARIABLE_ID&&b.CID==limitId, JoinType.Left, a.CID == c.CVARIABLE_ID,
                    JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, d.CPARENT == e.CID})
                    .Where((a, b, c, d, e) => a.CID == Id)
                   .Select((a, b, c, d, e) => new
                   {
                       a.CID,
                       a.CVARIABLE_CODE,
                       a.CVARIABLE_NAME,
                       a.CSPECIFICATION_LOW_LIMIT,
                       a.CSPECIFICATION_UP_LIMIT,
                       b.CCONTROL_METHOD,
                       a.CPROCESS_ID,
                       a.CWC_ID,
                       b.CUCL_CONTROL_UP_LIMIT,
                       b.CUCL_CONTROL_LOW_LIMIT,
                       b.CUCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_LOW_LIMIT,
                       b.CLCL_CONTROL_MIDDLE,
                       b.CLCL_CONTROL_UP_LIMIT,
                       c.CTEMP_NO,
                       c.CITEM_NO,
                       c.CTYPE,
                       a.CSTATUS,
                       CWC_NAME = SqlFunc.IsNull(d.CWC_NAME, "/"),
                       CPROCESS_NAME = SqlFunc.IsNull(e.CWC_NAME, "/")
                   }).First();
                if (characteristic == null)
                {
                    rst.Success = false;
                    rst.Content = "管控限制未维护管控上下限值";
                    return rst;
                }
                string temp_name = "/";
                string item_name = "/";
                DateTime dt = Convert.ToDateTime("2023-08-01");
                //判异规则
                var rules = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_RULE_LINK, TBL_SPC_RULE_OF_DISSENT>((a, b) => new object[] { JoinType.Inner, a.CRULE_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == 2 && a.CSTATE == "A" && a.CVARIABLE_ID == characteristic.CID)
                    .Select((a, b) => new TBL_SPC_RULE_OF_DISSENT
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                    }).ToList();
                if (rules == null || rules.Count == 0)
                {
                    rst.Content = "管控限制未关联判异规则";
                    rst.Success = false;
                    return rst;
                }
                var real_data = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>()
                    .Where(x => x.CVARIABLE_ID == characteristic.CID && x.CINPUT_TIME >= startDate && x.CINPUT_TIME <= endDate && x.CTYPE == 4)
                    .OrderBy(x => x.CINPUT_TIME, OrderByType.Asc).ToList();
                //if (real_data != null && real_data.Count > 0)
                //{
                //    startDate1 = real_data.OrderByDescending(x => x.CINPUT_TIME).FirstOrDefault().CINPUT_TIME;
                //    startDate1 = Convert.ToDateTime(startDate1.ToString("yyyy-MM-dd")).AddDays(1);//均值图一天只有一条数据，这天数据已经跑完了，所以开始时间要+1天
                //}
                //else
                //{
                //    if (!DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(x => x.CVARIABLE_ID == characteristic.CID).Any())
                //    {
                //        startDate1 = dt;//第一次跑图
                //    }
                //    else
                //    {
                //        rst.Content = "未查询到任何数据，请修改时间重新查询";
                //        rst.Success = false;
                //        return rst;
                //    }
                //}
                //关联料号表
                var Items = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK>().Where(x => x.CVARIABLE_ID == characteristic.CID).ToList();
                if (Items.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "该管控限制没有关联料号，找不到数据计算SPC！";
                    return rst;
                }
                var datas = new List<DATA1>();
                if (characteristic.CTYPE == "2")
                {
                    //物理实验室
                    datas = DBProvider.MainDB.Queryable<TBL_QM_PL_LOG_ITEM, TBL_QM_PL_LOG, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE, TBL_BD_ITEM>((a, b, c, d, e) =>
                    new object[] { JoinType.Inner, a.CPL_LOG_ID == b.CID, JoinType.Inner, c.CVARIABLE_ID == characteristic.CID && b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID, JoinType.Left, b.CITEM_ID == e.CID })
                        .Where((a, b, c, d, e) => a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d, e) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CITEM_ID = b.CITEM_ID,
                            CITEM_NO=e.CITEM_NO,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = SqlFunc.IsNull(c.CSEQ, 999)
                        })
                        .MergeTable().OrderBy(x => x.CTIME).ToList();
                }
                else
                {
                    //IPQC
                    datas = DBProvider.MainDB.Queryable<TBL_QM_INSPECTION_RECORD_ITEM, TBL_QM_INSPECT_RECORD, TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK, TBL_NP_TEMPLATE, TBL_BD_ITEM>((a, b, c, d, e) =>
                    new object[] { JoinType.Inner, a.CINSPECTION_RECORD_ID == b.CID, JoinType.Inner, c.CVARIABLE_ID == characteristic.CID && b.CITEM_ID == c.CITEM_ID, JoinType.Left, b.CTEMPLATE_ID == d.CID, JoinType.Left, b.CITEM_ID == e.CID })
                        .Where((a, b, c, d, e) => a.CSTATE == "A" && a.CTEMPLATE_ITEM_CODE == characteristic.CITEM_NO && b.CINSPECT_TIME >= startDate && b.CINSPECT_TIME <= endDate && SqlFunc.IsNullOrEmpty(a.CINPUT_VALUE) == false)
                        .Select((a, b, c, d, e) => new DATA1
                        {
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CTIME = b.CINSPECT_TIME,
                            CID = a.CID,
                            CITEM_ID = b.CITEM_ID,
                            CITEM_NO = e.CITEM_NO,
                            CTEMP_NAME = SqlFunc.IsNull(d.CTEMPLATE_NAME, "/"),
                            CITEM_NAME = SqlFunc.IsNull(a.CTEMPLATE_ITEM_NAME, "/"),
                            Date = SqlFunc.ToDate(b.CINSPECT_TIME).ToString("yyyy-MM-dd"),
                            CSEQ = SqlFunc.IsNull(c.CSEQ, 999)
                        }).MergeTable().OrderBy(x => x.CTIME).ToList();
                }
                var datas1 = new List<DATA1>();
                if (datas != null && datas.Count > 0)
                {
                    var datasDistinct = datas.Select(x => x.Date).Distinct().ToList();
                    foreach (var item in datasDistinct)
                    {
                        var data = datas.Where(x => x.Date == item).OrderBy(x => x.CSEQ).FirstOrDefault();//按料号优先级取第一条记录
                        datas1.Add(data);
                    }
                }
                //foreach (var item in real_data)
                //{
                //    DATA1 data1 = new DATA1();
                //    data1.CIS_NG = item.CIS_NG;
                //    data1.CREAL_DATA_ID = item.CID;
                //    data1.CNG_REASON = item.CNG_REASON;
                //    data1.CITEM_NAME = item.CITEM_NAME;
                //    data1.CQUALITY_AUDIT_STATUS = item.CQUALITY_AUDIT_STATUS;
                //    data1.CTEMP_NAME = item.CTEMP_NAME;
                //    //data1.CINPUT_VALUE = item.CINPUT_VALUE1.ToString() + "/" + item.CINPUT_VALUE2.ToString() + "/" + item.CINPUT_VALUE3.ToString() + "/" + item.CINPUT_VALUE4.ToString() + "/" + item.CINPUT_VALUE5.ToString();
                //    data1.CINPUT_VALUE = item.CINPUT_VALUE1.ToString();
                //    if (item.CINPUT_VALUE2 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE2.ToString();
                //    }
                //    if (item.CINPUT_VALUE3 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE3.ToString();
                //    }
                //    if (item.CINPUT_VALUE4 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE4.ToString();
                //    }
                //    if (item.CINPUT_VALUE5 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE5.ToString();
                //    }
                //    if (item.CINPUT_VALUE6 != 0)
                //    {
                //        data1.CINPUT_VALUE = data1.CINPUT_VALUE + "/" + item.CINPUT_VALUE6.ToString();
                //    }
                //    data1.CTIME = item.CINPUT_TIME;
                //    data1.Date = item.CINPUT_TIME.ToShortDateString();
                //    datas1.Add(data1);
                //}
                if (datas1 == null || datas1.Count == 0)
                {
                    return "未查询到任何数据";
                }
                temp_name = datas1[0].CTEMP_NAME;
                item_name = datas1[0].CITEM_NAME;
                datas1 = datas1.OrderBy(x => x.CTIME).ToList();
                //下控制图中心线
                double low_middleCL = 0;
                //下控制图上限
                double low_upCL = 0;
                //下控制图下限
                //double low_lowCL = 0;
                low_upCL = Convert.ToDouble(characteristic.CLCL_CONTROL_UP_LIMIT);
                low_middleCL = Convert.ToDouble(characteristic.CLCL_CONTROL_MIDDLE);
                //low_lowCL = Convert.ToDouble(characteristic.CLCL_CONTROL_LOW_LIMIT);
                List<XBar_Value> ValueDatas = new List<XBar_Value>();
                //分割出所有的数值
                foreach (var item in datas1)
                {
                    var values = item.CINPUT_VALUE.Split(new char[] { ';', '/' });
                    if (values.Count() > 0)
                    {
                        foreach (var item1 in values)
                        {
                            double temp = 0;
                            if (Double.TryParse(item1, out temp))
                            {
                                XBar_Value value = new XBar_Value();
                                value.CDATE = item.Date;
                                value.CVALUE = temp;
                                value.CTIME = item.CTIME;
                                value.CTEMP_NAME = item.CTEMP_NAME;
                                value.CITEM_NAME = item.CITEM_NAME;
                                value.CIS_NG = item.CIS_NG;
                                value.CNG_REASON = item.CNG_REASON;
                                value.CREAL_DATA_ID = item.CREAL_DATA_ID;
                                value.CQUALITY_AUDIT_STATUS = item.CQUALITY_AUDIT_STATUS;
                                value.CITEM_ID = item.CITEM_ID;
                                value.CID = item.CID;
                                value.CITEM_NO = item.CITEM_NO;
                                ValueDatas.Add(value);
                            }
                        }
                    }
                }
                var dates = ValueDatas.OrderBy(x => x.CTIME).Select(x => x.CDATE).Distinct().ToList();
                var list = new List<AVERAGE_AND_RANGE1>();
                for (var i = 0; i < dates.Count; i++)
                {
                    AVERAGE_AND_RANGE1 data = new AVERAGE_AND_RANGE1();
                    var values = ValueDatas.Where(x => x.CDATE == dates[i]).ToList();
                    //均值
                    data.X = values.Sum(x => Convert.ToDouble(x.CVALUE)) / values.Count();
                    //极差，均值的极差是子组中的最大值减去最小值
                    var max = values.Max(x => Convert.ToDouble(x.CVALUE));
                    var min = values.Min(x => Convert.ToDouble(x.CVALUE));
                    data.R = max - min;
                    data.CDATE = dates[i];
                    data.CTIME = values[0].CTIME;
                    data.CTEMP_NAME = values[0].CTEMP_NAME;
                    data.CITEM_NAME = values[0].CITEM_NAME;
                    data.CIS_NG = values[0].CIS_NG;
                    data.CNG_REASON = values[0].CNG_REASON;
                    data.CREAL_DATA_ID = values[0].CREAL_DATA_ID;
                    data.CQUALITY_AUDIT_STATUS = values[0].CQUALITY_AUDIT_STATUS;
                    data.CITEM_ID = values[0].CITEM_ID;
                    data.CID = values[0].CID;
                    data.CITEM_NO = values[0].CITEM_NO;
                    list.Add(data);
                }
                var counts = ValueDatas.Count();
                if (counts == 0)
                {
                    rst.Content = "未查询到任何数据，请修改时间重新查询";
                    rst.Success = false;
                    return rst;
                }
                if (counts < 2)
                {
                    rst.Success = false;
                    rst.Content = "未找到数据，至少需要2条数据才能生成图";
                    return rst;
                }
                RETURN_DATA returnData = new RETURN_DATA();
                returnData.NameList = new List<string>();
                returnData.value_data = new List<Value_Data>();
                returnData.low_sl = new List<double>();
                returnData.low_cl = new List<double>();
                returnData.mI_cl = new List<double>();
                returnData.up_cl = new List<double>();
                returnData.up_sl = new List<double>();
                returnData.up_sl_2 = new List<double>();
                returnData.low_sl_2 = new List<double>();
                List<Value_Data> value_data_list = new List<Value_Data>();
                double usl = 0;
                double lsl = 0;
                double usl_2 = 0;
                double lsl_2 = 0;
                //规格下限
                lsl = Math.Round(low_middleCL * 0.63, 3, MidpointRounding.AwayFromZero);
                //规格上限
                usl = Math.Round(low_middleCL * 1.37, 3, MidpointRounding.AwayFromZero);
                //2倍规格上限
                usl_2 = Math.Round(low_middleCL * 1.74, 3, MidpointRounding.AwayFromZero);
                //2倍规格下限
                lsl_2 = Math.Round(low_middleCL * 0.26, 3, MidpointRounding.AwayFromZero);
                //管控下限
                //因为博敏这边是使用默认的录入值,并且不录入下控制图的上下限，只录入中线，而且系数是写死的，所以不使用上面计算的管控上线，重新计算过，移植到到其他项目就需要使用上面公式：D3*R2计算的
                //low_lowCL = 0.0;
                //管控上限
                low_upCL = Math.Round(low_middleCL * 2.11, 3, MidpointRounding.AwayFromZero);
                List<TBL_SPC_DATA_REAL> real_list = new List<TBL_SPC_DATA_REAL>();
                for (var i = 0; i < list.Count; i++)
                {
                    if (!string.IsNullOrEmpty(list[i].CDATE.ToString()))
                    {
                        returnData.NameList.Add(list[i].CDATE);
                        //规格下限
                        returnData.low_sl.Add(lsl);
                        //规格上限
                        returnData.up_sl.Add(usl);
                        //2倍规格上限
                        returnData.up_sl_2.Add(usl_2);
                        //2倍规格下限
                        returnData.low_sl_2.Add(lsl_2);
                        //管控下限
                        //因为博敏这边是使用默认的录入值,并且不录入下控制图的上下限，只录入中线，而且系数是写死的，所以不使用上面计算的管控上线，重新计算过，移植到到其他项目就需要使用上面公式：D3*R2计算的
                        returnData.low_cl.Add(0.0);
                        //管控中线
                        returnData.mI_cl.Add(low_middleCL);
                        //管控上限
                        var upcl = Math.Round(low_middleCL * 2.11, 3, MidpointRounding.AwayFromZero);
                        returnData.up_cl.Add(upcl);

                        Value_Data data = new Value_Data();
                        data.seq = i;
                        data.CID = list[i].CID;
                        data.Name = list[i].CDATE;
                        data.dateTime = Convert.ToDateTime(list[i].CTIME);
                        data.Value = Math.Round(list[i].R, 3);
                        data.CPROCESS_NAME = characteristic.CPROCESS_NAME;
                        data.CWC_NAME = characteristic.CWC_NAME;
                        data.CITEM_NAME = characteristic.CVARIABLE_NAME;
                        data.CITEM_NO = list[i].CITEM_NO;
                        if (i > 0)
                        {
                            var a = value_data_list[i - 1];
                            if (a.Value > data.Value)
                            {
                                data.up_or_down = "down";
                            }
                            else
                            {
                                data.up_or_down = "up";
                            }
                        }
                        if (data.Value > low_middleCL)
                        {
                            data.side = "top";
                        }
                        else
                        {
                            data.side = "bot";
                        }
                        TBL_SPC_DATA_REAL real = new TBL_SPC_DATA_REAL();
                        real.CID = Convert.ToInt64("4" + real.CID.ToString().Substring(1, real.CID.ToString().Length - 1));
                        real.CITEM_ID = list[i].CITEM_ID;
                        real.CSOURCE = list[i].CID;
                        foreach (var item1 in rules)
                        {
                            //一个点远离中心线超过3倍标准差,在这里指的是超过管控限制上限，并不是规格线
                            if (item1.CTYPE == 1)
                            {
                                if (data.Value > low_upCL || data.Value < 0.0)
                                {
                                    data.Color = "(255,0,0)";
                                    data.error = data.error + "一个点远离中心线超过3倍标准差<br>";
                                }
                            }
                            else if (item1.CTYPE == 2)  //连续n个点位于中心线一侧
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (valueDatas.Any(x => x.side != data.side) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点位于中心线一侧<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 3)   //连续n个点持续上升或下降
                            {
                                if (i >= Convert.ToInt32(item1.CCOUNT) - 1)
                                {
                                    //获取前n-1个点的数据
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - Convert.ToInt32(item1.CCOUNT) + 1) && x.seq < i).ToList();
                                    if (valueDatas.Any(x => x.up_or_down != data.up_or_down) == false)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续" + item1.CCOUNT + "个点持续上升或下降<br>";
                                    }
                                }
                            }
                            else if (item1.CTYPE == 4)//连续14个点交互升降
                            {
                                if (i >= 13)
                                {
                                    var valueDatas = value_data_list.Where(x => x.seq >= (i - 13) && x.seq < i).ToList();
                                    var is_true = false;
                                    for (int j = 1; j < valueDatas.Count; j++)
                                    {
                                        if (valueDatas[j].up_or_down != valueDatas[j - 1].up_or_down)
                                        {
                                            is_true = true;
                                        }
                                        else
                                        {
                                            is_true = false;
                                            break;
                                        }
                                    }
                                    if (is_true == true)
                                    {
                                        data.Color = "(255,0,0)";
                                        data.error = data.error + "连续14个点交互升降<br>";
                                    }
                                }
                            }
                        }

                        var values = ValueDatas.Where(x => x.CDATE == data.Name).ToList();
                        real.CVARIABLE_ID = characteristic.CID;
                        real.CVALUE = Convert.ToDecimal(data.Value);
                        if (data.Color == "(255,0,0)")
                        {
                            real.CIS_NG = "Y";
                            real.CNG_REASON = data.error;
                        }
                        real.CITEM_NAME = list[i].CITEM_NAME;
                        real.CTEMP_NAME = list[i].CTEMP_NAME;
                        real.CTYPE = 4;
                        real.CINPUT_TIME = Convert.ToDateTime(list[i].CTIME);
                        if (values.Count > 0)
                        {
                            for (int j = 1; j <= values.Count; j++)
                            {
                                if (j == 1)
                                {
                                    real.CINPUT_VALUE1 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 2)
                                {
                                    real.CINPUT_VALUE2 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 3)
                                {
                                    real.CINPUT_VALUE3 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 4)
                                {
                                    real.CINPUT_VALUE4 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 5)
                                {
                                    real.CINPUT_VALUE5 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else if (j == 6)
                                {
                                    real.CINPUT_VALUE6 = Convert.ToDecimal(values[j - 1].CVALUE);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        real.CUSER_CREATED = CurrentUserName;
                        if (real.CIS_NG == "Y")
                        {
                            if (real_data != null && real_data.Count > 0)
                            {
                                var dataReal = real_data.Where(x => x.CSOURCE == list[i].CID).FirstOrDefault();
                                if (dataReal == null)
                                {
                                    real_list.Add(real);
                                }
                                else
                                {
                                    var ngData = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_ITEM>((a, b, c, d, e, f) => new object[] {
                                    JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, a.CITEM_ID == f.CID })
                                    .Where((a, b, c, d, e, f) => a.CID == dataReal.CID)
                                     .Select((a, b, c, d, e, f) => new TBL_SPC_DATA_REAL
                                     {
                                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                         CITEM_NO = f.CITEM_NO,
                                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME
                                     }).First();
                                    if (ngData != null)
                                    {
                                        data.CCRAFT_AUDIT_TIME = ngData.CCRAFT_AUDIT_TIME;
                                        data.CCRAFT_AUDIT_MAN_NAME = ngData.CCRAFT_AUDIT_MAN_NAME;
                                        data.CCRAFT_AUDIT_STATUS = ngData.CCRAFT_AUDIT_STATUS;
                                        data.CIPQA_AUDIT_TIME = ngData.CIPQA_AUDIT_TIME;
                                        data.CIPQA_AUDIT_MAN_NAME = ngData.CIPQA_AUDIT_MAN_NAME;
                                        data.CIPQA_AUDIT_STATUS = ngData.CIPQA_AUDIT_STATUS;
                                        data.CQA_AUDIT_TIME = ngData.CQA_AUDIT_TIME;
                                        data.CQA_AUDIT_MAN_NAME = ngData.CQA_AUDIT_MAN_NAME;
                                        data.CQA_AUDIT_STATUS = ngData.CQA_AUDIT_STATUS;
                                        data.CQUALITY_AUDIT_TIME = ngData.CQUALITY_AUDIT_TIME;
                                        data.CQUALITY_AUDIT_MAN_NAME = ngData.CQUALITY_AUDIT_MAN_NAME;
                                        data.CQUALITY_AUDIT_STATUS = ngData.CQUALITY_AUDIT_STATUS;
                                        data.CREASON_ANALYSIS = ngData.CREASON_ANALYSIS;
                                        data.CREDRESS_MEASURE = ngData.CREDRESS_MEASURE;
                                        data.CITEM_NO = ngData.CITEM_NO;
                                    }
                                }
                            }
                            else
                            {
                                real_list.Add(real);
                            }
                        }
                        returnData.value_data.Add(data);
                        value_data_list.Add(data);
                    }
                }
                if (real_list.Count > 0 && characteristic.CSTATUS == 1)
                {
                    DBProvider.MainDB.Insertable<TBL_SPC_DATA_REAL>(real_list).ExecuteCommand();
                }
                rst.Success = true;
                rst.Datas = returnData;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 均值图：通过ID获取数据
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetSpcNgDataById1(long Id, int type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC, TBL_BD_WC, TBL_BD_ITEM>((a, s, b, c, d, e, g, h, i) => new object[] {
                    JoinType.Inner, a.CVARIABLE_ID == s.CID, JoinType.Left, a.CCRAFT_AUDIT_MAN == b.CUSER_NAME, JoinType.Left, a.CIPQA_AUDIT_MAN == c.CUSER_NAME,
                    JoinType.Left, a.CQA_AUDIT_MAN == d.CUSER_NAME, JoinType.Left, a.CQUALITY_AUDIT_MAN == e.CUSER_NAME, JoinType.Left, s.CWC_ID == g.CID, JoinType.Left, g.CPARENT == h.CID, JoinType.Left, a.CITEM_ID == i.CID  })
                    .Where((a, s, b, c, d, e, g, h, i) => a.CTYPE == type && a.CSOURCE == Id)
                     .Select((a, s, b, c, d, e, g, h, i) => new TBL_SPC_DATA_REAL
                     {
                         CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                         CCRAFT_AUDIT_MAN_NAME = b.CDISPLAY_NAME,
                         CIPQA_AUDIT_MAN_NAME = c.CDISPLAY_NAME,
                         CQA_AUDIT_MAN_NAME = d.CDISPLAY_NAME,
                         CQUALITY_AUDIT_MAN_NAME = e.CDISPLAY_NAME,
                         CPROCESS_NAME = h.CWC_NAME,
                         CWC_NAME = g.CWC_NAME,
                         CITEM_NO = i.CITEM_NO
                     }).First();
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
        /// 均值图：更新异常点
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic UpdateNgDatas1(TBL_SPC_DATA_REAL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SPC_DATA_REAL entity = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL>().Where(a => a.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = "记录不存在，请刷新后重试！";
                    return rst;
                }
                entity.CUSER_MODIFIED = CurrentUserName;
                entity.CDATETIME_MODIFIED = DateTime.Now;
                entity.CREASON_ANALYSIS = model.CREASON_ANALYSIS;
                entity.CREDRESS_MEASURE = model.CREDRESS_MEASURE;
                var result = DBProvider.MainDB.Updateable<TBL_SPC_DATA_REAL>(entity).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据到数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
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
