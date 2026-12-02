using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CI.Server.Infrastructure.Extensions.ElasticSearch;
using CI.Server.Infrastructure.Extensions.JWTAuthentication;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Helper;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
 
using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;
using CI.Server.Infrastructure.Dto;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
 
using System.Text.RegularExpressions;
using CI.Server.Infrastructure.Attributes;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Data;
using Newtonsoft.Json.Linq;
using Nest;
using CI.Server.Plugins.EAP.CodeReader.Models;
using Jint.Parser;
using System.Reflection.Emit;
using CI.Server.Infrastructure.DB;
using System.Text;
using System.Runtime;
using CI.Server.Infrastructure.Model;
using System.Drawing.Printing;

namespace CI.Server.Plugins.EAP.CodeReader
{
    /// <summary>
    /// 打码读码全流程追溯服务
    /// </summary>
    [Route("api/CodeReader/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CodeReader")]
    public class BarcodeController : BaseRepository<TBL_SFC_PCB_PNL>
    {
         
        public BarcodeController(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory) : base(unitOfWork, loggerFactory)
        {
        }
         

        #region (yvonne)工控机显示内容接口
        /// <summary>
        /// 获取工站条码记录
        /// </summary>
        /// <param name="lotNo"></param>
        /// <param name="plant"></param>
        /// <param name="wc"></param>
        /// <param name="equipmentNO"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTopBarcode(string lotNo, string plant = "", string wc = "", string equipmentNO = "", string user = "")
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Logger.LogInformation("上传SETPCS结果:" + JsonConvert.SerializeObject(lotNo));
                rst.Content = "上传打码结果成功!";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "上传打码结果失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取当前工控机信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<GetCodeViewerInfo_ReturnArgs>> GetCodeViewerInfo(GetCodeViewerInfo_Args param)
        {
            FunctionResultT<GetCodeViewerInfo_ReturnArgs> rst = new FunctionResultT<GetCodeViewerInfo_ReturnArgs>();
            GetCodeViewerInfo_ReturnArgs rargs = new GetCodeViewerInfo_ReturnArgs();
            rst.Datas = rargs;
            try
            {
                Logger.LogInformation("获取当前工控机信息:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    var getdbobj =await db.Queryable<TBL_EAP_CODE_VIEWER, TBL_EAP_CODE_READER>((a, b) => new object[]
                    {
                        JoinType.Left,a.CID == b.CVIEWER
                    }).Where((a, b) => param.IpList.Contains(a.CIP)).Select((a, b) => new 
                    {
                        ReaderNo = b.CREADER_NO,
                        ReaderName = b.CREADER_NAME,
                        ReaderIP = b.CIP,
                        ReaderPort = b.CPORT,
                        ReadOnline=b.CIS_ONLINE,
                        ViewIP = a.CIP,
                        ViewPort = a.CPORT,
                        ViewName = a.CVIEWER_NAME,
                        ViewNo = a.CVIEWER_NO
                    }).ToListAsync();
                    
                    if (getdbobj.Count < 1) 
                    {
                        rargs.ViewName = "未知工控机";
                        rargs.Readers = new List<GetCodeViewerInfo_ReadInfo>();
                        rst.Success = false;
                        rst.msg = "当前ip未在系统配置，请联系管理员配置工控机ip";
                        return rst;
                    }
                    rargs.ViewIP = getdbobj[0].ViewIP;
                    rargs.ViewPort = (ushort)(getdbobj[0].ViewPort ?? 0);
                    rargs.ViewName = getdbobj[0].ViewName;
                    rargs.ViewNo = getdbobj[0].ViewNo;
                    if (getdbobj.Count == 1 && getdbobj[0].ReaderName == null) 
                    {
                        rargs.Readers = new List<GetCodeViewerInfo_ReadInfo>();
                    }
                    else
                    {
                        rargs.Readers = getdbobj.Select(x=>new GetCodeViewerInfo_ReadInfo 
                        { 
                            ReaderIP = x.ReaderIP, ReaderName = x.ReaderName,ReaderNo = x.ReaderNo,ReaderPort = x.ReaderPort ,ReaderOnline = x.ReadOnline
                        }).ToList();
                    }
                    await db.Ado.ExecuteCommandAsync($@"update [TBL_EAP_CODE_VIEWER] set CLAST_TIME = GETDATE() where CIP = '{rargs.ViewIP}'");
                    if (param.Mode == GetViewerinfoMode.Simple) 
                    {
                        return rst;
                    }
                    List<string> cameraiplist = getdbobj.Select(x=>x.ReaderIP).ToList();
                    var top100reader = await db.Queryable<TBL_SFC_PCB_PNL_LOG, TBL_SFC_PCB_PNL, TBL_SFC_PCB_BARCODE_PARAM,TBL_EAP_CODE_READER>((a, b, c,d) => new object[] 
                    {
                        JoinType.Left,a.CCONTENT == b.CSCAN_BARCODE,JoinType.Left,b.CORDER_NO == c.CORDER_NO,JoinType.Left,a.CIP == d.CIP
                    }).Where((a,b,c,d)=> cameraiplist.Contains(a.CIP)).OrderByDescending((a, b, c, d) => a.CDATETIME_CREATED)
                    .Select((a,b,c,d)=>new ReaderCodeInfo
                    {
                        Time = a.CDATETIME_CREATED,
                        IP = a.CIP,
                        ReaderName = d.CREADER_NAME,
                        Content = a.CCONTENT,
                        LotNo = b.CORDER_NO,
                        ItemNo = c.CITEM_NO
                    }).ToPageListAsync(1,100);
                    rargs.Top100CodeList = top100reader;
                }

                 
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取当前工控机信息!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取当前读码信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<GetBarCodeInfo_ReturnArgs>> GetBarCodeInfo(GetBarCodeInfo_Args param)
        {
            FunctionResultT<GetBarCodeInfo_ReturnArgs> rst = new FunctionResultT<GetBarCodeInfo_ReturnArgs>();
            GetBarCodeInfo_ReturnArgs rargs = new GetBarCodeInfo_ReturnArgs();
            rst.Datas = rargs;
            try
            {
                Logger.LogInformation("获取当前读码信息:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    var lotinfo = await db.Queryable<TBL_SFC_PCB_PNL>().Where(x => x.CSCAN_BARCODE == param.Barcode).ToListAsync();
                    if (lotinfo.Count < 1) 
                    {
                        rst.Success = false;
                        rst.msg = "无效条码";
                        return rst;
                    }
                    List<string> lotllist = await db.Queryable<TBL_SFC_PCB_PNL>()
                        .Where(x => x.CORDER_NO == lotinfo[0].CORDER_NO)
                        .Select(x => x.CSCAN_BARCODE)
                        .ToListAsync(); 
                    var iteminfo = await db.Queryable<TBL_SFC_PCB_BARCODE_PARAM>().Where(x=>x.CSCAN_BARCODE== lotinfo[0].CORDER_NO).ToListAsync();
                    var readinfo = await db.Queryable<TBL_SFC_PCB_PNL_LOG>()
                        .Where(x => param.Readers.Contains(x.CIP) && lotllist.Contains(x.CCONTENT)).Select(x=>x.CCONTENT).Distinct().ToListAsync();
                    rargs.CITEM_NO = iteminfo[0].CITEM_NO;
                    rargs.CORDER_NO = lotinfo[0].CORDER_NO;
                    rargs.CQTY = iteminfo[0].CQTY;
                    rargs.CREADED_QTY = readinfo.Count;
                }
                return rst;

                 
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取当前读码信息!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取工控机时间段内读码统计
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetViewerReadCount(GetViewerReadCount_Args param)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Logger.LogInformation("获取当前读码信息:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    rst.Datas = await db.Ado.GetDataTableAsync($@"exec SP_SFC_PCB_VIEW_READER_COUNT '{param.Stime}','{param.Etime}','{param.ViewerNO}'");
                }
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取当前读码信息!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取工控机时间段内读码详细
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetViewerReadDtl(GetViewerReadInfo_Args param)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Logger.LogInformation("获取当前读码信息:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> TotalCount = 0;
                    var ReaderDtl =await db.Queryable<TBL_SFC_PCB_PNL_LOG, TBL_SFC_PCB_PNL, TBL_SFC_PCB_BARCODE_PARAM, TBL_EAP_CODE_READER,TBL_EAP_CODE_VIEWER>((a, b, c, d,e) => new object[]
                    {
                        JoinType.Left,a.CCONTENT == b.CSCAN_BARCODE,JoinType.Left,b.CORDER_NO == c.CORDER_NO,JoinType.Left,a.CIP == d.CIP,JoinType.Inner,d.CVIEWER == e.CID
                    }).Where((a, b, c, d,e) =>e.CVIEWER_NO == param.ViewerNO && a.CDATETIME_CREATED>=param.Stime && a.CDATETIME_CREATED<=param.Etime).OrderByDescending((a, b, c, d,e) => a.CDATETIME_CREATED)
                    .Select((a, b, c, d,e) => new ReaderCodeInfo
                    {
                        Time = a.CDATETIME_CREATED,
                        IP = a.CIP.Replace("::ffff:",""),
                        ReaderName = d.CREADER_NAME,
                        Content = a.CCONTENT,
                        LotNo = b.CORDER_NO,
                        ItemNo = c.CITEM_NO
                    }).ToPageListAsync(param.PageIndex,param.PageSize, TotalCount);
                    rst.Datas = ReaderDtl;
                    rst.TotalRows = TotalCount;
                }
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取当前读码信息!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取读码器信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<GetReaderInfo_ReturnArgs>> GetReaderInfo(GetReaderInfo_Args param)
        {
            FunctionResultT<GetReaderInfo_ReturnArgs> rst = new FunctionResultT<GetReaderInfo_ReturnArgs>();
            GetReaderInfo_ReturnArgs rargs = new GetReaderInfo_ReturnArgs();
            rst.Datas = rargs;
            try
            {
                Logger.LogInformation("获取当前工控机信息:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    var readers = await db.Ado.GetDataTableAsync($@"select * from TBL_EAP_CODE_READER where CREADER_NAME like '%{param.condition}%' order by CREADER_NO");
                    rargs.readers = readers;
                    rargs.readercount = readers.Rows.Count;
                    rargs.onlinecount = readers.Select("CIS_ONLINE","在线").Count();
                    rargs.offlinecount = readers.Select("CIS_ONLINE", "离线").Count();
                    rst.Datas = rargs;
                }


            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取读码器信息失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取读码器读码数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<List<GetReaderCode_ReturnArgs>>> GetReaderCode(GetReaderCode_Args param)
        {
            FunctionResultT<List<GetReaderCode_ReturnArgs>> rst = new FunctionResultT<List<GetReaderCode_ReturnArgs>>();
            List<GetReaderCode_ReturnArgs> rargs = new List<GetReaderCode_ReturnArgs>();
            rst.Datas = rargs;
            try
            {
                Logger.LogInformation("获取当前工控机信息:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalcount = 0;
                    var readers = await db.Queryable<TBL_SFC_PCB_PNL_LOG>()
                        .Where(x => x.CIP==param.readerip).OrderByDescending(x => x.CDATETIME_CREATED)
                        .Select(x=>new GetReaderCode_ReturnArgs() 
                        {
                            ReaderTime = x.CDATETIME_CREATED,
                            Content = x.CCONTENT
                        })
                        .ToPageListAsync(param.pageindex,param.pagesize,totalcount);
                    rargs = readers;
                    rst.TotalRows = totalcount;
                    rst.Datas = rargs;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取读码器信息失败!"), rst);
            }
            return rst;
        }


        #endregion


        #region Pnl条码处理
        /// <summary>
        /// 获取异常(未正常使用)条码
        /// </summary>
        /// <param name="lotNo">lot卡</param>
        /// <param name="itemNo">产品型号</param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResultT<List<GetExceptionCode_ReturnArgs>>> GetExceptionCode(string lotNo = "",string itemNo="", string user = "")
        {
            FunctionResultT<List<GetExceptionCode_ReturnArgs>> rst = new FunctionResultT<List<GetExceptionCode_ReturnArgs>>();
            try
            {
                Logger.LogInformation("获取异常(未正常使用)条码:" + JsonConvert.SerializeObject(lotNo));
                using (var db = DBProvider.MainDB)
                {
                   var UseNotPrintList = await db.Queryable<TBL_SFC_PCB_PNL,TBL_SFC_PCB_PNL_LOG,TBL_SFC_PCB_BARCODE_PARAM>((a,b,c)=>new object[] 
                   {
                       JoinType.Left,a.CSCAN_BARCODE == b.CCONTENT,JoinType.Left,a.CORDER_NO == c.CORDER_NO
                   })
                    .Where((a,b,c) =>(string.IsNullOrEmpty(lotNo) || a.CORDER_NO.Contains(lotNo))&& (string.IsNullOrEmpty(itemNo) || c.CITEM_NO.Contains(itemNo)) && a.CIS_USED == "Y" && a.CPRINT_QTY < 1 && b.CID == null)
                    .OrderBy((a, b, c) => c.CITEM_NO).OrderBy((a, b, c) => a.CORDER_NO)
                    .Select((a,b,c)=>new GetExceptionCode_ReturnArgs 
                    {
                        Barcode = a.CSCAN_BARCODE,
                        ItemNo = c.CITEM_NO,
                        OrderNo = a.CORDER_NO,
                        UsedTime = a.CDATETIME_MODIFIED
                    }).Distinct().ToListAsync();
                    rst.Datas = UseNotPrintList;
                }
                rst.Content = "获取异常(未正常使用)条码成功!";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取异常(未正常使用)条码失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 释放异常条码，处理异常打码数据为正常数据
        /// </summary>
        /// <param name="Codes">需要释放的条码</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ReleaseExceptionCode(string[] Codes)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Logger.LogInformation("释放异常(未正常使用)条码:" + JsonConvert.SerializeObject(Codes));
                using (var db = DBProvider.MainDB)
                {
                    //获取所有异常条码
                    var UseNotPrintList = await db.Queryable<TBL_SFC_PCB_PNL, TBL_SFC_PCB_PNL_LOG>((a, b) => new object[]
                       {
                           JoinType.Left,a.CSCAN_BARCODE == b.CCONTENT
                       })
                    .Where((a, b) => a.CIS_USED == "Y" && a.CPRINT_QTY < 1 && b.CID == null).Select((a,b)=>a).ToArrayAsync();
                    if (UseNotPrintList==null||UseNotPrintList.Length < 1) 
                    {
                        rst.Success = false;
                        rst.msg = "当前暂无能释放的未使用条码！";
                        return rst;
                    }
                    var updcodes = UseNotPrintList.Where(x=>Codes.Contains(x.CSCAN_BARCODE)).ToArray();
                    if (updcodes == null || updcodes.Length < 1)
                    {
                        rst.Success = false;
                        rst.msg = "当前暂无能释放的未使用条码！";
                        return rst;
                    }
                    //foreach (var item in updcodes)
                    //{
                    //    item.CIS_USED = "N";
                    //    item.CDATETIME_MODIFIED = DateTime.Now;
                    //}
                    var xx = await db.Updateable<TBL_SFC_PCB_PNL>(updcodes)
                        .ReSetValue(x => {
                            x.CIS_USED = "N";
                            x.CDATETIME_MODIFIED = DateTime.Now;
                        })
                        //.UpdateColumns(x=> new { x.CIS_USED , x.CDATETIME_MODIFIED  })
                        .ExecuteCommandAsync();
                    rst.msg = $"成功释放{xx}条异常(未正常使用)条码!";
                    rst.Success = true;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "释放异常(未正常使用)条码失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 扫码确认已使用条码（此接口必须扫描实物条码，否则可能出现占用未打印的条码）
        /// </summary>
        /// <param name="Code"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> ScanLockingExceptionCode(string Code)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Logger.LogInformation("扫码确认已使用条码:" + JsonConvert.SerializeObject(Code));
                using (var db = DBProvider.MainDB)
                {
                    //获取扫描的条码信息
                    var BarcodeInfo = await db.Queryable<TBL_SFC_PCB_PNL>()
                    .Where(x => x.CSCAN_BARCODE == Code).FirstAsync();
                    if (BarcodeInfo == null)
                    {
                        rst.Success = false;
                        rst.msg = "当前条码不存在！";
                        return rst;
                    }
                    //判断是否是异常条码
                    if (BarcodeInfo.CIS_USED == "Y" && BarcodeInfo.CPRINT_QTY < 1) 
                    {
                        //异常条码，修改
                        BarcodeInfo.CPRINT_QTY = 1;
                        var xx = await db.Updateable<TBL_SFC_PCB_PNL>(BarcodeInfo)
                        .ReSetValue(x => {
                            x.CPRINT_QTY = 1;
                            x.CDATETIME_MODIFIED = DateTime.Now;
                        })
                        .ExecuteCommandAsync();
                        rst.Content = $"成功锁定{Code}条码!";
                        rst.Success = true;
                        return rst;
                    }
                    else
                    {
                        //该条码非异常状态，不用处理
                        rst.Content = $"当前条码状态正常，无需处理!";
                        rst.Success = true;
                        return rst;
                    }
                      
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "扫码确认已使用失败条码!"), rst);
            }
            return rst;
        }
        #endregion
         
        #region 读码记录接口
        /// <summary>
        /// 获取lot在读码器的读码记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<GetPnlReadLog_ReturnArgs>> GetPnlReadLog(GetPnlReadLog_Args param)
        {
            FunctionResultT<GetPnlReadLog_ReturnArgs> rst = new FunctionResultT<GetPnlReadLog_ReturnArgs>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    var rstdataset = await db.Ado.UseStoredProcedure().GetDataSetAllAsync("[dbo].[SP_SFC_PCB_LOT_MACHINE_READ_LOG]",new { OrderNo=param.OrderNo, MachineNo = param.MachineNo });
                    var ReadCountTbl = rstdataset.Tables[0];
                    var DtlTbl = rstdataset.Tables[1];
                    GetPnlReadLog_ReturnArgs rd = new GetPnlReadLog_ReturnArgs();
                    rd.CountInfo = ReadCountTbl;
                    rd.DtlInfo = DtlTbl;
                    rst.Datas = rd;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取读码器信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResultT<List<string>>> GetReaderList()
        {
            FunctionResultT<List<string>> rst = new FunctionResultT<List<string>>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    var dbrst =await db.Queryable<TBL_EAP_CODE_READER>().OrderBy(x => x.CREADER_NAME).Select(x => x.CREADER_NAME).ToListAsync();
                    rst.Datas = dbrst.Select(x => x.Replace("-左","").Replace("-右", "").Replace("-上", "").Replace("-下", "").Replace("-中", "")).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取工控机列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResultT<List<TBL_EAP_CODE_VIEWER>>> GetViewerList()
        {
            FunctionResultT<List<TBL_EAP_CODE_VIEWER>> rst = new FunctionResultT<List<TBL_EAP_CODE_VIEWER>>();
            try
            {
                Logger.LogInformation("获取工控机列表");
                using (var db = DBProvider.MainDB)
                {
                    var viewers = await db.Queryable<TBL_EAP_CODE_VIEWER>().ToListAsync();
                    var readers = await db.Queryable<TBL_EAP_CODE_READER>().ToListAsync();
                    foreach (var viewer in viewers) 
                    {
                        viewer.ReaderList = readers.Where(x=>x.CVIEWER==viewer.CID).OrderBy(x=>x.CREADER_NAME).ToList();
                    }
                    rst.Datas = viewers;
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取工控机列表失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 输入任意条码信息，获取其相关联条码信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<GetBarcodeTraceInfo_ReturnArgs>> GetBarcodeTraceInfo(GetBarcodeTraceInfo_Args param)
        {
            FunctionResultT<GetBarcodeTraceInfo_ReturnArgs> rst = new FunctionResultT<GetBarcodeTraceInfo_ReturnArgs>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    GetBarcodeTraceInfo_ReturnArgs rd = new GetBarcodeTraceInfo_ReturnArgs() { PnlList =new List<PnlListInfo>() };
                    rst.Datas = rd;
                    //1.判断条码是setpcs码还是pnl码
                    var CheckPnlInfo = await db.Queryable<TBL_SFC_PCB_PNL>().Where(x=>x.CSCAN_BARCODE== param.Barcode).Select(x=>new PnlInfo 
                    {
                        Barcode = x.CSCAN_BARCODE,
                        PrintTime = x.CDATETIME_MODIFIED,
                        OrderNo = x.CORDER_NO,
                        ItemNo = x.CITEM_NO
                    }).FirstAsync();
                    if (CheckPnlInfo == null)
                    {
                        var CheckSetPcsInfo = await db.Queryable<TBL_UD_ZHCY_SET_PCS_BINDING>().Where(x => x.CCODE == param.Barcode&& x.CTYPE== Enum_type.QRCode).FirstAsync();
                        if (CheckSetPcsInfo != null&& !string.IsNullOrEmpty(CheckSetPcsInfo.CPNL_CODE))
                        {//查询条码是setpcs码
                            var outpnlcode = CheckSetPcsInfo.CPNL_CODE;
                            var outpnl = await db.Queryable<TBL_SFC_PCB_PNL>().Where(x=>x.CSCAN_BARCODE== outpnlcode).FirstAsync();
                            List<SetPcsInfo> setpcslist = await db.Queryable<TBL_UD_ZHCY_SET_PCS_BINDING>().Where(x=>x.CPNL_CODE== outpnlcode)
                                .Select(x=>new SetPcsInfo 
                                {
                                     Barcode = x.CCODE,
                                     ParentBarcode = x.CPNL_CODE,
                                     PrintTime = x.CDATETIME_MODIFIED,
                                     Seq =x.CSEQ,
                                     CodeType = x.CCODE_TYPE
                                }).ToListAsync();
                            rd.SetPcsInfo = setpcslist;
                            //级联查询内层条码信息
                            PnlInfo outPnlInfo = new PnlInfo() { Barcode = outpnl.CSCAN_BARCODE
                                ,OrderNo = outpnl.CORDER_NO
                                ,ItemNo = outpnl.CITEM_NO
                                , PrintTime = outpnl.CDATETIME_MODIFIED };
                            rd.PnlList.Add(new PnlListInfo()
                            {
                                Barcode = outPnlInfo.Barcode
                                ,
                                ItemNo = outPnlInfo.ItemNo
                                ,
                                OrderNo = outPnlInfo.OrderNo
                                ,
                                PrintMachine = outPnlInfo.PrintMachine
                                , 
                                PrintTime = outPnlInfo.PrintTime
                                , 
                                ParentBarcode = "root"
                            });
                            GetChildPnlInfo(outPnlInfo,rd.PnlList, db);
                            rd.PnlInfo = outPnlInfo;
                            return rst;
                        }
                        else
                        {
                            rst.msg = "当前setpcs码未关联pnl码信息";
                            rst.Success = false;
                            return rst;
                        }
                    }
                    else 
                    {//查询条码是pnl码
                        //向上查询顶层Pnl码
                        var outPnlInfo = GetOutPnlInfo(CheckPnlInfo,db);
                        rd.PnlList.Add(new PnlListInfo()
                        {
                            Barcode = outPnlInfo.Barcode
                                ,
                            ItemNo = outPnlInfo.ItemNo
                                ,
                            OrderNo = outPnlInfo.OrderNo
                                ,
                            PrintMachine = outPnlInfo.PrintMachine
                                ,
                            PrintTime = outPnlInfo.PrintTime
                                ,
                            ParentBarcode = "root"
                        });
                        //向下查询内层Pnl码
                        GetChildPnlInfo(outPnlInfo,rd.PnlList, db);
                        rd.PnlInfo = outPnlInfo;
                        //查询setpcs码
                        List<SetPcsInfo> setpcslist = await db.Queryable<TBL_UD_ZHCY_SET_PCS_BINDING>().Where(x => x.CPNL_CODE == outPnlInfo.Barcode)
                                .Select(x => new SetPcsInfo
                                {
                                    Barcode = x.CCODE,
                                    ParentBarcode = x.CPNL_CODE,
                                    PrintTime = x.CDATETIME_MODIFIED,
                                    Seq = x.CSEQ,
                                    CodeType = x.CCODE_TYPE
                                }).ToListAsync();
                        rd.SetPcsInfo = setpcslist;
                        return rst;
                    }
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 输入工单和料号模糊查询工单信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<List<GetLotInfo_ReturnArgs>>> GetLotInfo(GetLotInfo_Args param)
        {
            FunctionResultT<List<GetLotInfo_ReturnArgs>> rst = new FunctionResultT<List<GetLotInfo_ReturnArgs>>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                   var orderlists = await db.Queryable<TBL_SFC_PCB_BARCODE_PARAM>()
                        .Where(x => x.CORDER_NO.Contains(param.OrderNo) && x.CITEM_NO.Contains(param.ItemNo))
                        .OrderByDescending(x=>x.CDATETIME_CREATED)
                        .Select(x=>new GetLotInfo_ReturnArgs 
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(x.CID)
                        })
                        .ToPageListAsync(1,100);
                    rst.Datas = orderlists;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }
        
        /// <summary>
        /// 查询工单的pnl码信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<List<GetPnlInfo_ReturnArgs>>> GetPnlInfo(GetPnlInfo_Args param)
        {
            FunctionResultT<List<GetPnlInfo_ReturnArgs>> rst = new FunctionResultT<List<GetPnlInfo_ReturnArgs>>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                   var orderlists = await db.Queryable<TBL_SFC_PCB_PNL>()
                        .Where(x => x.CORDER_NO == param.OrderNo)
                        .Select(x=>new GetPnlInfo_ReturnArgs 
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(x.CID)
                        })
                        .ToListAsync();
                    rst.Datas = orderlists;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 获取条码读码记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResultT<List<GetCodeReadLog_ReturnArgs>>> GetCodeReadLog(GetCodeReadLog_Args param)
        {
            FunctionResultT<List<GetCodeReadLog_ReturnArgs>> rst = new FunctionResultT<List<GetCodeReadLog_ReturnArgs>>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    var rstlists = await db.Queryable<TBL_SFC_PCB_PNL_LOG, TBL_EAP_CODE_READER, TBL_EAP_CODE_VIEWER,TBL_BD_WC>((a, b, c,d) => new object[]
                    {
                       JoinType.Left,a.CIP==b.CIP,JoinType.Left,b.CVIEWER == c.CID,JoinType.Left,c.CWC_ID==d.CID
                    })
                     .Where((a, b, c,d) => a.CCONTENT == param.Barcode).OrderBy((a,b,c,d)=>a.CDATETIME_CREATED)
                     .Select((a, b, c,d) => new GetCodeReadLog_ReturnArgs 
                     {
                         ReadTime = a.CDATETIME_CREATED,
                         Barcode = a.CCONTENT,
                         ReaderIP = b.CIP,
                         ReaderName = b.CREADER_NAME,
                         ViewerIP = c.CIP,
                         ViewerName = c.CVIEWER_NAME,
                         WC_Name = d.CWC_NAME,
                         WC_NO = d.CWC_NO,
                     }).ToListAsync();
                    rst.Datas = rstlists;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }

        [HttpPost]
        public async Task<FunctionResultT<List<GetViewerPnlReadLog_ReturnArgs>>> GetViewerPnlReadLog(GetViewerPnlReadLog_Args param)
        {
            FunctionResultT<List<GetViewerPnlReadLog_ReturnArgs>> rst = new FunctionResultT<List<GetViewerPnlReadLog_ReturnArgs>>();
            try
            {
                using (SqlSugarClient db = DBProvider.MainDB)
                {
                    var rstdata = await db.Queryable<TBL_SFC_PCB_PNL, TBL_SFC_PCB_PNL_LOG, TBL_EAP_CODE_READER, TBL_EAP_CODE_VIEWER>((a, b, c, d) => new object[]{
                    JoinType.Left,a.CSCAN_BARCODE == b.CCONTENT,JoinType.Left,b.CIP == c.CIP,JoinType.Left,c.CVIEWER == d.CID
                    }).Where((a, b, c, d) => a.CORDER_NO == param.OrderNO && d.CVIEWER_NO == param.ViewerNO)
                    .OrderByDescending((a, b, c, d) => b.CDATETIME_CREATED)
                    .Select((a, b, c, d) =>new GetViewerPnlReadLog_ReturnArgs
                    {
                        Content = a.CSCAN_BARCODE,
                        CORDER_NO = a.CORDER_NO,
                        CITEM_NO = a.CITEM_NO,
                        CDATETIME_CREATED = b.CDATETIME_CREATED,
                        CREADER_NAME = c.CREADER_NAME,
                        IP = c.CIP,
                        CVIEWER_NAME = d.CVIEWER_NAME,
                        CVIEWER_IP = d.CIP
                    }).ToListAsync();
                    rst.Datas = rstdata;
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取数据失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 根据产品或工单查询读码统计
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetPnlReadCount(GetPnlReadCount_Args param)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@itemno", param.itemno);
                var p2 = new SugarParameter("@orderno", param.orderno);
                var p3 = new SugarParameter("@stime", param.stime);
                var p4 = new SugarParameter("@etime", param.etime);
                var p5 = new SugarParameter("@pageIndex", param.pageIndex);
                var p6 = new SugarParameter("@pageSize", param.pageSize);
                var p7 = new SugarParameter("@totalCount", "0", true);

                Logger.LogInformation("根据产品或工单查询读码统计:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    //rst.Datas = await db.Ado.GetDataTableAsync($@"exec SP_SFC_PCB_PNL_READER_COUNT '{param.itemno}','{param.orderno}','{param.stime}','{param.etime}',{param.pageIndex},{param.pageSize},{ outtotalCount}");
                    rst.Datas= await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_PCB_PNL_READER_COUNT", p1, p2, p3, p4, p5, p6, p7);
                    rst.TotalRows = Convert.ToInt32(p7.Value);
                }
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "根据产品或工单查询读码统计!"), rst);
            }
            return rst;
        }


        /// <summary>
        /// 获取最外层pnl码
        /// </summary>
        /// <param name="pnlInfo"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        [NonAction]
        public PnlInfo GetOutPnlInfo(PnlInfo pnlInfo, SqlSugarClient db) 
        {
            var outpnlinfo = db.Queryable<TBL_SFC_PCB_XRAY_BINDING, TBL_SFC_PCB_PNL>((a,b)=>new object[] 
            {
                JoinType.Left,a.COUT_BARCODE== b.CSCAN_BARCODE
            }).Where((a,b) => a.CIN_BARCODE == pnlInfo.Barcode).Select((a,b)=>new PnlInfo 
            {
                Barcode = b.CSCAN_BARCODE,
                PrintTime = string.IsNullOrEmpty(b.CORDER_NO) ? null : b.CDATETIME_MODIFIED,
                OrderNo = b.CORDER_NO,
                ItemNo = b.CITEM_NO
            }).First();
            if (outpnlinfo == null) 
            {
                return pnlInfo;
            }
            else
            {
                return GetOutPnlInfo(outpnlinfo, db);
            }
        }
        /// <summary>
        /// 获取内层pnl码信息
        /// </summary>
        /// <param name="pnlInfo"></param>
        /// <param name="db"></param>
        [NonAction]
        public void GetChildPnlInfo(PnlInfo pnlInfo,List<PnlListInfo> pnlList, SqlSugarClient db) 
        {
            var innerinfo = db.Queryable<TBL_SFC_PCB_XRAY_BINDING, TBL_SFC_PCB_PNL>((a,b)=>new object[] {
                JoinType.Left,a.CIN_BARCODE== b.CSCAN_BARCODE
            }).Where((a,b) => a.COUT_BARCODE == pnlInfo.Barcode).Select((a, b) => new{ a,b }).ToList();
            if (innerinfo.Count < 1) 
            {
                //没有内层条码
                return;
            }
            else
            {//有内层条码
                //查询有没有关联的内层条码
                var allinnerinfo = db.Queryable<TBL_SFC_PCB_INNER_BINDING, TBL_SFC_PCB_PNL>((a, b) => new object[] {
                JoinType.Left,a.CIN_BARCODE== b.CSCAN_BARCODE
                }).Where((a, b) => a.COUT_BARCODE == pnlInfo.Barcode && a.CIN_BARCODE != innerinfo[0].b.CSCAN_BARCODE).Select((a, b) => new { a, b }).ToList();
                if (allinnerinfo.Any()) 
                {
                    pnlList.AddRange(allinnerinfo.Select(x => new PnlListInfo
                    {
                        ParentBarcode = pnlInfo.Barcode,
                        Barcode = x.a.CIN_BARCODE,
                        PrintTime = string.IsNullOrEmpty(x.b.CORDER_NO)?null:x.b.CDATETIME_MODIFIED,
                        OrderNo = x.b.CORDER_NO,
                        ItemNo = x.b.CITEM_NO
                    }).ToList());
                }
                pnlInfo.InnerBarcode = innerinfo.Select(x => new PnlInfo 
                { 
                    Barcode= x.a.CIN_BARCODE, 
                    PrintTime = string.IsNullOrEmpty(x.b.CORDER_NO) ? null : x.b.CDATETIME_MODIFIED,
                    OrderNo = x.b.CORDER_NO,
                    ItemNo = x.b.CITEM_NO
                }).ToList();
                pnlList.AddRange(innerinfo.Select(x => new PnlListInfo
                {
                    ParentBarcode = pnlInfo.Barcode,
                    Barcode = x.a.CIN_BARCODE,
                    PrintTime = string.IsNullOrEmpty(x.b.CORDER_NO) ? null : x.b.CDATETIME_MODIFIED,
                    OrderNo = x.b.CORDER_NO,
                    ItemNo = x.b.CITEM_NO
                }).ToList());
                foreach (var item in pnlInfo.InnerBarcode)
                {
                    GetChildPnlInfo(item, pnlList, db);
                }
            }
        }



        #endregion

        /// <summary>
        /// 输入set码获取pnl码及工单信息
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResultT<GetSetBarcodeInfo_ReturnArgs>> GetSetBarcodeInfo(string barcode)
        {
            FunctionResultT<GetSetBarcodeInfo_ReturnArgs> rst = new FunctionResultT<GetSetBarcodeInfo_ReturnArgs>();
            try
            {
                Logger.LogInformation("获取通过set码获取Pnl信息:" + JsonConvert.SerializeObject(barcode));
                using (var db = DBProvider.MainDB) 
                {
                    var rstdata = await db.Queryable<TBL_UD_ZHCY_SET_PCS_BINDING,TBL_SFC_PCB_PNL>((a,b)=>new object[] { 
                        JoinType.Inner,a.CPNL_CODE==b.CSCAN_BARCODE
                    }).Where((a, b) => a.CCODE == barcode)
                    .Select((a,b)=>new GetSetBarcodeInfo_ReturnArgs() 
                    {
                        setbarcode = barcode,
                        pnlbarcode = a.CPNL_CODE,
                        itemno = b.CITEM_NO,
                        orderno = b.CORDER_NO
                    }).ToListAsync();
                    if (rstdata.Count > 0) 
                    {
                        rst.Success = true;
                        rst.Datas = rstdata[0];
                    }
                    else
                    {
                        rst.Success = false;
                        rst.msg = $"未找到此set码[{barcode}]信息！";
                    }
                }
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "获取通过set码获取Pnl信息异常!"), rst);
            }
            return rst;
        }


        /// <summary>
        /// 获取入库货位
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetReaderRate(string content,DateTime stime,DateTime etime,int pageIndex,int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@content", content);
                var p3 = new SugarParameter("@stime", stime);
                var p4 = new SugarParameter("@etime", etime.AddDays(1));
                var p5 = new SugarParameter("@pageIndex", pageIndex);
                var p6 = new SugarParameter("@pageSize", pageSize);
                var p7 = new SugarParameter("@totalCount", "0", true);

               // Logger.LogInformation("根据产品或工单查询读码统计:" + JsonConvert.SerializeObject(param));
                using (var db = DBProvider.MainDB)
                {
                    //rst.Datas = await db.Ado.GetDataTableAsync($@"exec SP_SFC_PCB_PNL_READER_COUNT '{param.itemno}','{param.orderno}','{param.stime}','{param.etime}',{param.pageIndex},{param.pageSize},{ outtotalCount}");
                    rst.Datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_PCB_PNL_READER_COUNT_JYDZ", p1, p3, p4, p5, p6, p7);
                    rst.TotalRows = Convert.ToInt32(p7.Value);
                }
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "根据产品或工单查询读码统计!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 获取读码器明细读码数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetReaderRateDtails(string content, DateTime stime, DateTime etime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                etime = etime.AddDays(1);
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.GetDataTableAsync($@"
                  
                    select e.CPROCESS_NO,c.CWC_NO,c.CWC_NAME,b.CVIEWER_NAME,b.CVIEWER_NO,a.CREADER_NAME,a.CIP
                    into #temp_readers
                    from TBL_EAP_CODE_READER a 
                    left join TBL_EAP_CODE_VIEWER b on a.CVIEWER = b.CID
                    left join TBL_BD_WC c on b.CWC_ID = c.CID
                    left join TBL_BD_WC_PROCESS_LINK d on c.CID = d.CWC_ID
                    left join TBL_BD_PROCESS e on d.CPROCESS_ID = e.CID;
      SELECT TT.CDATETIME_CREATED,TT.SUCESSCOUNT,TT.CCONTENTCOUNT,TT.NG_COUNT,CASE WHEN TT.CCONTENTCOUNT>0 THEN (100-( CONVERT(DECIMAL(18,4),CONVERT(DECIMAL(18,4),TT.NG_COUNT)/(CONVERT(DECIMAL(18,4),TT.CCONTENTCOUNT))))*100)
                    ELSE 0 END ReadRate  FROM  (
                    SELECT T.CVIEWER_NO,t.CVIEWER_NAME, CONVERT(VARCHAR(10),T.CDATETIME_CREATED,120)CDATETIME_CREATED ,REPLACE(t.CIP,'::ffff:','')CIP ,SUM(t.SUCESSCOUNT)SUCESSCOUNT,SUM(t.NG_COUNT)NG_COUNT,SUM(t.CCONTENTCOUNT)CCONTENTCOUNT

                    FROM(
                    SELECT a.CVIEWER_NO,a.CVIEWER_NAME,a.CIP,COUNT(b.CCONTENT)-SUM(case when b.CCONTENT LIKE '%NG%' then 1 else 0 end) SUCESSCOUNT
                    ,SUM(case when b.CCONTENT LIKE '%NG%' then 1 else 0 end) NG_COUNT,COUNT(b.CCONTENT)CCONTENTCOUNT,b.CDATETIME_CREATED

                    FROM #temp_readers a LEFT JOIN dbo.TBL_SFC_PCB_PNL_LOG b ON a.CIP=b.CIP

                    WHERE b.CDATETIME_CREATED BETWEEN '{stime}' AND '{etime}'
                    GROUP BY  a.CVIEWER_NO,a.CVIEWER_NAME,a.CIP,b.CDATETIME_CREATED 
                    )T GROUP BY T.CVIEWER_NO,t.CVIEWER_NAME,t.CIP,CONVERT(VARCHAR(10),T.CDATETIME_CREATED,120)
                    )TT WHERE TT.CVIEWER_NO='{content}' order by TT.CDATETIME_CREATED");
                rst.Success = true;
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
