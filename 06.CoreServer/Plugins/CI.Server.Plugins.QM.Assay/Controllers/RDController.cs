using CI.Server.Infrastructure;
using CI.Server.Plugins.QM.Assay.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Nest;
using SQLitePCL;
using SqlSugar;
using System.Security.Cryptography.X509Certificates;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.QM.Assay
{
    /// <summary>
    /// 化验研发任务
    /// </summary>
    [Route("api/qm/assay/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Assay")]

    public class RDController : BaseRepository<TBL_QM_ASSAY_LOG>
    {
        public RDController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取研发化验数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endtime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTaskDatas(string condition, DateTime startTime, DateTime endtime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RD_LOG, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_NP_TEMPLATE>((a, b, c, d) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Inner, a.CMEDICINE_TANK_ID == c.CID, JoinType.Left, a.CTEMPLATE_ID == d.CID })
                    .Where((a, b, c, d) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endtime.AddDays(1) && (SqlFunc.IsNull(a.CTASK_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CMEDICINE_TANK_NAME, "") + SqlFunc.IsNull(c.CMEDICINE_TANK_NO, "") + SqlFunc.IsNull(d.CTEMPLATE_CODE, "") + SqlFunc.IsNull(d.CTEMPLATE_NAME, "") + SqlFunc.IsNull(b.CWC_NO, "")).Contains(condition))
                    .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d) => new TBL_QM_ASSAY_RD_LOG
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,
                        CMEDICINE_TANK_NO = c.CMEDICINE_TANK_NO,
                        CMEDICINE_TANK_NAME = c.CMEDICINE_TANK_NAME,
                        CTEMPLATE_CODE = d.CTEMPLATE_CODE,
                        CTEMPLATE_NAME = d.CTEMPLATE_NAME
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

                rst.Success = true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取任务项目详情
        /// </summary>
        /// <param name="logId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTaskItems(long logId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RD_LOG_ITEM>()
                    .Where(a => a.CASSAY_RD_LOG_ID == logId).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 新增研发化验
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddTask(List<AddData> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未提交任何数据！";
                    return rst;
                }
                var medicineId = list[0].CMEDICINE_TANK_ID;
                var medicine = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().FirstAsync(x => x.CID == medicineId);
                if (medicine == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到这个药水缸信息！";
                    return rst;
                }
                TBL_QM_ASSAY_RD_LOG log = new TBL_QM_ASSAY_RD_LOG();
                log.CID = YitIdHelper.NextId();
                log.CTASK_NO = YitIdHelper.NextId().ToString();
                log.CTEMPLATE_ID = medicine.CTEMPLATE_ID;
                log.CMEDICINE_TANK_ID = medicine.CID;
                log.CWC_ID = medicine.CWC_ID;
                log.CASSAY_TIME = DateTime.Now;
                log.CASSAY_USER = CurrentUserName;

                List<TBL_QM_ASSAY_RD_LOG_ITEM> itemlist = new List<TBL_QM_ASSAY_RD_LOG_ITEM>();
                foreach (var item in list)
                {
                    TBL_QM_ASSAY_RD_LOG_ITEM logitem = new TBL_QM_ASSAY_RD_LOG_ITEM();
                    logitem.CASSAY_RD_LOG_ID = log.CID;
                    logitem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                    logitem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                    logitem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                    logitem.CINPUT_VALUE = item.CINPUT_VALUE;
                    logitem.CUNIT = item.CUNIT;
                    logitem.CTEMPLATE_ITEM_ID = item.CTEMPLATE_ITEM_ID;
                    itemlist.Add(logitem);
                }

                var result = DBProvider.MainDB.Insertable<TBL_QM_ASSAY_RD_LOG>(log).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增数据失败！";
                    return rst;
                }
                var result1 = DBProvider.MainDB.Insertable<TBL_QM_ASSAY_RD_LOG_ITEM>(itemlist).ExecuteCommand();
                if (result1 < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增研发化验项目明细失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新研发化验数据
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateTask(List<TBL_QM_ASSAY_RD_LOG_ITEM> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                foreach (var item in list)
                {
                    item.CDATETIME_MODIFIED = DateTime.Now;
                    item.CUSER_MODIFIED = CurrentUserName;
                }
                var ids = list.Select(x => x.CID);
                var olddatas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RD_LOG_ITEM>().Where(x => ids.Contains(x.CID)).ToListAsync();
                if (olddatas.Count > 0)
                {
                    var result1 = DBProvider.MainDB.Deleteable<TBL_QM_ASSAY_RD_LOG_ITEM>(olddatas).ExecuteCommand();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除旧数据失败！";
                        return rst;
                    }
                }
                var result = DBProvider.MainDB.Insertable<TBL_QM_ASSAY_RD_LOG_ITEM>(list).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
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
        /// 删除研发化验数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DeleteTask(TBL_QM_ASSAY_RD_LOG model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var items = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RD_LOG_ITEM>().Where(x => x.CASSAY_RD_LOG_ID == model.CID).ToListAsync();
                if (items.Count > 0)
                {
                    var result1 = DBProvider.MainDB.Deleteable<TBL_QM_ASSAY_RD_LOG_ITEM>(items).ExecuteCommand();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除任务明细数据失败！";
                        return rst;
                    }
                }
                var result = DBProvider.MainDB.Deleteable<TBL_QM_ASSAY_RD_LOG>(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除任务失败！";
                    return rst;
                }
                rst.Success = true;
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
        /// 获取药水缸下拉框数据
        /// </summary>
        /// <param name="condition">查询关键词</param>
        /// <param name="number">数量</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMedicines(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_MEDICINE_TANK>().Where(x => x.CMEDICINE_TANK_NAME.Contains(condition)).Take(number).ToListAsync();
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据药水缸获取项目
        /// </summary>
        /// <param name="medicineId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItems(long medicineId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync($@"select b.CID,b.CTEMPLATE_ITEM_CODE,b.CTEMPLATE_ITEM_NAME,b.CTEMPLATE_ITEM_DESC from TBL_QM_MEDICINE_TANK as a  left join TBL_NP_TEMPLATE_ITEM as b on a.CTEMPLATE_ID=b.CTEMPLATE_ID where a.CID='{medicineId}'");
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 研发化验化验项目查询接口
        /// </summary>
        /// <param name="wcId">工作中心ID</param>
        /// <param name="mtId">药水缸ID</param>
        /// <param name="itemName">项目名称</param>
        /// <param name="startDt">开始时间</param>
        /// <param name="endDt">结束时间</param>
        /// <param name="pageIndex">分页</param>
        /// <param name="pageSize">分页大小</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(long wcId, long mtId, string itemName, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_ASSAY_RD_LOG, TBL_QM_ASSAY_RD_LOG_ITEM, TBL_BD_WC, TBL_QM_MEDICINE_TANK, TBL_NP_TEMPLATE, TBL_SYS_USER>((a, b, c, d, e, f) => new object[] { JoinType.Inner, a.CID == b.CASSAY_RD_LOG_ID, JoinType.Inner, a.CWC_ID == c.CID, JoinType.Inner, a.CMEDICINE_TANK_ID == d.CID, JoinType.Inner, a.CTEMPLATE_ID == e.CID, JoinType.Left, a.CASSAY_USER == f.CUSER_NAME })
                     .Where((a, b, c, d, e, f) => a.CASSAY_TIME >= startDt && a.CASSAY_TIME <= endDt)
                     .WhereIF(wcId != 0, (a, b, c, d, e, f) => a.CWC_ID == wcId)
                     .WhereIF(mtId != 0, (a, b, c, d, e, f) => a.CMEDICINE_TANK_ID == mtId)
                     .WhereIF(itemName != "", (a, b, c, d, e, f) => b.CTEMPLATE_ITEM_NAME.Contains(itemName))
                    .OrderBy((a, b, c, d, e, f) => a.CASSAY_TIME, OrderByType.Desc)
                    .Select((a, b, c, d, e, f) => new
                    {
                        c.CWC_NO,
                        c.CWC_NAME,
                        d.CMEDICINE_TANK_NO,
                        d.CMEDICINE_TANK_NAME,
                        e.CTEMPLATE_CODE,
                        e.CTEMPLATE_NAME,
                        a.CTASK_NO,
                        a.CASSAY_TIME,
                        CASSAY_USER_NAME=f.CDISPLAY_NAME,
                        b.CTEMPLATE_ITEM_NAME,
                        b.CINPUT_VALUE,
                        b.CUNIT,
                        a.CDATETIME_CREATED,
                        b.CTEMPLATE_ITEM_DESC
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

                rst.Success= true;
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
    /// <summary>
    /// 手动任务提交参数
    /// </summary>
    public class AddData
    {
        /// <summary>
        /// 药水缸ID
        /// </summary>
        public long CMEDICINE_TANK_ID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long CTEMPLATE_ITEM_ID { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        public string CTEMPLATE_ITEM_CODE { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string CTEMPLATE_ITEM_NAME { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string CTEMPLATE_ITEM_DESC { get; set; }
        /// <summary>
        /// 化验值
        /// </summary>
        public string CINPUT_VALUE { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT { get; set; }

    }
}
