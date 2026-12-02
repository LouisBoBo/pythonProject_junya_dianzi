using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using System.Diagnostics.Metrics;
using System.Net;
using System.Reflection.PortableExecutable;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CI.Server.Plugins.PCB.SPC
{
    /// <summary>
    /// CPK管控服务
    /// </summary>
    [Route("api/spc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class CPKController : BaseRepository<TBL_BD_ITEM>
    {
        public CPKController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        public string DateTimeByWeekAndYear(int week, int year)
        {
            //获取当前年第一天
            DateTime someTime = Convert.ToDateTime(year.ToString() + "-01-01");
            int i = someTime.DayOfWeek - DayOfWeek.Monday;
            if (i == -1) i = 6;// i值 > = 0 ，因为枚举原因，Sunday排在最前，此时Sunday-Monday=-1，必须+7=6。
            TimeSpan ts = new TimeSpan(i, 0, 0, 0);

            //获取第N周的星期一
            var someTime1 = someTime.Subtract(ts).AddDays((week - 1) * 7);
            //获得星期几
            var someTime2 = someTime1.AddDays(7);
            //返回这一周的开始日期和结束日期
            return someTime1.ToString("yyyy-MM-dd") + ";" + someTime2.ToString("yyyy-MM-dd");
        } 
        public static int MaxWeekOfYear(int year)
        {
            if (year < 1 || year > 9999)
                throw new ArgumentException("illegal year", "year");
            int maxDays = (DateTime.IsLeapYear(year) ? 366 : 365);
            DayOfWeek firstDayOfWeek = new DateTime(year, 1, 1).DayOfWeek;
            int beforeFirstSunday = (7 - Convert.ToInt32(firstDayOfWeek)) % 7;
            int remainDays = maxDays - beforeFirstSunday;
            int ret = (beforeFirstSunday % 7 == 0 ? 0 : 1);
            ret += (remainDays / 7);
            ret += (remainDays % 7 == 0 ? 0 : 1);
            return ret;
        }
        /// <summary>
        /// 获取月和周
        /// </summary>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetMonthOrWeek(string type, int year)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<MONTH_OR_WEEK_COUNT> datas = new List<MONTH_OR_WEEK_COUNT>();
                if (type == "MONTH")
                {
                    for (int i = 1; i <= 12; i++)
                    {
                        var data = new MONTH_OR_WEEK_COUNT();
                        data.Month_Or_Week = i;
                        datas.Add(data);
                    }
                }
                else
                {
                    var total = MaxWeekOfYear(year);
                    for (int i = 1; i <= total; i++)
                    {
                        var data = new MONTH_OR_WEEK_COUNT();
                        data.Month_Or_Week = i;
                        datas.Add(data);
                    }
                }
                rst.Success = true;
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
        /// 单值CPK管控
        /// </summary>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <param name="monthOrWeek"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetSampleMonthCpk(string type, int year, int monthOrWeek)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var startDate = "";
                //实际结束日期要大一天，方便数据查询
                var endDate = "";
                string cendDate = "";
                string cstartDate = "";
                string ctype = "";
                if (type == "MONTH")
                {
                    startDate = year.ToString() + "-" + monthOrWeek.ToString() + "-01";
                    endDate = Convert.ToDateTime(startDate).AddMonths(1).Date.ToString("yyyy-MM-dd");
                    ctype = "月";
                    cstartDate = startDate;
                    cendDate = Convert.ToDateTime(startDate).AddMonths(1).Date.AddDays(-1).ToString("yyyy-MM-dd");
                }
                else
                {
                    var str = DateTimeByWeekAndYear(monthOrWeek, year);
                    var str1 = str.Split(';');
                    startDate = str1[0];
                    endDate = str1[1];
                    ctype = "周";
                    cstartDate = startDate;
                    cendDate = Convert.ToDateTime(endDate).AddDays(-1).ToString("yyyy-MM-dd");
                }
                DateTime dtStart = Convert.ToDateTime(startDate);
                DateTime dtEnd = Convert.ToDateTime(endDate);
                var p1 = new SugarParameter("@startDate", dtStart);
                var p2 = new SugarParameter("@endDate", dtEnd);
                var table = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SPC_CPK_IMR_CHAR", p1, p2);
                List<Month_CPK> real_data = new List<Month_CPK>();
                foreach (DataRow item in table.Rows)
                {
                    Month_CPK data = new Month_CPK();
                    data.CVARIABLE_ID = Convert.ToInt64(item["CVARIABLE_ID"]);
                    data.CINPUT_TIME = Convert.ToDateTime(item["CINPUT_TIME"].ToString());
                    data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                    data.CTEMP_NAME = item["CMEDICINE_TANK_NAME"].ToString();
                    data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                    data.CVARIABLE_NAME = item["CVARIABLE_NAME"].ToString();
                    data.CPROCESS_NAME = item["CPROCESS_NAME"].ToString();
                    data.CWC_NAME = item["CWC_NAME"].ToString();
                    data.CSPECIFICATION_UP_LIMIT = item["CSPECIFICATION_UP_LIMIT"].ToString();
                    data.CSPECIFICATION_LOW_LIMIT = item["CSPECIFICATION_LOW_LIMIT"].ToString();
                    real_data.Add(data);
                }
                var list = real_data.Select(x => x.CVARIABLE_ID).Distinct().ToList();
                List<Month_CPK> datas = new List<Month_CPK>();
                foreach (var entity in list)
                {
                    var data = real_data.Where(x => x.CVARIABLE_ID == entity).OrderBy(x => x.CINPUT_TIME).ToList();
                    Month_CPK model = new Month_CPK();
                    model.CTYPE = ctype;
                    model.CYEAR = year;
                    model.CMONTH_OF_WEEK = monthOrWeek;
                    model.CSTART_DATE = cstartDate;
                    model.CEND_DATE = cendDate;
                    model.CITEM_NAME = data[0].CITEM_NAME;
                    model.CVARIABLE_NAME = data[0].CVARIABLE_NAME;
                    //model.CCHART_TYPE = data[0].CCHART_TYPE;
                    model.CWC_NAME = data[0].CWC_NAME;
                    model.CPROCESS_NAME = data[0].CPROCESS_NAME;
                    model.CTEMP_NAME = data[0].CTEMP_NAME;
                    model.CVARIABLE_ID = data[0].CVARIABLE_ID;
                    var count = data.Count;
                    List<AVERAGE_AND_RANGE> listTemp = new List<AVERAGE_AND_RANGE>();
                    for (var i = 0; i < data.Count; i++)
                    {
                        AVERAGE_AND_RANGE dataTemp = new AVERAGE_AND_RANGE();
                        //单值图的均值就是他本身
                        dataTemp.X = Convert.ToDouble(data[i].CINPUT_VALUE);
                        listTemp.Add(dataTemp);
                    }
                    double S = 0;
                    double S1 = 0;
                    if (count > 1)
                    {
                        //总平均值
                        var X2 = listTemp.Sum(x => x.X) / count;
                        foreach (var item in data)
                        {
                            var a1 = Math.Round(Convert.ToDouble(item.CINPUT_VALUE) - X2, 8, MidpointRounding.AwayFromZero);//检验值-总平均值
                            var a2 = Math.Round(a1 * a1, 8, MidpointRounding.AwayFromZero);//(检验值-总平均值)平方
                            S = S + a2;
                        }
                        var b = Math.Round(S / (count - 1), 8, MidpointRounding.AwayFromZero);
                        S1 = Math.Round(Math.Sqrt(b), 8, MidpointRounding.AwayFromZero);
                        if (S1 != 0)
                        {
                            //规格上限
                            double u_sl = 0;
                            //规格下限
                            double l_sl = 0;
                            if (data[0].CSPECIFICATION_UP_LIMIT.ToString().Trim() != "/")
                            {
                                u_sl = Convert.ToDouble(data[0].CSPECIFICATION_UP_LIMIT);//规格上限
                            }
                            if (data[0].CSPECIFICATION_LOW_LIMIT.ToString().Trim() != "/")
                            {
                                l_sl = Convert.ToDouble(data[0].CSPECIFICATION_LOW_LIMIT);//规格下限
                            }
                            if (u_sl != 0 && l_sl != 0)
                            {
                                double CPU = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                                double CPL = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                                //CPK的值是min(CPU,CPL)
                                model.CPK = Math.Min(CPU, CPL);
                            }
                            else if (u_sl != 0)
                            {
                                model.CPK = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                            }
                            else if (l_sl != 0)
                            {
                                model.CPK = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                            }
                            datas.Add(model);
                        }
                    }
                }
                List<Month_CPK> rstData = datas.OrderBy(x => x.CPK).ToList();
                for (int i = 0; i < rstData.Count; i++)
                {
                    rstData[i].ID = i + 1;
                    if (rstData[i].CPK < 1)
                    {
                        rstData[i].COLOR = "#FF0000";
                    }
                    else if (rstData[i].CPK >= 1 && rstData[i].CPK < 1.33)
                    {
                        rstData[i].COLOR = "#FF9900";
                    }
                    else if (rstData[i].CPK >= 1.33 && rstData[i].CPK < 1.67)
                    {
                        rstData[i].COLOR = "#6633FF";
                    }
                    else if (rstData[i].CPK >= 1.67)
                    {
                        rstData[i].COLOR = "#00CC00";
                    }
                }
                rst.Datas = rstData;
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
        /// 均值CPK管控
        /// </summary>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <param name="monthOrWeek"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetAvgMonthCpk(string type, int year, int monthOrWeek)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var startDate = "";
                //实际结束日期要大一天，方便数据查询
                var endDate = "";
                string cendDate = "";
                string cstartDate = "";
                string ctype = "";
                if (type == "MONTH")
                {
                    startDate = year.ToString() + "-" + monthOrWeek.ToString() + "-01";
                    endDate = Convert.ToDateTime(startDate).AddMonths(1).Date.ToString("yyyy-MM-dd");
                    ctype = "月";
                    cstartDate = startDate;
                    cendDate = Convert.ToDateTime(startDate).AddMonths(1).Date.AddDays(-1).ToString("yyyy-MM-dd");
                }
                else
                {
                    var str = DateTimeByWeekAndYear(monthOrWeek, year);
                    var str1 = str.Split(';');
                    startDate = str1[0];
                    endDate = str1[1];
                    ctype = "周";
                    cstartDate = startDate;
                    cendDate = Convert.ToDateTime(endDate).AddDays(-1).ToString("yyyy-MM-dd");
                }
                startDate = startDate + " 00:00:00";
                endDate = endDate + " 00:00:00";

                DateTime dtStart = Convert.ToDateTime(startDate);
                DateTime dtEnd = Convert.ToDateTime(endDate);
                //var real_data = DBProvider.MainDB.Queryable<TBL_SPC_DATA_REAL, TBL_SPC_CONTROL_CHARACTERISTIC,
                //    TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK, TBL_NP_TEMPLATE_ITEM, TBL_BD_WC, TBL_BD_WC, TBL_NP_TEMPLATE>((a, b, c, d, e, f, g) => new object[] {
                //JoinType.Inner, a.CVARIABLE_ID==b.CID, JoinType.Inner, a.CVARIABLE_ID==c.CVARIABLE_ID, JoinType.Inner, d.CTEMPLATE_ITEM_CODE==c.CITEM_NO
                //    , JoinType.Left, b.CWC_ID==e.CID, JoinType.Left, e.CPARENT==f.CID, JoinType.Left, c.CTEMP_NO==g.CTEMPLATE_CODE})
                //    .Where((a, b, c, d, e, f, g) => a.CINPUT_TIME >= dtStart && a.CINPUT_TIME <= dtEnd && a.CTYPE == 3)
                //    .OrderBy((a, b, c, d, e, f, g) => a.CINPUT_TIME, OrderByType.Asc)
                //    .Select((a, b, c, d, e, f, g) => new
                //    {
                //        a.CVARIABLE_ID,
                //        b.CVARIABLE_NAME,
                //        b.CSPECIFICATION_UP_LIMIT,
                //        b.CSPECIFICATION_LOW_LIMIT,
                //        a.CINPUT_TIME,
                //        a.CINPUT_VALUE1,
                //        a.CINPUT_VALUE2,
                //        a.CINPUT_VALUE3,
                //        a.CINPUT_VALUE4,
                //        a.CINPUT_VALUE5,
                //        a.CINPUT_VALUE6,
                //        d.CTEMPLATE_ITEM_NAME,
                //        CPROCESS_NAME = f.CWC_NAME,
                //        e.CWC_NAME,
                //        g.CTEMPLATE_NAME
                //    }).ToList();
                var p1 = new SugarParameter("@startDate", dtStart);
                var p2 = new SugarParameter("@endDate", dtEnd);
                var table = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_SPC_CPK_XBAR_R_CHAR", p1, p2);
                List<Month_CPK> datasAll = new List<Month_CPK>();
                foreach (DataRow item in table.Rows)
                {
                    Month_CPK data = new Month_CPK();
                    data.CVARIABLE_ID = Convert.ToInt64(item["CVARIABLE_ID"]);
                    data.CINPUT_TIME = Convert.ToDateTime(item["CINPUT_TIME"].ToString());
                    data.CITEM_NAME = item["CTEMPLATE_ITEM_NAME"].ToString();
                    data.CTEMP_NAME = item["CTEMPLATE_NAME"].ToString();
                    data.CINPUT_VALUE = item["CINPUT_VALUE"].ToString();
                    data.CVARIABLE_NAME = item["CVARIABLE_NAME"].ToString();
                    data.CPROCESS_NAME = item["CPROCESS_NAME"].ToString();
                    data.CWC_NAME = item["CWC_NAME"].ToString();
                    data.CSPECIFICATION_UP_LIMIT = item["CSPECIFICATION_UP_LIMIT"].ToString();
                    data.CSPECIFICATION_LOW_LIMIT = item["CSPECIFICATION_LOW_LIMIT"].ToString();
                    data.CDATE = SqlFunc.ToDate(item["CINPUT_TIME"].ToString()).ToString("yyyy-MM-dd");
                    data.CSEQ = Convert.ToInt16(item["CSEQ"].ToString());
                    datasAll.Add(data);
                }
                if (datasAll == null || datasAll.Count == 0)
                {
                    rst.Content = "未查询到任何数据，请修改时间重新查询";
                    rst.Success = false;
                    return rst;
                }
                List<Month_CPK> rstDatas = new List<Month_CPK>();
                var variableIds = datasAll.Select(x => x.CVARIABLE_ID).Distinct().ToList();
                foreach (var variableId in variableIds)
                {
                    var datas = datasAll.Where(x => x.CVARIABLE_ID == variableId).ToList();

                    List<Month_CPK> datas1 = new List<Month_CPK>();
                    var datasDistinct = datas.Select(x => x.CDATE).Distinct().ToList();
                    foreach (var item in datasDistinct)
                    {
                        var data = datas.Where(x => x.CDATE == item).OrderBy(x => x.CSEQ).FirstOrDefault();//按料号优先级取第一条记录
                        datas1.Add(data);
                    }
                    List<XBar_Value> ValueDatas = new List<XBar_Value>();
                    foreach (var item in datas1)
                    {
                        var values = item.CINPUT_VALUE.Split(';');
                        if (values.Count() > 0)
                        {
                            foreach (var item1 in values)
                            {
                                double temp = 0;
                                if (Double.TryParse(item1, out temp))
                                {
                                    XBar_Value value = new XBar_Value();
                                    value.CDATE = item.CDATE;
                                    value.CVALUE = temp;
                                    value.CTIME = item.CINPUT_TIME;
                                    value.CTEMP_NAME = item.CTEMP_NAME;
                                    value.CITEM_NAME = item.CITEM_NAME;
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
                    if (counts > 1)
                    {
                        var X2 = ValueDatas.Sum(x => Convert.ToDouble(x.CVALUE)) / counts;
                        //double CPK = 0;
                        //规格上限
                        double u_sl = 0;
                        //规格下限
                        double l_sl = 0;
                        if (datas[0].CSPECIFICATION_UP_LIMIT != "/")
                        {
                            u_sl = Convert.ToDouble(datas[0].CSPECIFICATION_UP_LIMIT);//规格上限
                        }
                        if (datas[0].CSPECIFICATION_LOW_LIMIT != "/")
                        {
                            l_sl = Convert.ToDouble(datas[0].CSPECIFICATION_LOW_LIMIT);//规格下限
                        }
                        double S = 0;
                        double S1 = 0;
                        foreach (var item in ValueDatas)
                        {
                            var a1 = Math.Round(Convert.ToDouble(item.CVALUE) - X2, 8, MidpointRounding.AwayFromZero);
                            //检验值-总平均值
                            var a2 = Math.Round(a1 * a1, 8, MidpointRounding.AwayFromZero);//(检验值-总平均值)平方
                            S = S + a2;
                        }
                        var b = Math.Round(S / (counts - 1), 8, MidpointRounding.AwayFromZero);
                        S1 = Math.Round(Math.Sqrt(b), 8, MidpointRounding.AwayFromZero);
                        if (S1 != 0)
                        {
                            if (u_sl != 0 && l_sl != 0)
                            {
                                double CPU = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                                double CPL = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                                //CPK的值是min(CPU,CPL)
                                datas[0].CPK = Math.Min(CPU, CPL);
                            }
                            else if (u_sl != 0)
                            {
                                datas[0].CPK = Math.Round((u_sl - X2) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                            }
                            else if (l_sl != 0)
                            {
                                datas[0].CPK = Math.Round((X2 - l_sl) / (3 * S1), 4, MidpointRounding.AwayFromZero);
                            }
                            datas[0].CTYPE = ctype;
                            datas[0].CYEAR = year;
                            datas[0].CMONTH_OF_WEEK = monthOrWeek;
                            datas[0].CSTART_DATE = cstartDate;
                            datas[0].CEND_DATE = cendDate;
                            rstDatas.Add(datas[0]);
                        }
                    }
                }
                List<Month_CPK> rstData = rstDatas.OrderBy(x => x.CPK).ToList();
                for (int i = 0; i < rstData.Count; i++)
                {
                    rstData[i].ID = i + 1;
                    if (rstData[i].CPK < 1)
                    {
                        rstData[i].COLOR = "#FF0000";
                    }
                    else if (rstData[i].CPK >= 1 && rstData[i].CPK < 1.33)
                    {
                        rstData[i].COLOR = "#FF9900";
                    }
                    else if (rstData[i].CPK >= 1.33 && rstData[i].CPK < 1.67)
                    {
                        rstData[i].COLOR = "#6633FF";
                    }
                    else if (rstData[i].CPK >= 1.67)
                    {
                        rstData[i].COLOR = "#00CC00";
                    }
                }
                rst.Datas = rstData;
                rst.Success = true;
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
