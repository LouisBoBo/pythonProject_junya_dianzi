using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class CountCheckController : BaseRepository<TBL_SFC_WS_COUNT_CHECK>
    {
        public CountCheckController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        [HttpGet]
        public dynamic GetWsProcess(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(a => (a.CPROCESS_NO + a.CPROCESS_NAME).Contains(condition))
                    .OrderBy(a => a.CPROCESS_NO, OrderByType.Asc)
                    .Select(a => new
                    {
                        Code = a.CPROCESS_NO,
                        Name = a.CPROCESS_NAME
                    }).Take(number).ToList();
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
        /// 通过工序获取模板数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateInfo(string processNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_PROCESS process = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CPROCESS_NO == processNo).First();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序编码{processNo}不存在";
                    return rst;
                }
                var datas = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_SFC_WS_TEMPLATE_LINK, TBL_BD_WC, TBL_BD_WC_PROCESS_LINK>((a, b, c, d) => new object[] {
                        JoinType.Inner, a.CID==b.CTEMPLATE_ID, JoinType.Inner, b.CWC_ID==c.CID, JoinType.Inner, c.CID==d.CWC_ID })
                .Where((a, b, c, d) => a.CTEMPLATE_TYPE_ID == 1 && d.CPROCESS_ID == process.CID
                && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + SqlFunc.IsNull(a.CTEMPLATE_DESC, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select((a, b, c, d) => new
                {
                    a.CID,
                    a.CTEMPLATE_CODE,
                    a.CTEMPLATE_NAME,
                    a.CTEMPLATE_VERSION
                }).GroupBy(a => a.CID).GroupBy(a => a.CTEMPLATE_CODE).GroupBy(a => a.CTEMPLATE_NAME).GroupBy(a => a.CTEMPLATE_VERSION)
                .OrderBy(a => a.CTEMPLATE_CODE, OrderByType.Asc).ToList();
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
        /// 通过工序获取管控模板
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetTemplateCheck(string processNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_PROCESS process = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CPROCESS_NO == processNo).First();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序编码{processNo}不存在";
                    return rst;
                }
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_COUNT_CHECK, TBL_NP_TEMPLATE>((a, b) => new object[] {
                        JoinType.Inner, a.CTEMPLATE_ID==b.CID })
                .Where((a, b) => b.CTEMPLATE_TYPE_ID == 1 && a.CPROCESS_ID == process.CID)
                .Select((a, b) => new
                {
                    a.CID,
                    a.CTEMPLATE_ID,
                    b.CTEMPLATE_NAME,
                    a.CSEQ
                })
                .OrderBy(a => a.CSEQ, OrderByType.Asc).ToList();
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
        public FunctionResult Save(List<TBL_SFC_WS_COUNT_CHECK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_PROCESS process = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CPROCESS_NO == list[0].CPROCESS_NO).First();
                if (process == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序编码{list[0].CPROCESS_NO}不存在";
                    return rst;
                }
                DBProvider.MainDB.Deleteable<TBL_SFC_WS_COUNT_CHECK>().Where(x => x.CPROCESS_ID == process.CID).ExecuteCommand();

                foreach (var item in list)
                {
                    if (item.CTEMPLATE_ID != 0)
                    {
                        if (!DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == item.CTEMPLATE_ID).Any())
                        {
                            rst.Success = false;
                            rst.Content = $"模板Id{item.CTEMPLATE_ID}不存在";
                            return rst;
                        }
                        item.CPROCESS_ID = process.CID;
                        DBProvider.MainDB.Insertable<TBL_SFC_WS_COUNT_CHECK>(item).ExecuteCommand();
                    }
                }

                rst.Success = true;
                rst.Content = $"保存成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 工序信息：只查询过数工序
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetProcessInfo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                .Where(a => a.CIS_COUNT == "Y" && (SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition))
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    a.CPROCESS_NAME
                }).ToList();
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 通过工序ID获取原子
        /// </summary>
        /// <param name="processId"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetCountControl(long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = DBProvider.MainDB.Queryable<TBL_SFC_COUNT_CONTROL, TBL_BD_ASSEMBLY>((a,b)=>new object[] { 
                    JoinType.Inner, a.CASSEMBLY_ID==b.CID})
                .Where((a, b) => a.CPROCESS_ID==processId)
                .Select((a, b) => new
                {
                    a.CID,
                    CASSEMBLY_ID = b.CID,
                    b.CASSEMBLY_NAME,
                    b.CASSEMBLY_DESC
                }).ToList();
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public dynamic SaveCountControl(List<TBL_SFC_COUNT_CONTROL> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = $"数据为空，保存失败!";
                    rst.Success = false;
                    return rst;
                }
                List<TBL_SFC_COUNT_CONTROL> listDetail = new List<TBL_SFC_COUNT_CONTROL>();
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                List<TBL_SFC_COUNT_CONTROL> datas = DBProvider.MainDB.Queryable<TBL_SFC_COUNT_CONTROL>().Where(a => a.CPROCESS_ID == list[0].CPROCESS_ID).ToList();
                int seq = 0;
                if (datas != null && datas.Count > 0)
                {
                    seq = datas.Count;
                }
                foreach (var item in list)
                {
                    seq++;
                    if (!DBProvider.MainDB.Queryable<TBL_SFC_COUNT_CONTROL>().Where(a => a.CPROCESS_ID == item.CPROCESS_ID && a.CASSEMBLY_ID == item.CASSEMBLY_ID).Any())
                    {
                        TBL_SFC_COUNT_CONTROL entity = new TBL_SFC_COUNT_CONTROL();
                        entity.CUSER_CREATED = user;
                        entity.CDATETIME_CREATED = dt;
                        entity.CPROCESS_ID = item.CPROCESS_ID;
                        entity.CASSEMBLY_ID = item.CASSEMBLY_ID;
                        entity.CSEQ = seq;
                        listDetail.Add(entity);
                    }
                }
                DBProvider.MainDB.Insertable<TBL_SFC_COUNT_CONTROL>(listDetail).ExecuteCommand();
                rst.Success = true;
                rst.Content = "保存成功！";
                return rst;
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
        public dynamic DeleteCountControl(List<TBL_SFC_COUNT_CONTROL> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = $"数据为空，删除失败!";
                    rst.Success = false;
                    return rst;
                }
                int del = DBProvider.MainDB.Deleteable<TBL_SFC_COUNT_CONTROL>(list).ExecuteCommand();
                if (del < 1)
                {
                    rst.Content = $"删除失败!";
                    rst.Success = false;
                    return rst;
                }
                rst.Success = true;
                rst.Content = "删除成功！";
                return rst;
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
