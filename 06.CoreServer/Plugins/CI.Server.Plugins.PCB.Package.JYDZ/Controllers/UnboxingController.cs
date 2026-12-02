using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Net;

namespace CI.Server.Plugins.PCB.Package
{
    /// <summary>
    /// 包装拆箱
    /// </summary>
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class UnboxingController : BaseRepository<TBL_BD_ITEM>
    {
        public UnboxingController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 包装拆箱
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBarcodeData(string barcode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE, TBL_BD_ITEM>((a,b)=> new object[] {
                JoinType.Left, a.CITEM_ID==b.CID})
                    .Where((a, b) => a.CSTATE == "A" && a.CBARCODE == barcode)
                    .Select((a, b) => new
                    {
                        a.CBARCODE,
                        a.CSTATUS,
                        a.CPARENT_ID,
                        a.CLEVEL,
                        a.CQTY,
                        b.CITEM_NO,
                        b.CITEM_NAME,
                        b.CITEM_SPEC
                    }).FirstAsync();
                if (datas == null)
                {
                    rst.Content = $"条码{barcode}在系统不存在";
                    rst.Success = false;
                    return rst;
                }
                if (datas.CLEVEL > 1)
                {
                    rst.Content = $"外箱不能拆箱，请扫描内箱条码";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = $"条码{barcode}扫描成功";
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
        /// 条码拆分
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public dynamic BarcodeUnboxing(TBL_SFC_PACKAGE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_SFC_PACKAGE entity = DBProvider.MainDB.Queryable<TBL_SFC_PACKAGE>().Where(a => a.CBARCODE == model.CBARCODE).First();
                if (entity == null)
                {
                    rst.Content = $"条码{model.CBARCODE}在系统不存在";
                    rst.Success = false;
                    return rst;
                }
                if (entity.CLEVEL > 1)
                {
                    rst.Content = $"外箱不能拆箱，请扫描内箱条码";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY == 0)
                {
                    rst.Content = $"拆箱数量不能为0";
                    rst.Success = false;
                    return rst;
                }
                if (model.CQTY >= entity.CQTY)
                {
                    rst.Content = $"拆箱数量必须小于条码数量";
                    rst.Success = false;
                    return rst;
                }
                TBL_BD_ITEM modelItem = DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == entity.CITEM_ID).First();
                if (modelItem == null)
                {
                    rst.Content = $"产品Id{entity.CITEM_ID}不存在!";
                    rst.Success = false;
                    return rst;
                }
                DateTime dt = DateTime.Now;
                string user = CurrentUserName;
                List<string> listCodeN = null;//内箱编码规则
                listCodeN = GetCodeByRule("RULE_PACK_N", 1).Result;
                string labelTemplateCode = GetLabelTemplate("PackageInner", entity.CITEM_ID, modelItem.CUSTOMER_CODE);

                List<TBL_SFC_PACKAGE> listPack = new List<TBL_SFC_PACKAGE>();
                TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();
                TBL_SFC_PACKAGE_LOG logN = new TBL_SFC_PACKAGE_LOG();
                entityN.CBARCODE = listCodeN[0];
                entityN.CITEM_ID = entity.CITEM_ID;
                entityN.CLEVEL = 1;
                entityN.CQTY = model.CQTY;
                entityN.CCYCLE = entity.CCYCLE;
                entityN.CBATCH_NUMBER = entity.CBATCH_NUMBER;
                entityN.CPACKING_TIME = dt;
                entityN.CSTATUS = entity.CSTATUS;
                entityN.CUSER_CREATED = user;
                entityN.CDATETIME_CREATED = dt;
                entityN.CREMARK = entity.CREMARK;
                entityN.CCUSTOMER_CODE = modelItem.CUSTOMER_CODE;//客户代码
                entityN.CITEM_CODE = modelItem.CITEM_NO;
                entityN.CITEM_NAME = modelItem.CITEM_NAME;
                entityN.CCUSTOMER_MATER_NO = modelItem.CCUSTOMER_MATER_NO;
                entityN.CCUSTOMER_MATER_NAME = modelItem.CCUSTOMER_MATER_NAME;
                entityN.CORDER_NO = entity.CORDER_NO;
                entityN.CMO_LOT = entity.CMO_LOT;
                entityN.CORDER_ID = entity.CID;
                entityN.CPARENT_ID = entity.CPARENT_ID;//父ID
                entityN.CLABEL_TEMPLATE_NO = labelTemplateCode;
                entityN.CSPLIT_ID= entity.CID;
                entityN.CSPLIT_DATETIME = dt;
                var dadd = DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE>(entityN).ExecuteCommand();
                if (dadd != 1)
                {
                    rst.Success = false;
                    rst.Content = "新增失败，已回滚！";
                    return rst;
                }
                logN.CBARCODE = entityN.CBARCODE;
                logN.COPERATE_TYPE = 1;
                logN.CDATETIME_CREATED = dt;
                logN.CUSER_CREATED = user;
                logN.CREMARK = "内箱条码拆箱";
                DBProvider.MainDB.Insertable<TBL_SFC_PACKAGE_LOG>(logN).ExecuteCommand();
                entity.CQTY = entity.CQTY - entityN.CQTY;
                entity.CDATETIME_MODIFIED = dt;
                entity.CUSER_MODIFIED = user;
                DBProvider.MainDB.Updateable<TBL_SFC_PACKAGE>(entity).ExecuteCommand();
                listPack.Add(entityN);
                rst.Success = true;
                rst.Datas = listPack;
                rst.Content = $"{model.CBARCODE}拆箱成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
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
