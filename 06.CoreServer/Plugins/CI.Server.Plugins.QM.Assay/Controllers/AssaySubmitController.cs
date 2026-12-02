using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.QM.Assay
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class AssaySubmitController : BaseRepository<TBL_QM_ASSAY_LOG>
    {
        public AssaySubmitController(IUnitOfWork unitOfWork,
      IHttpContextAccessor httpContext,
      IConfiguration configuration,
      ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }


        /// <summary>
        /// 药水取样提交数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SampleSubmit(TBL_QM_SAMPLE_LOG model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                TBL_QM_MEDICINE_TANK mt = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(it => it.CMEDICINE_TANK_NO == model.CMEDICINE_TANK_NO);
                if (mt == null)
                {
                    fr.Content = $"药水缸编号{model.CMEDICINE_TANK_NO}不存在";
                    fr.Success = false;
                    return fr;
                }
                if (!string.IsNullOrEmpty(model.CSAMPLE_BARCODE))
                {
                    //取样容器条码
                    if (DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().Where(it => it.CSTATUS == 1 && it.CSAMPLE_BARCODE == model.CSAMPLE_BARCODE).Any())
                    {
                        fr.Content = $"取样容器{model.CSAMPLE_BARCODE}已经取样，还未化验";
                        fr.Success = false;
                        return fr;
                    }
                }
                if (!model.CSAMPLE_TIME.HasValue)
                {
                    fr.Content = $"药水缸编号{model.CMEDICINE_TANK_NO}的取样时间不能为空";
                    fr.Success = false;
                    return fr;
                }
                model.CMEDICINE_TANK_ID = mt.CID;
                model.CSTATUS = 1;
                model.CUSER_CREATED = CurrentUserName;
                var add = await DBProvider.MainDB.Insertable<TBL_QM_SAMPLE_LOG>(model).ExecuteCommandAsync();
                if (add != 1)
                {
                    fr.Content = $"保存失败";
                    fr.Success = false;
                    return fr;
                }
                fr.Content = "保存成功";
                fr.Success = true;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        /// <summary>
        /// 药水取样批量提交数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SampleSubmitList(List<TBL_QM_SAMPLE_LOG> list)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    fr.Content = "取样记录不能为空";
                    fr.Success = false;
                    return fr;
                }
                foreach (var model in list)
                {
                    TBL_QM_MEDICINE_TANK mt = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(it => it.CMEDICINE_TANK_NO == model.CMEDICINE_TANK_NO);
                    if (mt == null)
                    {
                        fr.Content = $"药水缸编号{model.CMEDICINE_TANK_NO}不存在";
                        fr.Success = false;
                        return fr;
                    }
                    if (!model.CSAMPLE_TIME.HasValue)
                    {
                        fr.Content = $"药水缸编号{model.CMEDICINE_TANK_NO}的取样时间不能为空";
                        fr.Success = false;
                        return fr;
                    }
                    if (string.IsNullOrEmpty(model.CSAMPLE_BARCODE))
                    {
                        model.CSAMPLE_BARCODE = model.CMEDICINE_TANK_NO;
                    }
                    if (DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().Where(it => it.CSTATUS == 1 && it.CSAMPLE_BARCODE == model.CSAMPLE_BARCODE).Any())
                    {
                        fr.Content = $"{model.CSAMPLE_BARCODE}已经取样，还未化验，不能重复取样";
                        fr.Success = false;
                        return fr;
                    }
                    model.CMEDICINE_TANK_ID = mt.CID;
                    model.CSTATUS = 1;
                    model.CUSER_CREATED = CurrentUserName;
                }
                var add = await DBProvider.MainDB.Insertable<TBL_QM_SAMPLE_LOG>(list).ExecuteCommandAsync();
                if (add != list.Count)
                {
                    fr.Content = $"保存失败";
                    fr.Success = false;
                    return fr;
                }
                fr.Content = "保存成功";
                fr.Success = true;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        /// <summary>
        /// 扫描取样容器条码获取信息
        /// </summary>
        /// <param name="sampleBarcode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInfoBySampleBarcode(string sampleBarcode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                TBL_QM_SAMPLE_LOG model = await DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().FirstAsync(it => it.CSTATUS == 1 && it.CSAMPLE_BARCODE == sampleBarcode);
                if (model == null)
                {
                    rst.Content = $"{sampleBarcode}取样容器未找到取样记录";
                    rst.Success = false;
                    return rst;
                }
                var mtModel = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>()
                    .Where(A => A.CID == model.CMEDICINE_TANK_ID)
                .Select(A => new
                {
                    A.CID,
                    A.CMEDICINE_TANK_NO,
                    A.CMEDICINE_TANK_NAME
                }).FirstAsync();
                if (mtModel == null)
                {
                    rst.Content = $"{sampleBarcode}取样容器未找到药水缸信息";
                    rst.Success = false;
                    return rst;
                }
                var list = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                    .Where((a, b) => a.CTASK_STATUS == 0 && a.CMEDICINE_TANK_ID == mtModel.CID)
                    .Select((a, b) => new
                    {
                        CMEDICINE_TANK_NO = mtModel.CMEDICINE_TANK_NO,
                        CMEDICINE_TANK_NAME = mtModel.CMEDICINE_TANK_NAME,
                        CTASK_ID = a.CID,
                        CTASK_TAG = a.CTASK_TAG + "---[" + b.CTEMPLATE_NAME + "]"
                    }).ToListAsync();
                if (list == null || list.Count == 0)
                {
                    rst.Content = $"药水缸编号{mtModel.CMEDICINE_TANK_NO}还未生成任务";
                    rst.Success = false;
                    return rst;
                }
                rst.Datas = list;
                rst.Content = "任务获取成功";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 通过药水缸获取任务
        /// </summary>
        /// <param name="medicineTankNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTask(string medicineTankNo)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                TBL_QM_MEDICINE_TANK mt = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(it => it.CMEDICINE_TANK_NO == medicineTankNo);
                if (mt == null)
                {
                    fr.Content = $"药水缸编号{medicineTankNo}不存在";
                    fr.Success = false;
                    return fr;
                }
                //if (!DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().Where(it => it.CSTATUS == 1 && it.CMEDICINE_TANK_ID == mt.CID).Any())
                //{
                //    fr.Content = $"药水缸{mt.CMEDICINE_TANK_NO}还未取样，请先取样";
                //    fr.Success = false;
                //    return fr;
                //}
                var list = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG, TBL_NP_TEMPLATE>((a, b) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID})
                    .Where((a, b) => a.CTASK_STATUS == 0 && a.CMEDICINE_TANK_ID == mt.CID)
                    .Select((a, b) => new
                    {
                        CTASK_ID = a.CID,
                        CTASK_TAG = a.CTASK_TAG + "---[" + b.CTEMPLATE_NAME + "]",
                        CSTART_TIME=a.CTASK_STAND_TIME_S
                    }).ToListAsync();
                if (list == null || list.Count == 0)
                {
                    fr.Content = $"药水缸编号{medicineTankNo}还未生成任务";
                    fr.Success = false;
                    return fr;
                }
                fr.Datas = list;
                fr.Content = "任务获取成功";
                fr.Success = true;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        /// <summary>
        /// 根据任务Id获取项目
        /// </summary>
        /// <param name="taskIds"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTaskTempItems(string taskIds)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(taskIds))
                {
                    rst.Success = false;
                    rst.Content = "请选择需要执行的任务！";
                    return rst;
                }
                string[] arr = taskIds.Split(',');
                List<TBL_QM_ASSAY_LOG_ITEM> rstdatas = new List<TBL_QM_ASSAY_LOG_ITEM>();
                foreach (var item in arr)
                {
                    long id = Convert.ToInt64(item);
                    //TBL_QM_ASSAY_LOG tasks = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG>().FirstAsync(x => x.CTASK_STATUS == 0 && x.CID == id);
                    //if (tasks != null)
                    //{
                    List<TBL_QM_ASSAY_LOG_ITEM> taskitems = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM, TBL_BD_REGEX, TBL_NP_TEMPLATE_ITEM>((a, b, c) => new object[] {
                        JoinType.Left, a.CCHECK_CONTENT==b.CID, JoinType.Inner, a.CTEMPLATE_ITEM_CODE==c.CTEMPLATE_ITEM_CODE})
                        .Where((a, b, c) => a.CASSAY_LOG_ID == id)
                        .Select((a, b, c) => new TBL_QM_ASSAY_LOG_ITEM
                        {
                            CID = a.CID,
                            CASSAY_LOG_ID = a.CASSAY_LOG_ID,
                            CTEMPLATE_ITEM_CODE = c.CTEMPLATE_ITEM_CODE,
                            CTEMPLATE_ITEM_NAME = c.CTEMPLATE_ITEM_NAME,
                            CTEMPLATE_ITEM_DESC = c.CTEMPLATE_ITEM_DESC,
                            CSEQ = c.CSEQ,
                            CTEMPLATE_ITEM_TAG = c.CTEMPLATE_ITEM_TAG,
                            CSTANDARD_VALUE_TYPE = c.CSTANDARD_VALUE_TYPE,
                            CSTANDARD_VALUE = c.CSTANDARD_VALUE,
                            CUNIT = c.CUNIT,
                            CSTANDARD_MAX_VALUE = c.CSTANDARD_MAX_VALUE,
                            CSTANDARD_MAX_ALLOW = c.CSTANDARD_MAX_ALLOW,
                            CSTANDARD_MIN_VALUE = c.CSTANDARD_MIN_VALUE,
                            CSTANDARD_MIN_ALLOW = c.CSTANDARD_MIN_ALLOW,
                            CALARM_MAX_VALUE = c.CALARM_MAX_VALUE,
                            CALARM_MIN_VALUE = c.CALARM_MIN_VALUE,
                            CITEM_FREQ_ID = a.CITEM_FREQ_ID,
                            CIS_MUST = c.CIS_MUST,
                            CIS_CHECK_RESULT = c.CIS_CHECK_RESULT,
                            CINPUT_TYPE = c.CINPUT_TYPE,
                            CLIST_SOURCE_TYPE = c.CLIST_SOURCE_TYPE,
                            CLIST_SOURCE = c.CLIST_SOURCE,
                            CCHECK_WAY = c.CCHECK_WAY,
                            CCHECK_CONTENT = c.CCHECK_CONTENT,
                            CINPUT_VALUE = a.CINPUT_VALUE,
                            CRESULT = a.CRESULT,
                            CREMARK = a.CREMARK,
                            CFORMULA = c.CFORMULA,
                            CREPLENISHMENT = a.CREPLENISHMENT,
                            CINPUT_FORMULA = c.CINPUT_FORMULA,
                            CSTART_VALUE = a.CSTART_VALUE,
                            CEND_VALUE = a.CEND_VALUE,
                            CPROCESS_INFO = a.CPROCESS_INFO,
                            CCORRECTIVE_ACTION = a.CCORRECTIVE_ACTION,
                            CRETEST_VALUE = a.CRETEST_VALUE,
                            CRETEST_USER = a.CRETEST_USER,
                            CRETEST_TIME = a.CRETEST_TIME,
                            CREGEX_NAME = b.CREGEX_NAME
                        }).OrderBy(a => a.CSEQ).ToListAsync();
                    //foreach (var entity in taskitems)
                    //{
                    //    rstdatas.Add(entity);
                    //}
                    rstdatas.AddRange(taskitems);
                    //}
                }
                if (rstdatas == null || rstdatas.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"任务ID:{taskIds}";
                    return rst;
                }
                rst.Datas = rstdatas;
                rst.Content = $"成功获取{rstdatas.Count}个待执行任务详细！";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 保存化验数据
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Save(List<WS_OBJ> obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                #region 数据验证
                if (string.IsNullOrEmpty(obj[0].log.CASSAY_USER))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (string.IsNullOrEmpty(obj[0].log.CMEDICINE_TANK_NO))
                {
                    rst.Success = false;
                    rst.Content = "药水缸编号不能为空，保存失败";
                    return rst;
                }
                TBL_QM_MEDICINE_TANK mt = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(it => it.CMEDICINE_TANK_NO == obj[0].log.CMEDICINE_TANK_NO);
                if (mt == null)
                {
                    rst.Content = $"药水缸编号{obj[0].log.CMEDICINE_TANK_NO}不存在";
                    rst.Success = false;
                    return rst;
                }
                #endregion
                //获取采样记录
                TBL_QM_SAMPLE_LOG sample = null;
                if (!string.IsNullOrEmpty(obj[0].log.CSAMPLE_BARCODE))
                {
                    //取样容器条码
                    sample = await DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().FirstAsync(it => it.CSTATUS == 1 && it.CSAMPLE_BARCODE == obj[0].log.CSAMPLE_BARCODE);
                }
                else
                {
                    sample =await DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().Where(it => it.CSTATUS == 1 && it.CMEDICINE_TANK_ID == mt.CID).OrderBy(it => it.CDATETIME_CREATED, OrderByType.Asc).FirstAsync();
                }
                bool isPorcessCheck = false;//是否根据工艺范围判断是否合格
                TBL_SYS_SYSTEM_INIT init = await DBProvider.MainDB.Queryable<TBL_SYS_SYSTEM_INIT>().Where(it => it.CSTATE == "A" && it.CDIC_CODE == "Assay_Process_Scope").FirstAsync();
                if (init != null && init.CDIC_VALUE.ToString().Trim() == "1")
                {
                    isPorcessCheck = true;//根据工艺范围判断是否合格
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                using (var NDB = DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        foreach (var item in obj)
                        {
                            var itemdb = NDB.Queryable<TBL_QM_ASSAY_LOG>().Where(x => x.CID == item.log.CID).First();
                            if (itemdb == null)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "提交的任务中已有任务不存在！请刷新后重新查看化验任务！";
                                return rst;
                            }
                            foreach (var logItem in item.logItems)
                            {
                                if (logItem.CIS_CHECK_RESULT == "Y")
                                {
                                    decimal value = 0;
                                    if (isPorcessCheck)
                                    {
                                        if (decimal.TryParse(logItem.CINPUT_VALUE, out value))
                                        {
                                            if (value < logItem.CSTANDARD_MIN_VALUE || value > logItem.CSTANDARD_MAX_VALUE)
                                            {
                                                logItem.CRESULT = 0;
                                            }
                                            else
                                            {
                                                logItem.CRESULT = 1;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (decimal.TryParse(logItem.CINPUT_VALUE, out value))
                                        {
                                            if (value < logItem.CALARM_MIN_VALUE || value > logItem.CALARM_MAX_VALUE)
                                            {
                                                logItem.CRESULT = 0;
                                            }
                                            else
                                            {
                                                logItem.CRESULT = 1;
                                            }
                                        }
                                    }
                                }
                            }
                            itemdb.CUSER_MODIFIED = user;
                            itemdb.CDATETIME_MODIFIED = dt;
                            itemdb.CTASK_STATUS = 1;//已执行
                            if (obj[0].log.CASSAY_USER == "PC")
                            {
                                //PC端获取当前登录用户
                                itemdb.CASSAY_USER = CurrentUserName;
                            }
                            else
                            {
                                itemdb.CASSAY_USER = item.log.CASSAY_USER;
                            }
                            itemdb.CASSAY_TIME = item.log.CSAMPLE_TIME ?? dt;
                            if (itemdb.CASSAY_TIME.Value.Hour >= 8 && itemdb.CASSAY_TIME.Value.Hour < 20)
                            {
                                itemdb.CSHIFT = "白班";
                            }
                            else
                            {
                                itemdb.CSHIFT = "晚班";
                            }
                            itemdb.CASSAY_STATUS = 5;//已化验
                            itemdb.CCHECK_STATUS = 0;//待审核
                            itemdb.CREMARK = item.log.CREMARK;
                            itemdb.CASSAY_RESULT = 1;//正常
                            itemdb.CIS_OPEN_LINE = item.log.CIS_OPEN_LINE;
                            if (item.logItems.Where(x => x.CRESULT == 0).Any())
                            {
                                itemdb.CASSAY_RESULT = 2;//异常
                            }
                            if (sample != null)
                            {
                                itemdb.CSAMPLE_TIME = sample.CSAMPLE_TIME;
                                itemdb.CSAMPLE_USER = sample.CSAMPLE_USER;
                                itemdb.CSAMPLE_BARCODE = sample.CSAMPLE_BARCODE;
                                itemdb.CSAMPLE_REMARK = sample.CREMARK;
                                sample.CSTATUS = 2;//已化验
                                NDB.Updateable(sample).ExecuteCommand();
                            }
                            var updtemp = NDB.Updateable(itemdb).ExecuteCommand();
                            if (updtemp < 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "任务状态修改失败，操作已回滚，请重新化验！";

                                return rst;
                            }
                            //foreach (var logItem in item.logItems)
                            //{
                            //    //计算补加量
                            //    if (!string.IsNullOrEmpty(logItem.CFORMULA) && logItem.CFORMULA.IndexOf("X") > -1)
                            //    {
                            //        try
                            //        {
                            //            string formula = logItem.CFORMULA.Replace("X", logItem.CINPUT_VALUE);
                            //            logItem.CREPLENISHMENT = Convert.ToDecimal(new DataTable().Compute(formula, null));
                            //        }
                            //        catch (Exception ex)
                            //        {
                            //            logItem.CREPLENISHMENT = null;
                            //        }
                            //    }
                            //}
                            var upditems = NDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(item.logItems)
                                .UpdateColumns(it => new { it.CINPUT_VALUE, it.CRESULT, it.CREPLENISHMENT, it.CSTART_VALUE, it.CEND_VALUE, it.CTITRATION_VALUE, it.CREMARK, it.CRETEST_RESULT }).ExecuteCommand();
                            if (upditems != item.logItems.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "任务项目修改失败，操作已回滚，请重新化验！";

                                return rst;
                            }
                        }
                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = "提交成功！";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 保存超时的化验任务化验数据
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveTimeOut(List<WS_OBJ> obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                #region 数据验证
                if (string.IsNullOrEmpty(obj[0].log.CASSAY_USER))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (string.IsNullOrEmpty(obj[0].log.CMEDICINE_TANK_NO))
                {
                    rst.Success = false;
                    rst.Content = "药水缸编号不能为空，保存失败";
                    return rst;
                }
                TBL_QM_MEDICINE_TANK mt = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(it => it.CMEDICINE_TANK_NO == obj[0].log.CMEDICINE_TANK_NO);
                if (mt == null)
                {
                    rst.Content = $"药水缸编号{obj[0].log.CMEDICINE_TANK_NO}不存在";
                    rst.Success = false;
                    return rst;
                }
                #endregion
                //获取采样记录
                TBL_QM_SAMPLE_LOG sample = null;
                if (!string.IsNullOrEmpty(obj[0].log.CSAMPLE_BARCODE))
                {
                    //取样容器条码
                    sample = await DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().FirstAsync(it => it.CSTATUS == 1 && it.CSAMPLE_BARCODE == obj[0].log.CSAMPLE_BARCODE);
                }
                else
                {
                    sample = await DBProvider.MainDB.Queryable<TBL_QM_SAMPLE_LOG>().Where(it => it.CSTATUS == 1 && it.CMEDICINE_TANK_ID == mt.CID).OrderBy(it => it.CDATETIME_CREATED, OrderByType.Asc).FirstAsync();
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                using (var NDB = DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        foreach (var item in obj)
                        {
                            var itemdb = NDB.Queryable<TBL_QM_ASSAY_LOG>().Where(x => x.CID == item.log.CID).First();
                            if (itemdb == null)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "提交的任务中已有任务不存在！请刷新后重新查看化验任务！";

                                return rst;
                            }
                            itemdb.CUSER_MODIFIED = user;
                            itemdb.CDATETIME_MODIFIED = dt;
                            itemdb.CTASK_STATUS = 2;//超时
                            if (obj[0].log.CASSAY_USER == "PC")
                            {
                                //PC端获取当前登录用户
                                itemdb.CASSAY_USER = CurrentUserName;
                            }
                            else
                            {
                                itemdb.CASSAY_USER = item.log.CASSAY_USER;
                            }
                            itemdb.CASSAY_TIME = dt;
                            if (dt.Hour >= 8 && dt.Hour < 20)
                            {
                                itemdb.CSHIFT = "白班";
                            }
                            else
                            {
                                itemdb.CSHIFT = "晚班";
                            }
                            itemdb.CASSAY_STATUS = 5;//已化验
                            itemdb.CCHECK_STATUS = 0;//待审核
                            itemdb.CREMARK = item.log.CREMARK;
                            itemdb.CASSAY_RESULT = 1;//正常
                            itemdb.CIS_OPEN_LINE = item.log.CIS_OPEN_LINE;
                            if (item.logItems.Where(x => x.CRESULT == 0).Any())
                            {
                                itemdb.CASSAY_RESULT = 2;//异常
                            }
                            if (sample != null)
                            {
                                itemdb.CSAMPLE_TIME = sample.CSAMPLE_TIME;
                                itemdb.CSAMPLE_USER = sample.CSAMPLE_USER;
                                itemdb.CSAMPLE_BARCODE = sample.CSAMPLE_BARCODE;
                                itemdb.CSAMPLE_REMARK = sample.CREMARK;
                                sample.CSTATUS = 2;//已化验
                                NDB.Updateable(sample).ExecuteCommand();
                            }
                            var updtemp = NDB.Updateable(itemdb).ExecuteCommand();
                            if (updtemp < 1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "任务状态修改失败，操作已回滚，请重新化验！";

                                return rst;
                            }
                            //foreach (var logItem in item.logItems)
                            //{
                            //    //计算补加量
                            //    if (!string.IsNullOrEmpty(logItem.CFORMULA) && logItem.CFORMULA.IndexOf("X") > -1)
                            //    {
                            //        try
                            //        {
                            //            string formula = logItem.CFORMULA.Replace("X", logItem.CINPUT_VALUE);
                            //            logItem.CREPLENISHMENT = Convert.ToDecimal(new DataTable().Compute(formula, null));
                            //        }
                            //        catch (Exception ex)
                            //        {
                            //            logItem.CREPLENISHMENT = null;
                            //        }
                            //    }
                            //}

                            
                            var upditems = NDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(item.logItems)
                                .UpdateColumns(it => new { it.CINPUT_VALUE, it.CRESULT, it.CREPLENISHMENT, it.CSTART_VALUE, it.CEND_VALUE, it.CTITRATION_VALUE }).ExecuteCommand();
                            if (upditems != item.logItems.Count)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "任务项目修改失败，操作已回滚，请重新化验！";

                                return rst;
                            }
                        }
                        NDB.CommitTran();
                        rst.Success = true;
                        rst.Content = "提交成功！";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新工艺维护信息
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveProcessInfo(PROCESS_INFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                TBL_QM_ASSAY_LOG_ITEM model = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().FirstAsync(it => it.CID == obj.CID);
                if (model == null)
                {
                    rst.Content = $"CID{obj.CID}不存在";
                    rst.Success = false;
                    return rst;
                }
                model.CPROCESS_INFO = obj.CPROCESS_INFO;
                model.CCORRECTIVE_ACTION = obj.CCORRECTIVE_ACTION;
                int add = await DBProvider.MainDB.Updateable<TBL_QM_ASSAY_LOG_ITEM>(model).UpdateColumns(it => new { it.CPROCESS_INFO, it.CCORRECTIVE_ACTION }).ExecuteCommandAsync();
                if (add != 1)
                {
                    rst.Content = $"保存失败";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = $"保存成功";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 手工创建复检任务
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddRecheck(List<TBL_QM_ASSAY_LOG> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                if (list == null || list.Count == 0)
                {
                    rst.Content = "请先勾选需要创建的记录";
                    rst.Success = false;
                    return rst;
                }
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                List<TBL_QM_ASSAY_LOG> listAdd = new List<TBL_QM_ASSAY_LOG>();
                List<TBL_QM_ASSAY_LOG_ITEM> listItem = new List<TBL_QM_ASSAY_LOG_ITEM>();
                foreach (var obj in list)
                {
                    TBL_QM_ASSAY_LOG model = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG>().FirstAsync(a => a.CID == obj.CID);
                    if (model == null)
                    {
                        rst.Content = $"化验Id{obj.CID}查询失败";
                        rst.Success = false;
                        return rst;
                    }
                    if (model.CASSAY_STATUS != 5)
                    {
                        rst.Content = $"化验Id{obj.CID}未化验，不能创建任务，请重新选择";
                        rst.Success = false;
                        return rst;
                    }
                    //创建复检任务
                    TBL_QM_ASSAY_LOG itemdb = new TBL_QM_ASSAY_LOG();
                    itemdb.CUSER_CREATED = user;
                    itemdb.CDATETIME_CREATED = dt;
                    itemdb.CTASK_NO = itemdb.CID.ToString();
                    itemdb.CTASK_TYPE = 2;//手动任务
                    itemdb.CTASK_TAG = model.CTASK_TAG;
                    itemdb.CWC_ID = model.CWC_ID;
                    itemdb.CMEDICINE_TANK_ID = model.CMEDICINE_TANK_ID;
                    itemdb.CTASK_STAND_TIME_S = model.CTASK_STAND_TIME_S;
                    itemdb.CTASK_STAND_TIME_E = model.CTASK_STAND_TIME_E;
                    itemdb.CBASE_TASK_NO = model.CTASK_NO;
                    itemdb.CTASK_STATUS = 0;//待执行
                    itemdb.CASSAY_STATUS = 4;//复检待化验
                    itemdb.CCHECK_STATUS = 0;//待审核
                    itemdb.CREMARK = "";
                    itemdb.CTEMPLATE_ID = model.CTEMPLATE_ID;//模板id
                    listAdd.Add(itemdb);
                    List<TBL_QM_ASSAY_LOG_ITEM> items = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG_ITEM>().Where(a => a.CASSAY_LOG_ID == obj.CID).ToListAsync();
                    foreach (var item in items)
                    {
                        item.CID = YitIdHelper.NextId();
                        item.CASSAY_LOG_ID = itemdb.CID;
                        item.CINPUT_VALUE = "";
                        item.CRESULT = 0;
                        item.CREPLENISHMENT = "0";
                        item.CSTART_VALUE = "";
                        item.CEND_VALUE = "";
                        item.CPROCESS_INFO = "";
                        item.CRETEST_RESULT = null;
                        item.CRETEST_VALUE = null;
                        item.CRETEST_USER = null;
                        item.CRETEST_TIME = null;
                        listItem.Add(item);
                    }
                }
                using (var NDB = DBProvider.MainDB)
                {
                    NDB.BeginTran();
                    try
                    {
                        int intAdd = NDB.Insertable<TBL_QM_ASSAY_LOG>(listAdd).ExecuteCommand();
                        if (intAdd != listAdd.Count)
                        {
                            rst.Content = "复检任务主表新增失败，操作已回滚";
                            rst.Success = false;
                            NDB.RollbackTran();
                            return rst;
                        }
                        int intAddItem = NDB.Insertable<TBL_QM_ASSAY_LOG_ITEM>(listItem).ExecuteCommand();
                        if (intAddItem != listItem.Count)
                        {
                            rst.Content = "复检任务项目表新增失败，操作已回滚";
                            rst.Success = false;
                            NDB.RollbackTran();
                            return rst;
                        }
                        rst.Content = $"成功创建{intAdd}条复检任务";
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                    NDB.CommitTran();
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }

            return rst;
        }
    }
}
