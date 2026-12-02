using SqlSugar;
using System;
using System.Linq;

namespace CI.Client.Plugins.UD.JY.FP.Package
{

    public class DBContext : IDBContext
    {
        #region  数据库处理
        public DBContext()
        {
        }
        public DateTime GetServerDatetime()
        {
            return DateTime.Now;
        }
        private SqlSugarClient mainDB;
        public SqlSugarClient MainDB
        {
            get
            {
                if (mainDB == null)
                {
                    mainDB = GetDB();
                }
                return mainDB;
            }
        }
        //static SqlSugarClient db;
        public SqlSugarClient GetDB()
        {
            //if (db == null)
            //{
            SqlSugarClient db = new SqlSugarClient(new ConnectionConfig() { ConnectionString = @"server=192.168.64.85;uid=sa;pwd=jydz@123456;database=CIMOM", DbType = DbType.SqlServer, IsAutoCloseConnection = true });

            db.Aop.OnLogExecuting = (sql, pars) =>//执行前事件
            {
              //  Program.Logger.WriteError(sql + "\r\n" + db.Utilities.SerializeObject(pars.ToDictionary(it => it.ParameterName, it => it.Value)));
            };
            db.Aop.OnLogExecuted = (sql, pars) => //SQL执行完事件
            {
                    //  Program.Logger.WriteDebug(sql + "\r\n" + db.Utilities.SerializeObject(pars.ToDictionary(it => it.ParameterName, it => it.Value)));
            };
            db.Aop.OnError = (exp) =>//执行SQL 错误事件
            {
                    //  Program.Logger.WriteError(exp.Message.ToString());
                };
            //  }
            return db;
        }

        private DateTime BeginTime { get; set; }
        private DateTime EndTime { get; set; }
        public void Begin(string des = "")
        {
            des = GetMethodInfo() + "||" + des;
            this.BeginTime = DateTime.Now;
           // Program.Logger.WriteError(des + "\r\nStartTime:  " + this.BeginTime.ToString() + "\r\n");
        }
        public void End(string des = "", bool isNew = true)
        {
            des = GetMethodInfo() + "||" + des;
            this.EndTime = DateTime.Now;
           // Program.Logger.WriteError(des + "\r\nEndTime:  " + this.EndTime.ToString() + "\r\nUseTime:  " + (this.EndTime - this.BeginTime).TotalSeconds + " Seconds \r\n");
            if (isNew)
            {
                this.BeginTime = DateTime.Now;
            }
        }
        public string GetMethodInfo()
        {
            string str = "";
            System.Diagnostics.StackTrace ss = new System.Diagnostics.StackTrace(true);
            if (ss != null)
            {
                System.Reflection.MethodBase mb = ss.GetFrame(2).GetMethod();
                if (mb != null)
                {
                    str = mb.DeclaringType.FullName + "." + mb.Name;
                }
            }
            return str;
        }
        public void ClearSqlClientCache()
        {
        }
        #endregion
    }

}
