using NPOI.Util.ArrayExtensions;
using SqlSugar;
using SqlSugar.Extensions;
using System.Text;
using static CI.Server.Plugins.TPM.PointInspection.InspectionReportController;

namespace CI.Server.Plugins.TPM.PointInspection.Bll
{
    public class WcToEqmToTem
    {
        private SqlSugarClient _db;

        public WcToEqmToTem(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 车间To设备To模板三表关联汇总查询
        /// </summary>
        /// <returns>根据车间分组汇总设备和模板总数</returns>
        public dynamic WcToEqmToTemQuery()
        {
            string sql = $@"select t1.cwc_no as WcNo, t1.cwc_name as WcName, t1.cqty as EqmQty, t2.cqty as TemQty from
            (
            select cwc_no,cwc_name,count(cid) as cqty
            from(
            select distinct c.cid,d.cwc_no,d.cwc_name 
            from TBL_EAM_PM_TEMP_WC_LINK b
            inner join TBL_BD_WC c on b.cwc_id=c.cid
            inner join TBL_BD_WC d on c.cparent=d.cid
            ) t
            group by cwc_no,cwc_name
            ) t1
            left join 
            (
            select cwc_no,cwc_name,count(*) as cqty
            from(
            select distinct d.cwc_no,d.cwc_name, a.CTEMP_NO,a.CTEMP_NAME
            from TBL_EAM_PM_TEMPLATE a 
            inner join TBL_EAM_PM_TEMP_WC_LINK b on a.cid=b.CTEMP_ID 
            inner join TBL_BD_WC c on b.cwc_id=c.cid
            inner join TBL_BD_WC d on c.cparent=d.cid
            ) t
            group by cwc_no,cwc_name
            ) t2 on t1.cwc_no=t2.cwc_no
            order by t1.cqty desc";
            var data = _db.Ado.GetDataTable(sql);
            return data;
        }

        /// <summary>
        /// 根据车间编号查询存在点检模板的设备信息
        /// </summary>
        /// <param name="wcNo">车间编号</param>
        /// <param name="temNo">模板编号</param>
        /// <returns>设备信息</returns>
        public dynamic EqmByWcNoQuery(string wcNo, string temNo)
        {
            string sql = $@"select distinct c.CWC_NO as WcNo, b.cwc_no as EqmNo, b.cwc_name as EqmName,
            d.CTEMP_NO as TemNo, d.CTEMP_Name as TemName, d.CTEMP_VERSION as TemVersion
            from TBL_EAM_PM_TEMP_WC_LINK a
            inner join TBL_BD_WC b on a.cwc_id = b.cid
            inner join TBL_BD_WC c on b.cparent = c.cid
            inner join TBL_EAM_PM_TEMPLATE d on d.cid=a.CTEMP_ID
            where c.CWC_NO = '{wcNo}'";

            // 根据模板编号查出相关设备信息
            if (temNo != null && temNo != "" && temNo.Length != 0)
            {
                sql += $@" and d.CTEMP_NO = '{temNo}'";
            }

            var data = _db.Ado.GetDataTable(sql);
            return data;
        }


        /// <summary>
        /// 根据车间编号查询存在设备的点检模板信息
        /// </summary>
        /// <param name="wcNo">车间编号</param>
        /// <param name="eqmNo">设备编号</param>
        /// <returns>点检模板信息</returns>
        public dynamic TemByWcNoQuery(string wcNo, string eqmNo)
        {
            string sql = $@"select distinct d.cwc_no as WcNo, a.CTEMP_NO as TemNo, a.CTEMP_NAME as TemName,
            c.CWC_NO as EqmNo, c.CWC_NAME as EqmName, a.CTEMP_VERSION as TemVersion
            from TBL_EAM_PM_TEMPLATE a
            inner join TBL_EAM_PM_TEMP_WC_LINK b on a.cid = b.CTEMP_ID
            inner join TBL_BD_WC c on b.cwc_id = c.cid
            inner join TBL_BD_WC d on c.cparent = d.cid
            where d.CWC_NO = '{wcNo}'";

            // 根据设备编号查出相关模板信息
            if (eqmNo != null && eqmNo != "" && eqmNo.Length != 0)
            {
                sql += $@" and c.CWC_NO = '{eqmNo}'";
            }

            var data = _db.Ado.GetDataTable(sql);
            return data;
        }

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
            } else if (obj.CSHIFT_NO == "B")
            {
                startTime = startTime.AddHours(20);
                endTime = endTime.AddDays(1).AddHours(8);
            } else
            {
                startTime = startTime.AddHours(8);
                endTime = endTime.AddDays(1).AddHours(8);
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
            a.CNEED_PZ_CONFIRM IsConfirmQuality
            FROM TBL_EAM_PM_INSPECTION_H a
            LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
            LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
            LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
            LEFT JOIN TBL_EAM_PM_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
            LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
            where a.CTEMP_NO = '{obj.TemNo}'
            and c.CWC_NO = '{obj.EqmNo}'
            and a.CTASK_STAND_TIME_S >= '{startTime}'
            and a.CTASK_STAND_TIME_S < '{endTime}'
            order by c.cwc_name,a.cid";

            var data = _db.Ado.GetDataTable(sql);
            return data;
        }
        /// <summary>
        /// 查询该设备该模板该时间内的点检记录
        /// </summary>
        /// <param name="obj">过滤条件</param>
        /// <returns>点检记录</returns>
        public dynamic InspectionDatasProductQuery(InspectionDatasFilter obj)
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
                startTime = startTime.AddHours(8);
                endTime = endTime.AddDays(1).AddHours(8);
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
            a.CNEED_PZ_CONFIRM IsConfirmQuality
            FROM TBL_EAM_PM_INSPECTION_H a
            LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
            LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
            LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
            LEFT JOIN TBL_EAM_PM_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
            LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
            LEFT JOIN VM_EAM_PM_TEAMPLATE h on h.CWC_ID =a.CWC_ID
            where a.CTEMP_NO = '{obj.TemNo}'
            and h.CTYPE=1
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
            if (obj.time == null)
            {
                obj.time = DateTime.Now;
            }

