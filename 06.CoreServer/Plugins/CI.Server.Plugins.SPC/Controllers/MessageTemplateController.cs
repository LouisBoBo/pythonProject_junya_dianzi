using CI.Server.Infrastructure;
using CI.Server.Plugins.DSM;
using CI.Server.Plugins.SPC.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 预警消息模板
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class MessageTemplateController : BaseRepository<TBL_UD_DF_WARNING_MESSAGE_TEMPLATE>
    {
        public MessageTemplateController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取消息模板
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, int start, int length)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalNumber = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_WARNING_MESSAGE_TEMPLATE>()
                    .LeftJoin<TBL_UD_DF_WARNING_MODULE>((a, b) => a.CTEMPLATE_TYPE == b.CCODE)
                    .Where((a, b) => a.CTITLE.Contains(condition) || a.CSUB_TITLE.Contains(condition) || a.CCONTENT.Contains(condition))
                    .OrderBy((a, b) => a.CCODE, OrderByType.Asc)
                    .Select((a, b) => new TBL_UD_DF_WARNING_MESSAGE_TEMPLATE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTEMPLATE_TYPE_NAME = b.CNAME
                    })
                    .ToOffsetPageAsync(start, length, totalNumber);

                rst.Datas = datas;
                rst.TotalRows = totalNumber;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 添加消息模板
        /// </summary>
        /// <param name="model">消息模板实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_UD_DF_WARNING_MESSAGE_TEMPLATE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CCODE))
                {
                    throw new Exception("添加失败，模板编号不能为空！");
                }
                if (await DBProvider.MainDB.Queryable<TBL_UD_DF_WARNING_MESSAGE_TEMPLATE>().AnyAsync(t => t.CCODE == model.CCODE))
                {
                    throw new Exception("添加失败，模板编号不能重复！");
                }
                rst.TotalRows = await DBProvider.MainDB.Insertable(model).ExecuteCommandAsync();
                rst.Content = "添加消息模板成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新消息模板
        /// </summary>
        /// <param name="model">消息模板实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_UD_DF_WARNING_MESSAGE_TEMPLATE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.TotalRows = await DBProvider.MainDB.Updateable(model).ExecuteCommandAsync();
                rst.Content = "更新消息模板成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据ID删除消息模板
        /// </summary>
        /// <param name="model">消息模板实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Delete(TBL_UD_DF_WARNING_MESSAGE_TEMPLATE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.TotalRows = await DBProvider.MainDB.Deleteable(model).ExecuteCommandAsync();
                rst.Content = "删除消息模板成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取数据集模型字段列表
        /// </summary>
        /// <param name="dataSetId">数据集ID</param>
        [HttpGet]
        public async Task<FunctionResult> GetModels(long dataSetId)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var list = await DBProvider.ConfigDB
                    .Queryable<TBL_MD_DATASET_MODEL>()
                    .Where(a => a.CDATASET_ID == dataSetId)
                    .OrderBy(a => a.CCOLUMN_SEQ)
                    .ToListAsync();

                fr.Datas = list;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }
    }
}
