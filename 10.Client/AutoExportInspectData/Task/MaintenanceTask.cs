using AutoExportInspectData.DTO;
using AVIPictrueUploadConsoleApp;
using CI.EAP.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoExportInspectData.Task
{
    /// <summary>
    /// 设备保养任务
    /// </summary>
    public class MaintenanceTask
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

            // 计算首次执行时间（今天8:00或明天8:00）
            DateTime firstRunTime = now.Date.AddHours(8);
            if (now > firstRunTime)
            {
                firstRunTime = firstRunTime.AddDays(1);
            }

            // 固定每天执行一次，间隔24小时
            TimeSpan interval = TimeSpan.FromHours(24);

            // 计算首次延迟（毫秒）
            int initialDelayMs = (int)(firstRunTime - now).TotalMilliseconds;
            int intervalMs = (int)interval.TotalMilliseconds;

            // 创建并启动定时器
            var t = new System.Threading.Timer(RunExportDataTask);
            t.Change(initialDelayMs, intervalMs);
            Console.WriteLine($"设备保养已设置定时任务，每天8:00执行，首次执行时间：{firstRunTime}");
            LogHelper.Info($"设备保养已设置定时任务，每天8:00执行，首次执行时间：{firstRunTime}");
        }

        private void RunExportDataTask(object state)
        {
            //获取所有主管的账号信息
            //List<WorkUserDTO> userDtos = GetParam();
            var (StartTime, EndTime) = GetShiftTimes();

            Console.WriteLine("设备保养定时任务开始执行");
            LogHelper.Info("设备保养定时任务开始执行");
            List<CheckTaskDTO> datas1 = GetNotMaintainedList(StartTime, EndTime, 0);
            foreach (var device in datas1)
            {
                //短信通知
                ExportFinishedDto dto = new ExportFinishedDto();
                dto.NoticeUserName = GlobalVars.NoticeUser;
                dto.Title = "设备保养任务提醒";
                dto.Msg = $"设备名称：{device.CWC_NAME}，设备编号：{device.CWC_NO},存在保养任务：{device.CTASK_TAG}为【待保养】";
                Console.WriteLine($"设备保养任务开始提醒======》设备名称：{device.CWC_NAME}，设备编号：{device.CWC_NO},存在保养任务：{device.CTASK_TAG}为【待保养】");
                SendNoticeMsg(dto);
            }
               
            //foreach (var device in datas1)
            //{
            //    //获取对应车间的主管账号
            //    var user = userDtos.Where(n => n.WORKSHOP_NAME == device.CWC_PROCESS_NAME && device.CWC_PROCESS_NAME != null).FirstOrDefault();
            //    if (user != null)
            //    {
            //        //短信通知
            //        ExportFinishedDto dto = new ExportFinishedDto();
            //        dto.NoticeUserName = user.CACCOUNT;
            //        dto.Title = "设备保养任务提醒";
            //        dto.Msg = $"设备名称：{device.CWC_NAME}，设备编号：{device.CWC_NO},存在保养任务：{device.CTASK_TAG}为【待保养】";
            //        Console.WriteLine($"设备保养任务开始提醒======》设备名称：{device.CWC_NAME}，设备编号：{device.CWC_NO},存在保养任务：{device.CTASK_TAG}为【待保养】");
            //        SendNoticeMsg(dto);
            //    }
            //}
            //短信通知向主管
            //ExportFinishedDto dtou = new ExportFinishedDto();
            //dtou.NoticeUserName = "xiangjuntao";
            //dtou.Title = "设备保养任务提醒";
            //dtou.Msg = $"设备保养任务定时提醒程序正常运行，已提示各车间主管保养未完成的任务";
            // SendNoticeMsg(dtou);

            // 计算并记录下一个执行时间
            DateTime nextRunTime = DateTime.Now.Date.AddDays(1).AddHours(8);
            LogHelper.Info($"设备保养定时任务结束，下一个执行时间：{nextRunTime:yyyy-MM-dd HH:mm:ss}");
        }

        private List<CheckTaskDTO> GetNotMaintainedList(DateTime StartTime, DateTime EndTime, int taskStatus)
        {
            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetNotMaintainedListUrl}?StartTime={StartTime}&EndTime={EndTime}&taskStatus={taskStatus}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<List<CheckTaskDTO>>>(apiUrl);

            // 检查响应是否成功
            if (result == null || !result.success || result.data == null || !result.data.Success)
            {
                string errorMessage = result?.message?.content ?? "设备保养信息API请求失败或返回数据异常";
                LogHelper.Error($"获取设备保养列表异常：{errorMessage}");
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
            DateTime today = now.Date.AddDays(1);// 今天的 00:00:00
            DateTime tomorrow = today.AddDays(2).AddSeconds(-1); // 明天的 00:00:00
            return (today, tomorrow);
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