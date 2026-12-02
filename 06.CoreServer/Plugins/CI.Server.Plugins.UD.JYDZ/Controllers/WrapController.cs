using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/EAP/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EAP")]
    public class WrapController : BaseRepository<TBL_EAP_DC_STATUS>
    {
        private readonly ISqlSugarClient db;
        public WrapController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            db = DBProvider.MainDB;
        }

        /// <summary>
        /// 翘曲机设备运行状态接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveStatusData(TBL_EAP_QCJ_STATUS data)
        {

            string CSTATUS_CODE = "";
            FunctionResult functionResult = new FunctionResult();
            try
            {
                #region 状态判断
                if (data.Status == "1")
                {
                    CSTATUS_CODE = "WORK";
                }
                else if (data.Status == "3" || data.Status == "6")
                {
                    CSTATUS_CODE = "WAIT";
                }
                else if (data.Status == "2" || data.Status == "5")
                {
                    CSTATUS_CODE = "STOP";
                }
                else if (data.Status == "4")
                {
                    CSTATUS_CODE = "ALARM";
                }
                #endregion

                TBL_EAP_DC_STATUS inserData = new TBL_EAP_DC_STATUS()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,
                    CMACHINE_CODE = data.AssetsCode,
                    CSTATUS_REAL = data.Status,
                    CSTATUS = CSTATUS_CODE,
                    CORDER_NO = data.OrderNo,
                    CITEM_NO = data.ItemNo,
                    CVERSION = data.ItemVersion,
                    CUSER = data.OpUser,
                    DEVICETYPE = "翘曲机"
                };
                var datas = await db.Insertable<TBL_EAP_DC_STATUS>(inserData).ExecuteCommandAsync();

                functionResult.Success = true;
                functionResult.Content = "数据上传成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 翘曲机设备报警信息接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAlarmData(TBL_EAP_QCJ_ALARM data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {

                TBL_EAP_DC_ALARM inserData = new TBL_EAP_DC_ALARM()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,
                    CMACHINE_CODE = data.AssetsCode,
                    CERROR_NO = data.AlarmCode.ToString(),
                    CERROR_MESSAGE = data.AlarmMSG,
                    CTIME = data.Time,
                    CORDER_NO = data.OrderNo,
                    CITEM_NO = data.ItemNo,
                    ITEMVERSION = data.ItemVersion,
                    CUSER = data.OpUser,
                    DEVICETYPE = "翘曲机"
                };

                var datas = await db.Insertable<TBL_EAP_DC_ALARM>(inserData).ExecuteCommandAsync();
                functionResult.Success = true;
                functionResult.Content = "数据上传成功";




            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 翘曲设备检测结果上传接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveData(TBL_EAP_WARP_S_TEST_UPLOAD data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_EAP_WARP_TEST_UPLOAD inserData = new TBL_EAP_WARP_TEST_UPLOAD()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,

                    CMACHINE_CODE = data.AssetsCode,
                    CORDER_NO = data.WorkOrderNo,
                    CITEM_NO = data.ItemNo,
                    CLOT_NO = data.LotCode,
                    CPLATE_IDEID = data.ID,
                    CPLATE_LENTH = data.PlateLong,
                    CPLATE_WIDTH = data.PlateWidth,
                    Thickness = data.Thickness,
                    UpperLimit_Warp = data.UpperLimit_Warp,
                    UpperLimit_Blend = data.UpperLimit_Blend,
                    TestingData = data.TestingData,
                    Determine = data.Determine,
                    TestingTime = data.TestingTime,
                    CUSER = data.Operator
                };



                var datas = await db.Insertable<TBL_EAP_WARP_TEST_UPLOAD>(inserData).ExecuteCommandAsync();

                functionResult.Success = true;
                functionResult.Content = "数据上传成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 翘曲机状态提交参数
        /// </summary>
        public class TBL_EAP_QCJ_STATUS
        {
            public string AssetsCode { get; set; }
            public string Status { get; set; }

            public string OrderNo { get; set; }

            public string ItemNo { get; set; }

            public string ItemVersion { get; set; }

            public string OpUser { get; set; }
        }

        /// <summary>
        /// 翘曲机报警提交参数
        /// </summary>
        public class TBL_EAP_QCJ_ALARM
        {
            public string AssetsCode { get; set; }
            public int AlarmCode { get; set; }

            public string AlarmMSG { get; set; }

            public string Time { get; set; }

            public string OrderNo { get; set; }

            public string ItemNo { get; set; }

            public string ItemVersion { get; set; }

            public string OpUser { get; set; }
        }

        /// <summary>
        /// 翘曲机检测结果提交参数
        /// </summary>
        public class TBL_EAP_WARP_S_TEST_UPLOAD
        {

            public string AssetsCode { get; set; }
            public string WorkOrderNo { get; set; }

            public string ItemNo { get; set; }

            public string LotCode { get; set; }
            public string ID { get; set; }

            public string PlateLong { get; set; }
            public string PlateWidth { get; set; }
            public string Thickness { get; set; }

            public string UpperLimit_Warp { get; set; }

            public string UpperLimit_Blend { get; set; }

            public string TestingData { get; set; }

            public string Determine { get; set; }

            public DateTime TestingTime { get; set; }

            public string Operator { get; set; }
        }

    }
}
