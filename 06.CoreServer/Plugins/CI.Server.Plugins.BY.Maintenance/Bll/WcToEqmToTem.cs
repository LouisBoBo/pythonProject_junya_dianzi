using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.BY.Maintenance.DTO;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using SqlSugar.Extensions;
using System.Text;

namespace CI.Server.Plugins.BY.Maintenance.Bll
{
    public class WcToEqmToTem
    {
        private SqlSugarClient _db;

        public WcToEqmToTem(SqlSugarClient db)
        {
            _db = db;
        }


        /// <summary>
        /// 获取点检记录详细信息
        /// </summary>
        /// <param name="obj">过滤条件</param>
        /// <returns>点检记录详细信息</returns>
        //     public dynamic InspectionDetailDatasQuery(InspectionDetailDatasFilter obj)
        //     {
        //         if (obj.time == null)
        //         {
        //             obj.time = DateTime.Now;
        //         }

        //         string startTime;
        //         string endTime;

        //         // 判断接口调用页面类型：0-'点检统计报表'(默认)；1-'9点前点检任务执行情况'
        //         if (obj.statementType == 1)
        //         {
        //             if (obj.classes == 0) // 0-白班；1-晚班
        //             {
        //                 startTime = obj.time.Value.ToString("yyyy-MM-dd");
        //                 endTime = startTime + " 09:00:01";
        //                 startTime = startTime + " 08:00:00";
        //             }
        //             else if (obj.classes == 1)
        //             {
        //                 startTime = obj.time.Value.ToString("yyyy-MM-dd");
        //                 startTime = startTime + " 20:00:00";
        //                 endTime = startTime.ObjToDate().AddHours(1).AddSeconds(1).ToString("yyyy-MM-dd HH:mm:ss");
        //             }
        //             else
        //             {
        //                 startTime = obj.time.Value.ToString("yyyy-MM-dd");
        //                 startTime = startTime + " 00:00:00";
        //                 endTime = startTime + " 23:59:59";
        //             }
        //         }
        //         else
        //         {
        //             if (obj.classes == 0) // 0-白班；1-晚班
        //             {
        //                 startTime = obj.time.Value.ToString("yyyy-MM-dd");
        //                 endTime = startTime + " 20:00:00";
        //                 startTime = startTime + " 08:00:00";
        //             }
        //             else if (obj.classes == 1)
        //             {
        //                 startTime = obj.time.Value.ToString("yyyy-MM-dd");
        //                 startTime = startTime + " 20:00:00";
        //                 endTime = startTime.ObjToDate().AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
        //             }
        //             else
        //             {
        //                 startTime = obj.time.Value.ToString("yyyy-MM-dd");
        //                 startTime = startTime + " 00:00:00";
        //                 endTime = startTime + " 23:59:59";
        //             }
        //         }

        //         DateTime date = obj.time.Value.Date;  // 获取日期部分（时间设为 00:00:00）
        //         // 开始时间：00:00:00
        //         string startDate = date.ToString("yyyy-MM-dd HH:mm:ss");
        //         // 结束时间：23:59:59
        //         string endDate = date.AddDays(1).AddSeconds(-1).ToString("yyyy-MM-dd HH:mm:ss");


        //         //if (obj.classes == 0)
        //         //{

        //         //}
        //         //if (obj.classes == 1)
        //         //{
        //         //    startDate = obj.time.Value.AddHours(20).ToString("yyyy-MM-dd HH:00");
        //         //    endDate = obj.time.Value.AddHours(32).ToString("yyyy-MM-dd HH:00");

        //         //}


