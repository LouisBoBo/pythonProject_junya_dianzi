using CI.Server.Infrastructure.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApi.Models.Extensions;

namespace CI.Server.Plugins.Common
{
    public class G
    {
        public static void Init()
        {
            SqlsugarSetup.QueryFiltering += SqlsugarSetup_QueryFiltering;

        }

        private static void SqlsugarSetup_QueryFiltering(SqlSugar.QueryFilterProvider obj)
        {
            var orgid = UserHelper.GetCurrUserEnterpriseOrigCID();
            if (orgid > 0)
            {
                //obj
                //  //.AddTableFilter<TBL_BD_WC>(p => p.CORG_CODE == orgid||p.CORG_CODE==0)
                //  ;
            }

        }


    }
}
