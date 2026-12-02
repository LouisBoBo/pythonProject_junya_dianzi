using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class FrequencyController: BaseRepository<TBL_QM_FREQUENCY>
    {
        public FrequencyController(IUnitOfWork unitOfWork,
     IHttpContextAccessor httpContext,
     IConfiguration configuration,
     ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 化验频次查询
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_FREQUENCY, TBL_SYS_USER>((a, b) => new object[] {
                         JoinType.Left, a.CUSER_CREATED == b.CUSER_NAME })
                    .WhereIF(condition != "", (a, b) => a.CFREQ_DESC.Contains(condition))
                    .Select((a, b) => new
                    {
                        a.CID,
                        a.CDATETIME_CREATED,
                        a.CUSER_CREATED,
                        CFREQ_NAME = SqlFunc.ToString(a.CCOUNT) + a.CCOUNT_UNIT + "/" + a.CFREQ_UNIT,
                        a.CFREQ_DESC,
                        b.CDISPLAY_NAME
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Asc).ToListAsync();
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
        /// 化验频次信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_QM_FREQUENCY model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {

                if (DBProvider.MainDB.Queryable<TBL_QM_FREQUENCY>().Where(it => it.CCOUNT_HOUR == model.CCOUNT_HOUR).Any())
                {
                    fr.Content = $"系统已存在相同频次，不需要重复维护!";
                    fr.Success = false;
                    return fr;
                }
                model.CCOUNT_UNIT = "次";
                model.CFREQ_DESC = $"{model.CCOUNT_HOUR}小时一次";
                model.CREMARK = $"{model.CCOUNT}次/{model.CFREQ_UNIT}";
                model.CDATETIME_CREATED = DateTime.Now;
                model.CUSER_CREATED = CurrentUserName;
                var datas = await DBProvider.MainDB.Insertable<TBL_QM_FREQUENCY>(model).ExecuteCommandAsync();
                fr.Content = "保存成功";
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
        /// <summary>
        /// 化验频次删除
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public override async Task<FunctionResult> Delete(TBL_QM_FREQUENCY model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {

                if (DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM>().Where(it => it.CITEM_FREQ_PERIOD_ID == model.CID).Any())
                {
                    fr.Content = $"频次已经使用，不能删除";
                    fr.Success = false;
                    return fr;
                }
                var delCount = await DBProvider.MainDB.Deleteable<TBL_QM_FREQUENCY>(model).ExecuteCommandAsync();
                if (delCount < 1)
                {
                    fr.Success = false;
                    fr.Content = "删除失败";
                    return fr;
                }
                fr.Content = "删除成功";
                fr.Success = true;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
    }
}
