using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀寿命服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class DrillLifeController : BaseRepository<TBL_WMS_DRILL_LIFE>
    {
        public DrillLifeController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 钻咀寿命类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDrillLifeTypeDatas()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LIFE_TYPE>().ToListAsync();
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
        /// 新增钻咀寿命类型
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddDrillLifeType(TBL_WMS_DRILL_LIFE_TYPE model)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                var server1 = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LIFE_TYPE>().Where(x => x.CTYPE_NO == model.CTYPE_NO).First();
                if (server1 != null)
                {
                    functionResult.Success = false;
                    functionResult.Content = "新增失败，类别编号不能重复";
                    return functionResult;
                }
                string userName = CurrentUserName;
                model.CID = YitIdHelper.NextId();
                model.CUSER_CREATED = userName;
                model.CDATETIME_CREATED = DateTime.Now;
                int result1 = DBProvider.MainDB.Insertable<TBL_WMS_DRILL_LIFE_TYPE>(model).ExecuteCommand();
                functionResult.Content = "新增成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 更新钻咀寿命类型
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult UpdateDrillLifeType(TBL_WMS_DRILL_LIFE_TYPE model)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                var server1 = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LIFE_TYPE>().Where(x => x.CID != model.CID && x.CTYPE_NO == model.CTYPE_NO).First();
                if (server1 != null)
                {
                    functionResult.Success = false;
                    functionResult.Content = "更新失败，类别编号不能重复";
                    return functionResult;
                }
                string userName = CurrentUserName;
                model.CUSER_MODIFIED = userName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                int result1 = DBProvider.MainDB.Updateable<TBL_WMS_DRILL_LIFE_TYPE>(model).ExecuteCommand();
                functionResult.Content = "更新成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 已关联的钻咀
        /// </summary>
        /// <param name="typeNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDrillLifeByType(string typeNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LIFE, TBL_WMS_DRILL_KNIFEDIAMETER>((a, b) => new object[] {
                JoinType.Inner, a.CKNIFEDIDMETER_ID==b.CID})
                    .Where((a, b) => a.CTYPE_NO == typeNo)
                    .OrderBy((a, b) => b.CKnifeDiameter)
                    .Select((a, b) => new
                    {
                        a.CID,
                        b.CDM_CHECKED,
                        b.CKnifeDiameter,
                        a.CTYPE_NO,
                        a.CKNIFEDIDMETER_ID,
                        a.CGRIND,
                        a.CLIFE,
                        a.CSEQ,
                        a.CDRILLLENGTH
                    })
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
        /// 获取钻咀刀径
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetKnifedidmeterDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_WMS_DRILL_KNIFEDIAMETER>()
                    .Where(a => (SqlFunc.IsNull(a.CDRILL_NO, "") + SqlFunc.IsNull(a.CKnifeDiameter, "")).Contains(condition))
                    .Select(a => new
                    {
                        CKNIFEDIDMETER_ID = a.CID,
                        a.CDRILL_NO,
                        a.CKnifeDiameter,
                        a.CDM_CHECKED,
                        a.CREMARKS
                    }).OrderBy(a => a.CKnifeDiameter)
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
        /// 保存钻咀研次寿命
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult SavetDrillLife(List<TBL_WMS_DRILL_LIFE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count <= 0)
                {
                    rst.Success = false;
                    rst.Content = $"请至少选择一条记录";
                    return rst;
                }
                string userName = CurrentUserName;
                foreach (var item in list)
                {
                    item.CID= YitIdHelper.NextId();
                    item.CUSER_CREATED = userName;
                    item.CDATETIME_CREATED = DateTime.Now;
                }
                DBProvider.MainDB.Deleteable<TBL_WMS_DRILL_LIFE>().Where(a => a.CTYPE_NO == list[0].CTYPE_NO).ExecuteCommand();
                DBProvider.MainDB.Insertable(list.ToArray()).ExecuteCommand();
                rst.Content = "保存成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "保存失败，原因：" + ex.Message;
                throw;
            }
            return rst;
        }
    }
}
