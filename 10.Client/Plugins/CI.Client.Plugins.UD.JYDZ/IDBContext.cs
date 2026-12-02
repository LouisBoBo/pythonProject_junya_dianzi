using SqlSugar;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    public interface IDBContext
    {
        #region  数据库处理
        SqlSugarClient GetDB();
        SqlSugarClient MainDB { get;   }
        void Begin(string des = "");
        void End(string des = "", bool isNew = true);
        void ClearSqlClientCache();
        #endregion
    }
}
