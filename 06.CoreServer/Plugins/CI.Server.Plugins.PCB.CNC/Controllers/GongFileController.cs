using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Diagnostics;
using System.Net;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 锣带服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class GongFileController : BaseRepository<TBL_EAP_GONG_FILE>
    {
        public GongFileController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 锣带上传列表查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPageDatas(string condition, string startTime, string endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE, TBL_BD_ITEM, TBL_BD_PROCESS, TBL_SYS_USER, TBL_SYS_SERVER>((a, b, c, d, e) => new object[] {
                    JoinType.Left,a.CITEM_ID==b.CID,
                    JoinType.Left,a.CPROCESS_ID==c.CID,
                    JoinType.Left,a.CUSER_CREATED==d.CUSER_NAME,
                    JoinType.Left,e.CSERVICE_NO == "GONG_FILE_UPLOAD"
                     })
                    .Where((a, b, c, d, e) => (SqlSugar.SqlFunc.IsNull(b.CITEM_VERSION, "") + SqlSugar.SqlFunc.IsNull(d.CDISPLAY_NAME, "") + SqlSugar.SqlFunc.IsNull(b.CITEM_NO, "") + SqlSugar.SqlFunc.IsNull(c.CPROCESS_NAME, "") + SqlSugar.SqlFunc.IsNull(a.CFILE_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= DateTime.Parse(startTime) && a.CDATETIME_CREATED <= DateTime.Parse(endTime))
                .OrderBy((a, b, c, d, e) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, d, e) => new TBL_EAP_GONG_FILE
                {
                    UriString = e.CSERVICE_PATH,
                    CID = a.CID,
                    CITEM_ID = a.CITEM_ID,
                    CPARAM_X = a.CPARAM_X,
                    CPARAM_Y = a.CPARAM_Y,
                    CFILE_DIRECTORY = a.CFILE_DIRECTORY,
                    CFILE_NAME = a.CFILE_NAME,
                    CFILE_TYPE = a.CFILE_TYPE,
                    CMD5 = a.CMD5,
                    CPROCESS_ID = a.CPROCESS_ID,
                    CSTACK_QTY = a.CSTACK_QTY,
                    CDEPTH = a.CDEPTH,
                    CDATETIME_CREATED = a.CDATETIME_CREATED,
                    CDATETIME_MODIFIED = a.CDATETIME_MODIFIED,
                    CSTATE = a.CSTATE,
                    CREMARK = a.CREMARK,
                    CITEM_NO = b.CITEM_NO,
                    CITEM_VERSION = b.CITEM_VERSION,
                    //CPROCESS_NAME = c.CPROCESS_NAME,
                    CPROCESS_NAME = c.CPROCESS_NO.Trim() + "_" + c.CPROCESS_NAME,
                    CUSER_CREATED = a.CUSER_CREATED,
                    CDISPLAY_NAME = d.CDISPLAY_NAME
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
        /// 验证锣带文件
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> CheckGongFile(List<ModelDrillFilePath> list)
        {
            FunctionResult rst = new FunctionResult();
            if (list == null || list.Count == 0)
            {
                rst.Success = false;
                rst.Content = "数据为空，上传失败！";
                return rst;
            }
            try
            {
                int i = 0;
                long itemId = 0;
                string itemNo = "";
                string itemVersion = "";
                string parpamX = "";
                string parpamY = "";
                foreach (ModelDrillFilePath model in list)
                {
                    if (i > 0)
                    {
                        string strItemName1, strItemName2;
                        if (list[i - 1].FilePath.Contains("（"))
                            strItemName1 = list[i - 1].FilePath.Split('（')[0].ToLower();
                        else if (list[i - 1].FilePath.Contains("("))
                            strItemName1 = list[i - 1].FilePath.Split('(')[0].ToLower();
                        else
                            strItemName1 = list[i - 1].FilePath.Split('.')[0].ToLower();
                        if (list[i].FilePath.Contains("（"))
                            strItemName2 = list[i].FilePath.Split('（')[0].ToLower();
                        else if (list[i].FilePath.Contains("("))
                            strItemName2 = list[i].FilePath.Split('(')[0].ToLower();
                        else
                            strItemName2 = list[i].FilePath.Split('.')[0].ToLower();
                        if (strItemName1 != strItemName2)
                        {
                            rst.Success = false;
                            rst.Content = "厂内料号与前一个不一致！";
                            return rst;
                        }
                        string strX_Y1, strX_Y2;
                        if (list[i - 1].FilePath.Contains("(") || list[i - 1].FilePath.Contains(")"))
                            strX_Y1 = list[i - 1].FilePath.Split('(')[1].ToLower().Split(')')[0];
                        else if (list[i - 1].FilePath.Contains("（") || list[i - 1].FilePath.Contains("）"))
                            strX_Y1 = list[i - 1].FilePath.Split('（')[1].ToLower().Split('）')[0];
                        else
                            strX_Y1 = "";
                        if (list[i].FilePath.Contains("(") || list[i].FilePath.Contains(")"))
                            strX_Y2 = list[i].FilePath.Split('(')[1].ToLower().Split(')')[0];
                        else if (list[i].FilePath.Contains("（") || list[i].FilePath.Contains("）"))
                            strX_Y2 = list[i].FilePath.Split('（')[1].ToLower().Split('）')[0];
                        else
                            strX_Y2 = "";
                        if (strX_Y1 != strX_Y2)
                        {
                            rst.Success = false;
                            rst.Content = "涨缩与前一个不一致！";
                            return rst;
                        }
                    }
                    if (Path.GetFileName(model.FilePath).Contains("(") || Path.GetFileName(model.FilePath).Contains("（"))
                    {
                        if (Path.GetFileName(model.FilePath).Split('(').Length == 2)
                        {
                            itemNo = Path.GetFileName(model.FilePath).Split('(')[0];
                            itemVersion = itemNo.Substring(itemNo.Length - 2);
                            TBL_BD_ITEM itemModel = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == itemNo && a.CITEM_VERSION == itemVersion).First();
                            if (itemModel == null)
                            {
                                rst.Success = false;
                                rst.Content = "厂内料号与版本号有误！";
                                return rst;
                            }
                            itemId = itemModel.CID;
                            //解析涨缩值
                            try
                            {
                                string x_Test = Path.GetFileName(model.FilePath).Split('(')[1].ToLower().Split('x')[1].Split('y')[0].ToString();
                                string y_Test = Path.GetFileName(model.FilePath).Split('(')[1].ToLower().Split('y')[1].Split(')')[0].ToString();
                                double judge = 0;
                                x_Test = x_Test.Trim('+').Replace("mil", "");
                                y_Test = y_Test.Trim('+').Replace("mil", "");
                                if (string.IsNullOrEmpty(x_Test))
                                    x_Test = "0";
                                if (string.IsNullOrEmpty(y_Test))
                                    y_Test = "0";
                                bool judge_x = double.TryParse(x_Test, out judge);
                                bool judge_y = double.TryParse(y_Test, out judge);
                                if (judge_x && !String.IsNullOrEmpty(x_Test))
                                    parpamX = Convert.ToDouble(x_Test).ToString();
                                else
                                    parpamX = "0";
                                if (judge_y && !String.IsNullOrEmpty(y_Test))
                                    parpamY = Convert.ToDouble(y_Test).ToString();
                                else
                                    parpamY = "0";
                            }
                            catch (Exception ex)
                            {
                                rst.Success = false;
                                rst.Content = "上传文件名不规范！";
                                return rst;
                            }
                        }
                        else
                        {
                            itemNo = Path.GetFileName(model.FilePath).Split('（')[0];
                            itemVersion = itemNo.Substring(itemNo.Length - 2);
                            TBL_BD_ITEM itemModel = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == itemNo && a.CITEM_VERSION == itemVersion).First();
                            if (itemModel == null)
                            {
                                rst.Success = false;
                                rst.Content = "厂内料号与版本号有误！";
                                return rst;
                            }
                            itemId = itemModel.CID;
                            //解析涨缩值
                            try
                            {
                                string x_Test = Path.GetFileName(model.FilePath).Split('（')[1].ToLower().Split('x')[1].Split('y')[0].ToString();
                                string y_Test = Path.GetFileName(model.FilePath).Split('（')[1].ToLower().Split('y')[1].Split('）')[0].ToString();
                                double judge = 0;
                                x_Test = x_Test.Trim('+').Replace("mil", "");
                                y_Test = y_Test.Trim('+').Replace("mil", "");
                                if (string.IsNullOrEmpty(x_Test))
                                    x_Test = "0";
                                if (string.IsNullOrEmpty(y_Test))
                                    y_Test = "0";
                                bool judge_x = double.TryParse(x_Test, out judge);
                                bool judge_y = double.TryParse(y_Test, out judge);
                                if (judge_x && !String.IsNullOrEmpty(x_Test))
                                    parpamX = Convert.ToDouble(x_Test).ToString();
                                else
                                    parpamX = "0";
                                if (judge_y && !String.IsNullOrEmpty(y_Test))
                                    parpamY = Convert.ToDouble(y_Test).ToString();
                                else
                                    parpamY = "0";
                            }
                            catch (Exception ex)
                            {
                                rst.Success = false;
                                rst.Content = "上传文件名不规范！";
                                return rst;
                            }
                        }
                    }
                    else
                    {
                        itemNo = System.IO.Path.GetFileName(model.FilePath).Split('.')[0];
                        itemVersion = itemNo.Substring(itemNo.Length - 2);
                        TBL_BD_ITEM itemModel = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CITEM_NO == itemNo && a.CITEM_VERSION == itemVersion).First();
                        if (itemModel == null)
                        {
                            rst.Success = false;
                            rst.Content = "厂内料号与版本号有误！";
                            return rst;
                        }
                        itemId = itemModel.CID;
                        parpamX = "0";
                        parpamY = "0";
                    }
                    rst.Datas = new { CITEM_ID = itemId, CITEM_NO = itemNo, CITEM_VERSION = itemVersion, CPARAM_X = parpamX, CPARAM_Y = parpamY };
                    i = i + 1;
                }
                rst.Content = "锣带文件验证通过";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 锣带重复性验证
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> RepeatCheck(List<TBL_EAP_GONG_FILE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据为空，上传失败！";
                    return rst;
                }
                TBL_EAP_GONG_FILE model = list[0];
                if (string.IsNullOrEmpty(model.CFILE_NAME))
                {
                    rst.Success = false;
                    rst.Content = "锣带文件不能为空！";
                    return rst;
                }
                foreach (var item in list)
                {
                    var datas = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE, TBL_BD_ITEM, TBL_BD_PROCESS>((a, b, c) => new object[] {
                    JoinType.Left,a.CITEM_ID==b.CID,
                    JoinType.Left,a.CPROCESS_ID==c.CID})
                    .Where((a, b, c) => a.CSTATE == "A" && a.CITEM_ID == item.CITEM_ID && a.CPARAM_X == item.CPARAM_X && a.CPARAM_Y == item.CPARAM_Y && a.CFILE_NAME.ToLower() == item.CFILE_NAME.ToLower())
                    .First();
                    if (datas != null)
                    {
                        rst.Success = false;
                        rst.Content = "当前产品已经上传锣带，是否禁用之前的文件，上传本次锣带文件！";
                        return rst;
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
        /// <summary>
        /// 锣带文件上传
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddGongFile(List<TBL_EAP_GONG_FILE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据为空，上传失败！";
                    return rst;
                }
                TBL_EAP_GONG_FILE model = list[0];
                if (string.IsNullOrEmpty(model.CFILE_NAME))
                {
                    rst.Success = false;
                    rst.Content = "锣带文件不能为空！";
                    return rst;
                }
                if (string.IsNullOrEmpty(model.CFILE_CONTENT))
                {
                    rst.Success = false;
                    rst.Content = "文件内容不能为空！";
                    return rst;
                }
                TBL_BD_ITEM product = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == model.CITEM_ID).First();
                if (product == null)
                {
                    rst.Success = false;
                    rst.Content = "上传失败，产品ID在系统不存在";
                    return rst;
                }
                var server1 = DBProvider.MainDB.Queryable<TBL_SYS_SERVER>().Where(x => x.CSERVICE_NO == "GONG_FILE_UPLOAD").First();
                if (server1 == null)
                {
                    rst.Success = false;
                    rst.Content = "上传失败，上传服务器目录失败，未找到服务器上传路径！";
                    return rst;
                }
                string user = base.CurrentUserName;
                foreach (var item in list)
                {
                    string fileName = item.CFILE_NAME;
                    //string fileNameExt = fileName.Substring(fileName.LastIndexOf(".") + 1);
                    var uriString = server1.CSERVICE_PATH + "\\" + product.CITEM_NO;
                    if (!Directory.Exists(uriString))//如果不存在就创建file文件夹 + file.CITEM_VERSION 
                    {
                        Directory.CreateDirectory(uriString);
                    }
                    uriString = uriString + "\\" + fileName;
                    string strbase64 = item.CFILE_CONTENT.Trim().Substring(item.CFILE_CONTENT.IndexOf(",") + 1);//将,以前的多余字符删除

                    //如果存在相同的文件则删除了在传过去
                    if (System.IO.File.Exists(uriString))
                    {
                        System.IO.File.Delete(uriString);
                    }
                    //写入文件到指定钻带文件共享盘
                    System.IO.File.WriteAllBytes(uriString, Convert.FromBase64String(strbase64));

                    var datas = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE>()
                    .Where(a => a.CSTATE == "A" && a.CITEM_ID == item.CITEM_ID && a.CPARAM_X == item.CPARAM_X && a.CPARAM_Y == item.CPARAM_Y && a.CFILE_NAME.ToLower() == item.CFILE_NAME.ToLower())
                    .ToList();
                    if (datas != null && datas.Count > 0)
                    {
                        foreach (var itemFile in datas)
                        {
                            itemFile.CSTATE = "D";
                            itemFile.CREMARK = "MES禁用";
                            itemFile.CUSER_MODIFIED = user;
                            itemFile.CDATETIME_MODIFIED = DateTime.Now;
                            //报废以前的版本
                            DBProvider.MainDB.Updateable<TBL_EAP_GONG_FILE>(itemFile).ExecuteCommand();
                        }
                    }
                    TBL_EAP_GONG_FILE entity = new TBL_EAP_GONG_FILE();
                    entity.CUSER_CREATED = user;
                    entity.CDATETIME_CREATED = DateTime.Now;
                    entity.CITEM_ID = item.CITEM_ID;
                    entity.CPARAM_X = item.CPARAM_X;
                    entity.CPARAM_Y = item.CPARAM_Y;
                    entity.CFILE_NAME = item.CFILE_NAME;
                    entity.CFILE_DIRECTORY = uriString; //文件目录
                    entity.CFILE_TYPE = 1;//0钻带文件   1表示锣机文件
                    entity.CPROCESS_ID = item.CPROCESS_ID;
                    entity.CSTACK_QTY = item.CSTACK_QTY;
                    entity.CDEPTH = item.CDEPTH;
                    entity.CFILE_BODY = GetFileByte(uriString);
                    DBProvider.MainDB.Insertable<TBL_EAP_GONG_FILE>(entity).ExecuteCommand();
                }
                rst.Content = "新增成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        public byte[] GetFileByte(string fileName)
        {
            System.Net.WebClient myWebClient = new WebClient();
            //myWebClient.Credentials = new NetworkCredential("JY", "Onenote123456");
            myWebClient.Credentials = new NetworkCredential("zhidu", "*2019@zhidu");
            //FileStream file = new FileStream(fileName, System.IO.FileMode.Open);
            FileStream file = (FileStream)myWebClient.OpenRead(fileName);
            byte[] buffer = new byte[file.Length];
            file.Read(buffer, 0, buffer.Length);
            return buffer;
        }
        /// <summary>
        /// 锣带文件更新
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateGongFile(TBL_EAP_GONG_FILE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string user = base.CurrentUserName;
                var entity = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE>()
                .Where(a => a.CID == model.CID)
                .First();
                if (entity == null)
                {
                    rst.Success = false;
                    rst.Content = "ID在系统不存在，请刷新页面后重试！";
                    return rst;
                }
                entity.CUSER_MODIFIED = user;
                entity.CDATETIME_MODIFIED = DateTime.Now;
                entity.CITEM_ID = model.CITEM_ID;
                entity.CPROCESS_ID = model.CPROCESS_ID;
                entity.CSTACK_QTY = model.CSTACK_QTY;
                entity.CDEPTH = model.CDEPTH;
                DBProvider.MainDB.Updateable<TBL_EAP_GONG_FILE>(entity).ExecuteCommand();
                rst.Content = "更新成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取锣带文件列表
        /// </summary>
        /// <param name="personNo"></param>
        /// <param name="MachineNo"></param>
        /// <param name="Param_x"></param>
        /// <param name="Param_y"></param>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetGongFilesNew(string personNo, string MachineNo, string Param_x, string Param_y, string lotNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string judge = lotNo.Substring(lotNo.Length - 2, 2).ToUpper();
                if (judge == "-A" || judge == "-B")
                    lotNo = lotNo.Substring(0, lotNo.Length - 2);
                var person = DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == personNo).First();
                if (person == null)
                {
                    rst.Content = "员工编号不正确，请重新输入！";
                    rst.Success = false;
                    return rst;
                }
                var gong = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == MachineNo).First();
                if (gong == null)
                {
                    rst.Content = "机台编号不正确，请重新输入！";
                    rst.Success = false;
                    return rst;
                }
                var wip = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CMO_LOT == lotNo).First();
                if (wip == null)
                {
                    rst.Content = "扫描条码不正确，请重新输入！";
                    rst.Success = false;
                    return rst;
                }
                var gongzhan = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CMO_LOT == lotNo).First();
                //更改成只查状态为启用
                //var gongzhan = DBProvider.MainDB.Queryable<TBL_SFC_WIP>().Where(x => x.CSCAN_BARCODE == lotNo).First();
                var datas = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE, TBL_BD_PROCESS>((a, b) => new object[] {
                    JoinType.Left,a.CPROCESS_ID==b.CID,
                     }).Where((a, b) => a.CITEM_ID == wip.CITEM_ID && a.CSTATE == "A")//&& a.CPROCESS_ID == gongzhan.CPROCESS_ID)
                   .Select((a, b) => new
                   {
                       a.CID,
                       a.CDATETIME_CREATED,
                       a.CDATETIME_MODIFIED,
                       a.CDEPTH,
                       b.CPROCESS_NO,
                       b.CPROCESS_NAME,
                       a.CFILE_DIRECTORY,
                       a.CFILE_NAME,
                       a.CFILE_TYPE,
                       a.CITEM_ID,
                       a.CMD5,
                       a.CPARAM_X,
                       a.CPARAM_Y,
                       a.CPROCESS_ID,
                       a.CREMARK,
                       a.CSTACK_QTY,
                       a.CSTATE,
                       a.CUSER_CREATED,
                       a.CUSER_MODIFIED
                   }).ToList();
                if (datas.Count == 0)
                {
                    var datas1 = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE, TBL_BD_PROCESS>((a, b) => new object[] {
                    JoinType.Left,a.CPROCESS_ID==b.CID,
                     }).Where((a, b) => a.CITEM_ID == wip.CITEM_ID && a.CSTATE == "A")
                   .Select((a, b) => new
                   {
                       b.CPROCESS_NO,
                   }).First();
                    if (datas1 != null)
                    {
                        rst.Content = $"请确认当前工单{lotNo}是否有过账到{datas1.CPROCESS_NO}!";
                        rst.Success = false;
                        return rst;
                    }
                    else
                    {
                        rst.Content = "该工单生产型号的程式文件未上传!";
                        rst.Success = false;
                        return rst;
                    }
                }
                if (!string.IsNullOrEmpty(Param_x))
                {
                    datas = datas.Where(x => x.CPARAM_X == Convert.ToDouble(Param_x)).ToList();
                }
                if (!string.IsNullOrEmpty(Param_y))
                {
                    datas = datas.Where(x => x.CPARAM_Y == Convert.ToDouble(Param_y)).ToList();
                }
                if (datas.Count == 0)
                {
                    rst.Content = "请检查涨缩是否有误！";
                    rst.Success = false;
                    return rst;
                }
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Count;
                rst.Content = "";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 锣带文件下发
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DownLoadGongFile(ModelDrillFile model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (String.IsNullOrEmpty(model.LotNo))
                {
                    rst.Success = false;
                    rst.Content = "工单号不能为空！";
                    return rst;
                }
                if (String.IsNullOrEmpty(model.MachineNo))
                {
                    rst.Success = false;
                    rst.Content = "机台编号不能为空！";
                    return rst;
                }
                if (String.IsNullOrEmpty(model.PersonNo))
                {
                    rst.Success = false;
                    rst.Content = "人员编号不能为空！";
                    return rst;
                }
                List<long> IdList = new List<long>();
                string[] arr = model.IdList.Split(',');
                foreach (var item in arr)
                {
                    if (item != "")
                    {
                        IdList.Add(Convert.ToInt64(item));
                    }
                }
                var datas = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE>().Where(x => x.CSTATE == "A" && IdList.Contains(x.CID)).ToList();
                if (datas.Count < 1)
                {
                    rst.Success = false;
                    rst.Content = "未找到任何下发的数据！";
                    return rst;
                }
                var device = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == model.MachineNo).First();
                if (device == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到任何机台的数据！";
                    return rst;
                }
                string judge = model.LotNo.Substring(model.LotNo.Length - 2, 2).ToUpper();
                if (judge == "-A" || judge == "-B")
                    model.LotNo = model.LotNo.Substring(0, model.LotNo.Length - 2);
                var wc = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == model.MachineNo).First();
                var MoInfo = DBProvider.MainDB.Queryable<TBL_MO, TBL_BD_ITEM, TBL_BD_PROCESS>((a, b, c) => new object[] { JoinType.Left, a.CITEM_ID == b.CID,
                     JoinType.Left, a.CPROCESS_ID == c.CID
                })
                    .Where((a, b, c) => a.CMO_LOT == model.LotNo && a.CSTATE == "A")
                    .Select((a, b, c) => new
                    {
                        a.CMO_LOT,
                        a.CITEM_ID,
                        b.CITEM_NO,
                        b.CITEM_SOURCE,
                        b.CITEM_VERSION,
                        c.CPROCESS_NO
                    }).First();
                var wip = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CMO_LOT == model.LotNo).First();
                if (wip == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到任何流程卡号的数据或者产品的数据！";
                    return rst;
                }
                var server1 = DBProvider.MainDB.Queryable<TBL_SYS_SERVER>().Where(x => x.CSERVICE_NO == "GONG_FILE_DOWNLOAD").First();
                if (server1 == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到下发文件服务器路径！";
                    return rst;
                }
                var uriString = server1.CSERVICE_PATH;
                //var uriString = "//10.0.16.216/OneNote/钻带下发";
                var errMessagr = UpLoadFile(datas, uriString, model.MachineNo, server1.CSERVICE_USER, server1.CSERVICE_PASSWORD);
                string[] IDs = null;
                List<long> listIds = new List<long>();
                if (!string.IsNullOrEmpty(errMessagr))
                {
                    IDs = errMessagr.Split(',');
                    foreach (var item in IDs)
                    {
                        listIds.Add(Convert.ToInt64(item));
                    }
                }
                List<TBL_EAP_GONG_FILE_DOWNLOAD> list = new List<TBL_EAP_GONG_FILE_DOWNLOAD>();
                List<TBL_EAP_GONG_FILE_MAP> list1 = new List<TBL_EAP_GONG_FILE_MAP>();
                string SuccessName = "";
                string FailName = "";
                var datas1 = new List<TBL_EAP_GONG_FILE>();
                var datas2 = new List<TBL_EAP_GONG_FILE>();
                if (IDs != null)
                {
                    datas1 = datas.Where(x => !listIds.Contains(x.CID)).ToList();
                    datas2 = datas.Where(x => listIds.Contains(x.CID)).ToList();
                }
                else
                {
                    datas1 = datas;
                }
                foreach (var item in datas1)
                {
                    if (SuccessName == "")
                    {
                        SuccessName += item.CFILE_NAME;
                    }
                    else
                    {
                        SuccessName = $"{SuccessName},{item.CFILE_NAME}";
                    }
                    TBL_EAP_GONG_FILE_DOWNLOAD filedown = new TBL_EAP_GONG_FILE_DOWNLOAD
                    {
                        //CID = Guid.NewGuid().ToString("N"),
                        CPARAM_X = item.CPARAM_X,
                        CPARAM_Y = item.CPARAM_Y,
                        CPROCESS_ID = item.CPROCESS_ID
                    };
                    if (wc != null)
                    {
                        filedown.CWC_ID = wc.CID;
                    }
                    else
                    {
                        filedown.CWC_ID = device.CID;
                    }
                    filedown.CWIP_ID = wip.CID;
                    filedown.CUSER_CREATED = model.PersonNo;
                    filedown.CUSER_MODIFIED = model.PersonNo;
                    filedown.CUSER_CODE = model.PersonNo;
                    filedown.CITEM_NAME = MoInfo.CITEM_SOURCE;
                    filedown.CMO_LOT = model.LotNo;
                    filedown.CPROCESS_NO = MoInfo.CPROCESS_NO;
                    filedown.CDEVICE_NO = model.MachineNo;
                    list.Add(filedown);
                    TBL_EAP_GONG_FILE_MAP filemap = new TBL_EAP_GONG_FILE_MAP
                    {
                        CFILE_DOWNLOAD_ID = filedown.CID,
                        CFILE_ID = item.CID,
                        CUSER_CREATED = model.PersonNo,
                        CUSER_MODIFIED = model.PersonNo
                    };
                    list1.Add(filemap);
                }
                foreach (var item in datas2)
                {
                    if (FailName == "")
                    {
                        FailName += item.CFILE_NAME;
                    }
                    else
                    {
                        FailName = $"{FailName},{item.CFILE_NAME}";
                    }
                }
                if (list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable(list).ExecuteCommand();
                }
                if (list.Count > 0)
                {
                    int result = DBProvider.MainDB.Insertable(list1).ExecuteCommand();
                }
                rst.Success = true;
                if (FailName != "")
                {
                    rst.Content = $"成功下发：{SuccessName}；失败下发：{FailName}";
                }
                else
                {
                    rst.Content = $"成功下发：{SuccessName}";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// APP历史记录
        /// </summary>
        /// <param name="SearchCondition"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDownLoadRecord1(string SearchCondition, DateTime StartTime, DateTime EndTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE_DOWNLOAD, TBL_EAP_GONG_FILE_MAP, TBL_EAP_GONG_FILE, TBL_SFC_WIP, TBL_BD_ITEM, TBL_SYS_USER, TBL_BD_PROCESS, TBL_BD_WC>((a, b, c, d, e, f, g, i) => new object[]
                          {
                    JoinType.Left,a.CID==b.CFILE_DOWNLOAD_ID,
                    JoinType.Left,b.CFILE_ID==c.CID,
                    JoinType.Left,a.CWIP_ID==d.CID,
                    JoinType.Left,d.CITEM_ID==e.CID,
                    JoinType.Left,a.CUSER_CODE==f.CUSER_NAME,
                    JoinType.Left,a.CPROCESS_ID==g.CID,
                    JoinType.Left,a.CWC_ID== i.CID
                          })
                     .Where((a, b, c, d, e, f, g, i) => (SqlFunc.IsNull(a.CUSER_CODE, "") + SqlFunc.IsNull(i.CWC_NO, "") + SqlFunc.IsNull(e.CITEM_NO, "") + SqlFunc.IsNull(c.CFILE_NAME, "") + SqlFunc.IsNull(d.CWIP_NO, "")).Contains(SearchCondition) && a.CDATETIME_CREATED >= StartTime && a.CDATETIME_CREATED < EndTime).OrderBy((a, b, c, d, e, f, g, i) => a.CDATETIME_CREATED, OrderByType.Desc)
                .Select((a, b, c, d, e, f, g, i) => new
                {
                    a.CID,
                    a.CDATETIME_CREATED,
                    a.CITEM_NAME,
                    a.CUSER_CODE,
                    CPERSON_NAME = f.CDISPLAY_NAME,
                    CDEVICE_NO = i.CWC_NO,
                    d.CWIP_NO,
                    e.CITEM_NO,
                    e.CITEM_VERSION,
                    a.CPARAM_X,
                    a.CPARAM_Y,
                    g.CPROCESS_NAME,
                    c.CFILE_NAME
                }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
                rst.Datas = datas;
                rst.Content = "";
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
        /// WebClient上传文件至服务器，默认不自动改名  
        /// </summary>  
        /// <param name="datas">文件数据</param>  
        /// <param name="uriString">服务器文件夹路径</param>  
        /// <param name="MachineNo">机台编号</param>  
        public string UpLoadFile(List<TBL_EAP_GONG_FILE> datas, string uriString, string MachineNo, string userName, string password)
        {
            MachineNo = MachineNo.Split('/')[0].ToString() + "." + MachineNo.Split('/')[1].ToString().Substring(2, 3) + "-" + MachineNo.Split('/')[1].ToString().Substring(5, 3);
            var str = UpLoadFile(datas, uriString, false, MachineNo, userName, password);
            return str;
        }
        /// <summary>  
        /// WebClient上传文件至服务器  
        /// </summary>  
        public string UpLoadFile(List<TBL_EAP_GONG_FILE> datas, string uriString, bool IsAutoRename, string MachineNo, string username, string password)
        {
            string errStr = "";
            if (uriString.EndsWith("/") == false)
            {
                uriString += "/";
            }
            var UrlStr = uriString;
            if (!Directory.Exists($"{uriString}{MachineNo}/"))//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory($"{uriString}{MachineNo}/");
            }
            DirectoryInfo dir = new DirectoryInfo($"{uriString}/{MachineNo}");
            FileSystemInfo[] fileinfo = dir.GetFileSystemInfos();  //返回目录中所有文件和子目录
            foreach (FileSystemInfo i in fileinfo)
            {
                if (i is DirectoryInfo)            //判断是否文件夹
                {
                    DirectoryInfo subdir = new DirectoryInfo(i.FullName);
                    subdir.Delete(true);          //删除子目录和文件
                }
                else
                {
                    System.IO.File.Delete(i.FullName);      //删除指定文件
                }
            }
            foreach (var item in datas)
            {
                string fileName = item.CFILE_DIRECTORY.Substring(item.CFILE_DIRECTORY.LastIndexOf("\\") + 1);
                string NewFileName = fileName;
                if (IsAutoRename)
                {
                    NewFileName = $"{DateTime.Now:yyMMddhhmmss}{DateTime.Now.Millisecond}{item.CFILE_DIRECTORY.Substring(item.CFILE_DIRECTORY.LastIndexOf("."))}";
                }
                string fileNameExt = fileName.Substring(fileName.LastIndexOf(".") + 1);
                uriString = $"{uriString}{MachineNo}/{NewFileName}";

                // 创建WebClient实例  
                //WebClient myWebClient = new WebClient
                //{
                //    Credentials = new NetworkCredential(username, password)
                //};
                byte[] postArray = item.CFILE_BODY;
                //Stream postStream = myWebClient.OpenWrite(uriString, "PUT");
                //try
                //{
                //    //使用UploadFile方法可以用下面的格式  
                //    if (postStream.CanWrite)
                //    {
                //        postStream.Write(postArray, 0, postArray.Length);
                //        postStream.Close();
                //    }
                //    else
                //    {
                //        postStream.Close();
                //        if (errStr == "")
                //        {
                //            errStr += item.CID;
                //        }
                //        else
                //        {
                //            errStr = $"{errStr},{item.CID}";
                //        }
                //    }
                //}
                //catch (Exception)
                //{
                //    postStream.Close();
                //    if (errStr == "")
                //    {
                //        errStr += item.CID;
                //    }
                //    else
                //    {
                //        errStr = $"{errStr},{item.CID}";
                //    }
                //}
                //finally
                //{
                //    postStream.Close();
                //    uriString = UrlStr;
                //}
                try
                {
                    FileStream fs = new FileStream(uriString, FileMode.CreateNew);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(postArray, 0, postArray.Length);
                    bw.Close();
                    fs.Close();
                }
                catch (Exception)
                {
                    if (errStr == "")
                    {
                        errStr += item.CID;
                    }
                    else
                    {
                        errStr = errStr + "," + item.CID;
                    }
                }
                uriString = UrlStr;
            }
            return errStr;
        }
        /// <summary>
        /// 更新锣带状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult UpdateState(long id, string state)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_EAP_GONG_FILE model = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE>().Where(a => a.CID == id).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "ID在系统不存在";
                    return rst;
                }
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                model.CSTATE = state;
                DBProvider.MainDB.Updateable<TBL_EAP_GONG_FILE>(model).ExecuteCommand();
                if (state == "A")
                    rst.Content = "启用成功";
                else
                    rst.Content = "禁用成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 锣带文件下载
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public dynamic GetFileBase64Datas(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_EAP_GONG_FILE model = DBProvider.MainDB.Queryable<TBL_EAP_GONG_FILE>().Where(a => a.CID == id).First();
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "ID在系统不存在";
                    return rst;
                }
                var server1 = DBProvider.MainDB.Queryable<TBL_SYS_SERVER>().Where(x => x.CSERVICE_NO == "ESOP_FILE_UPLOAD").First();
                if (server1 == null)
                {
                    rst.Success = false;
                    rst.Content = "上传服务器目录失败，未找到服务器上传路径";
                    return rst;
                }
                //连接共享文件夹
                var statusResult = ConnectState(server1.CSERVICE_PATH, server1.CSERVICE_USER, server1.CSERVICE_PASSWORD);
                if (statusResult.IsSuccess)
                {
                    if (!System.IO.File.Exists(model.CFILE_DIRECTORY))
                    {
                        rst.Success = false;
                        rst.Content = "文件找不到，请确认文件是否存在！";
                        return rst;
                    }
                    var base64Str = DocumentToBase64Str(model.CFILE_DIRECTORY);
                    rst.Datas = base64Str;
                }
                else
                {
                    rst.Success = false;
                    rst.Content = statusResult.Message;
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        //文件转base64
        //文件全路径：fileName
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
        private OperateResult ConnectState(string path, string userName, string passWord)
        {
            bool Flag = false;
            Process proc = new Process();
            try
            {
                proc.StartInfo.FileName = "cmd.exe";
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.RedirectStandardInput = true;
                proc.StartInfo.RedirectStandardOutput = true;
                proc.StartInfo.RedirectStandardError = true;
                proc.StartInfo.CreateNoWindow = true;
                proc.Start();
                string dosLine = "net use " + path + " " + passWord + " /user:" + userName + " /persistent:yes";
                proc.StandardInput.WriteLine(dosLine);
                proc.StandardInput.WriteLine("exit");
                while (!proc.HasExited)
                {
                    proc.WaitForExit(1000);
                }
                string errormsg = proc.StandardError.ReadToEnd();
                proc.StandardError.Close();
                if (string.IsNullOrEmpty(errormsg))
                {
                    Flag = true;
                }
                else
                {
                    throw new Exception(errormsg);
                }
            }
            catch (Exception ex)
            {
                return OperateResult.CreateFailResult(ex.Message);
            }
            finally
            {
                proc.Close();
                proc.Dispose();
            }
            return new OperateResult() { IsSuccess = Flag };
        }
    }
}
