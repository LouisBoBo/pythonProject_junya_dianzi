using CI.Server.Infrastructure;
using CI.Server.Plugins.SPC.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 预警管理人员岗位名单
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class PositionUserController : BaseRepository<TBL_UD_DF_POSITION_USER>
    {
        public PositionUserController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取预警管理人员岗位名单列表
        /// </summary>
        /// <param name="condition">查询关键字或高级查询json字符串</param>
        /// <param name="start">页码</param>
        /// <param name="length">每页记录数</param>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, int start, int length)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_UD_DF_POSITION_USER, TBL_BD_WC, TBL_BD_WC, TBL_BD_WC, TBL_BD_PROCESS, TBL_UD_DF_WARNING_MODULE, TBL_BD_SUPPLIER>();

                exp.And((a, b, c, d, e, f, g) => a.CSTATE == "A" && (SqlFunc.IsNull(b.CWC_NO, "").Contains(condition) || SqlFunc.IsNull(b.CWC_NAME, "").Contains(condition) || SqlFunc.IsNull(c.CWC_NO, "").Contains(condition) || SqlFunc.IsNull(c.CWC_NAME, "").Contains(condition) || SqlFunc.IsNull(d.CWC_NO, "").Contains(condition) || SqlFunc.IsNull(d.CWC_NAME, "").Contains(condition) || SqlFunc.IsNull(e.CPROCESS_NO, "").Contains(condition) || SqlFunc.IsNull(e.CPROCESS_NAME, "").Contains(condition) || SqlFunc.IsNull(g.CSUPPLIER_NO, "").Contains(condition) || SqlFunc.IsNull(g.CSUPPLIER_NAME, "").Contains(condition)));

                RefAsync<int> totalNumber = 0;
                var list = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_POSITION_USER>()
                    .LeftJoin<TBL_BD_WC>((a, b) => a.CFACTORY_ID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => a.CWORKSHOP_ID == c.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => a.CLINE_ID == d.CID)
                    .LeftJoin<TBL_BD_PROCESS>((a, b, c, d, e) => a.CPROCESS_ID == e.CID)
                    .LeftJoin<TBL_UD_DF_WARNING_MODULE>((a, b, c, d, e, f) => a.CMODULE == f.CCODE)
                    .LeftJoin<TBL_BD_SUPPLIER>((a, b, c, d, e, f, g) => a.CSUPPLIER_ID == g.CID)
                    .Where(exp.ToExpression())
                    .OrderBy((a, b, c, d, e, f, g) => a.CMODULE, OrderByType.Asc)
                    .OrderBy((a, b, c, d, e, f, g) => a.CFACTORY_ID, OrderByType.Asc)
                    .OrderBy((a, b, c, d, e, f, g) => a.CWORKSHOP_ID, OrderByType.Asc)
                    .OrderBy((a, b, c, d, e, f, g) => a.CLINE_ID, OrderByType.Asc)
                    .OrderBy((a, b, c, d, e, f, g) => a.CPROCESS_ID, OrderByType.Asc)
                    .OrderBy((a, b, c, d, e, f, g) => a.CSUPPLIER_ID, OrderByType.Asc)
                    .Select((a, b, c, d, e, f, g) => new TBL_UD_DF_POSITION_USER
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CFACTORY_CODE = b.CWC_NAME,
                        CWORKSHOP_CODE = c.CWC_NAME,
                        CLINE_CODE = d.CWC_NAME,
                        CPROCESS_CODE = e.CPROCESS_NAME,
                        CMODULE_NAME = f.CNAME,
                        CSUPPLIER_CODE = g.CSUPPLIER_NAME,
                        CPOSITION_USER = SqlFunc.Subqueryable<TBL_UD_DF_POSITION_USER_LINK>().Where(x => x.CPOSITION_USER_ID == a.CID).ToList()
                    })
                    .ToOffsetPageAsync(start, length, totalNumber);

                if (list != null && list.Any())
                {
                    //区域岗位
                    var positions = await DBProvider.MainDB
                        .Queryable<TBL_UD_DF_REGION>()
                        .Where(a => a.CSTATE == "A")
                        .Select(a => new TBL_UD_DF_REGION
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CPOSITIONS = SqlFunc.Subqueryable<TBL_UD_DF_POSITION>().Where(x => x.CSTATE == "A" && x.CREGION_ID == a.CID).ToList()
                        })
                        .ToListAsync();
                    if (positions != null && positions.Any())
                    {
                        foreach (var item in list)
                        {
                            item.CDETAIL = new List<TBL_UD_DF_REGION>();
                            foreach (var t1 in positions)
                            {
                                var data1 = new TBL_UD_DF_REGION { CID = t1.CID, CCODE = t1.CCODE, CNAME = t1.CNAME, CDESC = t1.CDESC, CPOSITIONS = new List<TBL_UD_DF_POSITION>() };
                                foreach (var t2 in t1.CPOSITIONS)
                                {
                                    var data2 = new TBL_UD_DF_POSITION { CID = t2.CID, CCODE = t2.CCODE, CNAME = t2.CNAME, CDESC = t2.CDESC };
                                    if (item.CPOSITION_USER != null && item.CPOSITION_USER.Exists(t => t.CPOSITION_USER_ID == item.CID && t.CPOSITION_ID == t2.CID))
                                    {
                                        var user_id = item.CPOSITION_USER.Find(t => t.CPOSITION_USER_ID == item.CID && t.CPOSITION_ID == t2.CID)?.CUSER_ID;
                                        var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(t => t.CSTATE == "A" && t.CID == user_id).FirstAsync();
                                        if (user != null)
                                        {
                                            data2.CUSER_ID = user_id;
                                            data2.CUSER_NAME = user.CDISPLAY_NAME;
                                        }
                                    }
                                    data1.CPOSITIONS.Add(data2);
                                }
                                item.CDETAIL.Add(data1);
                            }
                        }
                    }

                    rst.Datas = list;
                    rst.TotalRows = totalNumber;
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
        /// 获取区域岗位列表
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetPositionList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_REGION>()
                    .Where(a => a.CSTATE == "A")
                    .Select(a => new TBL_UD_DF_REGION
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPOSITIONS = SqlFunc.Subqueryable<TBL_UD_DF_POSITION>().Where(x => x.CSTATE == "A" && x.CREGION_ID == a.CID).ToList()
                    })
                    .ToListAsync();

                rst.Datas = datas;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 添加预警管理人员岗位名单
        /// </summary>
        /// <param name="model">预警管理人员岗位名单信息</param>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_UD_DF_POSITION_USER model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var details = new List<TBL_UD_DF_POSITION_USER_LINK>();

                if (model.CDETAIL != null && model.CDETAIL.Any(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CUSER_ID != null)))
                {
                    details = model.CDETAIL
                        .Where(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CUSER_ID != null))
                        .SelectMany(t1 => t1.CPOSITIONS.Where(t => t.CUSER_ID != null).Select(t2 => new TBL_UD_DF_POSITION_USER_LINK
                        {
                            CPOSITION_USER_ID = model.CID,
                            CUSER_ID = t2.CUSER_ID,
                            CPOSITION_ID = t2.CID
                        }))
                        .ToList();
                }

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        if (details.Any())
                        {
                            await db.Insertable(details).ExecuteCommandAsync();
                        }

                        await db.Insertable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }
                rst.Content = "添加预警管理人员岗位名单成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新预警管理人员岗位名单
        /// </summary>
        /// <param name="model">预警管理人员岗位名单信息</param>
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_UD_DF_POSITION_USER model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var details = new List<TBL_UD_DF_POSITION_USER_LINK>();

                if (model.CDETAIL != null && model.CDETAIL.Any(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CUSER_ID != null)))
                {
                    details = model.CDETAIL
                        .Where(t => t.CPOSITIONS != null && t.CPOSITIONS.Any(t => t.CUSER_ID != null))
                        .SelectMany(t1 => t1.CPOSITIONS.Where(t => t.CUSER_ID != null).Select(t2 => new TBL_UD_DF_POSITION_USER_LINK
                        {
                            CPOSITION_USER_ID = model.CID,
                            CUSER_ID = t2.CUSER_ID,
                            CPOSITION_ID = t2.CID
                        }))
                        .ToList();
                }

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        await db.Deleteable<TBL_UD_DF_POSITION_USER_LINK>().Where(t => t.CPOSITION_USER_ID == model.CID).ExecuteCommandAsync();

                        if (details.Any())
                        {
                            await db.Insertable(details).ExecuteCommandAsync();
                        }

                        await db.Updateable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }
                rst.Content = "更新预警管理人员岗位名单成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除预警管理人员岗位名单
        /// </summary>
        /// <param name="model">预警管理人员岗位名单信息</param>
        [HttpPost]
        public override async Task<FunctionResult> Delete(TBL_UD_DF_POSITION_USER model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        await db.Deleteable<TBL_UD_DF_POSITION_USER_LINK>().Where(t => t.CPOSITION_USER_ID == model.CID).ExecuteCommandAsync();

                        await db.Deleteable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }
                rst.Content = "删除预警管理人员岗位名单成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 复制预警管理人员岗位名单
        /// </summary>
        /// <param name="id">预警管理人员岗位名单ID</param>
        [HttpGet]
        public async Task<FunctionResult> Copy(long id)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_UD_DF_POSITION_USER>().SingleAsync(t => t.CID == id);

                if (model == null)
                {
                    throw new Exception("找不到预警管理人员岗位名单信息");
                }

                var newId = YitIdHelper.NextId();

                var links = await DBProvider.MainDB
                    .Queryable<TBL_UD_DF_POSITION_USER_LINK>()
                    .Where(t => t.CPOSITION_USER_ID == model.CID)
                    .Select(t => new TBL_UD_DF_POSITION_USER_LINK
                    {
                        CPOSITION_USER_ID = newId,
                        CPOSITION_ID = t.CPOSITION_ID,
                        CUSER_ID = t.CUSER_ID
                    })
                    .ToListAsync();

                model.CID = YitIdHelper.NextId();

                using (var db = DBProvider.MainDB)
                {
                    try
                    {
                        await db.BeginTranAsync();

                        if (links != null)
                        {
                            await db.Insertable(links).ExecuteCommandAsync();
                        }

                        await db.Insertable(model).ExecuteCommandAsync();

                        await db.CommitTranAsync();
                    }
                    catch (Exception ex)
                    {
                        await db.RollbackTranAsync();
                        throw ex;
                    }
                }

                fr.Datas = model;
                fr.Content = "复制成功";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }
            return fr;
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="condition">查询关键</param>
        [HttpGet]
        public async Task<FunctionResult> GetUserList(string condition)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SYS_USER>()
                    .Where(a => a.CSTATE == "A" && (SqlFunc.IsNull(a.CUSER_NAME, "").Contains(condition) || SqlFunc.IsNull(a.CDISPLAY_NAME, "").Contains(condition)))
                    .OrderBy(a => a.CDISPLAY_NAME)
                    .Select(a => new
                    {
                        a.CID,
                        CUSER_NAME = a.CDISPLAY_NAME
                    })
                    .ToListAsync();

                fr.Datas = datas;
                fr.TotalRows = totalCount;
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
