using CI.Server.Infrastructure.Helper;
using CI.Server.Infrastructure;
using DynamicExpresso;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CI.Server.Plugins.Common.Model;
using NCrontab;

namespace CI.Server.Plugins.Common.Utils
{
    public static class Utils
    {
        /// <summary>
        /// 获取cron表达式执行时间
        /// </summary>
        /// <param name="cronstr">cron表达式</param>
        /// <param name="stime">执行时间范围开始UTC时间</param>
        /// <param name="etime">执行时间范围结束UTC时间</param>
        /// <returns></returns>
        public static DateTime[] GetCronExecutedTimes(string cronstr,DateTime stime,DateTime etime) 
        {
            var cronExpression = CrontabSchedule.Parse(cronstr, new CrontabSchedule.ParseOptions() { IncludingSeconds = true });
            var times = cronExpression.GetNextOccurrences(stime,etime);
            return times.ToArray();
        }
        /// <summary>
        /// 获取cron表达式执行时间
        /// </summary>
        /// <param name="cronstr">cron表达式</param>
        /// <param name="time">执行时间范围开始UTC时间</param>
        /// <param name="count">返回数量</param>
        /// <returns></returns>
        public static List<DateTime> GetCronExecutedTimes(string cronstr,DateTime? time = null,int count = 1) 
        {
            DateTime stime = time ?? DateTime.UtcNow;
            List<DateTime> rst = new List<DateTime>();
            var cronExpression = CrontabSchedule.Parse(cronstr, new CrontabSchedule.ParseOptions() { IncludingSeconds = true });
            for (int i = 0; i < count; i++)
            {
                stime = (DateTime)cronExpression.GetNextOccurrence(stime);
                rst.Add(stime);
            }
            return rst;
        }
        /// <summary>
        /// 获取班次
        /// </summary>
        /// <param name="time"></param>
        /// <returns>A:白班，B:晚班</returns>
        public static string ShiftNo(DateTime time)
        {
            if (time.Hour >= 8 && time.Hour < 20)
            {
                return "A";//白班
            }
            else
            {
                return "B";//晚班
            }
        }
        /// <summary>
        /// 获取班次归属日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime ShiftDate(DateTime time)
        {
            if (time.Hour >= 8 && time.Hour < 20)
            {
                return time.Date;
            }
            else if (time.Hour >= 0 && time.Hour < 8)
            {
                return time.Date.AddDays(-1);
            }
            else
            {
                return time.Date;
            }
        }
 
        public static RequestUserInfo GetUser(this SqlSugarClient db, string username)
        {
            long eid = UserHelper.GetCurrUserEnterpriseCID();
            long oid = UserHelper.GetCurrUserEnterpriseOrigCID();

            var curuser = db.Queryable<CI.Server.Plugins.ProjectManager.TBL_SYS_USER>().Where(x => x.CUSER_NAME == username).Select(x => new RequestUserInfo()
            {
                CID = x.CID,
                Code = x.CUSER_NAME,
                Name = x.CDISPLAY_NAME
                ,
                EnterpriseId = eid,
                OrgId = oid
            }).First();
            if (curuser == null)
            {
                curuser = new RequestUserInfo() { CID = 0, Code = username ?? "Unknown", Name = "未知账户", EnterpriseId = eid, OrgId = oid };
            }
            return curuser;
        }

        /// <summary>
        /// 获取默认值
        /// </summary>
        /// <param name="db"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public static string GetDefaultValue(SqlSugarClient db, string param)
        {//TODO:完善默认值获取方法
            return param;
        }
        /// <summary>
        /// 枚举转换成字典
        /// </summary>
        /// <param name="enums"></param>
        /// <returns></returns>
        public static Dictionary<int, string> GetEnumDic(Type enums)
        {
            Dictionary<int, string> enumKeyValuePairs = new Dictionary<int, string>();

            foreach (var value in Enum.GetValues(enums))
            {
                enumKeyValuePairs.Add((int)value, value.ToString());
            }
            return enumKeyValuePairs;
        }
 
        /// <summary>
        /// 判断字符串是不是数字
        /// </summary>
        /// <param name="numbstr"></param>
        /// <returns></returns>
        public static bool IsNumb(this string numbstr)
        {
            try
            {
                double.Parse(numbstr);
                return true;
            }
            catch (Exception)
            {
                try
                {
                    long.Parse(numbstr);
                    return true;
                }
                catch (Exception)
                {
                    try
                    {
                        decimal.Parse(numbstr);
                        return true;
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                }
            }

        }

        /// <summary>
        /// 类型转换（仅支持浅拷贝）
        /// </summary>
        /// <typeparam name="In"></typeparam>
        /// <typeparam name="Out"></typeparam>
        /// <returns></returns>
        public static Out CloneTo<In,Out>(this In thisin)
        {
            if (thisin == null) return default(Out);
            Out ret = System.Activator.CreateInstance<Out>();

            List<PropertyInfo> p_pis = typeof(In).GetProperties().ToList();
            PropertyInfo[] t_pis = typeof(Out).GetProperties();

            foreach (PropertyInfo pi in t_pis)
            {
                //可写入数据
                if (pi.CanWrite)
                {
                    //忽略大小写
                    var name = p_pis.Find(s => s.Name.ToLower() == pi.Name.ToLower());
                    if (name != null)
                    {
                        string pitypename = Nullable.GetUnderlyingType(pi.PropertyType)?.Name ?? pi.PropertyType.Name;
                        string namename = Nullable.GetUnderlyingType(name.PropertyType)?.Name ?? name.PropertyType.Name;

                        if (pitypename == namename)
                        {
                            if (pi.PropertyType == typeof(string))
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null), null);
                            }
                        }
                    }
                }
            }

