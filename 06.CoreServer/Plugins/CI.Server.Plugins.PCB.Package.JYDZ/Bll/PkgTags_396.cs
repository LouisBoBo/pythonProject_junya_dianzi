using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using CI.Server.Plugins.PCB.Package.JYDZ.Interface;
using Microsoft.Extensions.Logging;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SharpYaml.Serialization.Logging;
using SqlSugar;
using System.Data;
using System.Text;




namespace CI.Server.Plugins.PCB.Package.JYDZ.Bll
{


    public class PkgTags_396:IPackage
    {

        private SqlSugarClient _db;
        public PkgTags_396(SqlSugarClient db)
        {
            _db = db;
        }

        public void SaveTemplateTags(List<VM_PACKAGE> pkgList, List<TBL_BD_FUNCTION> funcList)
        {
            
        }
    }
}
