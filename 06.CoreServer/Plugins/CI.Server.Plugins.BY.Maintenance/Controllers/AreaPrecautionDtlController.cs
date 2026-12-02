using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure;
using CI.Server.Plugins.BY.Maintenance.Models;
using Microsoft.AspNetCore.Mvc;
using CI.Server.Plugins.TPM.PointInspection;
using CI.Server.Plugins.BY.Maintenance.DTO;
using SqlSugar;
using Elasticsearch.Net;
using System.Threading.Tasks;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaPrecautionDtlController : BaseRepository<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>
    {
        public AreaPrecautionDtlController(IUnitOfWork unitOfWork,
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
        public async Task<dynamic> CSave(TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CYEAR < 2005)
                {
                    rst.Success = false;
                    rst.Content = $"年份错误";
                    return rst;
                }

                if (model.CMONTH < 1||model.CMONTH > 12)
                {
                    rst.Success = false;
                    rst.Content = $"月份错误";
                    return rst;
                }

                if (string.IsNullOrWhiteSpace(model.CTYPE_NAME))
                {
                    rst.Success = false;
                    rst.Content = $"保养类型不能为空";
                    return rst;
                }
                using (var db = DBProvider.MainDB)
                {
                    var user = await db.Queryable<TBL_SYS_USER>()
                        .FirstAsync(e => e.CUSER_NAME == model.CUSER_CREATED);
                    if (user == null)
                    {
                        rst.Success = false;
                        rst.Content = $"未找到添加人：{model.CUSER_CREATED}";
                        return rst;
                    }

                    var main = db.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>().Where(x => x.CID == model.CMAIN_ID).First();
                    if (main == null)
                    {
                        rst.Success = false;
                        rst.Content = "主数据不存在";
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

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic CUpdate(TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                model.CUSER_MODIFIED = model.CUSER_CREATED;
                model.CDATETIME_CREATED = DateTime.Now;
                model.CDATETIME_MODIFIED = DateTime.Now;

                if (model.CYEAR < 2005)
                {
                    rst.Success = false;
                    rst.Content = $"年份错误";
                    return rst;
                }

                if (model.CMONTH < 1 || model.CMONTH > 12)
                {
                    rst.Success = false;
                    rst.Content = $"月份错误";
                    return rst;
                }

                if (string.IsNullOrWhiteSpace(model.CTYPE_NAME))
                {
                    rst.Success = false;
                    rst.Content = $"保养类型不能为空";
                    return rst;
                }

                var user = DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                    .First(e => e.CUSER_NAME == model.CUSER_CREATED);
                if (user == null)
                {
                    rst.Success = false;
                    rst.Content = $"未找到添加人：{model.CUSER_CREATED}";
                    return rst;
                }

                var main = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>().Where(x => x.CID == model.CMAIN_ID).First();
                if (main == null)
                {
                    rst.Success = false;
                    rst.Content = "主数据不存在";
                    return rst;
                }

                var entity = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>().Where(x => x.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = $"数据不存在，ID：{model.CID}";
                    return rst;
                }


                var deleteCount = DBProvider.MainDB.Deleteable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT>()
                        .Where(x => x.CMAIN_ID == model.CMAIN_ID)
                        .Where(x => x.CDTL_ID == model.CID)
                        .ExecuteCommand();
                if (model.CPATH_LIST!=null && model.CPATH_LIST.Count > 0)
                {
                    var attList = (from m in model.CPATH_LIST
                                   select new TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT()
                                   {
                                       CMAIN_ID = model.CMAIN_ID,
                                       CDTL_ID = model.CID,
                                       CPATH = m
                                   }).ToList();
                    var insertCount = DBProvider.MainDB.Insertable(attList).ExecuteCommand();
                }

                var result = DBProvider.MainDB.Updateable(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "操作失败！";
                    return rst;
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

        /// <summary>
        /// 修改图片
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic CUpdateImage(TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var entity = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>().Where(x => x.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = $"数据不存在，ID：{model.CID}";
                    return rst;
                }

                entity.CUSER_MODIFIED = model.CUSER_MODIFIED;
                entity.CDATETIME_MODIFIED = DateTime.Now;
                entity.CPATH_LIST = model.CPATH_LIST;

                var deleteCount = DBProvider.MainDB.Deleteable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT>()
                        .Where(x => x.CMAIN_ID == entity.CMAIN_ID)
                        .Where(x => x.CDTL_ID == entity.CID)
                        .ExecuteCommand();
                if (entity.CPATH_LIST != null && entity.CPATH_LIST.Count > 0)
                {
                    var attList = (from m in entity.CPATH_LIST
                                   select new TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT()
                                   {
                                       CMAIN_ID = entity.CMAIN_ID,
                                       CDTL_ID = entity.CID,
                                       CPATH = m
                                   }).ToList();
                    var insertCount = DBProvider.MainDB.Insertable(attList).ExecuteCommand();
                    entity.IS_UPLOAD_FILE = true;
                }
                else
                {
                    entity.IS_UPLOAD_FILE = false;
                }
                var result = DBProvider.MainDB.Updateable(entity).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "操作失败！";
                    return rst;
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
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>().Where(x => ids.Contains(x.CID)).ToListAsync();
                if (datas.Count > 0)
                {
                    var result = await DBProvider.MainDB.Deleteable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>(datas).ExecuteCommandAsync();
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
        public async Task<FunctionResult> CGetList(long mainId, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;

                    var data = await db.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>()
                        .LeftJoin<TBL_SYS_USER>((a, b) => a.CUSER_CREATED == b.CUSER_NAME)
                        .Where((a, b) => a.CMAIN_ID == mainId)
                        .OrderByDescending((a, b) => a.CYEAR)
                        .OrderByDescending((a, b) => a.CMONTH)
                        .Select((a, b) => new TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CDISPLAY_NAME = b.CDISPLAY_NAME
                        }).ToPageListAsync(pageIndex, pageSize, totalCount);
                    if (data.Count>0)
                    {
                        var attList = await db.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT>()
                            .Where(e => e.CMAIN_ID == data[0].CMAIN_ID)
                            .ToListAsync();
                        foreach (var dtl in data)
                        {
                            dtl.CPATH_LIST = attList.Where(e => e.CDTL_ID == dtl.CID)
                                .Select(e => e.CPATH)
                                .ToList();
                        }
                    }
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


        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<dynamic> CApprove(List<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL> entityList = new List<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>();
                foreach (var model in list)
                {
                    var entity = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>().Where(x => x.CID == model.CID).First();
                    if (entity == null)
                    {
                        rst.Success = false;
                        rst.Content = $"数据不存在，ID：{model.CID}";
                        return rst;
                    }

                    //if (entity.CAPPROVE_STATUS != 0)
                    //{
                    //    rst.Success = false;
                    //    rst.Content = $"不能重复审批";
                    //    return rst;
                    //}

                    if (string.IsNullOrWhiteSpace(model.CAPPROVE_USER_NAME))
                    {
                        rst.Success = false;
                        rst.Content = $"审批人不能为空";
                        return rst;
                    }

                    if (model.CAPPROVE_STATUS != 1 && model.CAPPROVE_STATUS != -1)
                    {
                        rst.Success = false;
                        rst.Content = $"审批状态错误";
                        return rst;
                    }
                    entity.CUSER_MODIFIED = model.CAPPROVE_USER_NAME;
                    entity.CDATETIME_MODIFIED = DateTime.Now;

                    entity.CAPPROVE_TIME = DateTime.Now;
                    entity.CAPPROVE_REMARK = model.CAPPROVE_REMARK;
                    entity.CAPPROVE_STATUS = model.CAPPROVE_STATUS;
                    entity.CAPPROVE_USER_NAME = model.CAPPROVE_USER_NAME;

                    var aprrover = DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                    .First(e => e.CUSER_NAME == model.CAPPROVE_USER_NAME);
                    if (aprrover == null)
                    {
                        rst.Success = false;
                        rst.Content = $"未找到审批人：{model.CAPPROVE_USER_NAME}";
                        return rst;
                    }
                    else
                    {
                        entity.CAPPROVE_USER_DISPLAY_NAME = aprrover.CDISPLAY_NAME;
                    }
                    entityList.Add(entity);
                }

                if (entityList.Count > 0)
                {
                    var updateCount = await DBProvider.MainDB.Updateable(entityList)
                        .UpdateColumns(e => e.CUSER_MODIFIED)
                        .UpdateColumns(e => e.CDATETIME_MODIFIED)
                        .UpdateColumns(e => e.CAPPROVE_TIME)
                        .UpdateColumns(e => e.CAPPROVE_REMARK)
                        .UpdateColumns(e => e.CAPPROVE_STATUS)
                        .UpdateColumns(e => e.CAPPROVE_USER_NAME)
                        .UpdateColumns(e => e.CAPPROVE_USER_DISPLAY_NAME)
                        .ExecuteCommandAsync();

                    if (updateCount != entityList.Count)
                    {
                        rst.Success = false;
                        rst.Content = "操作失败！";
                        return rst;
                    }
                    else
                    {
                        rst.Success = true;
                        rst.Content = "操作成功！";
                        return rst;
                    }
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "操作失败0！";
                    return rst;
                }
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