            string startTime;
            string endTime;

            // 判断接口调用页面类型：0-'点检统计报表'(默认)；1-'9点前点检任务执行情况'
            if (obj.statementType == 1)
            {
                if (obj.classes == 0) // 0-白班；1-晚班
                {
                    startTime = obj.time.Value.ToString("yyyy-MM-dd");
                    endTime = startTime + " 09:00:01";
                    startTime = startTime + " 08:00:00";
                }
                else
                {
                    startTime = obj.time.Value.ToString("yyyy-MM-dd");
                    startTime = startTime + " 20:00:00";
                    endTime = startTime.ObjToDate().AddHours(1).AddSeconds(1).ToString("yyyy-MM-dd HH:mm:ss");
                }
            }
            else
            {
                if (obj.classes == 0) // 0-白班；1-晚班
                {
                    startTime = obj.time.Value.ToString("yyyy-MM-dd");
                    endTime = startTime + " 20:00:00";
                    startTime = startTime + " 08:00:00";
                }
                else
                {
                    startTime = obj.time.Value.ToString("yyyy-MM-dd");
                    startTime = startTime + " 20:00:00";
                    endTime = startTime.ObjToDate().AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                }
            }

            string startDate = obj.time.Value.AddHours(8).ToString("yyyy-MM-dd HH:00");
            string endDate = obj.time.Value.AddHours(20).ToString("yyyy-MM-dd HH:00");

            if (obj.classes == 1)
            {
                startDate = obj.time.Value.AddHours(20).ToString("yyyy-MM-dd HH:00");
                endDate = obj.time.Value.AddHours(32).ToString("yyyy-MM-dd HH:00");
            }


