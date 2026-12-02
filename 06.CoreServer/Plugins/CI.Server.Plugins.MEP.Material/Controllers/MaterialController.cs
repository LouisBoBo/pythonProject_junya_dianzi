using CI.Server.Infrastructure;
using CI.Server.Plugins.MEP.Material.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Spire.Doc.Documents;
using SqlSugar;
using System.Data;
using System.Threading.Tasks;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 物料信息追溯
    /// </summary>
    [Route("api/mep/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MEP_MATERIAL")]
    public class MaterialController : BaseRepository<TBL_MEP_PROOF_RECORD>
    {
        public MaterialController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取实际物料绑定历史数据
        /// </summary>
        /// <param name="condition">关键字</param>
        /// <param name="type">物料类型</param>
        /// <param name="processNo">工序编码</param>
        /// <param name="wcNo">设备编码</param>
        /// <param name="itemNo">产品型号</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">分页</param>
        /// <param name="pageSize">分页大小</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, string type, string processNo, string wcNo, string itemNo, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> counts = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_MEP_PROOF_RECORD, TBL_MO, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, TBL_SYS_USER>((a, b, c, d, e, f) => new object[] { JoinType.Inner, a.CWO == b.CORDER_NO || a.CWO == b.CMO_LOT, JoinType.Left, a.CPROCESS_ID == c.CID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, a.CITEM_ID == e.CID, JoinType.Left, a.CUSER_CREATED == f.CUSER_NAME })
                    .Where((a, b, c, d, e, f) => (SqlFunc.IsNull(a.CWO, "") + SqlFunc.IsNull(a.CACTUAL_CODE, "") + SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(b.CMO_LOT, "") + SqlFunc.IsNull(f.CDISPLAY_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime && c.CPROCESS_NO.Contains(processNo) && SqlFunc.IsNull(d.CWC_NO, "").Contains(wcNo) && e.CITEM_NO.Contains(itemNo) && a.CPROOF_TYPE.Contains(type))
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f) => new TBL_MEP_PROOF_RECORD
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPROCESS_NO = c.CPROCESS_NO,
                        CPROCESS_NAME = c.CPROCESS_NAME,
                        CWC_NO = d.CWC_NO,
                        CWC_NAME = d.CWC_NAME,
                        CITEM_NO = e.CITEM_NO,
                        CDISPLAY_NAME = f.CDISPLAY_NAME
                    }).ToOffsetPageAsync(pageIndex, pageSize, counts);
                rst.Success = true;
                rst.TotalRows = counts;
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
        /// 获取实际物料绑定历史数据
        /// </summary>
        /// <param name="condition">关键字</param>
        /// <param name="type">物料类型</param>
        /// <param name="processNo">工序编码</param>
        /// <param name="wcNo">设备编码</param>
        /// <param name="itemNo">产品型号</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">分页</param>
        /// <param name="pageSize">分页大小</param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetAll_Customer(string condition, string type, string processNo, string wcNo, string itemNo, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int counts = 0;
                var datas = DBProvider.MainDB.Queryable<TBL_MEP_PROOF_RECORD, TBL_MO, TBL_BD_PROCESS, TBL_BD_WC, TBL_BD_ITEM, TBL_SYS_USER, VW_BOM_ProductInfo>((a, b, c, d, e, f, g) => new object[] { JoinType.Inner, a.CWO == b.CORDER_NO, JoinType.Left, a.CPROCESS_ID == c.CID, JoinType.Left, a.CWC_ID == d.CID, JoinType.Left, a.CITEM_ID == e.CID, JoinType.Left, a.CUSER_CREATED == f.CUSER_NAME, JoinType.Left, e.CITEM_NO == g.MProductID && c.CPROCESS_NO == g.ProcessID })
                    .Where((a, b, c, d, e, f, g) => (SqlFunc.IsNull(a.CWO, "") + SqlFunc.IsNull(a.CACTUAL_CODE, "") + SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(b.CMO_LOT, "") + SqlFunc.IsNull(f.CDISPLAY_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime && SqlFunc.IsNull(c.CPROCESS_NO, "").Contains(processNo) && d.CWC_NO.Contains(wcNo) && e.CITEM_NO.Contains(itemNo) && a.CPROOF_TYPE.Contains(type))
                    .OrderBy((a, b, c, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g) => new TBL_MEP_PROOF_RECORD
                    {
                        CWO = a.CWO,
                        CBARCODE = a.CBARCODE,
                        CPROOF_TYPE = a.CPROOF_TYPE,
                        CDATETIME_CREATED = a.CDATETIME_CREATED,
                        CACTUAL_CODE = SqlFunc.IsNull(g.MaterialNo, a.CACTUAL_CODE),
                        CPROCESS_NO = c.CPROCESS_NO,
                        CPROCESS_NAME = c.CPROCESS_NAME,
                        CWC_NO = d.CWC_NO,
                        CWC_NAME = d.CWC_NAME,
                        CITEM_NO = e.CITEM_NO,
                        CDISPLAY_NAME = f.CDISPLAY_NAME
                    }).Distinct().ToPageList(pageIndex, pageSize, ref counts);
                rst.Success = true;
                rst.TotalRows = counts;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        public class RETURN_DATA
        {
            public long? CITEM_ID { get; set; }
            public string CITEM_NO { get; set; }
            public string CBOM_NO { get; set; }
            public string CACTUAL_NO { get; set; }
            public string CPO { get; set; }
            public string CSERIAL_NO { get; set; }
            public string CIS_SUCCESS { get; set; }
        }

        public class RETURN_DATA1
        {
            public string wo { get; set; }
            public string content { get; set; }
            public string CIS_SUCCESS { get; set; }
        }

        /// <summary>
        /// 根据工单获取BOM信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="type"></param>
        /// <param name="barcode"></param>
        /// <param name="userno"></param>
        /// <param name="CWC_NO"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic CheckMaterial(string orderNo, string type, string barcode,string userno,string CWC_NO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p0 = new SugarParameter("@userName", userno);
                var p1 = new SugarParameter("@orderNo", orderNo);
                var p2 = new SugarParameter("@type", type);
                var p3 = new SugarParameter("@barcode", barcode);
                var p4 = new SugarParameter("@msg", "", true);
                var p5 = new SugarParameter("@devNo",CWC_NO);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_MEP_MATERIAL_CHECK", p0, p1, p2, p3, p4, p5);
                if (p4.Value != DBNull.Value)
                {
                    rst.Content = p4.Value.ToString();
                    rst.Success = false;
                    return rst;
                }
                rst.Datas = datas;
                rst.Success = true;
                rst.Content = "";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// PP和板材防错接口
        /// </summary>
        /// <param name="obj">类型，表明现在是板材还是PP，只有两个值：BC和PP</param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddRecord(Submit_Bc_PP_Data obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p0 = new SugarParameter("@userName", obj.userno);
                var p1 = new SugarParameter("@orderNo", obj.wo);
                var p2 = new SugarParameter("@type", obj.type);
                var p3 = new SugarParameter("@barcode", obj.barcode);
                var p4 = new SugarParameter("@msg", "", true);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_MEP_MATERIAL_SAVE", p0, p1, p2, p3, p4);

                if (p4.Value != DBNull.Value)
                {
                    rst.Content = p4.Value.ToString();
                    rst.Success = false;
                    return rst;
                }
                rst.Datas = datas;
                rst.Success = true;
                rst.Content = "绑定物料成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        ///// <summary>
        ///// 油墨和干膜绑定设备
        ///// </summary>
        ///// <param name="obj"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public dynamic AddMaterialBinding(Submit_Data obj)
        //{
        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {
        //        var p0 = new SugarParameter("@userName", obj.userno);
        //        var p1 = new SugarParameter("@wcNo", obj.wcNo);
        //        var p2 = new SugarParameter("@location", obj.location);
        //        var p3 = new SugarParameter("@type", obj.type);
        //        var p4 = new SugarParameter("@barcode", obj.barcode);
        //        var p5 = new SugarParameter("@msg", "", true);
        //        var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_MEP_MATERIAL_BING", p0, p1, p2, p3, p4, p5);
        //        if (p5.Value != DBNull.Value)
        //        {
        //            rst.Content = p5.Value.ToString();
        //            rst.Success = false;
        //            return rst;
        //        }
        //        rst.Datas = datas;
        //        rst.Success = true;
        //        rst.Content = "添加物料成功！";
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message;
        //    }
        //    return rst;
        //}

        /// <summary>
        /// 油墨和干膜绑定设备(新)
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddMaterialBindingNew(Submit_Data obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p0 = new SugarParameter("@userName", obj.userno);
                var p1 = new SugarParameter("@wcNo", obj.wcNo);
                var p2 = new SugarParameter("@location", obj.location);
                var p3 = new SugarParameter("@type", obj.type);
                var p4 = new SugarParameter("@barcode", obj.barcode);
                var p5 = new SugarParameter("@msg", "", true);
                var p6 = new SugarParameter("@unit", obj.unit);
                var p7 = new SugarParameter("@qty", obj.qty);
                
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_MEP_MATERIAL_BING_New", p0, p1, p2, p3, p4, p5, p6, p7);
                if (p5.Value != DBNull.Value)
                {
                    rst.Content = p5.Value.ToString();
                    rst.Success = false;
                    return rst;
                }
                rst.Datas = datas;
                rst.Success = true;
                rst.Content = "添加物料成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 油墨绑定历史记录查询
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
        public dynamic GetBindingDatas(string condition, string wcNo, string type, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int counts = 0;
                endTime = endTime.AddDays(1);
                var datas = DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND, TBL_BD_WC, TBL_SYS_USER>((a, b, c) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CUSER_CREATED == c.CUSER_NAME })
                    .Where((a, b, c) => a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime && (SqlFunc.IsNull(a.CBARCODE, "") + SqlFunc.IsNull(a.CPO_NO, "") + SqlFunc.IsNull(a.CSERIAL_NO, "") + SqlFunc.IsNull(c.CDISPLAY_NAME, "")).Contains(condition)
                    && a.CPROOF_TYPE.Contains(type))
                    .WhereIF(wcNo != "", (a, b, c) => b.CWC_NO.Contains(wcNo))
                    .OrderBy((a, b, c) => a.CDATETIME_CREATED, OrderByType.Asc)
                    .Select((a, b, c) => new TBL_MEP_PROOF_BIND
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,
                        CDISPLAY_NAME = c.CDISPLAY_NAME
                    }).ToPageList(pageIndex, pageSize, ref counts);
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = counts;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 油墨添加列表审核接口
        /// </summary>
        /// <param name="list">记录列表</param>
        [HttpPost]
        public async Task<FunctionResult> SaveProofBindAudit(List<TBL_MEP_PROOF_BIND> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = "请先勾选需要审核的记录";
                    rst.Success = false;
                    return rst;
                }
                int okCount = 0;
                int ngCount = 0;
                string msg = "";


                if (string.IsNullOrEmpty(CurrentUserName) || CurrentUserName == "undefined")
                {
                    rst.Content = "请先登录";
                    rst.Success = false;
                    return rst;
                }
                foreach (var obj in list)
                {
                    TBL_MEP_PROOF_BIND model = await DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND>().Where(a => a.CID == obj.CID).FirstAsync();
                    if (model == null)
                    {
                        msg = "检验记录数据查询失败";
                        ngCount++;
                        continue;
                    }

                    if (obj.CSTATUS_AUDITED!= ProofBindStatus.审核通过 && obj.CSTATUS_AUDITED != ProofBindStatus.审核不通过)
                    {
                        msg = $"物料{model.CACTUAL_CODE}无效的审核状态：{obj.CSTATUS_AUDITED}";
                        ngCount++;
                        continue;
                    }

                    if (model.CSTATUS_AUDITED !=0)
                    {
                        msg = $"物料{model.CACTUAL_CODE}已审核，不需要重新审核";
                        ngCount++;
                        continue;
                    }
                    string user = CurrentUserName;
                    DateTime dt = DateTime.Now;
                    model.CUSER_AUDITED = user;
                    model.CDATETIME_AUDITED = dt;
                    model.CSTATUS_AUDITED = obj.CSTATUS_AUDITED;
                    model.CREMARKS_AUDITED = obj.CREMARKS_AUDITED;
                    int intT = await DBProvider.MainDB.Updateable(model).ExecuteCommandAsync();
                    if (intT != 1)
                    {
                        msg = $"物料{model.CACTUAL_CODE}审核失败";
                        ngCount++;
                        continue;
                    }
                    okCount++;
                }
                rst.Content = $"{okCount.ToString()}条记录审核成功，{ngCount.ToString()}条记录审核失败({msg})";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 油墨干膜验证
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic CheckEqupmentMaterial(EqupmentMaterial obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (true)
                {
                    rst.Success = true;
                    return rst;
                }
                List<RETURN_DATA1> list = new List<RETURN_DATA1>();
                var Wc = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == obj.wcNo).First();
                if (Wc == null)
                {
                    rst.Success = false;
                    rst.Content = "系统找不到此设备！";
                    return rst;
                }
                var material = DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND>().Where(x => x.CWC_ID == Wc.CID).OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc).First();
                if (material == null)
                {
                    rst.Success = true;
                    rst.Content = "该设备没有绑定物料,不需要做验证！";
                    return rst;
                }
                var Process = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == Convert.ToInt64(obj.processNo)).First();
                if (Process == null)
                {
                    rst.Success = false;
                    rst.Content = "系统找不到此工序！";
                    return rst;
                }

                foreach (var wo in obj.wos)
                {
                    var mo = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == wo || x.CMO_LOT == wo).First();
                    if (mo == null)
                    {
                        rst.Success = false;
                        rst.Content = "系统找不到此工单" + wo;
                        return rst;
                    }
                    var Item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == mo.CITEM_ID).First();
                    if (Item == null)
                    {
                        rst.Success = false;
                        rst.Content = "工单" + wo + "未关联产品型号，请联系IT处理数据！";
                        return rst;
                    }
                    //var Process1 = DBProvider.MainDB.Queryable<VW_BOM_ProductInfo>().Where(x => x.ProcessID == Process.CPROCESS_NO).Select(x => x.ProcessID).First();
                    //if (Process1 == null)
                    //{
                    //    rst.Success = true;
                    //    rst.Content = "这个工序没有需要验证的物料";
                    //    return rst;
                    //}
                    //var record1 = DBProvider.MainDB.Queryable<TBL_MEP_PROOF_RECORD>().Where(x => x.CWO == wo && x.CPROCESS_ID == Process.CID).ToList();
                    //if (record1.Count > 0)
                    //{
                    //    continue;
                    //}

                    //var bom = DBProvider.MainDB.Queryable<VW_BOM_ProductInfo>().Where(x => x.ProductId == Item.CITEM_NO && x.ProcessID == Process.CPROCESS_NO && x.MaterialNo == material.CACTUAL_CODE).First();
                    //if (bom == null)
                    //{
                    //    RETURN_DATA1 data = new RETURN_DATA1();
                    //    data.CIS_SUCCESS = "false";
                    //    data.wo = wo;
                    //    data.content = "当前设备绑定物料和此工单的BOM物料不一致,请检查物料是否用对！";
                    //    list.Add(data);
                    //    continue;
                    //}

                    TBL_MEP_PROOF_RECORD record = new TBL_MEP_PROOF_RECORD();
                    record.CWO = wo;
                    record.CACTUAL_CODE = material.CACTUAL_CODE;
                    record.CBARCODE = material.CBARCODE;
                    record.CITEM_ID = Item.CID;
                    record.CPO_NO = material.CPO_NO;
                    record.CPROCESS_ID = Process.CID;
                    record.CPROOF_TYPE = material.CPROOF_TYPE;
                    record.CSERIAL_NO = material.CSERIAL_NO;
                    record.CWC_ID = material.CWC_ID;
                    record.CRESULT = "OK";
                    record.CUSER_CREATED = CurrentUserName;
                    record.CUSER_MODIFIED = CurrentUserName;
                    var result = DBProvider.MainDB.Insertable<TBL_MEP_PROOF_RECORD>(record).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "添加工单和物料绑定数据失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                if (list.Count > 0)
                {
                    rst.Datas = list;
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
        /// 油墨干膜绑定
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddEqupmentMaterial(EqupmentMaterial obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var Wc = DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CWC_NO == obj.wcNo).First();
                if (Wc == null)
                {
                    rst.Success = false;
                    rst.Content = "系统找不到此设备！";
                    return rst;
                }
                var Process = DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CPROCESS_NO == obj.processNo).First();
                if (Process == null)
                {
                    rst.Success = false;
                    rst.Content = "系统找不到此工序！";
                    return rst;
                }


                var material = DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND>().Where(x => x.CWC_ID == Wc.CID).OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc).First();
                List<TBL_MEP_PROOF_RECORD> list = new List<TBL_MEP_PROOF_RECORD>();
                foreach (var wo in obj.wos)
                {
                    var mo = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == wo || x.CMO_LOT == wo).First();
                    if (mo == null)
                    {
                        rst.Success = false;
                        rst.Content = "系统找不到此工单！";
                        return rst;
                    }
                    var Item = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == mo.CITEM_ID).First();
                    if (Item == null)
                    {
                        rst.Success = false;
                        rst.Content = "工单未关联产品型号，请联系IT处理数据！";
                        return rst;
                    }
                    TBL_MEP_PROOF_RECORD record = new TBL_MEP_PROOF_RECORD();
                    record.CWO = wo;
                    record.CACTUAL_CODE = material.CACTUAL_CODE;
                    record.CBARCODE = material.CBARCODE;
                    record.CITEM_ID = Item.CID;
                    record.CPO_NO = material.CPO_NO;
                    record.CPROCESS_ID = Process.CID;
                    record.CPROOF_TYPE = material.CPROOF_TYPE;
                    record.CSERIAL_NO = material.CSERIAL_NO;
                    record.CWC_ID = material.CWC_ID;
                    record.CRESULT = "NG";
                    record.CUSER_CREATED = CurrentUserName;
                    record.CUSER_MODIFIED = CurrentUserName;
                    list.Add(record);
                }
                if (list.Count > 0)
                {
                    var result = DBProvider.MainDB.Insertable<TBL_MEP_PROOF_RECORD>(list).ExecuteCommand();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "添加工单和物料绑定数据失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 物料防错工序下拉框数据源，这边直接查询BOM里的数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetProcessDatas()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable("select CPROCESS_NO,CPROCESS_NAME from TBL_BD_PROCESS where CPROCESS_NO in (select ProcessId from [dbo].[VW_BOM_ProductInfo] group by ProcessId)");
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
        /// 物料防错设备下拉框数据源
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWcLikeData(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_BD_WC>()
                .Where(a => (a.CWC_NO + a.CWC_NAME).Contains(condition))
                .OrderBy(a => a.CWC_NO, SqlSugar.OrderByType.Asc)
                .Select(a => new
                {
                    a.CWC_NO,
                    a.CWC_NAME,
                    a.CID
                }).Take(number).ToList();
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
        /// 查找最近绑定的油墨信息
        /// </summary>
        /// <param name="wcNo"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetBindingCWCData(string wcNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_MEP_PROOF_BIND, TBL_BD_WC, TBL_SYS_USER>((a, b, c) => new object[] 
                { 
                    JoinType.Inner, a.CWC_ID == b.CID, 
                    JoinType.Left, a.CUSER_CREATED == c.CUSER_NAME 
                })
                    .Where((a, b, c) => b.CWC_NO==wcNo)
                    .OrderBy((a, b, c) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c) => new TBL_MEP_PROOF_BIND
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = b.CWC_NAME,
                        CBARCODE=a.CBARCODE,
                        CDISPLAY_NAME = c.CDISPLAY_NAME
                    }).First();
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 解析条码
        /// </summary>
        /// <param name="barCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        BarcodeParse parseMaterBarcodeNew(string barCode)
        {
            if (string.IsNullOrEmpty(barCode))
            {
                throw new Exception("物料条码为空");
            }

            BarcodeParse parse = new BarcodeParse();
            parse.isParseSuccess = true;
            //太阳
            if (barCode.StartsWith("TAIYO") || barCode.StartsWith("taiyo"))
            {
                //TAIYO,PSR-4000 G23K,,20022818,20200228,20200826,0.7kg,07831
                string[] Sunarr = barCode.Split(',');
                parse.VendorDelBatchno = Sunarr[3].ToUpper();
                ; //批号
                parse.ProductDate = Sunarr[4].Substring(0, 4) + "-" + Sunarr[4].Substring(4, 2) + "-" +
                                    Sunarr[4].Substring(6, 2); //生产日期
                parse.count = Sunarr[6]; //数量
            }
            //炎墨
            else if (barCode.StartsWith("CR") || barCode.StartsWith("cr"))
            {
                //CR:BLACK;MD:SR-500 MKE;LT:3C200224F1-003;PD:20200224;ED:20201123;HF;0151 前端传过来时;会改成#   ---以前的
                //CR:BLACK;MD:SR-500 MKE;LT:3C200224F1-003;PD:20200224;ED:20201123;HF;0151 前端传过来时;会改成"."  --现在的
                string[] YMarr = barCode.Split('.');
                parse.VendorDelBatchno = YMarr[1].Substring(YMarr[1].Length - 3, 3) + " " +
                                         YMarr[2].Substring(3, 10).ToUpper(); //批号
                parse.ProductDate = YMarr[3].Substring(3, 4) + "-" + YMarr[3].Substring(7, 2) + "-" +
                                    YMarr[3].Substring(9, 2); //生产日期
            }
            //超声
            else if (barCode.StartsWith("Huntsman") || barCode.StartsWith("huntsman"))
            {
                //Huntsman,HARDENER 77/7180,HF no,0.52,AQJ00426GF,01/2021
                string[] CSarr = barCode.Split(',');
                parse.count = CSarr[3]; //数量
                parse.VendorDelBatchno = CSarr[4].ToUpper(); //批号
            }
            //广信
            else if (barCode.StartsWith("MZPOM") || barCode.StartsWith("mzpom"))
            {
                //if (barCode.Contains('#')) //超声2 2020-08-04
                if (barCode.Contains('.'))
                {
                    string[] CSarr = barCode.Split('.');
                    parse.pono = CSarr[0];
                    parse.ProductDate = CSarr[2];
                    parse.MaterialNo = CSarr[1];
                    parse.VendorDelBatchno = CSarr[3];
                    parse.count = CSarr[4];
                }
                else if (barCode.Contains(','))
                {
                    //MZPOM12001100036,200102,W0008,N10410142,191
                    string[] GXarr = barCode.Split(',');
                    parse.ProductDate = "20" + GXarr[1].Substring(0, 2) + "-" + GXarr[1].Substring(2, 2) + "-" +
                                        GXarr[1].Substring(4, 2); //生产日期
                    parse.pono = GXarr[0]; //PO单号
                    parse.ProcessCode = GXarr[2]; //;流程号
                    parse.MaterialNo = GXarr[3]; //物料编码
                    parse.VendorDelBatchno = GXarr[4].ToUpper(); //供应商批次号,不完整
                }
            }
            //日立
            else if (barCode.StartsWith("BM") || barCode.StartsWith("bm"))
            {
                //BM|DGHITACHI||20200313|9304834-12-108|001|003771
                string[] RLarr = barCode.Split('|');
                parse.ProductDate = RLarr[3].Substring(0, 4) + "-" + RLarr[3].Substring(4, 2) + "-" +
                                    RLarr[3].Substring(6, 2); //生产日期
                parse.VendorDelBatchno = RLarr[4].ToUpper(); //供应商批号
                parse.ProcessCode = RLarr[5];
            }
            //鸿瑞
            else if (barCode.StartsWith("HR") || barCode.StartsWith("hr") || barCode.StartsWith("HD") ||
                     barCode.StartsWith("hd"))
            {
                //HR-614024.000663WH2020031220200612P20128-200870-118020791
                string strDate = barCode.Split('-')[1].Split('.')[1];
                parse.ProductDate = strDate.Substring(8, 4) + "-" + strDate.Substring(12, 2) + "-" +
                                    strDate.Substring(14, 2); //生产日期
                parse.VendorDelBatchno = strDate.Substring(24, strDate.Length - 24).ToUpper(); //批号
            }
            else if (barCode.Contains("退_"))
            {
                parse.cVouchCode = barCode.Replace("退_", "");
            }
            //殷田
            else if (barCode.EndsWith("4588"))
            {
                //93Z1B - 140421DJ0011021000202001101202003009202009058,S4588
                parse.VendorDelBatchno = barCode.Split('-')[0].ToUpper(); //批号
                string dateContent = barCode.Split('-')[1];
                parse.ProductDate = dateContent.Substring(27, 4) + "-" + dateContent.Substring(31, 2) + "-" +
                                    dateContent.Substring(33, 2); //生产日期
            }

            //台湾南亚
            else if ((barCode.StartsWith("NY") || barCode.StartsWith("ny")) && barCode.Contains(","))
            {
                //NY,NPG-151,11,0118055A,,0040,1245x1092,15,SH,20200118,2
                string[] TWNYarr = barCode.Split(',');
                parse.VendorDelBatchno = TWNYarr[3].ToUpper(); //批号
                parse.ProductDate = TWNYarr[9].Substring(0, 4) + "-" + TWNYarr[9].Substring(4, 2) + "-" +
                                    TWNYarr[9].Substring(6, 2); //生产日期
            }
            //相摸(松下)
            else if (barCode.Contains("*"))
            {
                //R5725--JN9DJNR2R2005,34905236H1,10,0002067728,881082 前端传过来时--会改成*

                string[] panasonicArr = barCode.Split('*');
                parse.VendorDelBatchno = panasonicArr[1].Split(',')[1].ToUpper(); //供应商批号
            }
            //长兴
            else if (barCode.Contains(","))
            {
                //0001,0,INCH,0,LIP640F,24,675,00205C,T235,3,1,CC,e
                string[] CXarr = barCode.Split(',');
                parse.VendorDelBatchno = CXarr[7].ToUpper(); //批号
            }

            //台燿
            //else if (barCode.Contains("#"))
            else if (barCode.Contains("."))
            {
                //L862H004011M802A13;190921G3;20;;LB=L001;; 前端传过来时;会改成 #    --以前的
                //L862H004011M802A13;190921G3;20;;LB=L001;; 前端传过来时;会改成 "."  --现在的
                string[] TYarr = barCode.Split('#');
                parse.VendorDelBatchno = TYarr[1].ToUpper(); //供应商批号
                parse.ProductDate = "20" + TYarr[1].Substring(0, 2) + "-" + TYarr[1].Substring(2, 2) + "-" +
                                    TYarr[1].Substring(4, 2); //生产日期
            }

            //生益
            else if (barCode.Contains(" "))
            {
                //5ENQ1100LA11NN439A 300 L203221019
                string[] SYarr = barCode.Split(' ');
                parse.VendorDelBatchno = SYarr[2].ToUpper(); //供应商批号
            }
            else
            {
                parse.isParseSuccess = false;
            }

            return parse;
        }

        /// <summary>
        /// 获取条码信息
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<dynamic> GetBarcodeInfo(string barcode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .InnerJoin<TBL_WMS_ITEM_BARCODE>((i, b) => i.CITEM_NO == b.CITEM_NO)
                    .LeftJoin<TBL_BD_SUPPLIER>((i, b, c) => b.CSUPPLIER_NO == c.CSUPPLIER_NO)
                .Where((i, b) => b.CBARCODE == barcode)
                .Select((i, b, c) => new GetBarcodeInfo_Return
                {
                    CITEM_NO = i.CITEM_NO,
                    CITEM_NAME = i.CITEM_NAME,
                    CITEM_SPEC = i.CITEM_SPEC,
                    CQTY = b.CQTY,
                    CBARCODE = b.CBARCODE,
                    CSUPPLIER_NAME = c.CSUPPLIER_NAME
                }).FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到该条码信息";
                }
                else
                {
                    rst.Datas = datas;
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
        /// 获取条码规则要求
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<dynamic> GetBarcodeSpecificationRequire(string barcode,string version)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<decimal> thicknessList = new List<decimal>();
                string sql = $@"select distinct data0044.seq_no,MANU_PART_NUMBER,data0050.CP_REV,mat_chart,Mat_description,Content,Thickness 
                from [192.168.64.8].[sj_v20_live].[dbo].Data0044 
                join [192.168.64.8].[sj_v20_live].[dbo].Data0025 on Data0025.RKEY=Data0044.PARENT_PTR 
                join [192.168.64.8].[sj_v20_live].[dbo].Data0050 on Data0050.RKEY=Data0025.ANCESTOR_PTR 
                where MANU_PART_NUMBER='{barcode}' and CP_REV='{version}' 
                order by   data0044.seq_no";
                
                var dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);

                
                if (dt == null || dt.Rows==null || dt.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "未找到该条码信息";
                }
                else
                {
                    bool isNullFlag = false;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        var content = "";
                        if (dt.Rows[i]["Content"] != null)
                        {
                            content = dt.Rows[i]["Content"].ToString();
                        }
                        var thickness = decimal.Parse(dt.Rows[i]["Thickness"].ToString());
                        if (i == 0)
                        {
                            thicknessList.Add(thickness);
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(content))
                            {
                                if (isNullFlag)
                                {
                                    thicknessList[thicknessList.Count - 1] = thicknessList[thicknessList.Count - 1] + thickness;
                                }
                                else
                                {
                                    thicknessList.Add(thickness);
                                    isNullFlag = true;
                                }
                            }
                            else
                            {
                                isNullFlag = false;
                                thicknessList.Add(thickness);
                            }
                        }
                    }

                    rst.Datas = thicknessList;
                }

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


    }
    public class Submit_Bc_PP_Data
    {
        public string userno { get; set; }
        public string wo { get; set; }
        public string type { get; set; }
        public string barcode { get; set; }
        public string result { get; set; }
        public long itemId { get; set; }
        public string actualno { get; set; }
        public string po { get; set; }
        public string serialno { get; set; }
    }

    public class Submit_Data
    {
        public string userno { get; set; }
        public string type { get; set; }
        public string barcode { get; set; }
        public string location { get; set; }
        public string wcNo { get; set; }

        public string unit { get; set; }

        public decimal qty { get; set; }        
    }

    public class EqupmentMaterial
    {
        public List<string> wos { get; set; }
        public string wcNo { get; set; }
        public string processNo { get; set; }
    }
}
