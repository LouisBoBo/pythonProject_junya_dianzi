using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Model;
using CI.Server.Plugins.EAP.AVI.Bll;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SqlSugar;

namespace CI.Server.Plugins.EAP.AVI.Controllers
{
    /// <summary>
    /// 数据采集
    /// </summary>
    [Route("/api/EAP/AVI/[action]")]
    [ApiExplorerSettings(GroupName = "AVICollect")]
    public class DataCollectController : BaseRepository<TBL_EAP_AVI_DATA>
    {

        public DataCollectController(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory) : base(unitOfWork, loggerFactory)
        {
        }

        /// <summary>
        /// 设备状态
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveStatusData(TBL_EAP_STATUS model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var eapDb = DBProvider.HistoryDB)
                {
                    AviData aviData = new AviData(null, eapDb, Logger);
                    await aviData.SaveStatusData(model);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "保存设备状态失败!"), rst);
            }
            return rst;
        }


        /// <summary>
        /// 设备报警
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAlarmData(TBL_EAP_AVI_ALARM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    await aviData.SaveAlarmData(model);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "保存设备报警失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// avi检验
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAVIData(TBL_EAP_AVI_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    await aviData.SaveAVIData(model);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;


                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "保存avi检验失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// VRS数据保存
        /// </summary>
        /// <param name="model">VRS数据(包含 DefectsA/DefectsB 缺陷列表)</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveVRSData(TBL_EAP_AVI_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            //保存日志
            TBL_SYS_LOG_OPERATION log = new TBL_SYS_LOG_OPERATION();
            log.CPATH = "/api/EAP/AVI/SaveVRSData";
            log.CREQUEST_PARAMS = JsonConvert.SerializeObject(model);
            try
            {
                if (string.IsNullOrEmpty(model.CMACHINE_CODE))
                {
                    rst.Content = "VRS设备编码不能为空";
                    rst.Success = false;
                    log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                    await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                    return rst;
                }
                if (string.IsNullOrEmpty(model.CLOT_NO))
                {
                    rst.Content = "批次号不能为空";
                    rst.Success = false;
                    log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                    await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                    return rst;
                }
                if (string.IsNullOrEmpty(model.CPRINT_CODE))
                {
                    rst.Content = "喷印码不能为空";
                    rst.Success = false;
                    log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                    await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                    return rst;
                }
                if (string.IsNullOrEmpty(model.CITEM_NO))
                {
                    rst.Content = "产品型号不能为空";
                    rst.Success = false;
                    log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                    await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                    return rst;
                }

                DateTime dtNow = DateTime.Now;
                string user = model.CUSER_CREATED;
                int qtyA = 0;
                int qtyB = 0;

                using (var db = DBProvider.ConfigDB)
                {
                    // 1. 根据 CLOT_NO + CPRINT_CODE + CITEM_NO 查找 AVI 检测记录
                    TBL_EAP_AVI_DATA aviData = await db.Queryable<TBL_EAP_AVI_DATA>()
                        .Where(it => it.CLOT_NO == model.CLOT_NO
                            && it.CPRINT_CODE == model.CPRINT_CODE
                            && it.CITEM_NO == model.CITEM_NO)
                        .FirstAsync();

                    if (aviData == null)
                    {
                        rst.Content = $"未找到对应AVI检测记录(ITEM_NO:{model.CITEM_NO},LOT_NO:{model.CLOT_NO},PRINT_CODE:{model.CPRINT_CODE})";
                        rst.Success = false;
                        log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                        await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                        return rst;
                    }

                    // 2. 统计 A/B 面真点数(CIS_FLAG == 1)
                    if (model.DefectsA != null)
                    {
                        qtyA = model.DefectsA.Count(d => d.CIS_FLAG == 1);
                    }
                    if (model.DefectsB != null)
                    {
                        qtyB = model.DefectsB.Count(d => d.CIS_FLAG == 1);
                    }

                    string result = "";
                    if (model.CRESULT_A == "合格" && model.CRESULT_B == "合格")
                    {
                        result = "合格";
                    }
                    else
                    {
                        result = "不良";
                    }
                    // 3. 更新 TBL_EAP_AVI_DATA
                    int upAvi = await db.Updateable<TBL_EAP_AVI_DATA>()
                        .SetColumns(it => new TBL_EAP_AVI_DATA()
                        {
                            CRESULT_A_VRS = model.CRESULT_A,
                            CRESULT_B_VRS = model.CRESULT_B,
                            CVRS_START_TIME = model.CTEST_START_TIME,
                            CVRS_END_TIME = model.CTEST_END_TIME,
                            CVRS_TIME_A = model.CTEST_TIME_A,
                            CVRS_TIME_B = model.CTEST_TIME_B,
                            CUSER_MODIFIED = user,
                            CDATETIME_MODIFIED = dtNow,
                            CMACHINE_CODE_VRS = model.CMACHINE_CODE,
                            CQTY_A = qtyA,
                            CQTY_B = qtyB,
                            CQTY = qtyA + qtyB,
                            CRESULT = result,
                        })
                        .Where(it => it.CID == aviData.CID)
                        .ExecuteCommandAsync();

                    if (upAvi == 0)
                    {
                        rst.Content = "更新TBL_EAP_AVI_DATA失败";
                        rst.Success = false;
                        log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                        await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                        return rst;
                    }
                    db.Ado.ExecuteCommand($"update TBL_EAP_AVI_DEFECTS_DATA set CIS_FLAG=0 where CAVI_DATA_ID={aviData.CID}");
                    // 4. 更新 TBL_EAP_AVI_DEFECTS_DATA A面
                    if (model.DefectsA != null && model.DefectsA.Count > 0)
                    {
                        foreach (var item in model.DefectsA)
                        {
                            int upDefA = await db.Updateable<TBL_EAP_AVI_DEFECTS_DATA>()
                                .SetColumns(it => new TBL_EAP_AVI_DEFECTS_DATA()
                                {
                                    CDEFECT_TYPE = item.CDEFECT_TYPE,
                                    CIS_FLAG = item.CIS_FLAG,
                                    CUSER_MODIFIED = user,
                                    CDATETIME_MODIFIED = dtNow,
                                    CDEFECT_NO = item.CDEFECT_NO,
                                })
                                .Where(it => it.CAVI_DATA_ID == aviData.CID
                                    && it.CLAYER == "A")
                                .ExecuteCommandAsync();

                            if (upDefA == 0)
                            {
                                rst.Content = $"VRS:未找到A面缺陷记录,DEFECT_NO:{item.CDEFECT_NO}";
                                rst.Success = false;
                                log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                                await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                                return rst;
                            }
                        }
                    }

                    // 5. 更新 TBL_EAP_AVI_DEFECTS_DATA B面
                    if (model.DefectsB != null && model.DefectsB.Count > 0)
                    {
                        foreach (var item in model.DefectsB)
                        {
                            int upDefB = await db.Updateable<TBL_EAP_AVI_DEFECTS_DATA>()
                                .SetColumns(it => new TBL_EAP_AVI_DEFECTS_DATA()
                                {
                                    CDEFECT_TYPE = item.CDEFECT_TYPE,
                                    CIS_FLAG = item.CIS_FLAG,
                                    CUSER_MODIFIED = user,
                                    CDATETIME_MODIFIED = dtNow,
                                    CDEFECT_NO = item.CDEFECT_NO
                                })
                                .Where(it => it.CAVI_DATA_ID == aviData.CID
                                    && it.CLAYER == "B")
                                .ExecuteCommandAsync();

                            if (upDefB == 0)
                            {
                                rst.Content = $"VRS:未找到B面缺陷记录,DEFECT_NO:{item.CDEFECT_NO}";
                                rst.Success = false;
                                log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
                                await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
                                return rst;
                            }
                        }
                    }
                }

                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "保存VRS数据失败!"), rst);
            }
            log.CRESPONSE_BODY = JsonConvert.SerializeObject(rst);
            await DBProvider.MainDB.Insertable<TBL_SYS_LOG_OPERATION>(log).ExecuteCommandAsync();
            return rst;
        }

        /// <summary>
        /// 数据处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveVRSDataHanding()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int count = 0;
                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    count = await aviData.SaveVRSDataHanding();
                }
                rst.Success = true;
                rst.Datas = count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "SaveVRSDataHanding失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 取某机台未上传的图片
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUnUploadPictures(string machineNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    rst.Datas = await aviData.GetUnploadPictures(machineNo);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "GetUnUploadPictures失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 取某机台未上传的图片
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUnploadPicturesByDate(string machineNo, string date)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    rst.Datas = await aviData.GetUnploadPicturesByDate(machineNo, date);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "GetUnploadPicturesByDate失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 取某机台未上传的图片
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUploadedPictures(string machineNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    rst.Datas = await aviData.GetUploadedPictures(machineNo);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "GetUploadedPictures失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 取所有的avi机台
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllAviMachines()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    rst.Datas = await aviData.GetAllAviMachines();
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "GetAllAviMachines失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 上传图片
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveUploadPicture(List<PictureDto> pictList)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    rst.Datas = await aviData.SaveUploadPicture(pictList);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "SaveUploadPicture失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 删除图片
        /// </summary>
        /// <param name="pictList"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteUploadPicture(List<PictureDto> pictList)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.ConfigDB)
                {
                    AviData aviData = new AviData(db, null, Logger);
                    rst.Datas = await aviData.DeleteUploadPicture(pictList);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "DeleteUploadPicture失败!"), rst);
            }
            return rst;
        }
    }
}
