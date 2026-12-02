using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class ShiftGroupController : BaseRepository<TBL_BD_SHIFT_GROUP>
    {
        private readonly IConfiguration _configuration;

        public ShiftGroupController(IUnitOfWork unitOfWork,
       IHttpContextAccessor httpContext,
       IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {

        }
        /// <summary>
        /// 获取全部的班组定义的信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public override async Task<FunctionResult> GetAll(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_SHIFT_GROUP, TBL_BD_PERSON, TBL_BD_SHIFT, TBL_BD_WC>((a, b, c, d) => new object[] {
                JoinType.Left ,a.CPERSON_ID==b.CID,JoinType.Left,a.CSHIFT_ID==c.CID,JoinType.Left,a.CWC_ID==d.CID})
                .Where((a, b, c, d) => (SqlFunc.IsNull(a.CSHIFT_GROUP_NO, "") + SqlFunc.IsNull(a.CSHIFT_GROUP_NAME, "") + SqlFunc.IsNull(b.CPERSON_NAME, "") + SqlFunc.IsNull(c.CSHIFT_NAME, "") + SqlFunc.IsNull(d.CWC_NAME, "")).Contains(condition))
                .OrderBy((a, b, c, d) => a.CDATETIME_MODIFIED, SqlSugar.OrderByType.Desc)
                .Select((a, b, c, d) => new TBL_BD_SHIFT_GROUP
                {
                    CPERSON_NAME = b.CPERSON_NAME,
                    CSHIFT_NAME = c.CSHIFT_NAME,
                    CWC_NAME = d.CWC_NAME,
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                })
                .ToOffsetPageAsync(pageIndex, pageSize,  totalCount);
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
        /// <summary>
        /// 根据组ID获取人员信息
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPersonByGroupID(long groupID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_BD_GROUP_PERSON_LINK, 
                    TBL_BD_PERSON, 
                    TBL_SYS_ORGANIZATION, 
                    TBL_BD_PERSON>((a, b, c, d) => new object[] 
                    {
                        JoinType.Left,a.CPERSON_ID==b.CID,
                        JoinType.Left,b.CDEPT_ID==c.CID,
                        JoinType.Left,b.CSUPERVISOR_ID==d.CID
                    })
                .Where((a, b, c, d) => a.CSHIFT_GROUP_ID == groupID)
                .OrderBy((a, b, c, d) => b.CDATETIME_MODIFIED, SqlSugar.OrderByType.Desc)
                .Select((a, b, c, d) => new TBL_BD_PERSON
                {
                    CSHIFT_GROUP_ID = a.CSHIFT_GROUP_ID,
                    CDEPT_NAME = c.CORG_NAME,
                    CSUPERVISOR_NAME = d.CPERSON_NAME,
                    CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                })
                .ToListAsync();
                rst.Success = true;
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
        /// 获取人员信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPersons(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_BD_PERSON, 
                    TBL_SYS_ORGANIZATION>((a, b) => new object[] 
                    {
                        JoinType.Left,a.CDEPT_ID==b.CID
                    })
                    .Where((a, b) => (SqlFunc.IsNull(a.CPERSON_NO, "") + SqlFunc.IsNull(a.CPERSON_NAME, "") + SqlFunc.IsNull(b.CORG_NAME, "")).Contains(condition))
                    .OrderBy((a, b) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b) => new TBL_BD_PERSON
                    {
                        CDEPT_NAME = b.CORG_NAME,
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                    })
                   .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// <summary>
        /// 获取设备信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWC(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC>()
                    .Where(it => (SqlFunc.IsNull(it.CWC_NO, "") + SqlFunc.IsNull(it.CWC_NAME, "")).Contains(condition))
                    .OrderBy(it => it.CDATETIME_CREATED, OrderByType.Desc)
                   .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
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
        /// <summary>
        /// 获取班组和人员的绑定
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetGroupPersonLink(long groupID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_GROUP_PERSON_LINK>()
                    .Where(it => it.CSHIFT_GROUP_ID == groupID)
                    .OrderBy(it => it.CDATETIME_CREATED, OrderByType.Desc)
                   .ToListAsync();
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
        /// 添加班组成员信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddGroupPersonLink(List<TBL_BD_GROUP_PERSON_LINK> model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = 0;
                if (model.Count > 0)
                {
                    var gpls = await DBProvider.MainDB.Queryable<TBL_BD_GROUP_PERSON_LINK>().Where(x => x.CSHIFT_GROUP_ID == model[0].CSHIFT_GROUP_ID).ToListAsync();
                    if (gpls.Count > 0)
                    {
                        var personIds = gpls.Select(x => x.CPERSON_ID).ToList();
                        model = model.Where(x => !personIds.Contains(x.CPERSON_ID)).ToList();
                    }
                    if (model.Count > 0)
                    {
                        result =await DBProvider.MainDB.Insertable<TBL_BD_GROUP_PERSON_LINK>(model).ExecuteCommandAsync();
                    }
                }

                if (result > 0)
                {
                    rst.Success = true;
                    rst.Content = "添加成功！";
                }
                else if (result <= 0 && model.Count < 1)
                {
                    rst.Success = true;
                    rst.Content = "选择的人员是已在此班组的人员，添加无效！";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "添加失败！";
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
        /// 删除班组成员信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteGroupPersonLink(List<TBL_BD_GROUP_PERSON_LINK> model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = 0;
                if (model.Count > 0)
                {
                   await DBProvider.MainDB.Ado.BeginTranAsync();
                   result = await DBProvider.MainDB.Deleteable<TBL_BD_GROUP_PERSON_LINK>(model).ExecuteCommandAsync();
                   await DBProvider.MainDB.Ado.CommitTranAsync();
                }

                if (result > 0)
                {
                    rst.Success = true;
                    rst.Content = "删除成功";
                }
                else
                {
                    await DBProvider.MainDB.Ado.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "删除失败";
                }
               
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.Ado.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
    }
}
