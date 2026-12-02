using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/EAP/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EAP")]
    public class FETController : BaseRepository<TBL_EAP_DC_STATUS>
    {
        private readonly ISqlSugarClient db;
        public FETController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            db = DBProvider.MainDB;
        }

        /// <summary>
        /// 设备运行状态接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveStatusData(TBL_EAP_DC_STATUS data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_EAP_DC_STATUS inserData = new TBL_EAP_DC_STATUS()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,
                    CMACHINE_CODE = data.CMACHINE_CODE,
                    CSTATUS = data.CSTATUS,
                    CORDER_NO = data.CORDER_NO,
                    CITEM_NO = data.CITEM_NO,
                    CVERSION = data.CVERSION,
                    CUSER = data.CUSER_CREATED,
                    DEVICETYPE = "电测"
                };
                var datas = await db.Insertable<TBL_EAP_DC_STATUS>(inserData).ExecuteCommandAsync();

                functionResult.Success = true;
                functionResult.Content = "新增成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 设备报警信息接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAlarmData(TBL_EAP_DC_ALARM data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {

                if (data.CEND_TIME == null && data.CSTART_TIME != null)
                {
                    TBL_EAP_DC_ALARM inserData = new TBL_EAP_DC_ALARM()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        CMACHINE_CODE = data.CMACHINE_CODE,
                        CERROR_NO = data.CERROR_NO,
                        CERROR_MESSAGE = data.CERROR_MESSAGE,
                        CSTART_TIME = data.CSTART_TIME,
                        CORDER_NO = data.CORDER_NO,
                        CITEM_NO = data.CITEM_NO,
                        CLOT_NO = data.CLOT_NO,
                        CUSER = data.CUSER_CREATED,
                        DEVICETYPE = "电测"
                    };

                    var datas = await db.Insertable<TBL_EAP_DC_ALARM>(inserData).ExecuteCommandAsync();
                    functionResult.Success = true;
                    functionResult.Content = "新增成功";
                }
                else if (data.CEND_TIME != null && data.CSTART_TIME == null)
                {
                   var oldData =  await db.Queryable<TBL_EAP_DC_ALARM>()
                                     .Where(a=>a.CMACHINE_CODE == data.CMACHINE_CODE && a.CEND_TIME == null)
                                     .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc).FirstAsync();

                    oldData.CEND_TIME = data.CEND_TIME;
                    var datas = await db.Updateable<TBL_EAP_DC_ALARM>(oldData).ExecuteCommandAsync();
                    functionResult.Success = true;
                    functionResult.Content = "更新成功";
                }
                else
                {
                    TBL_EAP_DC_ALARM inserData = new TBL_EAP_DC_ALARM()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        CMACHINE_CODE = data.CMACHINE_CODE,
                        CERROR_NO = data.CERROR_NO,
                        CERROR_MESSAGE = data.CERROR_MESSAGE,
                        CSTART_TIME = data.CSTART_TIME,
                        CEND_TIME = data.CEND_TIME,
                        CORDER_NO = data.CORDER_NO,
                        CITEM_NO = data.CITEM_NO,
                        CLOT_NO = data.CLOT_NO,
                        CUSER = data.CUSER_CREATED
                    };

                    var datas = await db.Insertable<TBL_EAP_DC_ALARM>(inserData).ExecuteCommandAsync();
                    functionResult.Success = true;
                    functionResult.Content = "新增成功";
                }


            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 设备检测结果上传接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveTestData(TBL_EAP_DC_TEST_UPLOAD data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_EAP_DC_TEST_UPLOAD inserData = new TBL_EAP_DC_TEST_UPLOAD()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,

                    CMACHINE_CODE = data.CMACHINE_CODE,
                    CORDER_NO = data.CORDER_NO,
                    CITEM_NO = data.CITEM_NO,
                    CLOT_NO = data.CLOT_NO,
                    CBARCODE = data.CBARCODE,
                    COPEN_QTY = data.COPEN_QTY,
                    CSHORT_QTY = data.COPEN_QTY,
                    CMICRO_OPEN_QTY = data.CMICRO_OPEN_QTY,
                    CMICRO_SHORT_QTY = data.CMICRO_SHORT_QTY,
                    COK_QTY = data.COK_QTY,
                    CNG_QTY = data.CNG_QTY,
                    CUNCERTAINTY_QTY = data.CUNCERTAINTY_QTY,
                    CTHROUGH_RATE = data.CTHROUGH_RATE,
                    CUSER = data.CUSER_CREATED,
                    CTEST_TIME = data.CTEST_TIME,
                    CRESULT = data.CRESULT,
                    CINSULATION_VOLT = data.CINSULATION_VOLT,
                    CINSULATION_TH = data.CINSULATION_TH,
                    CCONDUCTION_TH = data.CCONDUCTION_TH,
                };

                List<TBL_EAP_DC_TEST_UPLOAD_ITEM> listData = new List<TBL_EAP_DC_TEST_UPLOAD_ITEM>();

                foreach (var item in data.Defects)
                {
                    TBL_EAP_DC_TEST_UPLOAD_ITEM itemData = new TBL_EAP_DC_TEST_UPLOAD_ITEM()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,

                        CTEST_UPLOAD_ID = inserData.CID,
                        COORDINATE = item.COORDINATE,
                        CUNIT = item.CUNIT,
                        CTARGET = item.CTARGET,
                        CVALUE = item.CVALUE,
                        CRESULT = item.CRESULT
                    };
                    listData.Add(itemData);
                }

                var datas = await db.Insertable<TBL_EAP_DC_TEST_UPLOAD>(inserData).ExecuteCommandAsync();

                var datas1 = await db.Insertable<TBL_EAP_DC_TEST_UPLOAD_ITEM>(listData).ExecuteCommandAsync();

                functionResult.Success = true;
                functionResult.Content = "更新成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 四线检测数据上传接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SavePointData(TBL_EAP_DC_POINT_UPLOAD data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_EAP_DC_POINT_UPLOAD inserData = new TBL_EAP_DC_POINT_UPLOAD()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,

                    CMACHINE_CODE = data.CMACHINE_CODE,
                    CORDER_NO = data.CORDER_NO,
                    CITEM_NO = data.CITEM_NO,
                    CLOT_NO = data.CLOT_NO,
                    CBARCODE = data.CBARCODE,
                    COPEN_QTY = data.COPEN_QTY,
                    CSHORT_QTY = data.COPEN_QTY,
                    CMICRO_OPEN_QTY = data.CMICRO_OPEN_QTY,
                    CMICRO_SHORT_QTY = data.CMICRO_SHORT_QTY,
                    COK_QTY = data.COK_QTY,
                    CNG_QTY = data.CNG_QTY,
                    CUNCERTAINTY_QTY = data.CUNCERTAINTY_QTY,
                    CTHROUGH_RATE = data.CTHROUGH_RATE,
                    CUSER = data.CUSER_CREATED,
                    CTEST_TIME = data.CTEST_TIME,
                    CRESULT = data.CRESULT,
                    CINSULATION_VOLT = data.CINSULATION_VOLT,
                    CINSULATION_TH = data.CINSULATION_TH,
                    CCONDUCTION_TH = data.CCONDUCTION_TH,
                };

                List<TBL_EAP_DC_POINT_UPLOAD_ITEM> listData = new List<TBL_EAP_DC_POINT_UPLOAD_ITEM>();

                foreach (var item in data.PointData)
                {
                    TBL_EAP_DC_POINT_UPLOAD_ITEM itemData = new TBL_EAP_DC_POINT_UPLOAD_ITEM()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,

                        CPOINT_UPLOAD_ID = inserData.CID,
                        CTEST_UNIT = item.CTEST_UNIT,
                        CPOINT1 = item.CPOINT1,
                        CPOINT2 = item.CPOINT2,
                        CPOINT3 = item.CPOINT3,
                        CPOINT4 = item.CPOINT4,
                        CEXPECTED = item.CEXPECTED,
                        CMEASURED = item.CMEASURED,
                        CRESULT = item.CRESULT
                    };
                    listData.Add(itemData);
                }

                var datas = await db.Insertable<TBL_EAP_DC_POINT_UPLOAD>(inserData).ExecuteCommandAsync();

                var datas1 = await db.Insertable<TBL_EAP_DC_POINT_UPLOAD_ITEM>(listData).ExecuteCommandAsync();

                functionResult.Success = true;
                functionResult.Content = "更新成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 判断接口服务是否启动接口
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetServer()
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                //RefAsync<int> totalCount = 0;
                // var datas = await db.Queryable<TBL_EAP_TAG>().ToListAsync();
                functionResult.Success = true;
                functionResult.Content = "接口服务已启动";
                functionResult.code = "10500";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

    }
}
