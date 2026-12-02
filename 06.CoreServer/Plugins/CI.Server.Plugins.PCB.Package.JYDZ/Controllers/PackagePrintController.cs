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

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 包装打印服务
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class PackagePrintController : BaseRepository<TBL_BD_ITEM>
    {
        public PackagePrintController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 离线打印：扫描工单获取信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="itemId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInfo(string orderNo, long itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(orderNo) && itemId == 0)
                {
                    rst.Content = $"工单和产品不能都为空!";
                    rst.Success = false;
                    return rst;
                }

                double MoQty = 0;
                string CCYLE = "";
                string CEND_CUSTOMER = "";
                string CMO_ID = "";
                decimal? PrintQty = 0;
                if (!string.IsNullOrEmpty(orderNo))
                {
                    TBL_MO modelMo = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == orderNo).FirstAsync();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{orderNo}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{orderNo}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    itemId = Convert.ToInt64(modelMo.CITEM_ID);

                    //根据CMO_ID 获取总数量

                    //var totalAmount = DBProvider.MainDB.Queryable<TBL_MO>()
                    // .ar(x => new { TotalAmount = x.Sum(y => y.TotalAmount) })
                    // .First();

                    //var Allcounts = DBProvider.MainDB.Queryable<TBL_MO>().Where(x => x.CMO_ID == modelMo.CMO_ID).Sum(x => x.CPLAN_QTY);//在线数量

                    //在线数量
                    VW_SFC_PACKAGE_MO_QTY RoutelModel = DBProvider.MainDB.Queryable<VW_SFC_PACKAGE_MO_QTY>().Where(x => x.CORDER_NO == modelMo.CORDER_NO).First();
                    var Allcounts = 0; //DBProvider.MainDB.Queryable<VW_ERP_WIP_ROUTES>().Where(x => x.PROCESSNAME == "包装" && x.ORDERNO == modelMo.CORDER_NO).Sum(x => x.QTY);//在线数量

                    if (RoutelModel != null)
                    {
                        Allcounts = RoutelModel.CQTY;
                    }




                    if (string.IsNullOrEmpty(modelMo.CMO_ID))
                    {
                        var Printcounts = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CORDER_ID == modelMo.CID && x.CSTATUS != "PACKAGE_BARCODE_STATUS_9" && x.XOUT != "X-OUT" && x.CLEVEL == 2).Sum(x => x.CQTY);//打印数量

                        if (string.IsNullOrEmpty(Convert.ToString(Printcounts)))
                        {
                            Printcounts = 0;
                        }
                        PrintQty = Printcounts;
                    }
                    else
                    {
                        var Printcounts = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CMO_ID == modelMo.CMO_ID && x.CSTATUS != "PACKAGE_BARCODE_STATUS_9" && x.XOUT != "X-OUT" && x.CLEVEL == 2).Sum(x => x.CQTY);//打印数量
                        if (string.IsNullOrEmpty(Convert.ToString(Printcounts)))
                        {
                            Printcounts = 0;
                        }
                        PrintQty = Printcounts;
                    }

                    // var Scrapcounts= DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CMO_ID == modelMo.CMO_ID && x.CSTATUS== "PACKAGE_BARCODE_STATUS_9").Sum(x => x.CQTY);





                    CMO_ID = modelMo.CMO_ID;
                    MoQty = Allcounts;
                    CCYLE = modelMo.CCYCLE;
                    CEND_CUSTOMER = modelMo.CEND_CUSTOMER;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == itemId).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{itemId}不存在!";
                    rst.Success = false;
                    return rst;
                }

                //TBL_BD_PRODUCT pRODUCT_EXT = DBProvider.MainDB.Queryable<TBL_BD_PRODUCT>().Where(a => a.CCUSTOMER_CODE == modelItem.CUSTOMER_CODE).First();

                //string CCUSTOMER_MATERIAL = "";
                //string CCUSTOMER_MODEL = "";
                //if (pRODUCT_EXT != null)
                //{
                //    CCUSTOMER_MATERIAL = pRODUCT_EXT.CCUSTOMER_MATERIAL;
                //    CCUSTOMER_MODEL = pRODUCT_EXT.CCUSTOMER_MODEL;
                //}


                //string CPARAM_VALUE = "";

                //获取板厚
                VW_MI_PROCESS_GENERAL GenModel = DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL>().Where(a => a.CITEM_NO == modelItem.CITEM_NO && a.CPARAM_NAME == "成品板厚").First();

                string CPARAM_VALUE = "";
                if (GenModel != null)
                {
                    CPARAM_VALUE = GenModel.CPARAM_VALUE;
                }


                rst.Content = $"包装信息获取成功";
                rst.Datas = new
                {
                    CITEM_ID = modelItem.CID,
                    CITEM_NO = modelItem.CITEM_NO,
                    CUSTOMER_CODE = modelItem.CUSTOMER_CODE,
                    MoQty = MoQty,
                    CCUSTOMER_MATERIAL = modelItem.CCUSTOMER_MATERIAL,
                    CCUSTOMER_MODEL = modelItem.CCUSTOMER_MODEL,
                    CCYLE = CCYLE,
                    CEND_CUSTOMER = CEND_CUSTOMER,
                    CITEM_WEIGHT = modelItem.CITEM_WEIGHT,
                    CMO_ID = CMO_ID,
                    PrintQty = PrintQty,
                    CITEM_SPEC = modelItem.CITEM_SPEC,
                    CPARAM_VALUE = CPARAM_VALUE
                };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 离线打印：扫描工单获取信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="itemId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInfo_JYDZ(string orderNo, long itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(orderNo) && itemId == 0)
                {
                    rst.Content = $"工单和产品不能都为空!";
                    rst.Success = false;
                    return rst;
                }

                double MoQty = 0;
                string CCYLE = "";
                string CEND_CUSTOMER = "";
                string CMO_ID = "";
                decimal? PrintQty = 0;
                if (!string.IsNullOrEmpty(orderNo))
                {
                    TBL_MO modelMo = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == orderNo).FirstAsync();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{orderNo}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{orderNo}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    itemId = Convert.ToInt64(modelMo.CITEM_ID);

                    //根据CMO_ID 获取总数量

                    //var totalAmount = DBProvider.MainDB.Queryable<TBL_MO>()
                    // .ar(x => new { TotalAmount = x.Sum(y => y.TotalAmount) })
                    // .First();

                    var Allcounts = DBProvider.MainDB.Queryable<VW_WIP_Online>().Where(x => x.FlowCardNo == modelMo.CORDER_NO).Sum(x => x.SETS_QTY);//在线数量

                    if (string.IsNullOrEmpty(Convert.ToString(Allcounts)))
                    {
                        Allcounts = 0;
                    }


                    var Printcounts = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CORDER_ID == modelMo.CID && x.CSTATUS != "PACKAGE_BARCODE_STATUS_9" && SqlFunc.IsNull(x.XOUT, "") != "X-OUT" && x.CLEVEL == 2).Sum(x => x.CQTY);//打印数量
                    if (string.IsNullOrEmpty(Convert.ToString(Printcounts)))
                    {
                        Printcounts = 0;
                    }
                    PrintQty = Printcounts;


                    // var Scrapcounts= DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CMO_ID == modelMo.CMO_ID && x.CSTATUS== "PACKAGE_BARCODE_STATUS_9").Sum(x => x.CQTY);


                    CMO_ID = modelMo.CMO_ID;
                    MoQty = Allcounts;
                    CCYLE = modelMo.CCYCLE;
                    CEND_CUSTOMER = modelMo.CEND_CUSTOMER;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == itemId).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{itemId}不存在!";
                    rst.Success = false;
                    return rst;
                }

                //TBL_BD_PRODUCT pRODUCT_EXT = DBProvider.MainDB.Queryable<TBL_BD_PRODUCT>().Where(a => a.CCUSTOMER_CODE == modelItem.CUSTOMER_CODE).First();

                //string CCUSTOMER_MATERIAL = "";
                //string CCUSTOMER_MODEL = "";
                //if (pRODUCT_EXT != null)
                //{
                //    CCUSTOMER_MATERIAL = pRODUCT_EXT.CCUSTOMER_MATERIAL;
                //    CCUSTOMER_MODEL = pRODUCT_EXT.CCUSTOMER_MODEL;
                //}


                //string CPARAM_VALUE = "";

                //获取板厚
                //VW_MI_PROCESS_GENERAL GenModel = DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL>().Where(a => a.CITEM_NO == modelItem.CITEM_NO && a.CPARAM_NAME == "成品板厚").First();

                //string CPARAM_VALUE = "";
                //if (GenModel != null)
                //{
                //    CPARAM_VALUE = GenModel.CPARAM_VALUE;
                //}


                rst.Content = $"包装信息获取成功";
                rst.Datas = new
                {
                    CITEM_ID = modelItem.CID,
                    CITEM_NO = modelItem.CITEM_NO,
                    CUSTOMER_CODE = modelItem.CUSTOMER_CODE,
                    MoQty = MoQty,
                    CCUSTOMER_MATERIAL = modelItem.CCUSTOMER_MATERIAL,
                    CCUSTOMER_MODEL = modelItem.CCUSTOMER_MODEL,
                    CCYLE = CCYLE,
                    CEND_CUSTOMER = CEND_CUSTOMER,
                    CITEM_WEIGHT = modelItem.CITEM_WEIGHT,
                    CMO_ID = CMO_ID,
                    PrintQty = PrintQty,
                    CITEM_SPEC = modelItem.CITEM_SPEC,
                    CPARAM_VALUE = "",
                    DAY_TIME=DateTime.Now.ToString("yyyy-MM-dd")
                };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 离线打印
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic OfflinePrint_JYDZ(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CITEM_ID == 0)
                {
                    rst.Content = $"产品Id不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{model.CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                TBL_MO modelMo = null;
                if (!string.IsNullOrEmpty(model.CORDER_NO))
                {
                    modelMo = DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == model.CORDER_NO).First();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{model.CORDER_NO}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{model.CORDER_NO}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }
                if (model.SUM_QTY == null && model.SUM_QTY == 0)
                {
                    rst.Content = $"本次打印数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY == null && model.CQTY == 0)
                {
                    rst.Content = $"单包数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (string.IsNullOrEmpty(user) || user == "UNKNOWN")
                {
                    user = model.PrintUser;
                }

                decimal cBoxqty = 0;//每箱标准数
                decimal cQty = Convert.ToDecimal(model.CQTY);//单包数量
                decimal sumQty = Convert.ToDecimal(model.SUM_QTY);//本次打印数量
                int countW = 0;//外箱数
                List<string> listCodeW = null;//外箱编码规则
                int countIndexW = 0;//外箱编码规则计数器
                int countN = 0;//内箱数
                List<string> listCodeN = null;//内箱编码规则
                int countIndexN = 0;//内箱编码规则计数器

                List<string> ListNoW = null;//外箱流水号
                List<string> ListNoN = null;//内箱流水号


                if (model.CIS_BILAYER == 1)
                {
                    if (model.CBOX_QTY == null && model.CBOX_QTY == 0)
                    {
                        rst.Content = $"每箱标准数不能为空!";
                        rst.Success = false;
                        return rst;
                    }
                    cBoxqty = Convert.ToDecimal(model.CBOX_QTY);
                    countW = Convert.ToInt32(Math.Ceiling(sumQty / (cQty * cBoxqty)));



                    Dictionary<string, string> dicParam = new Dictionary<string, string>();
                    dicParam.Add("CCUSTOMER_MATERIAL", "");
                    dicParam.Add("CCYCLE", model.CCYCLE);

                    listCodeW = GetCodeByRule3("A36Numble", countW, dicParam).Result;//离线外箱生成规则
                }

                Dictionary<string, string> dicParam2 = new Dictionary<string, string>();
                dicParam2.Add("CCUSTOMER_MATERIAL", "");
                dicParam2.Add("CCYCLE", model.CCYCLE);

                countN = Convert.ToInt32(Math.Ceiling(sumQty / cQty));
                listCodeN = GetCodeByRule3("A36Numble", countN, dicParam2).Result;//离线内箱生成规则 A36_RULE_PACK_N


                //TBL_BD_FUNCTION_VW RoutelModel = DBProvider.MainDB.Queryable<TBL_BD_FUNCTION_VW>().Where(x => x.CVALUE == 187301304832070 && x.CITEM_ID == model.CITEM_ID).First();

                //if (RoutelModel != null)
                //{
                ListNoW = GetCodeByRule("Numble1", countW).Result;//外箱流水号生成规则 Numble1

                ListNoN = GetCodeByRule("Numble1", countN).Result;//内箱流水号生成规则 Numble1
                                                                  // }




                List<TBL_SFC_PACKAGE> listPack = new List<TBL_SFC_PACKAGE>();
                List<TBL_SFC_PACKAGE_LOG> listLog = new List<TBL_SFC_PACKAGE_LOG>();
                string labelTemplateCodeN = GetLabelTemplate("PackageInner", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                string labelTemplateCodeW = GetLabelTemplate("PackageOuter", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                while (sumQty > 0)
                {
                    TBL_SFC_PACKAGE entityW = new TBL_SFC_PACKAGE();
                    TBL_SFC_PACKAGE_LOG logW = new TBL_SFC_PACKAGE_LOG();
                    decimal cQtyW = 0;//外箱数量
                    if (model.CIS_BILAYER == 1)
                    {
                        if (sumQty > cQty * cBoxqty)
                        {
                            cQtyW = cQty * cBoxqty;
                        }
                        else
                        {
                            cQtyW = sumQty;
                        }
                        entityW.CID = YitIdHelper.NextId();
                        entityW.CBARCODE = listCodeW[countIndexW];
                        entityW.CITEM_ID = model.CITEM_ID;
                        entityW.CLEVEL = 2;
                        entityW.CQTY = cQtyW;
                        entityW.CCYCLE = model.CCYCLE;
                        entityW.CREMARK = model.CCYCLE;
                        entityW.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityW.CPACKING_TIME = dt;
                        entityW.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityW.CUSER_CREATED = user;
                        entityW.CDATETIME_CREATED = dt;
                        //entityW.CREMARK = model.CREMARK;
                        entityW.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityW.CITEM_CODE = modelItem.CITEM_NO;
                        entityW.CITEM_NAME = modelItem.CITEM_NAME;
                        entityW.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityW.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityW.CLABEL_TEMPLATE_NO = labelTemplateCodeW;
                        entityW.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityW.XOUT = model.XOUT;
                        entityW.CSALES_ORDER = model.CSALES_ORDER;
                        entityW.EXPAND1 = "";//ListNoW[countIndexW];


                        if (modelMo != null)
                        {
                            entityW.CORDER_NO = modelMo.CORDER_NO;
                            entityW.CMO_LOT = modelMo.CMO_LOT;
                            entityW.CORDER_ID = modelMo.CID;
                        }
                        listPack.Add(entityW);
                        logW.CBARCODE = entityW.CBARCODE;
                        logW.COPERATE_TYPE = 6;
                        logW.CDATETIME_CREATED = dt;
                        logW.CUSER_CREATED = user;
                        logW.CREMARK = "离线标签打印";
                        listLog.Add(logW);
                        countIndexW++;
                    }
                    decimal countSumQty = sumQty;
                    if (cQtyW > 0)
                    {
                        countSumQty = cQtyW;
                    }
                    while (countSumQty > 0)
                    {
                        //循环生成内箱
                        TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();
                        TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
                        decimal cQtyN = 0;//内箱数量
                        if (countSumQty > cQty)
                        {
                            cQtyN = cQty;
                        }
                        else
                        {
                            cQtyN = countSumQty;
                        }
                        entityN.CBARCODE = listCodeN[countIndexN];
                        entityN.CITEM_ID = model.CITEM_ID;
                        entityN.CLEVEL = 1;
                        entityN.CQTY = cQtyN;
                        entityN.CCYCLE = model.CCYCLE;
                        entityN.CREMARK = model.CCYCLE;
                        entityN.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityN.CPACKING_TIME = dt;
                        entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityN.CUSER_CREATED = user;
                        entityN.CDATETIME_CREATED = dt;
                        //entityN.CREMARK = model.CREMARK;
                        entityN.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityN.CITEM_CODE = modelItem.CITEM_NO;
                        entityN.CITEM_NAME = modelItem.CITEM_NAME;
                        entityN.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityN.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityN.CLABEL_TEMPLATE_NO = labelTemplateCodeN;
                        entityN.CMO_ID = model.CMO_ID;
                        entityN.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityN.XOUT = model.XOUT;
                        entityN.CSALES_ORDER = model.CSALES_ORDER;
                        entityN.EXPAND1 = "";//ListNoN[countIndexN];//内箱流水号

                        if (modelMo != null)
                        {
                            entityN.CORDER_NO = modelMo.CORDER_NO;
                            entityN.CMO_LOT = modelMo.CMO_LOT;
                            entityN.CORDER_ID = modelMo.CID;
                        }
                        if (entityW != null && !string.IsNullOrEmpty(entityW.CBARCODE))
                        {
                            entityN.CPARENT_ID = entityW.CID;//父ID
                        }
                        listPack.Add(entityN);
                        logN.CBARCODE = entityN.CBARCODE;
                        logN.COPERATE_TYPE = 6;
                        logN.CDATETIME_CREATED = dt;
                        logN.CUSER_CREATED = user;
                        logN.CREMARK = "离线标签打印，外箱CID:" + entityW.CID.ToString();
                        listLog.Add(logN);

                        countIndexN++;
                        countSumQty = countSumQty - cQtyN;
                        sumQty = sumQty - cQtyN;
                    }
                }
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(listPack).ExecuteCommand();
                if (dadd != countN + countW)
                {
                    rst.Success = false;
                    rst.Content = "新增失败，已回滚！";
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(listLog).ExecuteCommand();
                rst.Datas = listPack;
                rst.Success = true;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 离线打印：扫描工单获取信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="itemId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetInfo_LNDT(string orderNo, long itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(orderNo) && itemId == 0)
                {
                    rst.Content = $"工单和产品不能都为空!";
                    rst.Success = false;
                    return rst;
                }

                double MoQty = 0;
                string CCYLE = "";
                string CEND_CUSTOMER = "";
                string CMO_ID = "";
                decimal? PrintQty = 0;
                TBL_BD_ITEM modelItem = null;
                if (!string.IsNullOrEmpty(orderNo))
                {
                    TBL_MO modelMo = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == orderNo).FirstAsync();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{orderNo}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{orderNo}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    itemId = Convert.ToInt64(modelMo.CITEM_ID);

                    //根据CMO_ID 获取总数量

                    //var totalAmount = DBProvider.MainDB.Queryable<TBL_MO>()
                    // .ar(x => new { TotalAmount = x.Sum(y => y.TotalAmount) })
                    // .First();

                     modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == itemId).First();
                    if (modelItem == null)
                    {
                        rst.Content = $"产品Id{itemId}不存在!";
                        rst.Success = false;
                        return rst;
                    }

                    var Allcounts = DBProvider.MainDB.Queryable<VW_WIP_ONLINE_MES>().Where(x => x.ProductName == modelItem.CITEM_NO).Sum(x => x.Procwip);//在线数量


                    var Printcounts = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CORDER_ID == modelMo.CID &&  SqlFunc.IsNull(x.CSTATUS,"") != "PACKAGE_BARCODE_STATUS_9" && SqlFunc.IsNull(x.XOUT, "") != "X-OUT" && x.CLEVEL == 2).Sum(x => x.CQTY);//打印数量
                    if (string.IsNullOrEmpty(Convert.ToString(Printcounts)))
                    {
                        Printcounts = 0;
                    }
                    PrintQty = Printcounts;


                    // var Scrapcounts= DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(x => x.CMO_ID == modelMo.CMO_ID && x.CSTATUS== "PACKAGE_BARCODE_STATUS_9").Sum(x => x.CQTY);


                    CMO_ID = modelMo.CMO_ID;
                    MoQty = Allcounts;
                    CCYLE = modelMo.CCYCLE;
                    CEND_CUSTOMER = modelMo.CEND_CUSTOMER;
                }


                //TBL_BD_PRODUCT pRODUCT_EXT = DBProvider.MainDB.Queryable<TBL_BD_PRODUCT>().Where(a => a.CCUSTOMER_CODE == modelItem.CUSTOMER_CODE).First();

                //string CCUSTOMER_MATERIAL = "";
                //string CCUSTOMER_MODEL = "";
                //if (pRODUCT_EXT != null)
                //{
                //    CCUSTOMER_MATERIAL = pRODUCT_EXT.CCUSTOMER_MATERIAL;
                //    CCUSTOMER_MODEL = pRODUCT_EXT.CCUSTOMER_MODEL;
                //}


                //string CPARAM_VALUE = "";

                //获取板厚
                //VW_MI_PROCESS_GENERAL GenModel = DBProvider.MainDB.Queryable<VW_MI_PROCESS_GENERAL>().Where(a => a.CITEM_NO == modelItem.CITEM_NO && a.CPARAM_NAME == "成品板厚").First();

                //string CPARAM_VALUE = "";
                //if (GenModel != null)
                //{
                //    CPARAM_VALUE = GenModel.CPARAM_VALUE;
                //}


                rst.Content = $"包装信息获取成功";
                rst.Datas = new
                {
                    CITEM_ID = modelItem.CID,
                    CITEM_NO = modelItem.CITEM_NO,
                    CUSTOMER_CODE = modelItem.CUSTOMER_CODE,
                    MoQty = MoQty,
                    CCUSTOMER_MATERIAL = modelItem.CCUSTOMER_MATER_NAME,
                    CCUSTOMER_MODEL = modelItem.CCUSTOMER_MATER_NO,
                    CCYLE = CCYLE,
                    CEND_CUSTOMER = CEND_CUSTOMER,
                    CITEM_WEIGHT = modelItem.CITEM_WEIGHT,
                    CMO_ID = CMO_ID,
                    PrintQty = PrintQty,
                    CITEM_SPEC = modelItem.CITEM_SPEC,
                    CPARAM_VALUE = ""
                };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 离线打印
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic OfflinePrint_LNDT(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CITEM_ID == 0)
                {
                    rst.Content = $"产品Id不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{model.CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                TBL_MO modelMo = null;
                if (!string.IsNullOrEmpty(model.CORDER_NO))
                {
                    modelMo = DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == model.CORDER_NO).First();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{model.CORDER_NO}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{model.CORDER_NO}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }
                if (model.SUM_QTY == null && model.SUM_QTY == 0)
                {
                    rst.Content = $"本次打印数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY == null && model.CQTY == 0)
                {
                    rst.Content = $"单包数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (string.IsNullOrEmpty(user) || user == "UNKNOWN")
                {
                    user = model.PrintUser;
                }

                decimal cBoxqty = 0;//每箱标准数
                decimal cQty = Convert.ToDecimal(model.CQTY);//单包数量
                decimal sumQty = Convert.ToDecimal(model.SUM_QTY);//本次打印数量
                int countW = 0;//外箱数
                List<string> listCodeW = null;//外箱编码规则
                int countIndexW = 0;//外箱编码规则计数器
                int countN = 0;//内箱数
                List<string> listCodeN = null;//内箱编码规则
                int countIndexN = 0;//内箱编码规则计数器

                List<string> ListNoW = null;//外箱流水号
                List<string> ListNoN = null;//内箱流水号

                string CCUSTOMER_MATERIAL = "";
                if (model.CIS_BILAYER == 1)
                {
                    if (model.CBOX_QTY == null && model.CBOX_QTY == 0)
                    {
                        rst.Content = $"每箱标准数不能为空!";
                        rst.Success = false;
                        return rst;
                    }
                    cBoxqty = Convert.ToDecimal(model.CBOX_QTY);
                    countW = Convert.ToInt32(Math.Ceiling(sumQty / (cQty * cBoxqty)));



                    Dictionary<string, string> dicParam = new Dictionary<string, string>();

                    

                    if (!string.IsNullOrEmpty(modelItem.CCUSTOMER_MATER_NAME))
                    {
                        CCUSTOMER_MATERIAL = modelItem.CCUSTOMER_MATER_NAME.Trim().Replace("-", "");
                    }

                    dicParam.Add("CCUSTOMER_MATERIAL", CCUSTOMER_MATERIAL);
                    dicParam.Add("CCYCLE", model.CCYCLE);

                    listCodeW = GetCodeByRule3("A36Numble", countW, dicParam).Result;//离线外箱生成规则
                }

                Dictionary<string, string> dicParam2 = new Dictionary<string, string>();
                dicParam2.Add("CCUSTOMER_MATERIAL", CCUSTOMER_MATERIAL);
                dicParam2.Add("CCYCLE", model.CCYCLE);

                countN = Convert.ToInt32(Math.Ceiling(sumQty / cQty));
                listCodeN = GetCodeByRule3("A36Numble", countN, dicParam2).Result;//离线内箱生成规则 A36_RULE_PACK_N


                //TBL_BD_FUNCTION_VW RoutelModel = DBProvider.MainDB.Queryable<TBL_BD_FUNCTION_VW>().Where(x => x.CVALUE == 187301304832070 && x.CITEM_ID == model.CITEM_ID).First();

                //if (RoutelModel != null)
                //{
                ListNoW = GetCodeByRule("Numble1", countW).Result;//外箱流水号生成规则 Numble1

                ListNoN = GetCodeByRule("Numble1", countN).Result;//内箱流水号生成规则 Numble1
                                                                  // }




                List<TBL_SFC_PACKAGE> listPack = new List<TBL_SFC_PACKAGE>();
                List<TBL_SFC_PACKAGE_LOG> listLog = new List<TBL_SFC_PACKAGE_LOG>();
                string labelTemplateCodeN = GetLabelTemplate("PackageInner", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                string labelTemplateCodeW = GetLabelTemplate("PackageOuter", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                while (sumQty > 0)
                {
                    TBL_SFC_PACKAGE entityW = new TBL_SFC_PACKAGE();
                    TBL_SFC_PACKAGE_LOG logW = new TBL_SFC_PACKAGE_LOG();
                    decimal cQtyW = 0;//外箱数量
                    if (model.CIS_BILAYER == 1)
                    {
                        if (sumQty > cQty * cBoxqty)
                        {
                            cQtyW = cQty * cBoxqty;
                        }
                        else
                        {
                            cQtyW = sumQty;
                        }
                        entityW.CID = YitIdHelper.NextId();
                        entityW.CBARCODE = listCodeW[countIndexW];
                        entityW.CITEM_ID = model.CITEM_ID;
                        entityW.CLEVEL = 2;
                        entityW.CQTY = cQtyW;
                        entityW.CCYCLE = model.CCYCLE;
                        entityW.CREMARK = model.CCYCLE;
                        entityW.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityW.CPACKING_TIME = dt;
                        entityW.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityW.CUSER_CREATED = user;
                        entityW.CDATETIME_CREATED = dt;
                        //entityW.CREMARK = model.CREMARK;
                        entityW.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityW.CITEM_CODE = modelItem.CITEM_NO;
                        entityW.CITEM_NAME = modelItem.CITEM_NAME;
                        entityW.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityW.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityW.CLABEL_TEMPLATE_NO = labelTemplateCodeW;
                        entityW.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityW.XOUT = model.XOUT;
                        entityW.CSALES_ORDER = model.CSALES_ORDER;
                        entityW.EXPAND1 = ListNoW[countIndexW];


                        if (modelMo != null)
                        {
                            entityW.CORDER_NO = modelMo.CORDER_NO;
                            entityW.CMO_LOT = modelMo.CMO_LOT;
                            entityW.CORDER_ID = modelMo.CID;
                        }
                        listPack.Add(entityW);
                        logW.CBARCODE = entityW.CBARCODE;
                        logW.COPERATE_TYPE = 6;
                        logW.CDATETIME_CREATED = dt;
                        logW.CUSER_CREATED = user;
                        logW.CREMARK = "离线标签打印";
                        listLog.Add(logW);
                        countIndexW++;
                    }
                    decimal countSumQty = sumQty;
                    if (cQtyW > 0)
                    {
                        countSumQty = cQtyW;
                    }
                    while (countSumQty > 0)
                    {
                        //循环生成内箱
                        TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();
                        TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
                        decimal cQtyN = 0;//内箱数量
                        if (countSumQty > cQty)
                        {
                            cQtyN = cQty;
                        }
                        else
                        {
                            cQtyN = countSumQty;
                        }
                        entityN.CBARCODE = listCodeN[countIndexN];
                        entityN.CITEM_ID = model.CITEM_ID;
                        entityN.CLEVEL = 1;
                        entityN.CQTY = cQtyN;
                        entityN.CCYCLE = model.CCYCLE;
                        entityN.CREMARK = model.CCYCLE;
                        entityN.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityN.CPACKING_TIME = dt;
                        entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityN.CUSER_CREATED = user;
                        entityN.CDATETIME_CREATED = dt;
                        //entityN.CREMARK = model.CREMARK;
                        entityN.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityN.CITEM_CODE = modelItem.CITEM_NO;
                        entityN.CITEM_NAME = modelItem.CITEM_NAME;
                        entityN.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityN.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityN.CLABEL_TEMPLATE_NO = labelTemplateCodeN;
                        entityN.CMO_ID = model.CMO_ID;
                        entityN.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityN.XOUT = model.XOUT;
                        entityN.CSALES_ORDER = model.CSALES_ORDER;
                        entityN.EXPAND1 = ListNoN[countIndexN];//内箱流水号

                        if (modelMo != null)
                        {
                            entityN.CORDER_NO = modelMo.CORDER_NO;
                            entityN.CMO_LOT = modelMo.CMO_LOT;
                            entityN.CORDER_ID = modelMo.CID;
                        }
                        if (entityW != null && !string.IsNullOrEmpty(entityW.CBARCODE))
                        {
                            entityN.CPARENT_ID = entityW.CID;//父ID
                        }
                        listPack.Add(entityN);
                        logN.CBARCODE = entityN.CBARCODE;
                        logN.COPERATE_TYPE = 6;
                        logN.CDATETIME_CREATED = dt;
                        logN.CUSER_CREATED = user;
                        logN.CREMARK = "离线标签打印，外箱CID:" + entityW.CID.ToString();
                        listLog.Add(logN);

                        countIndexN++;
                        countSumQty = countSumQty - cQtyN;
                        sumQty = sumQty - cQtyN;
                    }
                }
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(listPack).ExecuteCommand();
                if (dadd != countN + countW)
                {
                    rst.Success = false;
                    rst.Content = "新增失败，已回滚！";
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(listLog).ExecuteCommand();
                rst.Datas = listPack;
                rst.Success = true;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }





        [HttpGet]
        public async Task<FunctionResult> GetQty(long itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                //var datas = await DBProvider.MainDB.Ado.
                //    GetDataTableAsync($@"SELECT ISNULL(a.CMIN_QTY,0)CMIN_QTY,ISNULL(a.CMAX_QTY,0)CMAX_QTY,ISNULL(a.CBOX_WEIGHT,0)CBOX_WEIGHT,CIS_MULTI_X,
                //           ISNULL(a.CLEN,0)CLEN,	ISNULL(a.CWIDTH,0)CWIDTH,	ISNULL(a.CHEIGHT,0)CHEIGHT
                //                         FROM dbo.TBL_SFC_PACKAGE_RULE a LEFT JOIN
                //                         TBL_SFC_PACKAGE_RULE_LINK b ON a.CID=b.CPACKAGE_RULE_ID
                //                         WHERE b.CITEM_ID={itemId}");
                var datas = await DBProvider.MainDB.Ado.
            GetDataTableAsync($@"SELECT TOP 1 ISNULL(a.CPACKAGE_QTY,0)CMIN_QTY,ISNULL(a.CBOX_QTY ,0)CMAX_QTY,ISNULL(a.CPLATE_WEIGHT ,0)CBOX_WEIGHT,'N' AS CIS_MULTI_X,
                                ISNULL(a.CLEN,0)CLEN,	ISNULL(a.CWIDTH,0)CWIDTH,ISNULL(a.CHEIGHT,0)CHEIGHT FROM dbo.TBL_BD_ITEM a
                                          WHERE a.CID={itemId}");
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
        /// <summary>
        /// 离线打印
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic OfflinePrint(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CITEM_ID == 0)
                {
                    rst.Content = $"产品Id不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{model.CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                TBL_MO modelMo = null;
                if (!string.IsNullOrEmpty(model.CORDER_NO))
                {
                    modelMo = DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == model.CORDER_NO).First();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{model.CORDER_NO}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{model.CORDER_NO}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }
                if (model.SUM_QTY == null && model.SUM_QTY == 0)
                {
                    rst.Content = $"本次打印数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY == null && model.CQTY == 0)
                {
                    rst.Content = $"单包数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (string.IsNullOrEmpty(user) || user == "UNKNOWN")
                {
                    user = model.PrintUser;
                }

                decimal cBoxqty = 0;//每箱标准数
                decimal cQty = Convert.ToDecimal(model.CQTY);//单包数量
                decimal sumQty = Convert.ToDecimal(model.SUM_QTY);//本次打印数量
                int countW = 0;//外箱数
                List<string> listCodeW = null;//外箱编码规则
                int countIndexW = 0;//外箱编码规则计数器
                int countN = 0;//内箱数
                List<string> listCodeN = null;//内箱编码规则
                int countIndexN = 0;//内箱编码规则计数器

                List<string> ListNoW = null;//外箱流水号
                List<string> ListNoN = null;//内箱流水号


                if (model.CIS_BILAYER == 1)
                {
                    if (model.CBOX_QTY == null && model.CBOX_QTY == 0)
                    {
                        rst.Content = $"每箱标准数不能为空!";
                        rst.Success = false;
                        return rst;
                    }
                    cBoxqty = Convert.ToDecimal(model.CBOX_QTY);
                    countW = Convert.ToInt32(Math.Ceiling(sumQty / (cQty * cBoxqty)));



                    Dictionary<string, string> dicParam = new Dictionary<string, string>();
                    dicParam.Add("CCUSTOMER_MATERIAL", modelItem.CCUSTOMER_MATERIAL.Trim().Replace("-", ""));
                    dicParam.Add("CCYCLE", model.CCYCLE);

                    listCodeW = GetCodeByRule3("A36Numble", countW, dicParam).Result;//离线外箱生成规则
                }

                Dictionary<string, string> dicParam2 = new Dictionary<string, string>();
                dicParam2.Add("CCUSTOMER_MATERIAL", modelItem.CCUSTOMER_MATERIAL.Replace("-", ""));
                dicParam2.Add("CCYCLE", model.CCYCLE);

                countN = Convert.ToInt32(Math.Ceiling(sumQty / cQty));
                listCodeN = GetCodeByRule3("A36Numble", countN, dicParam2).Result;//离线内箱生成规则 A36_RULE_PACK_N


                TBL_BD_FUNCTION_VW RoutelModel = DBProvider.MainDB.Queryable<TBL_BD_FUNCTION_VW>().Where(x => x.CVALUE == 187301304832070 && x.CITEM_ID == model.CITEM_ID).First();

                if (RoutelModel != null)
                {
                    ListNoW = GetCodeByRule("Numble1", countW).Result;//外箱流水号生成规则 Numble1

                    ListNoN = GetCodeByRule("Numble1", countN).Result;//内箱流水号生成规则 Numble1
                }




                List<TBL_SFC_PACKAGE> listPack = new List<TBL_SFC_PACKAGE>();
                List<TBL_SFC_PACKAGE_LOG> listLog = new List<TBL_SFC_PACKAGE_LOG>();
                string labelTemplateCodeN = GetLabelTemplate("PackageInner", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                string labelTemplateCodeW = GetLabelTemplate("PackageOuter", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                while (sumQty > 0)
                {
                    TBL_SFC_PACKAGE entityW = new TBL_SFC_PACKAGE();
                    TBL_SFC_PACKAGE_LOG logW = new TBL_SFC_PACKAGE_LOG();
                    decimal cQtyW = 0;//外箱数量
                    if (model.CIS_BILAYER == 1)
                    {
                        if (sumQty > cQty * cBoxqty)
                        {
                            cQtyW = cQty * cBoxqty;
                        }
                        else
                        {
                            cQtyW = sumQty;
                        }
                        entityW.CID = YitIdHelper.NextId();
                        entityW.CBARCODE = listCodeW[countIndexW];
                        entityW.CITEM_ID = model.CITEM_ID;
                        entityW.CLEVEL = 2;
                        entityW.CQTY = cQtyW;
                        entityW.CCYCLE = model.CCYCLE;
                        entityW.CREMARK = model.CCYCLE;
                        entityW.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityW.CPACKING_TIME = dt;
                        entityW.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityW.CUSER_CREATED = user;
                        entityW.CDATETIME_CREATED = dt;
                        //entityW.CREMARK = model.CREMARK;
                        entityW.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityW.CITEM_CODE = modelItem.CITEM_NO;
                        entityW.CITEM_NAME = modelItem.CITEM_NAME;
                        entityW.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityW.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityW.CLABEL_TEMPLATE_NO = labelTemplateCodeW;
                        entityW.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityW.XOUT = model.XOUT;
                        entityW.CSALES_ORDER = model.CSALES_ORDER;
                        if (RoutelModel != null)
                        {
                            entityW.EXPAND1 = ListNoW[countIndexW];
                        }
                        else
                        {
                            entityW.EXPAND1 = "";
                        }
                        if (modelMo != null)
                        {
                            entityW.CORDER_NO = modelMo.CORDER_NO;
                            entityW.CMO_LOT = modelMo.CMO_LOT;
                            entityW.CORDER_ID = modelMo.CID;
                        }
                        listPack.Add(entityW);
                        logW.CBARCODE = entityW.CBARCODE;
                        logW.COPERATE_TYPE = 6;
                        logW.CDATETIME_CREATED = dt;
                        logW.CUSER_CREATED = user;
                        logW.CREMARK = "离线标签打印";
                        listLog.Add(logW);
                        countIndexW++;
                    }
                    decimal countSumQty = sumQty;
                    if (cQtyW > 0)
                    {
                        countSumQty = cQtyW;
                    }
                    while (countSumQty > 0)
                    {
                        //循环生成内箱
                        TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();
                        TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
                        decimal cQtyN = 0;//内箱数量
                        if (countSumQty > cQty)
                        {
                            cQtyN = cQty;
                        }
                        else
                        {
                            cQtyN = countSumQty;
                        }
                        entityN.CBARCODE = listCodeN[countIndexN];
                        entityN.CITEM_ID = model.CITEM_ID;
                        entityN.CLEVEL = 1;
                        entityN.CQTY = cQtyN;
                        entityN.CCYCLE = model.CCYCLE;
                        entityN.CREMARK = model.CCYCLE;
                        entityN.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityN.CPACKING_TIME = dt;
                        entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityN.CUSER_CREATED = user;
                        entityN.CDATETIME_CREATED = dt;
                        //entityN.CREMARK = model.CREMARK;
                        entityN.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityN.CITEM_CODE = modelItem.CITEM_NO;
                        entityN.CITEM_NAME = modelItem.CITEM_NAME;
                        entityN.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityN.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityN.CLABEL_TEMPLATE_NO = labelTemplateCodeN;
                        entityN.CMO_ID = model.CMO_ID;
                        entityN.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityN.XOUT = model.XOUT;
                        entityN.CSALES_ORDER = model.CSALES_ORDER;
                        if (RoutelModel != null)
                        {
                            entityN.EXPAND1 = ListNoN[countIndexN];//内箱流水号
                        }
                        else
                        {
                            entityN.EXPAND1 = "";
                        }
                        if (modelMo != null)
                        {
                            entityN.CORDER_NO = modelMo.CORDER_NO;
                            entityN.CMO_LOT = modelMo.CMO_LOT;
                            entityN.CORDER_ID = modelMo.CID;
                        }
                        if (entityW != null && !string.IsNullOrEmpty(entityW.CBARCODE))
                        {
                            entityN.CPARENT_ID = entityW.CID;//父ID
                        }
                        listPack.Add(entityN);
                        logN.CBARCODE = entityN.CBARCODE;
                        logN.COPERATE_TYPE = 6;
                        logN.CDATETIME_CREATED = dt;
                        logN.CUSER_CREATED = user;
                        logN.CREMARK = "离线标签打印，外箱CID:" + entityW.CID.ToString();
                        listLog.Add(logN);

                        countIndexN++;
                        countSumQty = countSumQty - cQtyN;
                        sumQty = sumQty - cQtyN;
                    }
                }
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(listPack).ExecuteCommand();
                if (dadd != countN + countW)
                {
                    rst.Success = false;
                    rst.Content = "新增失败，已回滚！";
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(listLog).ExecuteCommand();
                rst.Datas = listPack;
                rst.Success = true;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 内箱标签打印
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic InnerBoxPrint(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CITEM_ID == 0)
                {
                    rst.Content = $"产品Id不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{model.CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                TBL_MO modelMo = null;
                if (!string.IsNullOrEmpty(model.CORDER_NO))
                {
                    modelMo = DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == model.CORDER_NO).First();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{model.CORDER_NO}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{model.CORDER_NO}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }
                if (model.SUM_QTY == null && model.SUM_QTY == 0)
                {
                    rst.Content = $"本次打印数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY == null && model.CQTY == 0)
                {
                    rst.Content = $"单包数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                decimal cQty = Convert.ToDecimal(model.CQTY);//单包数量
                decimal sumQty = Convert.ToDecimal(model.SUM_QTY);//本次打印数量
                int countN = 0;//内箱数
                List<string> listCodeN = null;//内箱编码规则
                int countIndexN = 0;//内箱编码规则计数器
                countN = Convert.ToInt32(Math.Ceiling(sumQty / cQty));
                listCodeN = GetCodeByRule("RULE_PACK_N", countN).Result;
                List<TBL_SFC_PACKAGE> listPack = new List<TBL_SFC_PACKAGE>();
                List<TBL_SFC_PACKAGE_LOG> listLog = new List<TBL_SFC_PACKAGE_LOG>();
                string labelTemplateCode = GetLabelTemplate("PackageInner", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                while (sumQty > 0)
                {
                    //循环生成内箱
                    TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();
                    TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
                    decimal cQtyN = 0;//内箱数量
                    if (sumQty > cQty)
                    {
                        cQtyN = cQty;
                    }
                    else
                    {
                        cQtyN = sumQty;
                    }
                    entityN.CBARCODE = listCodeN[countIndexN];
                    entityN.CITEM_ID = model.CITEM_ID;
                    entityN.CLEVEL = 1;
                    entityN.CQTY = cQtyN;
                    entityN.CCYCLE = model.CCYCLE;
                    entityN.CBATCH_NUMBER = model.CBATCH_NUMBER;
                    entityN.CPACKING_TIME = dt;
                    entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                    entityN.CUSER_CREATED = user;
                    entityN.CDATETIME_CREATED = dt;
                    entityN.CREMARK = model.CREMARK;
                    entityN.CITEM_CODE = modelItem.CITEM_NO;
                    entityN.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                    if (modelMo != null)
                    {
                        entityN.CORDER_NO = modelMo.CORDER_NO;
                        entityN.CMO_LOT = modelMo.CMO_LOT;
                        entityN.CORDER_ID = modelMo.CID;
                    }
                    entityN.CPARENT_ID = 0;//父ID
                    entityN.CLABEL_TEMPLATE_NO = labelTemplateCode;
                    listPack.Add(entityN);
                    logN.CBARCODE = entityN.CBARCODE;
                    logN.COPERATE_TYPE = 1;
                    logN.CDATETIME_CREATED = dt;
                    logN.CUSER_CREATED = user;
                    logN.CREMARK = "内箱标签打印";
                    listLog.Add(logN);

                    countIndexN++;
                    sumQty = sumQty - cQtyN;
                }
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(listPack).ExecuteCommand();
                if (dadd != countN)
                {
                    rst.Success = false;
                    rst.Content = "新增失败，已回滚！";
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(listLog).ExecuteCommand();
                rst.Datas = listPack;
                rst.Success = true;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 外箱标签打印：通过内箱条码获取数据
        /// </summary>
        /// <param name="barcode"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public dynamic GetPackageRule(string barcode, long ruleId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(barcode))
                {
                    rst.Content = $"内箱条码不能为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_SFC_PACKAGE modelPack = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_BD_ITEM>((a, b) => new object[] {
                JoinType.Left, a.CITEM_ID==b.CID})
                    .Where((a, b) => a.CSTATE == "A" && a.CBARCODE == barcode && a.CLEVEL == 1)
                    .Select((a, b) => new TBL_SFC_PACKAGE
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CITEM_CODE = b.CITEM_NO
                    }).First();
                if (modelPack == null)
                {
                    rst.Content = $"内箱条码{barcode}不存在!";
                    rst.Success = false;
                    return rst;
                }
                if (modelPack.CPARENT_ID != 0)
                {
                    rst.Content = $"内箱条码{barcode}已经装箱，不能重复装箱!";
                    rst.Success = false;
                    return rst;
                }
                TBL_SFC_PACKAGE_RULE modelRule = new TBL_SFC_PACKAGE_RULE();
                if (ruleId == 0)
                {
                    //通过产品型号获取包装规则
                    modelRule = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE_LINK, TBL_SFC_PACKAGE_RULE>((a, b) => new object[] {
                        JoinType.Inner, a.CPACKAGE_RULE_ID==b.CID})
                        .Where((a, b) => b.CSTATE == "A" && b.CRULE_TYPE == 1 && a.CITEM_ID == modelPack.CITEM_ID)
                        .Select((a, b) => new TBL_SFC_PACKAGE_RULE
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                        }).First();
                    if (modelRule == null || !string.IsNullOrEmpty(modelRule.CRULE_NAME))
                    {
                        TBL_BD_CUSTOMER modelCustomer = DBProvider.MainDB.Queryable<TBL_BD_CUSTOMER>().Where(a => a.CSTATE == "A" && a.CUSTOMER_NO == modelPack.CCUSTOMER_CODE).First();
                        if (modelCustomer != null)
                        {
                            //通过客户获取包装规则
                            modelRule = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE_LINK, TBL_SFC_PACKAGE_RULE>((a, b) => new object[] {
                            JoinType.Inner, a.CPACKAGE_RULE_ID==b.CID})
                            .Where((a, b) => b.CSTATE == "A" && b.CRULE_TYPE == 1 && a.CCUSTOMER_ID == modelCustomer.CID)
                            .Select((a, b) => new TBL_SFC_PACKAGE_RULE
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(b.CID)
                            }).First();
                        }
                    }
                    if (modelRule == null || !string.IsNullOrEmpty(modelRule.CRULE_NAME))
                    {
                        //获取默认包装规则
                        modelRule = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE, TBL_SFC_PACKAGE_RULE_LINK>((a, b) => new object[] {
                            JoinType.Left, a.CID==b.CPACKAGE_RULE_ID})
                            .Where((a, b) => a.CSTATE == "A" && a.CRULE_TYPE == 1 && b.CPACKAGE_RULE_ID == null)
                            .Select((a, b) => new TBL_SFC_PACKAGE_RULE
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID)
                            }).First();
                    }
                    if (modelRule == null)
                    {
                        modelRule = new TBL_SFC_PACKAGE_RULE();
                    }
                }
                else
                {
                    modelRule = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_RULE>().Where(a => a.CID == ruleId).First();
                    if (modelRule == null)
                    {
                        rst.Content = $"包装规则Id{ruleId}在系统不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }
                rst.Content = $"条码{barcode}扫描成功";
                rst.Datas = new { PACKAGE_INFO = modelPack, PACKAGE_RULE = modelRule };
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
        /// <summary>
        /// 外箱标签打印
        /// </summary>
        /// <returns></returns>
        public dynamic OuterBoxPrint(List<TBL_SFC_PACKAGE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = $"内箱条码不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                TBL_SFC_PACKAGE entity = new TBL_SFC_PACKAGE();
                TBL_SFC_PACKAGE_LOG logW = new TBL_SFC_PACKAGE_LOG();
                string labelTemplateCode = GetLabelTemplate("PackageOuter", list[0].CITEM_ID, list[0].CCUSTOMER_CODE);

                string ids = "";
                decimal? cqtyW = 0;
                foreach (var item in list)
                {
                    cqtyW = cqtyW + item.CQTY;
                    item.CPARENT_ID = entity.CID;
                    ids = ids + item.CID + ",";
                }
                List<string> listCode = GetCodeByRule("RULE_PACK_W", 1).Result;
                entity.CBARCODE = listCode[0];
                entity.CLEVEL = 2;
                entity.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                entity.CQTY =  (decimal)cqtyW;
                entity.CUSER_CREATED = user;
                entity.CDATETIME_CREATED = dt;
                entity.CPACKING_TIME = dt;
                entity.CITEM_ID = list[0].CITEM_ID;
                entity.CORDER_NO = list[0].CORDER_NO;
                entity.CMO_LOT = list[0].CMO_LOT;
                entity.CORDER_ID = list[0].CORDER_ID;
                entity.CCYCLE = list[0].CCYCLE;
                entity.CBATCH_NUMBER = list[0].CBATCH_NUMBER;
                entity.CCUSTOMER_CODE = list[0].CCUSTOMER_CODE;
                entity.CITEM_CODE = list[0].CITEM_CODE;
                entity.CLABEL_TEMPLATE_NO = labelTemplateCode;

                logW.CBARCODE = entity.CBARCODE;
                logW.COPERATE_TYPE = 2;
                logW.CDATETIME_CREATED = dt;
                logW.CUSER_CREATED = user;
                logW.CREMARK = "外箱标签打印，内箱CID:" + ids;

                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(entity).ExecuteCommand();
                if (dadd != 1)
                {
                    rst.Success = false;
                    rst.Content = "外箱新增失败，已回滚！";
                    return rst;
                }
                var dupdate = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(list).ExecuteCommand();
                if (dupdate != list.Count)
                {
                    rst.Success = false;
                    rst.Content = "内箱新增失败，已回滚！";
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(logW).ExecuteCommand();
                rst.Success = true;
                rst.Datas = entity;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取打印标签模板
        /// </summary>
        /// <param name="labelTemplateType"></param>
        /// <param name="itemId"></param>
        /// <param name="customerCode"></param>
        /// <returns></returns>
        public string GetLabelTemplate(string labelTemplateType, long? itemId, string customerCode)
        {
            string labelTemplateCode = "";
            TBL_BD_TEMPLATE model = new TBL_BD_TEMPLATE();
            //1.0 根据产品获取打印标签模板
            model = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b, c) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Inner, b.CTEMPLATE_GROUP_ID==c.CID})
                .Where((a, b, c) => a.CITEM_ID == itemId && c.CTEMPLATE_GROUP_NO == labelTemplateType)
                .Select((a, b, c) => new TBL_BD_TEMPLATE
                {
                    CTEMPLATE_NO = b.CTEMPLATE_NO
                }).First();
            if (model == null)
            {
                //2.0 根据客户获取打印标签模板
                TBL_BD_CUSTOMER customer = DBProvider.MainDB.Queryable<TBL_BD_CUSTOMER>().Where(a => a.CUSTOMER_NO == customerCode).First();
                if (customer != null)
                {
                    model = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b, c) => new object[] {
                    JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Inner, b.CTEMPLATE_GROUP_ID==c.CID})
                    .Where((a, b, c) => a.CCUSTOMER_ID == customer.CID && c.CTEMPLATE_GROUP_NO == labelTemplateType)
                    .Select((a, b, c) => new TBL_BD_TEMPLATE
                    {
                        CTEMPLATE_NO = b.CTEMPLATE_NO
                    }).First();
                }
            }
            if (model == null)
            {
                //3.0 返回默认标签
                if (labelTemplateType == "PackageInner")
                {
                    labelTemplateCode = "PACKAGE_INNER";//默认内箱
                }
                if (labelTemplateType == "PackageOuter")
                {
                    labelTemplateCode = "PACKAGE_OUTER";//默认外箱
                }
            }
            else
            {
                labelTemplateCode = model.CTEMPLATE_NO;
            }
            return labelTemplateCode;
        }

        /// <summary>
        /// 根据内箱获取信息
        /// </summary>
        /// <param name="Barcode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBarcode_N(string Barcode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT top 1 a.CID,a.CPARENT_ID,a.CBARCODE,a.CQTY,a.CORDER_NO,a.CORDER_ID,a.CITEM_ID,b.CITEM_NO CITEM_CODE,a.CCYCLE,a.CBATCH_NUMBER,a.CMO_LOT,
                                         a.CCUSTOMER_CODE,b.CCUSTOMER_MATERIAL,b.CCUSTOMER_MODEL,b.CITEM_WEIGHT,c.CEND_CUSTOMER,a.CPARAM_VALUE,a.XOUT,a.EXPAND1,d.EXPAND1 EXPAND1_W
                FROM dbo.TBL_SFC_PACKAGE a LEFT JOIN dbo.TBL_BD_ITEM b ON a.CITEM_ID=b.CID LEFT JOIN dbo.TBL_MO c ON a.CORDER_ID=c.CID
             LEFT JOIN TBL_SFC_PACKAGE d ON a.CPARENT_ID=d.CID
                 WHERE a.CLEVEL=1 AND  a.CBARCODE='{Barcode}'");
                if (datas == null || datas.Rows.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = "信息获取失败";
                    rst.Datas = datas;
                }
                else
                {
                    rst.Success = true;
                    rst.Content = "模版数据获取成功!";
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
        /// WPF外箱标签打印 接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public dynamic OuterBoxPrintAll(List<TBL_SFC_PACKAGE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = $"内箱条码不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                TBL_SFC_PACKAGE entity = new TBL_SFC_PACKAGE();
                TBL_SFC_PACKAGE_LOG logW = new TBL_SFC_PACKAGE_LOG();
                //string labelTemplateCode = GetLabelTemplate("PackageOuter", list[0].CITEM_ID, list[0].CCUSTOMER_CODE);

                string ids = "";
                decimal? cqtyW = 0;
                foreach (var item in list)
                {
                    cqtyW = cqtyW + item.CQTY;
                    item.CPARENT_ID = entity.CID;
                    ids = ids + item.CID + ",";
                }

                Dictionary<string, string> dicParam = new Dictionary<string, string>();
                dicParam.Add("CCUSTOMER_MATERIAL", list[0].CCUSTOMER_MATERIAL.Replace("-", ""));
                dicParam.Add("CCYCLE", list[0].CCYCLE);

                List<string> listCode = GetCodeByRule3("A36Numble", 1, dicParam).Result;


                entity.CBARCODE = listCode[0];
                entity.CLEVEL = 2;
                entity.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                entity.CQTY = (decimal)cqtyW;
                entity.CUSER_CREATED = list[0].CUSER_CREATED;
                entity.CDATETIME_CREATED = dt;
                entity.CPACKING_TIME = dt;
                entity.CITEM_ID = list[0].CITEM_ID;
                entity.CORDER_NO = list[0].CORDER_NO;
                entity.CMO_LOT = list[0].CMO_LOT;
                entity.CORDER_ID = list[0].CORDER_ID;

                var maxCCYCLE = list.Max(x => Convert.ToDouble(x.CCYCLE));
                entity.CCYCLE = maxCCYCLE.ToString();
                entity.CBATCH_NUMBER = list[0].CBATCH_NUMBER;
                entity.CCUSTOMER_CODE = list[0].CCUSTOMER_CODE;
                entity.CITEM_CODE = list[0].CITEM_CODE;
                entity.CLABEL_TEMPLATE_NO = "";
                entity.CREMARK = list[0].CREMARK;
                entity.XOUT = list[0].XOUT;
                entity.EXPAND1 = list[0].EXPAND1_W;

                logW.CBARCODE = entity.CBARCODE;
                logW.COPERATE_TYPE = 2;
                logW.CDATETIME_CREATED = dt;
                logW.CUSER_CREATED = user;
                logW.CREMARK = "外箱标签打印，内箱CID:" + ids;

                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(entity).ExecuteCommand();
                if (dadd != 1)
                {
                    rst.Success = false;
                    rst.Content = "外箱新增失败，已回滚！";
                    return rst;
                }
                var dupdate = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(list).ExecuteCommand();
                if (dupdate != list.Count)
                {
                    rst.Success = false;
                    rst.Content = "内箱新增失败，已回滚！";
                    return rst;
                }
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(logW).ExecuteCommand();
                rst.Success = true;
                rst.Datas = entity;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 报废
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic ScrapBox(List<TBL_SFC_PACKAGE> list)
        {
            FunctionResult rst = new FunctionResult();

            List<TBL_SFC_PACKAGE> PList = new List<TBL_SFC_PACKAGE>();
            List<TBL_SFC_PACKAGE> ParentList = new List<TBL_SFC_PACKAGE>();//父级箱数量还原

            foreach (TBL_SFC_PACKAGE item in list)
            {
                TBL_SFC_PACKAGE modelPack = new TBL_SFC_PACKAGE();
                TBL_SFC_PACKAGE ParentModel = new TBL_SFC_PACKAGE();
                modelPack = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(a => a.CID == item.CID).First();

                modelPack.CSTATUS = "PACKAGE_BARCODE_STATUS_9";
                modelPack.ScrapUser = item.ScrapUser;
                modelPack.ScrapDateTime = item.ScrapDateTime;
                PList.Add(modelPack);

                ParentModel = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(a => a.CID == modelPack.CPARENT_ID).First();//父箱

                if (ParentModel != null)
                {
                    ParentModel.CQTY = ParentModel.CQTY - modelPack.CQTY;
                    var updatee2 = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(ParentModel).ExecuteCommand();//更新父箱数量
                }
                //ParentList.Add(ParentModel);

            }


            try
            {
                if (PList == null || PList.Count == 0)
                {
                    rst.Content = $"内箱条码不能都为空!";
                    rst.Success = false;
                    return rst;
                }

                var dupdate = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(PList).ExecuteCommand();



                if (dupdate > 0)
                {
                    rst.Content = $"报废成功!";
                    rst.Success = true;
                    return rst;
                }
            }
            catch (Exception ex)
            {

                rst.Content = ex.Message;
                rst.Success = false;
                return rst;
            }

            return rst;
        }


        /// <summary>
        /// 合箱
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic MergeBoxPrint(List<TBL_SFC_PACKAGE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = $"合箱信息不能都为空!";
                    rst.Success = false;
                    return rst;
                }


                TBL_SFC_PACKAGE entity = new TBL_SFC_PACKAGE();//新内箱
                List<TBL_SFC_PACKAGE> listN = new List<TBL_SFC_PACKAGE>();//旧内箱集合


                entity.CID = YitIdHelper.NextId();//新箱CID
                string labelTemplateCode = GetLabelTemplate("PackageOuter", list[0].CITEM_ID, list[0].CCUSTOMER_CODE);
                decimal? Nqty = 0;
                foreach (var item in list)
                {
                    Nqty = Nqty + item.CQTY;
                    TBL_SFC_PACKAGE entityN = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(a => a.CID == item.CID).First();//老内箱
                    entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_9";
                    entityN.CSPLIT_ID = entity.CID;
                    entityN.CSPLIT_DATETIME = DateTime.Now;
                    listN.Add(entityN);
                }

                //生产新箱
                List<string> listCode = GetCodeByRule("RULE_PACK_N", 1).Result;
                entity.CBARCODE = listCode[0];
                entity.CLEVEL = 1;
                entity.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                entity.CQTY =(decimal)Nqty;
                entity.CUSER_CREATED = list[0].CUSER_CREATED;
                entity.CDATETIME_CREATED = DateTime.Now;
                entity.CITEM_ID = list[0].CITEM_ID;
                entity.CORDER_NO = list[0].CORDER_NO;
                entity.CMO_LOT = list[0].CMO_LOT;
                entity.CORDER_ID = list[0].CORDER_ID;
                entity.CCYCLE = list[0].CCYCLE;
                entity.CBATCH_NUMBER = list[0].CBATCH_NUMBER;
                entity.CCUSTOMER_CODE = list[0].CCUSTOMER_CODE;
                entity.CITEM_CODE = list[0].CITEM_CODE;
                entity.CQTY = (decimal)Nqty;//总数
                entity.CLABEL_TEMPLATE_NO = labelTemplateCode;


                //增加新内箱
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(entity).ExecuteCommand();
                if (dadd != 1)
                {
                    rst.Success = false;
                    rst.Content = "合箱失败失败，已回滚！";
                    return rst;
                }

                //修改旧内箱信息
                var dupdate = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(listN).ExecuteCommand();
                if (dupdate != list.Count)
                {
                    rst.Success = false;
                    rst.Content = "旧内箱信息更新失败，已回滚！";
                    return rst;
                }

                rst.Success = true;
                rst.Datas = entity;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 拆箱
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic UnpackingBoxPrint(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model == null)
                {
                    rst.Content = $"拆箱信息不能都为空!";
                    rst.Success = false;
                    return rst;
                }


                TBL_SFC_PACKAGE entity = new TBL_SFC_PACKAGE();//新内箱
                List<TBL_SFC_PACKAGE> listN = new List<TBL_SFC_PACKAGE>();//旧内箱集合


                entity.CID = YitIdHelper.NextId();//新箱CID
                string labelTemplateCode = GetLabelTemplate("PackageOuter", model.CITEM_ID, model.CCUSTOMER_CODE);
                TBL_SFC_PACKAGE entityN = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(a => a.CID == model.CID).First();//老内箱
                entityN.CSPLIT_ID = entity.CID;
                entityN.CSPLIT_DATETIME = DateTime.Now;
                entityN.CQTY = (decimal)model.CQTY - (decimal)model.SPLIT_QTY;//老内箱数量扣减
                listN.Add(entityN);

                //生产新箱
                List<string> listCode = GetCodeByRule("RULE_PACK_N", 1).Result;
                entity.CBARCODE = listCode[0];
                entity.CLEVEL = 1;
                entity.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                entity.CQTY = (decimal)model.SPLIT_QTY;//拆分的数量
                entity.CUSER_CREATED = model.CUSER_CREATED;
                entity.CDATETIME_CREATED = DateTime.Now;
                entity.CITEM_ID = model.CITEM_ID;
                entity.CORDER_NO = model.CORDER_NO;
                entity.CMO_LOT = model.CMO_LOT;
                entity.CORDER_ID = model.CORDER_ID;
                entity.CCYCLE = model.CCYCLE;
                entity.CBATCH_NUMBER = model.CBATCH_NUMBER;
                entity.CCUSTOMER_CODE = model.CCUSTOMER_CODE;
                entity.CITEM_CODE = model.CITEM_CODE;
                entity.CLABEL_TEMPLATE_NO = labelTemplateCode;
                entity.CPARENT_ID = model.CPARENT_ID;


                //增加新内箱
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(entity).ExecuteCommand();
                if (dadd != 1)
                {
                    rst.Success = false;
                    rst.Content = "合箱失败失败，已回滚！";
                    return rst;
                }

                //修改旧内箱信息
                var dupdate = DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(listN).ExecuteCommand();
                if (dupdate != 1)
                {
                    rst.Success = false;
                    rst.Content = "旧内箱信息更新失败，已回滚！";
                    return rst;
                }

                rst.Success = true;
                rst.Datas = entity;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 生成条码
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic GeneratePrint(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CITEM_ID == 0)
                {
                    rst.Content = $"产品Id不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{model.CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                TBL_MO modelMo = null;
                if (!string.IsNullOrEmpty(model.CORDER_NO))
                {
                    modelMo = DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == model.CORDER_NO).First();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{model.CORDER_NO}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{model.CORDER_NO}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }
                if (model.SUM_QTY == null && model.SUM_QTY == 0)
                {
                    rst.Content = $"本次打印数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY == null && model.CQTY == 0)
                {
                    rst.Content = $"单包数量不能为空!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (string.IsNullOrEmpty(user) || user == "UNKNOWN")
                {
                    user = model.PrintUser;
                }

                decimal cBoxqty = 0;//每箱标准数
                decimal cQty = Convert.ToDecimal(model.SetQTY);//单包数量
                decimal sumQty = Convert.ToDecimal(model.SUM_QTY);//本次打印数量

                //int countW = 0;//外箱数
                //List<string> listCodeW = null;//外箱编码规则
                //int countIndexW = 0;//外箱编码规则计数器
                int countN = 0;//内箱数
                List<string> listCodeN = null;//内箱编码规则
                int countIndexN = 0;//内箱编码规则计数器

                List<string> ListNoW = null;//外箱流水号
                List<string> ListNoN = null;//内箱流水号


                //if (model.CIS_BILAYER == 1)
                //{
                //    if (model.CBOX_QTY == null && model.CBOX_QTY == 0)
                //    {
                //        rst.Content = $"每箱标准数不能为空!";
                //        rst.Success = false;
                //        return rst;
                //    }
                //    cBoxqty = Convert.ToDecimal(model.CBOX_QTY);
                //    countW = Convert.ToInt32(Math.Ceiling(sumQty / (cQty * cBoxqty)));



                //    Dictionary<string, string> dicParam = new Dictionary<string, string>();
                //    dicParam.Add("CCUSTOMER_MATERIAL", modelItem.CCUSTOMER_MATERIAL.Trim().Replace("-", ""));
                //    dicParam.Add("CCYCLE", model.CCYCLE);

                //    listCodeW = GetCodeByRule3("A36Numble", countW, dicParam).Result;//离线外箱生成规则
                //}

                Dictionary<string, string> dicParam2 = new Dictionary<string, string>();
                dicParam2.Add("CCUSTOMER_MATERIAL", modelItem.CCUSTOMER_MATERIAL.Replace("-", ""));
                dicParam2.Add("CCYCLE", model.CCYCLE);

                countN = Convert.ToInt32(Math.Ceiling(sumQty / cQty));
                listCodeN = GetCodeByRule3("A36Numble", countN, dicParam2).Result;//离线内箱生成规则 A36_RULE_PACK_N


                TBL_BD_FUNCTION_VW RoutelModel = DBProvider.MainDB.Queryable<TBL_BD_FUNCTION_VW>().Where(x => x.CVALUE == 187301304832070 && x.CITEM_ID == model.CITEM_ID).First();

                if (RoutelModel != null)
                {
                    //ListNoW = GetCodeByRule("Numble1", countW).Result;//外箱流水号生成规则 Numble1

                    ListNoN = GetCodeByRule("Numble1", countN).Result;//内箱流水号生成规则 Numble1
                }




                List<TBL_SFC_PACKAGE> listPack = new List<TBL_SFC_PACKAGE>();
                List<TBL_SFC_PACKAGE_LOG> listLog = new List<TBL_SFC_PACKAGE_LOG>();
                string labelTemplateCodeN = GetLabelTemplate("PackageInner", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                string labelTemplateCodeW = GetLabelTemplate("PackageOuter", model.CITEM_ID, modelItem.CUSTOMER_CODE);
                while (sumQty > 0)
                {
                    TBL_SFC_PACKAGE entityW = new TBL_SFC_PACKAGE();
                    TBL_SFC_PACKAGE_LOG logW = new TBL_SFC_PACKAGE_LOG();
                    decimal cQtyW = 0;//外箱数量
                    //if (model.CIS_BILAYER == 1)
                    //{
                    //    if (sumQty > cQty * cBoxqty)
                    //    {
                    //        cQtyW = cQty * cBoxqty;
                    //    }
                    //    else
                    //    {
                    //        cQtyW = sumQty;
                    //    }
                    //    entityW.CID = YitIdHelper.NextId();
                    //    entityW.CBARCODE = listCodeW[countIndexW];
                    //    entityW.CITEM_ID = model.CITEM_ID;
                    //    entityW.CLEVEL = 2;
                    //    entityW.CQTY = cQtyW;
                    //    entityW.CCYCLE = model.CCYCLE;
                    //    entityW.CREMARK = model.CCYCLE;
                    //    entityW.CBATCH_NUMBER = model.CBATCH_NUMBER;
                    //    entityW.CPACKING_TIME = dt;
                    //    entityW.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                    //    entityW.CUSER_CREATED = user;
                    //    entityW.CDATETIME_CREATED = dt;
                    //    //entityW.CREMARK = model.CREMARK;
                    //    entityW.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                    //    entityW.CITEM_CODE = modelItem.CITEM_NO;
                    //    entityW.CITEM_NAME = modelItem.CITEM_NAME;
                    //    entityW.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                    //    entityW.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                    //    entityW.CLABEL_TEMPLATE_NO = labelTemplateCodeW;
                    //    entityW.CPARAM_VALUE = model.CPARAM_VALUE;
                    //    entityW.XOUT = model.XOUT;
                    //    entityW.CSALES_ORDER = model.CSALES_ORDER;
                    //    if (RoutelModel != null)
                    //    {
                    //        entityW.EXPAND1 = ListNoW[countIndexW];
                    //    }
                    //    else
                    //    {
                    //        entityW.EXPAND1 = "";
                    //    }
                    //    if (modelMo != null)
                    //    {
                    //        entityW.CORDER_NO = modelMo.CORDER_NO;
                    //        entityW.CMO_LOT = modelMo.CMO_LOT;
                    //        entityW.CORDER_ID = modelMo.CID;
                    //    }
                    //    listPack.Add(entityW);
                    //    logW.CBARCODE = entityW.CBARCODE;
                    //    logW.COPERATE_TYPE = 6;
                    //    logW.CDATETIME_CREATED = dt;
                    //    logW.CUSER_CREATED = user;
                    //    logW.CREMARK = "离线标签打印";
                    //    listLog.Add(logW);
                    //    countIndexW++;
                    //}
                    decimal countSumQty = sumQty;
                    //if (cQtyW > 0)
                    //{
                    //    countSumQty = cQtyW;
                    //}
                    while (countSumQty > 0)
                    {
                        //循环生成内箱
                        TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();
                        TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
                        decimal cQtyN = 0;//内箱数量
                        if (countSumQty > cQty)
                        {
                            cQtyN = cQty;
                        }
                        else
                        {
                            cQtyN = countSumQty;
                        }
                        entityN.CBARCODE = listCodeN[countIndexN];
                        entityN.CITEM_ID = model.CITEM_ID;
                        entityN.CLEVEL = 1;
                        entityN.CQTY = cQtyN;
                        entityN.CCYCLE = model.CCYCLE;
                        entityN.CREMARK = model.CCYCLE;
                        entityN.CBATCH_NUMBER = model.CBATCH_NUMBER;
                        entityN.CPACKING_TIME = dt;
                        entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        entityN.CUSER_CREATED = user;
                        entityN.CDATETIME_CREATED = dt;
                        //entityN.CREMARK = model.CREMARK;
                        entityN.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                        entityN.CITEM_CODE = modelItem.CITEM_NO;
                        entityN.CITEM_NAME = modelItem.CITEM_NAME;
                        entityN.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                        entityN.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                        entityN.CLABEL_TEMPLATE_NO = labelTemplateCodeN;
                        entityN.CMO_ID = model.CMO_ID;
                        entityN.CPARAM_VALUE = model.CPARAM_VALUE;
                        entityN.XOUT = model.XOUT;
                        entityN.CSALES_ORDER = model.CSALES_ORDER;
                        if (RoutelModel != null)
                        {
                            entityN.EXPAND1 = ListNoN[countIndexN];//内箱流水号
                        }
                        else
                        {
                            entityN.EXPAND1 = "";
                        }
                        if (modelMo != null)
                        {
                            entityN.CORDER_NO = modelMo.CORDER_NO;
                            entityN.CMO_LOT = modelMo.CMO_LOT;
                            entityN.CORDER_ID = modelMo.CID;
                        }
                        if (entityW != null && !string.IsNullOrEmpty(entityW.CBARCODE))
                        {
                            entityN.CPARENT_ID = entityW.CID;//父ID
                        }
                        listPack.Add(entityN);
                        logN.CBARCODE = entityN.CBARCODE;
                        logN.COPERATE_TYPE = 6;
                        logN.CDATETIME_CREATED = dt;
                        logN.CUSER_CREATED = user;
                        logN.CREMARK = "离线标签打印，外箱CID:" + entityW.CID.ToString();
                        listLog.Add(logN);

                        countIndexN++;
                        countSumQty = countSumQty - cQtyN;
                        sumQty = sumQty - cQtyN;
                    }
                }
                //var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(listPack).ExecuteCommand();
                //if (dadd != countN + countW)
                //{
                //    rst.Success = false;
                //    rst.Content = "新增失败，已回滚！";
                //    return rst;
                //}
                // DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(listLog).ExecuteCommand();
                rst.Datas = listPack;
                rst.Success = true;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 打印条码新增
        /// </summary>
        /// <param name="ListModel"></param>
        /// <returns></returns>
        public dynamic PrintPackage(List<TBL_SFC_PACKAGE> ListModel)
        {
            FunctionResult rst = new FunctionResult();

            try
            {


                if (ListModel[0].CITEM_ID == 0)
                {
                    rst.Content = $"产品Id不能都为空!";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == ListModel[0].CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{ListModel[0].CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                TBL_MO modelMo = null;
                if (!string.IsNullOrEmpty(ListModel[0].CORDER_NO))
                {
                    modelMo = DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == ListModel[0].CORDER_NO).First();
                    if (modelMo == null)
                    {
                        rst.Content = $"工单{ListModel[0].CORDER_NO}不存在!";
                        rst.Success = false;
                        return rst;
                    }
                    if (modelMo.CITEM_ID == null || modelMo.CITEM_ID == 0)
                    {
                        rst.Content = $"工单{ListModel[0].CORDER_NO}对应产品型号不存在!";
                        rst.Success = false;
                        return rst;
                    }
                }


                decimal cBoxqty = 0;//每箱标准数
                decimal cQty = Convert.ToDecimal(ListModel[0].SetQTY);//单包数量
                decimal sumQty = ListModel.Sum(u => Convert.ToDecimal(u.CQTY));//本次打印数量

                int countW = 0;//外箱数
                List<string> listCodeW = null;//外箱编码规则
                int countIndexW = 0;//外箱编码规则计数器
                List<string> ListNoW = null;//外箱流水号

                if (ListModel[0].CIS_BILAYER == 1)
                {
                    if (ListModel[0].CBOX_QTY == null && ListModel[0].CBOX_QTY == 0)
                    {
                        rst.Content = $"每箱标准数不能为空!";
                        rst.Success = false;
                        return rst;
                    }
                    cBoxqty = Convert.ToDecimal(ListModel[0].CBOX_QTY);
                    //countW = Convert.ToInt32(Math.Ceiling(sumQty / (cQty * cBoxqty)));
                    countW = Convert.ToInt32(Math.Ceiling(ListModel.Count / ( cBoxqty)));


                    Dictionary<string, string> dicParam = new Dictionary<string, string>();
                    dicParam.Add("CCUSTOMER_MATERIAL", ListModel[0].CCUSTOMER_MATERIAL.Trim().Replace("-", ""));
                    dicParam.Add("CCYCLE", ListModel[0].CCYCLE);

                    listCodeW = GetCodeByRule3("A36Numble", countW, dicParam).Result;//离线外箱生成规则
                }

                TBL_BD_FUNCTION_VW RoutelModel = DBProvider.MainDB.Queryable<TBL_BD_FUNCTION_VW>().Where(x => x.CVALUE == 187301304832070 && x.CITEM_ID == ListModel[0].CITEM_ID).First();

                if (RoutelModel != null)
                {
                    ListNoW = GetCodeByRule("Numble1", countW).Result;//外箱流水号生成规则 Numble1
                }


                List<TBL_SFC_PACKAGE> ListTemp = null;//临时集合


                List<TBL_SFC_PACKAGE> ListPackage = null;
                List<TBL_SFC_PACKAGE> ListPackage_N = null;

                List<TBL_SFC_PACKAGE> ListPackage_Copy = new List<TBL_SFC_PACKAGE>();

                long WCID = 0;
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;

                if (string.IsNullOrEmpty(user) || user == "UNKNOWN")
                {
                    user = ListModel[0].PrintUser;
                }

                ListPackage = new List<TBL_SFC_PACKAGE>();
                ListTemp = new List<TBL_SFC_PACKAGE>();
                ListPackage_N = new List<TBL_SFC_PACKAGE>();

                ListPackage_Copy = ListModel;

                bool isWflag = true;

                if (ListModel[0].CIS_BILAYER == 1)//需要生成外箱
                {
                    foreach (var item in ListModel)
                    {
                        if (isWflag)//生成外箱
                        {
                            TBL_SFC_PACKAGE entityW = new TBL_SFC_PACKAGE();
                            decimal cQtyW = 0;//外箱数量
                            if (sumQty > cQty * cBoxqty)
                            {
                                cQtyW = cQty * cBoxqty;
                            }
                            else
                            {
                                cQtyW = sumQty;
                            }
                            entityW.CID = YitIdHelper.NextId();
                            WCID = entityW.CID;
                            entityW.CBARCODE = listCodeW[countIndexW];
                            entityW.CITEM_ID = ListModel[0].CITEM_ID;
                            entityW.CLEVEL = 2;
                            entityW.CQTY = cQtyW;
                            entityW.CCYCLE = ListModel[0].CCYCLE;
                            entityW.CREMARK = ListModel[0].CCYCLE;
                            entityW.CBATCH_NUMBER = ListModel[0].CBATCH_NUMBER;
                            entityW.CPACKING_TIME = DateTime.Now;
                            entityW.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                            entityW.CUSER_CREATED = user;
                            entityW.CDATETIME_CREATED = DateTime.Now;
                            //entityW.CREMARK = model.CREMARK;
                            entityW.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                            entityW.CITEM_CODE = modelItem.CITEM_NO;
                            entityW.CITEM_NAME = modelItem.CITEM_NAME;
                            entityW.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                            entityW.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                            entityW.CLABEL_TEMPLATE_NO = "";
                            entityW.CPARAM_VALUE = ListModel[0].CPARAM_VALUE;
                            entityW.XOUT = ListModel[0].XOUT;
                            entityW.CSALES_ORDER = ListModel[0].CSALES_ORDER;
                            if (RoutelModel != null)
                            {
                                entityW.EXPAND1 = ListNoW[countIndexW];
                            }
                            else
                            {
                                entityW.EXPAND1 = "";
                            }
                            if (modelMo != null)
                            {
                                entityW.CORDER_NO = modelMo.CORDER_NO;
                                entityW.CMO_LOT = modelMo.CMO_LOT;
                                entityW.CORDER_ID = modelMo.CID;
                            }

                            ListPackage.Add(entityW);

                        }


                       

                        var ListCount = ListPackage.ToList().Where(a => a.CPARENT_ID == WCID);//本次打印数量

                        if (ListCount.Count() == cBoxqty)  //每箱标准数
                        {
                            isWflag = true;
                            
                        }
                        else
                        {
                            TBL_SFC_PACKAGE Model1 = new TBL_SFC_PACKAGE();

                            Model1.CID = YitIdHelper.NextId();
                            Model1.CPARENT_ID = WCID;
                            Model1.CBARCODE = item.CBARCODE;
                            Model1.CITEM_ID = item.CITEM_ID;
                            Model1.CLEVEL = item.CLEVEL;
                            Model1.CQTY = item.CQTY;
                            Model1.CCYCLE = item.CCYCLE;
                            Model1.CREMARK = item.CCYCLE;
                            Model1.CBATCH_NUMBER = item.CBATCH_NUMBER;
                            Model1.CPACKING_TIME = DateTime.Now;
                            Model1.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                            Model1.CUSER_CREATED = item.PrintUser;
                            Model1.CCUSTOMER_CODE = item.CCUSTOMER_CODE;
                            Model1.CITEM_CODE = item.CITEM_CODE;
                            Model1.CITEM_NAME = item.CITEM_NAME;
                            Model1.CCUSTOMER_MATER_NO = item.CCUSTOMER_MATER_NO;
                            Model1.CCUSTOMER_MATER_NAME = item.CCUSTOMER_MATER_NAME;
                            Model1.CLABEL_TEMPLATE_NO = "";
                            Model1.CPARAM_VALUE = item.CPARAM_VALUE;
                            Model1.XOUT = item.XOUT;
                            Model1.CSALES_ORDER = item.CSALES_ORDER;
                            Model1.EXPAND1 = item.EXPAND1;
                            Model1.CMO_ID = item.CMO_ID;
                            Model1.CORDER_ID = item.CORDER_ID;
                            Model1.CMO_LOT = item.CMO_LOT;
                            Model1.CORDER_NO = item.CORDER_NO;
                            ListPackage.Add(Model1);
                            isWflag = false;
                        }
                    }
                }
                else
                {
                    //直接生成内箱
                    foreach (var item in ListModel)
                    {
                        TBL_SFC_PACKAGE Model = new TBL_SFC_PACKAGE();

                        Model.CID = item.CID;
                        Model.CPARENT_ID = item.CID;
                        Model.CBARCODE = item.CBARCODE;
                        Model.CITEM_ID = item.CITEM_ID;
                        Model.CLEVEL = item.CLEVEL;
                        Model.CQTY = item.CQTY;
                        Model.CCYCLE = item.CCYCLE;
                        Model.CREMARK = item.CCYCLE;
                        Model.CBATCH_NUMBER = item.CBATCH_NUMBER;
                        Model.CPACKING_TIME = DateTime.Now;
                        Model.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                        Model.CUSER_CREATED = item.PrintUser;
                        Model.CCUSTOMER_CODE = item.CCUSTOMER_CODE;
                        Model.CITEM_CODE = item.CITEM_CODE;
                        Model.CITEM_NAME = item.CITEM_NAME;
                        Model.CCUSTOMER_MATER_NO = item.CCUSTOMER_MATER_NO;
                        Model.CCUSTOMER_MATER_NAME = item.CCUSTOMER_MATER_NAME;
                        Model.CLABEL_TEMPLATE_NO = "";
                        Model.CPARAM_VALUE = item.CPARAM_VALUE;
                        Model.XOUT = item.XOUT;
                        Model.CSALES_ORDER = item.CSALES_ORDER;
                        Model.EXPAND1 = item.EXPAND1;
                        Model.CMO_ID = item.CMO_ID;
                        Model.CORDER_ID = item.CORDER_ID;
                        Model.CMO_LOT = item.CMO_LOT;
                        Model.CORDER_NO = item.CORDER_NO;
                        ListPackage.Add(Model);
                    }
                }

                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(ListPackage).ExecuteCommand();
                if (dadd <= 0)
                {
                    rst.Success = false;
                    rst.Content = "新增失败，已回滚！";
                    return rst;
                }

                rst.Datas = ListPackage;
                rst.Success = true;
                rst.Content = $"保存成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        /// <summary>
        /// 获取打印参数
        /// </summary>
        /// <param name="packageOutId"></param>
        /// <param name="orderId"></param>
        /// <param name="itemId"></param>
        /// <param name="cycle"></param>
        /// <param name="lotNo"></param>
        /// <param name="packageDate"></param>
        /// <param name="remark"></param>
        /// <param name="cqty"></param>
        /// <param name="cbarcode"></param>
        /// <param name="Batch_Number"></param>
        /// <param name="xout"></param>
        /// <param name="cproduction_date"></param>
        /// <param name="cps_datetime"></param>
        /// <param name="EXPAND1"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPACKAGE_VARIABLE(long packageOutId, long orderId, long itemId, string cycle, string lotNo,
            string packageDate, string remark, int cqty, string cbarcode, string Batch_Number, string xout,string cproduction_date, 
            string cps_datetime, string EXPAND1)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@packageOutId", packageOutId);
                var p2 = new SugarParameter("@orderId", orderId);
                var p3 = new SugarParameter("@itemId", itemId);
                var p4 = new SugarParameter("@cycle", cycle);
                var p5 = new SugarParameter("@lotNo", lotNo);
                var p6 = new SugarParameter("@packageDate", packageDate);
                var p7 = new SugarParameter("@remark", remark);
                var p8 = new SugarParameter("@cqty", cqty);
                var p9 = new SugarParameter("@cbarcode", cbarcode);
                var p10 = new SugarParameter("@Batch_Number", Batch_Number);
                var p11 = new SugarParameter("@Fork_Plate", xout);
                var p12 = new SugarParameter("@cproduction_date", cproduction_date);
                var p13 = new SugarParameter("@cps_datetime", cps_datetime);
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_PACKAGE_VARIABLE", p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13);

                rst.Datas = page;
                //rst.TotalRows = Convert.ToInt32(p4.Value);
            }
            catch (Exception)
            {

                throw;
            }

            return rst;
        }

        /// <summary>
        /// 获取流水号字段
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetSFC_PACKAGE_RULENO(long itemId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@itemId", itemId);
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_PACKAGE_RULENO", p1);

                rst.Datas = page;
            }
            catch (Exception)
            {
                throw;
            }

            return rst;
        }
        /// <summary>
        /// 获取编码规则变量
        /// </summary>
        /// <param name="ruleID"></param>
        /// <param name="orderNo"></param>
        /// <param name="cycle"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetSFC_PACKAGE_RULE(long ruleID, string orderNo, string cycle)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@ruleID", ruleID);
                var p2 = new SugarParameter("@orderNo", orderNo);
                var p3 = new SugarParameter("@cycle", cycle);
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_PACKAGE_RULE", p1, p2, p3);

                rst.Datas = page;
            }
            catch (Exception)
            {
                throw;
            }

            return rst;
        }


        /// <summary>
        /// 获取编码规则变量
        /// </summary>
        /// <param name="ruleID"></param>
        /// <param name="orderNo"></param>
        /// <param name="cycle"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetSFC_PACKAGE_RULEJYDZ(long ruleID, string orderNo, string cycle,string qty)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@ruleID", ruleID);
                var p2 = new SugarParameter("@orderNo", orderNo);
                var p3 = new SugarParameter("@cycle", cycle);
                var p4 = new SugarParameter("@qty", qty);
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_PACKAGE_RULE", p1, p2, p3,p4);

                rst.Datas = page;
            }
            catch (Exception)
            {
                throw;
            }

            return rst;
        }

        /// <summary>
        /// 根据多个工单查询在线数量
        /// </summary>
        /// <param name="OrderNoS"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetLineQty(string OrderNoS)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT  isnull(SUM(结存数PCS),0) LineQty FROM [CIMOM_ERP_IFS].[dbo].[ERP_WIP_ROUTES] WHERE 工序='包装'  AND 
                工单号 IN ({OrderNoS})");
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

        /// <summary>
        /// 根据选择工单查询已打印的数量
        /// </summary>
        /// <param name="OrderNoS"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetPrintQty(string OrderNoS)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT  CONVERT(BIGINT,ISNULL(SUM(CQTY),0)) PrintCQTY FROM dbo.TBL_SFC_PACKAGE WHERE CORDER_NO IN({OrderNoS}) AND CSTATUS!='PACKAGE_BARCODE_STATUS_9'
			   AND XOUT!='X-OUT' AND CLEVEL=1");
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




        /// <summary>
        /// 根据配置规则ID
        /// </summary>
        /// <param name="CITEM_ID"></param>
        /// <param name="CITEM_RULE_TYPE"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRule_Id(long CITEM_ID, long CITEM_RULE_TYPE)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"SELECT TOP 1 CRULE_ID 
                                        FROM dbo.TBL_BD_ITEM_RULE
                                        WHERE CITEM_ID={CITEM_ID}  AND CITEM_RULE_TYPE={CITEM_RULE_TYPE}");
                if (datas == null || datas.Rows.Count == 0)
                {
                    rst.Success = true;
                    rst.Content = "信息获取失败";
                    rst.Datas = datas;
                }
                else
                {
                    rst.Success = true;
                    rst.Content = "模版数据获取成功!";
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


        public class TBL_BD_PRODUCT
        {
            public string CCUSTOMER_CODE { get; set; }
            public string CCUSTOMER_MATERIAL { get; set; }
            public string CCUSTOMER_MODEL { get; set; }


        }


        public class VW_MI_PROCESS_GENERAL
        {
            public string CITEM_NO { get; set; }
            public string CPARAM_NAME { get; set; }
            public string CPARAM_VALUE { get; set; }


        }

        public class VW_SFC_PACKAGE_MO_QTY
        {
            public string CORDER_NO { get; set; }
            public int CQTY { get; set; }

        }

        public class TBL_BD_FUNCTION_VW
        {
            public string CKEY { get; set; }
            public long? CVALUE { get; set; }
            public long? CITEM_ID { get; set; }


        }

        public class VW_WIP_Online
        { 
         public string FlowCardNo { get; set; }

            public Double SETS_QTY { get; set; }
        }

        public class VW_WIP_ONLINE_MES
        {
            //public long CID { get; set; }
            public string ProductName { get; set; }
            public int Procwip { get; set; }

        }

        async Task<string> GetCodeByRule2(string RuleCode)
        {
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = 1 };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                //var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.1.67:6682/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst1 != null && rst1.Data.Datas != null)
                {

                    var test2 = rst1.Data.Datas[0];
                    if (test2 != null)
                    {
                        return test2.ToString();
                    }
                    else
                    {
                        return RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", "");
                    }

                }
                else
                {

                    return RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", "");
                }
            }
            catch (Exception ex)
            {

                return RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", "");
            }

        }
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

        async Task<List<string>> GetCodeByRule3(string RuleCode, int qty, Dictionary<string, string> dicParam)
        {
            List<string> lists = new List<string>();
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty, dicParam = dicParam };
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
