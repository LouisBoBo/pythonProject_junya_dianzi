using SqlSugar;

namespace CI.Server.Plugins.Common
{
    /// <summary>
    /// 数据库辅助类
    /// </summary>
    public class DbTypeHelper
    {
        /// <summary>
        /// 获取数据源连接的数据库
        /// </summary>
        /// <param name="typeCode">数据库类型</param>
        /// <param name="ip">数据库IP</param>
        /// <param name="port">数据库端口号</param>
        /// <param name="dbName">数据库名称</param>
        /// <param name="userName">数据库账号</param>
        /// <param name="password">数据库密码</param>
        /// <returns>返回数据源连接的数据库</returns>
        public static ISqlSugarClient GetDB(string typeCode, string ip, int port, string dbName, string userName, string password)
        {
            if (!Enum.TryParse(typeCode, true, out DbType dbType))
            {
                throw new Exception("无效的数据源类型");
            }

            var config = new ConnectionConfig { DbType = dbType, IsAutoCloseConnection = true };

            if (dbType == DbType.MySql)
            {
                config.ConnectionString = $"Server={ip}{(port > 0 ? $":{port}" : "")};Database={dbName};Uid={userName};Pwd={password};Charset=utf8;SslMode=none";
            }
            if (dbType == DbType.SqlServer)
            {
                config.ConnectionString = $"Server={ip}{(port > 0 ? $",{port}" : "")};Database={dbName};Uid={userName};Pwd={password}";
            }
            if (dbType == DbType.Oracle)
            {
                config.ConnectionString = $"Data Source={ip}:{port}/{dbName};User Id={userName};Password={password};Pooling='true';Min Pool Size=1";
            }
            if (dbType == DbType.PostgreSQL)
            {
                config.ConnectionString = $"Host={ip};Port={port};Username={userName};Password={password};Database={dbName};ArrayNullabilityMode=Always;Pooling=true;Minimum Pool Size=1";
            }

            ISqlSugarClient db = new SqlSugarClient(config);

            if (!db.Ado.IsValidConnection())
            {
                throw new Exception($"连接 {typeCode} 失败");
            }

            return db;
        }
    }
}
