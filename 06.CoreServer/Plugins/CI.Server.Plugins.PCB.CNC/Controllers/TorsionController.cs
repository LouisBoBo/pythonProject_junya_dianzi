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
    /// 夹头扭力测试服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class TorsionController : BaseRepository<TBL_EAM_DRILL_TWISTING_FORCE>
    {
        public TorsionController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 夹头扭力测试查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetAllData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_DRILL_TWISTING_FORCE, TBL_BD_WC, TBL_SYS_USER>((a, b, c) => new object[] {
                JoinType.Left, a.CWC_ID==b.CID, JoinType.Left, a.CUSER_CREATED==c.CUSER_NAME})
                    .Where((a, b, c) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                    .WhereIF(condition != "", (a, b, c) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "")).Contains(condition))
                    .Select((a, b, c) => new TBL_EAM_DRILL_TWISTING_FORCE
					{
                        CID = SqlFunc.GetSelfAndAutoFill(a.CWC_ID),
                        CWC_NAME = b.CWC_NAME,
                        CWC_NO=b.CWC_NO,
                        CDISPLAY_NAME = c.CDISPLAY_NAME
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
        public FunctionResult BatchAdd(List<TBL_EAM_DRILL_TWISTING_FORCE> list)
        {
            FunctionResult rst = new FunctionResult();
            if (list == null || list.Count == 0)
            {
                rst.Success = false;
                rst.Content = "数据为空，新增失败！";
                return rst;
            }
            TBL_EAM_DRILL_TWISTING_FORCE model = list[0];
            if (string.IsNullOrEmpty(model.CNumberofaxes))
            {
                rst.Success = false;
                rst.Content = "轴数不能为空！";
                return rst;
            }
            if (string.IsNullOrEmpty(model.CSTANDARD_VALUE))
            {
                rst.Success = false;
                rst.Content = "标准值不能为空！";
                return rst;
            }
            var datas = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(a => a.CID == model.CWC_ID).First();
            if(datas==null)
            {
                rst.Success = false;
                rst.Content = $"{model.CWC_ID}设备编码在系统不存在！";
                return rst;
            }
            var dt = DBProvider.MainDB.Ado.GetDataTable(string.Format(@"SELECT CID FROM dbo.TBL_EAM_DRILL_TWISTING_FORCE
            WHERE DATEPART(MONTH,CDATETIME_CREATED)=DATEPART(MONTH,GETDATE()) AND DATEPART(YEAR,CDATETIME_CREATED)=DATEPART(YEAR,GETDATE()) 
            AND CWC_ID='{0}'  ", model.CWC_ID));
            if (dt != null && dt.Rows.Count > 0)
            {
                rst.Success = false;
                rst.Content = $"{datas.CWC_NAME}设备在本月已经添加数据，不能重复添加";
                return rst;
            }
            try
            {
                List<TBL_EAM_DRILL_TWISTING_FORCE> addList = new List<TBL_EAM_DRILL_TWISTING_FORCE>();
                bool istrue = true;
                foreach (var item in list)
                {
                    TBL_EAM_DRILL_TWISTING_FORCE entity = new TBL_EAM_DRILL_TWISTING_FORCE();
                    entity.CWC_ID = model.CWC_ID;
                    entity.CSTANDARD_VALUE = model.CSTANDARD_VALUE;
                    entity.CNumberofaxes = model.CNumberofaxes;
                    if (datas.CWC_NAME.Contains("锣机"))
                    {
                        if ((item.CSP1 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP2 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP3 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP4 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP5 <= 150 || item.CSP6 <= Convert.ToDecimal(entity.CSTANDARD_VALUE)) && model.CNumberofaxes == "6轴")
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            //item.Color = "Red";
                            istrue = false;
                        }
                        else if ((item.CSP1 <= 150 || item.CSP2 <= 150 || item.CSP3 <= 150 || item.CSP4 <= 150) && model.CNumberofaxes == "4轴")
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            //item.Color = "Red";
                            istrue = false;
                        }
                        else if ((item.CSP1 <= 150 || item.CSP2 <= 150) && model.CNumberofaxes == "2轴")
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            //item.Color = "Red";
                            istrue = false;
                        }
                        else
                        {
                            item.CRESULT = "ACC";
                            //item.Color = "Black";
                        }
                    }
                    else if (datas.CWC_NAME.Contains("钻孔机"))
                    {
                        if ((item.CSP1 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP2 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP3 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP4 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP5 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP6 <= Convert.ToDecimal(entity.CSTANDARD_VALUE)) && model.CNumberofaxes == "6轴")
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            //item.Color = "Red";
                            istrue = false;
                        }
                        else if ((item.CSP1 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP2 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP3 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP4 <= Convert.ToDecimal(entity.CSTANDARD_VALUE)) && model.CNumberofaxes == "4轴")
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            //item.Color = "Red";
                            istrue = false;
                        }
                        else if ((item.CSP1 <= Convert.ToDecimal(entity.CSTANDARD_VALUE) || item.CSP2 <= Convert.ToDecimal(entity.CSTANDARD_VALUE)) && model.CNumberofaxes == "2轴")
                        {
                            entity.CREMARK = item.CREMARK;
                            item.CRESULT = "NG";
                            //item.Color = "Red";
                            istrue = false;
                        }
                        else
                        {
                            item.CRESULT = "ACC";
                            //item.Color = "Black";
                        }
                    }
                    entity.CRESULT = item.CRESULT;
                    entity.CSP1 = item.CSP1;
                    entity.CSP2 = item.CSP2;
                    entity.CSP3 = item.CSP3;
                    entity.CSP4 = item.CSP4;
                    entity.CSP5 = item.CSP5;
                    entity.CSP6 = item.CSP6;
                    entity.CSP7 = item.CSP7;
                    entity.CSP8 = item.CSP8;
                    entity.CSP9 = item.CSP9;
                    entity.CSP10 = item.CSP10;
                    entity.CSP11 = item.CSP11;
                        
                    entity.CSP12 = item.CSP12;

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
                var res = DBProvider.MainDB.Insertable<TBL_EAM_DRILL_TWISTING_FORCE>(addList).ExecuteCommand();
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
