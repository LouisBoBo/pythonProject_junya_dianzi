using CI.Server.Infrastructure;
using CI.Server.Plugins.Common.Utils;
using CI.Server.Plugins.UD.JYDZ.Domain;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/JYDZ/[controller]/[action]")]
    public class EquipmentCheckController : BaseRepository<TB_EquipmentCheck>
    {
        IConfiguration Cfg;
        public EquipmentCheckController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            Cfg = configuration;
        }

        [HttpGet]
        public dynamic GetList(long pId)
        {
            WebApiLogger.Write(nameof(EquipmentCheckController), nameof(GetList), new { pId });
            return new EquipmentCheckDomain().GetList(DBProvider.MainDB, pId);
        }

        [HttpPost]
        public dynamic Save(TB_EquipmentCheck dto)
        {
            WebApiLogger.Write(nameof(EquipmentCheckController), nameof(Save), new { dto });
            return new EquipmentCheckDomain().Save(DBProvider.MainDB, dto, CurrentUserName);
        }

        [HttpPost]
        public dynamic UploadFiles(IFormFile formFile)
        {
            FunctionResult rst=new FunctionResult();
            string cid= YitIdHelper.NextId().ToString();
            string filePath = $@"EquipmentCheck\{DateTime.Now.ToString("yyyy-MM-dd")}\";
            FileHelper.SaveFile(filePath, $"{cid}{Path.GetExtension(formFile.FileName)}", formFile);
            filePath = $@"{filePath}{cid}{Path.GetExtension(formFile.FileName)}";
            rst.Datas = cid;
            rst.Content = filePath;
            return rst;
        }

        [HttpGet]
        public dynamic DownloadFiles(long id)
        {
            WebApiLogger.Write(nameof(EquipmentCheckController), nameof(DownloadFiles), new { id });
            return new EquipmentCheckDomain().DownloadFiles(DBProvider.MainDB, id);
        }

        [HttpGet]
        public dynamic Delete(long pId)
        {
            WebApiLogger.Write(nameof(EquipmentCheckController), nameof(Delete), new { pId });
            return new EquipmentCheckDomain().Delete(DBProvider.MainDB, pId);
        }
    }
}
