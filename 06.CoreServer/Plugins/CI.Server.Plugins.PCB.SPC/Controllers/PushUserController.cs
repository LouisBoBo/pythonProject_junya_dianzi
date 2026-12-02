using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;

namespace CI.Server.Plugins.PCB.SPC
{
    /// <summary>
    /// SPC消息推送人员
    /// </summary>
    [Route("api/spc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class PushUserController : BaseRepository<TBL_BD_ITEM>
    {
        public PushUserController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取用户下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetAllUser(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                    .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CDISPLAY_NAME, "") + SqlFunc.IsNull(a.CUSER_NAME, "")).Contains(condition))
                    .Select(a => new
                    {
                        a.CUSER_NAME,
                        CDISPLAY_NAME = a.CUSER_NAME + a.CDISPLAY_NAME
                    }).Take(50).ToList();
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// SPC消息推送查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="processName"></param>
        /// <param name="wcName"></param>
        /// <param name="chartType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public dynamic GetUserList(string condition, string processName, string wcName, string chartType, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int counts = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_WC, TBL_BD_WC, TBL_SYS_DICTIONARY, TBL_SPC_PUSH_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER>((a, b, d, e, f, g, h, j, k, m) => new object[] {
                    JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, b.CPARENT == d.CID, JoinType.Left, a.CCHART_TYPE == e.CDIC_CODE, JoinType.Left, a.CID==f.CVARIABLE_ID,
                    JoinType.Left, f.CPROCESS_ENGINEER == g.CUSER_NAME, JoinType.Left, f.CPROCESS_MANAGER == h.CUSER_NAME, JoinType.Left, f.CIPQA_ENGINEER == j.CUSER_NAME
                    , JoinType.Left, f.CQUALITY_MANAGER == k.CUSER_NAME, JoinType.Left, f.CQUALITY_ENGINEER == m.CUSER_NAME})
                    .WhereIF(condition != "", (a, b, d, e, f, g, h, j, k, m) => (SqlFunc.IsNull(a.CVARIABLE_CODE, "") + SqlFunc.IsNull(a.CVARIABLE_NAME, "")).Contains(condition))
                    .WhereIF(wcName != "", (a, b, d, e, f, g, h, j, k, m) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(wcName))
                    .WhereIF(processName != "", (a, b, d, e, f, g, h, j, k, m) => d.CWC_NAME == processName)
                    .WhereIF(chartType != "", (a, b, d, e, f, g, h, j, k, m) => a.CCHART_TYPE == chartType)
                    .OrderBy((a, b, d, e, f, g, h, j, k, m) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, d, e, f, g, h, j, k, m) => new
                    {
                        CID = a.CID,
                        CVARIABLE_CODE = a.CVARIABLE_CODE,
                        CVARIABLE_NAME = a.CVARIABLE_NAME,
                        CCRITIAL_CONTROL = a.CCRITIAL_CONTROL,
                        CTYPE = a.CTYPE,
                        CCHART_TYPE = a.CCHART_TYPE,
                        CWC_NAME = b.CWC_NAME,
                        CWORKSHOP = d.CWC_NAME,
                        CCHART_TYPE_NAME = e.CDIC_NAME,
                        CPROCESS_ENGINEER_NAME = g.CDISPLAY_NAME,
                        CPROCESS_MANAGER_NAME = h.CDISPLAY_NAME,
                        CIPQA_ENGINEER_NAME = j.CDISPLAY_NAME,
                        CQUALITY_MANAGER_NAME = k.CDISPLAY_NAME,
                        CQUALITY_ENGINEER_NAME = m.CDISPLAY_NAME
                    }).ToPageList(pageIndex, pageSize, ref counts);
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = counts;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public dynamic UpdateDatas(List<TBL_SPC_PUSH_USER> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var item in list)
                {
                    DBProvider.MainDB.Deleteable<TBL_SPC_PUSH_USER>().Where(a => a.CVARIABLE_ID == item.CVARIABLE_ID).ExecuteCommand();
                    TBL_SPC_PUSH_USER model = new TBL_SPC_PUSH_USER();
                    model.CVARIABLE_ID = item.CVARIABLE_ID;
                    model.CPROCESS_ENGINEER = item.CPROCESS_ENGINEER;
                    model.CPROCESS_MANAGER = item.CPROCESS_MANAGER;
                    model.CIPQA_ENGINEER = item.CIPQA_ENGINEER;
                    model.CQUALITY_MANAGER = item.CQUALITY_MANAGER;
                    model.CQUALITY_ENGINEER = item.CQUALITY_ENGINEER;
                    DBProvider.MainDB.Insertable<TBL_SPC_PUSH_USER>(model).ExecuteCommand();
                }
                rst.Content = "更新数据成功！";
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
        /// <param name="list"></param>
        /// <returns></returns>
        public dynamic DeleteDatas(List<TBL_SPC_PUSH_USER> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var item in list)
                {
                    DBProvider.MainDB.Deleteable<TBL_SPC_PUSH_USER>().Where(a => a.CVARIABLE_ID == item.CVARIABLE_ID).ExecuteCommand();
                }
                rst.Content = "删除数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 导入数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public dynamic ImportDatas(List<TBL_SPC_PUSH_USER> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var item in list)
                {
                    TBL_SPC_CONTROL_CHARACTERISTIC model = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>().Where(a => a.CSTATE == "A" && a.CVARIABLE_NAME == item.CVARIABLE_NAME).First();
                    if (model == null)
                    {
                        rst.Success = true;
                        rst.Content = $"导入失败：{item.CVARIABLE_NAME}在系统不存在";
                        return rst;
                    }
                    item.CVARIABLE_ID = model.CID;
                }
                foreach (var item in list)
                {
                    DBProvider.MainDB.Deleteable<TBL_SPC_PUSH_USER>().Where(a => a.CVARIABLE_ID == item.CVARIABLE_ID).ExecuteCommand();
                    TBL_SPC_PUSH_USER model = new TBL_SPC_PUSH_USER();
                    model.CVARIABLE_ID = item.CVARIABLE_ID;
                    model.CPROCESS_ENGINEER = item.CPROCESS_ENGINEER;
                    model.CPROCESS_MANAGER = item.CPROCESS_MANAGER;
                    model.CIPQA_ENGINEER = item.CIPQA_ENGINEER;
                    model.CQUALITY_MANAGER = item.CQUALITY_MANAGER;
                    model.CQUALITY_ENGINEER = item.CQUALITY_ENGINEER;
                    DBProvider.MainDB.Insertable<TBL_SPC_PUSH_USER>(model).ExecuteCommand();
                }
                rst.Content = "更新数据成功！";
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
