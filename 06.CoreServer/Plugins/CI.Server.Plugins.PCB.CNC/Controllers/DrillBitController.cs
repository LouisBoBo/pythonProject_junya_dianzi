using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using MathNet.Numerics;
using MathNet.Numerics.Statistics.Mcmc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Xml.Linq;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀管理服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class DrillBitController : BaseRepository<TBL_WMS_DRILL_BARCODE>
    {
        public DrillBitController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 获取钻咀条码信息
        /// </summary>
        /// <param name="barcode"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult GetDrillBarcodeInfo(string type, string barcode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE, TBL_BD_ITEM, TBL_BD_SUPPLIER>((a, b, c) => new object[] {
                JoinType.Left, a.CITEM_ID==b.CID, JoinType.Left, a.CSUPPLIER_ID==c.CID})
                .Where((a, b, c) => a.CBARCODE == barcode)
                .Select((a, b, c) => new
                {
                    a.CID,
                    a.CSTATUS,
                    a.CBARCODE,
                    a.CQTY,
                    a.CBALANCE_QTY,
                    a.CGRIND_NUMBER,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    c.CSUPPLIER_NO,
                    c.CSUPPLIER_NAME
                }).First();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = $"条码{barcode}在系统不存在";
                    return rst;
                }
                if (type == "scrap")
                {
                    //报废
                    if (datas.CSTATUS == "DRILL_BIT_BARCODE_SCRAP")
                    {
                        rst.Success = false;
                        rst.Content = $"条码{barcode}已经报废，不能重复操作";
                        return rst;
                    }
                }
                if (type == "update")
                {
                    //修改
                    if (datas.CSTATUS != "DRILL_BIT_BARCODE_STOCK" && datas.CSTATUS != "DRILL_BIT_BARCODE_GRIND_COMPLETE")
                    {
                        rst.Success = false;
                        rst.Content = $"只有在库状态和研磨完工状态才能修改";
                        return rst;
                    }
                }
                if (type == "receive")
                {
                    //研磨接收
                    if (datas.CSTATUS != "DRILL_BIT_BARCODE_STOCK" && datas.CSTATUS != "DRILL_BIT_BARCODE_RETURN")
                    {
                        rst.Success = false;
                        rst.Content = $"只有在库状态和归还状态才能接收";
                        return rst;
                    }
                }
                if (type == "complete")
                {
                    //研磨完工
                    if (datas.CSTATUS != "DRILL_BIT_BARCODE_GRIND_RECEIVE")
                    {
                        rst.Success = false;
                        rst.Content = $"请先进行研磨接收";
                        return rst;
                    }
                }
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
        /// 研磨完工
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddFinishGrind(List<TBL_WMS_DRILL_GRIND> model)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                if (model == null || model.Count == 0)
                {
                    functionResult.Success = false;
                    functionResult.Content = $"请先扫描钻咀条码";
                    return functionResult;
                }
                TBL_WMS_DRILL_LOCATION location = new TBL_WMS_DRILL_LOCATION();
                if (model[0].CLOCATION_SERIALNUMBER != "")
                {
                    location = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LOCATION>().Where(t => t.CLOCATION_SERIALNUMBER == model[0].CLOCATION_SERIALNUMBER).First();
                    if (location == null)
                    {
                        functionResult.Success = false;
                        functionResult.Content = $"货位条码{model[0].CLOCATION_SERIALNUMBER}在系统不存在";
                        return functionResult;
                    }
                }
                foreach (var item in model)
                {
                    TBL_WMS_DRILL_GRIND entity = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_GRIND>().Where(t => t.CBARCODE == item.CBARCODE && t.CCOMPLETION_MAN == null).First();

                    var drillbarcode = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE>().Where(it => it.CBARCODE == item.CBARCODE).First();

                    entity.CCOMPLETION_MAN = CurrentUserName;
                    entity.CCOMPLETION_TIME = DateTime.Now;
                    entity.CQTY = item.CQTY;
                    entity.CLOCATION_SERIALNUMBER = item.CLOCATION_SERIALNUMBER;
                    entity.CGRIND_NUMBER = drillbarcode.CGRIND_NUMBER + 1;
                    int result1 = DBProvider.MainDB.Updateable<TBL_WMS_DRILL_GRIND>(entity).ExecuteCommand();

                    TBL_WMS_DRILL_BARCODE barcode = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE>().Where(t => t.CBARCODE == item.CBARCODE).First();
                    if (location != null && !string.IsNullOrEmpty(location.CLOCATION_SERIALNUMBER))
                    {
                        barcode.CSTATUS = "DRILL_BIT_BARCODE_STOCK";//在库
                        barcode.CLOC_ID = location.CID;
                    }
                    else
                    {
                        barcode.CSTATUS = "DRILL_BIT_BARCODE_GRIND_COMPLETE";//研磨完工
                    }
                    barcode.CBALANCE_QTY = entity.CQTY;
                    barcode.CQTY = entity.CQTY;
                    barcode.CGRIND_NUMBER = entity.CGRIND_NUMBER;
                    barcode.CUSER_MODIFIED = CurrentUserName;
                    barcode.CDATETIME_MODIFIED = DateTime.Now;
                    int resultb = DBProvider.MainDB.Updateable<TBL_WMS_DRILL_BARCODE>(barcode).ExecuteCommand();
                }
                functionResult.Success = true;
                functionResult.Content = "完工成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 钻咀研磨接收
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddGrind(List<TBL_WMS_DRILL_GRIND> model)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                foreach (var item in model)
                {
                    item.CID = YitIdHelper.NextId();
                    //修改TBL_WMS_DRILL_BARCODE表的状态为研磨接收以及数量。
                    TBL_WMS_DRILL_BARCODE barcode = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE>().Where(t => t.CBARCODE == item.CBARCODE).First();
                    barcode.CSTATUS = "DRILL_BIT_BARCODE_GRIND_RECEIVE";//研磨接收
                    barcode.CQTY = item.CQTY;
                    barcode.CBALANCE_QTY = item.CQTY;
                    barcode.CUSER_MODIFIED = CurrentUserName;
                    barcode.CDATETIME_MODIFIED = DateTime.Now;

                    item.CRECIPIENT = CurrentUserName;
                    item.CRECEIPT_TIME = DateTime.Now;
                    item.CGRIND_NUMBER = barcode.CGRIND_NUMBER;
                    int result1 = DBProvider.MainDB.Updateable<TBL_WMS_DRILL_BARCODE>(barcode).ExecuteCommand();
                    DBProvider.MainDB.Insertable<TBL_WMS_DRILL_GRIND>(item).ExecuteCommand();
                }
                //数据保存到TBL_WMS_DRILL_GRIND表
                functionResult.Success = true;
                functionResult.Content = "接收成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 钻咀条码报废
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddScrap(List<TBL_WMS_DRILL_SCRAP> list)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                string userName = CurrentUserName;
                foreach (var item in list)
                {
                    item.CID = YitIdHelper.NextId();
                    item.CUSER_CREATED = userName;
                    item.CDATETIME_CREATED = DateTime.Now;
                }
                foreach (var item in list)
                {
                    //更改TBL_WMS_DRILL_BARCODE表状态为报废
                    TBL_WMS_DRILL_BARCODE barcode = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE>().Where(t => t.CBARCODE == item.CBARCODE).First();
                    barcode.CSTATUS = "DRILL_BIT_BARCODE_SCRAP";//报废
                    barcode.CUSER_MODIFIED = userName;
                    barcode.CDATETIME_MODIFIED = DateTime.Now;
                    barcode.CSCRAP_DATE= DateTime.Now;
                    barcode.CSCRAP_USER = userName;
                    int result1 = DBProvider.MainDB.Updateable<TBL_WMS_DRILL_BARCODE>(barcode).ExecuteCommand();
                    item.CQTY = barcode.CQTY;
                    item.CGRIND_NUMBER = barcode.CGRIND_NUMBER;
                    item.CUSER_CREATED = userName;
                    item.CDATETIME_CREATED = DateTime.Now;
                    //保存数据到TBL_WMS_DRILL_SCRAP表
                    DBProvider.MainDB.Insertable<TBL_WMS_DRILL_SCRAP>(item).ExecuteCommand();
                }
                functionResult.Content = "报废成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 钻咀条码修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult AddChange(TBL_WMS_DRILL_BARCODE model)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_WMS_DRILL_CHANGE model1 = new TBL_WMS_DRILL_CHANGE();
                var barcode = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE>()
                .Where(it => it.CBARCODE == model.CBARCODE).First();
                if (barcode == null)
                {
                    functionResult.Success = false;
                    functionResult.Content = $"条码{model.CBARCODE}在系统不存在";
                    return functionResult;
                }
                //保存数据到TBL_WMS_DRILL_CHANGE
                model1.CBARCODE = model.CBARCODE;
                model1.CUSER_CREATED = CurrentUserName;
                model1.CGRIND_BEFORE = barcode.CGRIND_NUMBER;
                model1.CQTY_BEFORE = barcode.CQTY;
                model1.CID = YitIdHelper.NextId();
                model1.CQTY_AFTER = model.CBALANCE_QTY;
                model1.CGRIND_AFTER = model.CGRIND_NUMBER;
                DBProvider.MainDB.Insertable<TBL_WMS_DRILL_CHANGE>(model1).ExecuteCommand();

                //更改TBL_WMS_DRILL_BARCODE数量和研次
                barcode.CBALANCE_QTY = model.CBALANCE_QTY;
                barcode.CQTY = Convert.ToInt32(model.CBALANCE_QTY);
                barcode.CGRIND_NUMBER = model.CGRIND_NUMBER;
                int result1 = DBProvider.MainDB.Updateable<TBL_WMS_DRILL_BARCODE>(barcode).ExecuteCommand();

                functionResult.Success = true;
                functionResult.Content = "修改成功";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message.ToString();
            }
            return functionResult;
        }
        /// <summary>
        /// 钻咀条码查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDrillBarcode(string condition, string status, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                endTime = endTime.AddDays(1);
                var datas = await DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE, TBL_BD_ITEM, TBL_BD_SUPPLIER, TBL_SYS_USER, TBL_SYS_DICTIONARY, TBL_WMS_DRILL_LOCATION>((a, b, c, d, e, f) => new object[] {
                    JoinType.Left,a.CITEM_ID==b.CID,
                    JoinType.Left,a.CSUPPLIER_ID==c.CID,
                    JoinType.Left,a.CUSER_CREATED==d.CUSER_NAME,
                    JoinType.Left,a.CSTATUS==e.CDIC_CODE,
                    JoinType.Left,a.CLOC_ID==f.CID
                     })
                .Where((a, b, c, d, e, f) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                .WhereIF(status != "", (a, b, c, d) => a.CSTATUS == status)
                .WhereIF(condition != "", (a, b, c, d) => (SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "") + SqlFunc.IsNull(b.CREMARK, "") + SqlFunc.IsNull(c.CSUPPLIER_NO, "") + SqlFunc.IsNull(c.CSUPPLIER_NAME, "") + SqlFunc.IsNull(a.CLOT_NO, "")).Contains(condition))
                .OrderBy((a, b, c, d, e, f) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                .Select((a, b, c, d, e, f) => new
                {
                    a.CID,
                    a.CDATETIME_CREATED,
                    a.CBARCODE,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    b.CREMARK,
                    c.CSUPPLIER_NO,
                    c.CSUPPLIER_NAME,
                    a.CQTY,
                    a.CGRIND_NUMBER,
                    a.CDM_CHECKED,
                    a.CDIAMETER,
                    a.CDRILLLENGTH,
                    a.CLOT_NO,
                    a.CPRODUCTION_DATETIME,
                    d.CDISPLAY_NAME,
                    a.CSTATUS,
                    CSTATUS_NAME = e.CDIC_NAME,
                    a.CLOC_ID,
                    f.CLOCATION_CODE,
                    f.CLOCATION_NAME,
                    a.CSTOCK_DATE,
                    a.CSCRAP_DATE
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
        /// 待入库钻咀信息
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWaitingStorage(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                endTime = endTime.AddDays(1);
                var datas = await DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE, TBL_BD_ITEM, TBL_BD_SUPPLIER, TBL_SYS_USER>((a, b, c, d) => new object[] {
                    JoinType.Left,a.CITEM_ID==b.CID,
                    JoinType.Left,a.CSUPPLIER_ID==c.CID,
                    JoinType.Left,a.CUSER_CREATED==d.CUSER_NAME
                     })
                .Where((a, b, c, d) => a.CSTATUS== "DRILL_BIT_BARCODE_STORAGE" && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                .WhereIF(condition!="", (a, b, c, d) => (SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "") + SqlFunc.IsNull(b.CREMARK, "") + SqlFunc.IsNull(c.CSUPPLIER_NO, "") + SqlFunc.IsNull(c.CSUPPLIER_NAME, "")).Contains(condition))
                .OrderBy((a, b, c, d) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                .Select((a, b, c, d) => new 
                {
                    a.CID,
                    a.CDATETIME_CREATED,
                    a.CBARCODE,
                    b.CITEM_NO,
                    b.CITEM_NAME,
                    b.CREMARK,
                    c.CSUPPLIER_NO,
                    c.CSUPPLIER_NAME,
                    a.CQTY,
                    a.CGRIND_NUMBER,
                    a.CDM_CHECKED,
                    a.CDIAMETER,
                    a.CDRILLLENGTH,
                    a.CLOT_NO,
                    a.CPRODUCTION_DATETIME,
                    d.CDISPLAY_NAME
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
        /// 钻咀入库
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult BarcodeWarehousing(List<TBL_WMS_DRILL_BARCODE> list)
        {
            FunctionResult rst = new FunctionResult();
            if (list == null || list.Count == 0)
            {
                rst.Success = false;
                rst.Content = $"请至少选择一条记录";
                return rst;
            }
            var model = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_LOCATION>().Where(x => x.CID == list[0].CLOC_ID).First();
            if (model == null)
            {
                rst.Success = false;
                rst.Content = "货位ID在系统不存在";
                return rst;
            }
            try
            {
                string userName = CurrentUserName;
                foreach (var item in list)
                {
                    item.CSTATUS = "DRILL_BIT_BARCODE_STOCK";
                    item.CLOC_ID= list[0].CLOC_ID;
                    item.CDATETIME_MODIFIED = DateTime.Now;
                    item.CUSER_MODIFIED = userName;
                    item.CSTOCK_USER = userName;
                    item.CSTOCK_DATE= DateTime.Now;
                }
                DBProvider.MainDB.Updateable<TBL_WMS_DRILL_BARCODE>(list).UpdateColumns(a => new
                {
                    a.CSTATUS,
                    a.CLOC_ID,
                    a.CSTOCK_DATE,
                    a.CSTOCK_USER,
                    a.CDATETIME_MODIFIED,
                    a.CUSER_MODIFIED
                }).ExecuteCommand();
                rst.Content = "钻咀入库成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "保存失败，原因：" + ex.Message;
                throw;
            }
            return rst;
        }
        /// <summary>
        /// 拆卡数量
        /// </summary>
        /// <param name="barcode"></param>
        /// <param name="qty"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        [HttpGet]
        public FunctionResult SplitBarcode(string barcode, int qty, string remark)
        {
            FunctionResult rst = new FunctionResult();
            var model = DBProvider.MainDB.Queryable<TBL_WMS_DRILL_BARCODE>().Where(x => x.CBARCODE == barcode).First();
            if (model == null)
            {
                rst.Success = false;
                rst.Content = $"条码{barcode}不存在";
                return rst;
            }
            if (qty >= model.CBALANCE_QTY)
            {
                rst.Success = false;
                rst.Content = $"拆分数量不能大于原条码数量";
                return rst;
            }
            if (qty <= 0)
            {
                rst.Success = false;
                rst.Content = $"拆分数量必须大于0";
                return rst;
            }
            try
            {
                Task<List<string>> allBarcode = GetCodeByRule("DRILL_BARCODE", 1);
                List<string> listBarcode = allBarcode.Result;
                string userName = CurrentUserName;
                //新条码
                TBL_WMS_DRILL_BARCODE entity = new TBL_WMS_DRILL_BARCODE();
                entity.CUSER_CREATED = userName;
                entity.CDATETIME_CREATED = DateTime.Now;
                entity.CQTY = qty;
                entity.CBALANCE_QTY = entity.CQTY;//条码剩余数量
                entity.CITEM_ID = model.CITEM_ID;
                entity.CGRIND_NUMBER = model.CGRIND_NUMBER;
                entity.CDIAMETER = model.CDIAMETER;
                entity.CPRODUCTION_DATETIME = model.CPRODUCTION_DATETIME;
                entity.CLOT_NO = model.CLOT_NO;
                entity.CSUPPLIER_LOT = model.CSUPPLIER_LOT;
                entity.CLOC_ID = model.CLOC_ID;
                entity.CSUPPLIER_ID = model.CSUPPLIER_ID;
                entity.CREMARK = model.CREMARK;
                entity.CDRILLLENGTH = model.CDRILLLENGTH;
                entity.CDM_CHECKED = model.CDM_CHECKED;
                entity.CBARCODE = listBarcode[0];
                entity.CSTATUS = model.CSTATUS;
                entity.CSCRAP_DATE = model.CSCRAP_DATE;
                entity.CSCRAP_USER = model.CSCRAP_USER;
                entity.CSTOCK_DATE = model.CSTOCK_DATE;
                entity.CSTOCK_USER = model.CSTOCK_USER;
                DBProvider.MainDB.Insertable<TBL_WMS_DRILL_BARCODE>(entity).ExecuteCommand();

                TBL_WMS_DRILL_CODESTRIPPING model1 = new TBL_WMS_DRILL_CODESTRIPPING();
                model1.COLDBARCODE = model.CBARCODE;
                model1.CNEWBARCODE = entity.CBARCODE;
                model1.CQTY = model.CQTY;
                model1.CUSER_CREATED = userName;
                model1.CREMARK = remark;
                model1.CDATETIME_CREATED = DateTime.Now;
                DBProvider.MainDB.Insertable<TBL_WMS_DRILL_CODESTRIPPING>(model1).ExecuteCommand();

                model.CQTY = model.CQTY - qty;
                model.CBALANCE_QTY = model.CQTY;
                DBProvider.MainDB.Updateable<TBL_WMS_DRILL_BARCODE>(model).UpdateColumns(a => new { a.CQTY, a.CBALANCE_QTY }).ExecuteCommand();
                rst.Content = "拆码成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "保存失败，原因：" + ex.Message;
                throw;
            }
            return rst;
        }
        /// <summary>
        /// 钻咀条码生成
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public FunctionResult SaveDrillBarcode(TBL_WMS_DRILL_BARCODE model)
        {
            FunctionResult rst = new FunctionResult();
            TBL_BD_ITEM bdItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == model.CITEM_ID).First();
            if(bdItem==null)
            {
                rst.Success = false;
                rst.Content = "保存失败，物料ID在系统不存在";
                return rst;
            }
            TBL_BD_SUPPLIER bdSupplier = DBProvider.MainDB.Queryable<TBL_BD_SUPPLIER>().Where(x => x.CID == model.CSUPPLIER_ID).First();
            if (bdItem == null)
            {
                rst.Success = false;
                rst.Content = "保存失败，供应商ID在系统不存在";
                return rst;
            }
            List<TBL_WMS_DRILL_BARCODE> list = new List<TBL_WMS_DRILL_BARCODE>();
            //计算打印条码数量
            int numberCont = Convert.ToInt32(Math.Floor(Convert.ToDouble(model.CPRINT_QTY) / Convert.ToDouble(model.CQTY)));
            double rem = Math.Round(Convert.ToDouble(model.CPRINT_QTY) - numberCont * model.CQTY, 4);
            if (rem > 0)
            {
                numberCont++;//如果有余数，则多生成一个条码
            }
            try
            {
                Task<List<string>> allBarcode = GetCodeByRule("DRILL_BARCODE", numberCont);
                List<string> listBarcode = allBarcode.Result;
                int sumBarcode = listBarcode.Count;
                if (rem > 0)
                {
                    sumBarcode = listBarcode.Count - 1;
                }
                string userName = CurrentUserName;
                for (int i = 0; i < sumBarcode; i++)//循环生成条码
                {
                    TBL_WMS_DRILL_BARCODE entity = new TBL_WMS_DRILL_BARCODE();
                    entity.CUSER_CREATED = userName;
                    entity.CQTY = model.CQTY;
                    entity.CITEM_ID = model.CITEM_ID;
                    entity.CGRIND_NUMBER = model.CGRIND_NUMBER;
                    entity.CDIAMETER = model.CDIAMETER;
                    entity.CPRODUCTION_DATETIME = model.CPRODUCTION_DATETIME;
                    entity.CLOT_NO = model.CLOT_NO;
                    entity.CSUPPLIER_LOT = model.CSUPPLIER_LOT;
                    entity.CLOC_ID = model.CLOC_ID;
                    entity.CSUPPLIER_ID = model.CSUPPLIER_ID;
                    entity.CBALANCE_QTY = entity.CQTY;//条码剩余数量
                    entity.CREMARK = model.CREMARK;
                    entity.CDRILLLENGTH = model.CDRILLLENGTH;
                    entity.CDM_CHECKED = model.CDM_CHECKED;
                    entity.CBARCODE = listBarcode[i];
                    if (model.CLOC_ID == 0)
                    {
                        entity.CSTATUS = "DRILL_BIT_BARCODE_STORAGE";
                    }
                    else
                    {
                        entity.CSTATUS = "DRILL_BIT_BARCODE_STOCK";
                    }
                    entity.CITEM_NO = bdItem.CITEM_NO;
                    entity.CITEM_NAME = bdItem.CITEM_NAME;
                    entity.CSUPPLIER_NAME = bdSupplier.CSUPPLIER_NAME;
                    list.Add(entity);
                }
                if (rem > 0)//判断是否有余数
                {
                    TBL_WMS_DRILL_BARCODE entity = new TBL_WMS_DRILL_BARCODE();
                    entity.CUSER_CREATED = userName;
                    entity.CITEM_ID = model.CITEM_ID;
                    entity.CGRIND_NUMBER = model.CGRIND_NUMBER;
                    entity.CDIAMETER = model.CDIAMETER;
                    entity.CPRODUCTION_DATETIME = model.CPRODUCTION_DATETIME;
                    entity.CLOT_NO = model.CLOT_NO;
                    entity.CSUPPLIER_LOT = model.CSUPPLIER_LOT;
                    entity.CLOC_ID = model.CLOC_ID;
                    entity.CSUPPLIER_ID = model.CSUPPLIER_ID;
                    entity.CREMARK = model.CREMARK;
                    entity.CQTY = Convert.ToInt32(rem);//条码数量
                    entity.CBALANCE_QTY = Convert.ToInt32(rem);//条码剩余数量
                    entity.CBARCODE = listBarcode[listBarcode.Count - 1];
                    entity.CDRILLLENGTH = model.CDRILLLENGTH;
                    entity.CDM_CHECKED = model.CDM_CHECKED;
                    if (model.CLOC_ID == 0)
                    {
                        entity.CSTATUS = "DRILL_BIT_BARCODE_STORAGE";
                    }
                    else
                    {
                        entity.CSTATUS = "DRILL_BIT_BARCODE_STOCK";
                        entity.CSTOCK_USER = userName;
                        entity.CSTOCK_DATE = DateTime.Now;
                    }
                    entity.CITEM_NO = bdItem.CITEM_NO;
                    entity.CITEM_NAME = bdItem.CITEM_NAME;
                    entity.CSUPPLIER_NAME = bdSupplier.CSUPPLIER_NAME;
                    list.Add(entity);
                }
                //拆码时拆入拆码记录表
                if (model.CTYPES == "拆码")
                {
                    TBL_WMS_DRILL_CODESTRIPPING model1 = new TBL_WMS_DRILL_CODESTRIPPING();
                    model1.COLDBARCODE = model.CBARCODE;
                    model1.CNEWBARCODE = list[0].CBARCODE;
                    model1.CQTY = model.CQTY;
                    model1.CUSER_CREATED = userName;
                    DBProvider.MainDB.Insertable<TBL_WMS_DRILL_CODESTRIPPING>(model1).ExecuteCommand();
                }
                if (model.CTYPES == "合码")
                {
                    //合码主表新增
                    TBL_WMS_DRILL_CLOSE model1 = new TBL_WMS_DRILL_CLOSE();
                    model1.CBARCODE = list[0].CBARCODE;
                    model1.CQTY = SUMQTY;
                    model1.CUSER_CREATED = userName;
                    DBProvider.MainDB.Insertable<TBL_WMS_DRILL_CLOSE>(model1).ExecuteCommand();

                    List<TBL_WMS_DRILL_CLOSE_FROM> model2 = new List<TBL_WMS_DRILL_CLOSE_FROM>();
                    //合码从表新增
                    foreach (var item in list2)
                    {
                        TBL_WMS_DRILL_CLOSE_FROM model3 = new TBL_WMS_DRILL_CLOSE_FROM();
                        model3.CCLOSE_ID = model1.CID;
                        model3.CBARCODE = item.CBARCODE;
                        model3.CQTY = item.CQTY;
                        model2.Add(model3);
                    }
                    DBProvider.MainDB.Insertable<TBL_WMS_DRILL_CLOSE_FROM>(model2).ExecuteCommand();
                    //总数归0，清空集合
                    SUMQTY = 0;
                    list2.Clear();
                }
                //插入物料条码信息表
                DBProvider.MainDB.Insertable(list.ToArray()).ExecuteCommand();
                rst.Datas = list;
                rst.Content = "条码生成成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = "保存失败，原因：" + ex.Message;
                throw;
            }
            return rst;
        }
        int SUMQTY = 0;//总数量
        List<TBL_WMS_DRILL_CLOSE_FROM> list2 = new List<TBL_WMS_DRILL_CLOSE_FROM>();
        public async Task<List<string>> GetCodeByRule(string RuleCode, int qty)
        {
            List<string> lists = new List<string>();
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst1 != null && rst1.Data.Datas != null)
                {
                    for (int i = 0; i < qty; i++)
                    {
                        var test2 = rst1.Data.Datas[i];
                        if (test2 != null)
                        {
                            lists.Add(test2.ToString());
                        }
                        else
                        {
                            lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < qty; i++)
                    {
                        lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                    }
                }
            }
            catch (Exception ex)
            {
                for (int i = 0; i < qty; i++)
                {
                    lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                }
            }
            return lists;
        }
    }
}