        //         StringBuilder sql = new StringBuilder();
        //         sql.Append($@"SELECT a.cid as InspectionId, d.cwc_No as CwcNo, d.cwc_Name as CwcName, c.cwc_no as EqmNo, c.cwc_Name as EqmName, 
        //         a.CTEMP_NO as TemNo, a.CTEMP_Name as TemName, a.CTASK_TYPE as TaskType, a.CTASK_TAG as TaskTag, a.CDATETIME_CREATED as CreatedTime,
        //         format(a.CTASK_STAND_TIME_S, 'MM.dd HH点') + '~' + format(a.CTASK_STAND_TIME_E, 'MM.dd HH点') as dateTime,
        //         (case a.CTASK_STATUS when 0 then '待执行' when 1 then '已执行' when 2 then '超时' when 3 then '不执行' else '补录' end) as TaskState,
        //         a.CEMPOLYEE_NAME + '--' + format(a.CINSPECTION_TIME, 'yyyy-MM-dd HH:mm:ss') as Inspection,
        //         e.CDISPLAY_NAME + '--' + format(a.CCHECK_TIME, 'yyyy-MM-dd HH:mm:ss') as Production,
        //         (case when a.CNEED_PZ_CONFIRM = 0 then '不需要'
        //else g.CDISPLAY_NAME + '-' + format(f.CDATETIME_MODIFIED, 'yyyy-MM-dd HH:mm:ss')
        //end
        //) as ConfirmQuality,
        //         (case when i.CNEED_GY_CONFIRM = 0 then '不需要' 
        //   else j.CDISPLAY_NAME + '-' + format(h.CDATETIME_MODIFIED,'yyyy-MM-dd HH:mm:ss')end ) as ConfirmGy 
        //         FROM TBL_EAM_EM_BY_INSPECTION_H a
        //         LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
        //         LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
        //         LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
        //         LEFT JOIN TBL_EAM_EM_BY_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
        //         LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
        //         LEFT JOIN TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK h ON a.cid = h.ctask_id 
        //     	LEFT JOIN TBL_EAM_EM_TEMPLATE i ON a.CTEMP_ID = i.cid 
        //         LEFT JOIN TBL_SYS_USER j on j.CUSER_NAME = h.CUSER_MODIFIED 
        //         where d.CWC_NO = '{obj.wcNo}' and a.CTASK_TAG like '%第1次%'");

        //         string stateSql = "(";
        //         for (int i = 0; i < obj.state.Length; i++)
        //         {
        //             stateSql += $@"{obj.state[i]},";
        //         }
        //         stateSql = stateSql.Substring(0, stateSql.Length - 1);

        //         if (!obj.state.Contains(5))
        //         {
        //             // ‘9点前点检任务执行情况’查询'已点检'状态的数据需要判断是否在8-9点之内
        //             if (obj.statementType == 1)
        //             {
        //                 // 9点前待检任务
        //                 sql.Append($" and a.CTASK_STAND_TIME_S >= '{startTime}' and a.CTASK_STAND_TIME_S < '{endTime}' ");

        //                 if (obj.state[0] == 1)
        //                 {
        //                     // 已点检
        //                     sql.Append($@" and (a.CTASK_STATUS = 1 or a.CTASK_STATUS = 3 or a.CTASK_STATUS = 4) and a.CINSPECTION_TIME >= '{startTime}' and a.CINSPECTION_TIME < '{endTime}'");
        //                     //sql.Append($@" and a.CTASK_STATUS = 1 and a.CDATETIME_MODIFIED >= '{startTime}' and a.CDATETIME_MODIFIED < '{endTime}'");
        //                 }
        //                 else if (obj.state[0] == 0)
        //                 {
        //                     // 未点检
        //                     sql.Append($@" and ((a.CTASK_STATUS = 0 or a.CTASK_STATUS = 2) or ((a.CTASK_STATUS = 1 or a.CTASK_STATUS = 3 or a.CTASK_STATUS = 4) and a.CINSPECTION_TIME >= '{endTime}' ))");
        //                     //sql.Append($@" and (a.CTASK_STATUS in (0,2,3,4) or (a.CTASK_STATUS = 1 and (a.CDATETIME_MODIFIED < '{startTime}' or a.CDATETIME_MODIFIED >= '{endTime}')))");
        //                 }
        //             }
        //             else
        //             {
        //                 sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate}' and a.CTASK_STAND_TIME_S < '{endDate}' ");
        //                 sql.Append(" and a.CTASK_STATUS in " + stateSql + ")");
        //             }
        //         }
        //         else
        //         {
        //             // 全部任务
        //             sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate}' and a.CTASK_STAND_TIME_S < '{endDate}' ");
        //         }

