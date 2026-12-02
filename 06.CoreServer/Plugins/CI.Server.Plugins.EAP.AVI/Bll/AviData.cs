using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Helpers;
using Microsoft.Extensions.Logging;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using System.Data;
using System.Text;

namespace CI.Server.Plugins.EAP.AVI.Bll
{
    /// <summary>
    /// Avi数据处理
    /// </summary>

    public class AviData
    {
        private SqlSugarClient _db;
        private SqlSugarClient _eapDb;
        private ILogger _logger;

        public AviData(SqlSugarClient db, SqlSugarClient eapDb, ILogger logger)
        {
            _db = db;
            _eapDb = eapDb;
            _logger = logger;
        }

        /// <summary>
        /// 保存AVI状态数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SaveStatusData(TBL_EAP_STATUS model)
        {
            _logger.LogInformation($"SaveStatusData参数：{JsonConvert.SerializeObject(model)}");

            if (string.IsNullOrEmpty(model.CMACHINE_CODE))
            {
                throw new Exception("设备编码不能为空");
            }
            if (string.IsNullOrEmpty(model.CSTATUS))
            {
                throw new Exception("设备状态不能为空");
            }

            if (string.IsNullOrEmpty(model.CUSER_CREATED))
            {
                throw new Exception("操作员不能为空");
            }

            //往log表插入记录
            TBL_EAP_LOG log = new TBL_EAP_LOG();
            //log.CDEVICE_ID = deiveId;
            log.CPRE_MACHINE_TIME = DateTime.Now;//采集的上一设备时间
            log.CMACHINE_TIME = DateTime.Now;
            log.CMACHINE_NAME = model.CMACHINE_CODE;
            log.CMACHINE_USER = model.CUSER_CREATED;
            if (model.CSTATUS.ToString().Trim() == "运行")
            {
                log.CSTATUS = "WORK";
            }
            else if (model.CSTATUS.ToString().Trim() == "报警")
            {
                log.CSTATUS = "ALAM";
            }
            else if (model.CSTATUS.ToString().Trim() == "待机")
            {
                log.CSTATUS = "WAIT";
            }
            else if (model.CSTATUS.ToString().Trim() == "离线")
            {
                log.CSTATUS = "OFFLINE";
            }
            else
            {
                log.CSTATUS = model.CSTATUS;
            }
            log.CREAL_STATUS = log.CSTATUS;
            log.CITEM_NO = model.CITEM_NO;
            log.CVERSION = model.CVERSION;
            log.CMO_ID = "";
            log.CREMARK = "AVI设备";

            await _eapDb.Insertable<TBL_EAP_LOG>(log).ExecuteCommandAsync();
            return true;
        }

        /// <summary>
        /// 保存AVI报警数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SaveAlarmData(TBL_EAP_AVI_ALARM model)
        {
            _logger.LogInformation($"SaveAlarmData参数：{JsonConvert.SerializeObject(model)}");
            if (string.IsNullOrEmpty(model.CMACHINE_CODE))
            {
                throw new Exception("设备编码不能为空");
            }
            if (string.IsNullOrEmpty(model.CERROR_NO))
            {
                throw new Exception("错误代码不能为空");
            }
            //if (string.IsNullOrEmpty(model.CORDER_NO))
            //{
            //    throw new Exception("工单不能为空");
            //}


            await _db.Insertable<TBL_EAP_AVI_ALARM>(model).ExecuteCommandAsync();
            return true;
        }



