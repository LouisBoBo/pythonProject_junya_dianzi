using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.TPM.PointInspection.Bll;
using CI.Server.Plugins.TPM.PointInspection.DTO;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Text;

namespace CI.Server.Plugins.TPM.PointInspection
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionReportController : BaseRepository<TBL_EAM_PM_INSPECTION_H>
    {

        public class InspectionDatasFilter : TimeSpanBaseObj
        {
            private string _EqmNo = "";
            public string EqmNo 
            {
                get { return _EqmNo; }
                set { if (_EqmNo != value) { _EqmNo = value; } }
            }
            private string _TemNo = "";
            public string TemNo 
            {
                get { return _TemNo; }
                set { if (_TemNo != value) { _TemNo = value; }}
            }

            private string _CSHIFT_NO = "C";
            public string CSHIFT_NO
            {
                get { return _CSHIFT_NO; }
                set { if (_CSHIFT_NO != value) { _CSHIFT_NO = value; } }
            }
        }

        public class InspectionDetailDatasFilter
        {
            private int _statementType = 0;
            public int statementType
            {
                get { return _statementType; }
                set { if (_statementType != value) { _statementType = value; } }
            }

            private string _wcNo = "";
            public string wcNo
            {
                get { return _wcNo; }
                set { if (_wcNo != value) { _wcNo = value; } }
            }

            private DateTime? _time = null;
            public DateTime? time
            {
                get { return _time; }
                set { if (_time != value) { _time = value; } }
            }

            private int _classes = 1;
            public int classes
            {
                get { return _classes; }
                set { if (_classes != value) { _classes = value; } }
            }

            private int[] _state = new int[] { };
            public int[] state
            {
                get { return _state; }
                set { if (_state != value) { _state = value; } }
            }

            private int _isProduceConfirm = 1;
            public int isProduceConfirm
            {
                get { return _isProduceConfirm; }
                set { if (_isProduceConfirm != value) { _isProduceConfirm = value; } }
            }

            private int _isQualityConfirm = 1;
            public int isQualityConfirm
            {
                get { return _isQualityConfirm; }
                set { if (_isQualityConfirm != value) { _isQualityConfirm = value; } }
            }

            public DateTime? startDate { get; set; }
            public DateTime? endDate { get; set; }
        }

        public InspectionReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration,
           ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        [HttpGet]
        public dynamic GetMonthData(string ProcessName, string WcName, string Condition, string DateType, string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_PM_MONTH_REPORT] '{ProcessName}','{Condition}','{WcName}','{DateType}','{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //int pageIndex, int pageSize,ref int totalCount
        //'{pageIndex}','{pageSize}','{totalCount}'
        [HttpGet]
        public dynamic GetMonthDetailData(string ProcessName, string WcName, string Condition, string DateType, string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_PM_MONTH_DETAIL_REPORT] '{ProcessName}','{Condition}','{WcName}','{DateType}','{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetPMMonthDetailData(string WcNo, string TempName, string DateType, string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_PM_MONTH_DETAIL_REPORT] '{WcNo}','{TempName}','{DateType}','{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetProcessDatas()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().ToList();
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

        [HttpGet]
        public dynamic GetWcData()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "WORKSHOP")
                    .OrderBy((a, b) => a.CWC_NO, OrderByType.Asc)
                    .Select((a, b) => new
                    {
                        Code = a.CWC_NO,
                        Name = a.CWC_NO + "|" + a.CWC_NAME
                    }).ToList();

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
        /// 根据工作中心编码获取下级工作中心数据
        /// </summary>
        /// <param name="wcNo">工作中心编码</param>
        /// <returns>下级工作中心合集</returns>
        [HttpGet]
        public dynamic GetWcLowerDatas(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.
                          GetDataTable($@"
		                  SELECT CWC_NO as Code, CWC_NAME as Name FROM TBL_BD_WC 
                          where CPARENT = 
                          (SELECT cid FROM TBL_BD_WC where CWC_NO = '{wcNo}')");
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
        /// 根据用户id过滤工作中心
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns>工作中心合集</returns>
        [HttpGet]
        public dynamic GetWcByUserId(string userId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.
                          GetDataTable($@"
		                  SELECT CWC_NO as Code, CWC_NO + '|' + CWC_NAME as Name FROM CWC_PZ_LINK where UserID = '{userId}'");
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
        /// 车间设备模板关联报表查询
        /// </summary>
        /// <returns>关联数据汇总</returns>
        [HttpGet]
        public dynamic GetWcToEqmToTem()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem obj;

                using (var db = DBProvider.MainDB)
                {
                    obj = new WcToEqmToTem(db);
                    dt = obj.WcToEqmToTemQuery();
                }
                
                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 根据车间编码获取设备信息
        /// </summary>
        /// <returns>设备信息集</returns>
        [HttpGet]
        public dynamic GetEqmByWcNo(string wcNo, string temNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem obj;

                using (var db = DBProvider.MainDB)
                {
                    obj = new WcToEqmToTem(db);
                    dt = obj.EqmByWcNoQuery(wcNo, temNo);
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 根据车间编码获取配置模板
        /// </summary>
        /// <returns>模板信息集</returns>
        [HttpGet]
        public dynamic GetTemByWcNo(string wcNo, string eqmNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem obj;

                using (var db = DBProvider.MainDB)
                {
                    obj = new WcToEqmToTem(db);
                    dt = obj.TemByWcNoQuery(wcNo, eqmNo);
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取该设备该模板该时间内的点检记录
        /// </summary>
        /// <returns>点检记录</returns>
        [HttpPost]
        public dynamic PostInspectionDatas(InspectionDatasFilter obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem wcToEqmToTem;

                using (var db = DBProvider.MainDB)
                {
                    wcToEqmToTem = new WcToEqmToTem(db);
                    dt = wcToEqmToTem.InspectionDatasQuery(obj);
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取该设备该模板该时间内的点检记录
        /// </summary>
        /// <returns>点检记录</returns>
        [HttpPost]
        public dynamic PostInspectionProductDatas(InspectionDatasFilter obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem wcToEqmToTem;

                using (var db = DBProvider.MainDB)
                {
                    wcToEqmToTem = new WcToEqmToTem(db);
                    dt = wcToEqmToTem.InspectionDatasProductQuery(obj);
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 执行统计车间完成点检任务存储过程
        /// </summary>
        /// <param name="startTime">开始日期</param>
        /// <param name="endTime">结束日期</param>
        /// <returns>统计信息</returns>
        [HttpGet]
        public async Task<FunctionResult> ExecCountInspTaskPro(DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_RPT_STAT_INSPECTION_TASK_FINISHED", p1, p2);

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
        /// 获取点检记录详细信息
        /// </summary>
        /// <returns>点检记录</returns>
        [HttpPost]
        public FunctionResult PostInspectionDetailDatas(InspectionDetailDatasFilter obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
                WcToEqmToTem wcToEqmToTem;

                using (var db = DBProvider.MainDB)
                {
                    wcToEqmToTem = new WcToEqmToTem(db);
                    if (obj.statementType == 1)
                    {
                        dt = wcToEqmToTem.InspectionDetailDatasQuery(obj);
                    }
                    else
                    {
                        dt = wcToEqmToTem.InspectionDetailDatasQueryByDateRange(obj);
                    }
                }

                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取点检记录详细信息（分白晚班的生产确认、品质确认信息）
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic PostDetailDatas(InspectionDataDTO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DataTable dt = new DataTable();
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
                    where d.CWC_NO = '{obj.wcNo}'"); // and a.CTASK_TAG like '%第1次%'

                string startDate = obj.time.ToString("yyyy-MM-dd");

                //一天内的数据
                sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate} 08:00:00' and a.CTASK_STAND_TIME_S < '{obj.time.AddDays(1).AddHours(8)}'");

                // 0-白班
                if (obj.classes == 0)
                {
                    string endTime = startDate + " 09:00:00";

                    sql.Append($" AND a.CTASK_TAG LIKE '%班%'"); //OR a.CTASK_TAG LIKE '%天%'

                    //点检查询
                    if (obj.types.All(x => x == 0))
                    {
                        sql.Append($" and a.CTASK_STAND_TIME_S >= '{startDate} 08:00:00' and a.CTASK_STAND_TIME_S <= '{endTime}'");

                        //已点检
                        if (obj.inspectionType == 1)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}'");
                        }
                        //未点检
                        if (obj.inspectionType == 2)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME IS NULL");
                        }
                    }
                    //生产确认
                    else if (obj.types.Contains(1))
                    {
                        //已确认
                        if (obj.productionType == 1)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CCHECK_TIME is not null AND a.CCHECK_TIME <= '{startDate} 10:30:00'");
                        }
                        //未确认
                        else if (obj.productionType == 2)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND (a.CCHECK_TIME IS NULL or a.CCHECK_TIME > '{startDate} 10:30:00')");
                        }
                        //全部、需要确认
                        else
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}'");
                        }
                    }
                    //品质确认
                    else if (obj.types.Contains(2))
                    {
                        //已确认
                        if (obj.pzType == 2)
                        {
                            //sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1 AND f.CDATETIME_CREATED <= '{startDate} 12:00:00'");
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1 AND f.CDATETIME_CREATED is not null");
                        }
                        //未确认
                        else if (obj.pzType == 3)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1 AND (f.CDATETIME_CREATED IS NULL or f.CDATETIME_CREATED > '{startDate} 12:00:00')");
                        }
                        //全部、需要确认
                        else
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1");
                        }
                    }
                }
                //1-晚班
                else
                {
                    string startTime = startDate + " 20:00:00";
                    string endTime = startDate + " 21:00:00";

                    sql.Append($" AND (a.CTASK_TAG LIKE '%班%' OR  a.CTASK_TAG LIKE '%天%') and a.CTASK_STAND_TIME_S >= '{startTime}'");

                    //点检查询
                    if (obj.types.All(x => x == 0))
                    {
                        sql.Append($" and a.CTASK_STAND_TIME_S >= '{startTime}' and a.CTASK_STAND_TIME_S <= '{endTime}'");

                        //已点检
                        if (obj.inspectionType == 1)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}'");
                        }
                        //未点检
                        if (obj.inspectionType == 2)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME IS NULL");
                        }
                    }
                    //生产确认
                    else if (obj.types.Contains(1))
                    {
                        //已确认
                        if (obj.productionType == 1)
                        {
                            //sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CCHECK_TIME is not null");
                            sql.Append($" AND a.CINSPECTION_TIME >= '{startTime}' AND a.CINSPECTION_TIME <= '{endTime}' AND a.CCHECK_TIME is not null");
                        }
                        //未确认
                        else if (obj.productionType == 2)
                        {
                            //sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND (a.CCHECK_TIME IS NULL or a.CCHECK_TIME >'{startTime} 22:30:00')");
                            sql.Append($" AND a.CINSPECTION_TIME >= '{startTime}' AND a.CINSPECTION_TIME <= '{endTime}' AND a.CCHECK_TIME IS NULL");
                        }
                        //全部、需要确认
                        else
                        {
                            sql.Append($" AND a.CINSPECTION_TIME >= '{startTime}' AND a.CINSPECTION_TIME <= '{endTime}'");
                        }
                    }
                    //品质确认
                    else if (obj.types.Contains(2))
                    {
                        //已确认
                        if (obj.pzType == 2)
                        {
                            //sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1 AND f.CDATETIME_CREATED <= '{startTime} 23:59:59'");
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1 AND f.CDATETIME_CREATED is not null");
                        }
                        //未确认
                        else if (obj.pzType == 3)
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1 AND f.CDATETIME_CREATED IS NULL");
                        }
                        //全部、需要确认
                        else
                        {
                            sql.Append($" AND a.CINSPECTION_TIME <= '{endTime}' AND a.CNEED_PZ_CONFIRM = 1");
                        }
                    }
                }
                sql.Append(" order by c.cwc_name,a.cid");
                dt = DBProvider.MainDB.Ado.GetDataTable(sql.ToString());
                rst.Success = true;
                rst.Datas = dt;
                rst.TotalRows = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        [HttpGet]
        public dynamic GetWcDataNew()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.
                          GetDataTable($@"
		                SELECT T.Code,t.Code+'|'+t.Name as Name FROM (
		                SELECT CASE WHEN a.CWC_NO='OSP' THEN 'BZOSP' WHEN a.CWC_NO='BZ' THEN 'BZOSP' 
		                WHEN a.CWC_NO='YHCMCJ' THEN 'YHCMCJYH' WHEN a.CWC_NO='YH' THEN 'YHCMCJYH'
		                WHEN a.CWC_NO='CPQX' THEN 'CPQXDC' WHEN a.CWC_NO='DC' THEN 'CPQXDC'
		                ELSE a.CWC_NO END Code,CASE WHEN a.CWC_NAME='OSP车间' THEN '包装OSP车间' WHEN a.CWC_NAME='包装车间' THEN '包装OSP车间'
		                WHEN a.CWC_NAME='压合裁磨车间' THEN '压合车间'
		                WHEN a.CWC_NAME='成品清洗' THEN '电测车间'
		                ELSE a.CWC_NAME END Name FROM dbo.TBL_BD_WC a INNER JOIN dbo.TBL_SYS_DICTIONARY b ON a.CWC_TYPE=b.CID
		                WHERE b.CDIC_CODE='WORKSHOP'
		                ) T GROUP BY T.Code,T.Name");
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

        [HttpGet]
        public dynamic GetWcDataName()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "WORKSHOP")
                    .OrderBy((a, b) => a.CWC_NO, OrderByType.Asc)
                    .Select((a, b) => new
                    {
                        Code = a.CWC_NO,
                        Name = a.CWC_NAME
                    }).ToList();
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

        [HttpGet]
        public dynamic GetTemp(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMPLATE>()
                    .Where(x => (SqlFunc.IsNull(x.CTEMP_NO, "") + SqlFunc.IsNull(x.CTEMP_NAME, "") + SqlFunc.IsNull(x.CTEMP_DESC, "")).Contains(condition))
                    .Select(x => new { x.CTEMP_NO, x.CTEMP_NAME })
                    .Take(number).ToList();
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

        [HttpGet]
        public dynamic GetWcByTemp(string condition, string TempNo, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMPLATE, TBL_EAM_PM_TEMP_WC_LINK, TBL_BD_WC>((a, b, c) => new object[] { JoinType.Inner, a.CID == b.CTEMP_ID, JoinType.Inner, b.CWC_ID == c.CID })
                    .Where((a, b, c) => a.CTEMP_NO == TempNo && (SqlFunc.IsNull(c.CWC_NO, "") + SqlFunc.IsNull(c.CWC_NAME, "") + SqlFunc.IsNull(c.CWC_DESC, "")).Contains(condition))
                    .Select((a, b, c) => new { c.CWC_NO, c.CWC_NAME })
                    .Take(number).ToList();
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

        [HttpGet]
        public dynamic GetPMDetailDatas_Month(string tempNo, string WcNo, string startDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"EXEC [dbo].[SP_PM_MONTH_DETAIL_REPORT1] '{tempNo}','{WcNo}','{startDate}'");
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

        [HttpGet]
        public dynamic GetWcStatistics(string startDate, string endDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"EXEC [dbo].[SP_TPM_STATISTICS_REPORT] '{startDate}','{endDate}'");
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
        /// 设备点检统计报表(New)
        /// </summary>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="Condition"></param>
        /// <param name="DateType"></param>
        /// <param name="StartDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEQUIPMENT_CHECK_REPORT(string ProcessName, string WcName, string Condition, string DateType, string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_EQUIPMENT_CHECK_REPORT] '{ProcessName}','{Condition}','{WcName}','{DateType}','{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 生产部设备保养点检统计报表
        /// </summary>
        /// <param name="ProcessName">车间编码</param>
        /// <param name="WcName"></param>
        /// <param name="Condition"></param>
        /// <param name="StartTime"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetPRODUCTION_EQUIPMENT_CHECK_REPORT(string ProcessName, string WcName, string Condition, string StartTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_PRODUCTION_EQUIPMENT_CHECK_REPORT] '{ProcessName}','{Condition}','{WcName}','{StartTime}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 设备点检统计报表(New)
        /// </summary>
        /// <param name="ProcessName"></param>
        /// <param name="WcName"></param>
        /// <param name="Condition"></param>
        /// <param name="DateType"></param>
        /// <param name="StartDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEQUIPMENT_CHECK_REPORT_HY(string ProcessName, string WcName, string Condition, string DateType, string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_EQUIPMENT_CHECK_REPORT_HY] '{ProcessName}','{Condition}','{WcName}','{DateType}','{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 点检记录报表产看明细
        /// </summary>
        /// <param name="deviceid"></param>
        /// <param name="month"></param>
        /// <param name="CSHIFT_NO"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetEQUIPMENT_CHECK_REPORT_Details(long deviceid, string month,string CSHIFT_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {


                var p1 = new SugarParameter("@deviceid", deviceid);
                var p2 = new SugarParameter("@month", month);
                var p3 = new SugarParameter("@CSHIFT_NO", CSHIFT_NO);

                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_EQUIPMENT_CHECK_REPORT_Details", p1, p2,p3);
                rst.Datas = datas;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 计算总的NG数、OK数、待检数
        /// </summary>
        /// <param name="StartDate"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEQUIPMENT_CHECK_REPORTAllCount(string StartDate)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"exec [SP_EQUIPMENT_CHECK_REPORT_ALLCOUNT] '{StartDate}'");
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public async Task<FunctionResult> GetEQUIPMENT_CHECK_REPORTResult(long CWC_ID,string CSHIFT_DATE,string CSHIFT_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"		SELECT * FROM (
SELECT *,CASE WHEN CTASK_TAG IN('1次/天->第1次','1次/周->第1次','1次/月->第1次','2次/月->最新任务','1次/季->第1次') THEN 'C' 
             ELSE CSHIFT_NO END CSHIFT_NO2 FROM (
                       SELECT  CTEMP_NAME,CTASK_TAG,CTASK_STAND_TIME_S,CTASK_STAND_TIME_E,
                        CASE WHEN CREMARK IS NULL THEN CRESULT ELSE b.CDIC_NAME END CREMARK,CASE 
				WHEN a.CINSPECTION_TIME IS NOT NULL
					AND A.CINSPECTION_TIME > '2022-01-01'
					THEN [dbo].[FN_SFC_SHIFT_DATE](a.CINSPECTION_TIME)
				ELSE [dbo].[FN_SFC_SHIFT_DATE](a.CTASK_STAND_TIME_S)
				END AS CSHIFT_DATE
			,CASE 
				WHEN a.CINSPECTION_TIME IS NOT NULL
					AND A.CINSPECTION_TIME > '2022-01-01'
					THEN [dbo].[FN_SFC_SHIFT_NO](a.CINSPECTION_TIME)
				ELSE [dbo].[FN_SFC_SHIFT_NO](a.CTASK_STAND_TIME_S)
				END AS CSHIFT_NO FROM dbo.TBL_EAM_PM_INSPECTION_H a
                                         LEFT JOIN dbo.TBL_SYS_DICTIONARY b ON a.CREMARK=b.CDIC_CODE
              WHERE  a.CWC_ID={CWC_ID}
          ) T WHERE t.CSHIFT_DATE='{CSHIFT_DATE}'
		  )TT WHERE TT.CSHIFT_NO2='{CSHIFT_NO}'");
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

        /// <summary>
        /// 获取车间信息
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public dynamic GetWorkShop(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE.Contains("WORKSHOP") && (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        CWORK_SHOP_ID = a.CID.ToString(),
                        CWORK_SHOP_NO = a.CWC_NO,
                        CWORK_SHOP_NAME = a.CWC_NO + "|" + a.CWC_NAME
                    }).ToList();
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 通过车间获取设备
        /// </summary>
        /// <param name="workShopId">车间ID</param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public dynamic GetMachineDataByWc(long workShopId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC>()
                .Where(a => (a.CWC_NO + a.CWC_NAME).Contains(condition) && a.CPARENT == workShopId)
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select(a => new
                {
                    a.CID,
                    a.CWC_NO,
                    CWC_NAME = a.CWC_NO + "|" + a.CWC_NAME
                }).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 通过设备获取模板
        /// </summary>
        /// <param name="wcId"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateByWorkshop(long wcId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_EAM_PM_TEMP_WC_LINK, TBL_EAM_PM_TEMPLATE>((c, d) => new object[] {
                    JoinType.Inner, c.CTEMP_ID == d.CID })
                    .Where((c, d) => c.CWC_ID == wcId && SqlFunc.IsNull(d.CTEMP_NAME, "").Contains(condition))
                    .Select((c, d) => new
                    {
                        CTEMP_ID = d.CID,
                        d.CTEMP_NO,
                        d.CTEMP_NAME
                    }).ToList();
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

    }
}
