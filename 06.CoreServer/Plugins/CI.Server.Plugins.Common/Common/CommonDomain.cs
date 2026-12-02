using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.Common.Dto;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Common
{
    public class CommonDomain
    {
        private SqlSugarClient DB;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="db">DBProvider.MainDB</param>
        public CommonDomain(SqlSugarClient db)
        {
            DB = db;
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="userNo"></param>
        /// <returns></returns>
        public DataTable GetUserInfo(string userNo)
        {
            DataTable dt = new DataTable();

            dt = DB.Ado.GetDataTable(@"select * from TBL_SYS_USER(nolock) where CUSER_NAME=@UserNo",
                new SugarParameter("@UserNo", userNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50)
            );

            return dt;
        }

        /// <summary>
        /// 获取字典
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        public dynamic GetDictionaryList(string parent)
        {
            return DB.Queryable<TBL_SYS_DICTIONARY>()
                .Where(a => a.CPARENT.Equals(parent))
                .OrderBy(c => new { c.CPARENT, c.CDATETIME_CREATED })
                .Select(b => new
                {
                    b.CPARENT,
                    b.CDIC_CODE,
                    b.CDIC_NAME
                })
                .ToList();
        }

        /// <summary>
        /// 获取部门
        /// </summary>
        /// <returns></returns>
        public dynamic GetDeptList()
        {
            return DB.Ado.SqlQuery<DepartmentDto>(@"
                select 
                DeptNo=CWC_No,DeptName=CWC_Name 
                from TBL_BD_WC 
                where CWC_TYPE='6496675981754373' 
                order by CWC_Name
            ");
        }
    }
}
