using CI.Server.Infrastructure;
using CI.Server.Plugins.Common.Utils;
using CI.Server.Plugins.UD.JYDZ.Domain;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/JYDZ/[controller]/[action]")]
    public class EquipmentController : BaseRepository<TB_Equipment>
    {
        IConfiguration Cfg;
        public EquipmentController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            Cfg = configuration;
        }

        [HttpGet]
        public async Task<dynamic> GetList(string deptNo, string d001, string d002, string eName,  int pageIndex=1, int pageSize=100)
        {
            WebApiLogger.Write(nameof(EquipmentController), nameof(GetList), new { eName, deptNo, pageIndex, pageSize });
            return await new EquipmentDomain().GetList(DBProvider.MainDB, deptNo,d001,d002, eName, pageIndex, pageSize);
        }

        #region EquipmentMeasure
        [HttpGet]
        public async Task<dynamic> GetEquipmentMeasureList(string deptNo, string d001, string d002, string eName, int pageIndex = 1, int pageSize = 100)
        {
            WebApiLogger.Write(nameof(EquipmentController), nameof(GetEquipmentMeasureList), new { eName, deptNo, pageIndex, pageSize });
            return await new EquipmentDomain().GetEquipmentMeasureList(DBProvider.MainDB, deptNo, d001, d002, eName, pageIndex, pageSize);
        }
        [HttpGet]
        public dynamic GetEquipmentMeasure(long Id, string eNo)
        {
            WebApiLogger.Write(nameof(EquipmentController), nameof(GetEquipmentMeasure), new { Id, eNo });
            return new EquipmentDomain().GetEquipmentMeasure(DBProvider.MainDB, Id, eNo);
        }

        [HttpPost]
        public dynamic SaveEquipmentMeasure(EquipmentMeasureDto dto)
        {
            WebApiLogger.Write(nameof(EquipmentController), nameof(SaveEquipmentMeasure), new { dto });
            return new EquipmentDomain().SaveEquipmentMeasure(DBProvider.MainDB, dto, CurrentUserName);
        }
        #endregion

        [HttpGet]
        public dynamic GetTest(long Id)
        {
            EquipmentDomain domain = new EquipmentDomain();
            var data = domain.GetEquipmentMeasure(DBProvider.MainDB, Id, "");
            domain.SaveEquipmentMeasure(DBProvider.MainDB,data.Datas, CurrentUserName);
            return domain.GetEquipmentMeasure(DBProvider.MainDB, Id, "");
        }
    }
}
