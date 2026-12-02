using CI.Base.Core.ExtensionUtils;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SharpYaml.Serialization.Logging;
using Spire.Xls;
using SqlSugar;
using System.Data;
using System.Text;


namespace CI.Server.Plugins.PCB.Package.JYDZ.Bll
{


    public class PackageServ    
    {
        private SqlSugarClient _db;

        private PKgCommon _pkgComm;
        public PackageServ(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 生成内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <param name="pkgRuleInfo"></param>
        /// <returns></returns>
        public async Task<List<TemplateTagDto>> MakeNewInPackage(PkgBaseInfo pkgInfo, TBL_SFC_PACKAGE_RULE pkgRuleInfo)
        {
           
            // 1.内包数量
            int pkgCount = (pkgInfo.Qty - 1) / pkgRuleInfo.CQTY_IN + 1;

            List<TBL_SFC_PACKAGE> pkgList = new List<TBL_SFC_PACKAGE>();
            //List<TBL_SFC_PACKAGE_LOG> pkgLogList = new List<TBL_SFC_PACKAGE_LOG>();
            List<TBL_SFC_PACKAGE_EXTEND> pkgExList = new List<TBL_SFC_PACKAGE_EXTEND>();

            long itemId = 0;

            // 取产品ID            

            //根据产品编号取
            itemId = await _db.Queryable<TBL_BD_ITEM>().Where(p => p.CITEM_NO.Equals(pkgInfo.ItemNo) && p.CITEM_VERSION.Equals(pkgInfo.ItemVersion))
                .Select(p=>p.CID).FirstAsync();

            if (itemId == 0)
            { 
                throw new Exception($"产品编号：{pkgInfo.ItemNo}不存在");
            }

            _pkgComm = new PKgCommon(_db);

            string barcode = "",seqNumber = "";
            string templateNo = "";

            string rjn = "";

            int qty = 0;
            int isEndBox = 0;

            bool isScanSetBarcode = false;
          


            List<string> barcodeList=  new List<string>();
            List<string> rjnCodeList = new List<string>();// 396专用

            if (pkgInfo.SetList != null && pkgInfo.SetList.Count > 0)
            {
                isScanSetBarcode = true;
            }

            // 取序号的编码规则名称

            if (pkgInfo.CustCode == "396")
            {
                barcodeList = BuildRID_396(pkgInfo, pkgCount);
                rjnCodeList = BuildRJN_396(pkgInfo, pkgCount);
            }
            else
            {
                barcodeList = _pkgComm.BuildCode("Default", pkgCount);
            }

            long pkgId = 0;

            long templateId = 0;
            // 获取绑定的标签模板编号
            templateNo = _pkgComm.GetLabelTemplate("PackageInner", itemId, pkgInfo.CustCode,out templateId);

            TBL_SFC_PACKAGE pkgMain = new TBL_SFC_PACKAGE();
            TBL_SFC_PACKAGE_EXTEND pkgEx = new TBL_SFC_PACKAGE_EXTEND();
            VM_PACKAGE vPkg;

            for (int i = 0; i < pkgCount; i++)
            {
                qty = pkgInfo.Qty - i * pkgRuleInfo.CQTY_IN;
               seqNumber  = barcodeList[i];

                qty = qty >= pkgRuleInfo.CQTY_IN ? pkgRuleInfo.CQTY_IN : qty;

                isEndBox = qty >= pkgRuleInfo.CQTY_IN ? 0 : 1;
                pkgMain = CreatePackageInfo(pkgInfo, 1, itemId, qty, seqNumber, templateNo, templateId);
                pkgList.Add(pkgMain);
                pkgId = pkgList[i].CID;

                if (pkgInfo.CustCode == "396")
                { 
                    rjn = rjnCodeList[i];
                }

                pkgEx = CreatePackageExtend(pkgInfo, pkgId, 1, isEndBox, barcode, rjn);

                //vPkg = pkgMain + pkgEx;
                //barcode = 生成barcode；
                //    pkgMain.CBARCODE = barcode;

                pkgExList.Add(pkgEx);

                if (isScanSetBarcode)
                {
                    // 扫set码转包
                    SetInnerPkgIdForSets(pkgInfo.SetList, i, pkgRuleInfo.CQTY_IN, pkgId, pkgInfo.PcsPerSet);
                }
            }

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                await _db.Insertable<TBL_SFC_PACKAGE>(pkgList).ExecuteCommandAsync();
                // 插入扩展表
                await _db.Insertable<TBL_SFC_PACKAGE_EXTEND>(pkgExList).ExecuteCommandAsync();

                // 保存set条码
                if (isScanSetBarcode)
                {
                    await _db.Insertable<TBL_SFC_PACKAGE_SET>(pkgInfo.SetList).ExecuteCommandAsync();
                }

                await _db.CommitTranAsync();

                List<TemplateTagDto> tagList = await _pkgComm.GetPrinterTags(pkgInfo.PrintPkgType, pkgList, pkgExList,-1);
                return tagList;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存内包异常：{ex.Message}");
            }
        }
         
