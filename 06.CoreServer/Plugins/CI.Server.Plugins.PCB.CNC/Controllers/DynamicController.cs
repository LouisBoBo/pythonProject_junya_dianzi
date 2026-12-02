using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using MathNet.Numerics;
using MathNet.Numerics.Statistics.Mcmc;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using System.Net;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 夹头动态测试服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class DynamicController : BaseRepository<TBL_EAM_DRILL_RUNOUT>
    {
        public DynamicController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 夹头动态测试查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_DRILL_RUNOUT, TBL_BD_WC, TBL_SYS_USER>((a, b, c) => new object[] {
                    JoinType.Left, a.CWC_ID==b.CID, JoinType.Left, a.CUSER_CREATED==c.CUSER_NAME})
                    .Where((a, b, c) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                    .WhereIF(condition != "", (a, b, c) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(condition))
                    .Select((a, b, c) => new
                    {
                        a.CID,
                        a.CWC_ID,
                        b.CWC_NO,
                        b.CWC_NAME,
                        a.CSTANDARD_VALUE,
                        a.CSP_INDEX,
                        a.CSPEED_20,
                        a.CSPEED_30,
                        a.CSPEED_40,
                        a.CSPEED_60,
                        a.CSPEED_90,
                        a.CSPEED_120,
                        a.CSPEED_150,
                        a.CSPEED_180,
                        a.CDATETIME_CREATED,
                        a.CUSER_CREATED,
                        c.CDISPLAY_NAME,
                        a.CRESULT,
                        a.CREMARK
                    })
                   .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> BatchAdd(List<TBL_EAM_DRILL_RUNOUT> list)
        {
            FunctionResult rst = new FunctionResult();
            if (list == null || list.Count == 0)
            {
                rst.Success = false;
                rst.Content = "数据为空，新增失败！";
                return rst;
            }
            TBL_EAM_DRILL_RUNOUT model = list[0];
            if (string.IsNullOrEmpty(model.CSTANDARD_VALUE))
            {
                rst.Success = false;
                rst.Content = "标准值不能为空！";
                return rst;
            }
            var datas = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(a => a.CID == model.CWC_ID).First();
            if (datas == null)
            {
                rst.Success = false;
                rst.Content = $"{model.CWC_ID}设备编码在系统不存在！";
                return rst;
            }
            var dt = DBProvider.MainDB.Ado.GetDataTable(string.Format(@"SELECT CID FROM dbo.TBL_EAM_DRILL_RUNOUT
            WHERE DATEPART(MONTH,CDATETIME_CREATED)=DATEPART(MONTH,GETDATE()) AND DATEPART(YEAR,CDATETIME_CREATED)=DATEPART(YEAR,GETDATE())
            AND CWC_ID='{0}'  ", model.CWC_ID));
            if (dt != null && dt.Rows.Count > 0)
            {
                rst.Success = false;
                rst.Content = $"{datas.CWC_NAME}设备在本月已经添加数据，不能重复添加";
                return rst;
            }
            if (datas.CWC_NAME.Contains("钻孔机"))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].CSPEED_30 == 0 || list[i].CSPEED_30 == null || list[i].CSPEED_60 == 0 || list[i].CSPEED_60 == null 
                        || list[i].CSPEED_90 == 0 || list[i].CSPEED_90 == null || list[i].CSPEED_120 == 0 || list[i].CSPEED_120 == null 
                        || list[i].CSPEED_150 == 0 || list[i].CSPEED_150 == null || list[i].CSPEED_180 == 0 || list[i].CSPEED_180 == null)
                    {
                        rst.Success = false;
                        rst.Content = "转速30、转速60、转速90、转速120、转速150、转速180不能为0！";
                        return rst;
                    }
                }
            }
            if (datas.CWC_NAME.Contains("锣机"))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].CSPEED_20 == 0 || list[i].CSPEED_20 == null || list[i].CSPEED_40 == 0 || list[i].CSPEED_40 == null || list[i].CSPEED_60 == 0 || list[i].CSPEED_60 == null)
                    {
                        rst.Success = false;
                        rst.Content = "转速20、转速40、转速60转速不能为0！";
                        return rst;
                    }
                }
            }
            try
            {
                List<TBL_EAM_DRILL_RUNOUT> addList = new List<TBL_EAM_DRILL_RUNOUT>();
                bool istrue = true;
                foreach (var item in list)
                {
                    TBL_EAM_DRILL_RUNOUT entity = new TBL_EAM_DRILL_RUNOUT();
                    entity.CWC_ID = model.CWC_ID;
                    entity.CSTANDARD_VALUE = model.CSTANDARD_VALUE;
                    entity.CSP_INDEX = item.CSP_INDEX;
                    if (datas.CWC_NAME.Contains("锣机"))
                    {
                        if (item.CSPEED_20 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_40 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_60 >= Convert.ToDecimal(model.CSTANDARD_VALUE))
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            istrue = false;
                        }
                        else
                        {
                            item.CRESULT = "ACC";
                        }
                    }
                    else if (datas.CWC_NAME.Contains("钻孔机"))
                    {
                        if (item.CSPEED_30 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_60 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_90 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_120 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_150 >= Convert.ToDecimal(model.CSTANDARD_VALUE) || item.CSPEED_180 >= Convert.ToDecimal(model.CSTANDARD_VALUE))
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            istrue = false;
                        }
                        else
                        {
                            item.CRESULT = "ACC";
                        }
                    }
                    entity.CRESULT = item.CRESULT;
                    entity.CSPEED_20 = item.CSPEED_20;
                    entity.CSPEED_30 = item.CSPEED_30;
                    entity.CSPEED_40 = item.CSPEED_40;
                    entity.CSPEED_60 = item.CSPEED_60;
                    entity.CSPEED_90 = item.CSPEED_90;
                    entity.CSPEED_120 = item.CSPEED_120;
                    entity.CSPEED_150 = item.CSPEED_150;
                    entity.CSPEED_180 = item.CSPEED_180;
                    entity.CREMARK = item.CREMARK;
                    if (string.IsNullOrEmpty(model.CUSER_CREATED) || model.CUSER_CREATED == "SYS")
                    {
                        entity.CUSER_CREATED = base.CurrentUserName;
                    }
                    else
                    {
                        entity.CUSER_CREATED = model.CUSER_CREATED;
                    }
                    entity.CDATETIME_CREATED = DateTime.Now;
                    addList.Add(entity);
                }
                if (istrue == false)
                {
                    //存在NG数据
                    if (model.CREMARK == "")
                    {
                        rst.Success = false;
                        rst.Content = "存在NG数据，备注不能为空！";
                        return rst;
                    }
                    if (model.CSAVE_NUMBER != 2)
                    {
                        //第一次保存需要提示
                        rst.Success = false;
                        rst.Content = "存在NG数据，是否继续提交";
                        return rst;
                    }
                }
                var res = DBProvider.MainDB.Insertable<TBL_EAM_DRILL_RUNOUT>(addList).ExecuteCommand();
                rst.Success = true;
                if (res > 0)
                {
                    rst.Content = "新增成功";
                }
                else
                {
                    rst.Content = "新增失败";
                    rst.Success = false;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "批量导入数据失败，原因：" + ex.Message;
                throw;
            }
            return rst;
        }

    }
}
