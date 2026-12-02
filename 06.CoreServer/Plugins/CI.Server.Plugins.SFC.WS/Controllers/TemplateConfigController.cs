using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class TemplateConfigController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public TemplateConfigController(IUnitOfWork unitOfWork,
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
                //只查询模板类型=生产记录模板
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_CONFIG>((a, b) => new object[] {
                        JoinType.Left,  a.CID==b.CTEMPLATE_ID })
                .Where((a, b) => a.CTEMPLATE_TYPE_ID == 1 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + SqlFunc.IsNull(a.CTEMPLATE_DESC, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select((a, b) => new
                {
                    a.CID,
                    a.CTEMPLATE_CODE,
                    a.CTEMPLATE_NAME,
                    a.CTEMPLATE_DESC,
                    a.CTEMPLATE_VERSION,
                    b.CIS_PM,
                    b.CIS_FIRST_COMMIT,
                    b.CFIRST_COMMIT_TIMESPAN,
                    b.CIS_WIP_TEMPLATE,
                    b.CIS_KEYPART_MANAGE,
                    b.CSE_TIMESPAN,
                    b.CNEXT_TIMESPAN,
                    b.CIS_IGNORE_ITEM,
                    b.CIS_GET_LAST_DATA,
                    b.CIS_CONTROL_NUMBER,
                    b.CIS_AUTO_GET_NUMBER,
                    b.CIS_LOCK_NUMBER,
                    b.CREMARK,
                    b.CIS_NO_ORDER,
                    b.CUNIT,
                    b.CWARNING_TIME,
                    b.COVERDUE_TIME,
                    b.CIS_IPQC_FIRST
                   
                })
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Asc)
                .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        [HttpPost]
        public FunctionResult Save(TBL_SFC_WS_TEMPLATE_CONFIG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                TBL_SFC_WS_TEMPLATE_CONFIG model = DBProvider.MainDB.Queryable<TBL_SFC_WS_TEMPLATE_CONFIG>().Where(a => a.CTEMPLATE_ID == obj.CID).First();
                if (model == null)
                {
                    //新增
                    model = new TBL_SFC_WS_TEMPLATE_CONFIG();
                    model.CUSER_CREATED = user;
                    model.CDATETIME_CREATED = dt;
                    model.CTEMPLATE_ID = obj.CID;
                    model.CIS_FIRST_COMMIT = obj.CIS_FIRST_COMMIT;
                    model.CFIRST_COMMIT_TIMESPAN = obj.CFIRST_COMMIT_TIMESPAN;
                    model.CIS_WIP_TEMPLATE = obj.CIS_WIP_TEMPLATE;
                    model.CIS_KEYPART_MANAGE = obj.CIS_KEYPART_MANAGE;
                    model.CSE_TIMESPAN = obj.CSE_TIMESPAN;
                    model.CNEXT_TIMESPAN = obj.CNEXT_TIMESPAN;
                    model.CIS_IGNORE_ITEM = obj.CIS_IGNORE_ITEM;
                    model.CIS_GET_LAST_DATA = obj.CIS_GET_LAST_DATA;
                    model.CIS_CONTROL_NUMBER = obj.CIS_CONTROL_NUMBER;
                    model.CIS_AUTO_GET_NUMBER = obj.CIS_AUTO_GET_NUMBER;
                    model.CIS_LOCK_NUMBER = obj.CIS_LOCK_NUMBER;
                    model.CIS_PM = obj.CIS_PM;
                    model.CREMARK = obj.CREMARK;
                    model.CIS_NO_ORDER = obj.CIS_NO_ORDER;
                    model.CUNIT = obj.CUNIT;
                    model.CWARNING_TIME = obj.CWARNING_TIME;
                    model.COVERDUE_TIME = obj.COVERDUE_TIME;
                    model.CIS_IPQC_FIRST= obj.CIS_IPQC_FIRST;
                    
                    var datas = DBProvider.MainDB.Insertable<TBL_SFC_WS_TEMPLATE_CONFIG>(model).ExecuteCommand();
                }
                else
                {
                    //更新
                    model.CUSER_MODIFIED = user;
                    model.CDATETIME_MODIFIED = dt;
                    model.CIS_FIRST_COMMIT = obj.CIS_FIRST_COMMIT;
                    model.CFIRST_COMMIT_TIMESPAN = obj.CFIRST_COMMIT_TIMESPAN;
                    model.CIS_WIP_TEMPLATE = obj.CIS_WIP_TEMPLATE;
                    model.CIS_KEYPART_MANAGE = obj.CIS_KEYPART_MANAGE;
                    model.CSE_TIMESPAN = obj.CSE_TIMESPAN;
                    model.CNEXT_TIMESPAN = obj.CNEXT_TIMESPAN;
                    model.CIS_IGNORE_ITEM = obj.CIS_IGNORE_ITEM;
                    model.CIS_GET_LAST_DATA = obj.CIS_GET_LAST_DATA;
                    model.CIS_CONTROL_NUMBER = obj.CIS_CONTROL_NUMBER;
                    model.CIS_AUTO_GET_NUMBER = obj.CIS_AUTO_GET_NUMBER;
                    model.CIS_LOCK_NUMBER = obj.CIS_LOCK_NUMBER;
                    model.CIS_PM = obj.CIS_PM;
                    model.CREMARK = obj.CREMARK;
                    model.CIS_NO_ORDER = obj.CIS_NO_ORDER;
                    model.CUNIT = obj.CUNIT;
                    model.CWARNING_TIME = obj.CWARNING_TIME;
                    model.COVERDUE_TIME = obj.COVERDUE_TIME;
                    model.CIS_IPQC_FIRST= obj.CIS_IPQC_FIRST;
            
                    var datas = DBProvider.MainDB.Updateable<TBL_SFC_WS_TEMPLATE_CONFIG>(model).ExecuteCommand();
                }
                rst.Content = "保存成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取工序数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessDatas()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Select(x=>new { CPROCESS_ID=x.CID,x.CPROCESS_NO,x.CPROCESS_NAME}).ToListAsync();
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIpqcCheckFreq(string condition,int pageIndex,int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalcount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_WS_IPQC_CHECK_FREQ, TBL_BD_PROCESS>((a, b) => new object[] { JoinType.Inner, a.CPROCESS_ID == b.CID })
                    .Where((a, b) => (SqlFunc.IsNull(a.CFREQ_CODE, "") + SqlFunc.IsNull(a.CFREQ_NAME, "") + SqlFunc.IsNull(b.CPROCESS_NO, "") + SqlFunc.IsNull(b.CPROCESS_NAME, "")).Contains(condition)).Select((a, b) => new TBL_SFC_WS_IPQC_CHECK_FREQ { CID = SqlFunc.GetSelfAndAutoFill(a.CID), CPROCESS_NO = b.CPROCESS_NO, CPROCESS_NAME = b.CPROCESS_NAME })
                    .ToPageListAsync(pageIndex, pageSize, totalcount);
                rst.Success = true;
                rst.Datas= datas;
                rst.TotalRows = totalcount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content=ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 提交IPQC验证频率
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddIpqcCheckFreq(TBL_SFC_WS_IPQC_CHECK_FREQ model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_SFC_WS_IPQC_CHECK_FREQ>().FirstAsync(x => x.CPROCESS_ID == model.CPROCESS_ID && x.CFREQ_CODE == model.CFREQ_CODE);
                if(data != null)
                {
                    rst.Success = false;
                    rst.Content = "当前工序当前频率以及存在，请不要重复添加！";
                    return rst;
                }
                var result=await DBProvider.MainDB.Insertable<TBL_SFC_WS_IPQC_CHECK_FREQ>(model).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "插入数据到数据库失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteIpqcCheckFreq(TBL_SFC_WS_IPQC_CHECK_FREQ model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_SFC_WS_IPQC_CHECK_FREQ>().FirstAsync(x => x.CID == model.CID);
                if (data == null) 
                { 
                    rst.Success = false;
                    rst.Content = "找不到这条数据！";
                    return rst;
                }
                var result = await DBProvider.MainDB.Deleteable<TBL_SFC_WS_IPQC_CHECK_FREQ>(model).ExecuteCommandAsync();
                if (result < 1) 
                {
                    rst.Success = false;
                    rst.Content = "删除失败！";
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