        /// <summary>
        /// 生成内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public async Task<List<TemplateTagDto>> MakeCommonPackage(CommonPkgInitDto pkgInfo)
        {

            TBL_SFC_PACKAGE_RULE pkgRuleInfo = pkgInfo.PkgRuleInfo;

            //根据产品编号取
            long itemId = await GetItemId(pkgInfo.ItemNo, pkgInfo.ItemVersion, pkgInfo.OrderNo);

            pkgInfo.ItemId = itemId;

            _pkgComm = new PKgCommon(_db);

            List<FullPkgDto> fPkgList = _pkgComm.SubPackage(pkgInfo);

            List<TBL_SFC_PACKAGE> pkgList = fPkgList.Select(p => p.PkgMain).ToList();
            List<TBL_SFC_PACKAGE_EXTEND> pkgExList = fPkgList.Select(p => p.PkgExtend).ToList();

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                await _db.Insertable<TBL_SFC_PACKAGE>(pkgList).ExecuteCommandAsync();
                // 插入扩展表
                await _db.Insertable<TBL_SFC_PACKAGE_EXTEND>(pkgExList).ExecuteCommandAsync();

                await _db.CommitTranAsync();

                List<TemplateTagDto> tagList = await _pkgComm.GetPrinterTags(pkgInfo.PrintPkgType, pkgList, pkgExList,pkgInfo.Rohs);


                return tagList;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存包装异常：{ex.Message}");
            }
        }

        private async Task<long> GetItemId(string itemNo, string itemVersion, string orderNo)
        {
            long? itemId = 0;

            if (!string.IsNullOrEmpty(orderNo))
            {
                itemId = await _db.Queryable<TBL_MO>().Where(p=>p.CORDER_NO.Equals(orderNo)).Select(p=>p.CITEM_ID).FirstAsync();
            }
            else
            {
                itemId = await _db.Queryable<TBL_BD_ITEM>().Where(p => p.CITEM_NO.Equals(itemNo) && p.CITEM_VERSION.Equals(itemVersion))
                    .Select(p => p.CID).FirstAsync();
            }



            return itemId.Value;

        }


