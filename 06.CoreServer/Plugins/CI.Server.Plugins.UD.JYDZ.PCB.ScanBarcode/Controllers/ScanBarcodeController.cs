using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.BD.Models;
using CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Helpers;
using CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Models;
using CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Services;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Text.Json;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Controllers
{
    /// <summary>
    /// 骏亚条码打印接口服务
    /// </summary>
    [Route("api/SetPcsCode/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class ScanBarcodeController : BaseRepository<TBL_BD_LOT_BARCODE>
    {
        readonly IConfiguration _configuration;

        ScanBarcodeHelper scanBarcodeHelper = new ScanBarcodeHelper();
        PluginsApiService helper = PluginsServiceManager.ServiceProvider.GetService<PluginsApiService>();

        public ScanBarcodeController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            _configuration = configuration;
            PluginCode = PluginConsts.PluginCode;
            scanBarcodeHelper.InitSqlSugarClient(DBProvider.MainDB);
        }

        /// <summary>
        /// 根据工单号获取产品信息
        /// </summary>
        /// <param name="LotNo">工单号</param>
        [HttpGet]
        public async Task<FunctionResult> GetProduct(string LotNo)
        {
            FunctionResult rst = new FunctionResult();

            try
            {
                var item = await DBProvider.MainDB
                    .Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .Where((a, b) => a.CORDER_NO == LotNo)
                    .Select((a, b) => new
                    {
                        ItemNo = $"{b.CITEM_NO}{b.CITEM_VERSION}",
                        ItemVersion = b.CITEM_VERSION,
                        Qty = a.CPLAN_QTY
                    })
                    .FirstAsync();

                if (item == null)
                {
                    throw new Exception($"找不到工单 {LotNo} 的产品信息!");
                }

                rst.Datas = item;
                rst.TotalRows = 1;
                rst.Content = "成功";
            }
            catch (Exception ex)
            {
                rst.Datas = null;
                rst.Success = false;
                rst.Content = ex.Message;
            }

            return rst;
        }

        /// <summary>
        /// 获取Set/Pcs码和明码接口
        /// 切换工单时，操作员在设备软件界面上录入（扫码枪扫入）工单号、工程名、周期、是否打印明码、选择要打码的AB面
        /// </summary>
        /// <param name="model">SET码请求实体</param>
        [HttpPost]
        public async Task<FunctionResult> GetScanBarcode(SetBarcode model)
        {
            FunctionResult rst = new FunctionResult();

            try
            {
                if (string.IsNullOrWhiteSpace(model.LotNo))
                {
                    throw new Exception("工单号不能为空!");
                }
                if (string.IsNullOrWhiteSpace(model.CycleCode))
                {
                    throw new Exception("周期不能为空!");
                }

                ScanBarcodeHelper.IsValidPeriodFormat(model.CycleCode);

                if (string.IsNullOrWhiteSpace(model.NeedClearCode))
                {
                    throw new Exception("是否打印明码不能为空!");
                }
                if (string.IsNullOrWhiteSpace(model.IsPrintBoth))
                {
                    throw new Exception("是否双面打印不能为空!");
                }
                if (string.IsNullOrWhiteSpace(model.BarcodeType))
                {
                    throw new Exception("类型不能为空!");
                }
                if (model.BarcodeType.ToUpper() == "SET" && model.SetBarCodeCount <= 0)
                {
                    throw new Exception("SET码数量不能为0!");
                }
                if (model.BarcodeType.ToUpper() == "PCS" && model.PcsBarCodeCount <= 0)
                {
                    throw new Exception("PCS码数量不能为0!");
                }
                if (string.IsNullOrWhiteSpace(model.MachineNo))
                {
                    throw new Exception("打印机编码不能为空!");
                }
                if (string.IsNullOrWhiteSpace(model.FaceType))
                {
                    model.FaceType = "T";
                }

                List<string> sets = new List<string>();

                long itemID;
                var itemNo = "";
                var itemVersion = "";
                var customerNo = "";
                var pnlBarcode = "";
                int pnlQty = 0;

                if (string.IsNullOrEmpty(model.PnlCode))
                {
                    var mo = await DBProvider.MainDB
                        .Queryable<TBL_MO, TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                        .Where((a, b) => a.CORDER_NO == model.LotNo)
                        .Select((a, b) => new
                        {
                            a.CITEM_ID,
                            b.CITEM_NO,
                            b.CITEM_VERSION,
                            a.CUST_CODE,
                            a.CPLAN_QTY
                        })
                        .FirstAsync();
                    if (mo == null)
                    {
                        rst.Success = false;
                        rst.Content = $"{model.LotNo}不存在,请检查!";
                        return rst;
                    }
                    itemID = mo.CITEM_ID;
                    itemNo = mo.CITEM_NO;
                    itemVersion = mo.CITEM_VERSION;
                    customerNo = mo.CUST_CODE;
                    pnlQty = Convert.ToInt32(mo.CPLAN_QTY);
                }
                else
                {
                    DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(string.Format(@"SELECT a.CORDER_NO,a.CITEM_NO,a.CITEM_ID,a.CITEM_VERSION,b.CUST_CODE,a.CSCAN_BARCODE,b.CPLAN_QTY FROM dbo.TBL_SFC_PCB_PNL AS a JOIN dbo.TBL_MO AS b ON b.CID=a.CORDER_ID WHERE a.CSCAN_BARCODE='{0}'", model.PnlCode));
                    if (dt.Rows.Count == 0)
                    {
                        rst.Success = false;
                        rst.Content = $"{model.PnlCode}不存在,请检查!";
                        return rst;
                    }
                    itemID = dt.Rows[0].Field<long>("CITEM_ID");
                    itemNo = dt.Rows[0].Field<string>("CITEM_NO");
                    itemVersion = dt.Rows[0].Field<string>("CITEM_VERSION");
                    customerNo = dt.Rows[0].Field<string>("CUST_CODE");
                    pnlBarcode = dt.Rows[0].Field<string>("CSCAN_BARCODE");
                    pnlQty = Convert.ToInt32(dt.Rows[0].Field<double>("CPLAN_QTY"));
                }

                //判断产品型号是否是内层型号
                if (itemNo.IndexOf(".") >= 0)
                {
                    var citemNo = itemNo.Split('.')[0];

                    var item = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(p => p.CITEM_NO == citemNo && p.CITEM_VERSION == itemVersion).Select(p => new { p.CID, p.CITEM_NO, p.CITEM_VERSION }).FirstAsync();

                    if (item == null)
                    {
                        throw new PcbException($"从基材型号：{itemNo}{itemVersion}中识别出的成品产品编号不存在");
                    }
                    if (item.CID <= 0)
                    {
                        throw new PcbException($"从基材型号：{itemNo}{itemVersion}中识别出的成品产品编号：{citemNo}{itemVersion}不正确");
                    }

                    itemID = item.CID;
                    itemNo = item.CITEM_NO;
                    itemVersion = item.CITEM_VERSION;
                }

                if (!string.IsNullOrWhiteSpace(model.ItemNo) && !model.ItemNo.StartsWith(itemNo))
                {
                    throw new PcbException($"Lot号：{model.LotNo}与产品型号：{itemNo}不匹配!");
                }

                var input_qty = model.BarcodeType.ToUpper() switch
                {
                    "SET" => model.SetBarCodeCount,
                    "PCS" => model.PcsBarCodeCount,
                    _ => 0
                };
                long lotid = YitIdHelper.NextId();
                var ids = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(t => SqlFunc.StartsWith(t.CITEM_NO, itemNo)).Select(t => t.CID.ToString()).ToListAsync();

                var items = await DBProvider.MainDB
                    .Queryable<TBL_BD_ITEM_RULE>()
                    .LeftJoin<TBL_SYS_DICTIONARY>((a, b) => a.CITEM_RULE_TYPE == b.CID)
                    .Where((a, b) => SqlFunc.ContainsArray(ids, a.CITEM_ID) && b.CDIC_CODE == model.BarcodeType)
                    .Select((a, b) => new { a.CITEM_ID, a.CITEM_RULE_TYPE, a.CQTY, a.CRULE_ID })
                    .Distinct()
                    .ToListAsync();

                if (!items.Any())
                {
                    throw new PcbException($"产品 {itemNo}{itemVersion} 未配置 {model.BarcodeType} 编码规则！");
                }

                var item_rule = items.Find(t => t.CQTY == input_qty);

                //判断SetBarCodeCount与配置的数量是否一致，如果不一致，要提醒操作员配置要打印的set数量
                if (item_rule == null)
                {
                    var ruleids = items.Select(t => t.CRULE_ID).ToList();
                    var rulecodes = await DBProvider.MainDB.Queryable<TBL_BD_RULE>().Where(t => SqlFunc.ContainsArray(ruleids, t.CID)).Select(t => t.CRULE_NO).Distinct().ToListAsync();

                    throw new PcbException($"{model.BarcodeType}二维码数量（{input_qty}）与编码规则（{(string.Join("、", rulecodes))}）配置的打码数量（{(string.Join("、", items.Select(t => t.CQTY).Distinct()))}）不一致，请检查是否正确配置！");
                }

                // //获取规则打印数量
                var qty = item_rule.CQTY;
                var _CurDate = Convert.ToDateTime(model.CurDate);

                //如果是B面
                if (model.IsPrintBoth == "1" && model.FaceType == "B")
                {
                    if (string.IsNullOrWhiteSpace(model.BarcodeInTop))
                    {
                        throw new PcbException("Top面二维码不能为空");
                    }
                    if (await DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().AnyAsync(t => t.CTYPE == model.BarcodeType && t.CFACE_TYPE == "B" && t.CBARCODE == model.BarcodeInTop))
                    {
                        throw new PcbException("该pnl的B面已打印，不能重复打印");
                    }
                    var topBarcodes = await DBProvider.MainDB
                        .Queryable<TBL_BD_LOT_BARCODE>()
                        .InnerJoin<TBL_BD_LOT_BARCODE>((a, b) => a.CBARCODE_LOT == b.CBARCODE_LOT)
                        .Where((a, b) => a.CTYPE == model.BarcodeType && a.CFACE_TYPE == "T" && b.CBARCODE == model.BarcodeInTop)
                        .ToListAsync();
                    if (topBarcodes == null || !topBarcodes.Any())
                    {
                        throw new PcbException($"未找到Top面二维码");
                    }
                    if (topBarcodes.Count != qty)
                    {
                        throw new PcbException($"生成的条码数量与配置的set数量不一致，请检查产品型号：{itemNo}的编码规则，可能是序号的长度配置有异常");
                    }

                    List<TBL_BD_LOT_BARCODE> inserts = new List<TBL_BD_LOT_BARCODE>();
                    foreach (var item in topBarcodes)
                    {
                        TBL_BD_LOT_BARCODE tmpModel = new TBL_BD_LOT_BARCODE
                        {
                            CPARENT_BARCODE = item.CPARENT_BARCODE,
                            CUSER_CREATED = model.OpUser,
                            CUSER_MODIFIED = model.OpUser,
                            CLOT_ID = model.LotNo,
                            CBARCODE = item.CBARCODE,
                            CBARCODE_LOT = lotid,
                            CIS_PRINT = "N",
                            CTYPE = model.BarcodeType.ToUpper(),
                            CCUST_CODE = item.CCUST_CODE,
                            CITEM_NO = itemNo,
                            CCYCLE_CODE = model.CycleCode,
                            CNEED_CLEAR_CODE = model.NeedClearCode,
                            CFACE_TYPE = model.FaceType,
                            CMACHINE_NO = model.MachineNo,
                            CIS_PRINT_BOTH = model.IsPrintBoth,
                            CREQ_TIME = _CurDate,
                            CITEM_VERSION = itemVersion,
                            CWORK_DAY = ScanBarcodeHelper.GetWorkDate(DateTime.Now),
                            CSHIFT_NO = ScanBarcodeHelper.GetShiftNo(DateTime.Now),
                            CTRANSFER_MODE = item.CTRANSFER_MODE,
                            CCLEAR_CODE = model.NeedClearCode == "1" ? item.CCLEAR_CODE : "",
                            CPNL_CODE = model.PnlCode ?? ""
                        };
                        inserts.Add(tmpModel);
                    }

                    if (await DBProvider.MainDB.Insertable(inserts).ExecuteCommandAsync() <= 0)
                    {
                        throw new PcbException("保存条码异常");
                    }

                    var botBarcodes = topBarcodes
                        .Select(t => new
                        {
                            ID = t.CID,
                            Barcode = t.CBARCODE,
                            ClearCode = "",
                            Level = "1",
                            Children = new List<object>()
                        })
                        .ToList();

                    var bot = new { BID = lotid, PnlCount = $"{model.PnlIdxInLot}", PnlIdxInLot = $"{botBarcodes.Count}", BarcodeType = model.BarcodeType.ToUpper(), Barcodes = botBarcodes };

                    rst.Datas = bot;
                    rst.Content = "条码获取成功!";
                    rst.TotalRows = botBarcodes.Count;
                    return rst;
                }

                var ruleId = items[0].CRULE_ID;
                var ruleType = items[0].CITEM_RULE_TYPE;
                var parameters = scanBarcodeHelper.GetPara(model.LotNo, model.BarcodeType);
                var _PNL_INDEX = 0;
                var _PNL_TOTAL = 0;
                var _LOT_INDEX = 1;
                var _barcodes = new List<string>();

                var dict = new Dictionary<string, object>();

                #region 获取编码规则

                foreach (var parameter in parameters.Split(CommonConstants.SEPARATOR[0]))
                {
                    var split = parameter.Split('|');
                    if (split.Length == 2)
                    {
                        var value = split[1];
                        var key = split[0].Trim('%');
                        if (!dict.ContainsKey(key))
                        {
                            dict.Add(key, value);
                        }
                        if (key == "FP_PNL_INDEX_4" && int.TryParse(value, out int index))
                        {
                            _PNL_INDEX = index;
                        }
                        if (key == "FP_PNL_COUNT" && int.TryParse(value, out int total))
                        {
                            _PNL_TOTAL = total;
                        }
                    }
                }

                if (_PNL_TOTAL > pnlQty && model.IsMakeUp != "1")
                {
                    throw new PcbException($"工单 {model.LotNo} 的PNL总数 {pnlQty} 已全部完成打码！");
                }

                try
                {
                    if (!dict.ContainsKey("CLOT_NO") && !string.IsNullOrEmpty(model.LotNo))
                    {
                        dict.Add("CLOT_NO", model.LotNo);
                    }
                    if (!dict.ContainsKey("CPNL_NO") && !string.IsNullOrEmpty(model.PnlCode))
                    {
                        dict.Add("CPNL_NO", model.PnlCode);
                    }
                    if (!dict.ContainsKey("CITEM_NO") && !string.IsNullOrEmpty(itemNo))
                    {
                        dict.Add("CITEM_NO", itemNo);
                    }
                    //这里的周期做个定制化特殊处理
                    if (!string.IsNullOrEmpty(model.CycleCode) && model.CycleCode.Length == 4)
                    {
                        if (!dict.ContainsKey("YYWW"))
                        {
                            dict.Add("YYWW", model.CycleCode);
                        }
                        if (!dict.ContainsKey("WWYY"))
                        {
                            var year = model.CycleCode.Substring(0, 2);
                            var week = model.CycleCode.Substring(2, 2);
                            dict.Add("WWYY", $"{week}{year}");
                        }
                        _LOT_INDEX = await DBProvider.MainDB
                            .Queryable<TBL_BD_LOT_BARCODE>()
                            .Where(t => t.CTYPE == model.BarcodeType && t.CCYCLE_CODE == model.CycleCode && t.CLOT_ID == model.LotNo)
                            .Select(t => t.CLOT_SEQ)
                            .FirstAsync();
                        if (_LOT_INDEX == 0)
                        {
                            var lotids = await DBProvider.MainDB
                                .Queryable<TBL_BD_LOT_BARCODE>()
                                .Where(t => t.CTYPE == model.BarcodeType && t.CCYCLE_CODE == model.CycleCode && t.CITEM_NO == itemNo)
                                .GroupBy(t => t.CLOT_ID)
                                .Select(t => t.CLOT_ID)
                                .ToListAsync();
                            if (!lotids.Contains(model.LotNo))
                            {
                                lotids.Add(model.LotNo);
                            }
                            _LOT_INDEX = lotids.Count;
                        }
                        if (!dict.ContainsKey("LOT_INDEX") && _LOT_INDEX > 0)
                        {
                            dict.Add("LOT_INDEX", $"{_LOT_INDEX:D4}");
                        }
                    }
                }
                catch (Exception)
                {
                    throw new PcbException($"获取产品{itemNo}{itemVersion}参数失败!");
                }

                try
                {
                    var data = new { ruleID = ruleId, dicParam = dict, qty };
                    var host = $"{_configuration["Host"]}:{_configuration["Port"]}";
                    _barcodes = await helper.GetScanBarcodeByRule(host, data);
                }
                catch (PcbException)
                {
                    throw new PcbException($"获取条码失败，请检查产品{itemNo}{itemVersion}编码规则配置是否正确!");
                }

                #endregion

                if (_barcodes.Count != qty)
                {
                    throw new PcbException($"生成的条码数量与配置的set数量不一致，请检查产品型号：{itemNo}的编码规则，可能是序号的长度配置有异常");
                }

                int tempIndex = 0;
                List<string> barcodes = new List<string>();
                int barcodeLen = scanBarcodeHelper.GetBarcodeLen(Convert.ToInt64(item_rule.CITEM_ID), ruleType);

                foreach (var item in _barcodes)
                {
                    //这里使用+作为明码分隔符,如果需要下发明码时有+就从+的位置开始截取,反之就是二维码
                    var barcode = item.Replace("+", "");
                    var tmpBarcode = scanBarcodeHelper.RLot(barcode, model.LotNo);
                    tmpBarcode = scanBarcodeHelper.RPNL(tmpBarcode, model.CurDate);
                    tmpBarcode = scanBarcodeHelper.RSetTotal(tmpBarcode, _barcodes.Count);
                    tmpBarcode = scanBarcodeHelper.ChangeCode(tmpBarcode, tempIndex);
                    tmpBarcode = scanBarcodeHelper.ChangeTimeStamp19700101(tmpBarcode);
                    if (barcodeLen > 0 && tmpBarcode.Length != barcodeLen)
                    {
                        rst.Success = false;
                        rst.Content = "条码" + tmpBarcode + "长度 " + tmpBarcode.Length.ToString() + " 不等于规定长度 " + barcodeLen.ToString() + ",请及时确认!";
                        return rst;
                    }
                    barcodes.Add(item);
                    tempIndex++;
                }

                if (!barcodes.Any())
                {
                    rst.Content = $"未获取到条码，请检查产品{itemNo}{itemVersion}编码规则配置是否正确!";
                    rst.Success = false;
                    return rst;
                }

                List<TBL_BD_LOT_BARCODE> dataList = new List<TBL_BD_LOT_BARCODE>();
                foreach (var item in barcodes)
                {
                    var barcode = item.Replace("+", "");
                    if (scanBarcodeHelper.CheckHasChinseLetter(barcode))
                    {
                        rst.Success = false;
                        rst.Content = "条码" + barcode + "包含中文或全角字符,请联系工程部确认!";
                        rst.Datas = null;
                        return rst;
                    }
                    var _CLEAR_CODE = "";
                    //如果需要下发明码时有+就从+的位置开始截取,反之就是二维码
                    var separatorIndex = item.LastIndexOf('+');
                    if (separatorIndex >= 0)
                    {
                        if (separatorIndex > item.Length / 2)
                        {
                            _CLEAR_CODE = model.NeedClearCode == "1" ? item.Substring(0, separatorIndex) : "";
                        }
                        else
                        {
                            _CLEAR_CODE = model.NeedClearCode == "1" ? item.Substring(separatorIndex >= 0 ? separatorIndex + 1 : 0) : "";
                        }
                    }
                    else
                    {
                        _CLEAR_CODE = model.NeedClearCode == "1" ? item : "";
                    }
                    TBL_BD_LOT_BARCODE tmpModel = new TBL_BD_LOT_BARCODE
                    {
                        CPARENT_BARCODE = !string.IsNullOrEmpty(model.PnlCode) ? pnlBarcode : model.LotNo,
                        CUSER_CREATED = model.OpUser,
                        CUSER_MODIFIED = model.OpUser,
                        CLOT_ID = model.LotNo,
                        CBARCODE = barcode,
                        CBARCODE_LOT = lotid,
                        CIS_PRINT = "N",
                        CTYPE = model.BarcodeType.ToUpper(),
                        CCUST_CODE = customerNo,
                        CITEM_NO = itemNo,
                        CCYCLE_CODE = model.CycleCode,
                        CNEED_CLEAR_CODE = model.NeedClearCode,
                        CFACE_TYPE = model.FaceType,
                        CMACHINE_NO = model.MachineNo,
                        CIS_PRINT_BOTH = model.IsPrintBoth,
                        CREQ_TIME = _CurDate,
                        CITEM_VERSION = itemVersion,
                        CWORK_DAY = ScanBarcodeHelper.GetWorkDate(DateTime.Now),
                        CSHIFT_NO = ScanBarcodeHelper.GetShiftNo(DateTime.Now),
                        CTRANSFER_MODE = !string.IsNullOrEmpty(model.PnlCode) ? "ByPnl" : "ByLot",
                        CCLEAR_CODE = _CLEAR_CODE,
                        CPNL_CODE = model.PnlCode ?? "",
                        CLOT_SEQ = _LOT_INDEX,
                        CIS_MAKE_UP = model.IsMakeUp
                    };
                    dataList.Add(tmpModel);
                }
                var ok = await DBProvider.MainDB.Insertable(dataList).ExecuteCommandAsync() > 0;

                if (!ok)
                {
                    throw new PcbException("保存条码异常");
                }

                var downloadBarcode = dataList
                    .Select(t => new
                    {
                        ID = t.CID,
                        Barcode = t.CBARCODE,
                        ClearCode = t.CCLEAR_CODE,
                        Level = "1",
                        Children = new List<object>()
                    })
                    .ToList();

                var download = new { BID = lotid, PnlCount = $"{_PNL_INDEX}", PnlIdxInLot = $"{_PNL_TOTAL}", BarcodeType = model.BarcodeType.ToUpper(), Barcodes = downloadBarcode };

                rst.Datas = download;
                rst.Content = "条码获取成功!";
                rst.TotalRows = downloadBarcode.Count;
            }
            catch (Exception ex)
            {
                rst.Datas = null;
                rst.Success = false;
                rst.Content = ex.Message;
                Logger.LogError(ex, ex.Message);
            }

            return rst;
        }

        /// <summary>
        /// 根据set码，获取Set/Pcs码和明码接口
        /// 在单个Set上，打印pcs码
        /// </summary>
        /// <param name="model">PCS码请求实体</param>
        [HttpPost]
        public async Task<FunctionResult> GetPcsBarcode(PcsBarcode model)
        {
            FunctionResult rst = new FunctionResult();

            try
            {
                model.SetBarcode = model.SetBarcode.Trim();

                var hasPrint = await DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().AnyAsync(t => t.CIS_PRINT == "Y" && t.CPARENT_BARCODE == model.SetBarcode && t.CTYPE == "PCS");

                if (hasPrint)
                {
                    rst.Success = false;
                    rst.Content = model.SetBarcode + "Set码已打印过PCS码,不能重复打码,请核查!";
                    Logger.LogError(rst.Content);
                    return rst;
                }

                // 验证该码是不是set码

                var barcodeType = await DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().Where(t => t.CBARCODE == model.SetBarcode).Select(p => p.CTYPE).FirstAsync();

                if (string.IsNullOrEmpty(barcodeType))
                {
                    rst.Success = false;
                    rst.Content = $"读取到的Set码：{model.SetBarcode}不存在!";
                    Logger.LogError(rst.Content);
                    return rst;
                }

                if (barcodeType.ToUpper() != "SET")
                {
                    rst.Success = false;
                    rst.Content = $"读取到的条码：{model.SetBarcode}不是Set码，不允许用该码打印PCS码!";
                    Logger.LogError(rst.Content);
                    return rst;
                }

                var lot = await DBProvider.MainDB
                    .Queryable<TBL_BD_LOT_BARCODE>()
                    .LeftJoin<TBL_MO>((a, b) => a.CLOT_ID == b.CORDER_NO)
                    .Where((a, b) => a.CBARCODE == model.SetBarcode)
                    .Select((a, b) => new { LotNO = a.CLOT_ID, ItemID = b.CITEM_ID, CustCode = b.CUST_CODE })
                    .FirstAsync();

                if (lot == null || lot.ItemID == 0)
                {
                    rst.Success = false;
                    rst.Content = "该条码没有检验到对应的产品型号!";
                    return rst;
                }

                var lotNO = lot.LotNO;
                var itemID = lot.ItemID;

                var dict = new Dictionary<string, object>();

                var itemData = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .Where((a) => a.CID == itemID)
                    .Select((a) => new { a.CID, a.CITEM_NO, a.CITEM_VERSION })
                    .FirstAsync();

                if (itemData == null)
                {
                    rst.Success = false;
                    rst.Content = $"{lotNO}未找到对应的产品型号!";
                    return rst;
                }

                //判断产品型号是否是内层型号
                if (itemData.CITEM_NO.IndexOf(".") >= 0)
                {
                    var citemNo = itemData.CITEM_NO.Split('.')[0];
                    itemID = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(p => p.CITEM_NO == citemNo && p.CITEM_VERSION == itemData.CITEM_VERSION).Select(p => p.CID).FirstAsync();

                    if (itemID <= 0)
                    {
                        throw new PcbException($"从基材型号：{itemData.CITEM_NO}{itemData.CITEM_VERSION}中识别出的成品产品编号：{citemNo}{itemData.CITEM_VERSION}不正确");
                    }
                }

                if (model.FaceType == "B")
                {

                }

                var items = await DBProvider.MainDB
                    .Queryable<TBL_BD_ITEM_RULE>()
                    .LeftJoin<TBL_SYS_DICTIONARY>((a, b) => a.CITEM_RULE_TYPE == b.CID)
                    .Where((a, b) => a.CITEM_ID == itemID.ToString())
                    .Select((a, b) => new { a.CITEM_ID, a.CITEM_RULE_TYPE, b.CDIC_CODE, a.CQTY, a.CRULE_ID })
                    .ToListAsync();

                List<string> barcodes = new List<string>();

                long ruleId = 0;
                long pcsRuleType = 0;
                int setQty = 1, pcsQty = 0;

                foreach (var item in items.Where(t => t.CDIC_CODE == "SET"))
                {
                    setQty = item.CQTY;
                }
                foreach (var item in items.Where(t => t.CDIC_CODE == "PCS"))
                {
                    pcsRuleType = item.CITEM_RULE_TYPE;
                    pcsQty = item.CQTY / setQty;
                    ruleId = item.CRULE_ID;
                }


                var _barcodes = new List<string>();

                #region 获取编码规则

                try
                {
                    if (!dict.ContainsKey("CITEM_NO") && !string.IsNullOrEmpty(itemData.CITEM_NO))
                    {
                        dict.Add("CITEM_NO", itemData.CITEM_NO);
                    }
                    if (!dict.ContainsKey("CITEM_VERSION") && !string.IsNullOrEmpty(itemData.CITEM_VERSION))
                    {
                        dict.Add("CITEM_VERSION", itemData.CITEM_VERSION);
                    }
                    if (!dict.ContainsKey("CSET_NO") && !string.IsNullOrEmpty(model.SetBarcode))
                    {
                        dict.Add("CSET_NO", model.SetBarcode);
                    }

                    var data = new { ruleID = ruleId, dicParam = dict, qty = pcsQty, isUpdate = true };

                    var host = $"{_configuration["Host"]}:{_configuration["Port"]}";
                    _barcodes = await helper.GetScanBarcodeByRule(host, data);
                }
                catch (PcbException ex)
                {
                    Logger.LogInformation($"获取 {lotNO} 的编码规则失败:" + ex.Message);
                }

                #endregion

                int barcodeLen = scanBarcodeHelper.GetBarcodeLen(itemID, pcsRuleType);

                int tmpIndex = 0;
                foreach (var item in _barcodes)
                {
                    //这里使用+作为明码分隔符,如果需要下发明码时有+就从+的位置开始截取,反之就是二维码
                    var barcode = item.Replace("+", "");
                    string tmpCode = scanBarcodeHelper.RSet(barcode, model.SetBarcode);
                    tmpCode = scanBarcodeHelper.RSetL(tmpCode, model.SetBarcode);
                    tmpCode = tmpCode.Replace("{YEAR}", "1111222");
                    tmpCode = scanBarcodeHelper.ChangeCode(tmpCode, tmpIndex);
                    tmpCode = scanBarcodeHelper.RSetGN4J(tmpCode);
                    tmpIndex++;
                    if (barcodeLen > 0)
                    {
                        if (tmpCode.Length != barcodeLen)
                        {
                            rst.Success = false;
                            rst.Content = "条码" + tmpCode + "长度 " + tmpCode.Length.ToString() + " 不等于规定长度 " + barcodeLen.ToString() + ",请及时确认!";
                            return rst;
                        }
                    }
                    barcodes.Add(item);
                    tmpIndex++;
                }

                if (!barcodes.Any())
                {
                    rst.Success = false;
                    rst.Content = "获取的条码数量是0!";
                    return rst;
                }

                long lotid = YitIdHelper.NextId();
                var _CurDate = Convert.ToDateTime(model.CurDate);
                List<TBL_BD_LOT_BARCODE> dataList = new List<TBL_BD_LOT_BARCODE>();
                foreach (var item in barcodes)
                {
                    var barcode = item.Replace("+", "");
                    if (scanBarcodeHelper.CheckHasChinseLetter(barcode))
                    {
                        rst.Success = false;
                        rst.Content = "条码" + barcode + "包含中文或全角字符,请联系工程部确认!";
                        rst.Datas = null;
                        return rst;
                    }
                    var _CLEAR_CODE = "";
                    //如果需要下发明码时有+就从+的位置开始截取,反之就是二维码
                    var separatorIndex = item.LastIndexOf('+');
                    if (separatorIndex >= 0)
                    {
                        if (separatorIndex > item.Length / 2)
                        {
                            _CLEAR_CODE = model.NeedClearCode == "1" ? item.Substring(0, separatorIndex) : "";
                        }
                        else
                        {
                            _CLEAR_CODE = model.NeedClearCode == "1" ? item.Substring(separatorIndex >= 0 ? separatorIndex + 1 : 0) : "";
                        }
                    }
                    else
                    {
                        _CLEAR_CODE = model.NeedClearCode == "1" ? item : "";
                    }
                    TBL_BD_LOT_BARCODE tmpModel = new TBL_BD_LOT_BARCODE
                    {
                        CPARENT_BARCODE = model.SetBarcode,
                        CUSER_CREATED = model.OpUser,
                        CUSER_MODIFIED = model.OpUser,
                        CLOT_ID = lotNO,
                        CBARCODE = barcode,
                        CBARCODE_LOT = lotid,
                        CIS_PRINT = "N",
                        CTYPE = "PCS",
                        CCUST_CODE = lot.CustCode ?? "",
                        CITEM_NO = itemData.CITEM_NO,
                        CCYCLE_CODE = ScanBarcodeHelper.GetCurrentCycle(),
                        CNEED_CLEAR_CODE = model.NeedClearCode,
                        CFACE_TYPE = model.FaceType,
                        CMACHINE_NO = model.MachineNo,
                        CIS_PRINT_BOTH = model.IsPrintBoth,
                        CREQ_TIME = _CurDate,
                        CITEM_VERSION = itemData.CITEM_VERSION,
                        CWORK_DAY = ScanBarcodeHelper.GetWorkDate(DateTime.Now),
                        CSHIFT_NO = ScanBarcodeHelper.GetShiftNo(DateTime.Now),
                        CTRANSFER_MODE = "BySet",
                        CCLEAR_CODE = _CLEAR_CODE
                    };
                    dataList.Add(tmpModel);
                }

                var ok = await DBProvider.MainDB.Insertable(dataList).ExecuteCommandAsync() > 0;

                if (!ok)
                {
                    throw new PcbException("保存条码异常");
                }

                var downloadBarcode = dataList.Select(t => new { ID = t.CID, Barcode = t.CBARCODE, ClearCode = t.CCLEAR_CODE, Level = "1" }).ToList();

                var download = new { BID = lotid, BarcodeType = "PCS", Barcodes = downloadBarcode };

                rst.Datas = download;
                rst.Content = "条码获取成功!";
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"根据set码 {model.SetBarcode} 获取pcs码异常：{ex.Message}");
                rst.Content = ex.Message;
                rst.Success = false;
                rst.Datas = null;
            }
            return rst;
        }

        /// <summary>
        /// 提交打印结果接口
        /// 1.打码机打印完panel板上的二维码，调用该接口，告知Mes系统，将上一个接口生成的条码的打印状态改为“已打印”。
        /// 2.打印完成。继续调用“获取Set/pcs码接口”，打印下一个panel，直到该工单所有的panel打印完成。
        /// </summary>
        /// <param name="model">条码打印结果请求实体</param>
        [HttpPost]
        public async Task<FunctionResult> PrintResult(PrintResult model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                Logger.LogInformation($"回传结果：{JsonSerializer.Serialize(model)}");

                foreach (var item in model.Barcodes)
                {
                    TBL_BD_LOT_BARCODE barcode = await DBProvider.MainDB.Queryable<TBL_BD_LOT_BARCODE>().Where(p => p.CBARCODE == item.BarCode).FirstAsync();
                    if (barcode != null)
                    {
                        barcode.CIS_PRINT = "Y";
                        barcode.CDATETIME_MODIFIED = DateTime.Now;
                        await DBProvider.MainDB.Updateable(barcode).ExecuteCommandAsync();
                    }
                }

                rst.Content = "成功";
                rst.Success = true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"保存打印结果异常：{ex.Message}");
                rst.Content = "失败";
                rst.Success = false;
            }
            return rst;
        }
    }
}