            StringBuilder sql = new StringBuilder();
            sql.Append($@"SELECT a.cid as InspectionId, d.cwc_No as CwcNo, d.cwc_Name as CwcName, c.cwc_no as EqmNo, c.cwc_Name as EqmName, 
            a.CTEMP_NO as TemNo, a.CTEMP_Name as TemName, a.CTASK_TYPE as TaskType, a.CTASK_TAG as TaskTag, a.CDATETIME_CREATED as CreatedTime,
            format(a.CTASK_STAND_TIME_S, 'MM.dd HH点') + '~' + format(a.CTASK_STAND_TIME_E, 'MM.dd HH点') as dateTime,
            (case a.CTASK_STATUS when 0 then '待执行' when 1 then '已执行' when 2 then '超时' when 3 then '不执行' else '补录' end) as TaskState,
            a.CEMPOLYEE_NAME + '--' + format(a.CINSPECTION_TIME, 'yyyy-MM-dd HH:mm:ss') as Inspection,
            e.CDISPLAY_NAME + '--' + format(a.CCHECK_TIME, 'yyyy-MM-dd HH:mm:ss') as Production,
            (case when a.CNEED_PZ_CONFIRM = 0 then '不需要'
			else g.CDISPLAY_NAME + '-' + format(f.CDATETIME_MODIFIED, 'yyyy-MM-dd HH:mm:ss')
			end
			) as ConfirmQuality
            FROM TBL_EAM_PM_INSPECTION_H a
            LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
            LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
            LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
            LEFT JOIN TBL_EAM_PM_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
            LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
            where d.CWC_NO = '{obj.wcNo}' and a.CTASK_TAG like '%第1次%'");

            if (obj.classes == 0 && obj.statementType == 1)
            {
                sql.Append("AND (a.CTASK_TAG LIKE '%班%' )");
            }
            else
            {
                sql.Append(" AND (a.CTASK_TAG LIKE '%班%' OR a.CTASK_TAG LIKE '%天%')");
            }

            if (!obj.state.Contains(5))
            {
                //‘9点前点检任务执行情况’查询'已点检'状态的数据需要判断是否在8-9点之内
                if (obj.statementType == 1)
                {
                    // 9点前待检任务
                    sql.Append($" and a.CTASK_STAND_TIME_S >= '{startTime}' and a.CTASK_STAND_TIME_S < '{endTime}' ");

                    if (obj.state[0] == 1)
                    {
                        // 已点检
                        sql.Append($@" and (a.CTASK_STATUS = 1 or a.CTASK_STATUS = 3 or a.CTASK_STATUS = 4) and a.CINSPECTION_TIME >= '{startTime}' and a.CINSPECTION_TIME < '{endTime}'");
                        //sql.Append($@" and a.CTASK_STATUS = 1 and a.CDATETIME_MODIFIED >= '{startTime}' and a.CDATETIME_MODIFIED < '{endTime}'");
                    }
                    else if (obj.state[0] == 0)
                    {
                        // 未点检
                        sql.Append($@" and ((a.CTASK_STATUS = 0 or a.CTASK_STATUS = 2) or ((a.CTASK_STATUS = 1 or a.CTASK_STATUS = 3 or a.CTASK_STATUS = 4) and a.CINSPECTION_TIME >= '{endTime}' ))");
                        //sql.Append($@" and (a.CTASK_STATUS in (0,2,3,4) or (a.CTASK_STATUS = 1 and (a.CDATETIME_MODIFIED < '{startTime}' or a.CDATETIME_MODIFIED >= '{endTime}')))");
                    }
                }
                else
                {
                    sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate}' and a.CTASK_STAND_TIME_S < '{endDate}' ");

                    string stateSql = "(";
                    for (int i = 0; i < obj.state.Length; i++)
                    {
                        stateSql += $@"{obj.state[i]},";
                    }
                    stateSql = stateSql.Substring(0, stateSql.Length - 1) + ")";
                    sql.Append(" and a.CTASK_STATUS in " + stateSql);
                }
            }
            else
            {
                // 全部任务
                sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate}' and a.CTASK_STAND_TIME_S < '{endDate}' ");
            }

            if (obj.isProduceConfirm != 2) // 0-未确认；1-已确认；2-全部
            {
                if (obj.isProduceConfirm == 1)
                {
                    sql.Append(" and a.CCHECK_TIME is not null");
                }
                else
                {
                    sql.Append(" and a.CCHECK_TIME is null");
                }
            }

            if (obj.isQualityConfirm != 3) // 0-需确认；1-已确认；2-未确认；3-全部
            {
                if (obj.isQualityConfirm == 0)
                {
                    sql.Append(" and a.CNEED_PZ_CONFIRM = 1");
                }
                else if (obj.isQualityConfirm == 1)
                {
                    sql.Append(" and f.CDATETIME_MODIFIED is not null");
                }
                else
                {
                    sql.Append("  and a.CCHECK_STATUS > 0 and a.CNEED_PZ_CONFIRM = 1 and f.CDATETIME_MODIFIED is null");
                }
            }
            sql.Append(" order by c.cwc_name,a.cid");

            var data = _db.Ado.GetDataTable(sql.ToString());

