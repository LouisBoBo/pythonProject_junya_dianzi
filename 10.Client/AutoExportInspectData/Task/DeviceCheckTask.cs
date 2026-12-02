using AutoExportInspectData.DTO;
using AVIPictrueUploadConsoleApp;
using CI.EAP.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoExportInspectData
{
    public class DeviceCheckTask
    {

        public void Run()
        {
            // 第一次启动时立即执行一次任务
            RunExportDataTask(null);

            SetTaskAtFixedTime();
        }

        private void SetTaskAtFixedTime()
        {
            
            // 获取当前时间
            DateTime now = DateTime.Now;
            int currentHour = now.Hour;
            int currentMinute = now.Minute;

            // 判断当前是白班还是晚班（白班8:00-20:00，晚班20:00-8:00）
            bool isDayShift = currentHour >= 8 && currentHour < 20;

            // 计算首次执行时间
            DateTime firstRunTime;
            TimeSpan interval;

            if (isDayShift)
            {
                // 白班：8:40和19:00各执行一次
                if (currentHour < 8 || (currentHour == 8 && currentMinute < 40))
                {
                    firstRunTime = now.Date.AddHours(8).AddMinutes(40); // 今天8:40
                    interval = TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(20)); // 8:40到19:00
                }
                else if (currentHour < 19 || (currentHour == 19 && currentMinute < 0))
                {
                    firstRunTime = now.Date.AddHours(19); // 今天19:00
                    interval = TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(40)); // 19:00到20:40
                }
                else
                {
                    firstRunTime = now.Date.AddDays(1).AddHours(8).AddMinutes(40); // 明天8:40
                    interval = TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(20)); // 8:40到19:00
                }
            }
            else
            {
                // 晚班：20:40和7:00各执行一次
                if (currentHour < 7 || (currentHour == 7 && currentMinute < 0))
                {
                    firstRunTime = now.Date.AddHours(7); // 今天7:00
                    interval = TimeSpan.FromHours(13).Add(TimeSpan.FromMinutes(40)); // 7:00到20:40
                }
                else if (currentHour < 20 || (currentHour == 20 && currentMinute < 40))
                {
                    firstRunTime = now.Date.AddHours(20).AddMinutes(40); // 今天20:40
                    interval = TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(20)); // 20:40到7:00
                }
                else
                {
                    firstRunTime = now.Date.AddDays(1).AddHours(7); // 明天7:00
                    interval = TimeSpan.FromHours(13).Add(TimeSpan.FromMinutes(40)); // 7:00到20:40
                }
            }

            // 计算首次延迟（毫秒）
            int initialDelayMs = (int)(firstRunTime - now).TotalMilliseconds;
            int intervalMs = (int)interval.TotalMilliseconds;

		    //initialDelayMs = 0;

            // 创建并启动定时器
            var t = new System.Threading.Timer(RunExportDataTask);
            t.Change(initialDelayMs, intervalMs);
            Console.WriteLine($"设备点检已设置定时任务，{(isDayShift ? "白班" : "晚班")}模式，首次执行时间：{firstRunTime}");
            LogHelper.Info($"设备点检已设置定时任务，{(isDayShift ? "白班" : "晚班")}模式，首次执行时间：{firstRunTime}");
        }
        //要执行的任务
        private void RunExportDataTask(object state)
        {
            //获取所有主管的账号信息
            List<WorkUserDTO> userDtos = GetParam();
            var (StartTime, EndTime) = GetShiftTimes();

            Console.WriteLine("设备点检定时任务开始执行");
            LogHelper.Info("设备点检定时任务开始执行");
            List<CheckTaskDTO> datas1 = GetunfinishedList(StartTime, EndTime, 0);
            foreach (var device in datas1)
            {
                //获取对应车间的主管账号
                var user= userDtos.Where(n=>n.WORKSHOP_NAME== device.CWC_PROCESS_NAME && device.CWC_PROCESS_NAME!=null).FirstOrDefault();
                if (user != null)
                {
                    //短信通知
                    ExportFinishedDto dto = new ExportFinishedDto();
                    dto.NoticeUserName = user.CACCOUNT;
                    dto.Title = "设备点检任务提醒";
                    dto.Msg = $"设备名称：{device.CWC_NAME}，设备编号：{device.CWC_NO},存在点检任务：{device.CTASK_TAG}为【待点检】";
                    Console.WriteLine($"设备点检任务开始提醒======》设备名称：{device.CWC_NAME}，设备编号：{device.CWC_NO},存在点检任务：{device.CTASK_TAG}为【待点检】");
                    SendNoticeMsg(dto);
                }  
            }
            //短信通知向主管
            ExportFinishedDto dtou = new ExportFinishedDto();
            dtou.NoticeUserName = "xiangjuntao";
            dtou.Title = "设备点检任务提醒";
            dtou.Msg = $"设备点检任务定时提醒程序正常运行，已提示各车间主管点检未完成的任务";
            SendNoticeMsg(dtou);

            // 计算并记录下一个执行时间
            DateTime now = DateTime.Now;
            int currentHour = now.Hour;
            bool isDayShift = currentHour >= 8 && currentHour < 20;
            DateTime nextRunTime = CalculateNextRunTime(now, isDayShift);

            LogHelper.Info($"设备点检定时任务结束，下一个执行时间：{nextRunTime:yyyy-MM-dd HH:mm:ss}");
            //再次设定
            SetTaskAtFixedTime();
        }

        private List<CheckTaskDTO> GetunfinishedList(DateTime StartTime, DateTime EndTime, int taskStatus)
        {
            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetunfinishedList}?StartTime={StartTime}&EndTime={EndTime}&taskStatus={taskStatus}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<List<CheckTaskDTO>>>(apiUrl);

            // 检查响应是否成功
            if (result == null || !result.success || result.data == null || !result.data.Success)
            {
                string errorMessage = result?.message?.content ?? "设备点检信息API请求失败或返回数据异常";
                LogHelper.Error($"获取设备点检列表异常：{errorMessage}");
                //throw new CustomException(errorMessage);
            }

            // 检查Datas是否为null或空
            if (result.data.Datas == null)
            {
                return new List<CheckTaskDTO>(); // 返回空列表，避免NullReferenceException
            }

            return result.data.Datas;
        }
        /// <summary>
		/// 发送通知（不用）
		/// </summary>
		/// <returns></returns>
		public bool SendNoticeMsg(ExportFinishedDto dto)
        {

            string data = JSONHelper.SerializeJSON<ExportFinishedDto>(dto);

            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.SendNoticeMsgUrl}";

            var res = HttpWebRequestHelper.Post<ResponseMessage<string>>(apiUrl, data);

            if (!res.data.Success)
            {
                LogHelper.Error($"SendNoticeMsg异常：{res.data.Content}");
                Console.WriteLine($"SendNoticeMsg异常：{res.data.Content}");
               // throw new CustomException(res.data.Content, true);

               
            }

            return true;
        }
        public (DateTime startTime, DateTime endTime) GetShiftTimes()
        {
            DateTime now = DateTime.Now;
            DateTime today = now.Date;      // 今天的 00:00:00
            DateTime tomorrow = today.AddDays(1); // 明天的 00:00:00

            DateTime eightAM = today.AddHours(8);   // 今天 08:00
            DateTime eightPM = today.AddHours(20);  // 今天 20:00
            DateTime nextEightAM = tomorrow.AddHours(8); // 明天 08:00

            // 判断当前时间属于哪个区间
            if (now >= eightAM && now < eightPM)
            {
                // 08:00-20:00 → 返回今天的 08:00 和 20:00
                return (eightAM, eightPM);
            }
            else
            {
                // 20:00-次日 08:00 → 返回今天的 20:00 和明天的 08:00
                return (eightPM, nextEightAM);
            }
        }

        private DateTime CalculateNextRunTime(DateTime currentTime, bool isDayShift)
        {
            int currentHour = currentTime.Hour;
            int currentMinute = currentTime.Minute;

            if (isDayShift)
            {
                // 白班：8:40和19:00
                if (currentHour < 8 || (currentHour == 8 && currentMinute < 40))
                {
                    return currentTime.Date.AddHours(8).AddMinutes(40);
                }
                else if (currentHour < 19 || (currentHour == 19 && currentMinute < 0))
                {
                    return currentTime.Date.AddHours(19);
                }
                else
                {
                    return currentTime.Date.AddDays(1).AddHours(8).AddMinutes(40);
                }
            }
            else
            {
                // 晚班：20:40和7:00
                if (currentHour < 7 || (currentHour == 7 && currentMinute < 0))
                {
                    return currentTime.Date.AddHours(7);
                }
                else if (currentHour < 20 || (currentHour == 20 && currentMinute < 40))
                {
                    return currentTime.Date.AddHours(20).AddMinutes(40);
                }
                else
                {
                    return currentTime.Date.AddDays(1).AddHours(7);
                }
            }
        }
        /// <summary>
        /// 获取车间用户推送账号信息
        /// </summary>
        public List<WorkUserDTO> GetParam()
        {
            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetWorkUserListURL}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<List<WorkUserDTO>>>(apiUrl);
            // 检查响应是否成功
            if (result == null || !result.success || result.data == null || !result.data.Success)
            {
                string errorMessage = result?.message?.content ?? "API请求配置参数时异常";
                LogHelper.Error(errorMessage);
                //throw new CustomException(errorMessage);
            }          
            return result.data.Datas;
        }
    }
}
