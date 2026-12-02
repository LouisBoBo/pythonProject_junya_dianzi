using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

using System.Threading.Tasks;
using CI.EAP.Infrastructure;

namespace AVIPictrueUploadConsoleApp
{
    /// <summary>
    ///  图片采集器 
    /// </summary>
   public class ExportTask
    {
        
        private ExportDataRequstDto _exportReqDto;
        private ExportFinishedDto _exportFinishedDto;


		List<ExportTaskDto> _taskList = new List<ExportTaskDto>();


		private DateTime _startDate;
        private DateTime _sDate;
        private DateTime _eDate;
       
        private string _msg = "";


        private Task[] _tasks;

        //第一次启动
        private bool _isFirstRun = true;

        public ExportTask()
        {
            _tasks = new Task[GlobalVars.TaskCount];

            _exportReqDto = new ExportDataRequstDto();
            _exportFinishedDto = new ExportFinishedDto();

			_exportReqDto.ExportDate = GetExportDate();
            _exportReqDto.SaveBasePath = GlobalVars.FileSaveDir;

            _exportFinishedDto.ExportDate = _exportReqDto.ExportDate;
			_exportFinishedDto.NoticeUserName = GlobalVars.NoticeUser;
        }

        public void Run()
        {
            SetTaskAtFixedTime();
           

        }

        //private void StartCollectThread()
        //{
        //    Thread t = new Thread(StartCollect);
        //    t.IsBackground = true;
        //    t.Start();
        //}

       


        private void SetTaskAtFixedTime()
        {
            DateTime now = DateTime.Now;
            bool isLastDayOfMonth = now.AddDays(1).Day == 1;
            DateTime oneOClock;
            if (isLastDayOfMonth)
            {
               oneOClock = DateTime.Today.AddHours(7).AddMinutes(30);
            }
            else
            {
               oneOClock = DateTime.Today.AddHours(GlobalVars.RunHour);
            }
           
			int msUntilFour = 1;
			if (!_isFirstRun)
            {
                if (now > oneOClock)
                {
                    oneOClock = oneOClock.AddDays(1.0);
					msUntilFour = (int)((oneOClock - now).TotalMilliseconds);
				}
            }

			_isFirstRun = false;

			var t = new System.Threading.Timer(RunExportDataTask);
            t.Change(msUntilFour, Timeout.Infinite);
            Console.WriteLine($"设备点检自动导出，开始执行");
        }

        //要执行的任务
        private void RunExportDataTask(object state)
        {

            LogHelper.Info("开始执行数据导出任务");
            DateTime exportDate = GetExportDate();
            bool flag = false;
            if (string.IsNullOrEmpty(GlobalVars.ExportMonth))
            {
                flag = CheckTaskIsFinished(exportDate);
            }
            else
            {
                string month = exportDate.AddDays(-1).ToString("yyyy-MM");
                string msg = $"按配置导出 {month}，保存目录 {GlobalVars.FileSaveDir}\\{month}";
                Console.WriteLine(msg);
                LogHelper.Info(msg);
            }
            if (!flag)
            {
                ExportData();
            }
            Console.WriteLine("点检报表导出任务结束");
            LogHelper.Info("点检报表导出任务结束");
            //再次设定
            SetTaskAtFixedTime();
        }

