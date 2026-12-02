using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text;

namespace ExportByInspectionWorkerService
{
    public class SendMsgWorker : BackgroundService
    {
        private readonly ILogger<SendMsgWorker> _logger;

        private GlobalVars _globalVars;

        private ExportFinishedDto _exportFinishedDto;

        public SendMsgWorker(ILogger<SendMsgWorker> logger,
        IOptions<GlobalVars> setting)
        {
            _logger = logger;
            _globalVars = setting.Value;
            _exportFinishedDto = new ExportFinishedDto();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var isSend = true;
            _logger.LogInformation("设备保养自动发消息 正在运行，时间：{Time}", DateTimeOffset.Now);
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("设备保养自动发消息 running at: {time}", DateTimeOffset.Now);

                if (isSend)
                {
                    SendData();
                    isSend = false;
                }

                _logger.LogInformation($"设备保养自动发消息等待执行：{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                await Task.Delay(60 * 1000, stoppingToken);
                //每日14:00执行一次
                if (DateTime.Now.Hour == 14 && DateTime.Now.Minute == 0)
                {
                    isSend = true;
                }
            }
        }

        private void SendData()
        {
            DateTime startTime = DateTime.Now;
            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;

            bool exportSuccess = true;

            int sendCount = 0;
            int taskCount = 0;

            string noticeMsg = "";
            StringBuilder sb = new StringBuilder();
            List<string> errMsgList = new List<string>();

            string errMsg = "";

            try
            {
                // 1.获取要导出的任务（设备的设备保养）
                var list = GetLogNoticeList();
                taskCount = list.Count;

                var shopList = from m in list
                               group m by m.WORKSHOP_NAME into g
                               select new
                               {
                                   CWORKSHOP_NAME = g.Key,
                                   list = g.ToList()
                               };

                List<ExportFinishedDto> sendMsgList = new List<ExportFinishedDto>();
                foreach (var item in list)
                {
                    if (!sendMsgList.Where(e => e.NoticeUserName == item.CDIRECTOR_NO).Any())
                    {
                        sendMsgList.Add(new ExportFinishedDto
                        {
                            NoticeUserName = item.CDIRECTOR_NO,
                            Title = $"设备保养提醒",
                            Msg = $"各位领导、同事:\r\n    {DateTime.Now.AddDays(1).ToString("yyyy-MM-dd")}设备保养",
                            StartTime = DateTime.Now,
                            EndTime = DateTime.Now,
                            ExportDate = DateTime.Now
                        });
                    }

                    if (!sendMsgList.Where(e => e.NoticeUserName == item.CENGINEER_GY_NO).Any())
                    {
                        sendMsgList.Add(new ExportFinishedDto
                        {
                            NoticeUserName = item.CENGINEER_GY_NO,
                            Title = $"设备保养提醒",
                            Msg = $"各位领导、同事:\r\n    {DateTime.Now.AddDays(1).ToString("yyyy-MM-dd")}设备保养",
                            StartTime = DateTime.Now,
                            EndTime = DateTime.Now,
                            ExportDate = DateTime.Now
                        });
                    }

                    if (!sendMsgList.Where(e => e.NoticeUserName == item.CENGINEER_PZ_NO).Any())
                    {
                        sendMsgList.Add(new ExportFinishedDto
                        {
                            NoticeUserName = item.CENGINEER_PZ_NO,
                            Title = $"设备保养提醒",
                            Msg = $"各位领导、同事:\r\n    {DateTime.Now.AddDays(1).ToString("yyyy-MM-dd")}设备保养",
                            StartTime = DateTime.Now,
                            EndTime = DateTime.Now,
                            ExportDate = DateTime.Now
                        });
                    }

                    if (!sendMsgList.Where(e => e.NoticeUserName == item.CENGINEER_WH_NO).Any())
                    {
                        sendMsgList.Add(new ExportFinishedDto
                        {
                            NoticeUserName = item.CENGINEER_WH_NO,
                            Title = $"设备保养提醒",
                            Msg = $"各位领导、同事:\r\n    {DateTime.Now.AddDays(1).ToString("yyyy-MM-dd")}设备保养",
                            StartTime = DateTime.Now,
                            EndTime = DateTime.Now,
                            ExportDate = DateTime.Now
                        });
                    }
                }


                //消息内容处理
                foreach (var sendMsg in sendMsgList)
                {
                    foreach (var shop in shopList)
                    {
                        var wcNameList = shop.list.Where(e => e.CDIRECTOR_NO == sendMsg.NoticeUserName
                        || e.CENGINEER_GY_NO == sendMsg.NoticeUserName
                        || e.CENGINEER_PZ_NO == sendMsg.NoticeUserName
                        || e.CENGINEER_WH_NO == sendMsg.NoticeUserName
                        ).Select(e => e.CWC_NAME)
                        .ToList();
                        if (wcNameList.Count > 0)
                        {
                            sendMsg.Msg += $"\r\n    {shop.CWORKSHOP_NAME}：{string.Join("，", wcNameList)}";
                        }
                    }
                }

                string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.SendNoticeMsgUrl}";

                taskCount = sendMsgList.Count;
                //发送消息
                foreach (var sendMsg in sendMsgList)
                {
                    sDate = DateTime.Now;
                    errMsg = "";
                    try
                    {
                        var sourceMsgUserName = sendMsg.NoticeUserName;
                        //测试通知人
                        sendMsg.NoticeUserName = "cs";
                        //先推测试人
                        SendNoticeMsg(sendMsg);
                        sendMsg.NoticeUserName = sourceMsgUserName;
                        SendNoticeMsg(sendMsg);
                        sendCount++;
                    }
                    catch (Exception ex)
                    {
                        errMsg = ex.Message;
                        errMsgList.Add(ex.Message);
                    }
                    eDate = DateTime.Now;
                    noticeMsg = $"{sendMsg.NoticeUserName} {sendMsg.Title} {sendMsg.Msg},耗时:{(eDate - sDate).TotalSeconds}秒 {errMsg}";
                    _logger.LogInformation(noticeMsg);
                    Console.WriteLine(noticeMsg);

                }

                // 3.写日志

                eDate = DateTime.Now;
                noticeMsg = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}设备保养发送消息{taskCount}条;已发送消息{sendCount}条,异常{taskCount - sendCount}条,耗时:{Math.Round((eDate - startTime).TotalMinutes, 2)}分钟";
                if (taskCount - sendCount > 0)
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

