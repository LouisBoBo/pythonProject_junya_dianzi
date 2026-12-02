using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text;

namespace ExportByInspectionWorkerService
{
    public class ExportWorker : BackgroundService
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


        private readonly ILogger<ExportWorker> _logger;

        private GlobalVars _globalVars;

        public ExportWorker(ILogger<ExportWorker> logger,
        IOptions<GlobalVars> setting)
        {
            _logger = logger;

            _globalVars = setting.Value;
            _tasks = new Task[_globalVars.TaskCount];

            _exportReqDto = new ExportDataRequstDto();
            _exportFinishedDto = new ExportFinishedDto();

            _exportReqDto.ExportDate = DateTime.Today;
            _exportReqDto.SaveBasePath = _globalVars.FileSaveDir;

            _exportFinishedDto.ExportDate = DateTime.Today;
            _exportFinishedDto.NoticeUserName = _globalVars.NoticeUser;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var isExport = true;
            _logger.LogInformation("设备保养自动导出 正在运行，时间：{Time}", DateTimeOffset.Now);
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("设备保养自动导出 running at: {time}", DateTimeOffset.Now);
                                
                if (isExport)
                {
                    ExportData();
                    isExport = false;
                }

                _logger.LogInformation($"设备保养自动导出等待执行：{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                await Task.Delay(60*1000, stoppingToken);

                //每月1号14:00执行一次
                if (DateTime.Now.Day == 1 && DateTime.Now.Hour == 14 && DateTime.Now.Minute == 0)
                {
                    isExport = true;
                }
            }
        }


