using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]
    public class MedicineTankController : BaseRepository<TBL_QM_MEDICINE_TANK>
    {
        public MedicineTankController(IUnitOfWork unitOfWork,
    IHttpContextAccessor httpContext,
    IConfiguration configuration,
    ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 药水缸信息查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="wcId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMedicineTank(string condition, long wcId, int pageIndex, int pageSize)
        {
            RefAsync<int> totalCount = 0;
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK, TBL_BD_WC, TBL_NP_TEMPLATE>((A, B, C) => new object[] {
                    JoinType.Left,A.CWC_ID == B.CID,JoinType.Left,A.CTEMPLATE_ID == C.CID
                }).WhereIF(wcId != 0, (A, B, C) => A.CWC_ID == wcId)
                    .Where((A, B, C) => (A.CMEDICINE_TANK_NO + A.CMEDICINE_TANK_NAME).Contains(condition))
                .Select((A, B, C) => new
                {
                    CID = A.CID,
                    CWC_ID = A.CWC_ID,
                    CWC_NO = B.CWC_NO,
                    CWC_NAME = B.CWC_NO+"|"+B.CWC_NAME,
                    A.CDATETIME_CREATED,
                    CMEDICINE_TANK_NAME = A.CMEDICINE_TANK_NAME,
                    CMEDICINE_TANK_NO = A.CMEDICINE_TANK_NO,
                    CREMARK = A.CREMARK,
                    CTEMPLATE_ID = A.CTEMPLATE_ID,
                    //CTEMPLATE_ID = C.CID,
                    CTEMPLATE_CODE = C.CTEMPLATE_CODE,
                    CTEMPALTE_NAME = C.CTEMPLATE_NAME,
                    CTEMPALTE_TYPE_ID = C.CTEMPLATE_TYPE_ID,
                    A.CSTATE
                }).OrderBy(A => A.CDATETIME_CREATED, OrderByType.Desc).ToPageListAsync(pageIndex, pageSize,totalCount);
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

        //删除药水缸信息DeleteMedicineTank
        [HttpPost]
        public async Task<FunctionResult> DeleteMedicineTank(TBL_QM_MEDICINE_TANK model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                if (DBProvider.MainDB.Queryable<TBL_QM_ASSAY_LOG>().Where(it => it.CMEDICINE_TANK_ID == model.CID).Any())
                {
                    rst.Content = $"药水缸已经使用，不能删除";
                    rst.Success = false;
                    return rst;
                }
                if (DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK, TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK>((a, b) => new object[] { JoinType.Inner, a.CMEDICINE_TANK_NO == b.CTEMP_NO }).Where((a, b) => a.CID == model.CID).Any())
                {
                    rst.Content = $"药水缸已经关联SPC管制特性，不能删除";
                    rst.Success = false;
                    return rst;
                }
                var result =await DBProvider.MainDB.Deleteable<TBL_QM_MEDICINE_TANK>(model).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除数据失败！";
                    return rst;
                }
               
                rst.Success = true;
                rst.Content = "删除数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        //搜索药水缸信息SearchMedicineTank
        [HttpGet]
        public async Task<FunctionResult> SearchMedicineTank(string Condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync($@"SELECT B.CID GID,B.CWC_NAME,A.CMEDICINE_TANK_NO,A.CMEDICINE_TANK_NAME,A.CREMARK,A.CID
                                                FROM TBL_QM_MEDICINE_TANK A
                                                LEFT JOIN TBL_BD_WC B ON A.CWC_ID= B.CID
                                                WHERE CMEDICINE_TANK_NAME = '{Condition}' ");
               
                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = datas.Rows.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //编辑药水缸信息并保存SaveMedicineTank
        [HttpPost]
        public async Task<FunctionResult> SaveMedicineTank(TBL_QM_MEDICINE_TANK model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                model.CUSER_MODIFIED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                var result = await DBProvider.MainDB.Updateable<TBL_QM_MEDICINE_TANK>(model).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "修改数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "修改成功！";
               
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        //新增信息AddMedicineTank
        [HttpPost]
        public async Task<FunctionResult> AddMedicineTank(TBL_QM_MEDICINE_TANK model)
        {
            FunctionResult fr = new FunctionResult();
            try
            {
                if (DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().Where(x => x.CMEDICINE_TANK_NO == model.CMEDICINE_TANK_NO).Any())
                {
                    fr.Success = false;
                    fr.Content = $"编号{model.CMEDICINE_TANK_NO}已存在!";
                    return fr;
                }
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_CREATED = DateTime.Now;
                var datas =await DBProvider.MainDB.Insertable<TBL_QM_MEDICINE_TANK>(model).ExecuteCommandAsync();
                fr.Datas = datas;
                fr.Content = "保存成功！";
                fr.Success = true;
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message.ToString();
            }
            return fr;
        }
        //药水缸下拉框数据
        [HttpGet]
        public async Task<FunctionResult> GetMtLikeData(string condition, int number,string wcid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                long wcidl = 0;
                try
                {
                    wcidl = Int64.Parse(wcid);
                }
                catch (Exception) 
                {
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>()
                    .WhereIF(wcidl != 0, a => a.CWC_ID == wcidl)
                    .Where(A => A.CSTATE == "A" && (A.CMEDICINE_TANK_NO + A.CMEDICINE_TANK_NAME).Contains(condition))
                     .OrderBy(A => A.CMEDICINE_TANK_NO, OrderByType.Asc)
                .Select(A => new
                {
                    A.CID,
                    A.CMEDICINE_TANK_NO,
                    A.CMEDICINE_TANK_NAME
                }).Take(number).ToListAsync();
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
        /// 获取药水缸信息
        /// </summary>
        /// <param name="wcId"></param>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMtLikeDataByWc(long wcId, string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>()
                    .WhereIF(wcId != 0, a => a.CWC_ID == wcId)
                    .Where(A => (A.CMEDICINE_TANK_NO + A.CMEDICINE_TANK_NAME).Contains(condition))
                    .OrderBy(A=>A.CMEDICINE_TANK_NO,OrderByType.Asc)
                .Select(A => new
                {
                    A.CID,
                    A.CMEDICINE_TANK_NO,
                    A.CMEDICINE_TANK_NAME
                }).Take(number).ToListAsync();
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
        /// 获取药水缸工作中心
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWcLikeData(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas =await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_QM_MEDICINE_TANK>((a, b) => new object[] {
                JoinType.Inner, a.CID==b.CWC_ID})
                .Where((a, b) => (a.CWC_NO + a.CWC_NAME).Contains(condition))
                .OrderBy((a, b) => a.CWC_NO, SqlSugar.OrderByType.Asc)
                .Select((a, b) => new
                {
                    a.CID,
                    a.CWC_NO,
                    CWC_NAME=a.CWC_NO+"|"+a.CWC_NAME
                }).GroupBy(a => a.CID).GroupBy(a => a.CWC_NO).GroupBy(a => a.CWC_NAME).Take(number).ToListAsync();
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
        /// 通过药水缸获取项目
        /// </summary>
        /// <param name="mtId"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDataByMt(long mtId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK, TBL_NP_TEMPLATE, TBL_NP_TEMPLATE_ITEM>((a, b, c) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID, JoinType.Inner, b.CID==c.CTEMPLATE_ID})
                    .WhereIF(mtId != 0, (a, b, c) => a.CID == mtId)
                    .Where((a, b, c) => (c.CTEMPLATE_ITEM_NAME).Contains(condition))
                .Select((a, b, c) => new
                {
                    c.CTEMPLATE_ITEM_CODE,
                    c.CTEMPLATE_ITEM_NAME
                }).ToListAsync();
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
        /// 扫描药水缸条码获取信息
        /// </summary>
        /// <param name="mtNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMtByNo(string mtNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                string[] arr = mtNo.Split(';');
                List<TBL_QM_MEDICINE_TANK> list = new List<TBL_QM_MEDICINE_TANK>();
                foreach (var item in arr)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        var model = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>()
                        .FirstAsync(A => A.CMEDICINE_TANK_NO == item);
                        if (model == null)
                        {
                            rst.Success = false;
                            rst.Content = $"编号{mtNo}不存在，请重新扫描!";
                            return rst;
                        }
                        list.Add(model);
                    }
                }
                rst.Datas = list;
               
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        //药水缸信息导入
        [HttpPost]
        public async Task<FunctionResult> ImportMedicineTank(List<TBL_QM_MEDICINE_TANK> list)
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
                
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK, TBL_BD_WC, TBL_NP_TEMPLATE>((A, B, C) => new object[] {
                    JoinType.Left,A.CWC_ID == B.CID,JoinType.Left,A.CTEMPLATE_ID == C.CID
                }).ToListAsync();
                foreach (var item in list)
                {
                    if (datas.Any(x => x.CMEDICINE_TANK_NO == item.CMEDICINE_TANK_NO) == true)
                    {
                        rst.Success = false;
                        rst.Content = $"编号{item.CMEDICINE_TANK_NO}已存在!";
                        return rst;
                    }
                    TBL_NP_TEMPLATE model = DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CTEMPLATE_NAME == item.CTEMPLATE_NAME).First();
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = $"模板名称{item.CTEMPLATE_NAME}不存在!";
                        return rst;
                    }
                    TBL_BD_WC modelwc = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == item.CWC_NO).First();
                    if (modelwc == null)
                    {
                        rst.Success = false;
                        rst.Content = $"工作中心{item.CWC_NO}不存在!";
                        return rst;
                    }
                    item.CTEMPLATE_ID = model.CID;
                    item.CWC_ID = modelwc.CID;
                    item.CUSER_CREATED = CurrentUserName;
                    item.CUSER_MODIFIED = CurrentUserName;
                }

                var result = await DBProvider.MainDB.Insertable<TBL_QM_MEDICINE_TANK>(list).ExecuteCommandAsync();
               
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
        /// <summary>
        /// 获取药水缸设备
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWcDatas(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE == "EQUIPMENT")
                    .WhereIF(condition != "", (a, b) => (a.CWC_NO + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .OrderBy((a, b) => a.CWC_NO, OrderByType.Asc)
                    .Select((a, b) => new TBL_BD_WC
                    {
                        CID = a.CID,
                        CWC_NO=a.CWC_NO,
                        CWC_NAME=a.CWC_NO+"|"+a.CWC_NAME
                    }).Take(number).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
               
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