        /// <summary>
        /// 保存AVI检测数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SaveAVIData(TBL_EAP_AVI_DATA model)
        {
            _logger.LogInformation($"SaveAVIData参数：{JsonConvert.SerializeObject(model)}");

            // 保存日志(临时用)
            //SaveAPILog(model, "AVI");

            if (string.IsNullOrEmpty(model.CMACHINE_CODE))
            {
                throw new Exception("设备编码不能为空");
            }
            if (string.IsNullOrEmpty(model.CLOT_NO))
            {
                throw new Exception("批次号不能为空");
            }
            if (string.IsNullOrEmpty(model.CPRINT_CODE))
            {
                throw new Exception("喷印码不能为空");

            }
            int type = 1;
            if (model.CDATA_TYPE.IndexOf("点检") > -1)
            {
                type = 2;
            }
            //model.CTOTAL_QTY = model.CTOTAL_QTY_A + model.CTOTAL_QTY_B;//缺陷总数                
            if (model.CRESULT_A.Trim() == "合格" && model.CRESULT_B.Trim() == "合格")
            {
                model.CRESULT = "合格";//检测结果
            }
            else
            {
                model.CRESULT = "不良";
            }
            //model.CTEST_TIME = DateTime.Now;//AVI上传时间
            //model.CTEST_TIME = mo

            if (model.CTEST_TIME == null)
            {
                model.CTEST_TIME = model.CTEST_START_TIME == null ? DateTime.Now : model.CTEST_START_TIME;
            }

            if (((DateTime)model.CTEST_TIME).Year == 1970)
            {
                model.CTEST_TIME = DateTime.Now;
            }

            if (model.CTEST_START_TIME == null)
            {
                model.CTEST_START_TIME = DateTime.Now;
            }

            if (((DateTime)model.CTEST_START_TIME).Year == 1970)
            {
                model.CTEST_START_TIME = DateTime.Now;
            }


            model.CUSER_MODIFIED = "";
            model.CTOTAL_QTY = model.CTOTAL_QTY_A + model.CTOTAL_QTY_B;
            model.CAVI_START_TIME = model.CTEST_START_TIME;
            model.CAVI_END_TIME = model.CTEST_END_TIME;
            model.CAVI_TIME_A = model.CTEST_TIME_A;
            model.CAVI_TIME_B = model.CTEST_TIME_B;
            int index = 0;

            StringBuilder sb = new StringBuilder();
            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;

            sDate = DateTime.Now;
            if (type == 2)
            {
                //点检
                index = await _db.Insertable<TBL_EAP_AVI_TESTDATA>(model).ExecuteCommandAsync();
            }
            else
            {
                //生产
                index = await _db.Insertable<TBL_EAP_AVI_DATA>(model).ExecuteCommandAsync();
            }

            eDate = DateTime.Now;
            TimeSpan tp = eDate - sDate;
            sb.Append($"保存avi记录执行时长：{tp.TotalSeconds}");

            if (index == 0)
            {
                throw new Exception("插入数据失败");
            }

            if (model.DefectsA != null && model.DefectsA.Count > 0)
            {
                List<TBL_EAP_AVI_DEFECTS_TESTDATA> testDataA = new List<TBL_EAP_AVI_DEFECTS_TESTDATA>();
                foreach (var item in model.DefectsA)
                {
                    item.CAVI_DATA_ID = model.CID;
                    item.CLAYER = "A";
                    item.CUSER_CREATED = model.CUSER_CREATED;
                    item.CMACHINE_CODE = model.CMACHINE_CODE;
                    item.CTEST_TIME = model.CTEST_TIME;

                    if (type == 2)
                    {
                        TBL_EAP_AVI_DEFECTS_TESTDATA test = new TBL_EAP_AVI_DEFECTS_TESTDATA();
                        test.CAVI_DATA_ID = (long)item.CAVI_DATA_ID;
                        test.COORDINATE = item.COORDINATE;
                        test.CPOSITION = item.CPOSITION;
                        test.CNG_NO = item.CNG_NO;
                        test.CNG_CONTENT = item.CNG_CONTENT;
                        test.CIS_FLAG = item.CIS_FLAG;
                        test.CDEFECT_TYPE = item.CDEFECT_TYPE;
                        test.CDEFECT_NO = item.CDEFECT_NO;
                        test.CIMG_PATH = item.CIMG_PATH;
                        test.CLAYER = item.CLAYER;
                        test.CUSER_CREATED = item.CUSER_CREATED;
                        test.CMACHINE_CODE = model.CMACHINE_CODE;
                        test.CTEST_TIME = model.CTEST_TIME;
                        testDataA.Add(test);
                    }
                }
                sDate = DateTime.Now;
                if (type == 2)
                {
                    //点检
                    await _db.Insertable<TBL_EAP_AVI_DEFECTS_TESTDATA>(testDataA).ExecuteCommandAsync();
                }
                else
                {
                    //生产
                    await _db.Insertable<TBL_EAP_AVI_DEFECTS_DATA>(model.DefectsA).ExecuteCommandAsync();
                }

                eDate = DateTime.Now;
                tp = eDate - sDate;
                sb.Append($"保存avi-defects(A面)记录执行时长：{tp.TotalSeconds}");
            }



            if (model.DefectsB != null && model.DefectsB.Count > 0)
            {

                List<TBL_EAP_AVI_DEFECTS_TESTDATA> testDataB = new List<TBL_EAP_AVI_DEFECTS_TESTDATA>();
                foreach (var item in model.DefectsB)
                {
                    item.CAVI_DATA_ID = model.CID;
                    item.CLAYER = "B";
                    item.CUSER_CREATED = model.CUSER_CREATED;

                    item.CMACHINE_CODE = model.CMACHINE_CODE;
                    item.CTEST_TIME = model.CTEST_TIME;
                    item.CPIC_IS_UPLOAD = 1;
                    if (type == 2)
                    {
                        TBL_EAP_AVI_DEFECTS_TESTDATA test = new TBL_EAP_AVI_DEFECTS_TESTDATA();
                        test.CAVI_DATA_ID = item.CAVI_DATA_ID;
                        test.COORDINATE = item.COORDINATE;
                        test.CPOSITION = item.CPOSITION;
                        test.CNG_NO = item.CNG_NO;
                        test.CNG_CONTENT = item.CNG_CONTENT;
                        test.CIS_FLAG = item.CIS_FLAG;
                        test.CDEFECT_TYPE = item.CDEFECT_TYPE;
                        test.CDEFECT_NO = item.CDEFECT_NO;
                        test.CIMG_PATH = item.CIMG_PATH;
                        test.CLAYER = item.CLAYER;
                        test.CUSER_CREATED = item.CUSER_CREATED;

                        test.CMACHINE_CODE = model.CMACHINE_CODE;
                        test.CTEST_TIME = model.CTEST_TIME;
                        testDataB.Add(test);
                    }
                }
                sDate = DateTime.Now;

                if (type == 2)
                {
                    //点检
                    await _db.Insertable<TBL_EAP_AVI_DEFECTS_TESTDATA>(testDataB).ExecuteCommandAsync();
                }
                else
                {
                    //生产
                    await _db.Insertable<TBL_EAP_AVI_DEFECTS_DATA>(model.DefectsB).ExecuteCommandAsync();
                }

                eDate = DateTime.Now;
                tp = eDate - sDate;
                sb.Append($"保存avi-defects(B面)记录执行时长：{tp.TotalSeconds}");
            }
            _logger.LogError($"SaveAviData接口Sql执行：{sb.ToString()}");

            return true;
        }