        /// <summary>
        /// 生成内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <param name="pkgRuleInfo"></param>
        /// <returns></returns>
        public async Task<List<TemplateTagDto>> MakeNewInPackageByScanSet(PkgBaseInfo pkgInfo, TBL_SFC_PACKAGE_RULE pkgRuleInfo)
        {

           return await MakeNewInPackage(pkgInfo,pkgRuleInfo);
        }
        /// <summary>
        /// 生成新外箱
        /// </summary>
        /// <param name="pkgInfo">内包数据</param>
        /// <param name="pkgRuleInfo">规则</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<TemplateTagDto>> MakeNewOutPackage(PkgBaseInfo pkgInfo, TBL_SFC_PACKAGE_RULE pkgRuleInfo)
        {
            // 1.外箱数量
             int pkgCount = (pkgInfo.Qty - 1) / pkgRuleInfo.CQTY_OUT + 1;
            //int pkgCount = 1;

            List<TBL_SFC_PACKAGE> pkgList = new List<TBL_SFC_PACKAGE>();
            //List<TBL_SFC_PACKAGE_LOG> pkgLogList = new List<TBL_SFC_PACKAGE_LOG>();
            List<TBL_SFC_PACKAGE_EXTEND> pkgExList = new List<TBL_SFC_PACKAGE_EXTEND>();

            long itemId = 0;
            itemId = pkgInfo.ItemId;
            if (itemId == 0)
            {
                throw new Exception($"产品编号：{pkgInfo.ItemNo}不存在");
            }

            _pkgComm = new PKgCommon(_db);

            string seqNumber = "";//序号
            string templateNo = "";//标签模板编号
            string barcode = "";//外箱标签
            TBL_SFC_PACKAGE pkgMain = new TBL_SFC_PACKAGE();//外箱主表
            TBL_SFC_PACKAGE_EXTEND pkgEx = new TBL_SFC_PACKAGE_EXTEND();//外箱扩展表
            VM_PACKAGE vPkg;//外箱主+外箱扩展
            List<string> sqlList = new List<string>();//存储内包批量修改对应外箱CID的sql

            string rjn = "";
            int qty = 0;
            int isEndBox = 0;

            PKgCommon common = new PKgCommon(_db);

            //保存模板id
            long templateId = 0;
            //获取绑定的标签模板编号
            templateNo = _pkgComm.GetLabelTemplate("PackageOuter", itemId, pkgInfo.CustCode, out templateId);

            //外箱标签列表
            CommonPkgInitDto result = new CommonPkgInitDto();
            VM_PACKAGE tmpPkg = common.TransferPackage(pkgInfo.FirstPkgInfo);
            tmpPkg.CTEMP_ID = templateId;
            tmpPkg.CTEMP_NO = templateNo;
            //外箱标签列表
            result.OutPkgTagList = await _pkgComm.GetTemplateTags(tmpPkg, -1);
            //取barocde 外箱编码规则
            string barcodeRuleName = _pkgComm.GetBarCodeRule(result.OutPkgTagList[0].TagList);


            List<string> seqNumberList = new List<string>();
            List<string> rjnCodeList = new List<string>();// 396专用            
            if (pkgInfo.CustCode == "396")
            {
                seqNumberList = BuildRID_396(pkgInfo, pkgCount);
                rjnCodeList = BuildRJN_396(pkgInfo, pkgCount);
            }
            else
            {
                // 生成序号
                // barcodeList = _pkgComm.BuildCode("Default", pkgCount);
                              
                //生成外箱序号
                seqNumberList = _pkgComm.BuildCode(barcodeRuleName, pkgCount);
            }

           

            long pkgId = 0;
            int boxCount = 0;

			//内包数量
			int inpkgQty = pkgInfo.InPkgList.Count;
            int qtyPerOutPkg = pkgRuleInfo.CQTY_OUT;

			for (int i = 0; i < pkgCount; i++)
            {
				//qty = pkgInfo.Qty - i * pkgRuleInfo.CQTY_IN;
				// boxCount = pkgInfo.InPkgList.Count;//内箱数


				//qty = qty >= pkgRuleInfo.CQTY_IN ? pkgRuleInfo.CQTY_IN : qty;

				//isEndBox = pkgInfo.InPkgList.Count >= pkgRuleInfo.CQTY_OUT ? 0 : 1;//是否尾箱

				// qty = (int)pkgInfo.InPkgList.Sum(p => p.CQTY);//总数


			
				// 待装箱的内包数量
				boxCount = inpkgQty - i * qtyPerOutPkg;

				seqNumber = seqNumberList[i];

				boxCount = boxCount >= qtyPerOutPkg ? qtyPerOutPkg : boxCount;

				isEndBox = boxCount >= qtyPerOutPkg ? 0 : 1;//判断是否尾箱

                // 外箱的pcs/set数
                qty = GetInpkgQty(i,pkgInfo.InPkgList, qtyPerOutPkg);

				//外箱主表
				pkgMain = CreatePackageInfo(pkgInfo, 2, itemId, qty, seqNumber, templateNo, templateId);
               
                pkgId =pkgMain.CID;

                if (pkgInfo.CustCode == "396")
                {
                    rjn = rjnCodeList[i];
                }

                //外箱扩展表
                pkgEx = CreatePackageExtend(pkgInfo, pkgId, qty, isEndBox, seqNumber, rjn);
                
                //修改内包信息
                SetInPkgParentId(i, pkgId, pkgInfo, pkgInfo.PkgRuleInfo.CQTY_OUT, pkgInfo.FirstPkgInfo);

                //生成外箱标签
                barcode = common.MakeBarcode(barcodeRuleName, pkgMain, pkgEx);
                pkgMain.CBARCODE = barcode;

                
                pkgList.Add(pkgMain);
                pkgExList.Add(pkgEx);
            }
            foreach (var item in pkgInfo.InPkgList)
            { 
                sqlList.Add($"update TBL_SFC_PACKAGE set CPARENT_ID={item.CPARENT_ID} where CID={item.CID}");
            }

            string sql = string.Join(";", sqlList);

            try
            {
                await _db.BeginTranAsync();

                // 插入主表
                await _db.Insertable<TBL_SFC_PACKAGE>(pkgList).ExecuteCommandAsync();
                // 插入扩展表
                await _db.Insertable<TBL_SFC_PACKAGE_EXTEND>(pkgExList).ExecuteCommandAsync();

                if (sqlList.Count > 0)
                {
                    await _db.Ado.ExecuteCommandAsync(sql);
                }
                    
                await _db.CommitTranAsync();

                List<TemplateTagDto> tagList =  await _pkgComm.GetPrinterTags("OnlyOutter", pkgList, pkgExList,-1);
                return tagList;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存外箱异常：{ex.Message}");
            }
        }