            return data;
        }
        /// <summary>
        /// 获取点检记录详细信息
        /// </summary>
        /// <param name="obj">过滤条件</param>
        /// <returns>点检记录详细信息</returns>
        public dynamic InspectionDetailDatasQueryByDateRange(InspectionDetailDatasFilter obj)
        {
            // 判断接口调用页面类型：'点检统计报表'
            string startTime = "08:00:00";
            string endTime = "20:00:00";

            string startDate = obj.startDate!.Value.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss");
            string endDate = obj.endDate!.Value.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss");

            StringBuilder sql = new StringBuilder();
            sql.Append($@"SELECT a.cid as InspectionId, d.cwc_No as CwcNo, d.cwc_Name as CwcName, c.cwc_no as EqmNo, c.cwc_Name as EqmName, 
            a.CTEMP_NO as TemNo, a.CTEMP_Name as TemName, a.CTASK_TYPE as TaskType, a.CTASK_TAG as TaskTag, a.CDATETIME_CREATED as CreatedTime,
            format(a.CTASK_STAND_TIME_S, 'MM.dd HH点') + '~' + format(a.CTASK_STAND_TIME_E, 'MM.dd HH点') as dateTime,
            (case a.CTASK_STATUS when 0 then '待执行' when 1 then '已执行' when 2 then '超时' when 3 then '不执行' else '补录' end) as TaskState,
            a.CEMPOLYEE_NAME + '--' + format(a.CINSPECTION_TIME, 'yyyy-MM-dd HH:mm:ss') as Inspection,
            e.CDISPLAY_NAME + '--' + format(a.CCHECK_TIME, 'yyyy-MM-dd HH:mm:ss') as Production,
            (case when a.CNEED_PZ_CONFIRM = 0 then '不需要'
			else g.CDISPLAY_NAME + '-' + format(f.CDATETIME_MODIFIED, 'yyyy-MM-dd HH:mm:ss')
			end
			) as ConfirmQuality
            FROM TBL_EAM_PM_INSPECTION_H a
            LEFT JOIN TBL_BD_WC c on c.CID = a.CWC_ID
            LEFT JOIN TBL_BD_WC d on d.cid = c.cparent
            LEFT JOIN TBL_SYS_USER e on e.CUSER_NAME = a.CCHECK_USER
            LEFT JOIN TBL_EAM_PM_INSPECTION_H_CHECK f on f.CTASK_ID = a.CId
            LEFT JOIN TBL_SYS_USER g on g.CUSER_NAME = f.CUSER_MODIFIED
            where d.CWC_NO = '{obj.wcNo}' and a.CTASK_TAG like '%第1次%'");

            //sql.Append(" AND (a.CTASK_TAG LIKE '%班%' OR a.CTASK_TAG LIKE '%天%')");

            if (obj.classes == 0) //白班
            {
                sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate}' and a.CTASK_STAND_TIME_S < '{endDate}' and CAST(a.CTASK_STAND_TIME_S AS TIME) >= '{startTime}' and CAST(a.CTASK_STAND_TIME_S AS TIME) < '{endTime}'");
            }
            else
            {
                sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate}' and a.CTASK_STAND_TIME_S < '{endDate}' and (CAST(a.CTASK_STAND_TIME_S AS TIME) >= '{endTime}' or CAST(a.CTASK_STAND_TIME_S AS TIME) < '{startTime}')");
            }

            if (!obj.state.Contains(5))
            {
                string stateSql = "(";
                for (int i = 0; i < obj.state.Length; i++)
                {
                    stateSql += $"{obj.state[i]},";
                }
                stateSql = stateSql.Substring(0, stateSql.Length - 1) + ")";
                sql.Append(" and a.CTASK_STATUS in " + stateSql);
            }

            if (obj.isProduceConfirm != 2) // 0-未确认；1-已确认；2-全部
            {
                if (obj.isProduceConfirm == 1)
                {
                    sql.Append(" and a.CCHECK_TIME is not null");
                }
                else
                {
                    sql.Append(" and a.CCHECK_TIME is null");
                }
            }

            if (obj.isQualityConfirm != 3) // 0-需确认；1-已确认；2-未确认；3-全部
            {
                if (obj.isQualityConfirm == 0)
                {
                    sql.Append(" and a.CNEED_PZ_CONFIRM = 1");
                }
                else if (obj.isQualityConfirm == 1)
                {
                    sql.Append(" and f.CDATETIME_MODIFIED is not null");
                }
                else
                {
                    sql.Append("  and a.CCHECK_STATUS > 0 and a.CNEED_PZ_CONFIRM = 1 and f.CDATETIME_MODIFIED is null");
                }
            }
            sql.Append(" order by c.cwc_name,a.cid");

            var data = _db.Ado.GetDataTable(sql.ToString());

            return data;
        }

        public dynamic TemperatureHourUpdate(string startTime, string endTime)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" update tt set tt.equipmentValue = tt.equipmentValue - (tt.equipmentValue - ti.equipmentMax)");
            sql.Append(" - (ti.equipmentMax - ti.equipmentMin) / 2");
            sql.Append(" FROM TemperatureHOUR tt");
            sql.Append(" inner JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode AND ti.jctype = tt.jctype");
            sql.Append(" and tt.equipmentValue > ti.equipmentMax");
            sql.Append($@" and times >= '{startTime}'");
            sql.Append($@" and times <= '{endTime}'");
            sql.Append(" update tt set tt.equipmentValue = tt.equipmentValue + (ti.equipmentMin - tt.equipmentValue)");
            sql.Append(" + (ti.equipmentMax - ti.equipmentMin) / 2");
            sql.Append(" FROM TemperatureHOUR tt");
            sql.Append(" inner JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode AND ti.jctype = tt.jctype");
            sql.Append(" and tt.equipmentValue < ti.equipmentMin");
            sql.Append($@" and times >= '{startTime}'");
            sql.Append($@" and times <= '{endTime}'");

            var data = _db.Ado.GetDataTable(sql.ToString());

            return data;
        }
    }
}