        /// <summary>
        /// 保存VRS检测数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public void SaveVRSData(TBL_EAP_AVI_DATA model)
        {
            _logger.LogInformation($"SaveVRSData参数：{JsonConvert.SerializeObject(model)}");

            if (string.IsNullOrEmpty(model.CMACHINE_CODE))
            {
                throw new Exception("VRS设备编码不能为空");

            }
            if (string.IsNullOrEmpty(model.CLOT_NO))
            {
                throw new Exception("批次号不能为空");
            }
            if (string.IsNullOrEmpty(model.CPRINT_CODE))
            {
                throw new Exception("喷印码不能为空");
            }

            // 异步执行
            System.Threading.Tasks.Task.Run(() => SaveVRSDataTask(model));

        }

        private void SaveVRSDataTask(TBL_EAP_AVI_DATA model)
        {

            StringBuilder sb = new StringBuilder();
            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;
            try
            {
                //this.Context.Begin("");

                // 保存日志(临时用)
                sDate = DateTime.Now;
                SaveAPILog(model, "VRS");
                eDate = DateTime.Now;
                TimeSpan tp = eDate - sDate;
                sb.Append($"SaveAPILog执行时长：{tp.TotalSeconds}");

                //if (string.IsNullOrEmpty(model.CMACHINE_CODE_AVI))
                //{
                //    functionResult.Success = false;
                //    functionResult.Content = "保存失败，AVI设备编码不能为空";
                //    return functionResult;
                //}

                DateTime dt = DateTime.Now;
                string user = model.CUSER_CREATED;

                string sql = "";
                List<string> sqlList = new List<string>();

                int qtyA = 0, qtyB = 0;
                sDate = DateTime.Now;
                //通过AVI设备编码+批次号+喷印码+产品型号，获取AVI检测数据
                //TBL_EAP_AVI_DATA AVIDATA = Context.GetDB().Queryable<TBL_EAP_AVI_DATA>()
                //    .Where(it => //it.CMACHINE_CODE == model.CMACHINE_CODE_AVI &&
                //    it.CLOT_NO == model.CLOT_NO
                //    && it.CPRINT_CODE == model.CPRINT_CODE
                //    && it.CITEM_NO == model.CITEM_NO).First();

                sql = $@"select * from TBL_EAP_AVI_DATA where CLOT_NO='{model.CLOT_NO}' and CPRINT_CODE='{model.CPRINT_CODE}' and CITEM_NO='{model.CITEM_NO}'";

                TBL_EAP_AVI_DATA AVIDATA = _db.Ado.SqlQuery<TBL_EAP_AVI_DATA>(sql).FirstOrDefault();

                eDate = DateTime.Now;
                tp = eDate - sDate;
                sb.Append($"查询avi记录执行时长：{tp.TotalSeconds}");

                if (AVIDATA == null)
                {
                    throw new Exception($"ITEM_NO:{model.CITEM_NO},CLOT_NO:{model.CLOT_NO},CPRINT_CODE:{model.CPRINT_CODE}不存在");
                }

                string img = "";


                sDate = DateTime.Now;
                List<TBL_EAP_AVI_DEFECTS_DATA> defects = null;

                // defects = Context.GetDB().Queryable<TBL_EAP_AVI_DEFECTS_DATA>().Where(p => p.CAVI_DATA_ID == AVIDATA.CID).ToList();
                //指定参数类型和长度
                sql = "select * from TBL_EAP_AVI_DEFECTS_DATA where CAVI_DATA_ID=@aviId";
                defects = _db.Ado.SqlQuery<TBL_EAP_AVI_DEFECTS_DATA>(sql,
                    new SugarParameter("@aviId", AVIDATA.CID, System.Data.DbType.Int64, System.Data.ParameterDirection.Input, 50)
                    );

                eDate = DateTime.Now;
                tp = eDate - sDate;
                sb.Append($"查询avi_defect记录执行时长：{tp.TotalSeconds}");

                qtyA = 0;
                qtyB = 0;

                AVIDATA.CRESULT_A_VRS = model.CRESULT_A;//A面检修结果
                AVIDATA.CRESULT_B_VRS = model.CRESULT_B;//B面检修结果
                AVIDATA.CVRS_START_TIME = model.CTEST_START_TIME;//检修开始时间
                AVIDATA.CVRS_END_TIME = model.CTEST_END_TIME;//检修结束时间
                AVIDATA.CVRS_TIME_A = model.CTEST_TIME_A;//A面检修用时
                AVIDATA.CVRS_TIME_B = model.CTEST_TIME_B;//B面检修用时
                AVIDATA.CUSER_MODIFIED = user;//VRS检修人
                AVIDATA.CDATETIME_MODIFIED = dt;//VRS检修时间
                AVIDATA.CMACHINE_CODE_VRS = model.CMACHINE_CODE;

                if (model.DefectsA != null && model.DefectsA.Count > 0)
                {
                    foreach (var item in model.DefectsA)
                    {
                        img = GetImgName(model.CITEM_NO, item.CIMG_PATH);
                        var checkItem = defects.Find(p => p.CIMG_PATH.EndsWith(img));

                        if (checkItem == null)
                        {
                            continue;
                        }

                        if (item.CIS_FLAG == 1)
                        {
                            qtyA += 1;
                        }

                        sql = $"update TBL_EAP_AVI_DEFECTS_DATA set CIS_FLAG = {item.CIS_FLAG},CDEFECT_TYPE='{item.CDEFECT_TYPE}',CDATETIME_MODIFIED='{dt.ToString("yyyy-MM-dd HH:mm:ss")}',CUSER_MODIFIED='{user}',cposition='{item.CPOSITION}'"
                            + $" where CID={checkItem.CID}";

                        //sql = $"update TBL_EAP_AVI_DEFECTS_DATA set CIS_FLAG = {item.CIS_FLAG},CDEFECT_TYPE='{item.CDEFECT_TYPE}',CDATETIME_MODIFIED='{dt.ToString("yyyy-MM-dd HH:mm:ss")}',CUSER_MODIFIED='{user}'"
                        //    + $" where CAVI_DATA_ID='{AVIDATA.CID}' and CDEFECT_NO='{item.CDEFECT_NO}' and CLAYER = 'A'";

                        //Context.GetDB().Updateable<TBL_EAP_AVI_DEFECTS_DATA>()
                        //   .UpdateColumns(it => new TBL_EAP_AVI_DEFECTS_DATA()
                        //   {
                        //       CIS_FLAG = item.CIS_FLAG,
                        //       CDEFECT_TYPE = item.CDEFECT_TYPE,
                        //       CDATETIME_MODIFIED= dt,
                        //       CUSER_MODIFIED= user
                        //   })
                        //   .Where(it => it.CAVI_DATA_ID == AVIDATA.CID && it.CDEFECT_NO == item.CDEFECT_NO && it.CLAYER == "A")
                        //   .ExecuteCommand();
                        sqlList.Add(sql);
                    }
                }
                if (model.DefectsB != null && model.DefectsB.Count > 0)
                {

                    foreach (var item in model.DefectsB)
                    {
                        img = GetImgName(model.CITEM_NO, item.CIMG_PATH);
                        var checkItem = defects.Find(p => p.CIMG_PATH.EndsWith(img));
                        if (checkItem == null)
                        {
                            continue;
                        }

                        if (item.CIS_FLAG == 1)
                        {
                            qtyB += 1;
                        }

                        sql = $"update TBL_EAP_AVI_DEFECTS_DATA set CIS_FLAG = {item.CIS_FLAG},CDEFECT_TYPE='{item.CDEFECT_TYPE}',CDATETIME_MODIFIED='{dt.ToString("yyyy-MM-dd HH:mm:ss")}',CUSER_MODIFIED='{user}',cposition='{item.CPOSITION}'"
                            + $" where CID={checkItem.CID}";

                        //Context.GetDB().Updateable<TBL_EAP_AVI_DEFECTS_DATA>()
                        //    .UpdateColumns(it => new TBL_EAP_AVI_DEFECTS_DATA()
                        //    {
                        //        CIS_FLAG = item.CIS_FLAG,
                        //        CDEFECT_TYPE = item.CDEFECT_TYPE,
                        //        CDATETIME_MODIFIED= dt,
                        //        CUSER_MODIFIED= user
                        //    })
                        //    .Where(it => it.CAVI_DATA_ID == AVIDATA.CID && it.CDEFECT_NO == item.CDEFECT_NO && it.CLAYER == "B")
                        //    .ExecuteCommand();

                        //sql = $"update TBL_EAP_AVI_DEFECTS_DATA set CIS_FLAG = {item.CIS_FLAG},CDEFECT_TYPE='{item.CDEFECT_TYPE}',CDATETIME_MODIFIED='{dt.ToString("yyyy-MM-dd HH:mm:ss")}',CUSER_MODIFIED='{user}'"
                        //   + $" where CAVI_DATA_ID='{AVIDATA.CID}' and CDEFECT_NO='{item.CDEFECT_NO}' and CLAYER = 'B'";

                        sqlList.Add(sql);
                    }
                }

                AVIDATA.CQTY_A = qtyA;//A面真点数
                AVIDATA.CQTY_B = qtyB;//B面真点数
                AVIDATA.CQTY = qtyA + qtyB;//真点数

                sDate = DateTime.Now;
                //更新数据
                sql = $@"update TBL_EAP_AVI_DATA set CRESULT_A_VRS='{model.CRESULT_A}'
                    ,CRESULT_B_VRS='{model.CRESULT_B}'
                     ,CVRS_START_TIME='{((DateTime)model.CTEST_START_TIME).ToString("yyyy-MM-dd HH:mm:ss")}'
                     ,CVRS_END_TIME='{((DateTime)model.CTEST_END_TIME).ToString("yyyy-MM-dd HH:mm:ss")}'
                     ,CVRS_TIME_A='{model.CVRS_TIME_A}'
                     ,CVRS_TIME_B='{model.CVRS_TIME_B}'
                     ,CUSER_MODIFIED='{user}'
                     ,CDATETIME_MODIFIED='{dt.ToString("yyyy-MM-dd HH:mm:ss")}'
                     ,CMACHINE_CODE_VRS ='{model.CMACHINE_CODE}'
                     ,CQTY_A={qtyA}
                     ,CQTY_B={qtyB}
                     ,CQTY={qtyA + qtyB}
                    where cid={AVIDATA.CID}
                    ";
                int index = _db.Ado.ExecuteCommand(sql);
                //int index = Context.GetDB().Updateable<TBL_EAP_AVI_DATA>(AVIDATA).ExecuteCommand();

                eDate = DateTime.Now;
                tp = eDate - sDate;
                sb.Append($"更新avi数据执行时长：{tp.TotalSeconds}");

                if (index == 0)
                {
                    throw new Exception($"vrs更新avi失败：{sql}");
                }

                if (sqlList.Count > 0)
                {
                    sDate = DateTime.Now;

                    sql = string.Join(";", sqlList);
                    _db.Ado.ExecuteCommand(sql);

                    eDate = DateTime.Now;
                    tp = eDate - sDate;
                    sb.Append($"更新vrs数据执行时长：{tp.TotalSeconds}");
                }
                // this.Context.End("", true);

            }
            catch (Exception ex)
            {
                _logger.LogError("SaveVRSData接口异常：" + ex.Message);
                _logger.LogError("SaveVRSData接口异常：" + ex.StackTrace);
            }

            _logger.LogError("SaveVRSData接口sql执行：" + sb.ToString());

        }

