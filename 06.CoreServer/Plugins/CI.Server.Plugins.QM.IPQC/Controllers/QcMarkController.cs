using CI.Server.Infrastructure;
using CI.Server.Plugins.QM.IPQC;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class QcMarkController : BaseRepository<TBL_QC_MARK>
    {
        public QcMarkController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<dynamic> CSave(TBL_QC_MARK model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CUSER_NAME))
                {
                    rst.Success = false;
                    rst.Content = $"人员不能为空";
                    return rst;
                }
                using (var db = DBProvider.MainDB)
                {
                    var user = await db.Queryable<TBL_SYS_USER>()
                        .FirstAsync(e => e.CUSER_NAME == model.CUSER_NAME);
                    if (user == null)
                    {
                        rst.Success = false;
                        rst.Content = $"未找到人员：{model.CUSER_NAME}";
                        return rst;
                    }

                    var result = db.Insertable(model).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "操作失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "操作成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        [HttpPost]
        public async Task<FunctionResult> CDelete(List<long> ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (ids.Count < 0)
                {
                    rst.Success = false;
                    rst.Content = "未提交任何数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QC_MARK>().Where(x => ids.Contains(x.CID)).ToListAsync();
                if (datas.Count > 0)
                {
                    var result = await DBProvider.MainDB.Deleteable<TBL_QC_MARK>(datas).ExecuteCommandAsync();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "操作失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "操作成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> CGetList(string condition, string tripType, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;

                    var data = await db.Queryable<TBL_QC_MARK>()
                        .LeftJoin<TBL_SYS_USER>((a, b) => a.CUSER_CREATED == b.CUSER_NAME)
                        .WhereIF(!string.IsNullOrWhiteSpace(condition), (a, b) =>
                        (SqlFunc.IsNull(a.CUSER_NAME, "") + SqlFunc.IsNull(a.CEQTMP, "") + SqlFunc.IsNull(a.CLOT, "") + SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)
                        )
                        .WhereIF(!string.IsNullOrWhiteSpace(tripType), (a, b) => a.CTRIP_TYPE == tripType)
                        .OrderByDescending((a, b) => a.CID)
                        .Select((a, b) => new TBL_QC_MARK
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CDISPLAY_NAME = b.CDISPLAY_NAME
                        }).ToPageListAsync(pageIndex, pageSize, totalCount);
                    
                    rst.Datas = data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "操作成功";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

    }
}