        private void ExportData()
        {
            DateTime startTime = DateTime.Now;
            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;

			bool exportSuccess = true;

			int fileCount = 0;
			int taskCount = 0;

            string noticeMsg = "";
            StringBuilder sb = new StringBuilder();
            List<string> errMsgList = new List<string>();
            _exportReqDto.ExportDate = GetExportDate();
            _exportReqDto.SaveBasePath = GlobalVars.FileSaveDir;

            string errMsg = "";

			try
            {
				// 1.获取要导出的任务（设备的点检任务）
               _taskList = GetExportTasks();
                taskCount = _taskList.Count;

                string fileName = "";
                string savePath = "";
				string month = _exportReqDto.ExportDate.AddDays(-1).ToString("yyyy-MM");
				// 2.逐个任务导出
				foreach (var item in _taskList)
                {
                    sDate = DateTime.Now;
                    errMsg = "";
                    try
                    {
						fileName = $"{item.CTEMP_NAME}.pdf";
						savePath = $"{_exportReqDto.SaveBasePath}\\{month}\\{item.CWORKSHOP_NAME}\\[{item.CWC_NO}]{item.CWC_NAME}\\{fileName}";
                        _exportReqDto.SavePath = savePath ;
						_exportReqDto.ExportTask = item;

                        //月度保养报表
                        if (item.CTYPE == 1)
                        {
                            //请求参数
                            var requestData = new
                            {
                                Parameter = new
                                {
                                    templateNo = item.CTEMP_NO,
                                    yyyy = _exportReqDto.ExportDate.Year.ToString(),
                                    deviceId = item.CWC_ID.ToString(),
                                    shiftNo = ""
                                },
                                templateNo = item.CTEMP_NAME
                            };
                            //请求地址
                             string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.ProductionExportUrl}";
                            using (var httpClient = new HttpClient())
                            {
                                var response = httpClient.PostAsJsonAsync(apiUrl, requestData).Result;
                                //如果响应返回的不是application/pdf，说明请求失败，失败了也会返回200，请检查模板的信息是否更改，是否存在
                                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType?.MediaType == "application/pdf")
                                {
                                    byte[] pdfBytes = response.Content.ReadAsByteArrayAsync().Result;
                                    SavePdfFile(savePath, pdfBytes);
                                }
                                else
                                {
                                    noticeMsg = $"导出pdf文件异常，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME}，请检查模板名称是否与匹配";
                                    LogHelper.Error(noticeMsg);
                                    Console.WriteLine(noticeMsg);
                                    continue;
                                }
                            }                            
                        }
                        else if (item.CREPORT_SHOW_KIND == "1")
                        {
                            DownloadInspectPdf(item.CTEMP_NO, month, item.CWC_ID, "A", WithShiftSuffix(savePath, "A"));
                            DownloadInspectPdf(item.CTEMP_NO, month, item.CWC_ID, "B", WithShiftSuffix(savePath, "B"));
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(item.CNAME))
                            {
                                Console.WriteLine($"点检模板{item.CTEMP_NAME}未关联pdf导出模板");
                                LogHelper.Error($"点检模板{item.CTEMP_NAME}未关联pdf导出模板");
                            }
                            exportSuccess = ExportPdfData(_exportReqDto);
                        }
                        fileCount++;
                    }
                    catch(Exception ex)
                    {
                        errMsg = ex.Message;
                        errMsgList.Add(ex.Message);
                    }
                    eDate = DateTime.Now;
                    noticeMsg = $"导出pdf文件，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME},耗时:{(eDate - sDate).TotalSeconds}秒 {errMsg}";
					LogHelper.Info(noticeMsg);
					Console.WriteLine(noticeMsg);
                }
				// 3.写日志
				
