using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 公共服务
    /// </summary>
    [Route("api/mep/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "DT")]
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
                    .Where(a => SqlFunc.StartsWith(a.CITEM_NO, "2"))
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
                var datas = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>()
                .WhereIF(condition != "", a => ((SqlFunc.IsNull(a.CPROCESS_NO, "") + SqlFunc.IsNull(a.CPROCESS_NAME, "")).Contains(condition)))
                .OrderBy(a => a.CPROCESS_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    CPROCESS_ID = a.CID,
                    a.CPROCESS_NO,
                    CPROCESS_NAME = a.CPROCESS_NAME + "---" + a.CPROCESS_NO
                }).ToList();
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
        /// 获取设备下拉框
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public dynamic GetEquipmentDatas(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_NAME.Contains("设备") && (SqlFunc.ToString(a.CID) + SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .Select((a, b) => new 
                    {
                        Key = a.CID.ToString(),
                        Value = a.CWC_NO + "-" + a.CWC_NAME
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
        /// 弹窗设备
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public dynamic GetWcDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_NAME.Contains("设备") && (SqlFunc.ToString(a.CID) + SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        CWC_ID = a.CID.ToString(),
                        a.CWC_NO,
                        a.CWC_NAME
                    }).ToList();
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
        /// 扫描设备获取数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWcInfo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = DBProvider.MainDB.Queryable<TBL_BD_WC>()
                .Where(a => a.CWC_NO == condition)
                .Select(a => new
                {
                    CWC_ID = a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"设备编码{condition}在系统不存在";
                    return rst;
                }
                rst.Datas = model;
                rst.Content = $"设备扫描成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 获取数据字典
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDictionaryDatas(string parent)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                .Where(a => a.CPARENT == parent)
                .OrderBy(a => a.CSEQ, OrderByType.Asc)
                .Select(a => new
                {
                    a.CDIC_CODE,
                    a.CDIC_NAME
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

        /// <summary>
        /// 扫描工单获取数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetMoInfo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_MO mo = DBProvider.MainDB.Queryable<TBL_MO>()
                .Where(a => a.CORDER_NO == condition)
                .Select(a => new TBL_MO
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).First();
                if (mo == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{condition}在系统不存在";
                    return rst;
                }
                TBL_BD_ITEM item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .Where(a => a.CID == mo.CITEM_ID)
                .Select(a => new TBL_BD_ITEM
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).First();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{condition}对应产品信息在系统不存在";
                    return rst;
                }
                mo.CITEM_NO = item.CITEM_NO;
                rst.Datas = mo;
                rst.Content = $"工单扫描成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 工单弹窗数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetMoDatas(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => new object[] {
                    JoinType.Inner, a.CITEM_ID==b.CID})
                .WhereIF(condition != "", (a, b) => (SqlFunc.IsNull(a.CORDER_NO, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .Select((a, b) => new
                {
                    a.CID,
                    a.CORDER_NO,
                    a.CITEM_ID,
                    b.CITEM_NO,
                    a.CPLAN_QTY
                }).Take(200).ToList();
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
        /// Excel文件下载
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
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
        /// <summary>
        /// 获取车间信息
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public dynamic GetWorkShop(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Inner, a.CWC_TYPE == b.CID })
                    .Where((a, b) => b.CDIC_CODE.Contains("WORKSHOP") && (SqlFunc.ToString(a.CID) + SqlFunc.IsNull(a.CWC_NO, "") + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(condition))
                    .Select((a, b) => new
                    {
                        CWC_ID = a.CID.ToString(),
                        a.CWC_NO,
                        a.CWC_NAME
                    }).ToList();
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
        /// 通过车间获取设备
        /// </summary>
        /// <param name="wcNo">车间编码</param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public dynamic GetMachineDataByWc(string wcNo, string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC, TBL_BD_WC>((a, b) => new object[] {
                JoinType.Inner, a.CPARENT==b.CID})
                .Where((a, b) => (a.CWC_NO + a.CWC_NAME).Contains(condition) && b.CWC_NO == wcNo)
                .OrderBy(a => a.CWC_NO, OrderByType.Asc)
                .Select((a, b) => new
                {
                    a.CID,
                    a.CWC_NO,
                    a.CWC_NAME
                }).ToList();
                rst.Datas = datas;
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
