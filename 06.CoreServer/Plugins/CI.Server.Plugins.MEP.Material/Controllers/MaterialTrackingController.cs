using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.MEP.Material.Models;
using MathNet.Numerics.Statistics.Mcmc;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using Spire.Doc.Documents;
using SqlSugar;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 物料追溯
    /// </summary>
    [Route("api/mep/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MEP_MATERIAL")]
    public class MaterialTrackingController : BaseRepository<TBL_BD_ITEM>
    {
        public MaterialTrackingController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 扫描物料条码获取数据
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetMaterialBarcodeInfo(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_WMS_ITEM_BARCODE barcode = DBProvider.MainDB.Queryable<TBL_WMS_ITEM_BARCODE>()
                .Where(a => a.CBARCODE == condition)
                .Select(a => new TBL_WMS_ITEM_BARCODE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).First();
                if (barcode == null)
                {
                    rst.Success = false;
                    rst.Content = $"条码{condition}在系统不存在";
                    return rst;
                }
                rst.Content = "条码扫描成功，请点击提交";
                rst.Datas = barcode;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 字符油墨添加记录
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="wcNo"></param>
        /// <param name="type"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBindingDatas(string condition, string wcNo, string type, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND, TBL_QM_MEDICINE_TANK, TBL_SYS_USER>((a, b, c) => new object[]
                { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CUSER_CREATED == c.CUSER_NAME })
                    .Where((a, b, c) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime &&
                    (SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(a.CPO_NO, "") + SqlFunc.IsNull(a.CSERIAL_NO, "") + SqlFunc.IsNull(c.CDISPLAY_NAME, "")).Contains(condition)
                    && (b.CMEDICINE_TANK_NO + SqlFunc.IsNull(b.CMEDICINE_TANK_NAME, "")).Contains(wcNo) && a.CPROOF_TYPE.Contains(type))
                    .OrderBy((a, b, c) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c) => new TBL_MEP_PROOF_BIND
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CMEDICINE_TANK_NO,
                        CWC_NAME = b.CMEDICINE_TANK_NAME,
                        CDISPLAY_NAME = c.CDISPLAY_NAME
                    }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 字符油墨添加记录（药水）
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="wcNo"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="gongxuId"></param>
        /// <param name="status"></param>
        /// <param name="itemNo"></param>
        /// <param name="itemName"></param>
        /// <param name="parentWcNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBindingDatasNew(string condition, string wcNo,  DateTime startTime, DateTime endTime, int pageIndex, int pageSize, long? gongxuId, ProofBindStatus? status,string itemNo,string itemName,string parentWcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var type = "YS";
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_MEP_PROOF_BIND, 
                    TBL_QM_MEDICINE_TANK, 
                    TBL_SYS_USER,
                    TBL_BD_WC, 
                    TBL_SYS_USER, 
                    TBL_BD_WC,
                    TBL_BD_ITEM
                    >((a, b, c,w,u,g,i) => new object[]
                { JoinType.Inner, a.CWC_ID == b.CID,
                    JoinType.Left, a.CUSER_CREATED == c.CUSER_NAME,
                    JoinType.Left, b.CWC_ID == w.CID,
                    JoinType.Left, a.CUSER_AUDITED == u.CUSER_NAME,
                    JoinType.Left, w.CPARENT == g.CID,
                    JoinType.Inner, a.CSERIAL_NO == i.CITEM_NO,
                })
                    .Where((a, b, c) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime &&
                    (SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(a.CPO_NO, "") + SqlFunc.IsNull(a.CSERIAL_NO, "") + SqlFunc.IsNull(c.CDISPLAY_NAME, "")).Contains(condition)
                    && (b.CMEDICINE_TANK_NO + SqlFunc.IsNull(b.CMEDICINE_TANK_NAME, "")).Contains(wcNo) && a.CPROOF_TYPE.Contains(type))
                    .WhereIF(status.HasValue, (a, b, c, w, u, g) => a.CSTATUS_AUDITED == status)
                    .WhereIF(gongxuId.HasValue, (a, b, c, w, u, g) => g.CID == gongxuId)
                    .WhereIF(!string.IsNullOrWhiteSpace(itemNo), (a, b, c, w, u, g,i) => i.CITEM_NO.Contains(itemNo))
                    .WhereIF(!string.IsNullOrWhiteSpace(itemName), (a, b, c, w, u, g, i) => i.CITEM_NAME.Contains(itemName))
                    .WhereIF(!string.IsNullOrWhiteSpace(parentWcNo), (a, b, c, w, u, g, i) => g.CWC_NO== parentWcNo)
                    .OrderBy((a, b, c) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, w, u, g, i) => new TBL_MEP_PROOF_BIND
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CMEDICINE_TANK_NO,
                        CWC_NAME = b.CMEDICINE_TANK_NAME,
                        CDISPLAY_NAME = c.CDISPLAY_NAME,
                        CITEM_NO=i.CITEM_NO,
                        CITEM_NAME=i.CITEM_NAME,
                        CITEM_SPEC=i.CITEM_SPEC,
                        CUSER_AUDITED_NAME=u.CDISPLAY_NAME,
                        GONGXU=g.CWC_NAME
                    }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                foreach (var item in datas)
                {
                    if (!string.IsNullOrWhiteSpace(item.GONGXU))
                    {
                        item.GONGXU = item.GONGXU.Replace("车间", "");
                    }
                }
                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 字符油墨添加记录导出（药水）
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBindingImports(string ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<long> cidList = new List<long>();
                if (!string.IsNullOrWhiteSpace(ids))
                {
                    var idList = ids.Split(',').ToList();
                    foreach (var item in idList)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                        {
                            cidList.Add(Convert.ToInt64(item));
                        }
                    }
                }
                var type = "YS";
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND, TBL_QM_MEDICINE_TANK, TBL_SYS_USER, TBL_BD_WC, TBL_SYS_USER, TBL_BD_WC, TBL_BD_ITEM>((a, b, c, w, u, g, i) => new object[]
                { JoinType.Inner, a.CWC_ID == b.CID,
                    JoinType.Left, a.CUSER_CREATED == c.CUSER_NAME,
                    JoinType.Left, b.CWC_ID == w.CID,
                    JoinType.Left, a.CUSER_AUDITED == u.CUSER_NAME,
                    JoinType.Left, w.CPARENT == g.CID,
                    JoinType.Inner, a.CSERIAL_NO == i.CITEM_NO,
                })
                    .Where((a, b, c) => a.CPROOF_TYPE.Contains(type))
                    .Where((a, b, c) => cidList.Contains(a.CID))
                    .OrderBy((a, b, c) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, w, u, g, i) => new TBL_MEP_PROOF_BIND
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CMEDICINE_TANK_NO,
                        CWC_NAME = b.CMEDICINE_TANK_NAME,
                        CDISPLAY_NAME = c.CDISPLAY_NAME,
                        CITEM_NO = i.CITEM_NO,
                        CITEM_NAME = i.CITEM_NAME,
                        CITEM_SPEC = i.CITEM_SPEC,
                        CUSER_AUDITED_NAME = u.CDISPLAY_NAME,
                        GONGXU = g.CWC_NAME
                    }).ToListAsync();
                foreach (var item in datas)
                {
                    if (!string.IsNullOrWhiteSpace(item.GONGXU))
                    {
                        item.GONGXU = item.GONGXU.Replace("车间", "");
                    }
                }
                rst.Datas = datas;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 物料追溯记录
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="type"></param>
        /// <param name="processId"></param>
        /// <param name="wcNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetTrackingDatas(string condition, string type, long processId, string wcNo, string itemNo, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<
                    VW_MEP_PROOF_RECORD, 
                    TBL_SYS_USER>((a,b)=>new object[]
                {
                    JoinType.Left,a.CUSER_CREATED==b.CUSER_NAME,
                })
                    .Where(a => (SqlFunc.IsNull(a.CWO, "") + SqlFunc.IsNull(a.CITEM_NO, "") + SqlFunc.IsNull(a.CACTUAL_CODE, "") + SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(a.CDISPLAY_NAME, "")).Contains(condition)
                    && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime)
                    .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(wcNo != "", a => (a.CWC_NO + SqlFunc.IsNull(a.CWC_NAME, "")).Contains(wcNo))
                    .WhereIF(itemNo != "", a => a.CITEM_NO.Contains(itemNo))
                    .WhereIF(type != "", a => a.CPROOF_TYPE == type)
                    .Where(a => a.CPROOF_TYPE != "YM")
                    .OrderBy(a => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a,b)=> new VW_MEP_PROOF_RECORD
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        USER_NAME=b.CDISPLAY_NAME
                    }).ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                foreach (var item in datas)
                {
                    switch (item.CPROOF_TYPE)
                    {
                        case "GM":
                            item.CPROOF_TYPE_NAME = "干膜";
                            break;
                        case "YM":
                            item.CPROOF_TYPE_NAME = "油墨";
                            break;
                        case "YS":
                            item.CPROOF_TYPE_NAME = "药水";
                            break;
                        default:
                            item.CPROOF_TYPE_NAME = item.CPROOF_TYPE;
                            break;
                    }
                }

                rst.Datas = datas;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 板材、PP物料防错提交
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic SaveBcMaterial(List<TBL_MEP_PROOF_RECORD> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "数据为空，保存失败";
                    return rst;
                }
                List<TBL_MEP_PROOF_RECORD> addList = new List<TBL_MEP_PROOF_RECORD>();
                foreach (var item in list)
                {
                    List<TBL_BD_ITEM_BOM> bom = DBProvider.MainDB.Queryable<TBL_BD_ITEM_BOM>().Where(x => x.CITEM_ID == item.CITEM_ID).ToList();
                    if (bom == null || bom.Count == 0)
                    {
                        rst.Success = false;
                        rst.Content = $"产品型号{item.CITEM_NO}还未维护BOM信息";
                        return rst;
                    }
                    TBL_WMS_ITEM_BARCODE barcode = DBProvider.MainDB.Queryable<TBL_WMS_ITEM_BARCODE>()
                    .Where(a => a.CBARCODE == item.CBARCODE)
                    .Select(a => new TBL_WMS_ITEM_BARCODE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                    }).First();
                    if (barcode == null)
                    {
                        rst.Success = false;
                        rst.Content = $"条码{item.CBARCODE}在系统不存在";
                        return rst;
                    }
                    TBL_BD_ITEM material = DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .Where(a => a.CID == barcode.CITEM_ID).First();
                    if (material == null)
                    {
                        rst.Success = false;
                        rst.Content = $"条码{item.CBARCODE}在对应物料信息不存在";
                        return rst;
                    }
                    bom = bom.Where(a => a.CCHILD_ID == material.CID).ToList();
                    if (bom == null || bom.Count == 0)
                    {
                        rst.Success = false;
                        rst.Content = $"产品型号{item.CITEM_NO}和物料清单中物料不匹配";
                        return rst;
                    }
                    TBL_MEP_PROOF_RECORD data = new TBL_MEP_PROOF_RECORD();
                    data.CRESULT = "OK";
                    data.CPROOF_TYPE = item.CPROOF_TYPE;
                    data.CPROCESS_ID = bom[0].CPORCESS_ID;
                    data.CITEM_ID = item.CITEM_ID;
                    data.CITEM_NO = item.CITEM_NO;
                    data.CWO = item.CWO;
                    data.CBARCODE = item.CBARCODE;
                    data.CSERIAL_NO = barcode.CSUPPLIER_LOT_NO;//供应商批次
                    TBL_BD_SUPPLIER supplier = DBProvider.MainDB.Queryable<TBL_BD_SUPPLIER>()
                    .Where(a => a.CID == barcode.CSUPPLIER_ID).First();
                    if (supplier != null)
                    {
                        data.CVENDOR_NO = supplier.CSUPPLIER_NO;//供应商编码
                    }
                    if (barcode.CPRODUCTION_DATETIME != null)
                    {
                        data.CPRODUCT_DATE = barcode.CPRODUCTION_DATETIME.ToString();//生产日期
                    }
                    data.CACTUAL_CODE = material.CITEM_NO;//物料编码
                    if (string.IsNullOrEmpty(item.CUSER_CREATED) || item.CUSER_CREATED == "SYS")
                    {
                        data.CUSER_CREATED = base.CurrentUserName;
                    }
                    else
                    {
                        data.CUSER_CREATED = item.CUSER_CREATED;
                    }
                    data.CDATETIME_CREATED = DateTime.Now;
                    addList.Add(data);
                }
                var result = DBProvider.MainDB.Insertable<TBL_MEP_PROOF_RECORD>(addList).ExecuteCommand();
                rst.Success = true;
                rst.Content = "保存成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 油墨、干膜物料绑定
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic SaveYmMaterial(TBL_MEP_PROOF_BIND model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model == null || string.IsNullOrEmpty(model.CBARCODE))
                {
                    rst.Success = false;
                    rst.Content = "物料条码不能为空";
                    return rst;
                }
                TBL_WMS_ITEM_BARCODE barcode = DBProvider.MainDB.Queryable<TBL_WMS_ITEM_BARCODE>()
                .Where(a => a.CBARCODE == model.CBARCODE)
                .Select(a => new TBL_WMS_ITEM_BARCODE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                }).First();
                if (barcode == null)
                {
                    rst.Success = false;
                    rst.Content = $"条码{model.CBARCODE}在系统不存在";
                    return rst;
                }
                TBL_BD_ITEM material = DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                .Where(a => a.CID == barcode.CITEM_ID).First();
                if (material == null)
                {
                    rst.Success = false;
                    rst.Content = $"条码{model.CBARCODE}在对应物料信息不存在";
                    return rst;
                }
                TBL_BD_WC wc = DBProvider.MainDB.Queryable<TBL_BD_WC>()
                .Where(a => a.CID == model.CWC_ID).First();
                if (wc == null)
                {
                    rst.Success = false;
                    rst.Content = $"设备ID在系统不存在";
                    return rst;
                }
                model.CID = YitIdHelper.NextId();
                if (string.IsNullOrEmpty(model.CUSER_CREATED) || model.CUSER_CREATED == "SYS")
                {
                    model.CUSER_CREATED = base.CurrentUserName;
                }
                else
                {
                    model.CUSER_CREATED = model.CUSER_CREATED;
                }
                model.CDATETIME_CREATED = DateTime.Now;
                model.CACTUAL_CODE = material.CITEM_NO;//物料编码
                model.CSERIAL_NO = barcode.CSUPPLIER_LOT_NO;//供应商批次
                TBL_BD_SUPPLIER supplier = DBProvider.MainDB.Queryable<TBL_BD_SUPPLIER>()
                .Where(a => a.CID == barcode.CSUPPLIER_ID).First();
                if (supplier != null)
                {
                    model.CVENDOR_NO = supplier.CSUPPLIER_NO;//供应商编码
                }
                var result = DBProvider.MainDB.Insertable<TBL_MEP_PROOF_BIND>(model).ExecuteCommand();
                rst.Success = true;
                rst.Content = "保存成功";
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