        private string GetImgName(string itemNo, string imgPath)
        {
            if (string.IsNullOrEmpty(imgPath))
            {
                return "empty";
            }
            int index = imgPath.IndexOf(itemNo);
            if (index < 0)
                return "empty";

            return imgPath.Substring(index);
        }
        private void SaveAPILog(TBL_EAP_AVI_DATA model, string kind)
        {
            string paraData = JSONHelper.SerializeJSON<TBL_EAP_AVI_DATA>(model);

            string sql = $"insert into TBL_MD_SERVICES_LOG_AVI(CID,cnode,ccontent,cuser_created,CITEM_NO,CLOT_NO,CBARCODE,CPRINT_CODE) values({model.CID},'{kind}','{paraData}','{model.CMACHINE_CODE}','{model.CITEM_NO}','{model.CLOT_NO}','{model.CBARCODE}','{model.CPRINT_CODE}')";
            _db.Ado.ExecuteCommand(sql);

        }

        public async Task<DataTable> GetUnploadPictures(string machineNo)
        {
            string sql = @"select top 100 b.cid,b.CMACHINE_CODE,b.CIMG_PATH,b.CDATETIME_CREATED from 
                        TBL_EAP_AVI_DEFECTS_DATA b(nolock) where b.CPIC_IS_UPLOAD = 0 ";
            if (!string.IsNullOrEmpty(machineNo))
            {
                sql += $" and b.CMACHINE_CODE='{machineNo}'";
            }

            sql += " order by b.CID desc";

            DataTable dt = await _db.Ado.GetDataTableAsync(sql);
            return dt;
        }