		private int GetInpkgQty(int outPkgIndex, List<VM_PACKAGE> inPkgList, int inPkgQty)
		{
			int startIdx = outPkgIndex * inPkgQty;
			int qty = 0;
			int i = 0;
			while (i < inPkgQty)
			{
				if (startIdx < inPkgList.Count)
				{
					qty += (int)inPkgList[startIdx].CQTY;
				}

				startIdx++;
				i++;

			}

			return qty;
		}
		/// <summary>
		/// 重新设置内包数据
		/// </summary>
		/// <param name="outPkgIndex"></param>
		/// <param name="outPkgId"></param>
		/// <param name="pkgInfo"></param>
		/// <param name="inPkgQty"></param>
		/// <param name="FirstPkgInfo">首包数据</param>
		private void SetInPkgParentId(int outPkgIndex,long outPkgId, PkgBaseInfo pkgInfo,int inPkgQty, VM_PACKAGE FirstPkgInfo)
        {
            int startIdx = outPkgIndex*inPkgQty;
            for (int i = startIdx; i < inPkgQty; i++)
            {
                if(i< pkgInfo.InPkgList.Count)
                {
                    pkgInfo.InPkgList[i].CPARENT_ID = outPkgId;//统一为外箱CID
                    pkgInfo.InPkgList[i].CCYCLE = FirstPkgInfo.CCYCLE;//统一为首包的周期
                    pkgInfo.InPkgList[i].CCYCLE_DATE = FirstPkgInfo.CCYCLE_DATE;//统一为首包周期时间
                }
                
            }
        }

        public async Task<VM_PACKAGE> GetInPkgInfoByBarcode(string barcode)
        { 
            var info = await _db.Queryable<VM_PACKAGE>().Where(p=>p.CBARCODE.Equals(barcode)).FirstAsync();
            if (info == null)
            {
                throw new Exception($"内包条码{barcode}不存在");
            }

            return info;
        }

