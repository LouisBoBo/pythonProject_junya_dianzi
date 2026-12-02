using AVIPictrueUploadConsoleApp;
using CI.EAP.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoExportInspectData
{
    public class DeviceTask
    {
        public void Run()
        {
            //获取配置参数
            GetParam();
            RunExportDataTask(null);
            SetTaskAtFixedTime();
        }
        private void SetTaskAtFixedTime()
        {
            //获取配置参数
            GetParam();
            int intervalHours = GlobalVars.DeviceRunHour;         
            // 验证输入参数
            if (intervalHours <= 0)
            {
                LogHelper.Error("稼动率间隔执行小时数必须大于0");
                throw new ArgumentException("间隔小时数必须大于0", nameof(intervalHours));
                
            }

            DateTime now = DateTime.Now;
            DateTime nextRunTime;

            // 计算下一个执行时间
            int currentHour = now.Hour;
            int nextHour = ((currentHour / intervalHours) * intervalHours) + intervalHours;

            // 处理跨日情况
            if (nextHour >= 24)
            {
                nextRunTime = now.Date.AddDays(1); // 次日0:00
            }
            else
            {
                nextRunTime = now.Date.AddHours(nextHour); // 当天的下一个整点
            }

            // 计算首次延迟（毫秒）
            int initialDelayMs = (int)(nextRunTime - now).TotalMilliseconds;
            int intervalMs = intervalHours * 60 * 60 * 1000; // 间隔小时的毫秒数

            // 创建并启动定时器
            var t = new System.Threading.Timer(RunExportDataTask);
            t.Change(initialDelayMs, intervalMs);
            Console.WriteLine($"稼动率已设置定时任务，每{intervalHours}小时执行一次，首次执行时间：{nextRunTime}");
            LogHelper.Info($"稼动率已设置定时任务，每{intervalHours}小时执行一次，首次执行时间：{nextRunTime}");
        }
        //要执行的任务
        private void RunExportDataTask(object state)
        {
            Console.WriteLine($"钻锣稼动率信息定时任务开始执行");
            LogHelper.Info("钻锣稼动率信息定时任务开始执行");
            List<DeviceTaskDTO> datas1 = GetDeviceStatusBySp3("MONITOR", "PI:1%3BPS:1000%3BWN:ZK");
            foreach (var device in datas1)
            {
                if (device.COEE < GlobalVars.PorductionValue)
                {
                    //短信通知
                    ExportFinishedDto dto =new ExportFinishedDto();
                    dto.NoticeUserName = GlobalVars.NoticeUser;
                    dto.Title = "钻机稼动率提醒";
                    dto.Msg = $"设备名称：{device.CEQUIPMENT_NAME}，设备编号：{device.CEQUIPMENT_CODE},稼动率为：{device.COEE}，低于设定值：{GlobalVars.PorductionValue}";
                    Console.WriteLine($"钻机稼动率开始提醒======》设备名称：{device.CEQUIPMENT_NAME}，设备编号：{device.CEQUIPMENT_CODE},稼动率为：{device.COEE}，低于设定值：{GlobalVars.PorductionValue}");
                    SendNoticeMsg(dto);
                }
            }
            List<DeviceTaskDTO> datas2 = GetDeviceStatusBySp3("MONITOR", "PI:1;PS:1000;WN:CX");
            foreach (var device in datas2)
            {
                if (device.COEE < GlobalVars.PorductionValue)
                {
                    //短信通知
                    ExportFinishedDto dto = new ExportFinishedDto();
                    dto.NoticeUserName = GlobalVars.NoticeUser;
                    dto.Title = "锣机稼动率提醒";
                    dto.Msg = $"设备名称：{device.CEQUIPMENT_NAME}，设备编号：{device.CEQUIPMENT_CODE},稼动率为：{device.COEE}，低于设定值：{GlobalVars.PorductionValue}";
                    Console.WriteLine($"锣机稼动率开始提醒======》设备名称：{device.CEQUIPMENT_NAME}，设备编号：{device.CEQUIPMENT_CODE},稼动率为：{device.COEE}，低于设定值：{GlobalVars.PorductionValue}");
                    SendNoticeMsg(dto);
                }
            }
            Console.WriteLine($"钻锣稼动率信息定时任务结束，{GlobalVars.DeviceRunHour}小时后将继续");
            LogHelper.Info($"钻锣稼动率信息定时任务结束，{GlobalVars.DeviceRunHour}小时后将继续");
            //再次设定
            SetTaskAtFixedTime();
        }

        private List<DeviceTaskDTO> GetDeviceStatusBySp3(string type,string condition)
        {
            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetDeviceStatusBySp3}?type={type}&condition={condition}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<List<DeviceTaskDTO>>>(apiUrl);

            // 检查响应是否成功
            if (result == null || !result.success || result.data == null || !result.data.Success)
            {
                string errorMessage = result?.message?.content ?? "钻锣稼动率信息API请求失败或返回数据异常";
                throw new CustomException(errorMessage);
            }

            // 检查Datas是否为null或空
            if (result.data.Datas == null)
            {
                return new List<DeviceTaskDTO>(); // 返回空列表，避免NullReferenceException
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
                throw new CustomException(res.data.Content, true);
            }

            return true;
        }
        /// <summary>
        /// 获取配置的参数
        /// </summary>
        public bool GetParam()
        {
            string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetActivationParams}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<List<ActivationDTO>>>(apiUrl);
            // 检查响应是否成功
            if (result == null || !result.success || result.data == null || !result.data.Success)
            {
                string errorMessage = result?.message?.content ?? "钻锣稼动率参数API请求配置参数时异常";
                LogHelper.Error(errorMessage);
                throw new CustomException(errorMessage);
            }
           
            // 检查Datas是否为null或空
            if (result.data.Datas == null)
            {
                return false; 
            }

            foreach (var item in result.data.Datas)
            {
                if (item.CDIC_CODE == "DEVICE_RUN_HOUR")
                {
                    GlobalVars.DeviceRunHour =int.Parse(item.CDIC_VALUE);
                }
                if (item.CDIC_CODE == "PORDUCTION_VALUE")
                {
                    GlobalVars.PorductionValue = double.Parse(item.CDIC_VALUE);
                }
            }
            return true;
        }

    }
}
