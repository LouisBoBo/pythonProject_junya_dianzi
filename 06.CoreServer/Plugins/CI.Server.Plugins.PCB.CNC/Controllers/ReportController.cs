using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 报表服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class ReportController : BaseRepository<TBL_EAP_DRILL_FILE>
    {
        public ReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 设备状态
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDeviceStatusOfZL(string type, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@QUERY_TYPE", type);
                var p2 = new SugarParameter("@CONDITION", condition);
                var p3 = new SugarParameter("@TOTAL_ROWS", "0", true);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DEVICE_STATUS", p1, p2, p3);
                rst.Datas = datas;
                if (p3.Value != DBNull.Value)
                {
                    rst.TotalRows = Convert.ToInt32(p3.Value);
                }
                rst.Success = true;
                rst.Content = "成功获取设备状态数据！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 钻孔车间状态报表
        /// </summary>
        /// <param name="type"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDeviceStatusBySp3(string type, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@QUERY_TYPE", type);
                var p2 = new SugarParameter("@CONDITION", condition);
                var p3 = new SugarParameter("@TOTAL_ROWS", 0, true);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DEVICE_STATUS_MONITOR", p1, p2, p3);
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = Convert.ToInt32(string.IsNullOrEmpty(p3.Value.ToString()) ? 0 : p3.Value);
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 钻孔机稼动率
        /// </summary>
        /// <param name="type"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetOeeReport(string type, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@QUERY_TYPE", type);
                var p2 = new SugarParameter("@CONDITION", condition);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_OEE_REPORT", p1, p2);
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
        /// 12轴钻孔机稼动率
        /// </summary>
        /// <param name="type"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetOeeReport1(string type, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@QUERY_TYPE", type);
                var p2 = new SugarParameter("@CONDITION", condition);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_OEE_REPORT1", p1, p2);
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
        /// 钻机碎片图
        /// </summary>
        /// <param name="charting">产品加工信息BARDATA、状态分布PIE、碎片图BAR</param>
        /// <param name="drillno">设备编号</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDateTimeStatus(string charting, string drillno, DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if(string.IsNullOrEmpty(drillno))
                {
                    rst.Success = false;
                    rst.Content = "设备编号不能为空！";
                    return rst;
                }
                var p1 = new SugarParameter("@DrillNo", drillno);
                var p2 = new SugarParameter("@StartTime", startTime);
                var p3 = new SugarParameter("@EndTime", endTime);
                var p4 = new SugarParameter("@Charting", charting);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_DATETIME_SHOW_NEW", p1, p2, p3, p4);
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
        /// 钻机报警分析
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="dateType"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillAlarmReport(string wcNo, string dateType, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "车间编号不能为空！";
                    return rst;
                }
                var p1 = new SugarParameter("@wcNo", wcNo);
                var p2 = new SugarParameter("@dateType", dateType);
                var p3 = new SugarParameter("@startDt", startDt);
                var p4 = new SugarParameter("@endDt", endDt);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_ALARM_DATE", p1, p2, p3, p4);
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
        /// 钻孔停机分析
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="dateType"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillStopReport(string wcNo, string dateType, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "车间编号不能为空！";
                    return rst;
                }
                var p1 = new SugarParameter("@wcNo", wcNo);
                var p2 = new SugarParameter("@dateType", dateType);
                var p3 = new SugarParameter("@startDt", startDt);
                var p4 = new SugarParameter("@endDt", endDt);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_STOP_ANALY", p1, p2, p3, p4);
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
        /// 钻孔断针分析
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="dateType"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillBrokenReport(string wcNo, string dateType, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "车间编号不能为空！";
                    return rst;
                }
                var p1 = new SugarParameter("@wcNo", wcNo);
                var p2 = new SugarParameter("@dateType", dateType);
                var p3 = new SugarParameter("@startDt", startDt);
                var p4 = new SugarParameter("@endDt", endDt);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_BROEKN_REPORT", p1, p2, p3, p4);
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
        /// 钻孔开动率
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillStartRate(string wcNo, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(wcNo))
                {
                    rst.Success = false;
                    rst.Content = "车间编号不能为空！";
                    return rst;
                }
                var p1 = new SugarParameter("@wcNo", wcNo);
                var p3 = new SugarParameter("@startDt", startDt);
                var p4 = new SugarParameter("@endDt", endDt);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_START_RATE", p1, p3, p4);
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
        /// 夹头扭力详情报表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="wcNo"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillTwistingForce(string condition, string wcNo, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@condition", condition);
                var p2 = new SugarParameter("@startDt", startDt);
                var p3 = new SugarParameter("@endDt", endDt);
                var p4 = new SugarParameter("@wcNo", wcNo);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_DRILL_TWISTING_FORCE", p1, p2, p3, p4);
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
        /// 夹头动态详情报表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="wcNo"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillCollectRunout(string condition, string wcNo, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@condition", condition);
                var p2 = new SugarParameter("@startDt", startDt);
                var p3 = new SugarParameter("@endDt", endDt);
                var p4 = new SugarParameter("@wcNo", wcNo);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_DRILL_COLLET_RUNOUT", p1, p2, p3, p4);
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
        /// 值机员稼动率排名
        /// </summary>
        /// <param name="wcNo"></param>
        /// <param name="date"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillUserOee(string wcNo, DateTime date, string shiftNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@wcNo", wcNo);
                var p2 = new SugarParameter("@date", date);
                var p3 = new SugarParameter("@shiftNo", shiftNo);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_USER_OEE", p1, p2, p3);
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
        /// 钻机稼动率
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="axle"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDrillOeeMachine(string condition, int axle, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@startDt", startDt);
                var p2 = new SugarParameter("@endDt", endDt);
                var p3 = new SugarParameter("@condition", condition);
                var p4 = new SugarParameter("@axle", axle);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_OEE_MACHINE", p1, p2, p3, p4);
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
         /// 钻机稼动率
         /// </summary>
         /// <param name="condition"></param>
         /// <param name="axle"></param>
         /// <param name="startDt"></param>
         /// <param name="endDt"></param>
         /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDrillOeeDay(string condition, int axle, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@startDt", startDt);
                var p2 = new SugarParameter("@endDt", endDt);
                var p3 = new SugarParameter("@condition", condition);
                var p4 = new SugarParameter("@axle", axle);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_DRILL_OEE_DAY", p1, p2, p3, p4);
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
        /// 锣机稼动率
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetCncOeeMachine(string condition, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@startDt", startDt);
                var p2 = new SugarParameter("@endDt", endDt);
                var p3 = new SugarParameter("@condition", condition);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_CNC_OEE_MACHINE", p1, p2, p3);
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
        /// 锣机稼动率
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetCncOeeDay(string condition, DateTime startDt, DateTime endDt)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@startDt", startDt);
                var p2 = new SugarParameter("@endDt", endDt);
                var p3 = new SugarParameter("@condition", condition);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_CNC_OEE_DAY", p1, p2, p3);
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
    }
}