        public async Task<DataTable> GetUnploadPicturesByDate(string machineNo, string date)
        {
            string nextDate = DateTime.Parse(date).AddDays(1).ToString("yyyy-MM-dd");
            string sql = $@"select top 1000 b.cid,a.CMACHINE_CODE,b.CIMG_PATH,b.CDATETIME_CREATED from TBL_EAP_AVI_DATA_2023 a 
                        join TBL_EAP_AVI_DEFECTS_DATA_2023 b on a.cid=b.CAVI_DATA_ID 
                        where b.CDATETIME_CREATED>='{date}' and b.CDATETIME_CREATED<'{nextDate}'";
            if (!string.IsNullOrEmpty(machineNo))
            {
                sql += $" and a.CMACHINE_CODE='{machineNo}'";
            }

            sql += " and a.clot_no='230814_01_015'  and b.CPIC_IS_UPLOAD != 0 ";

            // sql += " order by b.CDATETIME_CREATED desc";
            DataTable dt = await _db.Ado.GetDataTableAsync(sql);
            return dt;
        }


        public async Task<DataTable> GetUploadedPictures(string machineNo)
        {
            string tableName = $"TBL_EAP_AVI_DEFECTS_DATA_{DateTime.Today.AddMonths(-6).ToString("yyyy")}";
            string sql = $@"select top 1000 b.cid,a.CMACHINE_CODE,b.CIMG_PATH from TBL_EAP_AVI_DATA_2023 a 
                        join {tableName} b on a.cid=b.CAVI_DATA_ID 
                        where b.CPIC_IS_UPLOAD = 1	and b.CDATETIME_CREATED<dateadd(month,-3,GETDATE())";
            if (!string.IsNullOrEmpty(machineNo))
            {
                sql += $" and a.CMACHINE_CODE='{machineNo}'";
            }

            //sql += " order by b.CDATETIME_CREATED desc";
            DataTable dt = await _db.Ado.GetDataTableAsync(sql);
            return dt;
        }

