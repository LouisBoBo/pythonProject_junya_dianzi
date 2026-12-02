using AutoExportInspectData.DTO;
using AVIPictrueUploadConsoleApp;
using CI.EAP.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AutoExportInspectData
{
    public class TemplateAuditTask
    {
        public void Run()
        {
            SetMonthlyTaskAt7_50AM();
        }
        private void SetMonthlyTaskAt7_50AM()
        {


            // 每天检查一次是否到了执行时间
            const int dailyCheckInterval = 24 * 60 * 60 * 1000; // 24小时

            var t = new System.Threading.Timer(state =>
            {
                DateTime now = DateTime.Now;
                DateTime nextRunTime = CalculateNextRunTime(now);

                if (now >= nextRunTime)
                {
                    RunAuditTask(state);
                }
            });

            t.Change(0, dailyCheckInterval);
        }


        //要执行的任务
        private void RunAuditTask(object state)
        {
            //获取所有未审核的模板
            Console.WriteLine("设备点检模板自动审核定时任务开始执行");
            LogHelper.Info("设备点检模板自动审核定时任务开始执行");
            //获取待审核的模板信息
            List<TemplateAuditDTO> datas1 = GetWaitAuditTempUrl();
            //审核的模板信息
            List <TemplateAuditDTO> dataDto = new List<TemplateAuditDTO>();

            //dataDto.Add(new TemplateAuditDTO
            //{
            //    CAUDIT_REMARK = "自动审核",
            //    CAUDIT_STATUS = "2",
            //    CID = 0,
            //});
            foreach (var data in datas1)
            {
                data.CAUDIT_REMARK = "自动审核";
                data.CAUDIT_STATUS = "2";
                dataDto.Add(data);
            }
            string mess = "";
            var res= TempVersionChangeAuditOKUrl(dataDto, out mess);
            
            //短信通知
            ExportFinishedDto dto = new ExportFinishedDto();
            dto.NoticeUserName = "cs";
            dto.Title = "设备点检模板自动审核提醒";
            dto.Msg = mess;
            Console.WriteLine($"设备点检模板自动审核开始提醒======》{mess}");
            SendNoticeMsg(dto);
           
            // 计算并记录下一个执行时间
            DateTime now = DateTime.Now;
            DateTime nextRunTime = CalculateNextRunTime(now);

            LogHelper.Info($"设备点检自动审核定时任务结束，下一次执行时间：{nextRunTime:yyyy-MM-dd HH:mm:ss}");
            //再次设定
            SetMonthlyTaskAt7_50AM();
        }
        /// <summary>
        /// 获取待审核模板
        /// </summary>
        /// <returns></returns>
        private List<TemplateAuditDTO> GetWaitAuditTempUrl()
        {
            try
            {
                string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.GetWaitAuditTempUrl}";

                var result = HttpWebRequestHelper.Post<ResponseMessage<List<TemplateAuditDTO>>>(apiUrl, "");

                // 检查响应是否成功
                if (result == null || !result.success || result.data == null || !result.data.Success)
                {
                    string errorMessage = result?.message?.content ?? "获取待审核信息API请求失败或返回数据异常";
                    LogHelper.Error($"获取待审核列表异常：{errorMessage}");
                    Console.WriteLine($"获取待审核列表异常：{errorMessage}");
                }

                // 检查Datas是否为null或空
                if (result.data.Datas == null)
                {
                    return new List<TemplateAuditDTO>(); // 返回空列表，避免NullReferenceException
                }

                return result.data.Datas;
            }
            catch (Exception ex)
            {
                LogHelper.Error($"获取待审核信息API请求失败或返回数据异常异常：{ex.Message}");
                Console.WriteLine($"获取待审核信息API请求失败或返回数据异常异常：{ex.Message}");
                return new List<TemplateAuditDTO>();
            }
            
        }
        /// <summary>
        /// 模板审核
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private bool TempVersionChangeAuditOKUrl(List<TemplateAuditDTO> dto,out string contents)
        {
            try
            {
                string apiUrl = $"{GlobalVars.ApiHost}/{GlobalVars.TempVersionChangeAuditOKUrl}";

                string data = JSONHelper.SerializeJSON<List<TemplateAuditDTO>>(dto);

                var result = HttpWebRequestHelper.Post<ResponseMessage<List<TemplateAuditDTO>>>(apiUrl, data);

                // 检查响应是否成功
                if (!result.data.Success)
                {
                    string errorMessage = result?.message?.content ?? "审核模板信息API请求失败或返回数据异常";
                    contents = errorMessage;
                    LogHelper.Error($"审核模板列表异常：{errorMessage}");
                }
                contents = result?.data?.Content;
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error($"审核模板API请求失败或返回数据异常异常：{ex.Message}");
                Console.WriteLine($"审核模板API请求失败或返回数据异常异常：{ex.Message}");
                contents = "审核模板API请求失败或返回数据异常异常：" + ex.Message;
                return false;
            }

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
                // throw new CustomException(res.data.Content, true);
            }
            return true;
        }


        private DateTime CalculateNextRunTime(DateTime now)
        {
            // 尝试本月1号7:50
            DateTime thisMonthFirstAt7_50 = new DateTime(now.Year, now.Month, 1, 7, 50, 0);

            if (now < thisMonthFirstAt7_50)
            {
                // 如果本月1号7:50还没到
                return thisMonthFirstAt7_50;
            }
            else
            {
                // 否则返回下个月1号7:50
                return thisMonthFirstAt7_50.AddMonths(1);
            }
        }
    }
}
