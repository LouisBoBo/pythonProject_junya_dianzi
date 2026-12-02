using SqlSugar;

namespace CI.Server.Plugins.NP.Template.Utils
{
    /// <summary>
    /// sql 扩展方法
    /// </summary>
    public class CISqlFuncExternal : SqlFuncExternal
    {
        public static List<SqlFuncExternal> GetCustomSqlFunc()
        {
            List<SqlFuncExternal> list = new List<SqlFuncExternal>
            {
                Create_InArrayString(),
                Create_NotInArrayString(),
            };
            return list;
        }

        /// <summary>
        /// 创建 IN 值
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private static SqlFuncExternal Create_InArrayString()
        {
            SqlFuncExternal external = new SqlFuncExternal
            {
                UniqueMethodName = "InArrayString",
                MethodValue = (expInfo, dbType, expContext) =>
                {
                    string sql = string.Empty;
                    switch (dbType)
                    {
                        case DbType.MySql:
                            break;
                        case DbType.SqlServer:
                            sql = string.Format("{0} IN (SELECT VALUE FROM STRING_SPLIT({1},','))", expInfo.Args[0].MemberName, expInfo.Args[1].MemberName);
                            break;
                        case DbType.Sqlite:
                            break;
                        case DbType.Oracle:
                            break;
                        default:
                            throw new Exception("暂未实现");
                    }
                    return sql;
                }
            };
            return external;
        }

        /// <summary>
        /// 创建Not In 值
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private static SqlFuncExternal Create_NotInArrayString()
        {
            SqlFuncExternal external = new SqlFuncExternal
            {
                UniqueMethodName = "NotInArrayString",
                MethodValue = (expInfo, dbType, expContext) =>
                {
                    string sql = string.Empty;
                    switch (dbType)
                    {
                        case DbType.MySql:
                            break;
                        case DbType.SqlServer:
                            sql = string.Format("{0} NOT IN (SELECT VALUE FROM STRING_SPLIT({1},','))", expInfo.Args[0].MemberName, expInfo.Args[1].MemberName);
                            break;
                        case DbType.Sqlite:
                            break;
                        case DbType.Oracle:
                            break;
                        default:
                            throw new Exception("暂未实现");
                    }
                    return sql;
                }
            };
            return external;
        }
    }
    public class SqlFuncExt
    {
        /// <summary>
        /// 集合的IN 关键字查询 （解决in 无法参数化 造成 执行计划 缓存问题）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="member">成员名称</param>
        /// <param name="arraystring">集合字符串（格式：1,2，3,4,5）</param>
        /// <returns></returns>
        public static bool InArrayString<T>(T member, string arraystring)
        {
            return true;
        }

        /// <summary>
        /// 集合的 NOT IN 关键字查询 （解决not in 无法参数化 造成 执行计划 缓存问题）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="member">成员名称</param>
        /// <param name="arrayString">集合字符串（格式：1,2，3,4,5）</param>
        /// <returns></returns>
        public static bool NotInArrayString<T>(T member, string arrayString)
        {
            return true;
        }
    }
}
