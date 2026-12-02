using CI.Server.Infrastructure.Helper;
using CI.Server.Infrastructure;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.Common.Model.Entitys
{
    /// <summary>
    /// 重写实体类基类，用于给框架基类加特性用于数据库表的自动生成
    /// </summary>
    [SugarIndex("index_{table}_orgcode", nameof(EntityBase.CORG_CODE), OrderByType.Asc)]
    [SugarTable(IsDisabledUpdateAll = true, IsCreateTableFiledSort = true)]
    public class EntityBase : ModelBase
    {
        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -10, IsPrimaryKey = true, ColumnName = "CID", ColumnDescription = "主键")]
        public new long? CID { get; set; } = YitIdHelper.NextId();
        /// <summary>
        /// 创建人
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -9, IsNullable = false, DefaultValue = "SYS", ColumnDescription = "创建人")]
        public new string? CUSER_CREATED { get; set; } = "SYS";
        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -8, IsNullable = false, ColumnDescription = "创建时间")]
        public new DateTime? CDATETIME_CREATED { get; set; } = DateTime.Now;
        /// <summary>
        /// 修改人
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -7, IsNullable = false, DefaultValue = "SYS", ColumnDescription = "修改人")]
        public new string? CUSER_MODIFIED { get; set; } = "SYS";
        /// <summary>
        /// 修改时间
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -6, IsNullable = false, ColumnDescription = "修改时间")]
        public new DateTime? CDATETIME_MODIFIED { get; set; } = DateTime.Now;
        /// <summary>
        /// 状态A/D
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -5, IsNullable = false, DefaultValue = "A", ColumnDescription = "状态A/D")]
        public new string? CSTATE { get; set; } = "A";
        /// <summary>
        /// 实例ID
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -4, IsNullable = true, ColumnDescription = "实例ID")]
        public new string? CINSTANCE_ID { get; set; }
        /// <summary>
        /// 行备注
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -3, IsNullable = true, ColumnDataType = StaticConfig.CodeFirst_BigString, ColumnDescription = "行备注")]
        public new string? CROWREMARK { get; set; }
        /// <summary>
        /// 企业编码
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -2, IsNullable = false, DefaultValue = "0", ColumnDescription = "企业编码")]
        public new long? CENTERPRISE_CODE { get; set; } = 0;
        /// <summary>
        /// 组织编码
        /// </summary>
        [SugarColumn(CreateTableFieldSort = -1, IsNullable = false, DefaultValue = "0", ColumnDescription = "组织编码")]
        public new long? CORG_CODE { get; set; } = 0;


        public EntityBase()
        {
            CORG_CODE = UserHelper.GetCurrUserEnterpriseOrigCID();
            CENTERPRISE_CODE = UserHelper.GetCurrUserEnterpriseCID();
        }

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
