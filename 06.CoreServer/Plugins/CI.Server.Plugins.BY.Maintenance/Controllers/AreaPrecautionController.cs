using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure;
using CI.Server.Plugins.BY.Maintenance.Models;
using Microsoft.AspNetCore.Mvc;
using CI.Server.Plugins.TPM.PointInspection;
using CI.Server.Plugins.BY.Maintenance.DTO;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaPrecautionController : BaseRepository<TBL_EAM_EM_MAINTENANCE_PRECAUTION>
    {
        public AreaPrecautionController(IUnitOfWork unitOfWork,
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
        public dynamic CSave(TBL_EAM_EM_MAINTENANCE_PRECAUTION model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                model.CUSER_MODIFIED = model.CUSER_CREATED;
                model.CDATETIME_CREATED = DateTime.Now;
                model.CDATETIME_MODIFIED = DateTime.Now;

                if (string.IsNullOrWhiteSpace(model.CDEVICE_CODE))
                {
                    rst.Success = false;
                    rst.Content = $"设备不能为空";
                    return rst;
                }

                var device= DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == model.CDEVICE_CODE).First();
                if (device == null)
                {
                    rst.Success = false;
                    rst.Content = "设备不存在";
                    return rst;
                }
                var exist = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>().Where(x => x.CDEVICE_CODE == model.CDEVICE_CODE).First();
                if (exist != null)
                {
                    rst.Success = false;
                    rst.Content = $"已经存在该设备！名称：{device.CWC_NAME}, 编号：{device.CWC_NO}";
                    return rst;
                }
                var sql = DBProvider.MainDB.Insertable(model).ToSqlString();
                Console.WriteLine(sql);
                var result = DBProvider.MainDB.Insertable(model).ExecuteCommand();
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
        /// 修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic CUpdate(TBL_EAM_EM_MAINTENANCE_PRECAUTION model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CDEVICE_CODE))
                {
                    rst.Success = false;
                    rst.Content = $"设备不能为空";
                    return rst;
                }

                var entity = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>().Where(x => x.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = $"数据不存在，ID：{model.CID}";
                    return rst;
                }

                var device = DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .Where(x => x.CWC_NO == model.CDEVICE_CODE).First();
                if (device == null)
                {
                    rst.Success = false;
                    rst.Content = "设备不存在";
                    return rst;
                }

                var exist = DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>()
                    .Where(x => x.CDEVICE_CODE == model.CDEVICE_CODE)
                    .Where(x => x.CID != model.CID)
                    .First();
                if (exist != null)
                {
                    rst.Success = false;
                    rst.Content = "设备已经存在";
                    return rst;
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
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>().Where(x => ids.Contains(x.CID)).ToListAsync();
                if (datas.Count > 0)
                {
                    var result = await DBProvider.MainDB.Deleteable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>(datas).ExecuteCommandAsync();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败！";
                        return rst;
                    }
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

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> CGetList(string deptName, long? wcId, string deviceName, int? year, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //DBProvider.MainDB.CodeFirst.InitTables(typeof(TBL_EAM_EM_MAINTENANCE_PRECAUTION));
                //DBProvider.MainDB.CodeFirst.InitTables(typeof(TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT));
                //DBProvider.MainDB.CodeFirst.InitTables(typeof(TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL));
                //return rst;

                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;

                    var data = await db.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION>()
                        .LeftJoin<TBL_BD_WC>((a, b) => a.CDEVICE_CODE == b.CWC_NO)
                        //.LeftJoin<TBL_BD_WC>((a, b, c) => b.CPARENT == c.CID)
                        .WhereIF(!string.IsNullOrWhiteSpace(deptName), (a, b) => (SqlFunc.IsNull(a.CDEPT_NAME, "")).Contains(deptName))
                        .WhereIF(!string.IsNullOrWhiteSpace(deviceName), (a, b) => (SqlFunc.IsNull(b.CWC_NO, "")+ SqlFunc.IsNull(b.CWC_NAME, "")).Contains(deviceName))
                         .WhereIF(wcId.HasValue, (a, b) => b.CPARENT == wcId)
                        .OrderByDescending((a, b) => a.CID)
                        .Select((a, b) => new TBL_EAM_EM_MAINTENANCE_PRECAUTION
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CDEVICE_NAME = b.CWC_NAME,
                        }).ToPageListAsync(pageIndex, pageSize, totalCount);
                    if (data.Count > 0 && year.HasValue)
                    {
                        var mainIdList = data.Select(x => x.CID).ToList();
                        var dtlList = await db.Queryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL>()
                            .Where(x => mainIdList.Contains(x.CMAIN_ID))
                            .Where(x => x.CYEAR==year)
                            .OrderByDescending(e=>e.CID)
                             .Select(x => new TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL
                             {
                                 CID = SqlFunc.GetSelfAndAutoFill(x.CID),
                                 CPATH_LIST = SqlFunc.Subqueryable<TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT>()
                                .Where(e => e.CDTL_ID == x.CID)
                                .ToList(e => e.CPATH)
                             })
                             .ToListAsync();
                        if (dtlList.Count>0)
                        {
                            foreach (var main in data)
                            {
                                main.CTYPE_NAME_MONTH_1 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 1)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_2 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                 .Where(x => x.CMONTH == 2)
                                 .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_3 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 3)
                                    .FirstOrDefault();

                                main.CTYPE_NAME_MONTH_4 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 4)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_5 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 5)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_6 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 6)
                                    .FirstOrDefault();

                                main.CTYPE_NAME_MONTH_7 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 7)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_8 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 8)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_9 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 9)
                                    .FirstOrDefault();

                                main.CTYPE_NAME_MONTH_10 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 10)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_11 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 11)
                                    .FirstOrDefault();
                                main.CTYPE_NAME_MONTH_12 = dtlList.Where(x => x.CMAIN_ID == main.CID)
                                    .Where(x => x.CMONTH == 12)
                                    .FirstOrDefault();
                            }
                        }
                    }
                    rst.Datas = data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
