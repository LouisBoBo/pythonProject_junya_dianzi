using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Dto;
using Microsoft.AspNetCore.Mvc;
using CI.Server.Plugins.UD.JYDZ.Models;
using Nest;
using SqlSugar;
using System.Data;
using CI.Server.Plugins.UD.JYDZ.Utils;
using CI.Server.Infrastructure.Attributes;
using MathNet.Numerics.Distributions;
using NetTaste;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Yitter.IdGenerator;
using Microsoft.IdentityModel.Tokens;
using System.Text.RegularExpressions;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 复检报告  时间：2024年8月1日 15点46分
    /// </summary>
    [Route("api/qm/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class InspectRecordController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {

        public InspectRecordController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }


        /// <summary>
        /// 检验记录报表(不合格)
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="cmoLot"></param>
        /// <param name="orderNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="cshift"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetReport_NG(string templateId, string cmoLot, string orderNo, string itemNo,
            string cshift, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@templateId", templateId);
                var p2 = new SugarParameter("@cmoLot", cmoLot);
                var p3 = new SugarParameter("@itemNo", itemNo);
                var p4 = new SugarParameter("@orderNo", orderNo);
                var p5 = new SugarParameter("@cshift", cshift);
                var p6 = new SugarParameter("@startDt", startDt);
                var p7 = new SugarParameter("@endDt", endDt);
                var p8 = new SugarParameter("@pageIndex", pageIndex);
                var p9 = new SugarParameter("@pageSize", pageSize);
                var p10 = new SugarParameter("@totalCount", 0, true);//设置为output
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_IPQC_NG_DATA", p1, p2, p3, p4, p5, p6, p7, p8, p9, p10);//返回dt

                if (p10.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p10.Value);
                }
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
        /// 检验记录报表
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="cmoLot"></param>
        /// <param name="orderNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="cshift"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="CRESULT"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetReport(string templateId, string cmoLot, string orderNo, string itemNo, string cshift,
            DateTime startDt, DateTime endDt, long CRESULT, int pageIndex, int pageSize,string remark)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@templateId", templateId);
                var p2 = new SugarParameter("@cmoLot", cmoLot);
                var p3 = new SugarParameter("@itemNo", itemNo);
                var p4 = new SugarParameter("@orderNo", orderNo);
                var p5 = new SugarParameter("@cshift", cshift);
                var p6 = new SugarParameter("@startDt", startDt);
                var p7 = new SugarParameter("@endDt", endDt);
                var p7_1 = new SugarParameter("@CRESULT", CRESULT);
                var p8 = new SugarParameter("@pageIndex", pageIndex);
                var p9 = new SugarParameter("@pageSize", pageSize);
                var p10 = new SugarParameter("@totalCount", 0, true);//设置为output
                var p11 = new SugarParameter("@remark", remark);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_IPQC_REPORT", p1, p2, p3, p4, p5, p6, p7, p7_1, p8, p9, p10,p11);//返回dt

                if (p10.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p10.Value);
                }

                //将检验日期和检验时间放到送检时间后  时间：2024-8-26
                if (datas != null && datas.Rows.Count > 0 && datas.Columns.Contains("送检时间"))
                {
                    int index = datas.Columns["送检时间"].Ordinal;

                    datas.Columns["检验日期"].SetOrdinal(index);
                    datas.Columns["检验时间"].SetOrdinal(index + 2);
                }
                rst.Datas = datas;
                //// 4. 筛选列名称以“备注”开头的列，并对这些列的内容进行模糊匹配
                //if (datas != null && datas.Rows.Count > 0 && !remark.IsNullOrEmpty())
                //{
                //    // 创建一个新的 DataTable 用于存储筛选结果
                //    DataTable filteredData = datas.Clone();

                //    // 遍历每一行
                //    foreach (DataRow row in datas.Rows)
                //    {
                //        // 检查是否有列名称以“备注”开头，并且内容包含关键字
                //        bool isMatch = false;
                //        foreach (DataColumn column in datas.Columns)
                //        {
                //            if (column.ColumnName.StartsWith("备注") && row[column] != null && row[column].ToString().Contains(remark))
                //            {
                //                isMatch = true;
                //                break; // 只要有一个“备注”列匹配，就跳出循环
                //            }
                //        }

                //        // 如果匹配，将该行添加到新表
                //        if (isMatch)
                //        {
                //            filteredData.ImportRow(row);
                //        }
                //    }

                //    // 将筛选后的 DataTable 赋值给返回结果
                //    rst.Datas = filteredData;
                //    rst.TotalRows = Convert.ToInt32(filteredData.Rows.Count);
                //}
                //else
                //{
                //    // 如果没有符合条件的行，返回原数据
                //    rst.Datas = datas;
                //}
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 复检记录报表详情列表
        /// </summary>
        /// <param name="cid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetReportInfo(long cid, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@cid", cid);
                var p2 = new SugarParameter("@pageIndex", pageIndex);
                var p3 = new SugarParameter("@pageSize", pageSize);
                var p4 = new SugarParameter("@totalCount", 0, true);//设置为output
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_QM_IPQC_NG_INFO", p1, p2, p3, p4);//返回dt

                if (p4.Value != null)
                {
                    rst.TotalRows = Convert.ToInt32(p4.Value);
                }
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        #region 
        ///// <summary>
        ///// IPQC检验保存数据
        ///// </summary>
        //[HttpPost]
        //public async Task<FunctionResult> Save(WS_OBJ obj)
        //{
        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {
        //        #region 数据验证
        //        string user = obj.InspectInfo.CUSER_CREATED.Trim();
        //        if (string.IsNullOrEmpty(user))
        //        {
        //            rst.Success = false;
        //            rst.Content = "员工账号不能为空，保存失败";
        //            return rst;
        //        }
        //        if (obj.InspectItems == null || obj.InspectItems.Count == 0)
        //        {
        //            rst.Success = false;
        //            rst.Content = "模板项目不存在，保存失败";
        //            return rst;
        //        }
        //        if (obj.InspectOrder == null || obj.InspectOrder.Count == 0)
        //        {
        //            rst.Success = false;
        //            rst.Content = "工单不能为空，保存失败";
        //            return rst;
        //        }
        //        if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.InspectInfo.CTEMPLATE_ID).AnyAsync())
        //        {
        //            rst.Success = false;
        //            rst.Content = "模板ID不存在，保存失败";
        //            return rst;
        //        }
        //        if (!await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.InspectInfo.CPROCESS_ID).AnyAsync())
        //        {
        //            rst.Success = false;
        //            rst.Content = "工序ID不存在，保存失败";
        //            return rst;
        //        }
        //        if (!await DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == user).AnyAsync())
        //        {
        //            rst.Success = false;
        //            rst.Content = $"员工账号[{user}]不存在，保存失败";
        //            return rst;
        //        }
        //        #endregion
        //        DateTime dt = DateTime.Now;
        //        string shift = "白班";
        //        if (dt.Hour < 8 || dt.Hour > 19)
        //        {
        //            shift = "晚班";
        //        }
        //        int result = 0;//检验结果

        //        if (obj.InspectInfo.CRESULT == 0)
        //        {
        //            if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
        //            {
        //                result = 2;//不合格
        //            }
        //            else
        //            {
        //                result = 1;//合格
        //            }
        //        }
        //        else
        //        {
        //            result = obj.InspectInfo.CRESULT;
        //        }

        //        List<string> codeList = await GetCodeByRule("RULE_IPQC_INSPECTION", obj.InspectOrder.Count);//编码规则获取
        //        List<TBL_QM_INSPECT_RECORD> inspectRecordList = new List<TBL_QM_INSPECT_RECORD>();
        //        List<TBL_QM_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
        //        for (int i = 0; i < obj.InspectOrder.Count; i++)
        //        {
        //            long? itemId = null;
        //            TBL_MO moMolde = await DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == obj.InspectOrder[i].CSCAN_BARCODE).FirstAsync();
        //            if (moMolde != null)
        //            {
        //                itemId = moMolde.CITEM_ID;
        //            }
        //            TBL_QM_INSPECT_RECORD inspectRecord = new TBL_QM_INSPECT_RECORD();
        //            inspectRecord.CUSER_CREATED = user;
        //            inspectRecord.CDATETIME_CREATED = dt;
        //            inspectRecord.CUNIT = obj.InspectOrder[i].CUNIT;
        //            inspectRecord.CINSPECT_CODE = codeList[i];
        //            inspectRecord.CINSPECT_TYPE = obj.InspectInfo.CINSPECT_TYPE;//检验方式：1首件、2巡检
        //            inspectRecord.CDECISION_MODE = obj.InspectInfo.CDECISION_MODE;//1系统自动判定、2用户人为判定
        //            inspectRecord.CTEMPLATE_ID = obj.InspectInfo.CTEMPLATE_ID;
        //            inspectRecord.CPROCESS_ID = obj.InspectInfo.CPROCESS_ID;
        //            inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
        //            inspectRecord.CNG_DISPOSAL = obj.InspectInfo.CNG_DISPOSAL;
        //            inspectRecord.CSCAN_BARCODE = obj.InspectOrder[i].CSCAN_BARCODE;
        //            inspectRecord.CINSPECT_QTY = obj.InspectOrder[i].CINSPECT_QTY;//检查数量
        //            inspectRecord.CITEM_ID = itemId;
        //            inspectRecord.CMO_LOT = moMolde.CMO_LOT;
        //            inspectRecord.CRECORD_ID = 0;
        //            if (itemId != null)
        //            {
        //                TBL_BD_ITEM itemModel = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == itemId).FirstAsync();
        //                if (itemModel != null)
        //                {
        //                    inspectRecord.CUSTOMER_CODE = itemModel.CUSTOMER_CODE;
        //                }
        //            }
        //            inspectRecord.CINSPECT_TIME = dt;
        //            inspectRecord.CINSPECT_USER_NAME = user;
        //            inspectRecord.CSHIFT = shift;
        //            //if (isLab == "Y")
        //            //{
        //            //    inspectRecord.CIS_LAB = "Y";
        //            //    inspectRecord.CSTATUS = 0;//待检验(还需要物理实验室检验)
        //            //}
        //            //else
        //            //{                    
        //            //是否存在有送检项目
        //            var isok = obj.InspectItems.Any(r => string.Equals(r.CIS_PHYSICS_LAB, "Y"));
        //            inspectRecord.CIS_LAB = isok ? "Y" : "N";
        //            // 1 : 已检验待审核  
        //            // 0 : 待检验(还需要物理实验室检验)
        //            inspectRecord.CSTATUS = isok ? 0 : 1;
        //            //}
        //            inspectRecord.CRESULT = result;//检验结果

        //            var standards = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().Where(x => x.CITEM_ID == itemId && x.CPROCESS_ID == inspectRecord.CPROCESS_ID && x.CTEMP_ID == inspectRecord.CTEMPLATE_ID).ToListAsync();

        //            //检验项目表
        //            foreach (var inspectItems in obj.InspectItems)
        //            {
        //                TBL_QM_INSPECTION_RECORD_ITEM inspectRecordItem = new TBL_QM_INSPECTION_RECORD_ITEM();
        //                inspectRecordItem.CINSPECTION_RECORD_ID = inspectRecord.CID;
        //                inspectRecordItem.CTEMPLATE_ITEM_ID = inspectItems.CID;
        //                inspectRecordItem.CTEMPLATE_ITEM_CODE = inspectItems.CTEMPLATE_ITEM_CODE;
        //                inspectRecordItem.CTEMPLATE_ITEM_NAME = inspectItems.CTEMPLATE_ITEM_NAME;
        //                inspectRecordItem.CTEMPLATE_ITEM_DESC = inspectItems.CTEMPLATE_ITEM_DESC;
        //                inspectRecordItem.CSEQ = inspectItems.CSEQ;
        //                inspectRecordItem.CTEMPLATE_ITEM_TAG = inspectItems.CTEMPLATE_ITEM_TAG;
        //                inspectRecordItem.CSTANDARD_VALUE_TYPE = 0;
        //                inspectRecordItem.CUNIT = inspectItems.CUNIT;

        //                inspectRecordItem.CSTANDARD_VALUE = inspectItems.CSTANDARD_VALUE;
        //                inspectRecordItem.CSTANDARD_MAX_VALUE = inspectItems.CSTANDARD_MAX_VALUE;
        //                inspectRecordItem.CSTANDARD_MIN_VALUE = inspectItems.CSTANDARD_MIN_VALUE;
        //                inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;
        //                inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;

        //                inspectRecordItem.CSTANDARD_MAX_ALLOW = "Y";
        //                inspectRecordItem.CSTANDARD_MIN_ALLOW = "Y";
        //                inspectRecordItem.CALARM_MAX_VALUE = inspectItems.CALARM_MAX_VALUE;
        //                inspectRecordItem.CALARM_MIN_VALUE = inspectItems.CALARM_MIN_VALUE;
        //                inspectRecordItem.CIS_PHYSICS_LAB = inspectItems.CIS_PHYSICS_LAB;

        //                if (inspectItems.CIS_COMPUTE_ITEM == "Y")
        //                {
        //                    var a = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_A);
        //                    var b = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_B);
        //                    if (a == null || b == null || string.IsNullOrEmpty(inspectItems.CCOMPUTE_SYMBOL))
        //                    {
        //                        inspectRecordItem.CINPUT_VALUE = null;
        //                    }
        //                    else
        //                    {
        //                        if (string.IsNullOrEmpty(a.CINPUT_VALUE) || string.IsNullOrEmpty(a.CINPUT_VALUE))
        //                        {
        //                            inspectRecordItem.CINPUT_VALUE = null;
        //                        }
        //                        else
        //                        {
        //                            var aa = a.CINPUT_VALUE.Split(';');
        //                            var bb = b.CINPUT_VALUE.Split(';');
        //                            if (aa.Length < 1 || bb.Length < 1)
        //                            {
        //                                inspectRecordItem.CINPUT_VALUE = null;
        //                            }
        //                            else
        //                            {
        //                                for (int k = 0; k <= aa.Count() - 1; k++)
        //                                {
        //                                    if (aa[k] == "")
        //                                    {
        //                                        aa[k] = "0";
        //                                    }
        //                                }
        //                                for (int k = 0; k <= bb.Count() - 1; k++)
        //                                {
        //                                    if (bb[k] == "")
        //                                    {
        //                                        bb[k] = "0";
        //                                    }
        //                                }
        //                                var count = Math.Min(aa.Length, bb.Length);
        //                                //代表单位转换常量，如果存在就赋值用户定义的，不存在就是1，表示不用转换计算后的值
        //                                decimal d = 1;
        //                                if (inspectItems.CUNIT_CONVERSION_CONSTANT != null && inspectItems.CUNIT_CONVERSION_CONSTANT > 0)
        //                                {
        //                                    d = Convert.ToDecimal(inspectItems.CUNIT_CONVERSION_CONSTANT);
        //                                }
        //                                for (int j = 0; j <= count - 1; j++)
        //                                {
        //                                    decimal c = 0;
        //                                    if (inspectItems.CCOMPUTE_SYMBOL == "+")
        //                                    {

        //                                        c = (Convert.ToDecimal(aa[j]) + Convert.ToDecimal(bb[j])) * d;
        //                                    }
        //                                    else if (inspectItems.CCOMPUTE_SYMBOL == "-")
        //                                    {
        //                                        c = (Convert.ToDecimal(aa[j]) - Convert.ToDecimal(bb[j])) * d;
        //                                    }
        //                                    else if (inspectItems.CCOMPUTE_SYMBOL == "*")
        //                                    {
        //                                        c = (Convert.ToDecimal(aa[j]) * Convert.ToDecimal(bb[j])) * d;
        //                                    }
        //                                    else if (inspectItems.CCOMPUTE_SYMBOL == "/")
        //                                    {
        //                                        c = (Convert.ToDecimal(aa[j]) / Convert.ToDecimal(bb[j])) * d;
        //                                    }

        //                                    if (string.IsNullOrEmpty(inspectRecordItem.CINPUT_VALUE))
        //                                    {
        //                                        inspectRecordItem.CINPUT_VALUE = c.ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        inspectRecordItem.CINPUT_VALUE = inspectRecordItem.CINPUT_VALUE + ";" + c.ToString();
        //                                    }

        //                                    if (inspectItems.CIS_CHECK_RESULT == "Y")
        //                                    {
        //                                        if (inspectItems.CSTANDRAD_SOURCE == "ITEM_STANDARD_SOURCE")
        //                                        {
        //                                            var standard = standards.FirstOrDefault(x => x.CTEMP_ITEM_ID == inspectItems.CID);
        //                                            if (standard != null)
        //                                            {
        //                                                if (standard.CTYPE < 2)
        //                                                {
        //                                                    if (c < standard.CREAL_MIN_STANDARD && c > standard.CREAL_MAX_STANDARD)
        //                                                    {
        //                                                        inspectRecord.CRESULT = 2;//不合格
        //                                                        inspectItems.CRESULT = 0;
        //                                                    }
        //                                                }
        //                                                else
        //                                                {
        //                                                    switch (standard.CCOMPARE_SYMBOL)
        //                                                    {
        //                                                        case "≥":
        //                                                            if (c < standard.CSTANDARD)
        //                                                            {
        //                                                                inspectRecord.CRESULT = 2;
        //                                                                inspectItems.CRESULT = 0;
        //                                                            }
        //                                                            break;
        //                                                        case "≤":
        //                                                            if (c > standard.CSTANDARD)
        //                                                            {
        //                                                                inspectRecord.CRESULT = 2;
        //                                                                inspectItems.CRESULT = 0;
        //                                                            }
        //                                                            break;
        //                                                        case "＞":
        //                                                            if (c <= standard.CSTANDARD)
        //                                                            {
        //                                                                inspectRecord.CRESULT = 2;
        //                                                                inspectItems.CRESULT = 0;
        //                                                            }
        //                                                            break;
        //                                                        case "＜":
        //                                                            if (c >= standard.CSTANDARD)
        //                                                            {
        //                                                                inspectRecord.CRESULT = 2;
        //                                                                inspectItems.CRESULT = 0;
        //                                                            }
        //                                                            break;
        //                                                        case "=":
        //                                                            if (!(c == standard.CSTANDARD))
        //                                                            {
        //                                                                inspectRecord.CRESULT = 2;
        //                                                                inspectItems.CRESULT = 0;
        //                                                            }
        //                                                            break;
        //                                                        default:
        //                                                            break;
        //                                                    }
        //                                                }
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }

        //                }
        //                else
        //                {
        //                    inspectRecordItem.CINPUT_VALUE = inspectItems.CINPUT_VALUE;
        //                }
        //                inspectRecordItem.CRESULT = inspectItems.CRESULT;
        //                inspectRecordItem.CREMARK = inspectItems.CREMARK;
        //                inspectRecordItem.CINSEPCT_WAY = 1;//1自检

        //                inspectRecordItemList.Add(inspectRecordItem);
        //            }
        //            inspectRecordList.Add(inspectRecord);
        //        }
        //        using (var NDB = DBProvider.MainDB)
        //        {
        //            try
        //            {
        //                NDB.BeginTran();
        //                var hadd = await NDB.Insertable<TBL_QM_INSPECT_RECORD>(inspectRecordList).ExecuteCommandAsync();
        //                if (hadd != obj.InspectOrder.Count)
        //                {
        //                    NDB.RollbackTran();
        //                    rst.Success = false;
        //                    rst.Content = "IPQC检验主表新增失败，已回滚！";
        //                    return rst;
        //                }
        //                var dadd = await NDB.Insertable<TBL_QM_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
        //                if (dadd != (obj.InspectOrder.Count * obj.InspectItems.Count))
        //                {
        //                    NDB.RollbackTran();
        //                    rst.Success = false;
        //                    rst.Content = "IPQC检验项目表新增失败，已回滚！";
        //                    return rst;
        //                }

        //                //存在送检项目  1:合格；2：不合格
        //                if (inspectRecordList.Where(r => r.CSTATUS == 0 && r.CRESULT == 1).Any())
        //                {
        //                    InspectRecordFacade inspectRecordFacade = new InspectRecordFacade(NDB);
        //                    var templateItemDatas = obj.InspectItems.Where(r => r.CIS_PHYSICS_LAB == "Y").ToList();


        //                    var insertPlRes = await inspectRecordFacade.InsertPlAsync(inspectRecordList, templateItemDatas, user);
        //                    if (!insertPlRes.Item1)
        //                    {
        //                        NDB.RollbackTran();
        //                        rst.Success = false;
        //                        rst.Content = insertPlRes.Item2;
        //                        return rst;
        //                    }

        //                }

        //                ////判断是否是复检 是：则添加复检次数，如果检测通过要修改检验记录结果为合格
        //                //if (obj.InspectInfo.CRECORD_ID>0)
        //                //{
        //                //    var edit = NDB.Updateable<TBL_QM_INSPECT_RECORD>()
        //                //    .SetColumns(it => it.CRESULT_COUNT == (it.CRESULT_COUNT+1))
        //                //    .SetColumnsIF(result == 1, it => it.CRESULT == 1)
        //                //    .Where(it => it.CID == obj.InspectInfo.CRECORD_ID)
        //                //    .ExecuteCommand();
        //                //}

        //                rst.Success = true;
        //                rst.Content = $"保存成功";
        //                NDB.CommitTran();
        //            }
        //            catch (Exception ex)
        //            {
        //                NDB.RollbackTran();
        //                rst.Success = false;
        //                rst.Content = ex.Message;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message;
        //    }
        //    return rst;
        //} 
        #endregion


        /// <summary>
        /// IPQC检验保存数据
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Save(WS_OBJ obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                string user = obj.InspectInfo.CUSER_CREATED.Trim();
                if (string.IsNullOrEmpty(user))
                {
                    rst.Success = false;
                    rst.Content = "员工账号不能为空，保存失败";
                    return rst;
                }
                if (obj.InspectItems == null || obj.InspectItems.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "模板项目不存在，保存失败";
                    return rst;
                }
                if (obj.InspectOrder == null || obj.InspectOrder.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "工单不能为空，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>().Where(x => x.CID == obj.InspectInfo.CTEMPLATE_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "模板ID不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(x => x.CID == obj.InspectInfo.CPROCESS_ID).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = "工序ID不存在，保存失败";
                    return rst;
                }
                if (!await DBProvider.MainDB.Queryable<view_UserInfo>().Where(x => x.UserID == user).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"员工账号[{user}]不存在，保存失败";
                    return rst;
                }
                #endregion


                DateTime dt = DateTime.Now;//检验时间
               
                string shift = "白班";
                if (dt.Hour < 8 || dt.Hour > 19)
                {
                    shift = "晚班";
                }
                int result = 0;//检验结果

                string overStatus = "";
                long workTime = 0;
                // 判断检验结果
                if (obj.InspectItems.Where(x => x.CRESULT == 0).Any())
                {
                    result = 2;//不合格
                }
                else
                {
                    result = 1;//合格
                }

                // 取首件超时时限
                var timeLimitConfig = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_WORK>().Where(x => x.CPROCESS_ID == obj.InspectInfo.CPROCESS_ID).FirstAsync();

                if (timeLimitConfig != null && timeLimitConfig.CWORK_TIME != null)
                {
                    workTime = timeLimitConfig.CWORK_TIME.Value;
                }

                // 验证检验时间是否超时
                bool isOver = CheckSendTimeIsOverout(obj,dt, workTime);

                if(isOver)
                {
                    result = 2;// 检验时间超时，该检验单不合格
                    overStatus = "超时";
                }

                //List<string> codeList = await GetCodeByRule("RULE_IPQC_INSPECTION", obj.InspectOrder.Count);//编码规则获取
                List<TBL_QM_INSPECT_RECORD> inspectRecordList = new List<TBL_QM_INSPECT_RECORD>();
                List<TBL_QM_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
                for (int i = 0; i < obj.InspectOrder.Count; i++)
                {
                    //YSJ 前端已经传入了产品的相关信息，这里再次循环查询工单表浪费性能
                    long? itemId = null;
                    TBL_MO moMolde = await DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CORDER_NO == obj.InspectOrder[i].CSCAN_BARCODE).FirstAsync();
                    if (moMolde != null)
                    {
                        itemId = moMolde.CITEM_ID;
                    }

                    TBL_QM_INSPECT_RECORD inspectRecord = new TBL_QM_INSPECT_RECORD();
                    inspectRecord.CUSER_CREATED = user;
                    inspectRecord.CDATETIME_CREATED = dt;
                    inspectRecord.CUNIT = obj.InspectOrder[i].CUNIT;
                    inspectRecord.CINSPECT_CODE =inspectRecord.CID.ToString();
                    inspectRecord.CINSPECT_TYPE = obj.InspectInfo.CINSPECT_TYPE;//检验方式：1首件、2巡检
                    inspectRecord.CDECISION_MODE = obj.InspectInfo.CDECISION_MODE;//1系统自动判定、2用户人为判定
                    inspectRecord.CTEMPLATE_ID = obj.InspectInfo.CTEMPLATE_ID;
                    inspectRecord.CPROCESS_ID = obj.InspectInfo.CPROCESS_ID;
                    inspectRecord.CREMARK = obj.InspectInfo.CREMARK;
                    inspectRecord.CNG_DISPOSAL = obj.InspectInfo.CNG_DISPOSAL;
                    inspectRecord.CSCAN_BARCODE = obj.InspectOrder[i].CSCAN_BARCODE;
                    inspectRecord.CINSPECT_QTY = obj.InspectOrder[i].CINSPECT_QTY;//检查数量
                    inspectRecord.CITEM_ID = itemId;
                    inspectRecord.CMO_LOT = moMolde.CMO_LOT;
                    inspectRecord.WORK_STATUS = overStatus;
                  

                    if (itemId != null)
                    {
                        TBL_BD_ITEM itemModel = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(x => x.CID == itemId).FirstAsync();
                        if (itemModel != null)
                        {
                            inspectRecord.CUSTOMER_CODE = itemModel.CUSTOMER_CODE;// YSJ 产品可对应多个客户，产品表取客户代码没意义，工单表里有客户代码，可直接取工单的值
                        }
                    }
                    inspectRecord.CINSPECT_TIME = dt;
                    inspectRecord.CINSPECT_USER_NAME = user;
                    inspectRecord.CSHIFT = shift;                
                    //是否存在有送检项目
                    var isok = obj.InspectItems.Any(r => string.Equals(r.CIS_PHYSICS_LAB, "Y"));
                    inspectRecord.CIS_LAB = isok ? "Y" : "N";
                    // 1 : 已检验待审核  
                    // 0 : 待检验(还需要物理实验室检验)
                    inspectRecord.CSTATUS = isok ? 0 : 1;
                    inspectRecord.CRESULT = result;//检验结果

                    var standards = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_INSPECTION_STANDARD>().Where(x => x.CITEM_ID == itemId && x.CPROCESS_ID == inspectRecord.CPROCESS_ID && x.CTEMP_ID == inspectRecord.CTEMPLATE_ID).ToListAsync();

                    //检验项目表
                    foreach (var inspectItems in obj.InspectItems)
                    {
                        TBL_QM_INSPECTION_RECORD_ITEM inspectRecordItem = new TBL_QM_INSPECTION_RECORD_ITEM();
                        inspectRecordItem.CINSPECTION_RECORD_ID = inspectRecord.CID;
                        inspectRecordItem.CTEMPLATE_ITEM_ID = inspectItems.CID;
                        inspectRecordItem.CTEMPLATE_ITEM_CODE = inspectItems.CTEMPLATE_ITEM_CODE;
                        inspectRecordItem.CTEMPLATE_ITEM_NAME = inspectItems.CTEMPLATE_ITEM_NAME;
                        inspectRecordItem.CTEMPLATE_ITEM_DESC = inspectItems.CTEMPLATE_ITEM_DESC;
                        inspectRecordItem.CSEQ = inspectItems.CSEQ;
                        inspectRecordItem.CTEMPLATE_ITEM_TAG = inspectItems.CTEMPLATE_ITEM_TAG;
                        inspectRecordItem.CSTANDARD_VALUE_TYPE = 0;
                        inspectRecordItem.CUNIT = inspectItems.CUNIT;

                        inspectRecordItem.CSTANDARD_VALUE = inspectItems.CSTANDARD_VALUE;
                        inspectRecordItem.CSTANDARD_MAX_VALUE = inspectItems.CSTANDARD_MAX_VALUE;
                        inspectRecordItem.CSTANDARD_MIN_VALUE = inspectItems.CSTANDARD_MIN_VALUE;
                        inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;
                        inspectRecordItem.UPPER_TOLERANCE = inspectItems.UPPER_TOLERANCE;

                        inspectRecordItem.CSTANDARD_MAX_ALLOW = "Y";
                        inspectRecordItem.CSTANDARD_MIN_ALLOW = "Y";
                        inspectRecordItem.CALARM_MAX_VALUE = inspectItems.CALARM_MAX_VALUE;
                        inspectRecordItem.CALARM_MIN_VALUE = inspectItems.CALARM_MIN_VALUE;
                        inspectRecordItem.CIS_PHYSICS_LAB = inspectItems.CIS_PHYSICS_LAB;

                        if (inspectItems.CIS_COMPUTE_ITEM == "Y")
                        {
                            var a = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_A);
                            var b = obj.InspectItems.FirstOrDefault(x => x.CTEMPLATE_ITEM_CODE == inspectItems.CCOMPUTE_ITEM_B);
                            if (a == null || b == null || string.IsNullOrEmpty(inspectItems.CCOMPUTE_SYMBOL))
                            {
                                inspectRecordItem.CINPUT_VALUE = null;
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(a.CINPUT_VALUE) || string.IsNullOrEmpty(a.CINPUT_VALUE))
                                {
                                    inspectRecordItem.CINPUT_VALUE = null;
                                }
                                else
                                {
                                    var aa = a.CINPUT_VALUE.Split(';');
                                    var bb = b.CINPUT_VALUE.Split(';');
                                    if (aa.Length < 1 || bb.Length < 1)
                                    {
                                        inspectRecordItem.CINPUT_VALUE = null;
                                    }
                                    else
                                    {
                                        for (int k = 0; k <= aa.Count() - 1; k++)
                                        {
                                            if (aa[k] == "")
                                            {
                                                aa[k] = "0";
                                            }
                                        }
                                        for (int k = 0; k <= bb.Count() - 1; k++)
                                        {
                                            if (bb[k] == "")
                                            {
                                                bb[k] = "0";
                                            }
                                        }
                                        var count = Math.Min(aa.Length, bb.Length);
                                        //代表单位转换常量，如果存在就赋值用户定义的，不存在就是1，表示不用转换计算后的值
                                        decimal d = 1;
                                        if (inspectItems.CUNIT_CONVERSION_CONSTANT != null && inspectItems.CUNIT_CONVERSION_CONSTANT > 0)
                                        {
                                            d = Convert.ToDecimal(inspectItems.CUNIT_CONVERSION_CONSTANT);
                                        }
                                        for (int j = 0; j <= count - 1; j++)
                                        {
                                            decimal c = 0;
                                            if (inspectItems.CCOMPUTE_SYMBOL == "+")
                                            {
                                                c = (Convert.ToDecimal(aa[j]) + Convert.ToDecimal(bb[j])) * d;
                                            }
                                            else if (inspectItems.CCOMPUTE_SYMBOL == "-")
                                            {
                                                c = (Convert.ToDecimal(aa[j]) - Convert.ToDecimal(bb[j])) * d;
                                            }
                                            else if (inspectItems.CCOMPUTE_SYMBOL == "*")
                                            {
                                                c = Math.Round((Convert.ToDecimal(aa[j]) * Convert.ToDecimal(bb[j])) * d, 2);//保留两位小数
                                            }
                                            else if (inspectItems.CCOMPUTE_SYMBOL == "/")
                                            {
                                                c = Math.Round((Convert.ToDecimal(aa[j]) / Convert.ToDecimal(bb[j])) * d, 2);//保留两位小数
                                            }

                                            if (string.IsNullOrEmpty(inspectRecordItem.CINPUT_VALUE))
                                            {
                                                inspectRecordItem.CINPUT_VALUE = c.ToString();
                                            }
                                            else
                                            {
                                                inspectRecordItem.CINPUT_VALUE = inspectRecordItem.CINPUT_VALUE + ";" + c.ToString();
                                            }

                                            if (inspectItems.CIS_CHECK_RESULT == "Y" && inspectItems.CINPUT_VALUE != "/")
                                            {
                                                if (inspectItems.CSTANDRAD_SOURCE == "ITEM_STANDARD_SOURCE")
                                                {
                                                    var standard = standards.FirstOrDefault(x => x.CTEMP_ITEM_ID == inspectItems.CID);
                                                    if (standard != null)
                                                    {
                                                        if (standard.CTYPE < 2)
                                                        {
                                                            if (c < standard.CREAL_MIN_STANDARD && c > standard.CREAL_MAX_STANDARD)
                                                            {
                                                                inspectRecord.CRESULT = 2;//不合格
                                                                inspectItems.CRESULT = 0;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            decimal standardvalue = 0;
                                                            if (decimal.TryParse(standard.CSTANDARD, out standardvalue))
                                                            {
                                                                switch (standard.CCOMPARE_SYMBOL)
                                                                {
                                                                    case "≥":
                                                                        if (c < standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "≤":
                                                                        if (c > standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "＞":
                                                                        if (c <= standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "＜":
                                                                        if (c >= standardvalue)
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    case "=":
                                                                        if (!(c == standardvalue))
                                                                        {
                                                                            inspectRecord.CRESULT = 2;
                                                                            inspectItems.CRESULT = 0;
                                                                        }
                                                                        break;
                                                                    default:
                                                                        break;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            inspectRecordItem.CINPUT_VALUE = inspectItems.CINPUT_VALUE;
                        }
                        inspectRecordItem.CRESULT = inspectItems.CRESULT;
                        inspectRecordItem.CREMARK = inspectItems.CREMARK;
                        inspectRecordItem.CINSEPCT_WAY = 1;//1自检

                        inspectRecordItemList.Add(inspectRecordItem);
                    }
                    inspectRecordList.Add(inspectRecord);
                }

                // 获取当天的检验数量
                int inspectCount = 0;
                string processNo = "";
                if (obj.InspectInfo.CRECORD_ID == 0)
                {
                    // 首件生成编号
                    inspectCount = await GetInspectCount(inspectRecordList[0].CINSPECT_TYPE, inspectRecordList[0].CPROCESS_ID, dt);
                    // 获取工序编号
                    processNo = await GetProcessNo(inspectRecordList[0].CPROCESS_ID);
                    //YSJ 并不是通过编码规则生成,通过统计时间内单据数并加上工序编号、日期前缀、等生成
                    // 生成编号
                    foreach (var inspectRecord in inspectRecordList)
                    {
                        inspectRecord.CNO = CreateIpqcNo(inspectRecordList[0].CINSPECT_TYPE, inspectCount, processNo, dt);
                        inspectCount++;
                    }
                }
                else
                {
                    inspectCount = await GetRecheckCount(obj.InspectInfo.CRECORD_ID);
                    // 复检生成编号
                    foreach (var inspectRecord in inspectRecordList)
                    {
                        inspectCount++;
                        if (!string.IsNullOrEmpty(obj.InspectInfo.CNO))
                        {
                            inspectRecord.CNO = $"{obj.InspectInfo.CNO}_{inspectCount}";
                        }
                        inspectRecord.CRESULT_COUNT = inspectCount ;
                        
                    }
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Insertable<TBL_QM_INSPECT_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd != obj.InspectOrder.Count)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_QM_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd != (obj.InspectOrder.Count * obj.InspectItems.Count))
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IPQC检验项目表新增失败，已回滚！";
                            return rst;
                        }

                        //存在送检项目  1:合格；2：不合格
                        if (inspectRecordList.Where(r => r.CSTATUS == 0 && r.CRESULT == 1).Any())
                        {
                            InspectRecordFacade inspectRecordFacade = new InspectRecordFacade(NDB);
                            var templateItemDatas = obj.InspectItems.Where(r => r.CIS_PHYSICS_LAB == "Y").ToList();


                            var insertPlRes = await inspectRecordFacade.InsertPlAsync(inspectRecordList, templateItemDatas, user);
                            if (!insertPlRes.Item1)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = insertPlRes.Item2;
                                return rst;
                            }
                        }

                        ////判断是否是复检 是：则添加复检次数，如果检测通过要修改检验记录结果为合格
                        if (obj.InspectInfo.CRECORD_ID > 0)
                        {
                            var edit = NDB.Updateable<TBL_QM_INSPECT_RECORD>()
                            .SetColumns(it => it.CRESULT_COUNT == inspectCount)
                            .SetColumnsIF(result == 1, it => it.CRESULT == 1)
                            .Where(it => it.CID == obj.InspectInfo.CRECORD_ID)
                            .ExecuteCommand();
                        }


                        rst.Success = true;
                        if (overStatus != "")
                        {
                            rst.Content = $"首件检验超时（规定时长:[{workTime}] 分钟），必须复检!";
                        }
                        else
                        {
                            rst.Content = $"保存成功";
                        }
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

        /// <summary>
        /// 验证送检时间是否超时
        /// </summary>
        /// <returns></returns>
        private bool CheckSendTimeIsOverout(WS_OBJ obj,DateTime inspectTime ,long limit)
        {
            DateTime sendTime = DateTime.Now;
            string sendTimeStr = "";
           
            foreach (var inspectItems in obj.InspectItems)//获取送检时间
            {
                if (inspectItems.CTEMPLATE_ITEM_NAME == "送检时间")
                {
                    if (string.IsNullOrEmpty(inspectItems.CINPUT_VALUE))
                    {
                        throw new Exception("送检时间不能为空");
                    }

                    if (obj.IsYesterday)
                    {
                        inspectItems.CINPUT_VALUE = $"{DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd")} {inspectItems.CINPUT_VALUE}";
                    }
                    else
                    {
                        inspectItems.CINPUT_VALUE = $"{DateTime.Today.ToString("yyyy-MM-dd")} {inspectItems.CINPUT_VALUE}";
                    }
                    sendTimeStr = inspectItems.CINPUT_VALUE;
                    break;
                }
            }

            if (string.IsNullOrEmpty(sendTimeStr))
            {
                // 没有送检时间，不验证
                return false;
            }

            sendTime = DateTime.Parse(sendTimeStr);
            if (sendTime > inspectTime)
            {
                throw new Exception("送检时间不能大于当前时间");
            }

            
            TimeSpan ts = inspectTime - sendTime;//计算送检时间和检验完成时间的时间差

            if (ts.TotalMinutes > limit)
            {
                // 超时
                return true;
            }

            return  false;
        }


        private async Task<int> GetInspectCount(int inspectType, long proceeId, DateTime inspectTime)
        {
            //YSJ 查询工序编号没用到？
            string processNo = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(p => p.CID == proceeId).Select(p => p.CPROCESS_NO).FirstAsync();

            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;
            if (inspectTime.Hour < 8)
            {
                sDate = inspectTime.AddDays(-1);
                eDate = inspectTime;
            }
            else
            {
                sDate = inspectTime;
                eDate = inspectTime.AddDays(1);
            }
           
            string sql = @$"select count(cid) from tbl_qm_inspect_record where (crecord_id is null or crecord_id=0)
	and cinspect_time>='{sDate.ToString("yyyy-MM-dd 08:00")}' and cinspect_time<'{eDate.ToString("yyyy-MM-dd 08:00")}' and CPROCESS_ID={proceeId} and CINSPECT_TYPE={inspectType}";
            DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
            int order = int.Parse(dt.Rows[0][0].ToString()) + 1;
            return order;
        }

        private string CreateIpqcNo(int inspectType, int inspectCount, string proceeNo,DateTime inspectTime)
        {
          

            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;
            if (inspectTime.Hour < 8)
            {
                sDate = inspectTime.AddDays(-1);
                eDate = inspectTime;
            }
            else
            {
                sDate = inspectTime;
                eDate = inspectTime.AddDays(1);
            }

            

            string orderStr = inspectCount.ToString();

            string firstLetter = inspectType == 1 ? "S" : "C";
            string inspectNo = $"{firstLetter}{proceeNo}{sDate.ToString("yyyyMMdd")}{orderStr.PadLeft(3, '0')}";
            return inspectNo;
        }

        private async Task<string> GetProcessNo(long processId)
        {
            string processNo = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS>().Where(p => p.CID == processId).Select(p => p.CPROCESS_NO).FirstAsync();
            string[] tmpArr = processNo.Split('-');
            string no = tmpArr[0];
            return Regex.Replace(no, "[^A-Za-z]", "");
        }

        private async Task<int> GetRecheckCount(long recordId)
        {

            string sql = @$"select count(cid) from tbl_qm_inspect_record where crecord_id={recordId}";
            DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
            int order = int.Parse(dt.Rows[0][0].ToString());
           
            
            return order;
        }



        /// <summary>
        /// IPQC复检保存数据
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveResult(WS_OBJ obj)
        {
            FunctionResult rst = await Save(obj);
            return rst;
        }

        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }

        /// <summary>
        /// 获取规则编码
        /// </summary>
        internal async Task<List<string>> GetCodeByRule(string RuleCode, int qty)
        {
            List<string> list = new List<string>();
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();
                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty };
                var rst = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst != null && rst.Data.Datas != null)
                {
                    for (int i = 0; i < qty; i++)
                    {
                        var code = rst.Data.Datas[i];
                        if (code != null)
                        {
                            list.Add(code);
                        }
                        else
                        {
                            list.Add(Guid.NewGuid().ToString().Replace("-", "") + qty);
                        }
                    }
                }
                else
                {
                    list = new List<string>();
                    for (int i = 0; i < qty; i++)
                    {
                        list.Add(Guid.NewGuid().ToString().Replace("-", "") + qty);
                    }
                }
            }
            catch (Exception ex)
            {
                list = new List<string>();
                for (int i = 0; i < qty; i++)
                {
                    list.Add(Guid.NewGuid().ToString().Replace("-", "") + qty);
                }
            }
            return list;
        }

        /// <summary>
        /// IPQC巡检 [移植时间:2024-8-13]
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetIpqcLogData(string condition, string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, view_UserInfo, TBL_MO>((a, b, c, d, e) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID,
                    JoinType.Left,  a.CINSPECT_USER_NAME==d.UserID, JoinType.Left,a.CMO_LOT==e.CORDER_NO })
                .WhereIF((condition != ""), (a, b, c, d, e) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .WhereIF((process != ""), (a, b, c, d, e) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d, e) => a.CSTATE == "A" && a.CINSPECT_TYPE == 2 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d, e) => new TBL_QM_INSPECT_RECORD
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.UserName,
                    CUST_CODE = e.CUST_CODE
                }).OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
                .ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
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
        /// IPQC首件[移植时间:2024-8-27]
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetLogData(string condition, string process, DateTime startDt, DateTime endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM, TBL_BD_PROCESS, view_UserInfo, TBL_MO>((a, b, c, d, e) => new object[] {
                JoinType.Left,  a.CITEM_ID==b.CID, JoinType.Left,  a.CPROCESS_ID==c.CID,
                    JoinType.Left,  a.CINSPECT_USER_NAME==d.UserID,JoinType.Left,a.CMO_LOT==e.CORDER_NO })
                .WhereIF((condition != ""), (a, b, c, d, e) => (SqlFunc.IsNull(a.CMO_LOT, "") + SqlFunc.IsNull(a.CSCAN_BARCODE, "") + SqlFunc.IsNull(b.CITEM_NO, "")).Contains(condition))
                .WhereIF((process != ""), (a, b, c, d, e) => (SqlFunc.IsNull(c.CPROCESS_NO, "") + SqlFunc.IsNull(c.CPROCESS_NAME, "")).Contains(process))
                .Where((a, b, c, d, e) => a.CSTATE == "A" && a.CINSPECT_TYPE == 1 && a.CDATETIME_CREATED >= startDt && a.CDATETIME_CREATED <= endDt)
                .Select((a, b, c, d, e) => new TBL_QM_INSPECT_RECORD
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    CITEM_NO = b.CITEM_NO,
                    CITEM_NAME = b.CITEM_NAME,
                    CPROCESS_NO = c.CPROCESS_NO,
                    CPROCESS_NAME = c.CPROCESS_NAME,
                    CDISPLAY_NAME = d.UserName,
                    CUST_CODE = e.CUST_CODE
                }).OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
                .ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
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
        /// IPQC检验项目查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInspectItemData(long typeId, string orderNo, string itemNo, string cmoLot, string cshift, long templateId, int cresult, long processId, string itemName, string startTime, string endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                string userName = CurrentUserName;//当前登录用户
                long userId = 0;
                var UserModel = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == userName).FirstAsync();
                if (UserModel != null)
                {
                    userId = UserModel.CID;
                }
                //用户是否有关联工序
                var UserOrgModel = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS_USER_LINK>().Where(x => x.CUSER_ID == userId).FirstAsync();
                if (UserOrgModel == null)
                {
                    //用户没有关联工序，则查所有工序的数据
                    userId = 0;
                }
                //用户有关联工序，则只查用户关联工序的数据
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS,
                    TBL_SYS_USER, TBL_SYS_USER, TBL_NP_TEMPLATE, TBL_QM_INSPECTION_RECORD_ITEM, TBL_BD_ITEM, TBL_MO, TBL_BD_PROCESS_USER_LINK>((a, b, d, e, f, g, h, i, u) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID, JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                    JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,JoinType.Left, a.CTEMPLATE_ID==f.CID, JoinType.Left, a.CID==g.CINSPECTION_RECORD_ID,
                        JoinType.Left,a.CITEM_ID==h.CID,JoinType.Left,a.CSCAN_BARCODE==i.CORDER_NO,JoinType.Left,a.CPROCESS_ID==u.CPROCESS_ID})
                    .With(SqlWith.NoLock)
                    .Where(a => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(templateId != 0, (a, b, d, e, f) => f.CID == templateId && f.CTEMPLATE_TYPE_ID == 3)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(cresult != 0, a => a.CRESULT == cresult)
                    .WhereIF(itemNo != "", (a, b, d, e, f, g, h) => h.CITEM_NO.Contains(itemNo))
                    .WhereIF(cmoLot != "", (a, b, d, e, f) => (SqlFunc.IsNull(a.CMO_LOT, "")).Contains(cmoLot))
                    .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(userId != 0, (a, b, d, e, f, g, h, i, u) => u.CUSER_ID == userId)//用户有关联工序，则只查用户关联工序的数据
                    .WhereIF(itemName != "", (a, b, d, e, f, g) => (SqlFunc.IsNull(g.CTEMPLATE_ITEM_NAME, "")).Contains(itemName))
                    .OrderBy((a, b, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, d, e, f, g, h, i) => new
                    {
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        CNO = SqlFunc.IsNull(a.CNO,""),
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, i.CUST_CODE),
                        a.CSHIFT,
                        a.CINSPECT_QTY,
                        a.CSUBMIT_QTY,
                        a.CINSPECT_TIME,
                        a.CRESULT,
                        a.CREMARK,
                        a.CCHECK_TIME,
                        a.CSTATUS,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = h.CITEM_NO,
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        CCHECK_DISPLAY_NAME = e.CDISPLAY_NAME,
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,
                        CMO_LOT = a.CMO_LOT,
                        g.CTEMPLATE_ITEM_NAME,
                        g.CINPUT_VALUE
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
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
        /// Web检验记录查询
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="orderNo"></param>
        /// <param name="itemNo"></param>
        /// <param name="cmoLot"></param>
        /// <param name="cshift"></param>
        /// <param name="templateId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="processid"></param>
        /// <param name="cresult">检验结果：-1全部、1合格、2不合格</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPageData(long typeId, string orderNo, string itemNo, string cmoLot, string cshift, long templateId, string startTime, string endTime, int pageIndex, int pageSize, long processid = 0, int cresult = -1)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);

                string userName = CurrentUserName;//当前登录用户
                long userId = 0;
                var UserModel = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == userName).FirstAsync();
                if (UserModel != null)
                {
                    userId = UserModel.CID;
                }
                //用户是否有关联工序
                var UserOrgModel = await DBProvider.MainDB.Queryable<TBL_BD_PROCESS_USER_LINK>().Where(x => x.CUSER_ID == userId).FirstAsync();
                if (UserOrgModel == null)
                {
                    //用户没有关联工序，则查所有工序的数据
                    userId = 0;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS, TBL_BD_ITEM,
                    VM_ALL_USER, TBL_SYS_USER, TBL_NP_TEMPLATE, TBL_MO, TBL_BD_PROCESS_USER_LINK>((a, b, c, d, e, f, g, u) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID, JoinType.Left, a.CITEM_ID == c.CID, JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,JoinType.Left, a.CTEMPLATE_ID==f.CID,JoinType.Left,a.CSCAN_BARCODE==g.CORDER_NO
                        ,JoinType.Left,a.CPROCESS_ID==u.CPROCESS_ID})
                    .With(SqlWith.NoLock)
                    .Where(a => a.CSTATE == "A" && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processid != 0, a => a.CPROCESS_ID == processid)
                    .WhereIF(templateId != 0, (a, b, c, d, e, f) => f.CID == templateId && f.CTEMPLATE_TYPE_ID == 3)
                    .WhereIF(cresult != -1, (a, b, c, d, e, f) => a.CRESULT == cresult)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, e, f) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(cmoLot != "", (a, b, c, d, e, f) => (SqlFunc.IsNull(a.CMO_LOT, "")).Contains(cmoLot))
                    .WhereIF(userId != 0, (a, b, c, d, e, f, g, u) => u.CUSER_ID == userId)//用户有关联工序，则只查用户关联工序的数据
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        //CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, g.CUST_CODE),
                        a.CSHIFT,
                        a.CINSPECT_QTY,
                        a.CSUBMIT_QTY,
                        a.CINSPECT_TIME,
                        a.CRESULT,
                        a.CREMARK,
                        a.CCHECK_TIME,
                        a.CSTATUS,
                        a.CNO,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = c.CITEM_NO,
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        CCHECK_DISPLAY_NAME = e.CDISPLAY_NAME,
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,
                        CMO_LOT = SqlFunc.IsNull(a.CMO_LOT, a.CSCAN_BARCODE)
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Datas = datas;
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
