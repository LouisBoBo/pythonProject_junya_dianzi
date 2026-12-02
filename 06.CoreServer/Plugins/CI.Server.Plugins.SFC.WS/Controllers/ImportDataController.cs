using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;
using NetTaste;
using NPOI.SS.Formula.PTG;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.SFC.WS
{
    [Route("api/sfc/ws/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SFC_WS")]
    public class ImportDataController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public ImportDataController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取所有模板
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllTemplate(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                .Where(a => a.CTEMPLATE_TYPE_ID == 1 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + SqlFunc.IsNull(a.CTEMPLATE_DESC, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    a.CTEMPLATE_CODE,
                    a.CTEMPLATE_NAME
                }).OrderBy(a => a.CTEMPLATE_CODE, OrderByType.Asc).ToListAsync();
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
        /// 生产记录数据导入
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Save(FILE_MODEL model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_NP_TEMPLATE template = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                    .Where(x => x.CID == model.CTEMPLATE_ID).FirstAsync();
                if (template == null)
                {
                    rst.Success = false;
                    rst.Content = $"模板ID{model.CTEMPLATE_ID}不存在";
                    return rst;
                }
                List<TBL_NP_TEMPLATE_ITEM> templateItem = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE_ITEM>()
                    .Where(x => x.CTEMPLATE_ID == model.CTEMPLATE_ID).ToListAsync();
                if (!templateItem.Any())
                {
                    rst.Success = false;
                    rst.Content = $"模板{template.CTEMPLATE_NAME}不存在";
                    return rst;
                }
                if (string.IsNullOrEmpty(model.CFILE_BASE64))
                {
                    rst.Content = $"数据为空，保存失败!";
                    rst.Success = false;
                    return rst;
                }
                string strbase64 = model.CFILE_BASE64.Trim().Substring(model.CFILE_BASE64.IndexOf(",") + 1);//将,以前的多余字符删除
                DataTable dataTable;
                var currentSuffix = Path.GetExtension(model.CFILE_NAME)?.ToLower();//获取文件格式
                if (currentSuffix != ".xlsx")
                {
                    rst.Content = $"文件格式不正确，请选择xlsx文件";
                    rst.Success = false;
                    return rst;
                }
                byte[] fileBytes = Convert.FromBase64String(strbase64);//将base64转成字节
                dataTable = MiniExcelHelper.QueryAsDataTable(fileBytes, true, null, currentSuffix, "A1");
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    rst.Content = $"文件解析失败，请重新上传";
                    rst.Success = false;
                    return rst;
                }
                if (dataTable.Columns.Count < templateItem.Count)
                {
                    rst.Content = $"文件格式不正确，请参考模板项目";
                    rst.Success = false;
                    return rst;
                }
                if (dataTable.Columns[0].ColumnName.ToString().Trim() == "工序编码")
                {
                    rst.Content = $"文件格式不正确，第一列必须是工序编码";
                    rst.Success = false;
                    return rst;
                }
                if (dataTable.Columns[1].ColumnName.ToString().Trim() == "设备编码")
                {
                    rst.Content = $"文件格式不正确，第二列必须是设备编码";
                    rst.Success = false;
                    return rst;
                }
                if (dataTable.Columns[2].ColumnName.ToString().Trim() == "产品型号")
                {
                    rst.Content = $"文件格式不正确，第三列必须是产品型号";
                    rst.Success = false;
                    return rst;
                }
                if (dataTable.Columns[3].ColumnName.ToString().Trim() == "报工数量")
                {
                    rst.Content = $"文件格式不正确，第四列必须是报工数量";
                    rst.Success = false;
                    return rst;
                }

                List<TBL_BD_ITEM> itemDatas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().ToListAsync();
                List<TBL_BD_PROCESS> processDatas = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().ToListAsync();
                List<TBL_BD_WC> wcDatas = await DBProvider.MainDB.Queryable<TBL_BD_WC>().ToListAsync();

                foreach (var item in templateItem)
                {
                    int index = -1;
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        if (item.CTEMPLATE_ITEM_NAME == dataTable.Columns[i].ColumnName)
                        {
                            index = 1;
                            item.CROW_COLUMN = i;
                        }
                    }
                    if (index == -1)
                    {
                        rst.Content = $"项目名称：{item.CTEMPLATE_ITEM_NAME}在Excel文件中不存在";
                        rst.Success = false;
                        return rst;
                    }
                }
                string user = CurrentUserName;
                DateTime dt = DateTime.Now;
                List<TBL_SFC_WS_LOG> list = new List<TBL_SFC_WS_LOG>();
                List<TBL_SFC_WS_LOG_ITEM> listItem = new List<TBL_SFC_WS_LOG_ITEM>();
                for (int i = 1; i < dataTable.Rows.Count; i++)
                {
                    string processNo = dataTable.Rows[i][0].ToString().Trim();
                    var processInfo = processDatas.Where(a => a.CPROCESS_NO == processNo).FirstOrDefault();
                    if (processInfo == null || processInfo.CID == null)
                    {
                        rst.Content = $"第{i + 1}行工序编码在系统中不存在";
                        rst.Success = false;
                        return rst;
                    }
                    string wcNo = dataTable.Rows[i][1].ToString().Trim();
                    var wcInfo = wcDatas.Where(a => a.CWC_NO == wcNo).FirstOrDefault();
                    if (wcInfo == null || wcInfo.CID == null)
                    {
                        rst.Content = $"第{i + 1}行设备编码在系统中不存在";
                        rst.Success = false;
                        return rst;
                    }
                    string itemNo = dataTable.Rows[i][2].ToString().Trim();
                    var itemInfo = itemDatas.Where(a => a.CITEM_NO == itemNo).FirstOrDefault();
                    if (itemInfo == null || itemInfo.CID == null)
                    {
                        rst.Content = $"第{i + 1}行产品型号在系统中不存在";
                        rst.Success = false;
                        return rst;
                    }
                    string numberStr = dataTable.Rows[i][3].ToString().Trim();//报工数量
                    int number = 0;
                    if(!int.TryParse(numberStr, out number ))
                    {
                        rst.Content = $"第{i + 1}行报工数量格式不正确";
                        rst.Success = false;
                        return rst;
                    }
                    TBL_SFC_WS_LOG log = new TBL_SFC_WS_LOG();
                    log.CUSER_CREATED = user;
                    log.CDATETIME_CREATED = dt;
                    log.CTEMPLATE_ID= model.CTEMPLATE_ID;
                    log.CWC_ID = wcInfo.CID;
                    log.CPROCESS_ID=processInfo.CID;
                    log.CREMARK = "导入";
                    log.CITEM_ID = itemInfo.CID;
                    log.CWORK_TYPE = 1;
                    log.CSTART_USER_NAME = user;
                    log.CSTART_TIME = dt;
                    log.CEND_USER_NAME = user;
                    log.CEND_TIME = dt;
                    log.CWORK_NUMBER = number;
                    log.CIS_FINISH = "Y";
                    log.CIS_WIP = "N";
                    log.CIS_CHECK = "N";
                    log.CSTATUS = 0;
                    log.CNG_NUMBER =  0;//不良数量
                    log.CSCRAP_NUMBER =  0;//报废数量
                    string shift = "白班";
                    if (dt.Hour < 8 || dt.Hour > 19)
                    {
                        shift = "晚班";
                    }
                    log.CSHIFT = shift;
                    list.Add(log);
                    //从第5列开始循环
                    for (int j = 4; j < dataTable.Columns.Count; j++)
                    {
                        var item = templateItem.Where(a => a.CROW_COLUMN == j).FirstOrDefault();
                        if (item != null && item.CID != null)
                        {
                            TBL_SFC_WS_LOG_ITEM logItem = new TBL_SFC_WS_LOG_ITEM();
                            logItem.CWS_LOG_ID = log.CID;
                            logItem.CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE;
                            logItem.CTEMPLATE_ITEM_NAME = item.CTEMPLATE_ITEM_NAME;
                            logItem.CTEMPLATE_ITEM_DESC = item.CTEMPLATE_ITEM_DESC;
                            logItem.CSEQ = item.CSEQ;
                            logItem.CTEMPLATE_ITEM_TAG = item.CTEMPLATE_ITEM_TAG;
                            logItem.CSTANDARD_VALUE_TYPE = 0;
                            logItem.CSTANDARD_VALUE = item.CSTANDARD_VALUE;
                            logItem.CUNIT = item.CUNIT;
                            logItem.CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE;
                            logItem.CSTANDARD_MAX_ALLOW = "Y";
                            logItem.CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE;
                            logItem.CSTANDARD_MIN_ALLOW = "Y";
                            logItem.CALARM_MAX_VALUE = item.CALARM_MAX_VALUE;
                            logItem.CALARM_MIN_VALUE = item.CALARM_MIN_VALUE;
                            logItem.CINPUT_VALUE = dataTable.Rows[i][j].ToString().Trim();
                            logItem.CRESULT = 1;
                            logItem.CREMARK = "导入";
                            listItem.Add(logItem);
                        }
                    }                    
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var dadd = NDB.Insertable<TBL_SFC_WS_LOG>(list).ExecuteCommand();
                        if (dadd < 1 || dadd != list.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录新增失败，已回滚！";
                            return rst;
                        }
                        var dadd2 = NDB.Insertable<TBL_SFC_WS_LOG_ITEM>(listItem).ExecuteCommand();
                        if (dadd2 < 1 || dadd2 != listItem.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "生产记录项目新增失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"数据导入成功";
                        NDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
