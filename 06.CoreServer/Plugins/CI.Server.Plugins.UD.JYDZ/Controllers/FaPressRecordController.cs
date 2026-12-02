using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Domain.Enums;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Plugins.UD.JYDZ.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 内层与层压FA制作记录。发起、审批、查询和按原表导出。
    /// </summary>
    [Route("api/JYDZ/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class FaPressRecordController : BaseRepository<TBL_FA_PRESS_RECORD>
    {
        private readonly IStorageService _storageService;

        /// <summary>
        /// 创建控制器。
        /// </summary>
        public FaPressRecordController(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IStorageService storageService)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            _storageService = storageService;
        }

        /// <summary>
        /// 查询当前账号发起的记录。
        /// </summary>
        /// <param name="query">日期、完成情况、料号、FA型号、分页</param>
        /// <returns>列表 Datas，总行数 TotalRows</returns>
        [HttpPost]
        public async Task<FunctionResult> GetMyList(FaPressQueryDto query)
        {
            return await Run(async domain =>
            {
                var data = await domain.QueryMyAsync(query ?? new FaPressQueryDto(), await CurrentUserAsync());
                return (data.rows, data.total);
            });
        }

        /// <summary>
        /// 查询当前角色待办。化验室、品质、工艺和三个部门经理都在这个接口取数。
        /// </summary>
        /// <param name="query">日期、料号、FA型号、分页</param>
        /// <returns>待办列表</returns>
        [HttpPost]
        public async Task<FunctionResult> GetApproveList(FaPressQueryDto query)
        {
            return await Run(async domain =>
            {
                var data = await domain.QueryApproveAsync(query ?? new FaPressQueryDto(), await CurrentUserAsync());
                return (data.rows, data.total);
            });
        }

        /// <summary>
        /// 查询全部记录。
        /// </summary>
        /// <param name="query">日期、完成情况、料号、FA型号、发起人、环节、分页</param>
        /// <returns>查询列表</returns>
        [HttpPost]
        public async Task<FunctionResult> GetQueryList(FaPressQueryDto query)
        {
            return await Run(async domain =>
            {
                var data = await domain.QueryAllAsync(query ?? new FaPressQueryDto());
                return (data.rows, data.total);
            });
        }

        /// <summary>
        /// 读取一张记录的全部填写内容和流转记录。
        /// </summary>
        /// <param name="id">主表主键</param>
        /// <returns>明细</returns>
        [HttpGet]
        public async Task<FunctionResult> GetDetail(long id)
        {
            var result = new FunctionResult();
            try
            {
                result.Datas = await new FaPressRecordDomain(DBProvider.MainDB).GetDetailAsync(id);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 保存或提交发起资料。Submit 为 true 时提交到化验室。
        /// </summary>
        /// <param name="dto">基础资料、压板结构图片、压板厚度</param>
        /// <returns>主表主键</returns>
        [HttpPost]
        public async Task<FunctionResult> SaveLaunch(FaPressSaveDto dto)
        {
            var result = new FunctionResult();
            try
            {
                result.Datas = await new FaPressRecordDomain(DBProvider.MainDB).SaveLaunchAsync(dto, await CurrentUserAsync());
                result.Success = true;
                result.Content = dto.Submit ? "提交成功。" : "保存成功。";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 办理当前环节。服务端按单据当前环节决定写哪些字段。
        /// </summary>
        /// <param name="dto">当前环节要提交的内容</param>
        /// <returns>办理结果</returns>
        [HttpPost]
        public async Task<FunctionResult> Approve(FaPressSaveDto dto)
        {
            var result = new FunctionResult();
            try
            {
                await new FaPressRecordDomain(DBProvider.MainDB).ApproveAsync(dto, await CurrentUserAsync());
                result.Success = true;
                result.Content = "提交成功。";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 驳回到前面的环节。必须带退回环节和意见。
        /// </summary>
        /// <param name="dto">主键、退回环节、意见</param>
        /// <returns>驳回结果</returns>
        [HttpPost]
        public async Task<FunctionResult> Reject(FaPressSaveDto dto)
        {
            var result = new FunctionResult();
            try
            {
                await new FaPressRecordDomain(DBProvider.MainDB).RejectAsync(dto, await CurrentUserAsync());
                result.Success = true;
                result.Content = "已驳回。";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 按料号查询档案，带出版本、规格和层数。
        /// </summary>
        /// <param name="condition">料号或名称</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns>料号列表</returns>
        [HttpGet]
        public async Task<FunctionResult> GetItems(string? condition, int pageIndex = 1, int pageSize = 20)
        {
            return await Run(async domain =>
            {
                var data = await domain.GetItemsAsync(condition, pageIndex, pageSize);
                return (data.rows, data.total);
            });
        }

        /// <summary>
        /// 按料号和版本从 ERP MI 带出表上能对上的资料。
        /// </summary>
        /// <param name="itemNo">料号</param>
        /// <param name="version">版本</param>
        /// <returns>FA型号、排版、板料、介质厚度、压板厚度、程序号、半固化片、靶距和叠层</returns>
        [HttpGet]
        public FunctionResult GetMi(string itemNo, string? version)
        {
            var result = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(itemNo)) throw new Exception("请选择料号。");
                result.Datas = new FaPressRecordDomain(DBProvider.MainDB).GetMi(DBProvider.GetDB("ERPDB"), itemNo, version);
                result.Success = true;
                if (result.Datas == null) result.Content = "ERP中未找到该料号版本的MI。";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 读取固定压板程序号。参数来自压合压机作业指导书 6.4，不查程序表。
        /// </summary>
        /// <returns>程序号</returns>
        [HttpGet]
        public async Task<FunctionResult> GetPrograms()
        {
            var result = new FunctionResult();
            try
            {
                result.Datas = await new FaPressRecordDomain(DBProvider.MainDB).GetProgramsAsync();
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 读取一个程序号对应的温度、压力、时间和冷压参数。
        /// </summary>
        /// <param name="id">程序主键</param>
        /// <returns>程序步骤</returns>
        [HttpGet]
        public async Task<FunctionResult> GetProgram(long id)
        {
            var result = new FunctionResult();
            try
            {
                result.Datas = await new FaPressRecordDomain(DBProvider.MainDB).GetProgramAsync(id);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 查询当前用户命中的办理角色。角色编码来自字典 FARole，发起不在这里控制。
        /// </summary>
        /// <param name="userName">登录账号，不传时取当前登录人</param>
        /// <returns>角色编码和名称</returns>
        [HttpGet]
        public async Task<FunctionResult> GetUserRole(string? userName)
        {
            var result = new FunctionResult();
            try
            {
                var account = string.IsNullOrWhiteSpace(userName) ? Account() : userName.Trim();
                result.Datas = await new FaPressRecordDomain(DBProvider.MainDB).GetUserRoleAsync(account);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 上传压板结构图片到 MinIO，返回相对路径和访问地址。
        /// </summary>
        /// <param name="formFile">图片文件</param>
        /// <returns>CFILE_PATH 相对路径，CURL 访问地址</returns>
        [HttpPost]
        public async Task<FunctionResult> UploadStructure([FromForm] IFormFile formFile)
        {
            var result = new FunctionResult();
            try
            {
                if (formFile == null || formFile.Length == 0) throw new Exception("请选择压板结构图片。");
                // 公开访问只放开了 attaches。按原文件名保存会命中旧记录，仍指向不可访问的目录。
                var extension = Path.GetExtension(formFile.FileName);
                if (string.IsNullOrWhiteSpace(extension)) extension = ".png";
                var storedName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + extension.ToLowerInvariant();
                await using var stream = formFile.OpenReadStream();
                var storedFile = new FormFile(stream, 0, formFile.Length, "formFile", storedName)
                {
                    Headers = formFile.Headers,
                    ContentType = string.IsNullOrWhiteSpace(formFile.ContentType) ? "image/png" : formFile.ContentType
                };
                var path = await _storageService.SaveFile(storedFile, "attaches", StorageTypeEnum.MinIO);
                var endpoint = Configuration.GetSection("Minio:Endpoint").Value?.Trim();
                var secure = string.Equals(Configuration.GetSection("Minio:IsSecure").Value, "true", StringComparison.OrdinalIgnoreCase);
                var fullPath = string.IsNullOrWhiteSpace(endpoint)
                    ? path.CFILE_PATH
                    : $"{(secure ? "https" : "http")}://{endpoint}/{path.CFILE_PATH}";
                result.Datas = new { CFILE_PATH = path.CFILE_PATH, CURL = fullPath };
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 按 CA-FW-ME070-01 模板导出一张记录。文件用 base64 放在 Datas，避免下载流被包装成乱码。
        /// </summary>
        /// <param name="id">主表主键</param>
        /// <returns>Datas 为 xls 的 base64，Content 为文件名</returns>
        [HttpGet]
        public async Task<FunctionResult> Export(long id)
        {
            var result = new FunctionResult();
            try
            {
                var bytes = await new FaPressRecordDomain(DBProvider.MainDB).ExportAsync(id);
                result.Success = true;
                result.Datas = Convert.ToBase64String(bytes);
                result.Content = $"内层与层压FA制作记录表_{id}.xls";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>列表类接口的统一成功和失败返回。</summary>
        private async Task<FunctionResult> Run<T>(Func<FaPressRecordDomain, Task<(List<T> rows, int total)>> action)
        {
            var result = new FunctionResult();
            try
            {
                var data = await action(new FaPressRecordDomain(DBProvider.MainDB));
                result.Datas = data.rows;
                result.TotalRows = data.total;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>当前登录账号。取不到时沿用测试架流程的默认账号，避免本地调试没有身份。</summary>
        private string Account()
        {
            var account = CurrentUserName?.Trim().ToLower();
            return string.IsNullOrEmpty(account) || account == "unknown" || account == "undefined" ? "00000001" : account;
        }

        /// <summary>
        /// 当前登录人姓名。按账号查用户表的显示名。
        /// 身份声明里带 name 的经常是用户主键，那一串数字不能当姓名。
        /// </summary>
        private async Task<FaPressUserDto> CurrentUserAsync()
        {
            var account = Account();
            var names = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && x.CUSER_NAME.ToLower() == account)
                .Select(x => x.CDISPLAY_NAME)
                .Take(1)
                .ToListAsync();
            var name = names.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(name))
            {
                var claim = HttpContext?.User?.Claims.FirstOrDefault(x =>
                    x.Type.Equals("name", StringComparison.OrdinalIgnoreCase)
                    || x.Type.EndsWith("/name", StringComparison.OrdinalIgnoreCase))?.Value;
                if (!string.IsNullOrWhiteSpace(claim) && claim != "undefined" && !claim.All(char.IsDigit))
                    name = claim;
            }
            return new FaPressUserDto
            {
                Account = account,
                DisplayName = string.IsNullOrWhiteSpace(name) ? account : name
            };
        }
    }
}
