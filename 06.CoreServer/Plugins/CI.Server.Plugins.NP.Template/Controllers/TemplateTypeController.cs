using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [Route("api/np/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "NP")]
    public class TemplateTypeController : BaseRepository<TBL_NP_TEMPLATE_TYPE>
    {
        public TemplateTypeController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public override async Task<FunctionResult> GetAll(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_NP_TEMPLATE_TYPE>()
                    .Where(a => (a.CTEMPLATE_TYPE_CODE + a.CTEMPLATE_TYPE_NAME).Contains(condition))
                    .OrderBy(a => a.CTEMPLATE_TYPE_CODE, SqlSugar.OrderByType.Asc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_NP_TEMPLATE_TYPE model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE>().Where(it => it.CTEMPLATE_TYPE_CODE == model.CTEMPLATE_TYPE_CODE).AnyAsync())
                {
                    fr.Content = $"编号{model.CTEMPLATE_TYPE_CODE}已存在!";
                    fr.Success = false;
                    return fr;
                }
                var datas = await DBProvider.MainDB.Insertable<TBL_NP_TEMPLATE_TYPE>(model).ExecuteCommandAsync();
                fr.Datas = datas;
                fr.Success = true;

            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_NP_TEMPLATE_TYPE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_NP_TEMPLATE_TYPE>(model).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "修改数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "修改成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 通过用户ID获取模板类型
        /// </summary>
        [HttpGet]
        public dynamic GetTemplateByUserId()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string user = CurrentUserName;
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE, TBL_NP_TEMPLATE_TYPE_PERMISSION>((a, b) => new object[] {
                    JoinType.Inner, a.CID==b.CTEMPLATE_TYPE_ID}).Where((a, b) => b.CUSER_ID == user)
                      .Select((a, b) => new TBL_NP_TEMPLATE_TYPE
                      {
                          CID = a.CID,
                          CTEMPLATE_TYPE_NAME = a.CTEMPLATE_TYPE_NAME
                      }).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 通过模板类型ID获取用户
        /// </summary>
        [HttpGet]
        public dynamic GetUserById(long typeId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE_PERMISSION, TBL_SYS_USER>(
                    (a, b) => new object[] { JoinType.Inner, a.CUSER_ID == b.CUSER_NAME })
                .Where(a => a.CTEMPLATE_TYPE_ID == typeId)
                .Select((a, b) => new
                {
                    a.CTEMPLATE_TYPE_ID,
                    b.CUSER_NAME,
                    b.CDISPLAY_NAME
                })
                .MergeTable().OrderBy(x => x.CUSER_NAME, OrderByType.Asc).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 移除用户（cid=0移除全部）
        /// </summary>
        [HttpGet]
        public dynamic DelUserById(long typeId, string userId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (userId != "0")
                {
                    TBL_NP_TEMPLATE_TYPE_PERMISSION model = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE_PERMISSION>()
                        .Where(x => x.CTEMPLATE_TYPE_ID == typeId && x.CUSER_ID == userId).First();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败，请刷新后重试！";
                        return rst;
                    }
                    int delCount = DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_TYPE_PERMISSION>(model).ExecuteCommand();
                    if (delCount < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Content = "删除成功！";
                }
                else
                {
                    int delCount = DBProvider.MainDB.Deleteable<TBL_NP_TEMPLATE_TYPE_PERMISSION>().Where(x => x.CTEMPLATE_TYPE_ID == typeId).ExecuteCommand();
                    if (delCount < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Content = "全部删除成功！";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 保存模板类型关联用户
        /// </summary>
        [HttpPost]
        public FunctionResult Save(List<TBL_NP_TEMPLATE_TYPE_PERMISSION> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据为空，保存失败！";
                    return rst;
                }
                List<TBL_NP_TEMPLATE_TYPE_PERMISSION> datas = new List<TBL_NP_TEMPLATE_TYPE_PERMISSION>();
                foreach (var item in list)
                {
                    if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE_PERMISSION>().Where(x => x.CTEMPLATE_TYPE_ID == item.CTEMPLATE_TYPE_ID && x.CUSER_ID == item.CUSER_ID).Any())
                    {
                        TBL_NP_TEMPLATE_TYPE_PERMISSION model = new TBL_NP_TEMPLATE_TYPE_PERMISSION();
                        model.CTEMPLATE_TYPE_ID = item.CTEMPLATE_TYPE_ID;
                        model.CUSER_ID = item.CUSER_ID;
                        datas.Add(model);
                    }
                }
                DBProvider.MainDB.Insertable<TBL_NP_TEMPLATE_TYPE_PERMISSION>(datas).ExecuteCommand();
                rst.Content = "保存成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
    }
}