        public async Task<DataTable> GetAllAviMachines()
        {
            string sql = "SELECT CDEVICE_NO,cip FROM TBL_EAP_DEVICE where cdevice_no like '%AVI%' order by CDEVICE_NO";

            DataTable dt = await _db.Ado.GetDataTableAsync(sql);
            return dt;
        }

        public async Task<bool> SaveUploadPicture(List<PictureDto> pictList)
        {
            string sql = "", execSql = "";
            List<string> sqlList = new List<string>();
            foreach (var item in pictList)
            {
                sql = $"update TBL_EAP_AVI_DEFECTS_DATA set CPIC_IS_UPLOAD={item.SaveFlag},CPIC_UPLOAD_DATE=getdate(),CIMG_PATH='{item.FileName}' where cid={item.CID}";
                sqlList.Add(sql);

                if (sqlList.Count == 500)
                {
                    execSql = string.Join(";", sqlList);
                    await _db.Ado.ExecuteCommandAsync(execSql);
                    sqlList.Clear();
                }
            }

            if (sqlList.Count > 0)
            {
                execSql = string.Join(";", sqlList);
                await _db.Ado.ExecuteCommandAsync(execSql);
                sqlList.Clear();
            }

            return true;
        }


        public async Task<bool> SaveUploadPictureByYear(List<PictureDto> pictList, string year)
        {
            string sql = "";
            string execSql = "";

            //Context.SystemLog.WriteError($"SaveUploadPicture 参数:{JSONHelper.SerializeJSON<List<PictureDto>>(pictList)}");


            List<string> sqlList = new List<string>();
            foreach (var item in pictList)
            {
                sql = $"update TBL_EAP_AVI_DEFECTS_DATA{year} set CPIC_IS_UPLOAD={item.SaveFlag},CPIC_UPLOAD_DATE=getdate(),CIMG_PATH='{item.FileName}' where cid='{item.CID}'";
                sqlList.Add(sql);

                if (sqlList.Count == 100)
                {
                    execSql = string.Join(";", sqlList);
                    await _db.Ado.ExecuteCommandAsync(execSql);
                    sqlList.Clear();
                }
            }

            if (sqlList.Count > 0)
            {
                execSql = string.Join(";", sqlList);
                await _db.Ado.ExecuteCommandAsync(execSql);
                sqlList.Clear();
            }

            return true;
        }

