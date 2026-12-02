using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using SqlSugar;
using System.Data;
using System.Text;


namespace CI.Server.Plugins.TPM.PointInspection
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionExportController : BaseRepository<TBL_EAM_PM_INSPECTION_H>
    {
        public InspectionExportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        
        /// <summary>
        /// 批量导出数据
        /// </summary>
        /// <param name="dto">参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> BatchExportData(ExportDataRequstDto dto)
        {

            FunctionResult rst = new FunctionResult();
            try
            {

                DataTable dt = new DataTable();

                FormatInspectReport report;

                DateTime sDate = DateTime.Now;
                DateTime eDate = DateTime.Now;
                string fileName = "";
                string savePath = "";

                StringBuilder sb = new StringBuilder();

                string month = dto.ExportDate.AddDays(-1).ToString("yyyy-MM");

                ExportData export = new ExportData();

                bool exportSuccess = true;

                int fileCount = 0;
                int taskCount = 0;

                using (var db = DBProvider.MainDB)
                {
                    report = new FormatInspectReport(db);
                    AutoExportData exportTask = new AutoExportData(db, Log);
                    // 取导出任务列表
                    List<ExportTaskDto> taskList = await exportTask.GetExportTask();

                    foreach (var item in taskList.Where(p => p.CREPORT_SHOW_KIND == "1"))
                    {
                        taskCount++;
                        try
                        {
                            fileName = $"{item.CTEMP_NAME}.pdf";
                            savePath = $"{dto.SaveBasePath}\\{month}\\{item.CWORKSHOP_NAME}\\[{item.CWC_NO}]{item.CWC_NAME}\\{fileName}";

                            dt = await report.GetInspectReport(item.CTEMP_NO, month, item.CWC_ID,"A");
                            using (Stream fStream = export.ExportDataToStream(dt, report.ReportInfo,"A"))
                            {
                                exportTask.SaveDataToPDF(fStream, savePath);
                            }
                            fileCount++;
                        }
                        catch (Exception ex)
                        {
                            exportSuccess = false;
                            sb.Append($"导出pdf文件异常，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME},异常信息：{ex.Message}");
                            Log.LogError($"导出pdf文件异常，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME},异常信息：{ex.Message}");
                            Log.LogError($"保存pdf文件异常：{ex.StackTrace}");
                        }

                    }
                }
                eDate = DateTime.Now;
                rst.Success = true;
                rst.Content = $"点检文件{taskCount}个;已导出{fileCount}个,导出异常{taskCount - fileCount}个,耗时:{(eDate-sDate).TotalMinutes}分钟";
                if (taskCount - fileCount > 0)
                {
					rst.Content =  $"{rst.Content},异常情况参见系统日志";
				}
                rst.Datas = sb.ToString();  

                if (!exportSuccess)
                { 
                    // 发e-mobile消息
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
        /// 单个任务导出数据
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> SingleExportData(ExportDataRequstDto dto)
		{

			FunctionResult rst = new FunctionResult();

			ExportTaskDto item = dto.ExportTask;
			try
			{

				DataTable dt = new DataTable();

				FormatInspectReport report;

				
				
				string savePath = "";

				string month = dto.ExportDate.AddDays(-1).ToString("yyyy-MM");

                if (dto.ExportTask == null)
                {
                    throw new Exception("错误操作，导出任务不能为空");
                }

				if (string.IsNullOrEmpty(dto.SavePath))
				{
					throw new Exception("错误操作,保存路径不能为空");
				}

				ExportData export = new ExportData();

				               

				using (var db = DBProvider.MainDB)
				{
					report = new FormatInspectReport(db);
					
					AutoExportData exportTask = new AutoExportData(db, Log);

					dt = await report.GetInspectReport(item.CTEMP_NO, month, item.CWC_ID, "A");
					savePath = GetSavePathByShiftNo(dto.SavePath, "A");
					using (Stream fStream = export.ExportDataToStream(dt, report.ReportInfo,"A"))
					{
						exportTask.SaveDataToPDF(fStream, savePath);
					}

					dt = await report.GetInspectReport(item.CTEMP_NO, month, item.CWC_ID, "B");
					savePath = GetSavePathByShiftNo(dto.SavePath, "B");
					using (Stream fStream = export.ExportDataToStream(dt, report.ReportInfo, "B"))
					{
						exportTask.SaveDataToPDF(fStream, savePath);
					}
				}
				
				rst.Success = true;
				rst.Datas = true;

			}
			catch (Exception ex)
			{
				rst.Success = false;
				rst.Content = $"导出pdf文件异常，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME},异常信息：{ex.Message}";
				Log.LogError(rst.Content);
				Log.LogError($"导出pdf文件异常：{ex.StackTrace}");

				rst.Content = ex.Message.ToString();
				rst.Datas = false;
			}
			return rst;
		}

		private string GetSavePathByShiftNo(string savePath,string shiftNo)
		{
			if (string.IsNullOrEmpty(shiftNo)) return savePath;

			int pot = savePath.LastIndexOf(".");
			string path = "";
			if (shiftNo == "A")
			{
				path = $"{savePath.Substring(0, pot)}_A.pdf";
			}
			else
			{
				path = $"{savePath.Substring(0,pot)}_B.pdf";
			}
			return path;
		}

		/// <summary>
		///  取导出任务
		/// </summary>
		/// <returns></returns>
		[HttpGet]
		public async Task<FunctionResult> GetExportTask()
		{

			FunctionResult rst = new FunctionResult();
			try
			{
				using (var db = DBProvider.MainDB)
				{
					
					AutoExportData exportTask = new AutoExportData(db, Log);
                    
                    // 取导出任务列表
					rst.Datas = await exportTask.GetExportTask();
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
		/// 检测导出任务是否完成
		/// </summary>
		/// <param name="exportDate"></param>
		/// <returns></returns>
		[HttpGet]
		public async Task<FunctionResult> CheckExportTaskIsFinished(DateTime exportDate)
		{

			FunctionResult rst = new FunctionResult();
			try
			{
				using (var db = DBProvider.MainDB)
				{

					// 取导出任务列表
					rst.Datas = await db.Queryable<TBL_BD_TASK_LOG>()
						.Where(p=>p.CTASK_DATE.Equals(exportDate) && p.CTASK_COUNT.Equals(p.CFINISH_COUNT))
						.AnyAsync();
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
		/// 导出任务完成
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> ExportFinished(ExportFinishedDto dto)
		{

			FunctionResult rst = new FunctionResult();
			try
			{
				TBL_BD_TASK_LOG log = new TBL_BD_TASK_LOG();
				log.CKIND = "01";
				log.CTASK_DATE = dto.ExportDate;
				log.CTASK_START_DATE = dto.StartTime;
				log.CTASK_END_DATE = dto.EndTime;
				log.CTASK_COUNT = dto.TaskCount;
				log.CFINISH_COUNT = dto.FinishedCount;
				log.CROWREMARK = dto.Msg;
				dto.Title = "设备点检pdf导出提醒";


                using (var db = DBProvider.MainDB)
				{
					// 插入导出日志
					 await db.Insertable(log).ExecuteCommandAsync();
					if (!string.IsNullOrEmpty(dto.NoticeUserName))
					{
						rst.Success = await PushMessage(dto.NoticeUserName, dto.Msg, dto.Title, db);
					}
				}
				rst.Datas = true;
			}
			catch (Exception ex)
			{
				rst.Success = false;
				rst.Content = ex.Message.ToString();
				rst.Datas = false;
			}
			return rst;
		}

		/// <summary>
		/// 发送消息通知
		/// </summary>
		/// <param name="dto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<FunctionResult> SendNoticeMsg(ExportFinishedDto dto)
		{

			FunctionResult rst = new FunctionResult();
			try
			{
				using (var db = DBProvider.MainDB)
				{
					rst.Success = await PushMessage(dto.NoticeUserName, dto.Msg,dto.Title, db);
				}
			}
			catch (Exception ex)
			{
				rst.Success = false;
				rst.Content = ex.Message.ToString();
			}
			return rst;
		}

		private async Task<bool> PushMessage(string receiver, string msg,string title,SqlSugarClient db)
		{

			var users = await db.Queryable<TBL_MSG_USER>().Where(p=>p.CACCOUNT.Equals(receiver)).ToListAsync();

			bool success = false;

			if (users != null && users.Count > 0)
			{
				Push_Message pm = new Push_Message();
				pm.users = users;

				pm.title = title;
                pm.content = msg;


				// var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
				var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
				if (rst1 != null && rst1.Success == true)
				{
					//rst.Success = false;
					//rst.Content = "推送指派消息失败！";
					//return rst;
					success = true;
				}

			}
			return success;
		}



    }
}