        //         if (obj.isProduceConfirm != 2) // 0-未确认；1-已确认；2-全部
        //         {
        //             if (obj.isProduceConfirm == 1)
        //             {
        //                 sql.Append(" and a.CCHECK_TIME is not null");
        //             }
        //             else
        //             {
        //                 sql.Append(" and a.CCHECK_TIME is null");
        //             }
        //         }

        //         if (obj.isQualityConfirm != 3) // 0-需确认；1-已确认；2-未确认；3-全部
        //         {
        //             if (obj.isQualityConfirm == 0)
        //             {
        //                 sql.Append(" and a.CNEED_PZ_CONFIRM = 1");
        //             }
        //             else if (obj.isQualityConfirm == 1)
        //             {
        //                 sql.Append(" and f.CDATETIME_MODIFIED is not null");
        //             }
        //             else
        //             {
        //                 sql.Append("  and a.CCHECK_STATUS > 0 and a.CNEED_PZ_CONFIRM = 1 and f.CDATETIME_MODIFIED is null");
        //             }
        //         }

        //         if (obj.IsGyConfirm.HasValue && obj.IsGyConfirm != 3) // 0-需确认；1-已确认；2-未确认；3-全部
        //         {
        //             if (obj.IsGyConfirm == 0)
        //             {
        //                 sql.Append(" and i.CNEED_GY_CONFIRM = 1");
        //             }
        //             else if (obj.IsGyConfirm == 1)
        //             {
        //                 sql.Append(" and h.CDATETIME_MODIFIED is not null");
        //             }
        //             else
        //             {
        //                 sql.Append("  and a.CCHECK_STATUS > 0 and i.CNEED_GY_CONFIRM = 1 and h.CDATETIME_MODIFIED is null");
        //             }
        //         }

        //         sql.Append(" order by c.cwc_name,a.cid");

        //         var data = _db.Ado.GetDataTable(sql.ToString());

        //         return data;
        //     }


        /// <summary>
        /// 查询该设备该模板该时间内的点检记录
        /// </summary>
        /// <param name="obj">过滤条件</param>
        /// <returns>点检记录</returns>
        public dynamic InspectionDatasQuery(InspectionDatasFilter obj)
        {
            DateTime startTime = obj.StartTime;
            DateTime endTime = obj.EndTime;

            // A - 白班；B - 晚班；C - 全部
            if (obj.CSHIFT_NO == "A")
            {
                startTime = startTime.AddHours(8);
                endTime = endTime.AddHours(20);
            }
            else if (obj.CSHIFT_NO == "B")
            {
                startTime = startTime.AddHours(20);
                endTime = endTime.AddDays(1).AddHours(8);
            }
            else
            {
                startTime = obj.StartTime;
                endTime = obj.EndTime.AddDays(1).AddSeconds(-1);
            }

            string sql = $@"SELECT a.cid as InspectionId, d.cwc_No as CwcNo, d.cwc_Name as CwcName, c.cwc_no as EqmNo, c.cwc_Name as EqmName, 
            a.CTEMP_NO as TemNo, a.CTEMP_Name as TemName, a.CTASK_TYPE as TaskType, a.CTASK_TAG as TaskTag, a.CINSTANCE_ID as TemVersion, 
            a.CDATETIME_CREATED as CreatedTime,
            format(a.CTASK_STAND_TIME_S, 'MM.dd HH点') + '~' + format(a.CTASK_STAND_TIME_E, 'MM.dd HH点') as dateTime,
            (case a.CTASK_STATUS when 0 then '待执行' when 1 then '已执行' when 2 then '超时' when 3 then '不执行' else '补录' end) as TaskState,
            a.CEMPOLYEE_NAME + '-' + format(a.CINSPECTION_TIME, 'yyyy-MM-dd HH:mm:ss') as Inspection,
            e.CDISPLAY_NAME + '-' + format(a.CCHECK_TIME, 'yyyy-MM-dd HH:mm:ss') as Production,
            (case when a.CNEED_PZ_CONFIRM=0 then '不需要'
				else g.CDISPLAY_NAME + '-' + format(f.CDATETIME_MODIFIED, 'yyyy-MM-dd HH:mm:ss')
			  end
			) as ConfirmQuality,
            a.CNEED_PZ_CONFIRM IsConfirmQuality,
            (case when i.CNEED_GY_CONFIRM = 0 then '不需要' 
		    else j.CDISPLAY_NAME + '-' + format(h.CDATETIME_MODIFIED,'yyyy-MM-dd HH:mm:ss')end ) as ConfirmGy 
            FROM TBL_EAM_EM_BY_INSPECTION_H a
            LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
            LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
            LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
            LEFT JOIN TBL_EAM_EM_BY_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
            LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
            LEFT JOIN TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK h ON a.cid = h.ctask_id  
        	LEFT JOIN TBL_EAM_EM_TEMPLATE i ON a.CTEMP_ID = i.cid 
            LEFT JOIN TBL_SYS_USER j on j.CUSER_NAME = h.CUSER_MODIFIED 
            where a.CTEMP_NO = '{obj.TemNo}'
            and c.CWC_NO = '{obj.EqmNo}'
            and a.CTASK_STAND_TIME_S >= '{startTime}'
            and a.CTASK_STAND_TIME_S < '{endTime}'
            order by c.cwc_name,a.cid";

            var data = _db.Ado.GetDataTable(sql);
            return data;
        }

