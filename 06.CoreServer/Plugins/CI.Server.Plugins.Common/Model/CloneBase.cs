using CI.Server.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Model
{
    public abstract class CloneBase
    {
        /// <summary>
        /// 类型转换（仅支持浅拷贝）
        /// </summary>
        /// <typeparam name="Out"></typeparam>
        /// <returns></returns>
        public Out CloneTo<Out>()
        {
            if (this == null) return default(Out);
            Out ret = System.Activator.CreateInstance<Out>();

            List<PropertyInfo> p_pis = this.GetType().GetProperties().ToList();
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
                                pi.SetValue(ret, name.GetValue(this, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(this, null), null);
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
        /// <typeparam name="Out"></typeparam>
        /// <returns></returns>
        public Out CloneToWithOutBase<Out>()
        {
            if (this == null) return default(Out);
            Out ret = System.Activator.CreateInstance<Out>();

            List<PropertyInfo> p_pis = this.GetType().GetProperties().ToList();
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
                                pi.SetValue(ret, name.GetValue(this, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(this, null), null);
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
        /// <param name="obj">赋值的对象</param>
        /// <param name="ret">被赋值的对象</param>
        /// <returns></returns>
        public Out SetValueTo<Out>(Out ret)
        {
            if (this == null) return ret;

            List<PropertyInfo> p_in = this.GetType().GetProperties().ToList();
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
                                pi.SetValue(ret, name.GetValue(this, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(this, null), null);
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
        public Out SetValueToWithOutBase<Out>(Out ret)
        {
            if (this == null) return ret;

            List<PropertyInfo> p_in = this.GetType().GetProperties().ToList();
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
                                pi.SetValue(ret, name.GetValue(this, null)?.ToString()?.Trim(), null);
                            }
                            else
                            {
                                pi.SetValue(ret, name.GetValue(this, null), null);
                            }
                        }
                    }
                }
            }
            return ret;
        }
    }
}
