using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using System.IO;

namespace CI.Server.Plugins.PCB.SPC
{
    /// <summary>
    /// 公共服务
    /// </summary>
    [Route("api/spc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class CommonController : BaseRepository<TBL_BD_ITEM>
    {
        public CommonController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取产品档案
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetItemDatas(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .WhereIF(condition != "", a => ((SqlSugar.SqlFunc.IsNull(a.CITEM_NO, "")).Contains(condition)))
                .OrderBy(a => a.CITEM_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CITEM_ID = a.CID,
                    a.CITEM_NO,
                    a.CITEM_NAME,
                    a.CITEM_VERSION
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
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
        /// 获取所有工序信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllProcessDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CPROCESS_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    a.CPROCESS_NAME
                }).ToList();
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
        /// 获取单位
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUnitList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_UNIT>().Where(x => x.CPARENT_UNIT_ID != null).ToList();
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
        /// 获取设备
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetEquipmentDatas(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_NAME.Contains("设备") && (SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        CWC_ID = a.CID.ToString(),
                        CWC_NAME = a.CWC_NO + "：" + a.CWC_NAME
                    }).Take(number).ToList();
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
        /// SPC图车间下拉框查询接口
        /// </summary>
        /// <param name="type"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetProcess(int type, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var chart = "";
                if (type == 1)
                {
                    chart = "IMR_CHART";
                }
                else
                {
                    chart = "Xbar_R_CHART";
                }
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_WC, TBL_BD_WC>((a, b, c) => new object[] {
                    JoinType.Inner, a.CWC_ID == b.CID, JoinType.Inner, b.CPARENT == c.CID })
                    .Where((a, b, c) => a.CCHART_TYPE == chart && (c.CWC_NO + SqlFunc.IsNull(c.CWC_NAME, "")).Contains(condition))
                    .Select((a, b, c) => new
                    {
                        CPROCESS_ID = c.CID,
                        CPROCESS_NAME = c.CWC_NAME
                    }).MergeTable().GroupBy(a => a.CPROCESS_ID).GroupBy(a => a.CPROCESS_NAME).ToList();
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
        /// SPC图设备下拉框查询接口
        /// </summary>
        /// <param name="type"></param>
        /// <param name="processId"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetEquipments(int type, long processId, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var chart = "";
                if (type == 1)
                {
                    chart = "IMR_CHART";
                }
                else
                {
                    chart = "Xbar_R_CHART";
                }
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC, TBL_BD_WC>((a, b) => new object[] { JoinType.Inner, a.CWC_ID == b.CID })
                    .Where((a, b) => a.CCHART_TYPE == chart && b.CPARENT == processId && (b.CWC_NO + b.CWC_NAME).Contains(condition))
                    .Select((a, b) => new
                    {
                        a.CWC_ID,
                        b.CWC_NAME
                    }).MergeTable().GroupBy(a => a.CWC_ID).GroupBy(a => a.CWC_NAME).ToList();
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
        /// SPC图管制特性下拉框查询接口
        /// </summary>
        /// <param name="type"></param>
        /// <param name="wcId"></param>
        /// <param name="processId"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetCharacteristic(int type, long wcId, long processId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var chart = "";
                if (type == 1)
                {
                    chart = "IMR_CHART";
                }
                else
                {
                    chart = "Xbar_R_CHART";
                }
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_CONTROL_CHARACTERISTIC>()
                    .Where(x => x.CCHART_TYPE == chart && x.CWC_ID == wcId)
                    .Select(x => new { x.CID, x.CVARIABLE_NAME }).ToList();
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
        /// 获取判异规则
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetRuleOfDissentList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SPC_RULE_OF_DISSENT>()
                    .Select(x => new { Key = x.CID.ToString(), Value = x.CDESC.Replace("n", x.CCOUNT.ToString()) })
                    .ToList();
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
        /// 获取产品信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetItems(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int counts = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CITEM_NO.Contains(condition))
                    .Select(x => new
                    {
                        CID = x.CID,
                        CITEM_NO = x.CITEM_NO,
                        CITEM_SPEC = x.CITEM_SPEC
                    }).ToPageList(pageIndex, pageSize, ref counts);
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = counts;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public async Task<FunctionResult> GetAll_TEMPLATE_TYPE()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_TYPE>()
                .Select(a => new
                {
                    a.CID,
                    a.CTEMPLATE_TYPE_NAME
                }).ToListAsync();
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


        public class TBL_NP_TEMPLATE_TYPE
        {

            public long CID { get; set; }
            public string CTEMPLATE_TYPE_CODE { get; set; }
            public string CTEMPLATE_TYPE_NAME { get; set; }
            public string CTEMPLATE_TYPE_DESC { get; set; }
            public long? CPARENT_ID { get; set; }

        }


        /// <summary>
        /// Excel文件下载
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic DownloadFile(string fileName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string filePath = System.Environment.CurrentDirectory + "\\Files\\Excel";
                var filename = filePath + "\\" + fileName;
                if (!System.IO.File.Exists(filename))
                {
                    rst.Success = false;
                    rst.Content = "文件找不到，请联系管理上传文件";
                    return rst;
                }
                var base64Str = DocumentToBase64Str(filename);
                rst.Success = true;
                rst.Datas = base64Str;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        public string DocumentToBase64Str(string fileName)
        {
            FileStream filestream = new FileStream(fileName, FileMode.Open);
            byte[] bt = new byte[filestream.Length];
            //调用read读取方法
            filestream.Read(bt, 0, bt.Length);
            string base64Str = Convert.ToBase64String(bt);

            filestream.Close();
            return base64Str;
        }
    }
}
