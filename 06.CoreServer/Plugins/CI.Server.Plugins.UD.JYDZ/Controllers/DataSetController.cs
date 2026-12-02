using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/jydz/MD/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MD")]
    public class DataSetController : BaseRepository<TBL_EAP_TAG>
    {
        private readonly ISqlSugarClient db;
        public DataSetController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            db = SqlSugarConnect("server=192.168.64.82;uid=sa;pwd=jydz@123456;database=CIEAP;Connect Timeout=10;");
        }

        /// <summary>
        /// 下拉框
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetListById()
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await db.Queryable<TBL_EAP_TAG>()
                    .Distinct()
                    .Select(a => new
                    {
                        a.CDEVICE_NAME,//原子描述
                        a.CDEVICE_ID,
                    }).ToListAsync();
                functionResult.Success = true;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }


        /// <summary>
        /// 设备实时数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetListByDataSetId(int deviceid,string group, int pageIndex, int pageSize,DateTime startTime ,DateTime endTime)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
               

                RefAsync<int> totalCount = 0;
                var datas = await db.Queryable<TBL_EAP_CURRENT_DATA, TBL_EAP_TAG>((a,b)=> new object[] { SqlSugar.JoinType.Inner, a.CTAG_ID == b.CTAG_ID })                    
                     .WhereIF(!string.IsNullOrEmpty(group), (a, b) => b.CGROUP_NAME == group)
                    .WhereIF(deviceid != 0, (a,b) => b.CDEVICE_ID == deviceid)
                    .OrderBy((a,b)=>b.CTAG_SERIAL,OrderByType.Asc)
                    .Select((a,b) =>new
                    {
                        a.CTAG_ID,
                        a.CDATETIME_MODIFIED,
                        a.CDT,
                        CVALUE_TYPE=b.CUNIT,
                        a.CVALUE,
                        b.CTAG_NAME,
                        b.CTAG_PATH,
                        b.CTAG_SERIAL,
                    }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                functionResult.Success = true;
                functionResult.Datas = datas;
                functionResult.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 设备实时数据(根据设备编号)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetListByDataCWCNO(string cwc_no, string group, int pageIndex, int pageSize, DateTime startTime, DateTime endTime)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
               RefAsync<int> totalCount = 0;
                var datas = await db.Queryable<TBL_EAP_CURRENT_DATA, TBL_EAP_TAG, TBL_EAP_DEVICE_LINK>((a, b, c) => new object[] { SqlSugar.JoinType.Inner, a.CTAG_ID == b.CTAG_ID, SqlSugar.JoinType.Left,a.CDEVICE_ID == c.CDEVICE_ID.ToString() })
                     // .Where((a, b, c) => a.CDATETIME_MODIFIED >= startTime && a.CDATETIME_MODIFIED <= endTime && b.CGROUP_NAME == group)
                     .WhereIF(!string.IsNullOrEmpty(group), (a, b,c) => b.CGROUP_NAME == group)
                    .WhereIF(!string.IsNullOrWhiteSpace(cwc_no), (a, b,c) => c.CDEVICE_NO==cwc_no)
                    .OrderBy((a, b, c) => b.CTAG_SERIAL, OrderByType.Asc)
                    .Select((a, b, c) => new
                    {
                        a.CTAG_ID,
                        a.CDATETIME_MODIFIED,
                        a.CDT,
                        CVALUE_TYPE = b.CUNIT,
                        a.CVALUE,
                        b.CTAG_NAME,
                        b.CTAG_PATH,
                        b.CTAG_SERIAL,
                        c.CDEVICE_ID,
                        b.CDEVICE_NAME,
                        c.CDEVICE_NO
                    }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                functionResult.Success = true;
                functionResult.Datas = datas;
                functionResult.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 设备详细数据
        /// </summary>
        /// <param name="tagId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetListByDataSet(int tagId, int pageIndex, int pageSize, DateTime startTime, DateTime endTime)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await db.SqlQueryable<TBL_EAP_DATA>($"SELECT a.CID,a.CDATETIME_CREATED,a.CTAG_ID,a.CVALUE,b.CUNIT  FROM TBL_EAP_DATA_{DateTime.Now.ToString("yyyyMM")} a" +
                    $" INNER JOIN TBL_EAP_TAG b ON a.CTAG_ID=b.CTAG_ID WHERE  a.CDATETIME_CREATED>= '{startTime}' AND  a.CDATETIME_CREATED <= '{endTime}' AND a.CTAG_ID = {tagId} ")//ORDER BY CDATETIME_CREATED DESC
                    .OrderBy(a=>a.CDATETIME_CREATED,OrderByType.Desc)
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

               

                functionResult.Success = true;
                functionResult.Datas = datas;
                functionResult.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }



        /// <summary>
        /// 数据库连接
        /// </summary>
        /// <param name="Connection"></param>
        /// <returns></returns>
        public SqlSugarClient SqlSugarConnect(string Connection)
        {
            SqlSugarClient sqlSugarClient = new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = Connection,
                DbType = SqlSugar.DbType.SqlServer,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute
            });
            return sqlSugarClient;
        }

    }
}
