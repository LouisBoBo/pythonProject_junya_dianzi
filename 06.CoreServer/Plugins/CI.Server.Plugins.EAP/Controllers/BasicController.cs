using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.EAP
{
    [Route("api/eap/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EAP")]
    public class BasicController : BaseRepository<TBL_SYS_USER>
    {
        public BasicController(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory) : base(unitOfWork, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 状态接口
        /// </summary>
        /// <param name="ss"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Status(EapStatus ss)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int status = 0;
                switch (ss.Status.ToUpper())
                {
                    case "WORK":
                        status = 1; break;
                    case "工作":
                        status = 1; break;
                    case "生产":
                        status = 1; break;
                    case "运行":
                        status = 1; break;
                    case "WAIT":
                        status = 2; break;
                    case "待机":
                        status = 2; break;
                    case "空闲":
                        status = 2; break;
                    case "STOP":
                        status = 3; break;
                    case "停机":
                        status = 3; break;
                    case "停止":
                        status = 3; break;
                    case "ALARM":
                        status = 4; break;
                    case "报警":
                        status = 4; break;
                    case "故障":
                        status = 4; break;
                    case "保养":
                        status = 5; break;
                    default: break;
                }
                var db = DBProvider.EAPDB;
                string machine = await db.Queryable<TBL_EAP_STATUS>()
                    .Where(m => m.CMACHINE_NAME == ss.MachineCode)
                    .Select(m => m.CMACHINE_NAME)
                    .FirstAsync();
                int result = 0;
                //判断设备表是否存在此设备
                //if (deviceid != 0)
                {
                    string type;
                    if (machine != null)
                    {
                        type = "更新";

                        //TBL_EAP_STATUS表存在相同的设备就进行更新
                        result = result + db.Updateable<TBL_EAP_STATUS>().SetColumns(it => new TBL_EAP_STATUS
                        {
                            CSTATUS = status,
                            CMACHINE_TIME = ss.MachineTime,
                            CDATETIME_MODIFIED = DateTime.Now
                        })
                       .Where(it => it.CMACHINE_NAME == machine)
                       .ExecuteCommand();

                        // //结束上一次状态
                        // result = result + db.Updateable<TBL_EAP_PERIOD>().SetColumns(it => new TBL_EAP_PERIOD()
                        // {
                        //     CIS_END = "Y",
                        //     CEND_TIME = ss.MachineTime,
                        // })
                        // .Where(it => it.CDEVICE_ID == deviceid && it.CIS_END == "N")
                        //.ExecuteCommand();

                        // //生成一条新的状态记录
                        // TBL_EAP_PERIOD PE = new TBL_EAP_PERIOD
                        // {
                        //     CID = YitIdHelper.NextId(),
                        //     CDEVICE_ID = deviceid,
                        //     CSTATUS = status,
                        //     CSTART_TIME = ss.MachineTime,
                        //     CEND_TIME = ss.MachineTime,
                        //     CIS_END = "N"
                        // };
                        // result = result + db.Insertable(PE).ExecuteCommand();
                    }
                    else
                    {
                        type = "插入";

                        //TBL_EAP_STATUS表不存在相同的设备就进行插入
                        TBL_EAP_STATUS HK = new TBL_EAP_STATUS
                        {
                            CID = YitIdHelper.NextId(),
                            //CDEVICE_ID = deviceid,
                            CMACHINE_NAME = ss.MachineCode,
                            CSTATUS = status,
                            CMACHINE_TIME = ss.MachineTime,
                            CDATETIME_MODIFIED = DateTime.Now
                        };
                        //插入数据到数据库
                        result = result + db.Insertable(HK).ExecuteCommand();

                        //往TBL_EAP_PERIOD插入记录，用于碎片图功能展示
                        //TBL_EAP_PERIOD PE = new TBL_EAP_PERIOD
                        //{
                        //    CID = YitIdHelper.NextId(),
                        //    //CDEVICE_ID = deviceid,
                        //    CSTATUS = status,
                        //    CSTART_TIME = ss.MachineTime,
                        //    CEND_TIME = ss.MachineTime,
                        //    CIS_END = "N"
                        //};
                        //result = result + db.Insertable(PE).ExecuteCommand();
                    }

                    if (result > 0)
                    {
                        rst.Content = "数据" + type + "成功";
                    }
                    else
                    {
                        rst.Content = "数据" + type + "失败";
                    }
                }
                //在设备表找不到设备就结束代码
                //else
                //{
                //    rst.Content = "数据插入失败,设备表未找到当前" + ss.MachineCode + "设备";
                //}
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "服务器内部错误:" + ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 报警接口
        /// </summary>
        /// <param name="am"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Alarm(EapAlarm am)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.EAPDB;
                string alarmid = await db.Queryable<TBL_EAP_ALARM>()
                   .Where(m => m.CMACHINE_CODE == am.MachineCode && am.Id == m.CALARM_ID)
                   .Select(m => m.CALARM_ID)
                   .FirstAsync();
                //int deviceid = await db.Queryable<TBL_EAP_DEVICE>()
                //    .Where(d => d.CDEVICE_NAME == am.MachineCode)
                //    .Select(d => d.CDEVICE_ID)
                //    .FirstAsync();
                int result = 0;
                //判断设备表是否存在此设备
                //if (deviceid != 0)
                {
                    string type;

                    //判断是报警开始还是报警结束(报警开始时间必须是有效值，报警结束时间必须无效)
                    if (am.StartTime.HasValue && am.StartTime != DateTime.MinValue && (!am.EndTime.HasValue || am.EndTime == DateTime.MinValue))
                    {
                        type = "插入";

                        //报警开始插入一条新的报警数据
                        TBL_EAP_ALARM EapAlarm = new TBL_EAP_ALARM
                        {
                            CID = YitIdHelper.NextId(),
                            CMACHINE_CODE = am.MachineCode,
                            CERROR_NO = am.ErrorNo,
                            CERROR_MESSAGE = am.ErrorMessage,
                            CALERT_LEVEL = am.AlarmLevel,
                            CSTART_TIME = am.StartTime,
                            CEND_TIME = am.EndTime,
                            CITEM_NO = am.ItemNo,
                            CLOT_NO = am.LotNo,
                            CALARM_ID = am.Id,
                            CDATETIME_MODIFIED = DateTime.Now
                        };
                        //插入数据库
                        result = result + db.Insertable(EapAlarm).ExecuteCommand();
                    }
                    else
                    {
                        type = "更新";

                        //报警结束则更新数据
                        result = result + db.Updateable<TBL_EAP_ALARM>().SetColumns(it => new TBL_EAP_ALARM()
                        {
                            CEND_TIME = am.EndTime,
                            CDATETIME_MODIFIED = DateTime.Now
                        })
                        .Where(it => it.CALARM_ID == am.Id && it.CMACHINE_CODE == am.MachineCode)
                        .ExecuteCommand();
                    }
                    if (result > 0)
                    {
                        rst.Content = "数据" + type + "成功";
                    }
                    else
                    {
                        if (alarmid != null)
                        {
                            rst.Content = "数据" + type + "失败";
                        }
                        else
                        {
                            rst.Content = "未找到设备" + am.MachineCode + "，CALARM_ID为" + am.Id + "的报警记录";
                        }
                    }
                }
                //在设备表找不到设备就结束代码
                //else
                //{
                //    rst.Content = "数据插入失败,设备表未找到当前" + am.MachineCode + "设备";
                //}
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "服务器内部错误：" + ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 稼动率接口
        /// </summary>
        /// <param name="oe"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Oee(EapOee oe)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //获取稼动率日期
                DateTime shiftdate = oe.StartTime;
                int currentHour = oe.StartTime.Hour;
                //判断当前是什么班次
                string shiftno;
                if (currentHour >= 20 || currentHour <= 7)
                {
                    //B代表夜班
                    shiftno = "B";
                }
                else
                {
                    //A代表白班
                    shiftno = "A";
                }

                var db = DBProvider.EAPDB;

                //获取设备ID
                //int deviceid = await db.Queryable<TBL_EAP_DEVICE>()
                //    .Where(d => d.CDEVICE_NAME == oe.MachineCode)
                //    .Select(d => d.CDEVICE_ID)
                //    .FirstAsync();
                int result = 0;
                //判断设备表是否存在此设备
                //if (deviceid != 0)
                {
                    string type;
                    //用于判断是否有存在当天当前班次的数据
                    DateTime? date = await db.Queryable<TBL_EAP_OEE>()
                     .Where(o => o.CMACHINE_CODE == oe.MachineCode && o.CSHIFT_DATE == shiftdate.Date && o.CSHIFT_NO == shiftno)
                     .Select(o => o.CSHIFT_DATE)
                     .FirstAsync();
                    //用于判断是否有存在当天当前班次的数据
                    string no = await db.Queryable<TBL_EAP_OEE>()
                     .Where(o => o.CMACHINE_CODE == oe.MachineCode && o.CSHIFT_DATE == shiftdate.Date && o.CSHIFT_NO == shiftno)
                     .Select(o => o.CSHIFT_NO)
                     .FirstAsync();

                    //判断是否存在当班稼动率数据，有就进行更新
                    if (date != null && no != null)
                    {
                        type = "更新";

                        //更新OEE表数据
                        result = result + db.Updateable<TBL_EAP_OEE>().SetColumns(it => new TBL_EAP_OEE()
                        {
                            COEE = oe.Oee,
                            CDATETIME_MODIFIED = oe.MachineTime
                        })
                        .Where(it => it.CSHIFT_DATE == shiftdate.Date && it.CSHIFT_NO == shiftno && it.CMACHINE_CODE == oe.MachineCode)
                        .ExecuteCommand();

                        //更新状态表的OEE
                        result = result + db.Updateable<TBL_EAP_STATUS>().SetColumns(it => new TBL_EAP_STATUS
                        {
                            COEE = oe.Oee,
                            CDATETIME_MODIFIED = oe.MachineTime
                        })
                        .Where(it => it.CMACHINE_NAME == oe.MachineCode)
                        .ExecuteCommand();
                    }
                    //没有当班次稼动率数据就进行插入
                    else
                    {
                        type = "插入";

                        //往OEE表插入新班次的数据
                        TBL_EAP_OEE EapOee = new TBL_EAP_OEE
                        {
                            CID = YitIdHelper.NextId(),
                            //CDEVICE_ID = deviceid,
                            CMACHINE_CODE = oe.MachineCode,
                            CSHIFT_DATE = shiftdate.Date,
                            CSHIFT_NO = shiftno,
                            COEE = oe.Oee,
                            CDATETIME_MODIFIED = oe.MachineTime
                        };
                        result = result + db.Insertable(EapOee).ExecuteCommand();

                        //更新状态表的OEE
                        result = result + db.Updateable<TBL_EAP_STATUS>().SetColumns(it => new TBL_EAP_STATUS
                        {
                            COEE = oe.Oee,
                            CDATETIME_MODIFIED = oe.MachineTime
                        })
                       .Where(it => it.CMACHINE_NAME == oe.MachineCode)
                       .ExecuteCommand();
                    }
                    if (result > 0)
                    {
                        rst.Content = "数据" + type + "成功";
                    }
                    else
                    {
                        rst.Content = "数据" + type + "失败";
                    }
                }
                //设备表找不到此设备就结束代码
                //else
                //{
                //    rst.Content = "数据上传失败,未找到设备" + oe.MachineCode;
                //}
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "服务器内部错误：" + ex.Message;
            }
            return rst;
        }
    }
}