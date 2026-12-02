using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Diagnostics;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class TemplateLinkController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public TemplateLinkController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取IPQC模板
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
                //只查询模板类型=IPQC模板
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                .Where(a => a.CTEMPLATE_TYPE_ID == 3 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    a.CDATETIME_CREATED,
                    a.CTEMPLATE_CODE,
                    a.CTEMPLATE_NAME,
                    a.CTEMPLATE_DESC,
                    a.CTEMPLATE_VERSION
                })
                .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                .ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// <summary>
        /// 获取IPQC模板（用户关联工序、工序关联模板）
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateByUser(string condition, string user)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_BD_PROCESS_USER_LINK>((a, b) => new object[] {
                    JoinType.Inner,a.CID==b.CUSER_ID}).Where((a, b) => a.CUSER_NAME == user).Any())
                {
                    //用户已经关联工序
                    var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE, TBL_QM_TEMPLATE_LINK, TBL_BD_PROCESS_USER_LINK, TBL_SYS_USER>((a, b, c, d) => new object[]{
                    JoinType.Inner, a.CID==b.CTEMPLATE_ID, JoinType.Inner, b.CPROCESS_ID==c.CPROCESS_ID, JoinType.Inner, c.CUSER_ID==d.CID})
                    .GroupBy((a, b, c, d) => new
                    {
                        a.CID,
                        a.CTEMPLATE_CODE,
                        a.CTEMPLATE_NAME
                    })
                    .Where((a, b, c, d) => a.CTEMPLATE_TYPE_ID == 3 && d.CUSER_NAME == user && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                    .Select((a, b, c, d) => new
                    {
                        CTEMPLATE_ID = a.CID,
                        a.CTEMPLATE_CODE,
                        a.CTEMPLATE_NAME
                    })
                    .ToListAsync();
                    rst.Datas = datas;
                }
                else
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                    .Where(a => a.CTEMPLATE_TYPE_ID == 3 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                    .Select(a => new
                    {
                        CTEMPLATE_ID = a.CID,
                        a.CDATETIME_CREATED,
                        a.CTEMPLATE_CODE,
                        a.CTEMPLATE_NAME,
                        a.CTEMPLATE_DESC,
                        a.CTEMPLATE_VERSION
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .ToListAsync();
                    rst.Datas = datas;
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
        /// 通过模板ID获取关联工序
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetItemById(long templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (templateId == 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择模板";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK, TBL_BD_PROCESS>(
                    (a, b) => new object[] { JoinType.Inner, a.CPROCESS_ID == b.CID })
                .Where(a => a.CTEMPLATE_ID == templateId)
                .Select((a, b) => new
                {
                    a.CPROCESS_ID,
                    b.CPROCESS_NO,
                    b.CPROCESS_NAME
                })
                .MergeTable().OrderBy(x => x.CPROCESS_NO, OrderByType.Asc).ToListAsync();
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
        /// 移除关联工序（cid=0移除全部）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> DelItemById(long templateId, long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (processId != 0)
                {
                    TBL_QM_TEMPLATE_LINK model = await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK>()
                        .FirstAsync(x => x.CTEMPLATE_ID == templateId && x.CPROCESS_ID == processId);
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败，请刷新后重试！";
                        return rst;
                    }
                    int delCount = await DBProvider.MainDB.Deleteable<TBL_QM_TEMPLATE_LINK>(model).ExecuteCommandAsync();
                    if (delCount < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Content = "删除成功！";
                }
                else
                {
                    int delCount = await DBProvider.MainDB.Deleteable<TBL_QM_TEMPLATE_LINK>().Where(x => x.CTEMPLATE_ID == templateId).ExecuteCommandAsync();
                    if (delCount < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Content = "全部删除成功！";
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
        /// 获取工序信息
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetProcessList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                    .Where(x => (SqlFunc.IsNull(x.CPROCESS_NO, "") + SqlFunc.IsNull(x.CPROCESS_NAME, "")).Contains(condition))
                    .OrderBy(x => x.CPROCESS_NO)
                    .Select(x => new
                    {
                        CPROCESS_ID = x.CID,
                        CPROCESS_NO = x.CPROCESS_NO,
                        CPROCESS_NAME = x.CPROCESS_NAME,
                        CPARENT_PROCESS_ID = x.CPARENT_PROCESS_ID,
                        CPROCESS_DESC = x.CPROCESS_DESC
                    }).ToListAsync();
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
        /// 保存模板关联工序
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Save(List<TBL_QM_TEMPLATE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据为空，保存失败！";
                    return rst;
                }
                List<TBL_QM_TEMPLATE_LINK> datas = new List<TBL_QM_TEMPLATE_LINK>();
                foreach (var item in list)
                {
                    if (!await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK>().AnyAsync(x => x.CTEMPLATE_ID == item.CTEMPLATE_ID && x.CPROCESS_ID == item.CPROCESS_ID))
                    {
                        TBL_QM_TEMPLATE_LINK model = new TBL_QM_TEMPLATE_LINK();
                        model.CTEMPLATE_ID = item.CTEMPLATE_ID;
                        model.CPROCESS_ID = item.CPROCESS_ID;
                        datas.Add(model);
                    }
                }
                await DBProvider.MainDB.Insertable<TBL_QM_TEMPLATE_LINK>(datas).ExecuteCommandAsync();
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
        /// 根据模板获取项目
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetTemplateItem(long templateId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().AnyAsync(x => x.CID == templateId))
                {
                    rst.Success = false;
                    rst.Content = "模板不存在，请重新扫描设备";
                    return rst;
                }
                List<TBL_NP_TEMPLATE_ITEM> list = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b) => new object[] {
                    JoinType.Left, a.CCHECK_CONTENT==b.CID })
                    .Where((a, b) => a.CTEMPLATE_ID == templateId)
                    .Select((a, b) => new TBL_NP_TEMPLATE_ITEM
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CREGEX_NAME = b.CREGEX_NAME
                    }).OrderBy(a => a.CSEQ).ToListAsync();
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板不存在项目，请重新升级模板";
                    return rst;
                }
                //foreach (var item in list)
                //{
                //if (item.CDEFAULT_VALUE_TYPE == 1)
                //{
                //    //MI参数
                //    string[] arr = item.CDEFAULT_VALUE.Split('$');
                //    if (arr.Length > 2)
                //    {
                //        string sql = string.Format("select ParamValue from VW_MI_PROCESS_GENERAL where ProductID='{0}' and ProcessID='{1}'  and ParamID='{2}'",
                //            itemNo, process.CPROCESS_NO, arr[2].ToString().Trim());
                //        DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
                //        if (dt != null && dt.Rows.Count > 0)
                //        {
                //            item.CDEFAULT_VALUE = dt.Rows[0][0].ToString();
                //        }
                //        else
                //        {
                //            //rst.Success = false;
                //            //rst.Content = $"{item.CDEFAULT_VALUE}参数获取失败，请检查MI视图";
                //            //return rst;
                //            item.CDEFAULT_VALUE = "";
                //        }
                //    }
                //    else
                //    {
                //        rst.Success = false;
                //        rst.Content = $"{item.CDEFAULT_VALUE}参数格式错误，正确格式:$工序编码$参数编码";
                //        return rst;
                //    }
                //}
                //else if (item.CDEFAULT_VALUE_TYPE == 2)
                //{
                //    //存储过程
                //    string[] arr = item.CDEFAULT_VALUE.Split('$');
                //    if (arr.Length > 2)
                //    {
                //        var p1 = new SugarParameter("@processId", processId);
                //        var p2 = new SugarParameter("@templateId", templateId);
                //        var p3 = new SugarParameter("@orderNo", orderNo);
                //        var p4 = new SugarParameter("@itemNo", itemNo);
                //        var p5 = new SugarParameter("@qty", qty);
                //        var p6 = new SugarParameter("@unit", unit);
                //        var p7 = new SugarParameter("@machineCode", machineCode);
                //        var p8 = new SugarParameter("@param", arr[2].ToString().Trim());
                //        var prst = new SugarParameter("@result", "", true);
                //        var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GET_SFC_IPQC_VALUE", p1, p2, p3, p4, p5, p6, p7, p8, prst);
                //        if (prst.Value != DBNull.Value)
                //        {
                //            item.CDEFAULT_VALUE = prst.Value.ToString();
                //        }
                //        else
                //        {
                //            //rst.Success = false;
                //            //rst.Content = $"{item.CDEFAULT_VALUE}参数获取失败，请检查存储过程SP_GET_SFC_IPQC_VALUE";
                //            //return rst;
                //            item.CDEFAULT_VALUE = "";
                //        }
                //    }
                //    else
                //    {
                //        rst.Success = false;
                //        rst.Content = $"{item.CDEFAULT_VALUE}参数格式错误，正确格式:$SP_GET_SFC_IPQC_VALUE$参数名";
                //        return rst;
                //    }
                //}
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 通过工序对应的工单
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMoByProcess(long procesdId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_BD_PROCESS model = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().FirstAsync(x => x.CID == procesdId);
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"工序Id{procesdId}在MES系统不存在";
                    return rst;
                }
                //获取工序
                var datas = await DBProvider.MainDB.Queryable<TBL_MO, VW_WIP_Online,TBL_BD_ITEM>((a, b,c) => new object[]  {
                JoinType.Left, a.CMO_LOT==b.FlowCardNo,JoinType.Left,a.CITEM_ID==c.CID})
                .Where((a, b) => b.ProcessID == model.CPROCESS_NO && (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(b.ProductID, "")).Contains(condition))
                .Take(100)
                .OrderBy(a => a.CORDER_NO)//升序
                .Select((a, b,c) => new
                {
                    a.CID,
                    CMO_LOT = a.CORDER_NO,
                    CLOT = a.CMO_LOT,
                    CITEM_NO = b.ProductID,
                    c.CUSTOMER_CODE,
                    a.CPLAN_QTY
                }).ToListAsync();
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
        /// 导入IPQC模板关联信息
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> ImportIpqcTemplate(List<TBL_QM_TEMPLATE_LINK> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "没有任何数据，新增数据失败！";
                    return rst;
                }
                List<TBL_QM_TEMPLATE_LINK> datass = new List<TBL_QM_TEMPLATE_LINK>();
                foreach (var item in list)
                {
                    TBL_NP_TEMPLATE model = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().FirstAsync(x => x.CTEMPLATE_TYPE_ID == 3 && x.CTEMPLATE_CODE == item.CTEMPLATE_CODE);
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = $"模板编码{item.CTEMPLATE_CODE}不存在!";
                        return rst;
                    }
                    TBL_BD_PROCESS modelwc = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().FirstAsync(x => x.CPROCESS_NO == item.CPROCESS_NO);
                    if (modelwc == null)
                    {
                        rst.Success = false;
                        rst.Content = $"工序编码{item.CPROCESS_NO}不存在!";
                        return rst;
                    }

                    TBL_NP_TEMPLATE NT = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().FirstAsync(x => x.CTEMPLATE_TYPE_ID == 3 && x.CTEMPLATE_CODE == item.CTEMPLATE_CODE);
                    TBL_BD_PROCESS BP = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().FirstAsync(x => x.CPROCESS_NO == item.CPROCESS_NO);
                    if (!await DBProvider.MainDB.Queryable<TBL_QM_TEMPLATE_LINK>().AnyAsync(x => x.CTEMPLATE_ID == NT.CID && x.CPROCESS_ID == BP.CID))
                    {
                        TBL_QM_TEMPLATE_LINK modelA = new TBL_QM_TEMPLATE_LINK();
                        modelA.CTEMPLATE_ID = item.CTEMPLATE_ID;
                        modelA.CPROCESS_ID = item.CPROCESS_ID;
                        datass.Add(modelA);
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = $"工序编码{item.CPROCESS_NO}重复!";
                        return rst;
                    }
                    item.CTEMPLATE_ID = model.CID;
                    item.CPROCESS_ID = modelwc.CID;
                    item.CUSER_CREATED = CurrentUserName;
                    item.CUSER_MODIFIED = CurrentUserName;
                }

                var result = await DBProvider.MainDB.Insertable<TBL_QM_TEMPLATE_LINK>(list).ExecuteCommandAsync();
                rst.Success = true;
                rst.Content = "导入成功！";
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
