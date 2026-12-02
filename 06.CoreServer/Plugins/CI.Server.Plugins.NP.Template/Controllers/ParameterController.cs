using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [Route("api/np/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "NP")]
    public class ParameterController : BaseRepository<TBL_MI_PARAM>
    {
        public ParameterController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取参数数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetParamDatas(int type, string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PARAM>()
                    .WhereIF(type > 0, x => x.CTYPE == type)
                    .Where(x => (SqlFunc.IsNull(x.CPARAM_CODE, "") + SqlFunc.IsNull(x.CPARAM_NAME, "") + SqlFunc.IsNull(x.CPARAM_DESC, "")).Contains(condition))
                    .OrderByDescending(x => x.CDATETIME_CREATED).ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.Datas = datas;
                rst.TotalRows = totalCount;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }



        /// <summary>
        /// 新增参数
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddParams(List<TBL_MI_PARAM> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有提交任何一条数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PARAM>().ToListAsync();
                foreach (var item in list)
                {
                    var data = datas.FirstOrDefault(x => x.CPARAM_CODE == item.CPARAM_CODE);
                    if (data != null)
                    {
                        rst.Success = false;
                        rst.Content = "编码" + data.CPARAM_CODE + "在系统中已经存在！";
                        return rst;
                    }
                }
                var result = DBProvider.MainDB.Insertable<TBL_MI_PARAM>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "添加失败！";
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新参数
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateParams(TBL_MI_PARAM model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_MI_PARAM>().FirstAsync(x => x.CID == model.CID);
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到这条数据！";
                    return rst;
                }
                var result = DBProvider.MainDB.Updateable<TBL_MI_PARAM>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新失败！";
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除参数
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteParams(List<TBL_MI_PARAM> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有提交任何一条数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PARAM>().ToListAsync();
                foreach (var item in list)
                {
                    var data = datas.FirstOrDefault(x => x.CPARAM_CODE == item.CPARAM_CODE);
                    if (data == null)
                    {
                        rst.Success = false;
                        rst.Content = "编码" + item.CPARAM_CODE + "在系统中不存在，删除操作失败！";
                        return rst;
                    }
                }
                var ids = list.Select(x => x.CID).ToList();
                var links = await DBProvider.MainDB.Queryable<TBL_MI_PARAM_SCRIPT_LINK>().Where(x => ids.Contains(x.CPARAM_ID)).ToListAsync();
                var db = DBProvider.MainDB;
                db.BeginTran();
                try
                {
                    var result = DBProvider.MainDB.Deleteable<TBL_MI_PARAM>(list).ExecuteCommand();
                    if (result < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "删除参数表数据失败！";
                        return rst;
                    }
                    if (links.Count > 0)
                    {
                        var result1 = DBProvider.MainDB.Deleteable<TBL_MI_PARAM_SCRIPT_LINK>(links).ExecuteCommand();
                        if (result1 < 1)
                        {
                            db.RollbackTran();
                            rst.Success = false;
                            rst.Content = "删除参数和脚本关联表数据失败！";
                            return rst;
                        }
                    }
                }
                catch (Exception ex)
                {
                    db.RollbackTran();
                    rst.Success = false;
                    rst.Content = ex.Message;
                }

                db.CommitTran();
                rst.Success = true;
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取脚本数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetScriptDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_SCRIPT>().Where(x => (SqlFunc.IsNull(x.CDB_TYPE, "") + SqlFunc.IsNull(x.CSCRIPT, "")).Contains(condition))
                    .OrderByDescending(x => x.CDATETIME_CREATED).ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.Datas = datas;
                rst.TotalRows = totalCount;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 新增脚本
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddScripts(List<TBL_MI_SCRIPT> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有提交任何一条数据！";
                    return rst;
                }
                var result = await DBProvider.MainDB.Insertable<TBL_MI_SCRIPT>(list).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "添加失败！";
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新脚本
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateScript(TBL_MI_SCRIPT model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_MI_SCRIPT>().FirstAsync(x => x.CID == model.CID);
                if (data == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到这条数据！";
                    return rst;
                }
                var result = DBProvider.MainDB.Updateable<TBL_MI_SCRIPT>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新失败！";
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除脚本
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteScripts(List<TBL_MI_SCRIPT> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有提交任何一条数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_SCRIPT>().ToListAsync();
                foreach (var item in list)
                {
                    var data = datas.FirstOrDefault(x => x.CID == item.CID);
                    if (data == null)
                    {
                        rst.Success = false;
                        rst.Content = "ID为" + item.CID.ToString() + "的数据在系统中不存在，删除操作失败！";
                        return rst;
                    }
                }
                var ids = list.Select(x => x.CID).ToList();
                var links = await DBProvider.MainDB.Queryable<TBL_MI_PARAM_SCRIPT_LINK>().Where(x => ids.Contains(x.CSCRIPT_ID)).ToListAsync();
                var db = DBProvider.MainDB;
                db.BeginTran();
                try
                {
                    var result = DBProvider.MainDB.Deleteable<TBL_MI_SCRIPT>(list).ExecuteCommand();
                    if (result < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "删除脚本表数据失败！";
                        return rst;
                    }
                    if (links.Count > 0)
                    {
                        var result1 = DBProvider.MainDB.Deleteable<TBL_MI_PARAM_SCRIPT_LINK>(links).ExecuteCommand();
                        if (result1 < 1)
                        {
                            db.RollbackTran();
                            rst.Success = false;
                            rst.Content = "删除参数和脚本关联表数据失败！";
                            return rst;
                        }
                    }
                }
                catch (Exception ex)
                {
                    db.RollbackTran();
                    rst.Success = false;
                    rst.Content = ex.Message;
                }

                db.CommitTran();
                rst.Success = true;
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取脚本的关联数据
        /// </summary>
        /// <param name="scriptId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetLinksByScript(long scriptId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PARAM_SCRIPT_LINK, TBL_MI_PARAM>((a, b) => new object[] { JoinType.Inner, a.CPARAM_ID == b.CID }).Where((a, b) => a.CSCRIPT_ID == scriptId)
                    .Select((a, b) => new TBL_MI_PARAM_SCRIPT_LINK { CID = SqlFunc.GetSelfAndAutoFill(a.CID), CPARAM_CODE = b.CPARAM_CODE, CPARAM_NAME = b.CPARAM_NAME, CPARAM_DESC = b.CPARAM_DESC }).ToListAsync();
                rst.Datas = datas;
                rst.TotalRows = totalCount;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 新增脚本和参数关联
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddLinks(List<TBL_MI_PARAM_SCRIPT_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有提交任何一条数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PARAM_SCRIPT_LINK>().Where(x => x.CSCRIPT_ID == list[0].CSCRIPT_ID).ToListAsync();

                foreach (var item in list)
                {
                    var data = datas.FirstOrDefault(x => x.CPARAM_ID == item.CPARAM_ID);
                    if (data != null)
                    {
                        rst.Success = false;
                        rst.Content = "参数编码" + data.CVALUE + "在系统中已经和这个脚本绑定，不能重复绑定！";
                        return rst;
                    }
                }
                var result = await DBProvider.MainDB.Insertable<TBL_MI_PARAM_SCRIPT_LINK>(list).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "添加失败！";
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除关联
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteLinks(List<TBL_MI_PARAM_SCRIPT_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有提交任何一条数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_MI_PARAM_SCRIPT_LINK>().ToListAsync();
                foreach (var item in list)
                {
                    var data = datas.FirstOrDefault(x => x.CID == item.CID);
                    if (data == null)
                    {
                        rst.Success = false;
                        rst.Content = "ID为" + item.CID.ToString() + "的数据在系统中不存在，删除操作失败！";
                        return rst;
                    }
                }

                var result = DBProvider.MainDB.Deleteable<TBL_MI_PARAM_SCRIPT_LINK>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除数据失败！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "删除成功！";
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
