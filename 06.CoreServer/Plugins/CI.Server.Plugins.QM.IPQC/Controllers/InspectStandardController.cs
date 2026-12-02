using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.QM.IPQC.Models;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.QM.IPQC.Controllers
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class InspectStandardController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {
        public InspectStandardController(IUnitOfWork unitOfWork,
          IHttpContextAccessor httpContext,
          IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 产品表查询
        /// </summary>
        /// <param name="condition">CITEM_NO</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(string condition,int pageIndex, int pageSize)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                await DBProvider.EAPDB.BeginTranAsync();

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
               .WhereIF(condition != "", a => (SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CITEM_NAME, "")).Contains(condition))
                .Where(a => a.CITEM_SOURCE == "M")
               .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
               .Select(a => new
               {
                   a.CID,//产品表标识符
                   a.CITEM_NO,//产品编号
                   a.CITEM_VERSION,//产品版本
                   a.CITEM_NAME,//产品名称
                   a.CITEM_SPEC,//产品规格
               }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                await DBProvider.EAPDB.CommitTranAsync();
                functionResult.Success = true;
                functionResult.TotalRows = totalCount;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                await DBProvider.EAPDB.RollbackTranAsync();
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }


        /// <summary>
        /// 添加检验标准
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddInspection(List<TBL_BD_ITEM_INSPECTION_STANDARD> model)
        {
            var rst = new FunctionResult();
            try
            {
                List<TBL_BD_ITEM_INSPECTION_STANDARD> listDatas = new List<TBL_BD_ITEM_INSPECTION_STANDARD>();
                List<TBL_BD_ITEM_INSPECTION_STANDARD> UpdateDatas = new List<TBL_BD_ITEM_INSPECTION_STANDARD>();
                int count = 0;
                foreach (var item in model)
                {
                    count++;
                   // var data = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().FirstAsync(x => x.CITEM_ID == item.CITEM_ID && x.CPROCESS_ID == item.CPROCESS_ID && x.CTYPE == item.CTYPE && x.CINSPECTION_TYPE == item.CINSPECTION_TYPE && x.CTEMP_ID == item.CTEMP_ID && x.CTEMP_ITEM_ID == item.CTEMP_ITEM_ID);
                    var data = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().FirstAsync(x => x.CITEM_ID == item.CITEM_ID && x.CPROCESS_ID == item.CPROCESS_ID && x.CTEMP_ID == item.CTEMP_ID && x.CTEMP_ITEM_ID == item.CTEMP_ITEM_ID);
                    if (data != null)
                    {
                        decimal? CREAL_MIN_STANDARD = 0;
                        if (item.CMIN_STANDARD > 0)
                        {
                            CREAL_MIN_STANDARD = item.CMIN_STANDARD - item.CMIN_TOLERANCE;
                        }
                        data.CDATETIME_MODIFIED = DateTime.Now;
                        data.CUSER_MODIFIED = CurrentUserName;
                        //data.CITEM_ID = item.CITEM_ID;
                        //data.CPROCESS_ID = item.CPROCESS_ID;
                        //data.CTEMP_ID = item.CTEMP_ID;
                        //data.CTEMP_ITEM_ID = item.CTEMP_ITEM_ID;
                        data.CSTANDARD = item.CSTANDARD;
                        data.CMAX_STANDARD = item.CMAX_STANDARD;
                        data.CMIN_STANDARD = item.CMIN_STANDARD;
                        data.CMAX_TOLERANCE = item.CMAX_TOLERANCE;
                        data.CMIN_TOLERANCE = item.CMIN_TOLERANCE;
                        data.CMAX_WARN = item.CMAX_WARN;
                        data.CMIN_WARN = item.CMIN_WARN;
                        data.CREAL_MAX_STANDARD = item.CMAX_STANDARD + item.CMAX_TOLERANCE;
                        data.CREAL_MIN_STANDARD = CREAL_MIN_STANDARD;
                        data.CINSPECTION_TYPE = item.CINSPECTION_TYPE;
                        data.CCOMPARE_SYMBOL = item.CCOMPARE_SYMBOL;
                        data.CTYPE = item.CTYPE;
                        data.CREMARK = item.CREMARK;


                        UpdateDatas.Add(data);
                        /*rst.Success = false;
                        rst.Content = $"行{count} 一个产品在同一个工序同一个模板同一个项目同一个检验类型同一个比较类型只允许有一种标准值！";
                        return rst;*/
                    }
                    else
                    {
                        decimal? CREAL_MIN_STANDARD = 0;
                        if (item.CMIN_STANDARD > 0)
                        {
                            CREAL_MIN_STANDARD = item.CMIN_STANDARD - item.CMIN_TOLERANCE;
                        }

                        TBL_BD_ITEM_INSPECTION_STANDARD datas = new TBL_BD_ITEM_INSPECTION_STANDARD()
                        {
                            CID = YitIdHelper.NextId(),
                            CDATETIME_CREATED = DateTime.Now,
                            CUSER_CREATED = CurrentUserName,
                            CDATETIME_MODIFIED = DateTime.Now,
                            CUSER_MODIFIED = CurrentUserName,
                            CITEM_ID = item.CITEM_ID,
                            CPROCESS_ID = item.CPROCESS_ID,
                            CTEMP_ID = item.CTEMP_ID,
                            CTEMP_ITEM_ID = item.CTEMP_ITEM_ID,
                            CSTANDARD = item.CSTANDARD,
                            CMAX_STANDARD = item.CMAX_STANDARD,
                            CMIN_STANDARD = item.CMIN_STANDARD,
                            CMAX_TOLERANCE = item.CMAX_TOLERANCE,
                            CMIN_TOLERANCE = item.CMIN_TOLERANCE,
                            CMAX_WARN = item.CMAX_WARN,
                            CMIN_WARN = item.CMIN_WARN,
                            CREAL_MAX_STANDARD = item.CMAX_STANDARD + item.CMAX_TOLERANCE,
                            CREAL_MIN_STANDARD = CREAL_MIN_STANDARD,
                            CINSPECTION_TYPE = item.CINSPECTION_TYPE,
                            CCOMPARE_SYMBOL = item.CCOMPARE_SYMBOL,
                            CTYPE = item.CTYPE,
                            CREMARK = item.CREMARK
                        };
                        listDatas.Add(datas);
                    }
                }
                if (UpdateDatas.Count>0)
                {
                    var updateResult = await DBProvider.MainDB.Updateable<TBL_BD_ITEM_INSPECTION_STANDARD>(UpdateDatas).ExecuteCommandAsync();
                    if (updateResult < 1)
                    {
                        rst.Success = false;
                        rst.Content = "更新失败";
                        return rst;
                    }
                }


                if (listDatas.Count > 0)
                {
                    var result = await DBProvider.MainDB.Insertable<TBL_BD_ITEM_INSPECTION_STANDARD>(listDatas).ExecuteCommandAsync();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "添加失败";
                        return rst;
                    }
                }
               
                rst.Success = true;
                rst.Content = "添加数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 更新产品检验标准数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateInspection(List<TBL_BD_ITEM_INSPECTION_STANDARD> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<TBL_BD_ITEM_INSPECTION_STANDARD> listDatas = new List<TBL_BD_ITEM_INSPECTION_STANDARD>();
                List<TBL_BD_ITEM_INSPECTION_STANDARD> listDatas1 = new List<TBL_BD_ITEM_INSPECTION_STANDARD>();
                foreach (var item in list)
                {
                    var data = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().FirstAsync(x => x.CITEM_ID == item.CITEM_ID && x.CPROCESS_ID == item.CPROCESS_ID && x.CTEMP_ID == item.CTEMP_ID && x.CTEMP_ITEM_ID == item.CTEMP_ITEM_ID);
                    if (data != null)
                    {
                        listDatas1.Add(data);
                    }

                    TBL_BD_ITEM_INSPECTION_STANDARD model = new TBL_BD_ITEM_INSPECTION_STANDARD();
                    model.CID = YitIdHelper.NextId();
                    model.CDATETIME_CREATED = DateTime.Now;
                    model.CUSER_CREATED = CurrentUserName;
                    model.CDATETIME_MODIFIED = DateTime.Now;
                    model.CUSER_MODIFIED = CurrentUserName;
                    model.CITEM_ID = item.CITEM_ID;
                    model.CPROCESS_ID = item.CPROCESS_ID;
                    model.CTEMP_ID = item.CTEMP_ID;
                    model.CTEMP_ITEM_ID = item.CTEMP_ITEM_ID;
                    //decimal standard = 0;
                    //if (decimal.TryParse(item.CSTANDARD_VALUE, out standard))
                    //{
                    //    model.CSTANDARD = standard;
                    //}
                    model.CSTANDARD = item.CSTANDARD;
                    model.CMAX_STANDARD = item.CMAX_STANDARD;
                    model.CMIN_STANDARD = item.CMIN_STANDARD;
                    model.CMAX_TOLERANCE = item.CMAX_TOLERANCE;
                    model.CMIN_TOLERANCE = item.CMIN_TOLERANCE;
                    model.CMAX_WARN = item.CMAX_WARN;
                    model.CMIN_WARN = item.CMIN_WARN;
                    model.CREAL_MAX_STANDARD = item.CMAX_STANDARD + (item.CMAX_TOLERANCE == null ? 0 : item.CMAX_TOLERANCE);
                    model.CREAL_MIN_STANDARD = item.CMIN_STANDARD - (item.CMIN_TOLERANCE == null ? 0 : item.CMIN_TOLERANCE);
                    model.CINSPECTION_TYPE = item.CINSPECTION_TYPE;
                    model.CCOMPARE_SYMBOL = item.CCOMPARE_SYMBOL;
                    model.CTYPE = item.CTYPE;
                    model.CREMARK = item.CREMARK;

                    listDatas.Add(model);
                }
                var db = DBProvider.MainDB;
                db.BeginTran();
                if (listDatas1.Count > 0)
                {
                    var result = db.Deleteable<TBL_BD_ITEM_INSPECTION_STANDARD>(listDatas1).ExecuteCommand();
                    if (result < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "删除旧的产品检验标准数据失败！";
                        return rst;
                    }
                }
                if (listDatas.Count > 0)
                {
                    var result = db.Insertable<TBL_BD_ITEM_INSPECTION_STANDARD>(listDatas).ExecuteCommand();
                    if (result < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "新增产品检验标准数据失败！";
                        return rst;
                    }
                }
                db.CommitTran();
                rst.Success = true;
                rst.Content = "更新产品检验标准成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 模糊搜索产品编码获取数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetLikeData(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .WhereIF(condition!="", a => (SqlFunc.IsNull(a.CITEM_NO, "")+ SqlFunc.IsNull(a.CITEM_NAME, "")).Contains(condition))
                .Where(a=>a.CITEM_SOURCE == "M")
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_SPEC,
                    a.CITEM_VERSION,
                    a.CITEM_DESC

                }).ToListAsync();
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 获取产品检验关联工序
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessLinks(long itemId)
        {
           /* SELECT
  C.CID AS CPROCESS_ID, C.CPROCESS_NAME
  FROM dbo.VW_PRODUCT_ROUTE A
  INNER JOIN dbo.TBL_BD_ITEM B ON A.CITEM_NO = B.CITEM_NO AND B.CITEM_VERSION = A.CITEM_VERSION
  INNER JOIN dbo.TBL_BD_PROCESS C ON A.CPROCESS_NO = C.CPROCESS_NO
  WHERE B.CID = '3273420692300001'*/
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<VW_PRODUCT_ROUTE, TBL_BD_ITEM, TBL_BD_PROCESS>((a, b, c)
                    => new object[] { JoinType.Inner,a.CITEM_NO == b.CITEM_NO && b.CITEM_VERSION == a.CITEM_VERSION, JoinType.Inner, a.CPROCESS_NO == c.CPROCESS_NO })
                    .Where((a,b,c)=>b.CID == itemId).Select((a,b,c)=> new
                    {
                        CPROCESS_ID = c.CID,
                        c.CPROCESS_NAME,
                        c.CPROCESS_NO,

                    }).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 通过产品CID、工序CID获取模板项目
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetInspect(GET_INSPECT_DATA data)
        {
            /*通过产品CID、工序CID获取模板项目：
    SELECT
    C.CID AS CPROCESS_ID,
  C.CPROCESS_NAME,
  E.CTEMPLATE_NAME,
  F.CTEMPLATE_ITEM_NAME
  FROM dbo.VW_PRODUCT_ROUTE A
  INNER JOIN dbo.TBL_BD_ITEM B ON A.CITEM_NO = B.CITEM_NO AND B.CITEM_VERSION = A.CITEM_VERSION
  INNER JOIN dbo.TBL_BD_PROCESS C ON A.CPROCESS_NO = C.CPROCESS_NO
  INNER JOIN dbo.TBL_QM_TEMPLATE_LINK D ON C.CID = D.CPROCESS_ID
  INNER JOIN dbo.TBL_NP_TEMPLATE E ON D.CTEMPLATE_ID = E.CID
  INNER JOIN dbo.TBL_NP_TEMPLATE_ITEM F ON E.CID = F.CTEMPLATE_ID
  WHERE B.CID = '3273420692300001'--产品ID
  AND C.CID = 6264139472699397--工序ID
  ORDER BY A.CSEQ, E.CTEMPLATE_NAME, F.CSEQ*/

            FunctionResult rst = new FunctionResult();
            try
            {

                var datas = await DBProvider.MainDB.Queryable<VW_PRODUCT_ROUTE, TBL_BD_ITEM, TBL_BD_PROCESS, TBL_QM_TEMPLATE_LINK, TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_ITEM>((a, b, c, d, e, f)
                => new object[] { JoinType.Inner, a.CITEM_NO == b.CITEM_NO && b.CITEM_VERSION == a.CITEM_VERSION, JoinType.Inner, a.CPROCESS_NO == c.CPROCESS_NO ,
                    JoinType.Inner,c.CID == d.CPROCESS_ID,JoinType.Inner,d.CTEMPLATE_ID == e.CID,JoinType.Inner,e.CID == f.CTEMPLATE_ID})
                .Where((a, b, c, d, e, f) => b.CID == data.itemId)//&& c.CID == processId  //&& f.CSTANDRAD_SOURCE == "ITEM_STANDARD_SOURCE"
                .WhereIF(data.processId.Count() > 0, (a, b, c) => data.processId.Contains(c.CID))
                .Select((a, b, c, d, e, f) => new
                {
                    CITEM_ID = b.CID,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    CPROCESS_ID = c.CID,
                    c.CPROCESS_NAME,
                    CTEMPLATE_ID = e.CID,
                    e.CTEMPLATE_NAME,
                    CTEMPLATE_ITEM_ID = f.CID,
                    f.CTEMPLATE_ITEM_NAME
                }).ToListAsync();

                List<IPQC_ITEM_PROCESS> ListNowData = new List<IPQC_ITEM_PROCESS>();
                foreach (var item in datas)
                {
                    var oldData = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().FirstAsync(x => x.CITEM_ID == item.CITEM_ID && x.CPROCESS_ID == item.CPROCESS_ID && x.CTEMP_ID == item.CTEMPLATE_ID && x.CTEMP_ITEM_ID == item.CTEMPLATE_ITEM_ID);
                    IPQC_ITEM_PROCESS nowData = new IPQC_ITEM_PROCESS()
                    {
                        CITEM_ID = item.CITEM_ID,
                        CITEM_NO = item.CITEM_NO,
                        CITEM_NAME = item.CITEM_NAME,
                        CPROCESS_ID = item.CPROCESS_ID,
                        CPROCESS_NAME = item.CPROCESS_NAME,
                        CTEMPLATE_ID = item.CTEMPLATE_ID,
                        CTEMP_ID = item.CTEMPLATE_ID,
                        CTEMPLATE_NAME = item.CTEMPLATE_NAME,
                        CTEMPLATE_ITEM_ID = item.CTEMPLATE_ITEM_ID,
                        CTEMP_ITEM_ID = item.CTEMPLATE_ITEM_ID,
                        CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME,
                    };

                    if (oldData != null)
                    {
                        decimal standard = 0;
                        if (decimal.TryParse(oldData.CSTANDARD, out standard))
                        {
                            nowData.CSTANDARD = standard;
                        }
                        else
                        {
                            nowData.CSTANDARD = null;
                        }
                        nowData.CMAX_STANDARD = oldData.CMAX_STANDARD;
                        nowData.CMIN_STANDARD = oldData.CMIN_STANDARD;
                        nowData.CMAX_TOLERANCE = oldData.CMAX_TOLERANCE;
                        nowData.CMIN_TOLERANCE = oldData.CMIN_TOLERANCE;
                        nowData.CMAX_WARN = oldData.CMAX_WARN;
                        nowData.CMIN_WARN = oldData.CMIN_WARN;
                        nowData.CREAL_MAX_STANDARD = oldData.CREAL_MAX_STANDARD;
                        nowData.CREAL_MIN_STANDARD = oldData.CREAL_MIN_STANDARD;
                        nowData.CINSPECTION_TYPE = oldData.CINSPECTION_TYPE;
                        nowData.CCOMPARE_SYMBOL = oldData.CCOMPARE_SYMBOL;
                        nowData.CTYPE = oldData.CTYPE;
                        nowData.CREMARK = oldData.CREMARK;
                        nowData.CTEMP_ID = oldData.CTEMP_ID;
                        nowData.CTEMP_ITEM_ID = oldData.CTEMP_ITEM_ID;
                    }
                    ListNowData.Add(nowData);
                }

                rst.Datas = ListNowData;
                rst.Success = true;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取检验类型信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInspectTypes()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //List<InspectType> rstdata = new List<InspectType>();
                //rstdata.Add(new InspectType() { Code = "1",Name="首件" });
                //rstdata.Add(new InspectType() { Code = "2",Name="巡检" });
                //rstdata.Add(new InspectType() { Code = "3",Name="尾检" });

                var rstdata = DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>().Where(a => a.CPARENT == "IPQC_TYPE")
                    .Select(a => new { Code = a.CDIC_CODE, Name = a.CDIC_NAME }).ToList();
                rst.Datas = rstdata;
                rst.Success = true;
                rst.TotalRows = rstdata.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


    }
}
