using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

using System.Data;
namespace CI.EAP.Infrastructure
{
    /// <summary>
    /// 泛型
    /// </summary>
    public class GenericTypeHelper
    {
        /// <summary>
        /// 将一个对象转化为目标类型，适用于初始化新实体
        /// </summary>
        /// <typeparam name="T">目标类型</typeparam>
        /// <typeparam name="S">源类型</typeparam>
        /// <param name="s">源类型实例</param>
        /// <returns></returns>
        public static T RotationMapping<T, S>(S s)
        {
            T target = Activator.CreateInstance<T>();
            var originalObj = s.GetType();
            var targetObj = typeof(T);
            foreach (PropertyInfo original in originalObj.GetProperties())
            {
                foreach (PropertyInfo t in targetObj.GetProperties())
                {
                    if (t.Name == original.Name)
                    {
                        t.SetValue(target, original.GetValue(s, null), null);
                    }
                }
            }
            return target;
        }
        /// <summary>
        /// 将一个对象转化为目标类型，适用于没有新建实体之间
        /// </summary>
        /// <typeparam name="T">目标类型</typeparam>
        /// <typeparam name="S">源类型</typeparam>
        /// <param name="t">目标类型实例</param>
        /// <param name="s">源类型实例</param>
        /// <returns></returns>
        public static T RotationMapping<T, S>(T t, S s)
        {
            var originalObj = s.GetType();
            var targetObj = typeof(T);
            foreach (PropertyInfo sp in originalObj.GetProperties())
            {
                foreach (PropertyInfo dp in targetObj.GetProperties())
                {
                    if (dp.Name == sp.Name)
                    {
                        dp.SetValue(t, sp.GetValue(s, null), null);
                    }
                }
            }
            return t;
        }

        public static IList<T> DataTableToList<T>(DataTable p_DataTable,string columnNamePrefix="")
        {
            List<T> result = new List<T>();
            string errMsg = "";
            string[] colNameArr = new string[p_DataTable.Columns.Count];
            for (int i = 0; i < p_DataTable.Columns.Count; i++)
            {
                colNameArr[i] = $"{columnNamePrefix}{p_DataTable.Columns[i].ColumnName}";
            }

            for (int j = 0; j < p_DataTable.Rows.Count; j++)
            {
                errMsg = "";
                T _t = DataRowToInstance<T>(p_DataTable.Rows[j], colNameArr, ref errMsg);
                if(!string.IsNullOrEmpty( errMsg))
                {
                    throw new CustomException(errMsg);
                }

                result.Add(_t);
            }
            return result;
        }

        public static T DataRowToInstance<T>(DataRow dr,string[] colNameArr, ref string errMsg)
        {
            T _t = (T)Activator.CreateInstance(typeof(T));           
            PropertyInfo[] propertys = _t.GetType().GetProperties();
            int colCount = colNameArr.Length;

            errMsg = "";
            string colName = "";

            foreach (PropertyInfo pi in propertys)
            {
                for (int i = 0; i < colNameArr.Length; i++)
                {
                    colName = colNameArr[i].ToLower();
                    // 属性与字段名称一致的进行赋值       
                    //if (pi.Name.ToLower().Equals(rebuildName(p_DataTable.Columns[i].ColumnName).ToLower()))
                    if (pi.Name.ToLower().Equals(colName))
                    {
                        // 数据库NULL值单独处理    
                        if (dr[i] != DBNull.Value)
                        {
                            switch (pi.PropertyType.Name)
                            {
                                case "Double":
                                    pi.SetValue(_t, Convert.ToDouble(dr[i].ToString()), null);
                                    break;
                                case "Decimal":
                                    pi.SetValue(_t, Convert.ToDecimal(dr[i].ToString()), null);
                                    break;
                                case "Int32":
                                    pi.SetValue(_t, Convert.ToInt32(dr[i].ToString()), null);
                                    break;
                                case "Int64":
                                    pi.SetValue(_t, Convert.ToInt64(dr[i].ToString()), null);
                                    break;
                                case "Bit":
                                    pi.SetValue(_t, Convert.ToBoolean(dr[i].ToString()), null);
                                    break;
                                case "DateTime":
                                    pi.SetValue(_t, Convert.ToDateTime(dr[i].ToString()), null);
                                    break;
                                case "String":
                                    pi.SetValue(_t, dr[i].ToString(), null);
                                    break;
                                default:
                                    pi.SetValue(_t, dr[i], null);
                                    break;
                            }
                        }
                        else
                        {
                            if (pi.PropertyType.Name != "String")
                            {
                                pi.SetValue(_t, dr[i], null);
                            }
                            else
                            {
                                pi.SetValue(_t, "", null);
                            }
                        }

                        break;
                    }
                }
            }
            return _t;
        }

       
    }
}