				eDate = DateTime.Now;
				noticeMsg = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}点检文件共{taskCount}个;已导出{fileCount}个,导出异常{taskCount - fileCount}个,耗时:{Math.Round((eDate - startTime).TotalMinutes,2)}分钟";
				if (taskCount - fileCount > 0)
				{
					noticeMsg = $"{noticeMsg},异常情况参见系统日志";
				}

                Console.WriteLine(noticeMsg);
                LogHelper.Info(noticeMsg);
                if (errMsgList.Count > 0)
                {

                    LogHelper.Info("=============================");
                    foreach (var item in errMsgList)
                    {
                        LogHelper.Info($"====={item}");
                    }
                    LogHelper.Info("=============================");
                }

                // 4.导出完成

                _exportFinishedDto.ExportDate = _exportReqDto.ExportDate;
                _exportFinishedDto.TaskCount = taskCount;
                _exportFinishedDto.FinishedCount    = fileCount;
                _exportFinishedDto.StartTime = startTime;
                _exportFinishedDto.EndTime = eDate;
                _exportFinishedDto.Msg = noticeMsg;
                _exportFinishedDto.NoticeUserName=GlobalVars.NoticeUser;
                _exportFinishedDto.Msg = noticeMsg;

                ExportFinished(_exportFinishedDto);
			}
			catch (Exception ex)
            {
                Console.WriteLine ($"导入数据异常：{ex.Message}");
				LogHelper.Error($"导入数据异常：{ex.StackTrace}");
			}
        }

        /// <summary>
        /// 未配置 ExportMonth 时用当天。配置后用该月最后一天，这样目录、通用报表和自定义 PDF 都落在同一个月。
        /// </summary>
        private static DateTime GetExportDate()
        {
            if (string.IsNullOrEmpty(GlobalVars.ExportMonth))
            {
                return DateTime.Today;
            }

            DateTime month = DateTime.ParseExact(GlobalVars.ExportMonth, "yyyy-MM", CultureInfo.InvariantCulture);
            return new DateTime(month.Year, month.Month, DateTime.DaysInMonth(month.Year, month.Month));
        }

		/// <summary>
        /// 检测导出任务是否完成
        /// </summary>
        /// <param name="exportDate"></param>
        /// <returns></returns>
        /// <exception cref="CustomException"></exception>
		private bool CheckTaskIsFinished(DateTime exportDate)
		{
			string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.CheckExportTaskIsFinishedUrl}?exportDate={exportDate.ToString("yyyy-MM-dd")}";


			var result = HttpWebRequestHelper.Get<ResponseMessage<bool>>(apiUrl);

			if (!result.data.Success)
			{
				throw new CustomException(result.data.Content);
			}

            return result.data.Datas ;
		}

		public bool ExportFinished(ExportFinishedDto dto)
		{

			string data = JSONHelper.SerializeJSON<ExportFinishedDto>(dto);

			string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.ExportFinishedUrl}";



			var res = HttpWebRequestHelper.Post<ResponseMessage<bool>>(apiUrl, data);

			if (!res.data.Success)
			{
				throw new CustomException(res.data.Content, true);
			}

			return true;
		}


		/// <summary>
		/// 发送通知（不用）
		/// </summary>
		/// <returns></returns>
		public bool SendNoticeMsg(ExportFinishedDto dto)
        {

            string data = JSONHelper.SerializeJSON<ExportFinishedDto>(dto);

            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.SendNoticeMsgUrl}";         

            var res = HttpWebRequestHelper.Post<ResponseMessage<bool>>(apiUrl, data);

            if (!res.data.Success)
            {
                throw new CustomException(res.data.Content, true);
            }

            return true;
        }


        public bool SingleExportData(ExportDataRequstDto dto)
        {

            string data = JSONHelper.SerializeJSON<ExportDataRequstDto>(dto);

            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.ExportDataUrl}";
           
            var res = HttpWebRequestHelper.Post<ResponseMessage<bool>>(apiUrl, data);

            if (!res.data.Success)
            {
                throw new CustomException(res.data.Content, true);
            }

            return true;
        }
       
        public bool ExportPdfData(ExportDataRequstDto dto)
        {
            var para = new
            {
                Parameter = new
                {
                    templateNo = dto.ExportTask.CTEMP_NO,
                    yyyymm = dto.ExportDate.AddDays(-1).ToString("yyyy-MM"),
                    deviceId = dto.ExportTask.CWC_ID.ToString(),
                },
                templateNo = dto.ExportTask.CNAME,
            };

            string apiUrl = $"{GlobalVars.ApiHost}/api/md/TemplateDesign/ExportPdf/download";
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromMinutes(5);
                var response = httpClient.PostAsJsonAsync(apiUrl, para).Result;
                byte[] pdfBytes = ReadPdfBytes(response);
                SavePdfFile(dto.SavePath, pdfBytes);
            }

            return true;
        }

        private void DownloadInspectPdf(string templateNo, string month, long deviceId, string shiftNo, string savePath)
        {
            string apiUrl = $"{GlobalVars.ApiHost}/api/tpm/InspectionLog/ExportDataToPdf/download?templateNo={Uri.EscapeDataString(templateNo ?? "")}&yyyymm={Uri.EscapeDataString(month ?? "")}&deviceId={deviceId}&shiftNo={Uri.EscapeDataString(shiftNo ?? "")}";
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromMinutes(5);
                var response = httpClient.GetAsync(apiUrl).Result;
                byte[] pdfBytes = ReadPdfBytes(response);
                SavePdfFile(savePath, pdfBytes);
            }
        }

        private static byte[] ReadPdfBytes(HttpResponseMessage response)
        {
            string mediaType = response.Content.Headers.ContentType?.MediaType ?? "";
            bool isPdf = mediaType.IndexOf("pdf", StringComparison.OrdinalIgnoreCase) >= 0
                || mediaType.IndexOf("octet-stream", StringComparison.OrdinalIgnoreCase) >= 0;
            if (!response.IsSuccessStatusCode || !isPdf)
            {
                string body = response.Content.ReadAsStringAsync().Result;
                if (body != null && body.Length > 300)
                {
                    body = body.Substring(0, 300);
                }
                throw new Exception($"导出未返回PDF，状态{(int)response.StatusCode}，{body}");
            }

            return response.Content.ReadAsByteArrayAsync().Result;
        }

        private static void SavePdfFile(string savePath, byte[] pdfBytes)
        {
            string dir = Path.GetDirectoryName(savePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllBytes(savePath, pdfBytes);
        }

        private static string WithShiftSuffix(string savePath, string shiftNo)
        {
            int pot = savePath.LastIndexOf('.');
            string path = pot < 0 ? savePath : savePath.Substring(0, pot);
            return path + "_" + shiftNo + ".pdf";
        }

		/// <summary>
		///  取导出任务
		/// </summary>
		/// <returns></returns>
		/// <exception cref="CustomException"></exception>
		private List<ExportTaskDto> GetExportTasks()
        {
            List<ExportTaskDto> taskList = new List<ExportTaskDto>();

            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetExportTaskUrl}";
           

            var result = HttpWebRequestHelper.Get<ResponseMessage<List<ExportTaskDto>>>(apiUrl);

            if (!result.data.Success)
            {
                throw new CustomException(result.data.Content);
            }

            return result.data.Datas;
        }


    }


    
}
