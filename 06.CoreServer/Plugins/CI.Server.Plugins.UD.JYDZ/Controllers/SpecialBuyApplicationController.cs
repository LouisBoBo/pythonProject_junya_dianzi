using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.UD.JYDZ.Models;
using MathNet.Numerics.Distributions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetTaste;
using Spire.Doc.Documents;
using SqlSugar;
using System.Linq;
using Yitter.IdGenerator;


namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 特采申请单表
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class SpecialBuyApplicationController : BaseRepository<TBL_QC_SPECIAL_BUY_APPLICATION_DATA>
    {

        public SpecialBuyApplicationController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            // PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 查询特采申请单表信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="cprocess_no">工序编号</param>
        /// <param name="caction_cres_no">责任工序编号</param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition,string cprocess_no, string caction_cres_no, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                endTime = Convert.ToDateTime(endTime.AddDays(1).ToString("D").ToString()).AddSeconds(-1);

                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<TBL_QC_SPECIAL_BUY_APPLICATION_DATA>()
                .Where(a => ((SqlFunc.IsNull(a.SBA_NO, "") + SqlFunc.IsNull(a.SBA_NAME, "") + SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CACTION_CRES_NO, "")).Contains(condition) || (SqlFunc.IsNull(a.CPROCESS_NAME, "")+ SqlFunc.IsNull(a.CACTION_CRES_NAME, "")).Contains(condition)) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                .WhereIF(!string.IsNullOrWhiteSpace(cprocess_no),a=>a.CPROCESS_NO== cprocess_no)
                .WhereIF(!string.IsNullOrWhiteSpace(caction_cres_no), a => a.CACTION_CRES_NO == caction_cres_no)
                .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                .Select(a => new TBL_QC_SPECIAL_BUY_APPLICATION_DATA
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).ToPageListAsync(pageIndex, pageSize, totalCount);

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
        /// 特采申请单表新增  
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddEntity(TBL_QC_SPECIAL_BUY_APPLICATION_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                model.CID = YitIdHelper.NextId();
                model.CUSER_CREATED = CurrentUserName;

                var result = await DBProvider.MainDB.Insertable<TBL_QC_SPECIAL_BUY_APPLICATION_DATA>(model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 特采申请单表审核
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateEntity(TBL_QC_SPECIAL_BUY_APPLICATION_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_QC_SPECIAL_BUY_APPLICATION_DATA>(model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 删除特采申请单表数据
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteData(long cid)
        {
            FunctionResult rst = new FunctionResult();
            var data = await DBProvider.MainDB.Deleteable<TBL_QC_SPECIAL_BUY_APPLICATION_DATA>().Where(x => x.CID == cid).ExecuteCommandAsync();
            if (data < 1)
            {
                rst.Success = false;
                rst.Content = "删除失败";
                return rst;
            }
            rst.Content = "删除成功";
            return rst;
        }



    }
}
