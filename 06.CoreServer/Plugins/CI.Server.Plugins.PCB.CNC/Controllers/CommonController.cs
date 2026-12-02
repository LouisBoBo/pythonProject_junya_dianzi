using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.PCB.CNC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using System.Net;
using System.Text;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 公共服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class CommonController : BaseRepository<TBL_EAP_DRILL_FILE>
    {
        public CommonController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取数据字典
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDictionaryDatas(string parent)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                .Where(a => a.CPARENT == parent)
                .OrderBy(a => a.CSEQ, OrderByType.Asc)
                .Select(a => new
                {
                    a.CDIC_CODE,
                    a.CDIC_NAME
                }).ToListAsync();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取产品档案
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .WhereIF(condition != "", a => ((SqlSugar.SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CITEM_ID = a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_VERSION
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取物料信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMaterialDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM, TBL_BD_ITEM_TYPE>((a, b) => new object[] {
                SqlSugar.JoinType.Left,a.CITEM_TYPE_ID==b.CID})
                .WhereIF(condition != "", a => ((SqlSugar.SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CITEM_ID = a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CREMARK
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取供应商信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSupplierDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_SUPPLIER>()
                .WhereIF(condition != "", a => ((SqlSugar.SqlFunc.IsNull(a.CSUPPLIER_NO, "") + SqlFunc.IsNull(a.CSUPPLIER_SHORT, "") + SqlFunc.IsNull(a.CSUPPLIER_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CSUPPLIER_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CSUPPLIER_ID = a.CID,
                    a.CSUPPLIER_NO,
                    a.CSUPPLIER_SHORT,
                    a.CSUPPLIER_NAME
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取货位条码信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDrillLocationDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LOCATION>()
                .WhereIF(condition != "", a => ((SqlSugar.SqlFunc.IsNull(a.CLOCATION_CODE, "") + SqlFunc.IsNull(a.CLOCATION_NAME, "") + SqlFunc.IsNull(a.CLOCATION_SERIALNUMBER, "")).Contains(condition)))
                .OrderBy(a => a.CLOCATION_CODE, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CLOCATION_ID = a.CID,
                    a.CLOCATION_SERIALNUMBER,
                    a.CLOCATION_CODE,
                    a.CLOCATION_NAME
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取所有工序信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllProcessDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CPROCESS_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    a.CPROCESS_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取钻孔工序信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CPARENT_PROCESS_ID == 3273541183300016)
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CPROCESS_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    a.CPROCESS_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取成型工序
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessCX(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CPARENT_PROCESS_ID == 3273541183300008)
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CPROCESS_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    a.CPROCESS_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取钻孔机锣机
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDeviceDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                decimal dynamicDrillValue = 0;   //夹头动态钻孔机标准值
                var dynamicDrillModel = DBProvider.MainDB.Queryable<TBL_BD_BASE_LINE_VALUE>().Where(a => a.CBASE_LINE_NO == "JTDTZJ").First();
                if (dynamicDrillModel != null)
                {
                    dynamicDrillValue = dynamicDrillModel.CBASE_LINE_VALUE;
                }
                decimal dynamicGongValue = 0;   //夹头动态锣机标准值
                var dynamicGongModel = DBProvider.MainDB.Queryable<TBL_BD_BASE_LINE_VALUE>().Where(a => a.CBASE_LINE_NO == "JTDTLJ").First();
                if (dynamicGongModel != null)
                {
                    dynamicGongValue = dynamicGongModel.CBASE_LINE_VALUE;
                }
                decimal torsionDrillValue = 0;   //夹头扭力钻孔机标准值
                var torsionDrillModel = DBProvider.MainDB.Queryable<TBL_BD_BASE_LINE_VALUE>().Where(a => a.CBASE_LINE_NO == "JTNLZJ").First();
                if (torsionDrillModel != null)
                {
                    torsionDrillValue = torsionDrillModel.CBASE_LINE_VALUE;
                }
                decimal torsionGongValue = 0;   //夹头扭力钻孔机标准值
                var torsionGongModel = DBProvider.MainDB.Queryable<TBL_BD_BASE_LINE_VALUE>().Where(a => a.CBASE_LINE_NO == "JTNLLJ").First();
                if (torsionGongModel != null)
                {
                    torsionGongValue = torsionGongModel.CBASE_LINE_VALUE;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .Where(a => (a.CWC_NAME.Contains("钻孔机") || a.CWC_NAME.Contains("锣机")))
                .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                .OrderBy(a => a.CWC_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME,
                    a.CSOURCE_ID,
                    STANDARDVALUE = SqlFunc.IF(a.CWC_NAME.Contains("锣机")).Return(torsionGongValue)
                                       .ElseIF(a.CWC_NAME.Contains("钻孔机")).Return(torsionDrillValue)
                                       .End("0"),
                    STANDARDVALUE1 = SqlFunc.IF(a.CWC_NAME.Contains("锣机")).Return(dynamicGongValue)
                                       .ElseIF(a.CWC_NAME.Contains("钻孔机")).Return(dynamicDrillValue)
                                       .End("0")
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取设备信息
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetWcInfo(string type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC, CIMOM_EAP_TBL_EAP_STATUS>((a, b, c) =>
                new object[] { JoinType.Inner, a.CPARENT == b.CID, JoinType.Inner, a.CWC_NO == c.CMACHINE_NAME })
                    .Where((a, b, c) => a.CSTATE == "A")
                .WhereIF(type != "", (a, b, c) => b.CWC_NO == type)
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        ///获取钻机设备数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillNo()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC, TBL_EAP_DEVICE>((a, b, c) =>
                new object[] { JoinType.Inner, a.CPARENT == b.CID, JoinType.Left, a.CWC_NO == c.CDEVICE_NO })
                    .Where((a, b, c) => a.CSTATE == "A" && b.CWC_NO == "ZK" && c.CDEVICE_TYPE != "12Z")
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        ///获取钻机设备数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult Get12DrillNo()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC, TBL_EAP_DEVICE>((a, b, c) =>
                new object[] { JoinType.Inner, a.CPARENT == b.CID, JoinType.Inner, a.CWC_NO == c.CDEVICE_NO })
                    .Where((a, b, c) => a.CSTATE == "A" && b.CWC_NO == "ZK" && c.CDEVICE_TYPE == "12Z")
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取所有用户信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetAllUserDatas(string userName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(a => a.CUSER_NAME == userName)
                .Select(a => new
                {
                    a.CUSER_NAME,
                    a.CDISPLAY_NAME
                }).First();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = "用户在系统不存在";
                    return rst;
                }
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取钻机、锣机设备信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetWcDatas(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DateTime dt = DateTime.Now;
                int hour = dt.Hour;
                string shiftNo = "B";
                if (hour > 7 && hour < 20)
                {
                    shiftNo = "A";
                }
                string date = dt.ToString("yyyy-MM-dd");
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC>()
                .Where(a => (a.CWC_NAME.Contains("钻孔机") || a.CWC_NAME.Contains("锣机")))
                .WhereIF(wcNo != "", a => a.CWC_NO == wcNo)
                .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME,
                    CSHIFT_DATE = date,
                    CSHIFT_NO = shiftNo
                }).OrderBy(a => a.CWC_NO).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 模板明细表新增 新增
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddTemperature(Temperature Model)
        {
            FunctionResult rst = new FunctionResult();
            var db = DBProvider.MainDB;

            try
            {
                if (Model.ADDRESSCODE.Equals("A003W17251331058"))
                {
                    Log.LogError($"采集数据：{JsonConvert.SerializeObject(Model)}");
                }

                //Log.LogError($"采集数据：{JsonConvert.SerializeObject(Model)}");


                if (string.IsNullOrEmpty(Model.TIMES))
                {
                    throw new Exception("时间不能为空");
                }

                DateTime date = Convert.ToDateTime(Convert.ToDateTime(Model.TIMES).ToString("yyyy-MM-dd HH:00:00"));

                if (date > DateTime.Today.AddDays(1))
                {
                    // 采集数据出现采集时间在4086年的情况
                    throw new Exception($"采集时间错误");
                }

                Temperatureinfo info;
                TemperatureHour temperatureHour;

                string sql = $"update Temperatureinfo set currTime='{Model.TIMES}', currValue={Model.EQUIPMENTVALUE}";

                bool sendMsg = false;

                using (db = DBProvider.MainDB)
                {
                    var list = Singleton.Container.GetInstance(db).Devices;
                    info = list.Find(p => p.addressCode.Equals(Model.ADDRESSCODE) && p.jctype == Model.JCTYPE);
                    if (info != null)
                    {
                        info.currValue = (decimal)Model.EQUIPMENTVALUE.Value;
                        info.currTime = Convert.ToDateTime(Convert.ToDateTime(Model.TIMES));
                        if (info.currHour < date)
                        {
                            info.currHour = date;
                            info.currHourValue = (decimal)Model.EQUIPMENTVALUE;

                            // 更新小时数据表
                            sql += $",currHour='{date}', currHourValue={Model.EQUIPMENTVALUE}";

                            temperatureHour = new TemperatureHour
                            {
                                ADDRESSCODE = Model.ADDRESSCODE,
                                EQUIPMENTVALUE = Model.EQUIPMENTVALUE,
                                JCTYPE = Model.JCTYPE,
                                SIGNALINTENSITY = Model.SIGNALINTENSITY,
                                TIMES = date
                            };
                            try
                            {
                                await db.Insertable<TemperatureHour>(temperatureHour).ExecuteCommandAsync();
                            }
                            catch
                            {
                                // 违法唯一约束，不处理
                            }
                        }
                        sendMsg = await SendMessage(info);
                        if (sendMsg)
                        {
                            sql += ",lastPustTime=getdate()";
                        }
                    }

                    int result = await db.Insertable<Temperature>(Model).ExecuteCommandAsync();

                    // 更新当前值
                    sql += $"  where addressCode='{Model.ADDRESSCODE}' and  jctype = '{Model.JCTYPE}'";
                    await db.Ado.ExecuteCommandAsync(sql);

                    if (result <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "新增失败!";
                        return rst;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();

                Log.LogError($"温湿度采集异常：{ex.Message}");
                Log.LogError($"温湿度采集异常：{ex.StackTrace}");
                Log.LogError($"采集数据：{JsonConvert.SerializeObject(Model)}");

                return rst;
            }
            rst.Success = true;
            rst.Content = "新增成功!";

            return rst;
        }

        private TemperatureHour CreateTemperatureHourInfo(Temperature temperature, DateTime dateHour)
        {
            TemperatureHour temp = new TemperatureHour
            {
                ADDRESSCODE = temperature.ADDRESSCODE,
                EQUIPMENTVALUE = temperature.EQUIPMENTVALUE,
                JCTYPE = temperature.JCTYPE,
                SIGNALINTENSITY = temperature.SIGNALINTENSITY,
                TIMES = dateHour
            };
            return temp;
        }

        private async Task<bool> SendMessage(Temperatureinfo info)
        {
            bool isValid = false;

            int alarmKind = 1;// 预警报警
            string msg = "";

            // 是否超报警范围
            if (info.specMin != -1)
            {
                if (info.currValue < info.specMin)
                {
                    isValid = true;
                    msg = "超下限";
                    alarmKind = 2;
                }
            }

            if (info.specMax != 100)
            {
                if (info.currValue > info.specMax)
                {
                    isValid = true;
                    msg = "超上限";
                    alarmKind = 2;
                }
            }

            // 如果没有超报警，检验是否超预警范围
            if (!isValid)
            {
                if (info.equipmentMin != -1)
                {
                    if (info.currValue < info.equipmentMin)
                    {
                        isValid = true;
                        msg = "下限";
                    }
                }

                if (info.equipmentMax != 100)
                {
                    if (info.currValue > info.equipmentMax)
                    {
                        isValid = true;
                        msg = "上限";
                    }
                }
            }

            bool needPushMsg = false;
            if (isValid)
            {
                if (info.lastPustTime == null || ((DateTime)info.lastPustTime).AddMinutes(5) < DateTime.Now)
                {
                    needPushMsg = true;
                }
            }

            bool isSend = false;

            if (needPushMsg)
            {
                // 异常，取要接受消息的人员
                isSend = await PushMessage(info, alarmKind, msg);
                if (isSend)
                {
                    info.lastPustTime = DateTime.Now;
                }
            }

            return isSend;
        }


        private async Task<bool> PushMessage(Temperatureinfo info, int alarmKind, string msg)
        {
            string sql = $"select b.* from TemperatureRemind a join TBL_MSG_USER b on a.userName=b.CUSER_NAME where a.addressCode='{info.addressCode}'";

            if (alarmKind == 1)
            {
                sql += $" and remindType=1";
            }

            var users = await DBProvider.MainDB.SqlQueryable<TBL_MSG_USER>(sql).ToListAsync();

            bool success = false;

            string scope = "";
            if (alarmKind == 1)
            {
                // 预警
                scope = GetAlarmScope(info.equipmentMin, info.equipmentMax);
            }
            else
            {
                scope = GetAlarmScope(info.specMin, info.specMax);
            }

            if (users != null && users.Count > 0)
            {
                Push_Message pm = new Push_Message();
                pm.users = users;
                if (alarmKind == 1)
                {
                    pm.title = $"温湿度超预警{msg}";
                    pm.content = $"{info.currTime.ToString("yyyy-MM-dd HH:mm:ss")}{info.addressName}{info.jctype}:{info.currValue}{msg}（预警范围：{scope}）";
                }
                else
                {
                    pm.title = $"温湿度超报警{msg}";
                    pm.content = $"{info.currTime.ToString("yyyy-MM-dd HH:mm:ss")}{info.addressName}{info.jctype}:{info.currValue}{msg}（报警范围：{scope}）";
                }

                // var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
                var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                if (rst1 != null && rst1.Success == true)
                {
                    //rst.Success = false;
                    //rst.Content = "推送指派消息失败！";
                    //return rst;
                    success = true;
                }

            }
            return success;
        }


        /// <summary>
		/// 修改温度时间
		/// </summary>
		/// <returns></returns>
		[HttpGet]
        public dynamic UpdateTemperatureHour(string startTime, string endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var endDate = DateTime.Parse(endTime);
                endTime = endDate.AddDays(1).Date.ToString("yyyy-MM-dd");

                using (var db = DBProvider.MainDB)
                {
                    StringBuilder sql = new StringBuilder();
                    sql.Append(" update tt set tt.equipmentValue = ti.equipmentMax-ROUND(0.1 +(RAND(CHECKSUM(NEWID())) * 0.8), 1)");
                    sql.Append(" FROM TemperatureHOUR tt");
                    sql.Append(" inner JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode AND ti.jctype = tt.jctype");
                    sql.Append(" and tt.equipmentValue > ti.equipmentMax");
                    sql.Append($@" and times >= '{startTime}'");
                    sql.Append($@" and times < '{endTime}';");
                    sql.Append(" update tt set tt.equipmentValue = ti.equipmentMin + ROUND(0.1 +(RAND(CHECKSUM(NEWID())) * 0.8), 1)");
                    sql.Append(" FROM TemperatureHOUR tt");
                    sql.Append(" inner JOIN Temperatureinfo ti ON ti.addressCode = tt.addressCode AND ti.jctype = tt.jctype");
                    sql.Append(" and tt.equipmentValue < ti.equipmentMin");
                    sql.Append($@" and times >= '{startTime}'");
                    sql.Append($@" and times < '{endTime}'");

                    var data = db.Ado.GetDataTable(sql.ToString());
                }

                rst.Success = true;
                rst.Datas = true;
                rst.Content = "执行成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        private string GetAlarmScope(decimal min, decimal max)
        {
            string scope = "";
            if (min != -1)
            {
                if (max != 100)
                {
                    scope = $"{min}～{max}";
                }
                else
                {
                    scope = $"<{min}";
                }
            }
            else
            {
                if (max != 100)
                {
                    scope = $">{max}";
                }
                else
                {
                    scope = "";// 没有上下限管控
                }
            }

            return scope;
        }

        /// <summary>
        /// 获取AVI设备信息
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetWcInfo_AVI(string type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC>((a, b) =>
                new object[] { JoinType.Inner, a.CPARENT == b.CID })
                    .Where((a, b) => a.CSTATE == "A" && a.CWC_NO.Contains("LNDZ-AVI"))
                .WhereIF(type != "", (a, b) => b.CWC_NO == type)
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToList();
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取内层检修机
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWcInfoByVRS(string type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC>((a, b) =>
              new object[] { JoinType.Inner, a.CPARENT == b.CID })
                  .Where((a, b) => a.CSTATE == "A" && a.CWC_NO.Contains("LNDZ-IDF-VRS"))
              .WhereIF(type != "", (a, b) => b.CWC_NO == type)
              .OrderBy(a => a.CWC_NO, OrderByType.Asc)
              .Select(a => new
              {
                  CWC_ID = a.CID,
                  a.CWC_NO,
                  a.CWC_NAME
              }).ToListAsync();

                rst.Datas = data;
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
        /// 获取中测检修机
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWcInfoByODF(String type)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC>((a, b) =>
              new object[] { JoinType.Inner, a.CPARENT == b.CID })
                  .Where((a, b) => a.CSTATE == "A" && a.CWC_NO.Contains("LNDZ-ODF-VRS"))
              .WhereIF(type != "", (a, b) => b.CWC_NO==type)
              .OrderBy(a => a.CWC_NO, OrderByType.Asc)
              .Select(a => new
              {
                  CWC_ID = a.CID,
                  a.CWC_NO,
                  a.CWC_NAME
              }).ToListAsync();

                rst.Datas = data;
                rst.Success = true;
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
