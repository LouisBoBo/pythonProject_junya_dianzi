using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS.Controllers
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class ConfigController : BaseRepository<TBL_SFC_WS_CONFIG>
    {
        public ConfigController(IUnitOfWork unitOfWork,
          IHttpContextAccessor httpContext,
          IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public dynamic GetList(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            int totalCount = 0;
            try
            {
                //只查询模板类型=生产记录模板
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_CONFIG, TBL_NP_TEMPLATE, TBL_BD_PROCESS, TBL_BD_PROCESS>((a, b, c, d) => new object[] {
                        JoinType.Left,  a.CTEMPLATE_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID, JoinType.Left,  a.CIN_PROCESS_ID==d.CID })
                .Where((a, b, c, d) => a.CSTATE == "A" && (SqlFunc.IsNull(b.CTEMPLATE_CODE, "") + SqlFunc.IsNull(b.CTEMPLATE_NAME, "") + SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")
                + SqlFunc.IsNull(d.CPROCESS_NO, "") + SqlFunc.IsNull(d.CPROCESS_NAME, "")).Contains(condition))
                .Select((a, b, c, d) => new
                {
                    a.CID,
                    a.CPROCESS_ID,
                    a.CTEMPLATE_ID,
                    b.CTEMPLATE_CODE,
                    b.CTEMPLATE_NAME,
                    c.CPROCESS_NO,
                    c.CPROCESS_NAME,
                    a.CIN_PROCESS_ID,
                    CIN_PROCESS_NO = d.CPROCESS_NO,
                    COUT_PROCESS_NAME = d.CPROCESS_NAME,
                    a.CAUTO_COUNT
                })
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Asc)
                .ToPageList(pageIndex, pageSize, ref totalCount);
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
        [HttpGet]
        public dynamic GetProcessList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => a.CSTATE == "A" && (a.CPROCESS_NO + a.CPROCESS_NAME).Contains(condition))
                    .Select(a => new
                    {
                        a.CID,
                        CPROCESS_NAME = a.CPROCESS_NO + "--" + a.CPROCESS_NAME,
                        a.CPROCESS_NO
                    }).OrderBy(a => a.CPROCESS_NO).ToList();
                rst.Datas = datas;
              
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        [HttpGet]
        public dynamic GetTemplateList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                    .Where(a => a.CSTATE == "A" && a.CTEMPLATE_TYPE_ID == 1 && (a.CTEMPLATE_CODE + a.CTEMPLATE_NAME).Contains(condition))
                    .Select(a => new
                    {
                        a.CID,
                        CTEMPLATE_NAME = a.CTEMPLATE_CODE + "--" + a.CTEMPLATE_NAME,
                        a.CTEMPLATE_CODE
                    }).OrderBy(a => a.CTEMPLATE_CODE).ToList();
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
        public FunctionResult Save(TBL_SFC_WS_CONFIG obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
               
                if (obj.CPROCESS_ID == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择流出工序";
                    return rst;
                }
                if (obj.CTEMPLATE_ID == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择模板";
                    return rst;
                }
                if (obj.CIN_PROCESS_ID == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择流入工序";
                    return rst;
                }
                if (obj.CIN_PROCESS_ID == obj.CPROCESS_ID)
                {
                    rst.Success = false;
                    rst.Content = "流出工序和流入工序不能相同";
                    return rst;
                }
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                TBL_SFC_WS_CONFIG model = DBProvider.MainDB.Queryable<TBL_SFC_WS_CONFIG>().Where(a => a.CTEMPLATE_ID == obj.CTEMPLATE_ID && a.CPROCESS_ID == obj.CPROCESS_ID && a.CIN_PROCESS_ID == obj.CIN_PROCESS_ID).First();
                if (model == null)
                {
                    //新增
                    model = new TBL_SFC_WS_CONFIG();
                    model.CUSER_CREATED = user;
                    model.CDATETIME_CREATED = dt;
                    model.CPROCESS_ID = obj.CPROCESS_ID;
                    model.CIN_PROCESS_ID = obj.CIN_PROCESS_ID;
                    model.CTEMPLATE_ID = obj.CTEMPLATE_ID;
                    model.CAUTO_COUNT = obj.CAUTO_COUNT;
                    var datas = DBProvider.MainDB.Insertable<TBL_SFC_WS_CONFIG>(model).ExecuteCommand();
                }
                else
                {
                    //更新
                    model.CUSER_MODIFIED = user;
                    model.CDATETIME_MODIFIED = dt;
                    model.CPROCESS_ID = obj.CPROCESS_ID;
                    model.CIN_PROCESS_ID = obj.CIN_PROCESS_ID;
                    model.CTEMPLATE_ID = obj.CTEMPLATE_ID;
                    model.CAUTO_COUNT = obj.CAUTO_COUNT;
                    var datas = DBProvider.MainDB.Updateable<TBL_SFC_WS_CONFIG>(model).ExecuteCommand();
                }
                rst.Content = "保存成功";
              
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        [HttpPost]
        public FunctionResult DeleteData(TBL_SFC_WS_CONFIG model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                TBL_SFC_WS_CONFIG entity = DBProvider.MainDB.Queryable<TBL_SFC_WS_CONFIG>().Where(x => x.CID == model.CID).First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = "记录不存在或已删除，请刷新页面重试";
                    return rst;
                }
                DBProvider.MainDB.Deleteable<TBL_SFC_WS_CONFIG>(entity).ExecuteCommand();
               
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