        /// <summary>
        /// 获取点检记录详细信息
        /// </summary>
        /// <param name="obj">过滤条件</param>
        /// <returns>点检记录详细信息</returns>
        public dynamic InspectionDetailDatasQuery(InspectionDetailDatasFilter obj)
        {

            try
            {
                // 2. 确定查询时间模式并构建时间范围
                DateTime queryStartTime, queryEndTime;
                bool isTimeRangeQuery;

                DetermineQueryTimeMode(obj, out queryStartTime, out queryEndTime, out isTimeRangeQuery);

                if (queryEndTime < queryStartTime)
                {
                    throw new ArgumentException("结束时间不能小于开始时间");
                }

                // 3. 构建时间范围（如果是当天查询，需要根据班次和报表类型调整）
                List<(DateTime Start, DateTime End)> timeRanges;

                //if (isTimeRangeQuery)
                //{
                // 时间段查询：使用传入的startTime和endTime
                timeRanges = BuildTimeRangeForPeriod(obj, queryStartTime, queryEndTime);
                //}
                //else
                //{
                //    // 当天查询：根据班次和报表类型生成时间范围
                //    timeRanges = BuildTimeRangeForSingleDay(obj, queryStartTime);
                //}

                if (timeRanges == null || !timeRanges.Any())
                {
                    throw new ArgumentException("没有有效的时间范围");
                }

                // 4. 构建参数化 SQL
                var (sql, parameters) = BuildTimeRangeSql(obj, timeRanges);

                // 5. 执行参数化查询
                return _db.Ado.GetDataTable(sql, parameters);


            }
            catch (Exception ex)
            {
                throw new ArgumentException("点检数据查询异常:" + ex.Message);
            }


        }