                _exportFinishedDto.ExportDate = DateTime.Now;
                _exportFinishedDto.TaskCount = taskCount;
                _exportFinishedDto.FinishedCount = sendCount;
                _exportFinishedDto.StartTime = startTime;
                _exportFinishedDto.EndTime = eDate;
                _exportFinishedDto.Msg = noticeMsg;
                //_exportFinishedDto.NoticeUserName = _globalVars.NoticeUser;
                _exportFinishedDto.Msg = noticeMsg;

                SendMsgFinished(_exportFinishedDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"消息推送异常：{ex.Message}");
                _logger.LogError($"消息推送异常：{ex.StackTrace}");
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

        public bool SendMsgFinished(ExportFinishedDto dto)
        {

            string data = JSONHelper.SerializeJSON<ExportFinishedDto>(dto);

            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.SendMsgFinishedUrl}";



            var res = HttpWebRequestHelper.Post<ResponseMessage<bool>>(apiUrl, data);

            if (!res.data.Success)
            {
                throw new CustomException(res.data.Content, true);
            }

            return true;
        }


        /// <summary>
        /// 发送通知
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

        /// <summary>
        ///  取通知任务
        /// </summary>
        /// <returns></returns>
        /// <exception cref="CustomException"></exception>
        private List<LogNoticeListDto> GetLogNoticeList()
        {
            List<LogNoticeListDto> taskList = new List<LogNoticeListDto>();

            string apiUrl = $"{_globalVars.ApiHost}/{_globalVars.GetLogNoticeListUrl}";


            var result = HttpWebRequestHelper.Get<ResponseMessage<List<LogNoticeListDto>>>(apiUrl);

            if (!result.data.Success)
            {
                throw new CustomException(result.data.Content);
            }

            return result.data.Datas;
        }

    }
}
