using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 轴稼动率
    /// </summary>
    [Route("api/jydz/eap")]
    [ApiExplorerSettings(GroupName = "AXLE")]
    public class AxleOeeController : BaseRepository<VW_TBL_EAP_EACH_AXLE_OEE_RESULT>
    {
        private readonly ISqlSugarClient db;
        public AxleOeeController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {

            db = DBProvider.MainDB;

        }

        /// <summary>
        /// 钻机单轴稼动率  
        /// </summary>
        /// <returns></returns>
        [HttpGet("axle/oee")]
        public FunctionResult GetDrillEachAxleOeeWc(string type, string factory, string condition, DateTime? startTime, DateTime? endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var tempType = type.Equals("钻机") ? "钻机" : "锣机";

                var datas = db.Queryable<VM_EAP_DEVICE>()
                      .LeftJoin<VW_TBL_EAP_EACH_AXLE_OEE_RESULT>((a, b) => a.CID.ToString() == b.CDEVICE_ID)
                      .WhereIF(!string.IsNullOrWhiteSpace(type), (a, b) => a.CDEVICE_NAME.Contains(tempType))
                      .WhereIF(!string.IsNullOrWhiteSpace(factory), (a, b) => a.CDEVICE_DESC == factory)
                      .WhereIF(!string.IsNullOrWhiteSpace(condition), (a, b) => a.CDEVICE_NO.Contains(condition) || a.CDEVICE_NAME.Contains(condition))
                      .WhereIF(startTime.HasValue, (a, b) => b.CSHIFT_DATE >= startTime!.Value)
                      .WhereIF(endTime.HasValue, (a, b) => b.CSHIFT_DATE <= endTime!.Value)
                      .GroupBy((a, b) => new { a.CDEVICE_DESC, a.CDEVICE_NO, a.CDEVICE_NAME, b.CAXLE_NO, b.CSHIFT_DATE })
                      .Select((a, b) => new DrillEachAxleOeeDTO
                      {
                          CFACTORY = a.CDEVICE_DESC,
                          CDEVICE_NO = a.CDEVICE_NO,
                          CDEVICE_NAME = a.CDEVICE_NAME,
                          CAXLE_NO = b.CAXLE_NO,
                          CWORK = SqlFunc.AggregateSum(b.CWORK),
                          CTOTAL = SqlFunc.AggregateSum(b.CTOTAL),
                          COEE_RATE = SqlFunc.AggregateSum(b.CWORK) / SqlFunc.AggregateSum(b.CTOTAL),
                          CSHIFT_DATE = b.CSHIFT_DATE
                      }).ToList();


                var result = datas.GroupBy(r => new { r.CFACTORY, r.CDEVICE_NO, r.CDEVICE_NAME, r.CSHIFT_DATE })
                     .Select(x => new DrillEachAxleOeeResultDTO
                     {
                         CFACTORY = x.Key.CFACTORY,
                         CDEVICE_NO = x.Key.CDEVICE_NO,
                         CDEVICE_NAME = x.Key.CDEVICE_NAME,
                         CSHIFT_DATE = x.Key.CSHIFT_DATE,
                         CSHIFT_DATE_TXT = x.Key.CSHIFT_DATE.ToString("yyyy-MM-dd"),
                         CAXLE_ONE_OEE_RATE = x.Where(p => p.CAXLE_NO == 1).Select(m => m.COEE_RATE).FirstOrDefault(),
                         CAXLE_TWO_OEE_RATE = x.Where(p => p.CAXLE_NO == 2).Select(m => m.COEE_RATE).FirstOrDefault(),
                         CAXLE_THREE_OEE_RATE = x.Where(p => p.CAXLE_NO == 3).Select(m => m.COEE_RATE).FirstOrDefault(),
                         CAXLE_FOUR_OEE_RATE = x.Where(p => p.CAXLE_NO == 4).Select(m => m.COEE_RATE).FirstOrDefault(),
                         CAXLE_FIVE_OEE_RATE = x.Where(p => p.CAXLE_NO == 5).Select(m => m.COEE_RATE).FirstOrDefault(),
                         CAXLE_SIX_OEE_RATE = x.Where(p => p.CAXLE_NO == 6).Select(m => m.COEE_RATE).FirstOrDefault(),
                         CAXLE_ONE_OEE_RATE_TXT = x.Where(p => p.CAXLE_NO == 1).Select(m => m.COEE_RATE).FirstOrDefault().ToString("P"),
                         CAXLE_TWO_OEE_RATE_TXT = x.Where(p => p.CAXLE_NO == 2).Select(m => m.COEE_RATE).FirstOrDefault().ToString("P"),
                         CAXLE_THREE_OEE_RATE_TXT = x.Where(p => p.CAXLE_NO == 3).Select(m => m.COEE_RATE).FirstOrDefault().ToString("P"),
                         CAXLE_FOUR_OEE_RATE_TXT = x.Where(p => p.CAXLE_NO == 4).Select(m => m.COEE_RATE).FirstOrDefault().ToString("P"),
                         CAXLE_FIVE_OEE_RATE_TXT = x.Where(p => p.CAXLE_NO == 5).Select(m => m.COEE_RATE).FirstOrDefault().ToString("P"),
                         CAXLE_SIX_OEE_RATE_TXT = x.Where(p => p.CAXLE_NO == 6).Select(m => m.COEE_RATE).FirstOrDefault().ToString("P"),
                     }).ToList();

                rst.Datas = result;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Content = ex.Message;
                rst.Success = false;
            }
            return rst;
        }

    }
}