        private void DetermineQueryTimeMode(InspectionDetailDatasFilter obj, out DateTime queryStartTime, out DateTime queryEndTime, out bool isTimeRangeQuery)
        {
            // 优先级：时间段查询 > 当天查询 > 默认当天
            if (obj.startTime.HasValue && obj.endTime.HasValue)
            {
                // 时间段查询模式
                queryStartTime = obj.startTime.Value;
                queryEndTime = obj.endTime.Value;
                isTimeRangeQuery = true;
            }
            //else if (obj.time.HasValue)
            //{
            //    // 当天查询模式
            //    queryStartTime = obj.time.Value.Date;
            //    queryEndTime = obj.time.Value.Date.AddDays(1).AddSeconds(-1);
            //    isTimeRangeQuery = false;
            //}
            else
            {
                // 默认查询当天
                var today = DateTime.Now.Date;
                queryStartTime = today;
                queryEndTime = today.AddDays(1).AddSeconds(-1);
                isTimeRangeQuery = false;
            }
        }
        /// <summary>
        /// 为时间段查询构建时间范围
        /// </summary>
        private List<(DateTime Start, DateTime End)> BuildTimeRangeForPeriod(
            InspectionDetailDatasFilter obj, DateTime startTime, DateTime endTime)
        {
            var timeRanges = new List<(DateTime Start, DateTime End)>();

            // 如果班次为-1（全部），直接使用原始时间范围，不按天拆分
            if (obj.classes == -1)
            {
                timeRanges.Add((startTime, endTime));
                return timeRanges;
            }

            DateTime currentDate = startTime.Date;
            DateTime lastDate = endTime.Date;

            //遍历查询时间段内的每一天，生成每日班次时间区间
            while (currentDate <= lastDate)
            {
                DateTime rangeStart, rangeEnd;

                // 按报表类型+班次生成每日时间区间
                if (obj.statementType == 1) // 9点前点检任务执行情况
                {
                    //if (obj.classes == 0) // 白班：8:00 - 9:00:01
                    //{
                    //    rangeStart = currentDate.AddHours(8);
                    //    rangeEnd = currentDate.AddHours(9).AddSeconds(1);
                    //}
                    //else if (obj.classes == 1) // 晚班：20:00 - 21:00:01
                    //{
                    //    rangeStart = currentDate.AddHours(20);
                    //    rangeEnd = currentDate.AddHours(21).AddSeconds(1);
                    //}
                    //else // 全部班次：当天00:00 - 23:59:59
                    //{
                    rangeStart = currentDate;
                    rangeEnd = currentDate.AddDays(1).AddSeconds(-1);
                    //}
                }
                else // 点检统计报表
                {
                    //if (obj.classes == 0) // 白班：8:00 - 20:00
                    //{
                    //    rangeStart = currentDate.AddHours(8);
                    //    rangeEnd = currentDate.AddHours(20);
                    //}
                    //else if (obj.classes == 1) // 晚班：20:00 - 次日8:00
                    //{
                    //    rangeStart = currentDate.AddHours(20);
                    //    rangeEnd = currentDate.AddDays(1).AddHours(8);
                    //}
                    //else // 全部班次：当天00:00 - 23:59:59
                    //{
                    rangeStart = currentDate;
                    rangeEnd = currentDate.AddDays(1).AddSeconds(-1);
                    //}
                }

                // 修正时间范围：不超出整体查询的开始/结束时间
                rangeStart = rangeStart < startTime ? startTime : rangeStart;
                rangeEnd = rangeEnd > endTime ? endTime : rangeEnd;

                // 仅添加有效区间（开始 < 结束）
                if (rangeStart < rangeEnd)
                    timeRanges.Add((rangeStart, rangeEnd));

                // 处理下一天
                currentDate = currentDate.AddDays(1);
            }

            return timeRanges;
        }

        //    private List<(DateTime Start, DateTime End)> BuildTimeRangeForSingleDay(
        //InspectionDetailDatasFilter obj, DateTime queryDate)
        //    {
        //        var timeRanges = new List<(DateTime Start, DateTime End)>();
        //        DateTime rangeStart, rangeEnd;

        //        // 按报表类型+班次生成时间区间（与原有逻辑一致）
        //        if (obj.statementType == 1) // 9点前点检任务执行情况
        //        {
        //            if (obj.classes == 0) // 白班：8:00 - 9:00:01
        //            {
        //                rangeStart = queryDate.Date.AddHours(8);
        //                rangeEnd = queryDate.Date.AddHours(9).AddSeconds(1);
        //            }
        //            else if (obj.classes == 1) // 晚班：20:00 - 21:00:01
        //            {
        //                rangeStart = queryDate.Date.AddHours(20);
        //                rangeEnd = queryDate.Date.AddHours(21).AddSeconds(1);
        //            }
        //            else // 全部班次：当天00:00 - 23:59:59
        //            {
        //                rangeStart = queryDate.Date;
        //                rangeEnd = queryDate.Date.AddDays(1).AddSeconds(-1);
        //            }
        //        }
        //        else // 点检统计报表
        //        {
        //            if (obj.classes == 0) // 白班：8:00 - 20:00
        //            {
        //                rangeStart = queryDate.Date.AddHours(8);
        //                rangeEnd = queryDate.Date.AddHours(20);
        //            }
        //            else if (obj.classes == 1) // 晚班：20:00 - 次日8:00
        //            {
        //                rangeStart = queryDate.Date.AddHours(20);
        //                rangeEnd = queryDate.Date.AddDays(1).AddHours(8);
        //            }
        //            else // 全部班次：当天00:00 - 23:59:59
        //            {
        //                rangeStart = queryDate.Date;
        //                rangeEnd = queryDate.Date.AddDays(1).AddSeconds(-1);
        //            }
        //        }

