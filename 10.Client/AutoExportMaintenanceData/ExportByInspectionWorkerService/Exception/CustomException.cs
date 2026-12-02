using System;
using System.Collections.Generic;
using System.Text;

namespace ExportByInspectionWorkerService
{
    public class CustomException:Exception
    {
        /// <summary>
        /// 是否是调用API异常
        /// </summary>
        public bool IsInvokeApi { get { return isInvokeApi; } }
        private bool isInvokeApi = false;
        private CustomException()
        {
            isInvokeApi = false;
        }
        public CustomException(string message) : base(message)
        {
            isInvokeApi = false;
        }
        public CustomException(string message, Exception inner) : base(message, inner)
        {
            isInvokeApi = false;
        }

        public CustomException(string message, bool isInvokeApi) : base(message)
        {
            this.isInvokeApi = isInvokeApi;
        }
        public CustomException(string message, Exception inner, bool isInvokeApi) : base(message, inner)
        {
            this.isInvokeApi = isInvokeApi;
        }

    }

    /// <summary>
    /// 共享目录连接异常类
    /// </summary>
    public class ShareDirException : Exception
    {
      
        private ShareDirException()
        {
            
        }
        public ShareDirException(string message) : base(message)
        {
           
        }
        public ShareDirException(string message, Exception inner) : base(message, inner)
        {
            
        }
    }

    public class SqlException : Exception
    {
        private SqlException() { }
        public string Sql { set; get; }
        public List<string> SqlList { set; get; }
        public SqlException(string message) : base(message) { }
        public SqlException(string message,string sql) : base(message) {
            this.Sql = sql;
        }
        public SqlException(string message, string sql, Exception inner) : base(message, inner) {
            this.Sql = sql;
        }


        public SqlException(string message, List<string> sqls) : base(message)
        {
            this.SqlList = sqls;
        }
        public SqlException(string message, List<string> sqls, Exception inner) : base(message, inner)
        {
            this.SqlList = sqls;
        }

    }

    public class ReCalcuteOeeException : Exception
    {
        private DateTime _reCalOeeHour = DateTime.Today.AddDays(-1);
        public DateTime ReCalOeeHour { get { return _reCalOeeHour; } }
        private ReCalcuteOeeException()
        {

        }
        public ReCalcuteOeeException(string message,DateTime reCalOeeHour) : base(message)
        {
            _reCalOeeHour = reCalOeeHour;
        }

    }
}