        public async Task<bool> DeleteUploadPicture(List<PictureDto> pictList)
        {
            string sql = "";
            string execSql = "";

            //Context.SystemLog.WriteError($"DeleteUploadPicture 参数:{JSONHelper.SerializeJSON<List<PictureDto>>(pictList)}");
            string tableName = $"TBL_EAP_AVI_DEFECTS_DATA_{DateTime.Today.AddMonths(-6).ToString("yyyy")}";
            List<string> sqlList = new List<string>();
            foreach (var item in pictList.Where(p => p.SaveFlag == 99))
            {
                sql = $"update {tableName} set CPIC_IS_UPLOAD=99,CPIC_UPLOAD_DATE=getdate() where cid='{item.CID}'";
                sqlList.Add(sql);

                if (sqlList.Count == 100)
                {
                    execSql = string.Join(";", sqlList);
                    await _db.Ado.ExecuteCommandAsync(execSql);
                    sqlList.Clear();
                }
            }

            if (sqlList.Count > 0)
            {
                execSql = string.Join(";", sqlList);
                await _db.Ado.ExecuteCommandAsync(execSql);
                sqlList.Clear();
            }

            return true;
        }


        public async Task<int> SaveVRSDataHanding()
        {

            string sql = @"select top 1000 a.ccontent from TBL_MD_SERVICES_LOG_AVI a join TBL_EAP_AVI_DATA b
on a.clot_no = b.clot_no and a.CPRINT_CODE = b.CPRINT_CODE and a.citem_no = b.CITEM_NO
 where CMACHINE_CODE_VRS is null order by b.CDATETIME_CREATED desc";
            DataTable dt = _db.Ado.GetDataTable(sql);

            int saveCount = 0;
            foreach (DataRow dr in dt.Rows)
            {
                var model = JSONHelper.DeserializeJSON<TBL_EAP_AVI_DATA>(dr[0].ToString());
                SaveVRSData(model);
                saveCount++;
            }
            return saveCount;
        }

        public void ExecuteSql(List<string> sqlList)
        {
            _db.Ado.ExecuteCommand(string.Join(";", sqlList));
        }

    }
}