        //        timeRanges.Add((rangeStart, rangeEnd));
        //        return timeRanges;
        //    }

        /// <summary>
        /// 构建时间段查询的SQL
        /// </summary>
        private (string Sql, List<SugarParameter>) BuildTimeRangeSql(
            InspectionDetailDatasFilter obj, List<(DateTime Start, DateTime End)> timeRanges)
        {
            var sqlBuilder = new StringBuilder();
            var parameters = new List<SugarParameter>();

            // 基础查询SQL（添加ISNULL处理空值，避免拼接结果为NULL）
            sqlBuilder.Append($@"SELECT 
        a.cid as InspectionId, 
        d.cwc_No as CwcNo, 
        d.cwc_Name as CwcName, 
        c.cwc_no as EqmNo, 
        c.cwc_Name as EqmName, 
        a.CTEMP_NO as TemNo, 
        a.CTEMP_Name as TemName, 
        a.CTASK_TYPE as TaskType, 
        a.CTASK_TAG as TaskTag, 
        a.CDATETIME_CREATED as CreatedTime,
        FORMAT(a.CTASK_STAND_TIME_S, 'MM.dd HH点') + '~' + FORMAT(a.CTASK_STAND_TIME_E, 'MM.dd HH点') as dateTime,
        CASE a.CTASK_STATUS 
            WHEN 0 THEN '待执行' 
            WHEN 1 THEN '已执行' 
            WHEN 2 THEN '超时' 
            WHEN 3 THEN '不执行' 
            ELSE '补录' 
        END as TaskState,
        ISNULL(a.CEMPOLYEE_NAME, '') + '--' + ISNULL(FORMAT(a.CINSPECTION_TIME, 'yyyy-MM-dd HH:mm:ss'), '') as Inspection,
        ISNULL(e.CDISPLAY_NAME, '') + '--' + ISNULL(FORMAT(a.CCHECK_TIME, 'yyyy-MM-dd HH:mm:ss'), '') as Production,
        CASE WHEN a.CNEED_PZ_CONFIRM = 0 THEN '不需要'
            ELSE ISNULL(g.CDISPLAY_NAME, '') + '-' + ISNULL(FORMAT(f.CDATETIME_MODIFIED, 'yyyy-MM-dd HH:mm:ss'), '')
        END as ConfirmQuality,
        CASE WHEN i.CNEED_GY_CONFIRM = 0 THEN '不需要' 
            ELSE ISNULL(j.CDISPLAY_NAME, '') + '-' + ISNULL(FORMAT(h.CDATETIME_MODIFIED,'yyyy-MM-dd HH:mm:ss'), '')
        END as ConfirmGy 
    FROM TBL_EAM_EM_BY_INSPECTION_H a
    LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
    LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
    LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
    LEFT JOIN TBL_EAM_EM_BY_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
    LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
    LEFT JOIN TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK h ON a.cid = h.ctask_id 
    LEFT JOIN TBL_EAM_EM_TEMPLATE i ON a.CTEMP_ID = i.cid 
    LEFT JOIN TBL_SYS_USER j on j.CUSER_NAME = h.CUSER_MODIFIED 
    WHERE d.CWC_NO = @WcNo 
      AND a.CTASK_TAG LIKE @TaskTag");

            // 基础参数
            parameters.Add(new SugarParameter("@WcNo", obj.wcNo));
            parameters.Add(new SugarParameter("@TaskTag", "%第1次%"));

            // 核心：拼接多时间范围条件（OR连接，全参数化）
            if (timeRanges.Any())
            {
                var timeConditions = new List<string>();
                for (int i = 0; i < timeRanges.Count; i++)
                {
                    string startParam = $"@TimeStart{i}";
                    string endParam = $"@TimeEnd{i}";
                    timeConditions.Add($"(a.CTASK_STAND_TIME_S >= {startParam} AND a.CTASK_STAND_TIME_S < {endParam})");
                    parameters.Add(new SugarParameter(startParam, timeRanges[i].Start));
                    parameters.Add(new SugarParameter(endParam, timeRanges[i].End));
                }
                sqlBuilder.Append(" AND (" + string.Join(" OR ", timeConditions) + ")");
            }

            // 状态筛选条件（优化：全参数化，避免字符串拼接）
            bool queryAllStates = obj.state == null || obj.state.Length == 0 || obj.state.Contains(5);
            if (!queryAllStates)
            {
                if (obj.statementType == 1) // 9点前点检任务执行情况
                {
                    if (obj.state.Contains(1)) // 已点检
                    {
                        // 复用第一个时间范围作为点检时间判断
                        var firstRange = timeRanges.First();
                        sqlBuilder.Append($@" AND (a.CTASK_STATUS in(1,3,4)) 
                    AND a.CINSPECTION_TIME >= @InspectStart 
                    AND a.CINSPECTION_TIME < @InspectEnd");
                        parameters.Add(new SugarParameter("@InspectStart", firstRange.Start));
                        parameters.Add(new SugarParameter("@InspectEnd", firstRange.End));
                    }
                    else if (obj.state.Contains(0)) // 未点检
                    {
                        var firstRange = timeRanges.First();
                        sqlBuilder.Append($@" AND a.CTASK_STATUS in(0,2)
                                              AND a.CINSPECTION_TIME >= @InspectEnd");
                        parameters.Add(new SugarParameter("@InspectEnd", firstRange.End));
                    }
                    else
                    {
                        // 状态参数化（SqlSugar支持数组参数）
                        sqlBuilder.Append(" AND a.CTASK_STATUS IN (@StateList)");
                        parameters.Add(new SugarParameter("@StateList", obj.state));
                    }
                }
                else // 点检统计报表
                {
                    sqlBuilder.Append(" AND a.CTASK_STATUS IN (@StateList)");
                    parameters.Add(new SugarParameter("@StateList", obj.state));
                }
            }

            // 生产确认条件（保留原有逻辑）
            if (obj.isProduceConfirm != 2)
            {
                sqlBuilder.Append(obj.isProduceConfirm == 1
                    ? " AND a.CCHECK_TIME IS NOT NULL"
                    : " AND a.CCHECK_TIME IS NULL");
            }

            // 质量确认条件（保留原有逻辑）
            if (obj.isQualityConfirm != 3)
            {
                if (obj.isQualityConfirm == 0)
                {
                    sqlBuilder.Append(" AND a.CNEED_PZ_CONFIRM = 1");
                }
                else if (obj.isQualityConfirm == 1)
                {
                    sqlBuilder.Append(" AND f.CDATETIME_MODIFIED IS NOT NULL");
                }
                else // 2-未确认
                {
                    sqlBuilder.Append(" AND a.CCHECK_STATUS > 0 AND a.CNEED_PZ_CONFIRM = 1 AND f.CDATETIME_MODIFIED IS NULL");
                }
            }

            // 工艺确认条件（保留原有逻辑）
            if (obj.IsGyConfirm.HasValue && obj.IsGyConfirm != 3)
            {
                if (obj.IsGyConfirm == 0)
                {
                    sqlBuilder.Append(" AND i.CNEED_GY_CONFIRM = 1");
                }
                else if (obj.IsGyConfirm == 1)
                {
                    sqlBuilder.Append(" AND h.CDATETIME_MODIFIED IS NOT NULL");
                }
                else // 2-未确认
                {
                    sqlBuilder.Append(" AND a.CCHECK_STATUS > 0 AND i.CNEED_GY_CONFIRM = 1 AND h.CDATETIME_MODIFIED IS NULL");
                }
            }

            return (sqlBuilder.ToString(), parameters);
        }
    }
}
