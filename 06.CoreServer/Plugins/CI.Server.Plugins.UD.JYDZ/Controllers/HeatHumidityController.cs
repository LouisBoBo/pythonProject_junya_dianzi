using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
//using Spire.Doc.Fields;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/UD/MO/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "KANBAN")]
    public class HeatHumidityController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public HeatHumidityController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        /// <summary>
        /// 获取车间名称
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAddressName()
        {
            #region old
            //FunctionResult functionResult = new FunctionResult();
            //try
            //{
            //    await DBProvider.EAPDB.BeginTranAsync();
            //    var datas = await DBProvider.EAPDB.Queryable<Temperatureinfo>().Distinct().Select(a=>a.addressName).ToListAsync();

            //    await DBProvider.EAPDB.CommitTranAsync();
            //    functionResult.Success = true;
            //    functionResult.TotalRows = datas.Count;
            //    functionResult.Datas = datas;

            //}
            //catch (Exception ex)
            //{
            //    functionResult.Success = false;
            //    functionResult.Content = ex.Message;
            //}
            //return functionResult; 
            #endregion

            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<Temperatureinfo>().Distinct()
                    .Select((a) => new
                    {
                        a.addressCode,
                        a.addressName
                    }).ToListAsync();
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
        /// 根据车间/时间获取数据
        /// </summary>
        /// <param name="condition">车间</param>
        /// <param name="times">时间</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDatas(string condition, string times)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {

                if (string.IsNullOrEmpty(condition))
                {
                    functionResult.Success = false;
                    functionResult.Content = "车间不能为空";
                    return functionResult;
                }

                var wtList = await DBProvider.EAPDB.Queryable<Temperature, Temperatureinfo>((a, b) => new object[] {
                    JoinType.Inner, a.addressCode==b.addressCode}).Distinct().
                    Where((a, b) => (a.jctype == "温度" && b.jctype == "温度") || (a.jctype == "湿度" && b.jctype == "湿度")).
                    Where((a, b) => SqlFunc.IsNull(b.addressName, "").Contains(condition)).
                    WhereIF(times != "", (a, b) => SqlFunc.IsNull(a.times, "").Contains(times))
                    .Select((a, b) => new
                    {
                        b.addressCode,
                        b.addressName,
                        b.jctype,
                        b.equipmentMax,
                        b.equipmentMin,
                        b.ID,
                        b.specMax,
                        a.equipmentValue,
                        a.times
                    }).ToListAsync();

                var datas = wtList.Where(x => x.jctype == "温度").OrderByDescending(x => x.times).ToList();

                var datas1 = wtList.Where(x => x.jctype == "湿度").OrderByDescending(x => x.times).ToList();

                RefAsync<int> totalCount = 0;

                if (datas.Count <= 0 && datas1.Count <= 0)
                {

                    functionResult.Content = $"当天{condition}未查到温度与湿度数据。";
                    functionResult.Success = false;
                    return functionResult;
                }


                List<EndData> endData = new List<EndData>();
                int count = 0;
                var data = datas;
                if (datas.Count < datas1.Count)
                {
                    data = datas1;
                }

                foreach (var item in data)
                {
                    EndData end = new EndData();
                    end.addressCode = item.addressCode;
                    end.addressName = item.addressName;
                    end.times = item.times;
                    if (datas.Count > count)
                    {
                        end.heat = datas[count].equipmentValue;
                        end.heatMin = datas[count].equipmentMin;
                        end.heatMax = datas[count].equipmentMax;
                    }

                    if (datas1.Count > count)
                    {
                        end.humidity = datas1[count].equipmentValue;
                        end.humidityMin = datas1[count].equipmentMin;
                        end.humidityMax = datas1[count].equipmentMax;
                    }
                    endData.Add(end);
                    count++;
                }


                /*if (datas1.Count <= 0)
                {
                    //await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Content = $"当天{condition}未查到湿度数据。";
                    //functionResult.Success = false;
                    //return functionResult;
                }

                if (datas.Count <= 0)
                {
                    //await DBProvider.EAPDB.RollbackTranAsync();
                    functionResult.Content = $"当天{condition}未查到温度数据。";
                    //functionResult.Success = false;
                    //return functionResult;
                }*/




                functionResult.Success = true;
                functionResult.TotalRows = totalCount;

                functionResult.Datas = endData;
            }
            catch (Exception ex)
            {
                //await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatas()
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                var datas = await DBProvider.EAPDB.Queryable<Temperature, Temperatureinfo>((a, b) => new object[] {
                    JoinType.Inner, a.addressCode==b.addressCode}).Distinct().
                     Where((a, b) => a.jctype == "温度" && b.jctype == "温度")
                     .OrderBy((a, b) => a.times, OrderByType.Desc).Select((a, b) => new
                     {
                         b.addressCode,
                         b.addressName,
                         b.jctype,
                         b.equipmentMax,
                         b.equipmentMin,
                         b.ID,
                         b.specMax,
                         a.equipmentValue,
                         a.times
                     }).ToListAsync();

                var datas1 = await DBProvider.EAPDB.Queryable<Temperature, Temperatureinfo>((a, b) => new object[] {
                    JoinType.Inner, a.addressCode==b.addressCode}).Distinct().
                    Where((a, b) => a.jctype == "湿度" && b.jctype == "湿度")
                    .OrderBy((a, b) => a.times, OrderByType.Desc).Select((a, b) => new
                    {
                        b.addressCode,
                        b.addressName,
                        b.jctype,
                        b.equipmentMax,
                        b.equipmentMin,
                        b.ID,
                        b.specMax,
                        a.equipmentValue,
                        a.times
                    }).ToListAsync();


                List<EndData> endData = new List<EndData>();
                int count = 0;
                foreach (var item in datas)
                {
                    EndData end = new EndData();


                    end.addressCode = item.addressCode;
                    end.addressName = item.addressName;
                    end.heat = item.equipmentValue;
                    end.heatMin = item.equipmentMin;
                    end.heatMax = item.equipmentMax;
                    end.times = item.times;

                    end.humidity = datas1[count].equipmentValue;
                    end.humidityMin = datas1[count].equipmentMin;
                    end.humidityMax = datas1[count].equipmentMax;
                    endData.Add(end);
                    count++;

                }
                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = endData.Count;
                functionResult.Datas = endData;
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }


        /// <summary>
        /// 温湿度新查询方法
        /// </summary>
        /// <param name="addressCode"></param>
        /// <param name="jctype"></param>
        /// <param name="timesDate"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetNewDatas(string addressCode,string jctype,string timesDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();

                DateTime sDate = DateTime.Parse(timesDate);
                string sql = $@"SELECT 
	format(tt.times,'dd.HH') as times,
	tt.equipmentValue AS equipmentValue,
	tt.addressCode AS addressCode,
	ti.equipmentMin,
	ti.equipmentMax,
	ti.specMax,ti.specMin 
    FROM TemperatureHOUR tt	
	LEFT JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode 
	AND ti.jctype = tt.jctype 
    WHERE ti.addressCode =  '{addressCode}' AND ti.jctype = '{jctype}' and times>='{sDate.ToString("yyyy-MM-dd")}' and times<'{sDate.AddDays(1).ToString("yyyy-MM-dd")}'
    ORDER BY tt.times";
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);

                //    var datas = await DBProvider.MainDB.Ado.
                //GetDataTableAsync($@"SELECT TOP
                //             30 SUBSTRING ( tt.times, 1, 13 ) + ':00' AS times,
                //             CONVERT(VARCHAR(10),tt.times) timesDate,
                //             tt.equipmentValue AS equipmentValue,
                //             tt.addressCode AS addressCode,
                //             ti.equipmentMin,
                //             ti.equipmentMax,
                //             ti.specMax 
                //            FROM
                //             (
                //             SELECT  id,
                //              times,
                //              equipmentValue,
                //              ROW_NUMBER ( ) OVER ( PARTITION BY SUBSTRING ( times, 1, 13 ) ORDER BY times DESC ) AS rn,
                //              addressCode,
                //              jctype 
                //             FROM
                //              Temperature 
                //             WHERE
                //              addressCode = '{addressCode}'
                //              AND jctype = '{jctype}'
                //              AND times>=CONVERT (VARCHAR(10),DATEADD(DAY,-3,GETDATE()),120)
                //             ) tt
                //             LEFT JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode 
                //             AND ti.jctype = tt.jctype 
                //            WHERE
                //            tt.rn = 1 
                //             AND 	CONVERT(VARCHAR(10),tt.times) ='{timesDate}'
                //             ORDER BY tt.times DESC");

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

        [HttpGet]
        public async Task<FunctionResult> GetCheck_Work(string condition, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<v_kqmx>()
                   .Where(a => a.StartTime >= startDt && a.StartTime <= endDt && (SqlFunc.IsNull(a.CNO, "") + SqlFunc.IsNull(a.CNAME, "") + SqlFunc.IsNull(a.POSITION, "")).Contains(condition))
                    .Select((a) => new
                    {
                        a.CNO,
                        a.CNAME,
                        a.POSITION,
                        a.Absenteeism,
                        a.StartTime,
                        a.SHIFT_NO,
                        a.A,
                        a.B,
                        a.C,
                        a.D,
                        a.E
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }


        public class v_kqmx
        {

            public string CNO { get; set; }
            public string CNAME { get; set; }

            public string POSITION { get; set; }

            public int Absenteeism { get; set; }

            public string SHIFT_NO { get; set; }

            public DateTime StartTime { get; set; }

            public int A { get; set; }
            public int B { get; set; }
            public int C { get; set; }
            public int D { get; set; }
            public int E { get; set; }

        }

        /// <summary>
        /// 温湿度日线图数据：按指定车间、日期区间、整点，查询每天该时刻的温度或湿度
        /// </summary>
        /// <param name="addressCode">车间编码</param>
        /// <param name="startTime">开始日期（含）</param>
        /// <param name="endTime">结束日期（含）</param>
        /// <param name="hour">整点小时（0-23），默认8</param>
        /// <param name="jctype">检测类型：温度/湿度</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetLineChartData(string addressCode, string startTime, string endTime, string hour, string jctype)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(addressCode))
                {
                    rst.Success = false;
                    rst.Content = "车间不能为空";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(startTime) || string.IsNullOrWhiteSpace(endTime))
                {
                    rst.Success = false;
                    rst.Content = "日期区间不能为空";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(jctype))
                {
                    rst.Success = false;
                    rst.Content = "检测类型不能为空";
                    return rst;
                }

                DateTime sDate = DateTime.Parse(startTime);
                DateTime eDate = DateTime.Parse(endTime).AddDays(1);//结束日期含当天，取到次日0点
                int h = string.IsNullOrWhiteSpace(hour) ? 8 : Convert.ToInt32(hour);
                if (h < 0 || h > 23)
                {
                    h = 8;
                }

                string sql = $@"
SELECT 
    CONVERT(varchar(10), tt.times, 120) AS [date],
    tt.equipmentValue AS equipmentValue,
    tt.addressCode AS addressCode,
    ti.addressName,
    ti.equipmentMin,
    ti.equipmentMax,
    ti.specMax,
    ti.specMin
FROM TemperatureHOUR tt
    LEFT JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode AND ti.jctype = tt.jctype
WHERE ti.addressCode = '{addressCode}'
  AND ti.jctype = '{jctype}'
  AND tt.times >= '{sDate:yyyy-MM-dd HH:mm:ss}'
  AND tt.times < '{eDate:yyyy-MM-dd HH:mm:ss}'
  AND DATEPART(HOUR, tt.times) = {h}
ORDER BY tt.times";

                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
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



    }
}
