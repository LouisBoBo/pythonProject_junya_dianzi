using CI.Server.Infrastructure;
using CI.Server.Plugins.PCB.CNC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CI.Server.Plugins.PCB.CNC.Controllers
{
    [Route("api/cnc/[controller]/[action]")]
    public class CollectionController : BaseRepository<TBL_EAP_DEVICE_DATA_COLLECTION>
    {
        public CollectionController(IUnitOfWork unitOfWork,
          IHttpContextAccessor httpContext,
          IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Insertdata([FromBody] List<TBL_EAP_DEVICE_DATA_COLLECTION> models)
        {
            FunctionResult rst = new FunctionResult();
            int successcount = 0;
            int falsecount = 0;

            try
            {
                if (models == null || models.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "参数不能为空";
                    return rst;
                }

                // 分组：有效和无效数据
                var invalidModels = new List<(int Index, string Reason)>();
                var validModels = new List<TBL_EAP_DEVICE_DATA_COLLECTION>();

                for (int i = 0; i < models.Count; i++)
                {
                    var model = models[i];

                    if (string.IsNullOrEmpty(model.CWC_NO))
                    {
                        invalidModels.Add((i + 1, "设备编号不能为空"));
                        continue;
                    }
                    if (string.IsNullOrEmpty(model.CITEM_NO))
                    {
                        invalidModels.Add((i + 1, "产品型号不能为空"));
                        continue;
                    }
                    if (string.IsNullOrEmpty(model.CPROJIECT_NAME))
                    {
                        invalidModels.Add((i + 1, "采集项目名称不能为空"));
                        continue;
                    }
                    validModels.Add(model);
                }

                falsecount = invalidModels.Count;

                // 批量插入
                if (validModels.Count > 0)
                {
                    var db = DBProvider.MainDB;
                    {
                        try
                        {
                            db.Ado.BeginTran();

                            successcount = await db.Insertable(validModels).ExecuteCommandAsync();

                            // 检查是否全部插入成功
                            if (successcount < validModels.Count)
                            {
                                falsecount += (validModels.Count - successcount);
                            }

                            db.Ado.CommitTran();
                        }
                        catch (Exception ex)
                        {
                            db.Ado.RollbackTran();
                            falsecount += validModels.Count; // 所有都失败
                            throw new Exception($"数据库操作失败: {ex.Message}");
                        }
                    }
                }

                // 构建结果消息
                var message = $"处理完成。总数: {models.Count}，成功: {successcount}，失败: {falsecount}";

                if (invalidModels.Count > 0)
                {
                    var errorDetails = invalidModels
                        .Take(3)
                        .Select(x => $"第{x.Index}条:{x.Reason}");
                    message += $"。验证失败: {string.Join("; ", errorDetails)}";
                }

                rst.Success = successcount > 0;
                rst.Content = message;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = $"系统错误: {ex.Message}";
            }

            return rst;
        }


    }
}
