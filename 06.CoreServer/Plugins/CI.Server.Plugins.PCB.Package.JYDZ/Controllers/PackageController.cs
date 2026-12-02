using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;
using System.IO;
using CI.Server.Infrastructure.Attributes;
using Microsoft.IdentityModel.Tokens;
using SharpYaml.Tokens;
using System.Collections.Generic;
using System.Security.Cryptography;
using Yitter.IdGenerator;
using NPOI.SS.Formula.Functions;
using System.Diagnostics.Metrics;
using CI.Server.Plugins.PCB.Package.JYDZ;
using CI.Server.Plugins.PCB.Package.JYDZ.Bll;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 包装服务
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class PackageController : BaseRepository<TBL_BD_ITEM>
    {
        public PackageController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 保存396内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Save396InPackage(PkgInfo396 pkgInfo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (pkgInfo.PkgRuleInfo == null)
                {
                    throw new Exception("包装规则不能为空");
                }

                if (pkgInfo.Qty == 0)
                {
                    throw new Exception("数量必须大于0");
                }

                if (pkgInfo.SetList == null || pkgInfo.SetList.Count == 0)
                {
                    if (pkgInfo.Qty > pkgInfo.BalanceInPkg)
                    {
                        throw new Exception($"包装数量不能大于包装工序结存数量（{pkgInfo.BalanceInPkg}）");
                    }
                }

                if (pkgInfo.LotNo.Length != 6)
                {
                    throw new Exception($"批次号{pkgInfo.LotNo}错误，格式如：yyMMdd");
                }

                //bool flag = DateTime.TryParse("20" + pkgInfo.LotNo, out DateTime tmpDate);
                //if (!flag)
                //{
                //    throw new Exception($"批次号{pkgInfo.LotNo}错误，格式如：yyMMdd");
                //}

                //pkgInfo.OpUser = CurrentUserName;
                pkgInfo.PrintTime = DateTime.Now;
                

                using (var db = DBProvider.MainDB)
                {

                    PackageServ serv = new  PackageServ(db);
                    rst.Datas = await serv.MakeNewInPackage(pkgInfo, pkgInfo.PkgRuleInfo);
                }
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
        /// 保存扫码包装
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveScanSetInPackage(PkgInfo396 pkgInfo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (pkgInfo.PkgRuleInfo == null)
                {
                    throw new Exception("包装规则不能为空");
                }

                if (pkgInfo.SetList.Count == 0)
                {
                    throw new Exception("Set数量必须大于0");
                }

                //if (pkgInfo.Qty > pkgInfo.BalanceInPkg)
                //{
                //    throw new Exception($"包装数量不能大于包装工序结存数量（{pkgInfo.BalanceInPkg}）");
                //}

                if (pkgInfo.LotNo.Length != 6)
                {
                    throw new Exception($"批次号{pkgInfo.LotNo}错误，格式如：yyMMdd");
                }

                //bool flag = DateTime.TryParse("20" + pkgInfo.LotNo, out DateTime tmpDate);
                //if (!flag)
                //{
                //    throw new Exception($"批次号{pkgInfo.LotNo}错误，格式如：yyMMdd");
                //}

                //pkgInfo.OpUser = CurrentUserName;
                pkgInfo.PrintTime = DateTime.Now;


                using (var db = DBProvider.MainDB)
                {

                    PackageServ serv = new PackageServ(db);
                    rst.Datas = await serv.MakeNewInPackage(pkgInfo, pkgInfo.PkgRuleInfo);
                }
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
        /// 通用包装保存
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveCommonPackage(CommonPkgInitDto pkgInfo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (pkgInfo.PkgQty == 0)
                {
                    throw new Exception("请输入要包装的数量");
                }

                if (pkgInfo.InPkgTagList == null || pkgInfo.InPkgTagList.Count == 0)
                {
                    throw new Exception("内包标签不能为空");
                }

                if (pkgInfo.OutPkgTagList == null || pkgInfo.OutPkgTagList.Count == 0)
                {
                    throw new Exception("外箱标签不能为空");
                }

                // 验证内包标签
                //VerfiyTagValue(pkgInfo.InputTagList,1);

                // 验证外箱标签
                //VerfiyTagValue(pkgInfo.OutPkgTagList[0].TagList, 2);

                // 标签赋值
                SetPackageTageValue(pkgInfo);

                //bool flag = DateTime.TryParse("20" + pkgInfo.LotNo, out DateTime tmpDate);
                //if (!flag)
                //{
                //    throw new Exception($"批次号{pkgInfo.LotNo}错误，格式如：yyMMdd");
                //}

                //pkgInfo.OpUser = CurrentUserName;
                pkgInfo.PrintTime = DateTime.Now;


                using (var db = DBProvider.MainDB)
                {

                    PackageServ serv = new PackageServ(db);
                    rst.Datas = await serv.MakeCommonPackage(pkgInfo);
                }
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
        /// 保存396内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Save396OutPackage(PkgInfo396 pkgInfo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (pkgInfo.PkgRuleInfo == null)
                {
                    throw new Exception("包装规则不能为空");
                }

                if (pkgInfo.InPkgList.Count == 0)
                {
                    throw new Exception("请先扫描内包条码");
                }

                if (pkgInfo.InPkgList.Count > pkgInfo.PkgRuleInfo.CQTY_OUT)
                {
                    throw new Exception($"内包数量不能大于{pkgInfo.PkgRuleInfo.CQTY_OUT}）");
                }

                //pkgInfo.OpUser = CurrentUserName;
                pkgInfo.PrintTime = DateTime.Now;

                SetPkgInfo(pkgInfo);
               
                //InPkgInitDto dto = new InPkgInitDto();
                using (var db = DBProvider.MainDB)
                {
                    //根据工单号获取产品订单信息
                    //var rs = await db.Ado.GetDataSetAllAsync($@"exec SP_ERP_GET_ORDER_AND_BALANCE_BY_ORDER_NO '{pkgInfo.CORDER_NO}'");
                    //if (rs == null || rs.Tables.Count != 2)
                    //{
                    //    throw new Exception("未查询到订单和结存信息，请核对产品编号");
                    //}               
                    //if (rs.Tables[1].Rows.Count == 0)//|| rs.Tables[1].Rows[0]["QTY_BACKLOG"] == DBNull.Value
                    //{
                    //    throw new Exception("未查询到该产品的订单信息");
                    //}
                    //dto.OrderList = rs.Tables[1];

                    PackageServ serv = new PackageServ(db);
                    //生成新的外箱
                    rst.Datas = await serv.MakeNewOutPackage(pkgInfo, pkgInfo.PkgRuleInfo);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        ///// <summary>
        ///// 内包合箱
        ///// </summary>
        ///// <param name="pkgInfo"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<FunctionResult> SaveInOutPackage(PkgInfo396 pkgInfo)
        //{
        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {
        //        if (pkgInfo.PkgRuleInfo == null)
        //        {
        //            throw new Exception("包装规则不能为空");
        //        }

        //        if (pkgInfo.InPkgList.Count == 0)
        //        {
        //            throw new Exception("请先扫描内包条码");
        //        }

        //        if (pkgInfo.InPkgList.Count > pkgInfo.PkgRuleInfo.CQTY_OUT)
        //        {
        //            throw new Exception($"内包数量不能大于{pkgInfo.PkgRuleInfo.CQTY_OUT}）");
        //        }

        //        //pkgInfo.OpUser = CurrentUserName;
        //        pkgInfo.PrintTime = DateTime.Now;

        //        SetPkgInfo(pkgInfo);

        //        using (var db = DBProvider.MainDB)
        //        {
        //            PackageServ serv = new PackageServ(db);
        //            rst.Datas = await serv.MakeNewOutPackage(pkgInfo, pkgInfo.PkgRuleInfo);
        //        }
        //        rst.Success = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message;
        //    }
        //    return rst;
        //}
        /// <summary>
        /// 扫描内包装箱
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ScanInPkgBarcode(ScanInPkgDto dto)
        {
            VM_PACKAGE firstPkg = dto.FirstPkgInfo;
            string barcode = dto.Barcode;
            TBL_SFC_PACKAGE_RULE pkgRule = dto.PkgRuleInfo;

            VM_PACKAGE thisPkg = null;

            bool isFirst = false;

            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(barcode))
                {
                    throw new Exception("请扫描内包条码");
                }

                bool flag = false;

                using (var db = DBProvider.MainDB)
                {
                    PackageServ serv = new PackageServ(db);
                    //判断
                    thisPkg = await serv.GetInPkgInfoByBarcode(barcode);
                    if (thisPkg.CPARENT_ID != 0)
                    {
                        throw new Exception($"该内包条码已装箱，外箱条码：{thisPkg.CBARCODE}");
                    }
                    if (thisPkg.CLEVEL != 1)
                    {
                        throw new Exception($"该条码不是内包条码");
                    }

                    //判断首包是否为空,为空本次请求为首包内包的数据
                    if (firstPkg == null)
                    {
                        firstPkg = thisPkg;
                        dto.FirstPkgInfo = firstPkg;
                        isFirst = true; 
                    }

                    dto.ThisPkgInfo = thisPkg;

                    if (isFirst)
                    {
                        PKgCommon comm = new PKgCommon(db);
                        dto.PkgRuleInfo = await comm.GetPkgRuleInfo(firstPkg.CITEM_NO, firstPkg.CCUSTOMER_CODE);
                    }
                }

                if (dto.PkgRuleInfo == null)
                {
                    throw new Exception("操作错误，包装规则不能为空，刷新后重试");
                }

                // 验证规则
                flag = VerifyPkgRule(firstPkg, thisPkg, dto.PkgRuleInfo, out string msg);

                ////把所有内包的周期替换成扫描的首包内包的周期
                //dto.ThisPkgInfo.CCYCLE = firstPkg.CCYCLE;
                //dto.ThisPkgInfo.CCYCLE_DATE = firstPkg.CCYCLE_DATE;

                if (!flag)
                {
                    throw new Exception(msg);
                }

                rst.Datas = dto;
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
        /// 扫描set码装包
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ScanSetBarcode(ScanSetBarcodeDto dto)
        {
            TBL_SFC_PACKAGE_SET firstSet = dto.FirstSetInfo;
            string barcode = dto.Barcode;
            TBL_SFC_PACKAGE_RULE pkgRule = dto.PkgRuleInfo;

            TBL_SFC_PACKAGE_SET thisSet = null;

            FunctionResult rst = new FunctionResult();

            bool isFirst = false;
            try
            {
                if (string.IsNullOrEmpty(barcode))
                {
                    throw new Exception("请扫描Set码");
                }

                bool flag = false;



                using (var db = DBProvider.MainDB)
                {
                    PackageServ serv = new PackageServ(db);
                    thisSet = await serv.GetSetInfoByBarcode(barcode);

                    if (firstSet == null)
                    {
                        firstSet = thisSet;
                        dto.FirstSetInfo = firstSet;
                        isFirst = true;
                    }

                    dto.ThisSetInfo = thisSet;

                    if (isFirst)
                    {
                        // 第一次扫描条码
                        ErpDataSource source = new ErpDataSource(db, Logger);

                        InPkgInitDto initdto = await source.GetOrderAndBalanceByOrderNo(firstSet.CLOT_ID);

                        // 获取包装规则
                        string fullItemNo = initdto.OrderList.Rows[0]["ITEM_NO"].ToString();
                        string custCode = initdto.OrderList.Rows[0]["CUST_CODE"].ToString();

                        PKgCommon common = new PKgCommon(db);
                        dto.PkgRuleInfo = await common.GetPkgRuleInfo(fullItemNo, custCode);
                        dto.BalanceInfo = initdto.BalanceInfo;
                        dto.OrderList = initdto.OrderList;
                    }
                }

                if (dto.PkgRuleInfo == null)
                {
                    throw new Exception("操作错误，包装规则不能为空，刷新后重试");
                }

                // 验证规则
                flag = VerifyPkgRule(firstSet, thisSet, dto.PkgRuleInfo, out string msg);

                if (!flag)
                {
                    throw new Exception(msg);
                }

                rst.Datas = dto;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        private void SetPkgInfo(PkgInfo396 pkgInfo)
        {
            //pkgInfo.OpUser = CurrentUserName;
            pkgInfo.PrintTime = DateTime.Now;
            if (pkgInfo.InPkgList[0].CORDER_ID == null)
            {
                pkgInfo.WorkFlowId = 0;
            }
            else
            { 
                 pkgInfo.WorkFlowId = (long)pkgInfo.InPkgList[0].CORDER_ID;
            }
           
            pkgInfo.WorkFlowNo = pkgInfo.InPkgList[0].CORDER_NO;
            pkgInfo.ItemNo = pkgInfo.InPkgList[0].CITEM_NO;
            pkgInfo.ItemVersion = pkgInfo.InPkgList[0].CITEM_VERSION;

            if (pkgInfo.InPkgList[0].CITEM_ID == null)
            {
                pkgInfo.ItemId = 0;
            }
            else
            {
                pkgInfo.ItemId = (long)pkgInfo.InPkgList[0].CITEM_ID;
            }

            pkgInfo.CustCode = pkgInfo.InPkgList[0].CCUSTOMER_CODE;
            pkgInfo.CustomerMatlNo = pkgInfo.InPkgList[0].CCUSTOMER_ITEM_NO;
            pkgInfo.CustomerModel = pkgInfo.InPkgList[0].CCUSTOMER_MODEL;
            pkgInfo.PONumber = pkgInfo.InPkgList[0].CPO_NUMBER;
            pkgInfo.SaleOrderNo = pkgInfo.InPkgList[0].CSALES_ORDER;
            pkgInfo.Cycle = pkgInfo.InPkgList[0].CCYCLE;
            pkgInfo.Qty = pkgInfo.InPkgList.Count;
            pkgInfo.LotNo = pkgInfo.InPkgList[0].CLOT_NO;
            pkgInfo.FullItem = pkgInfo.InPkgList[0].CFULL_ITEM;
            


            pkgInfo.PkgType = 2;
            if (pkgInfo.CustCode == "396")
            {
                pkgInfo.ChannelNo = "0";
            }

            //pkgInfo.Rohs = pkgInfo.InPkgList[0].CROHS;


        }


        private bool VerifyPkgRule(VM_PACKAGE firstPkg, VM_PACKAGE thisPkg, TBL_SFC_PACKAGE_RULE pkgRule,out string msg)
        {
            bool flag = false;
            msg = "";
            if (pkgRule.CIS_MULTI_ITEM == "N")
            {
                flag = firstPkg.CITEM_NO.Equals(thisPkg.CITEM_NO);
                if (!flag)
                {
                    msg = "当前产品型号与第一次扫描的内包型号不一致";
                    return false;
                }
            }

            if (pkgRule.CIS_MULTI_ORDER == "N")
            {
                firstPkg.CORDER_NO = string.IsNullOrEmpty(firstPkg.CORDER_NO) ? "" : firstPkg.CORDER_NO;
                thisPkg.CORDER_NO = string.IsNullOrEmpty(thisPkg.CORDER_NO) ? "" : thisPkg.CORDER_NO;

                flag = firstPkg.CORDER_NO.Equals(thisPkg.CORDER_NO);
                if (!flag)
                {
                    msg = "当前产品型号与第一次扫描的内包工单不一致";
                    return false;
                }
            }

            if (pkgRule.CIS_MULTI_LOT == "N")
            {
                flag = firstPkg.CBATCH_NUMBER.Equals(thisPkg.CBATCH_NUMBER);
                if (!flag)
                {
                    msg = "当前产品型号与第一次扫描的内包批次不一致";
                    return false;
                }
            }

            if (pkgRule.CIS_MULTI_CYCLE == "N")
            {
                flag = firstPkg.CCYCLE.Equals(thisPkg.CCYCLE);
                if (!flag)
                {
                    msg = "当前产品型号与第一次扫描的内包周期不一致";
                    return false;
                }
            }

            return true;
        }

        private bool VerifyPkgRule(TBL_SFC_PACKAGE_SET firstPkg, TBL_SFC_PACKAGE_SET thisPkg, TBL_SFC_PACKAGE_RULE pkgRule, out string msg)
        {
            bool flag = false;
            msg = "";

            if (!thisPkg.CTYPE.Equals(firstPkg.CTYPE))
            {
                msg = $"当前扫描的是{thisPkg.CTYPE}码，与上次扫描的{firstPkg.CTYPE}码不一致";
                return false;
            }

            if (pkgRule.CIS_MULTI_ITEM == "N")
            {
                flag = firstPkg.CITEM_NO.Equals(thisPkg.CITEM_NO);
                if (!flag)
                {
                    msg = "当前Set产品型号与第一次扫描的set型号不一致";
                    return false;
                }
            }

            if (pkgRule.CIS_MULTI_ORDER == "N")
            {
                firstPkg.CLOT_ID = string.IsNullOrEmpty(firstPkg.CLOT_ID) ? "" : firstPkg.CLOT_ID;
                thisPkg.CLOT_ID = string.IsNullOrEmpty(thisPkg.CLOT_ID) ? "" : thisPkg.CLOT_ID;

                flag = firstPkg.CLOT_ID.Equals(thisPkg.CLOT_ID);
                if (!flag)
                {
                    msg = "当前产品型号与第一次扫描的Set工单不一致";
                    return false;
                }
            }

            

            if (pkgRule.CIS_MULTI_CYCLE == "N")
            {
                flag = firstPkg.CCYCLE_CODE.Equals(thisPkg.CCYCLE_CODE);
                if (!flag)
                {
                    msg = "当前产品型号与第一次扫描的Set周期不一致";
                    return false;
                }
            }

            return true;
        }

        private void VerfiyTagValue(List<KeyValueDto> tagList, int pkgType)
        {
            string kind = pkgType == 1 ? "内包" : "外箱";
            foreach (var item in tagList)
            {

                if (string.IsNullOrEmpty(item.Value.Trim()))
                {
                    throw new Exception($"{kind}标签：{item.Name}不能为空");
                }
            }
        }

        private void SetPackageTageValue(CommonPkgInitDto dto)
        {
            if (dto.InputTagList.Count == 0)
                return;

            KeyValueDto keyValue = new KeyValueDto();

            foreach (var item in dto.InputTagList)
            {
                 keyValue = dto.InPkgTagList[0].TagList.Find(p=>p.Id == item.Id);
                if (keyValue != null)
                { 
                    keyValue.Value = item.Value;
                }

                keyValue = dto.OutPkgTagList[0].TagList.Find(p => p.Id == item.Id);
                if (keyValue != null)
                {
                    keyValue.Value = item.Value;
                }
            }
        }

    }
}