        public void Run()
        {
            //SetTaskAtFixedTime();


        }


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
                oneOClock = DateTime.Today.AddHours(_globalVars.RunHour);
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
            Console.WriteLine($"设备保养自动导出，开始执行");
        }

        //要执行的任务
        private void RunExportDataTask(object state)
        {
            
            _logger.LogInformation("开始执行数据导出任务");
            bool flag = CheckTaskIsFinished(DateTime.Today);
            //flag = true;
            if (!flag)
            {
                ExportData();
            }
            Console.WriteLine("设备保养导出任务结束");
            _logger.LogInformation("设备保养导出任务结束");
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
            _exportReqDto.ExportDate = DateTime.Today;
            _exportReqDto.SaveBasePath = _globalVars.FileSaveDir;

            string errMsg = "";

            try
            {
                // 1.获取要导出的任务（设备的设备保养）
                _taskList = GetExportTasks();
                taskCount = _taskList.Count;

                //string fileName = "";
                //string savePath = "";
                string month = _exportReqDto.ExportDate.AddDays(-1).ToString("yyyy-MM");
                // 2.逐个任务导出
                foreach (var item in _taskList)
                {
                    sDate = DateTime.Now;
                    errMsg = "";
                    try
                    {
                        //月度保养报表
                        //if (item.CTYPE == 1)
                        if (true)
                        {
                            //请求参数
                            var requestData = new
                            {
                                templateNo = item.CTEMP_NO,
                                yyyymm = month,
                                deviceId = item.CWC_ID.ToString(),
                                shiftNo = ""
                            };

                            var excelFileName = $"{item.CTEMP_NAME}.xlsx";
                            var excelSavePath = $"{_exportReqDto.SaveBasePath}\\{month}\\{item.CWORKSHOP_NAME}\\[{item.CWC_NO}]{item.CWC_NAME}\\{excelFileName}";
                            //请求地址
                            string excelApiUrl = $"{_globalVars.ApiHost}/{_globalVars.ProductionExportExcelUrl}";
                            using (var httpClient = new HttpClient())
                            {
                                var response = httpClient.PostAsJsonAsync(excelApiUrl, requestData).Result;
                                //如果响应返回的不是application/pdf，说明请求失败，失败了也会返回200，请检查模板的信息是否更改，是否存在
                                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType?.MediaType == "application/mx-excel")
                                {
                                    byte[] pdfBytes = response.Content.ReadAsByteArrayAsync().Result;
                                    var fileDir = Path.GetDirectoryName(excelSavePath);
                                    if (!Directory.Exists(fileDir))
                                    {
                                        Directory.CreateDirectory(fileDir);
                                    }
                                    File.WriteAllBytes(excelSavePath, pdfBytes);
                                }
                                else
                                {
                                    noticeMsg = $"导出excel文件异常，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME}，请检查模板名称是否与匹配";

                                    
                                    _logger.LogError(noticeMsg);
                                    Console.WriteLine(noticeMsg);
                                    //continue;
                                }
                            }

                            var fileName = $"{item.CTEMP_NAME}.pdf";
                            var savePath = $"{_exportReqDto.SaveBasePath}\\{month}\\{item.CWORKSHOP_NAME}\\[{item.CWC_NO}]{item.CWC_NAME}\\{fileName}";
                            _exportReqDto.SavePath = savePath;
                            _exportReqDto.ExportTask = item;

                            //请求地址
                            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.ProductionExportUrl}";
                            using (var httpClient = new HttpClient())
                            {
                                var response = httpClient.PostAsJsonAsync(apiUrl, requestData).Result;
                                //如果响应返回的不是application/pdf，说明请求失败，失败了也会返回200，请检查模板的信息是否更改，是否存在
                                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType?.MediaType == "application/pdf")
                                {
                                    byte[] pdfBytes = response.Content.ReadAsByteArrayAsync().Result;
                                    var fileDir = Path.GetDirectoryName(savePath);
                                    if (!Directory.Exists(fileDir))
                                    {
                                        Directory.CreateDirectory(fileDir);
                                    }
                                    File.WriteAllBytes(savePath, pdfBytes);
                                }
                                else
                                {
                                    noticeMsg = $"导出pdf文件异常，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME}，请检查模板名称是否与匹配";


                                    _logger.LogError(noticeMsg);
                                    Console.WriteLine(noticeMsg);
                                    //continue;
                                }
                            }
                        }
                        //else if (item.CREPORT_SHOW_KIND == "1")
                        //{
                        //    exportSuccess = SingleExportData(_exportReqDto);
                        //}
                        //else
                        //{
                        //    if (string.IsNullOrEmpty(item.CNAME))
                        //    {
                        //        Console.WriteLine($"点检模板{item.CTEMP_NAME}未关联pdf导出模板");
                        //        _logger.LogError($"点检模板{item.CTEMP_NAME}未关联pdf导出模板");
                        //    }
                        //    exportSuccess = ExportPdfData(_exportReqDto);
                        //}
                        fileCount++;
                    }
                    catch (Exception ex)
                    {
                        errMsg = ex.Message;
                        errMsgList.Add(ex.Message);
                    }
                    eDate = DateTime.Now;
                    noticeMsg = $"导出pdf文件，设备编号：{item.CWC_NO}，模板：{item.CTEMP_NAME},耗时:{(eDate - sDate).TotalSeconds}秒 {errMsg}";
                    _logger.LogInformation(noticeMsg);
                    Console.WriteLine(noticeMsg);
                }
                // 3.写日志

                eDate = DateTime.Now;
                noticeMsg = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}点检文件共{taskCount}个;已导出{fileCount}个,导出异常{taskCount - fileCount}个,耗时:{Math.Round((eDate - startTime).TotalMinutes, 2)}分钟";
                if (taskCount - fileCount > 0)
                {
                    noticeMsg = $"{noticeMsg},异常情况参见系统日志";
                }

                Console.WriteLine(noticeMsg);
                _logger.LogInformation(noticeMsg);
                if (errMsgList.Count > 0)
                {

                    _logger.LogInformation("=============================");
                    foreach (var item in errMsgList)
                    {
                        _logger.LogInformation($"====={item}");
                    }
                    _logger.LogInformation("=============================");
                }

                // 4.导出完成

                _exportFinishedDto.ExportDate = _exportReqDto.ExportDate;
                _exportFinishedDto.TaskCount = taskCount;
                _exportFinishedDto.FinishedCount = fileCount;
                _exportFinishedDto.StartTime = startTime;
                _exportFinishedDto.EndTime = eDate;
                _exportFinishedDto.Msg = noticeMsg;
                _exportFinishedDto.NoticeUserName = _globalVars.NoticeUser;
                _exportFinishedDto.Msg = noticeMsg;

                ExportFinished(_exportFinishedDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"导入数据异常：{ex.Message}");
                _logger.LogError($"导入数据异常：{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 检测导出任务是否完成
        /// </summary>
        /// <param name="exportDate"></param>
        /// <returns></returns>
        /// <exception cref="CustomException"></exception>
        private bool CheckTaskIsFinished(DateTime exportDate)
        {
            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.CheckExportTaskIsFinishedUrl}?exportDate={exportDate.ToString("yyyy-MM-dd")}";


            var result = HttpWebRequestHelper.Get<ResponseMessage<bool>>(apiUrl);

            if (!result.data.Success)
            {
                throw new CustomException(result.data.Content);
            }

            return result.data.Datas;
        }

        public bool ExportFinished(ExportFinishedDto dto)
        {

            string data = JSONHelper.SerializeJSON<ExportFinishedDto>(dto);

            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.ExportFinishedUrl}";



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

            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.SendNoticeMsgUrl}";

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

            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.ExportDataUrl}";

            var res = HttpWebRequestHelper.Post<ResponseMessage<bool>>(apiUrl, data);

            if (!res.data.Success)
            {
                throw new CustomException(res.data.Content, true);
            }

            return true;
        }

        public bool ExportPdfData(ExportDataRequstDto dto)
        {
            dynamic para = new
            {
                Parameter = new
                {
                    templateNo = dto.ExportTask.CTEMP_NO,
                    yyyymm = dto.ExportDate.ToString("yyyy-MM"),
                    deviceId = dto.ExportTask.CWC_ID.ToString(),
                },
                templateNo = dto.ExportTask.CNAME,
                SavePath = dto.SavePath,
            };

            string data = JSONHelper.SerializeJSON<dynamic>(para);

            string apiUrl = $"{_globalVars.ApiHost}/api/md/TemplateDesign/ExportPdf/download";

            var res = HttpWebRequestHelper.Post<ResponseMessage<string>>(apiUrl, data);

            if (!res.data.Success)
            {
                throw new CustomException(res.data.Content, true);
            }

            return true;
        }

        /// <summary>
        ///  取导出任务
        /// </summary>
        /// <returns></returns>
        /// <exception cref="CustomException"></exception>
        private List<ExportTaskDto> GetExportTasks()
        {
            List<ExportTaskDto> taskList = new List<ExportTaskDto>();

            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.GetExportTaskUrl}";


            var result = HttpWebRequestHelper.Get<ResponseMessage<List<ExportTaskDto>>>(apiUrl);

            if (!result.data.Success)
            {
                throw new CustomException(result.data.Content);
            }

            return result.data.Datas;
        }

    }
}