        public async Task<TBL_SFC_PACKAGE_SET> GetSetInfoByBarcode(string barcode)
        {
            var info = await _db.Queryable<TBL_BD_LOT_BARCODE>().Where(p => p.CBARCODE.Equals(barcode)).FirstAsync();
            if (info == null)
            {
                throw new Exception($"Set码{barcode}不存在");
            }

            // 判断是否已包装
            string sql = $@"select b.CBARCODE as CBARCODE_IN,b.CSTATUS AS CSTATUS_IN
 from TBL_SFC_PACKAGE_SET a join TBL_SFC_PACKAGE b on a.CPKG_ID=b.CID
 where a.CBARCODE='{barcode}'";

            DataTable dt = await _db.Ado.GetDataTableAsync(sql);

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["CSTATUS_IN"].ToString() == "PACKAGE_BARCODE_STATUS_1")
                {
                    throw new Exception($"set码：{barcode}已装包，所属内包条码：{dt.Rows[0]["CBARCODE_IN"].ToString()}");
                }
            }


            TBL_SFC_PACKAGE_SET setInfo = new TBL_SFC_PACKAGE_SET
            {
                CBARCODE = barcode,
                CCLEAR_CODE = info.CCLEAR_CODE,
                CCUST_CODE = info.CCUST_CODE,
                CCYCLE_CODE = info.CCYCLE_CODE,
                CITEM_NO = info.CITEM_NO,
                CITEM_VERSION = info.CITEM_VERSION,
                CTYPE = info.CTYPE,
                CLOT_ID = info.CLOT_ID
            };

            return setInfo;
        }

        private void SetInnerPkgIdForSets(List<TBL_SFC_PACKAGE_SET> setList,int pkgIdx,int pcsPerPkg, long pkgId,int pcsPerSet)
        {
            string barcodeType = setList[0].CTYPE;

            // set数,如果扫描的是set码，需要换算成set数量
            int setCount = pcsPerPkg / pcsPerSet;

            // set开始序号
            int startIdx = pkgIdx * setCount;

            if (barcodeType == "PCS")
            { 
                // 如果扫描的是pcs码,不需要换算成set
                setCount = pcsPerPkg;
                startIdx = pkgIdx * pcsPerPkg;
            }

            int endIdx = startIdx+setCount;

            for (int i = startIdx; i < endIdx; i++)
            {
                if (i < setList.Count)
                {
                    setList[i].CPKG_ID = pkgId;
                }
            }
        }


        private TBL_SFC_PACKAGE CreatePackageInfo(PkgBaseInfo pkgInfo,int level, long  itemId,int pkgQty,string seqNumber, string labelTemplateCodeN,long templateId)
        {
            TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();

            entityN.CUSER_CREATED = pkgInfo.OpUser;
            entityN.CUSER_MODIFIED = pkgInfo.OpUser;

            entityN.CORDER_ID = pkgInfo.WorkFlowId;
            entityN.CORDER_NO = pkgInfo.WorkFlowNo;
            entityN.CSEQ_NUMBER = seqNumber;
            entityN.CBARCODE = "";
            entityN.CITEM_ID = itemId;
            entityN.CLEVEL = level;
            entityN.CQTY = pkgQty;
            entityN.CCYCLE = pkgInfo.FirstPkgInfo.CCYCLE;//首包的周期
            entityN.CREMARK = pkgInfo.Cycle;
            entityN.CBATCH_NUMBER = pkgInfo.LotNo;//批次
            entityN.CPACKING_TIME = pkgInfo.PrintTime;
            entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
            entityN.CUSER_CREATED = pkgInfo.OpUser;
            entityN.CDATETIME_CREATED = pkgInfo.PrintTime;
            entityN.CDATETIME_MODIFIED = pkgInfo.PrintTime;
            //entityN.CREMARK = model.CREMARK;
            entityN.CCUSTOMER_CODE =pkgInfo.CustCode;//客户代码
            entityN.CITEM_CODE = pkgInfo.ItemNo;
            entityN.CITEM_NAME =pkgInfo.ItemNo;
            entityN.CCUSTOMER_ITEM_NO = pkgInfo.CustomerMatlNo;//客户料号
            entityN.CCUSTOMER_ITEM_NAME =pkgInfo.CustomerMatlNo;
            entityN.CLABEL_TEMPLATE_NO = labelTemplateCodeN;//标签模板
            entityN.CMO_ID ="";
            entityN.CPARAM_VALUE = "";
            entityN.XOUT = "";
            entityN.CSALES_ORDER = pkgInfo.SaleOrderNo;
            entityN.CTEMP_NO = labelTemplateCodeN;
            entityN.CTEMP_ID = templateId;
            if (level == 2)//外箱重量
            {
                entityN.CWEIGHT = pkgInfo.CWEIGHT;
                entityN.CEND_BOX_WEIGHT = 0;// 尾数箱重量（前端输入）
            }

            return entityN;

        }

        private TBL_SFC_PACKAGE_LOG CreatePackageLog(PkgBaseInfo pkgInfo,string barcode)
        {
            TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
            logN.CBARCODE = barcode;
            // 确认该字段的意义
            logN.COPERATE_TYPE = 6;
            logN.CDATETIME_CREATED = pkgInfo.PrintTime;
            logN.CUSER_CREATED = pkgInfo.OpUser;
            logN.CUSER_MODIFIED = pkgInfo.OpUser;
            logN.CREMARK = "内箱标签";
            return logN;
        }

        private TBL_SFC_PACKAGE_EXTEND CreatePackageExtend(PkgBaseInfo pkgInfo, long pkgId, int boxCount,int isEndBox,string rId,string rjn30)
        {
            TBL_SFC_PACKAGE_EXTEND pkgEx = new TBL_SFC_PACKAGE_EXTEND();

            pkgEx.CUSER_CREATED = pkgInfo.OpUser;
            pkgEx.CUSER_MODIFIED = pkgInfo.OpUser;

            pkgEx.CPKG_ID =pkgId;
			pkgEx.CROHS = pkgInfo.CROHS;//首包环保标识

			pkgEx.CLOT_NO = pkgInfo.FirstPkgInfo.CLOT_NO;
            pkgEx.CBOX_COUNT = boxCount;//数量
            pkgEx.CDELIVERY_BILL_NO = "";
          
            pkgEx.CIS_END_BOX = isEndBox;//尾箱数
            pkgEx.CCUSTOMER_MODEL = pkgInfo.FirstPkgInfo.CCUSTOMER_MODEL;//客户型号
            pkgEx.CRID = rId;
            pkgEx.CRJN30 = rjn30;

            pkgEx.CITEM_NO = pkgInfo.FirstPkgInfo.CITEM_NO;//pkgInfo.FirstPkgInfo.CITEM_NO;//首包的（MPN）
            pkgEx.CITEM_VERSION= pkgInfo.FirstPkgInfo.CITEM_VERSION;//首包的版本

			pkgEx.CPO_NUMBER = pkgInfo.FirstPkgInfo.CPO_NUMBER;//首包客户单号
            
            pkgEx.REFERENCE_NUMBER = pkgInfo.FirstPkgInfo.REFERENCE_NUMBER;//首包订单备注
            pkgEx.CCYCLE_DATE= pkgInfo.FirstPkgInfo.CCYCLE_DATE;//首包
            pkgEx.CORDER_MEMO = pkgInfo.FirstPkgInfo.CORDER_MEMO;//首包销售订单备注
            pkgEx.CPN = pkgInfo.FirstPkgInfo.CPN;//首包P/N
            pkgEx.CFULL_ITEM = pkgInfo.FullItem;//首包的MPN
            pkgEx.CPROD_DATE = pkgInfo.FirstPkgInfo.CPROD_DATE;
            pkgEx.CJIXING = pkgInfo.FirstPkgInfo.CJIXING;//机型
            //pkgEx.SALES_ORDER = pkgInfo.SaleOrderNo;


            if (pkgInfo.CustCode == "396")
            {
                Transfer396PkgExtend(pkgEx, pkgInfo);
            }

            return pkgEx;
        }

        private List<string> BuildRID_396(PkgBaseInfo pkgInfo, int qty)
        {
            List<string> codeList = new List<string>();
           
            List<string> seqList = _pkgComm.BuildCode("396-RID-Seq",qty);

            string codeStr = "";

            string firstLetter = pkgInfo.PkgType == 1 ? "S" : "B";
            for (int i = 0; i < qty; i++)
            {
                codeStr = $"{firstLetter}4059{pkgInfo.LotNo}{seqList[i]}";
                codeList.Add(codeStr);
            }

            return codeList;
        }

        private List<string> BuildRJN_396(PkgBaseInfo pkgInfo, int qty)
        {
            List<string> codeList = new List<string>();

            List<string> seqList = _pkgComm.BuildCode("396-RJN-Seq", qty);

            string codeStr = "";

            string cycle = pkgInfo.Cycle;

            string channelNo = ((PkgInfo396)pkgInfo).ChannelNo;

            if (pkgInfo.Cycle.Length == 4)
            {
                cycle = $"20{pkgInfo.Cycle}";
            }
            for (int i = 0; i < qty; i++)
            {
                codeStr = $"{pkgInfo.CustomerMatlNo}4059{channelNo}{cycle}{seqList[i]}";
                codeList.Add(codeStr);
            }

            return codeList;
        }

        private void Transfer396PkgExtend(TBL_SFC_PACKAGE_EXTEND pkgEx,PkgBaseInfo pkgInfo)
        {
            PkgInfo396 pkg396 = (PkgInfo396)pkgInfo;
            pkgEx.CCHANEL_NO = pkg396.ChannelNo;
        }


        
    }
}