            return ret;
        }
        /// <summary>
        /// 类型转换，忽略ModelBase基类的属性赋值（仅支持浅拷贝）
        /// </summary>
        /// <typeparam name="In"></typeparam>
        /// <typeparam name="Out"></typeparam>
        /// <returns></returns>
        public static Out CloneToWithOutBase<In,Out>(this In thisin)
        {
            if (thisin == null) return default(Out);
            Out ret = System.Activator.CreateInstance<Out>();

            List<PropertyInfo> p_pis = typeof(In).GetProperties().ToList();
            PropertyInfo[] t_pis = typeof(Out).GetProperties();
            PropertyInfo[] except = typeof(ModelBase).GetProperties();
            foreach (PropertyInfo pi in t_pis)
            {
                //可写入数据
                if (pi.CanWrite)
                {
                    if (except.Where(x => x.Name == pi.Name &&
                        (Nullable.GetUnderlyingType(x.PropertyType) ?? x.PropertyType) == (Nullable.GetUnderlyingType(pi.PropertyType) ?? pi.PropertyType)).Any())
                    {
                        continue;
                    }
                    //忽略大小写
                    var name = p_pis.Find(s => s.Name.ToLower() == pi.Name.ToLower());
                    if (name != null)
                    {
                        string pitypename = Nullable.GetUnderlyingType(pi.PropertyType)?.Name ?? pi.PropertyType.Name;
                        string namename = Nullable.GetUnderlyingType(name.PropertyType)?.Name ?? name.PropertyType.Name;

                        if (pitypename == namename)
                        {
                            if (pi.PropertyType == typeof(string))
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null), null);
                            }
                        }
                    }
                }
            }

            return ret;
        }
        /// <summary>
        /// 同名属性赋值给B（仅支持浅拷贝）
        /// </summary>
        /// <typeparam name="In"></typeparam>
        /// <typeparam name="Out"></typeparam>
        /// <param name="thisin">赋值的对象</param>
        /// <param name="ret">被赋值的对象</param>
        /// <returns></returns>
        public static Out SetValueTo<In,Out>(this In thisin,Out ret)
        {
            if (thisin == null) return ret;

            List<PropertyInfo> p_in = typeof(In).GetProperties().ToList();
            List<PropertyInfo> p_out = typeof(Out).GetProperties().ToList();

            foreach (PropertyInfo pi in p_out)
            {
                //可写入数据
                if (pi.CanWrite)
                {
                    //忽略大小写
                    var name = p_in.Find(s => s.Name.ToLower() == pi.Name.ToLower());
                    if (name != null)
                    {
                        string pitypename = Nullable.GetUnderlyingType(pi.PropertyType)?.Name ?? pi.PropertyType.Name;
                        string namename = Nullable.GetUnderlyingType(name.PropertyType)?.Name ?? name.PropertyType.Name;

                        if (pitypename == namename)
                        {
                            if (pi.PropertyType == typeof(string))
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null), null);
                            }
                        }
                    }
                }
            }
            return ret;
        }
        /// <summary>
        /// 同名属性赋值给B，忽略ModelBase基类的属性赋值（仅支持浅拷贝）
        /// </summary>
        /// <typeparam name="In"></typeparam>
        /// <typeparam name="Out"></typeparam>
        /// <param name="obj">赋值的对象</param>
        /// <param name="ret">被赋值的对象</param>
        /// <returns></returns>
        public static Out SetValueToWithOutBase<In, Out>(this In thisin,Out ret)
        {
            if (thisin == null) return ret;

            List<PropertyInfo> p_in = typeof(In).GetProperties().ToList();
            List<PropertyInfo> p_out = typeof(Out).GetProperties().ToList();
            PropertyInfo[] except = typeof(ModelBase).GetProperties();

            foreach (PropertyInfo pi in p_out)
            {
                //可写入数据
                if (pi.CanWrite)
                {
                    if (except.Where(x => x.Name == pi.Name &&
                        (Nullable.GetUnderlyingType(x.PropertyType) ?? x.PropertyType) == (Nullable.GetUnderlyingType(pi.PropertyType) ?? pi.PropertyType)).Any())
                    {
                        continue;
                    }
                    //忽略大小写
                    var name = p_in.Find(s => s.Name.ToLower() == pi.Name.ToLower());
                    if (name != null)
                    {
                        string pitypename = Nullable.GetUnderlyingType(pi.PropertyType)?.Name ?? pi.PropertyType.Name;
                        string namename = Nullable.GetUnderlyingType(name.PropertyType)?.Name ?? name.PropertyType.Name;

                        if (pitypename == namename)
                        {
                            if (pi.PropertyType == typeof(string))
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(thisin, null), null);
                            }
                        }
                    }
                }
            }
            return ret;
        }
    }
}
