using MathNet.Numerics;
using MathNet.Numerics.Statistics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using System.Globalization;
using System.Text;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SPC
{
    public class SpcHelper
    {
        public const double D2 = 1.128;
        public const double D3 = 0;
        public const double D4 = 3.267;
        public const double E2 = 2.66;

        /// <summary>
        /// 根据ID获取当前控制图的判异规则
        /// </summary>
        /// <param name="id">控制图ID</param>
        /// <param name="db">数据库上下文(实例)</param>
        public async Task<List<TBL_SPC_RULE>> GetChartRules(long id, ISqlSugarClient db)
        {
            var datas = await db.Queryable<TBL_SPC_RULE>().Where(t => t.CSTATE == "A").ToListAsync();
            foreach (var item in datas)
            {
                var data = await db.Queryable<TBL_SPC_CHART_RULE>().FirstAsync(t => t.CSTATE == "A" && t.CCHART_ID == id && t.CRULE_ID == item.CID);
                if (data != null)
                {
                    item.CIS_CHECKED = true;
                    item.CPARAM = data.CPARAM;
                }
            }
            return datas;
        }

        /// <summary>
        /// 保存控制图绘图数据
        /// </summary>
        /// <param name="db">数据库实例</param>
        /// <param name="chart_id">控制图ID</param>
        /// <param name="chart_data">控制图数据</param>
        public async Task SaveChartData(ISqlSugarClient db, long chart_id, object chart_data)
        {
            var datas = new List<TBL_SPC_CHART_DATA>();
            var data = JToken.FromObject(chart_data);

            #region 保存控制图绘制点数据

            //I控制图
            var x = data.SelectToken("X");
            if (x != null && x.HasValues)
            {
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "UCL", CVALUE = x.SelectToken("UCL") ?? 0, CCATEGORY = "X" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "CL", CVALUE = x.SelectToken("CL") ?? 0, CCATEGORY = "X" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "LCL", CVALUE = x.SelectToken("LCL") ?? 0, CCATEGORY = "X" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "STD", CVALUE = x.SelectToken("STD") ?? 0, CCATEGORY = "X" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "VIOLATING_POINTS", CVALUE = x.SelectToken("VIOLATING_POINTS")?.ToString(Formatting.None), CCATEGORY = "X" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "STATS", CVALUE = x.SelectToken("STATS")?.ToString(Formatting.None), CCATEGORY = "X" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "DATA", CVALUE = x.SelectToken("DATA")?.ToString(Formatting.None), CCATEGORY = "X" });
            }
            //MR控制图
            var mr = data.SelectToken("R");
            if (mr != null && mr.HasValues)
            {
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "UCL", CVALUE = mr.SelectToken("UCL") ?? 0, CCATEGORY = "R" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "CL", CVALUE = mr.SelectToken("CL") ?? 0, CCATEGORY = "R" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "LCL", CVALUE = mr.SelectToken("LCL") ?? 0, CCATEGORY = "R" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "STD", CVALUE = mr.SelectToken("STD") ?? 0, CCATEGORY = "R" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "VIOLATING_POINTS", CVALUE = mr.SelectToken("VIOLATING_POINTS")?.ToString(Formatting.None), CCATEGORY = "R" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "STATS", CVALUE = mr.SelectToken("STATS")?.ToString(Formatting.None), CCATEGORY = "R" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "DATA", CVALUE = mr.SelectToken("DATA")?.ToString(Formatting.None), CCATEGORY = "R" });
            }

            #endregion

            #region 保存过程能力

            //过程能力
            var capability = data.SelectToken("PROCESS_CAPABILITY");
            if (capability != null && capability.HasValues)
            {
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "COV", CVALUE = capability.SelectToken("COV") ?? 0, CCATEGORY = "PROCESS_CAPABILITY" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "MEAN", CVALUE = capability.SelectToken("MEAN") ?? 0, CCATEGORY = "PROCESS_CAPABILITY" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "INNER_SIGMA", CVALUE = capability.SelectToken("INNER_SIGMA")?.ToString(Formatting.None), CCATEGORY = "PROCESS_CAPABILITY" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "NG", CVALUE = capability.SelectToken("NG")?.ToString(Formatting.None), CCATEGORY = "PROCESS_CAPABILITY" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "PROCESS_SUMMARY", CVALUE = capability.SelectToken("PROCESS_SUMMARY")?.ToString(Formatting.None), CCATEGORY = "PROCESS_CAPABILITY" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "TOTAL_SIGMA", CVALUE = capability.SelectToken("TOTAL_SIGMA")?.ToString(Formatting.None), CCATEGORY = "PROCESS_CAPABILITY" });
            }
            //拟合正态
            var normdist = data.SelectToken("NORMDIST");
            if (normdist != null && normdist.HasValues)
            {
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "A2", CVALUE = normdist.SelectToken("A2") ?? 0, CCATEGORY = "NORMDIST" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "LSL", CVALUE = normdist.SelectToken("LSL") ?? 0, CCATEGORY = "NORMDIST" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "P", CVALUE = normdist.SelectToken("P") ?? 0, CCATEGORY = "NORMDIST" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "USL", CVALUE = normdist.SelectToken("USL") ?? 0, CCATEGORY = "NORMDIST" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "DATA", CVALUE = normdist.SelectToken("DATA")?.ToString(Formatting.None), CCATEGORY = "NORMDIST" });
                datas.Add(new TBL_SPC_CHART_DATA { CCHART_ID = chart_id, CKEY = "FITTED_CURVE", CVALUE = normdist.SelectToken("FITTED_CURVE")?.ToString(Formatting.None), CCATEGORY = "NORMDIST" });
            }

            #endregion

            await db.Deleteable<TBL_SPC_CHART_DATA>().Where(t => t.CCHART_ID == chart_id).ExecuteCommandAsync();

            if (datas.Any())
            {
                await db.Insertable<TBL_SPC_CHART_DATA>(datas).ExecuteCommandAsync();
            }
        }

        /// <summary>
        /// 获取分析型单值移动极差图数据
        /// </summary>
        /// <param name="checkData">检测数据</param>
        /// <param name="usl">上规格限（USL）</param>
        /// <param name="lsl">下规格限（LSL）</param>
        /// <param name="isEnable">是否使用数据的控制限</param>
        /// <param name="inputUCL">上控制限</param>
        /// <param name="inputLCL">下控制限</param>
        /// <param name="rules">SPC判异规则</param>
        /// <param name="actions">异常点处理列表</param>
        public SampleDataResponseModel GetAnalysisChartDataXMR(List<SampleDataCalcModel> checkData, double usl, double lsl, bool isEnable, double inputUCL, double inputLCL, List<TBL_SPC_RULE> rules, List<TBL_SPC_EXCEPTION_ACTION>? actions = null)
        {
            SampleDataResponseModel response = new SampleDataResponseModel { USL = usl, LSL = lsl };
            try
            {
                if (checkData == null)
                {
                    throw new Exception("检测数据不能为空");
                }

                checkData = checkData.OrderBy(t => t.Time).ToList();

                #region 计算控制图

                var batchNum = checkData.Count;
                var mr = CalculateMovingRange(checkData);
                double movingMean = mr.Sum(t => t.Value) / (mr.Count - 1);

                //计算标准偏差
                double i_std = checkData.Select(t => t.Value).StandardDeviation();
                double mr_std = movingMean / D2;

                // 计算I控制图的UCL、CL和LCL
                double i_cl = checkData.Sum(t => t.Value) / checkData.Count;
                double i_ucl = isEnable ? inputUCL : i_cl + 3 * mr_std;
                double i_lcl = isEnable ? inputLCL : i_cl - 3 * mr_std;

                // 计算MR控制图的UCL、CL和LCL
                double mr_cl = movingMean;
                double mr_ucl = D4 * mr_cl;
                double mr_lcl = D3 * mr_cl;

                // 获取检测数据中小数位数最多的长度
                int digits = checkData.Max(t => t.Value.ToString().Split('.').Length > 1 ? t.Value.ToString().Split('.')[1].Length : 0);
                if (digits > 3)
                    digits = 3;
                var offset = 1 / Math.Pow(10, digits);
                var maxList = new List<double> { checkData.Max(t => t.Value), i_ucl };
                if (usl > 0)
                    maxList.Add(usl);
                var minList = new List<double> { checkData.Min(t => t.Value), i_lcl };
                if (lsl > 0)
                    minList.Add(lsl);

                double iMax = maxList.Max();
                double iMin = minList.Min();
                double mrMax = mr.Max(t => t.Value) > mr_ucl ? mr.Max(t => t.Value) : mr_ucl;
                double mrMin = mr.Min(t => t.Value) < mr_lcl ? mr.Min(t => t.Value) : mr_lcl;

                //I控制图
                response.X = new
                {
                    EXCEPTION_ACTION = actions?.Where(t => t.CCHART_TYPE == 0)?.Select(t => new { t.CDATA_ID, t.CIS_LOP, t.CIS_HANDLED, t.CHANDLED_CONTENT, t.CPOINT_COLOR }).ToList(),
                    DATA = checkData.Select(t => new { t.Id, t.Batch, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), t.Value }).OrderBy(t => t.Time).ToList(),
                    UCL = Math.Round(i_ucl, 3),
                    CL = Math.Round(i_cl, 3),
                    LCL = Math.Round(i_lcl, 3),
                    STD = Math.Round(i_std, 4),
                    // 计算单值控制图异常点
                    VIOLATING_POINTS = Calc_X_ViolationPointByRule(checkData, i_ucl, i_cl, i_lcl, usl, lsl, rules),
                    // 返回Y轴的最大值和最小值给前端
                    STATS = new { MAX = Math.Round(iMax + offset, digits), MIN = Math.Round(iMin - offset, digits) }
                };
                //MR控制图
                response.R = new
                {
                    EXCEPTION_ACTION = actions?.Where(t => t.CCHART_TYPE == 1)?.Select(t => new { t.CDATA_ID, t.CIS_LOP, t.CIS_HANDLED, t.CHANDLED_CONTENT, t.CPOINT_COLOR }).ToList(),
                    DATA = mr.Select(t => new { t.Id, t.Batch, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), t.Value }).OrderBy(t => t.Time).ToList(),
                    UCL = Math.Round(mr_ucl, 3),
                    CL = Math.Round(mr_cl, 3),
                    LCL = Math.Round(mr_lcl, 3),
                    STD = Math.Round(mr_std, 4),
                    // 计算移动极差控制图异常点
                    VIOLATING_POINTS = Calc_MR_ViolationPointByRule(mr, mr_ucl, mr_cl, mr_lcl, usl, lsl, rules),
                    // 返回Y轴的最大值和最小值给前端
                    STATS = new { MAX = Math.Round(mrMax, digits), MIN = Math.Round(mrMin, digits) }
                };

                #endregion

                #region 拟合正态
                //获取当前检测数据值的最小值
                var min = checkData.Min(t => t.Value);
                if (lsl > 0)
                {
                    //如果下规格线有值,则取当前检测数据值的最小值和下规格线的最小值
                    min = Math.Min(checkData.Min(t => t.Value), lsl);
                }
                var max = checkData.Max(t => t.Value); //获取当前检测数据值的最大值
                max = Math.Max(max, usl);//取当前检测数据值的最大值和上规格线的最大值
                var length = Math.Round(1 + 3.3 * Math.Log10(batchNum), 0);//计算组数
                var delta = (max - min) / length;//计算组距
                //分隔数据
                var divide = new List<double> { 0 };
                //拟合曲线
                var fitted = new List<double>();
                double interval = (max - min) / 100; //为了得到平滑的曲线将区间分成100份
                for (double x = min; x <= max; x += interval)
                {
                    fitted.Add(x);
                }
                //分隔数据
                for (int i = 0; i <= length + 1; i++)
                {
                    if (!divide.Contains(min + i * delta))
                    {
                        divide.Add(min + i * delta);
                    }
                }
                //频数
                var series = new Dictionary<double, int>();
                for (int i = 0; i < divide.Count; i++)
                {
                    var count = 0;
                    if (i < divide.Count - 1)
                    {
                        count = checkData.Count(t => t.Value >= divide[i] && t.Value < divide[i + 1]);
                    }
                    else
                    {
                        count = checkData.Count(t => t.Value >= divide[i]);
                    }
                    series.Add(divide[i], count);
                }
                //拟合正态
                var items = series.Select(x => new
                {
                    DIVIDE = Math.Round(x.Key, 1),
                    COUNT = x.Value,
                    TOTAL_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x.Key, i_cl, i_std, false), 9),
                    GROUP_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x.Key, i_cl, mr_std, false), 9)
                }).ToList();
                var fittedCurve = fitted.Select(x => new
                {
                    DIVIDE = Math.Round(x, 1),
                    TOTAL_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x, i_cl, i_std, false), 9),
                    GROUP_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x, i_cl, mr_std, false), 9)
                }).ToList();

                //计算P值
                double P = CalculateP(checkData, i_cl, i_std, out double A2);

                response.NORMDIST = new { DATA = items, USL = usl, LSL = lsl, P = Math.Round(P, 4), A2 = Math.Round(A2, 4), FITTED_CURVE = fittedCurve };

                #endregion

                #region 过程能力

                double cpk = usl == 0 ? Math.Round((i_cl - lsl) / (3 * mr_std), 3) : Math.Round(Math.Min((usl - i_cl) / (3 * mr_std), (i_cl - lsl) / (3 * mr_std)), 3);
                double ppk = usl == 0 ? Math.Round((i_cl - lsl) / (3 * i_std), 3) : Math.Round(Math.Min((usl - i_cl) / (3 * i_std), (i_cl - lsl) / (3 * i_std)), 3);
                double cp = usl == 0 || lsl == 0 ? 0 : Math.Round((usl - lsl) / (6 * mr_std), 3);
                double cpl = lsl == 0 ? 0 : Math.Round((i_cl - lsl) / (3 * mr_std), 3);
                double cpu = usl == 0 ? 0 : Math.Round((usl - i_cl) / (3 * mr_std), 3);
                double pp = usl == 0 || lsl == 0 ? 0 : Math.Round((usl - lsl) / (6 * i_std), 3);
                double ppl = lsl == 0 ? 0 : Math.Round((i_cl - lsl) / (3 * i_std), 3);
                double ppu = usl == 0 ? 0 : Math.Round((usl - i_cl) / (3 * i_std), 3);

                //过程汇总
                var summary = new
                {
                    SPEC_UP_LIMIT = usl,
                    SPEC_LOW_LIMIT = lsl,
                    BATCH_NUM = batchNum,
                    SAMPLE_MEAN = Math.Round(i_cl, 3),
                    INNER_SIGMA = Math.Round(mr_std, 6),
                    TOTAL_SIGMA = Math.Round(i_std, 6),
                    STABILITY_INDEX = Math.Round(i_std / mr_std, 6)
                };
                //组内Sigma能力
                var innerSigma = new { CPK = cpk, CPL = cpl, CPU = cpu, CP = cp };
                //总Sigma能力
                var totalSigma = new { PPK = ppk, PPL = ppl, PPU = ppu, PP = pp };
                //低于下规格限(期望组内百分比)
                var lseer_lsl_group = lsl == 0 ? 0 : ExcelFunctions.NormDist(lsl, i_cl, mr_std, true);
                //高于上规格限(期望组内百分比)
                var greater_usl_group = usl == 0 ? 0 : 1 - ExcelFunctions.NormDist(usl, i_cl, mr_std, true);
                //低于下规格限(期望组内百分比)
                var lseer_lsl_total = lsl == 0 ? 0 : ExcelFunctions.NormDist(lsl, i_cl, i_std, true);
                //高于上规格限(期望组内百分比)
                var greater_usl_total = usl == 0 ? 0 : 1 - ExcelFunctions.NormDist(usl, i_cl, i_std, true);
                //不合格
                var ng = new List<object>
                {
                    new {
                        ITEM_NAME="低于下规格限",
                        OBSERVE=lsl == 0 ? 0 :Math.Round(checkData.Count(x => x.Value < lsl)/(double)batchNum, 4),
                        INNER_EXPECT=Math.Round(lseer_lsl_group * 100, 4),
                        TOTAL_EXPECT=Math.Round(lseer_lsl_total * 100, 4) },
                    new {
                        ITEM_NAME="高于上规格限",
                        OBSERVE=usl == 0 ? 0 :Math.Round(checkData.Count(x =>  x.Value > usl)/(double)batchNum, 4),
                        INNER_EXPECT=Math.Round(greater_usl_group * 100, 4),
                        TOTAL_EXPECT=Math.Round(greater_usl_total * 100, 4) },
                    new {
                        ITEM_NAME="规格外合计",
                        OBSERVE=Math.Round(checkData.Count(x => x.Value < lsl || x.Value > usl)/(double)batchNum, 4),
                        INNER_EXPECT=Math.Round((lseer_lsl_group+greater_usl_group) * 100, 4),
                        TOTAL_EXPECT=Math.Round((lseer_lsl_total+greater_usl_total) * 100, 4)
                    }
                };

                //过程能力
                var cov = Math.Round(i_std / i_cl, 4);
                var mean = Math.Round(Math.Abs(i_cl - (lsl + usl) / 2) / (Math.Abs(lsl - usl) / 2), 4);
                response.PROCESS_CAPABILITY = new { PROCESS_SUMMARY = summary, INNER_SIGMA = innerSigma, TOTAL_SIGMA = totalSigma, NG = ng, COV = cov, MEAN = mean };

                #endregion
            }
            catch (Exception)
            {
                throw;
            }
            return response;
        }

        /// <summary>
        /// 获取分析型均值极差图数据
        /// </summary>
        /// <param name="checkData">检测数据</param>
        /// <param name="usl">上规格限（USL）</param>
        /// <param name="lsl">下规格限（LSL）</param>
        /// <param name="isEnable">是否使用数据的控制限</param>
        /// <param name="inputUCL">上控制限</param>
        /// <param name="inputLCL">下控制限</param>
        /// <param name="rules">SPC判异规则</param>
        /// <param name="actions">异常点处理列表</param>
        public SampleDataResponseModel GetAnalysisChartDataXR(List<SampleDataCalcModel> checkData, double usl, double lsl, bool isEnable, double inputUCL, double inputLCL, List<TBL_SPC_RULE> rules, Dictionary<string, Dictionary<int, double>> factor, List<TBL_SPC_EXCEPTION_ACTION>? actions = null)
        {
            SampleDataResponseModel response = new SampleDataResponseModel { USL = usl, LSL = lsl };
            try
            {
                if (checkData == null)
                {
                    throw new Exception("检测数据不能为空");
                }

                int index = 0;
                var list = checkData
                    .OrderBy(t => t.Time)
                    .GroupBy(t => t.Batch)
                    .Select(t => (
                        Id: YitIdHelper.NextId(),
                        Batch: t.Key,
                        Seq: index++,
                        Time: t.Min(t1 => t1.Time),
                        EX: Math.Round(t.Sum(t1 => t1.Value), 2),
                        X: Math.Round(t.Average(t1 => t1.Value), 2),
                        R: Math.Round(t.Max(t1 => t1.Value) - t.Min(t1 => t1.Value), 2)
                    )).ToList();

                #region 计算控制图

                var batchNum = checkData.Count;

                // 计算I控制图的UCL、CL和LCL
                double i_cl = list.Average(t => t.X);
                double mr_cl = list.Average(t => t.R);

                double i_ucl = isEnable ? inputUCL : i_cl + factor["A2"][5] * mr_cl;
                double i_lcl = isEnable ? inputLCL : i_cl - factor["A2"][5] * mr_cl;

                // 计算MR控制图的UCL、CL和LCL
                double mr_ucl = factor["D4"][5] * mr_cl;
                double mr_lcl = factor["D3"][2] * mr_cl;

                double iMax = (new[] { list.Max(t => t.X), usl, i_ucl }).Max();
                double iMin = (new[] { list.Min(t => t.X), lsl, i_lcl }).Min();
                double mrMax = list.Max(t => t.R) > mr_ucl ? list.Max(t => t.R) : mr_ucl;
                double mrMin = list.Min(t => t.R) < mr_lcl ? list.Min(t => t.R) : mr_lcl;

                //计算标准偏差
                double i_std = list.Select(t => t.EX).StandardDeviation();
                double mr_std = mr_cl / factor["d2"][5];

                var x_data = list.Select(t => new SampleDataCalcModel { Id = t.Id, Batch = t.Batch, Seq = t.Seq, Time = t.Time, Value = t.X }).ToList();
                var mr_data = list.Select(t => new SampleDataCalcModel { Id = t.Id, Batch = t.Batch, Seq = t.Seq, Time = t.Time, Value = t.R }).ToList();

                //I控制图
                response.X = new
                {
                    EXCEPTION_ACTION = actions?.Where(t => t.CCHART_TYPE == 0)?.Select(t => new { t.CDATA_ID, t.CIS_LOP, t.CIS_HANDLED, t.CHANDLED_CONTENT, t.CPOINT_COLOR }).ToList(),
                    DATA = list.Select(t => new { t.Id, t.Batch, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), Value = t.X }).OrderBy(t => t.Time).ToList(),
                    UCL = Math.Round(i_ucl, 3),
                    CL = Math.Round(i_cl, 3),
                    LCL = Math.Round(i_lcl, 3),
                    STD = Math.Round(i_std, 4),
                    // 计算单值控制图异常点
                    VIOLATING_POINTS = Calc_X_ViolationPointByRule(x_data, i_ucl, i_cl, i_lcl, usl, lsl, rules),
                    // 返回Y轴的最大值和最小值给前端
                    STATS = new { MAX = Math.Round(iMax, 1), MIN = Math.Round(iMin, 1) }
                };
                //MR控制图
                response.R = new
                {
                    EXCEPTION_ACTION = actions?.Where(t => t.CCHART_TYPE == 1)?.Select(t => new { t.CDATA_ID, t.CIS_LOP, t.CIS_HANDLED, t.CHANDLED_CONTENT, t.CPOINT_COLOR }).ToList(),
                    DATA = list.Select(t => new { t.Id, t.Batch, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), Value = t.R }).OrderBy(t => t.Time).ToList(),
                    UCL = Math.Round(mr_ucl, 3),
                    CL = Math.Round(mr_cl, 3),
                    LCL = Math.Round(mr_lcl, 3),
                    STD = Math.Round(mr_std, 4),
                    // 计算移动极差控制图异常点
                    VIOLATING_POINTS = Calc_MR_ViolationPointByRule(mr_data, mr_ucl, mr_cl, mr_lcl, usl, lsl, rules),
                    // 返回Y轴的最大值和最小值给前端
                    STATS = new { MAX = Math.Round(mrMax, 1), MIN = Math.Round(mrMin, 1) }
                };

                #endregion

                #region 拟合正态

                var min = checkData.Min(t => t.Value);
                if (lsl > 0)
                {
                    min = Math.Min(checkData.Min(t => t.Value), lsl);
                }
                var max = Math.Max(checkData.Max(t => t.Value), usl);
                var length = Math.Round(1 + 3.3 * Math.Log10(batchNum), 0);//计算组数
                var delta = Math.Round((max - min) / length, 2);//计算组距
                //分隔数据
                var divide = new List<double> { 0 };
                //拟合曲线
                var fitted = new List<double>();

                double interval = (max - min) / 100; //为了得到平滑的曲线将区间分成100份
                for (double x = min; x <= max; x += interval)
                {
                    fitted.Add(x);
                }

                //分隔数据
                for (int i = 0; i <= length + 1; i++)
                {
                    var value = Math.Round(min + i * delta, 2);
                    if (!divide.Contains(value))
                    {
                        divide.Add(value);
                    }
                }

                //频数
                var series = new Dictionary<double, int>();
                for (int i = 0; i < divide.Count; i++)
                {
                    var count = 0;
                    if (i < divide.Count - 1)
                    {
                        count = checkData.Count(t => t.Value >= divide[i] && t.Value < divide[i + 1]);
                    }
                    else
                    {
                        count = checkData.Count(t => t.Value >= divide[i]);
                    }
                    series.Add(divide[i], count);
                }

                var std = checkData.Select(t => t.Value).StandardDeviation();

                //拟合正态
                var items = series.Select(x => new
                {
                    DIVIDE = Math.Round(x.Key, 2),
                    COUNT = x.Value,
                    TOTAL_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x.Key, i_cl, std, false), 9),
                    GROUP_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x.Key, i_cl, mr_std, false), 9)
                }).ToList();
                var fittedCurve = fitted.Select(x => new
                {
                    DIVIDE = Math.Round(x, 2),
                    TOTAL_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x, i_cl, std, false), 9),
                    GROUP_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x, i_cl, mr_std, false), 9)
                }).ToList();

                //计算P值
                double P = CalculateP(checkData, i_cl, std, out double A2);

                response.NORMDIST = new { DATA = items, USL = usl, LSL = lsl, P = Math.Round(P, 4), A2 = Math.Round(A2, 4), FITTED_CURVE = fittedCurve };

                #endregion

                #region 过程能力

                double cpk = usl == 0 ? Math.Round((i_cl - lsl) / (3 * mr_std), 3) : Math.Round(Math.Min((usl - i_cl) / (3 * mr_std), (i_cl - lsl) / (3 * mr_std)), 3);
                double ppk = usl == 0 ? Math.Round((i_cl - lsl) / (3 * i_std), 3) : Math.Round(Math.Min((usl - i_cl) / (3 * i_std), (i_cl - lsl) / (3 * i_std)), 3);
                double cp = usl == 0 || lsl == 0 ? 0 : Math.Round((usl - lsl) / (6 * mr_std), 3);
                double cpl = lsl == 0 ? 0 : Math.Round((i_cl - lsl) / (3 * mr_std), 3);
                double cpu = usl == 0 ? 0 : Math.Round((usl - i_cl) / (3 * mr_std), 3);
                double pp = usl == 0 || lsl == 0 ? 0 : Math.Round((usl - lsl) / (6 * i_std), 3);
                double ppl = lsl == 0 ? 0 : Math.Round((i_cl - lsl) / (3 * i_std), 3);
                double ppu = usl == 0 ? 0 : Math.Round((usl - i_cl) / (3 * i_std), 3);

                //过程汇总
                var summary = new
                {
                    SPEC_UP_LIMIT = usl,
                    SPEC_LOW_LIMIT = lsl,
                    BATCH_NUM = batchNum,
                    SAMPLE_MEAN = Math.Round(i_cl, 3),
                    INNER_SIGMA = Math.Round(mr_std, 6),
                    TOTAL_SIGMA = Math.Round(i_std, 6),
                    STABILITY_INDEX = Math.Round(i_std / mr_std, 6)
                };
                //组内Sigma能力
                var innerSigma = new { CPK = cpk, CPL = cpl, CPU = cpu, CP = cp };
                //总Sigma能力
                var totalSigma = new { PPK = ppk, PPL = ppl, PPU = ppu, PP = pp };
                //低于下规格限(期望组内百分比)
                var lseer_lsl_group = lsl == 0 ? 0 : ExcelFunctions.NormDist(lsl, i_cl, mr_std, true);
                //高于上规格限(期望组内百分比)
                var greater_usl_group = usl == 0 ? 0 : 1 - ExcelFunctions.NormDist(usl, i_cl, mr_std, true);
                //低于下规格限(期望组内百分比)
                var lseer_lsl_total = lsl == 0 ? 0 : ExcelFunctions.NormDist(lsl, i_cl, i_std, true);
                //高于上规格限(期望组内百分比)
                var greater_usl_total = usl == 0 ? 0 : 1 - ExcelFunctions.NormDist(usl, i_cl, i_std, true);
                //不合格
                var ng = new List<object>
                {
                    new {
                        ITEM_NAME="低于下规格限",
                        OBSERVE=lsl == 0 ? 0 :Math.Round(x_data.Count(x => x.Value < lsl)/(double)batchNum, 4),
                        INNER_EXPECT=Math.Round(lseer_lsl_group * 100, 4),
                        TOTAL_EXPECT=Math.Round(lseer_lsl_total * 100, 4) },
                    new {
                        ITEM_NAME="高于上规格限",
                        OBSERVE=usl == 0 ? 0 :Math.Round(x_data.Count(x =>  x.Value > usl)/(double)batchNum, 4),
                        INNER_EXPECT=Math.Round(greater_usl_group * 100, 4),
                        TOTAL_EXPECT=Math.Round(greater_usl_total * 100, 4) },
                    new {
                        ITEM_NAME="规格外合计",
                        OBSERVE=Math.Round(x_data.Count(x => x.Value < lsl || x.Value > usl)/(double)batchNum, 4),
                        INNER_EXPECT=Math.Round((lseer_lsl_group+greater_usl_group) * 100, 4),
                        TOTAL_EXPECT=Math.Round((lseer_lsl_total+greater_usl_total) * 100, 4)
                    }
                };

                //过程能力
                var cov = Math.Round(i_std / i_cl, 4);
                var mean = Math.Round(Math.Abs(i_cl - (lsl + usl) / 2) / (Math.Abs(lsl - usl) / 2), 4);
                response.PROCESS_CAPABILITY = new { PROCESS_SUMMARY = summary, INNER_SIGMA = innerSigma, TOTAL_SIGMA = totalSigma, NG = ng, COV = cov, MEAN = mean };

                #endregion
            }
            catch (Exception)
            {
                throw;
            }
            return response;
        }

        /// <summary>
        /// 获取控制型控制图数据
        /// </summary>
        /// <param name="data">控制图数据</param>
        public SampleDataResponseModel GetControlChartData(TBL_SPC_MONITOR data)
        {
            SampleDataResponseModel response = new SampleDataResponseModel();
            try
            {
                double usl = Convert.ToDouble(data.CSPEC_UP_LIMIT);
                double lsl = Convert.ToDouble(data.CSPEC_LOW_LIMIT);

                response.USL = usl;
                response.LSL = lsl;

                int index = 0;
                var checkData = data.CSAMPLE_DATA
                    .OrderBy(t => t.CCHECK_TIME)
                    .Select(t => new SampleDataCalcModel
                    {
                        Id = t.CID,
                        Batch = t.CBATCH_NO,
                        Seq = index++,
                        Time = t.CCHECK_TIME,
                        Value = Convert.ToDouble(t.CTEST_VALUE)
                    })
                    .ToList();

                #region 计算控制图

                var batchNum = checkData.Count;
                var mr_datas = CalculateMovingRange(checkData);
                double movingMean = mr_datas.Sum(t => t.Value) / (mr_datas.Count - 1);

                // 获取I控制图的UCL、CL和LCL
                double i_cl = Convert.ToDouble(data.CUCL_MIDDLE);
                double i_ucl = Convert.ToDouble(data.CUCL_UP_LIMIT);
                double i_lcl = Convert.ToDouble(data.CUCL_LOW_LIMIT);

                // 获取MR控制图的UCL、CL和LCL
                double mrStdDev = mr_datas.Select(t => t.Value).StandardDeviation();

                double mr_cl = Convert.ToDouble(data.CLCL_MIDDLE);
                double mr_ucl = Convert.ToDouble(data.CLCL_UP_LIMIT);
                double mr_lcl = Convert.ToDouble(data.CLCL_LOW_LIMIT);

                double iMax = (new[] { checkData.Max(t => t.Value), usl, i_ucl }).Max();
                double iMin = (new[] { checkData.Min(t => t.Value), lsl, i_lcl }).Min();
                double mrMax = mr_datas.Max(t => t.Value) > mr_ucl ? mr_datas.Max(t => t.Value) : mr_ucl;
                double mrMin = mr_datas.Min(t => t.Value) < mr_lcl ? mr_datas.Min(t => t.Value) : mr_lcl;

                //I控制图
                response.X = new
                {
                    EXCEPTION_ACTION = data.CEXCEPTION_ACTION?.Where(t => t.CCHART_TYPE == 0)?.Select(t => new { t.CDATA_ID, t.CIS_LOP, t.CIS_HANDLED, t.CHANDLED_CONTENT, t.CPOINT_COLOR }).ToList(),
                    DATA = checkData.Select(t => new { t.Id, t.Batch, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), t.Value }).OrderBy(t => t.Time).ToList(),
                    UCL = Math.Round(i_ucl, 3),
                    CL = Math.Round(i_cl, 3),
                    LCL = Math.Round(i_lcl, 3),
                    STD = Math.Round(checkData.Select(t => t.Value).StandardDeviation(), 6),
                    // 计算单值控制图异常点
                    VIOLATING_POINTS = Calc_X_ViolationPointByRule(checkData, i_ucl, i_cl, i_lcl, usl, lsl, data.CRULES),
                    STATS = new { MAX = Math.Round(iMax + 1, 1), MIN = Math.Round(iMin - 1, 1) }
                };
                //MR控制图
                response.R = new
                {
                    EXCEPTION_ACTION = data.CEXCEPTION_ACTION?.Where(t => t.CCHART_TYPE == 1)?.Select(t => new { t.CDATA_ID, t.CIS_LOP, t.CIS_HANDLED, t.CHANDLED_CONTENT, t.CPOINT_COLOR }).ToList(),
                    DATA = mr_datas.Select(t => new { t.Id, t.Batch, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), t.Value }).OrderBy(t => t.Time).ToList(),
                    UCL = Math.Round(mr_ucl, 3),
                    CL = Math.Round(mr_cl, 3),
                    LCL = Math.Round(mr_lcl, 3),
                    STD = Math.Round(mrStdDev, 4),
                    // 计算移动极差控制图异常点
                    VIOLATING_POINTS = Calc_MR_ViolationPointByRule(mr_datas, mr_ucl, mr_cl, mr_lcl, usl, lsl, data.CRULES),
                    STATS = new { MAX = Math.Round(mrMax, 1), MIN = Math.Round(mrMin, 1) }
                };

                #endregion

                #region 拟合正态

                var min = checkData.Min(t => t.Value);
                if (lsl > 0)
                {
                    min = Math.Min(checkData.Min(t => t.Value), lsl);
                }
                var max = Math.Max(checkData.Max(t => t.Value), usl);
                var length = Math.Round(1 + 3.3 * Math.Log10(batchNum), 0);//计算组数
                var delta = (max - min) / length;//计算组距
                //分隔数据
                var divide = new List<double> { 0 };
                //拟合曲线
                var fitted = new List<double>();

                double interval = (max - min) / 100; //为了得到平滑的曲线将区间分成100份
                for (double x = min; x <= max; x += interval)
                {
                    fitted.Add(x);
                }

                //分隔数据
                for (int i = 0; i <= length + 1; i++)
                {
                    if (!divide.Contains(min + i * delta))
                    {
                        divide.Add(min + i * delta);
                    }
                }

                //频数
                var series = new Dictionary<double, int>();
                for (int i = 0; i < divide.Count; i++)
                {
                    var count = 0;
                    if (i < divide.Count - 1)
                    {
                        count = checkData.Count(t => t.Value >= divide[i] && t.Value < divide[i + 1]);
                    }
                    else
                    {
                        count = checkData.Count(t => t.Value >= divide[i]);
                    }
                    series.Add(divide[i], count);
                }

                //计算标准偏差
                double i_std = checkData.Select(t => t.Value).OrderBy(t => t).StandardDeviation();
                double mr_std = movingMean / D2;

                //拟合正态
                var items = series.Select(x => new
                {
                    DIVIDE = Math.Round(x.Key, 1),
                    COUNT = x.Value,
                    TOTAL_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x.Key, i_cl, i_std, false), 9),
                    GROUP_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x.Key, i_cl, mr_std, false), 9)
                }).ToList();
                var fittedCurve = fitted.Select(x => new
                {
                    DIVIDE = Math.Round(x, 1),
                    TOTAL_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x, i_cl, i_std, false), 9),
                    GROUP_FITTED_CURVE = Math.Round(ExcelFunctions.NormDist(x, i_cl, mr_std, false), 9)
                }).ToList();

                //计算P值
                double P = CalculateP(checkData, i_cl, i_std, out double A2);

                response.NORMDIST = new { DATA = items, USL = usl, LSL = lsl, P = Math.Round(P, 4), A2 = Math.Round(A2, 4), FITTED_CURVE = fittedCurve };

                #endregion

                #region 过程能力

                double cpk = usl == 0 ? Math.Round((i_cl - lsl) / (3 * mr_std), 3) : Math.Round(Math.Min((usl - i_cl) / (3 * mr_std), (i_cl - lsl) / (3 * mr_std)), 3);
                double ppk = usl == 0 ? Math.Round((i_cl - lsl) / (3 * i_std), 3) : Math.Round(Math.Min((usl - i_cl) / (3 * i_std), (i_cl - lsl) / (3 * i_std)), 3);
                double cp = usl == 0 || lsl == 0 ? 0 : Math.Round((usl - lsl) / (6 * mr_std), 3);
                double cpl = lsl == 0 ? 0 : Math.Round((i_cl - lsl) / (3 * mr_std), 3);
                double cpu = usl == 0 ? 0 : Math.Round((usl - i_cl) / (3 * mr_std), 3);
                double pp = usl == 0 || lsl == 0 ? 0 : Math.Round((usl - lsl) / (6 * i_std), 3);
                double ppl = lsl == 0 ? 0 : Math.Round((i_cl - lsl) / (3 * i_std), 3);
                double ppu = usl == 0 ? 0 : Math.Round((usl - i_cl) / (3 * i_std), 3);

                //过程汇总
                var summary = new
                {
                    SPEC_UP_LIMIT = usl,
                    SPEC_LOW_LIMIT = lsl,
                    BATCH_NUM = batchNum,
                    SAMPLE_MEAN = Math.Round(i_cl, 4),
                    INNER_SIGMA = Math.Round(mr_std, 6),
                    TOTAL_SIGMA = Math.Round(i_std, 6),
                    STABILITY_INDEX = Math.Round(i_std / mr_std, 6)
                };
                //组内Sigma能力
                var innerSigma = new { CPK = cpk, CPL = cpl, CPU = cpu, CP = cp };
                //总Sigma能力
                var totalSigma = new { PPK = ppk, PPL = ppl, PPU = ppu, PP = pp };
                //低于下规格限(期望组内百分比)
                var lseer_lsl_group = lsl == 0 ? 0 : ExcelFunctions.NormDist(lsl, i_cl, mr_std, true);
                //高于上规格限(期望组内百分比)
                var greater_usl_group = usl == 0 ? 0 : 1 - ExcelFunctions.NormDist(usl, i_cl, mr_std, true);
                //低于下规格限(期望组内百分比)
                var lseer_lsl_total = lsl == 0 ? 0 : ExcelFunctions.NormDist(lsl, i_cl, i_std, true);
                //高于上规格限(期望组内百分比)
                var greater_usl_total = usl == 0 ? 0 : 1 - ExcelFunctions.NormDist(usl, i_cl, i_std, true);
                //不合格
                var ng = new List<object>
                {
                    new { ITEM_NAME="低于下规格限",OBSERVE=lsl == 0 ? 0 :Math.Round(checkData.Count(x => x.Value < lsl)/(double)batchNum, 4),INNER_EXPECT=Math.Round(lseer_lsl_group * 100, 4),TOTAL_EXPECT=Math.Round(lseer_lsl_total * 100, 4) },
                    new { ITEM_NAME="高于上规格限",OBSERVE=usl == 0 ? 0 :Math.Round(checkData.Count(x =>  x.Value > usl)/(double)batchNum, 4),INNER_EXPECT=Math.Round(greater_usl_group * 100, 4),TOTAL_EXPECT=Math.Round(greater_usl_total * 100, 4) },
                    new { ITEM_NAME="规格外合计",OBSERVE=Math.Round(checkData.Count(x => x.Value < lsl || x.Value > usl)/(double)batchNum, 4),INNER_EXPECT=Math.Round((lseer_lsl_group+greater_usl_group) * 100, 4),TOTAL_EXPECT=Math.Round((lseer_lsl_total+greater_usl_total) * 100, 4) }
                };

                //过程能力
                var cov = Math.Round(i_std / i_cl, 4);
                var mean = Math.Round(Math.Abs(i_cl - (lsl + usl) / 2) / (Math.Abs(lsl - usl) / 2), 4);
                response.PROCESS_CAPABILITY = new { PROCESS_SUMMARY = summary, INNER_SIGMA = innerSigma, TOTAL_SIGMA = totalSigma, NG = ng, COV = cov, MEAN = mean };

                #endregion
            }
            catch (Exception)
            {
                throw;
            }
            return response;
        }

        /// <summary>
        /// 计算P值
        /// </summary>
        /// <param name="checkData">检测数据</param>
        /// <param name="i_cl">I控制图中线</param>
        /// <param name="stdDev">标准差</param>
        /// <param name="A2">A2</param>
        double CalculateP(List<SampleDataCalcModel> checkData, double i_cl, double stdDev, out double A2)
        {
            var batchNum = checkData.Count;

            double[] value1 = checkData.OrderBy(t => t.Value).Select(t => ExcelFunctions.NormDist(t.Value, i_cl, stdDev, true)).ToArray();
            double[] value2 = checkData.OrderByDescending(t => t.Value).Select(t => 1 - ExcelFunctions.NormDist(t.Value, i_cl, stdDev, true)).ToArray();
            var value3 = Enumerable.Range(0, batchNum).Select(t => (2 * (t + 1) - 1, Math.Log(value1[t]), Math.Log(value2[t]))).Sum(t => t.Item1 * (t.Item2 + t.Item3));

            A2 = -batchNum - 1.0 / batchNum * value3;
            double A22 = A2 * (1 + 0.75 / batchNum + 2.25 / (batchNum * batchNum));

            double P = 0;

            if (A22 < 13 && A22 > 0.6)
            {
                P = Math.Exp(1.2937 - (5.709 * A22) + (0.0186 * A22 * A22));
            }
            else if (A22 < 0.6 && A22 > 0.34)
            {
                P = Math.Exp(0.9177 - (4.279 * A22) - (1.38 * A22 * A22));
            }
            else if (A22 < 0.34 && A22 > 0.2)
            {
                P = 1 - Math.Exp(-8.318 + (42.796 * A22) - (59.938 * A22 * A22));
            }
            else if (A22 < 0.2)
            {
                P = 1 - Math.Exp(-13.436 + (101.14 * A22) - (223.73 * A22 * A22));
            }

            return P;
        }

        /// <summary>
        /// 获取单值图异常数据
        /// </summary>
        /// <param name="checkData">检测数据</param>
        /// <param name="upLimit">上限UCL</param>
        /// <param name="cl">中心限CL</param>
        /// <param name="lowLimit">下限LCL</param>
        /// <param name="usl">规格上限</param>
        /// <param name="lsl">规格下限</param>
        /// <param name="rules">SPC判异规则</param>
        object? Calc_X_ViolationPointByRule(List<SampleDataCalcModel> checkData, double upLimit, double cl, double lowLimit, double usl, double lsl, List<TBL_SPC_RULE>? rules)
        {
            var violation_point = CalcViolationPointByRule(checkData, upLimit, cl, lowLimit, usl, lsl, 0, rules);
            if (violation_point == null)
            {
                return null;
            }
            return violation_point.Select(t => new { t.Id, t.Batch, t.Desc, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), t.Value }).ToList();
        }

        /// <summary>
        /// 获取单值差值图异常数据
        /// </summary>
        /// <param name="checkData">检测数据</param>
        /// <param name="upLimit">上限UCL</param>
        /// <param name="cl">中心限CL</param>
        /// <param name="lowLimit">下限LCL</param>
        /// <param name="usl">规格上限</param>
        /// <param name="lsl">规格下限</param>
        /// <param name="rules">SPC判异规则</param>
        object? Calc_MR_ViolationPointByRule(List<SampleDataCalcModel> checkData, double upLimit, double cl, double lowLimit, double usl, double lsl, List<TBL_SPC_RULE>? rules)
        {
            var violation_point = CalcViolationPointByRule(checkData, upLimit, cl, lowLimit, usl, lsl, 1, rules);
            if (violation_point == null)
            {
                return null;
            }
            return violation_point.Select(t => new { t.Id, t.Batch, t.Desc, t.Seq, Time = t.Time?.ToString("yyyy-MM-dd HH:mm:ss"), t.Value }).ToList();
        }

        /// <summary>
        /// 获取异常数据
        /// </summary>
        /// <param name="data">平均值数据</param>
        /// <param name="upLimit">上限UCL</param>
        /// <param name="cl">中心限CL</param>
        /// <param name="lowLimit">下限LCL</param>
        /// <param name="usl">规格上限</param>
        /// <param name="lsl">规格下限</param>
        /// <param name="chartType">控制图类型（0：单值控制图，1：移动极差控制图）</param>
        /// <param name="rules">SPC判异规则</param>
        public List<SampleDataCalcModel> CalcViolationPointByRule(List<SampleDataCalcModel> data, double upLimit, double cl, double lowLimit, double usl, double lsl, int chartType, List<TBL_SPC_RULE>? rules)
        {
            var violation_point = new List<SampleDataCalcModel>();

            if (rules == null || !rules.Any(t => t.CIS_CHECKED))
            {
                return violation_point;
            }

            rules = rules.FindAll(t => t.CIS_CHECKED || t.CSEQ == 1);

            for (int i = 0; i < data.Count; i++)
            {
                var error = new StringBuilder();
                var side = data[i].Value > cl ? 1 : 2;
                var sort = i > 0 ? (data[i].Value > data[i - 1].Value ? 1 : 2) : 0;
                data[i].Rules = new List<(long Key, string Value)>();

                foreach (var item in rules)
                {
                    //1个点距离中心线大于3个标准差
                    if (item.CSEQ == 1)
                    {
                        var up_std = Math.Round(cl + (upLimit - cl) / 3 * Convert.ToDouble(item.CPARAM[0]), 3, MidpointRounding.AwayFromZero);
                        var low_std = Math.Round(cl - (cl - lowLimit) / 3 * Convert.ToDouble(item.CPARAM[0]), 3, MidpointRounding.AwayFromZero);

                        if (data[i].Value > up_std || data[i].Value < low_std)
                        {
                            error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                            data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                        }
                    }
                    if (chartType == 0)
                    {
                        //连续N点在中心线的同一侧
                        if (item.CSEQ == 2)
                        {
                            var list = violation_point.Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1).Take(Convert.ToInt32(item.CPARAM[0]) - 1).ToList();
                            if (list?.Count >= Convert.ToInt32(item.CPARAM[0]) - 1 && list.All(x => x.Side == side))
                            {
                                error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                            }
                        }
                        //连续N点全部递增或者递减
                        else if (item.CSEQ == 3)
                        {
                            var list = violation_point.Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1).Take(Convert.ToInt32(item.CPARAM[0]) - 1).ToList();
                            if (list?.Count >= Convert.ToInt32(item.CPARAM[0]) - 1 && list.All(x => x.Sort == sort))
                            {
                                error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                            }
                        }
                        //连续N点上下交错
                        else if (item.CSEQ == 4)
                        {
                            if (i >= Convert.ToInt32(item.CPARAM[0]))
                            {
                                var list = violation_point.Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1).Take(Convert.ToInt32(item.CPARAM[0]) - 1).ToList();
                                if (list.Count >= Convert.ToInt32(item.CPARAM[0]) - 1)
                                {
                                    var number = 1;
                                    data[i].Sort = sort;
                                    list.Add(data[i]);
                                    for (int j = 1; j < list.Count; j++)
                                    {
                                        if (list[j].Sort == list[j - 1].Sort)
                                        {
                                            break;
                                        }
                                        number++;
                                    }
                                    if (number >= Convert.ToInt32(item.CPARAM[0]))
                                    {
                                        error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                        data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                                    }
                                }
                            }
                        }
                        //N点(K)中存在K-1个点距离中心线(同侧)大于2个标准差
                        else if (item.CSEQ == 5)
                        {
                            if (i >= Convert.ToInt32(item.CPARAM[0]) - 1)
                            {
                                var up_std = Math.Round(cl + (upLimit - cl) / 3 * Convert.ToDouble(item.CPARAM[1]), 3, MidpointRounding.AwayFromZero);
                                var low_std = Math.Round(cl - (cl - lowLimit) / 3 * Convert.ToDouble(item.CPARAM[1]), 3, MidpointRounding.AwayFromZero);

                                var count = violation_point
                                    .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                    .Take(Convert.ToInt32(item.CPARAM[0]) - 1)
                                    .Count(x => x.Side == side && (x.Value > up_std || x.Value < low_std));
                                if (data[i].Value > up_std || data[i].Value < low_std)
                                {
                                    if (count + 1 >= Convert.ToInt32(item.CPARAM[0]) - 1)
                                    {
                                        error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                        data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                                    }
                                }
                            }
                        }
                        //N点(K)中存在K-1个点距离中心线(同侧)大于1个标准差
                        else if (item.CSEQ == 6)
                        {
                            if (i >= Convert.ToInt32(item.CPARAM[0]) - 1)
                            {
                                var up_std = Math.Round(cl + (upLimit - cl) / 3 * Convert.ToDouble(item.CPARAM[1]), 3, MidpointRounding.AwayFromZero);
                                var low_std = Math.Round(cl - (cl - lowLimit) / 3 * Convert.ToDouble(item.CPARAM[1]), 3, MidpointRounding.AwayFromZero);

                                var count = violation_point
                                    .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                    .Take(Convert.ToInt32(item.CPARAM[0]) - 1)
                                    .Count(x => x.Side == side && (x.Value > up_std || x.Value < low_std));
                                if (data[i].Value > up_std || data[i].Value < low_std)
                                {
                                    count++;
                                }
                                if (count >= Convert.ToInt32(item.CPARAM[0]) - 1)
                                {
                                    error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                    data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                                }
                            }
                        }
                        //连续N点距离中心线(任一侧)1个标准差以内
                        else if (item.CSEQ == 7)
                        {
                            var up_std = Math.Round(cl + (upLimit - cl) / 3, 3, MidpointRounding.AwayFromZero);
                            var low_std = Math.Round(cl - (cl - lowLimit) / 3, 3, MidpointRounding.AwayFromZero);

                            var count = violation_point
                                .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                .Take(Convert.ToInt32(item.CPARAM[0]) - 1)
                                .Count(x => x.Value < up_std && x.Value > low_std);
                            if (data[i].Value < up_std && data[i].Value > low_std)
                            {
                                count++;
                            }
                            if (count == Convert.ToInt32(item.CPARAM[0]))
                            {
                                error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                            }
                        }
                        //连续N点距离中心线(任一侧)大于1个标准差
                        else if (item.CSEQ == 8)
                        {
                            var up_std = Math.Round(cl + (upLimit - cl) / 3, 3, MidpointRounding.AwayFromZero);
                            var low_std = Math.Round(cl - (cl - lowLimit) / 3, 3, MidpointRounding.AwayFromZero);

                            var count = violation_point
                                .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                .Take(Convert.ToInt32(item.CPARAM[0]) - 1)
                                .Count(x => x.Value > up_std || x.Value < low_std);
                            if (data[i].Value > up_std || data[i].Value < low_std)
                            {
                                count++;
                            }
                            if (count == Convert.ToInt32(item.CPARAM[0]))
                            {
                                error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                            }
                        }
                        //连续N点均值偏移1.5个标准差（请注意是均值！）
                        else if (item.CSEQ == 9)
                        {
                            if (i >= Convert.ToInt32(item.CPARAM[0]) - 1)
                            {
                                var list = violation_point
                                    .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                    .Take(Convert.ToInt32(item.CPARAM[0]))
                                    .ToList() ?? new List<SampleDataCalcModel>();
                                list.Add(data[i]);
                                if (list.Count == Convert.ToInt32(item.CPARAM[0]))
                                {
                                    var sigma = Math.Round((upLimit + lowLimit) / 6 * Convert.ToDouble(item.CPARAM[1]), 3, MidpointRounding.AwayFromZero);
                                    var diff = Math.Abs(list.Average(t => t.Value) - cl);
                                    if (diff > sigma)
                                    {
                                        error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                        data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                                    }
                                }
                            }
                        }
                        //连续N点存在2点以上距离中心线大于3个标准差(*)
                        else if (item.CSEQ == 10)
                        {
                            if (i >= Convert.ToInt32(item.CPARAM[0]) - 1)
                            {
                                var up_std = Math.Round(cl + (upLimit - cl) / 3 * Convert.ToDouble(item.CPARAM[2]), 3, MidpointRounding.AwayFromZero);
                                var low_std = Math.Round(cl - (cl - lowLimit) / 3 * Convert.ToDouble(item.CPARAM[2]), 3, MidpointRounding.AwayFromZero);

                                var list = violation_point
                                    .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                    .Take(Convert.ToInt32(item.CPARAM[0]) - 1)
                                    .Where(x => !x.Rules.Any(t => t.Key == item.CID) && x.Value > up_std || x.Value < low_std)
                                    .ToList() ?? new List<SampleDataCalcModel>();
                                if (data[i].Value > up_std || data[i].Value < low_std)
                                {
                                    list.Add(data[i]);
                                }
                                if (list.Count >= Convert.ToInt32(item.CPARAM[1]))
                                {
                                    foreach (var temp in list.Where(t => !t.Rules.Any(t => t.Key == item.CID)))
                                    {
                                        temp.Desc += $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>";
                                        if (data[i].Value > up_std || data[i].Value < low_std)
                                        {
                                            error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                        }
                                        data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                                    }
                                }
                            }
                        }
                        //超出内控线，内控线上限n，内控线下限n
                        else if (item.CSEQ == 11)
                        {
                            if (data[i].Value > item.CPARAM[0] || data[i].Value < item.CPARAM[1])
                            {
                                error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                            }
                        }
                        //连续10点的均值偏移大于T/2*30%——均值偏移（K）管控，仅适用与双边公差（单边公差无法计算T）
                        else if (item.CSEQ == 12)
                        {
                            if (usl > 0 && lsl > 0 && i >= Convert.ToInt32(item.CPARAM[0]) - 1)
                            {
                                var list = violation_point
                                    .Skip(i - Convert.ToInt32(item.CPARAM[0]) + 1)
                                    .Take(Convert.ToInt32(item.CPARAM[0]))
                                    .ToList() ?? new List<SampleDataCalcModel>();
                                list.Add(data[i]);
                                if (list.Count == Convert.ToInt32(item.CPARAM[0]))
                                {
                                    var mean = list.Average(t => t.Value);
                                    var csl = usl - (usl - lsl) / 2;
                                    var target = (usl - lsl) / 2 * (Convert.ToDouble(item.CPARAM[1]) / 100);
                                    if (Math.Abs(mean - csl) > target)
                                    {
                                        error.Append($"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}<br>");
                                        data[i].Rules.Add((item.CID, $"判异准则{item.CSEQ}：{FillRule(item.CCONTENT, item.CPARAM)}"));
                                    }
                                }
                            }
                        }
                    }
                }

                violation_point.Add(new SampleDataCalcModel { Id = data[i].Id, Batch = data[i].Batch, Desc = error.ToString(), Seq = data[i].Seq, Side = side, Sort = sort, Time = data[i].Time, Value = data[i].Value, ChartType = chartType, Rules = data[i].Rules });
            }

            if (violation_point.Any())
            {
                violation_point = violation_point.Where(t => !string.IsNullOrWhiteSpace(t.Desc)).OrderBy(t => t.Time).ToList();
            }

            return violation_point;
        }

        /// <summary>
        /// 计算移动极差
        /// </summary>
        public List<SampleDataCalcModel> CalculateMovingRange(List<SampleDataCalcModel> list)
        {
            var mr = new List<SampleDataCalcModel>();
            for (int i = 0; i < list.Count; i++)
            {
                if (i == 0)
                {
                    mr.Add(new SampleDataCalcModel { Id = list[i].Id, Batch = list[i].Batch, Desc = list[i].Desc, Seq = list[i].Seq, Time = list[i].Time, Value = 0 });
                }
                else
                {
                    mr.Add(new SampleDataCalcModel { Id = list[i].Id, Batch = list[i].Batch, Desc = list[i].Desc, Seq = list[i].Seq, Time = list[i].Time, Value = Math.Round(Math.Abs(list[i].Value - list[i - 1].Value), 4) });
                }
            }
            return mr;
        }

        /// <summary>
        /// 计算移动极差
        /// </summary>
        public double[] CalculateMovingRange(double[] data)
        {
            var mr = new double[data.Length - 1];
            for (int i = 1; i < data.Length; i++)
            {
                mr[i - 1] = Math.Abs(data[i] - data[i - 1]);
            }
            return mr;
        }

        /// <summary>
        /// 填充判异规则的数据值
        /// </summary>
        /// <param name="text">规则内容</param>
        /// <param name="list">规则参数</param>
        /// <param name="str">要填充的占位符</param>
        public string FillRule(string text, double[] list, string str = "N")
        {
            foreach (var item in list)
            {
                var index = text.IndexOf(str);
                if (index == -1)
                {
                    break;
                }
                text = text.Remove(index, str.Length).Insert(index, $"{item}");
            }
            return text;
        }

        /// <summary>
        /// 获取显示维度
        /// </summary>
        /// <param name="dims">选择的维度</param>
        /// <param name="dateTime">当前时间</param>
        public string GetDisplayDimension(int[] dims, DateTime dateTime)
        {
            var dimValue = "";

            if (dims != null && dims.Length > 0)
            {
                if (dims.Length > 1)
                {
                    dims = dims.OrderBy(t => t).ToArray();

                    var GetDimStr = (int dim) =>
                    {
                        var str = "";
                        switch (dim)
                        {
                            case 0:
                                str += $"{dateTime:yyyy}年";
                                break;
                            case 1:
                                str += $"第{(dateTime.Month - 1) / 3 + 1}季度";
                                break;
                            case 2:
                                str += $"{dateTime:MM}月";
                                break;
                            case 3:
                                str += $"第{CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateTime, CalendarWeekRule.FirstDay, DayOfWeek.Sunday)}周";
                                break;
                            case 4:
                                str += $"{dateTime:dd}日";
                                break;
                        }
                        return str;
                    };

                    for (int i = 0; i < dims.Length; i++)
                    {
                        dimValue += GetDimStr(dims[i]);
                    }
                }
                else
                {
                    dimValue = DateTime2Dimension(dims[0], dateTime);
                }
            }
            else
            {
                dimValue = $"{dateTime:yyyy年MM月}";
            }

            return dimValue;
        }

        /// <summary>
        /// 获取显示维度
        /// </summary>
        /// <param name="timeDim">时间分组维度</param>
        /// <param name="dateTime">当前时间</param>
        public string DateTime2Dimension(int timeDim, DateTime dateTime)
        {
            var time = "";

            switch (timeDim)
            {
                case 0: time += $"{dateTime:yyyy}年"; break;
                case 1: time += $"{dateTime:yyyy}年第{(dateTime.Month - 1) / 3 + 1}季度"; break;
                case 2: time += $"{dateTime:yyyy年MM月}"; break;
                case 3: time += $"{dateTime:yyyy}年第{CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateTime, CalendarWeekRule.FirstDay, DayOfWeek.Sunday)}周"; break;
                case 4: time += $"{dateTime:yyyy年MM月dd日}"; break;
            }

            return time;
        }

        /// <summary>
        /// 获取空间维度
        /// </summary>
        /// <param name="SpaceDim">空间分组维度</param>
        /// <param name="CFACTORY_CODE">工厂编码</param>
        /// <param name="CWORKSHOP_CODE">车间编码</param>
        /// <param name="CLINE_CODE">产线编码</param>
        /// <param name="CMA_TYPE_NAME">物料类型编码</param>
        /// <param name="CMA_CODE">物料编码</param>
        public string Space2Dimension(int SpaceDim, string CFACTORY_CODE, string CWORKSHOP_CODE, string CLINE_CODE, string CMA_TYPE_NAME, string CMA_CODE)
        {
            var space = "";

            switch (SpaceDim)
            {
                case 0: space = CFACTORY_CODE; break;
                case 1: space = CWORKSHOP_CODE; break;
                case 2: space = CLINE_CODE; break;
                case 3: space = CMA_TYPE_NAME; break;
                case 4: space = CMA_CODE; break;
            }

            return space;
        }

        /// <summary>
        /// 控制图运行状态颜色
        /// </summary>
        /// <param name="a">无数据接入</param>
        /// <param name="b">数据停止接入</param>
        /// <param name="c">正常运行的控制图</param>
        /// <returns>返回颜色</returns>
        public string StatusToColor(int a, int b, int c)
        {
            if (a > b + c)
            {
                return "红色";
            }
            if (a < b + c && a <= b && b < c)
            {
                return "绿色";
            }
            return "黄色";
        }
    }
}
