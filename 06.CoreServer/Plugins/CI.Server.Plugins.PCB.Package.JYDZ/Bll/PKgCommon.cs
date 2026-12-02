using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using Elasticsearch.Net;
using KdbndpTypes;
using Microsoft.Extensions.Logging;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SharpYaml.Serialization.Logging;
using Spire.Doc;
using SqlSugar;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;




namespace CI.Server.Plugins.PCB.Package.JYDZ.Bll
{


    public class PKgCommon
    {

        private readonly string APIHOST = "http://192.168.64.84:6682";
        private SqlSugarClient _db;
        public PKgCommon(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 根据产品编号或客户编码获取编码规则
        /// </summary>
        /// <param name="itemNo"></param>
        /// <param name="custCode"></param>
        /// <returns></returns>
        public async Task<TBL_SFC_PACKAGE_RULE> GetPkgRuleInfo(string itemNo, string custCode)
        {
            string sql = @$"
select top 1 a.* from  TBL_SFC_PACKAGE_RULE a
join TBL_SFC_PACKAGE_RULE_LINK b on a.CID = b.CPACKAGE_RULE_ID
join TBL_BD_ITEM c on b.CITEM_ID=c.CID
WHERE c.CITEM_NO='{itemNo}' and a.CSTATE='A' order by cid desc";

            TBL_SFC_PACKAGE_RULE rule = await _db.SqlQueryable<TBL_SFC_PACKAGE_RULE>(sql).FirstAsync();

            if (rule == null)
            {
                // 产品编号没有绑定包装规则，取该客户编码规则
                sql = @$"
select top 1 a.* from TBL_SFC_PACKAGE_RULE a
join TBL_SFC_PACKAGE_RULE_LINK b on a.CID = b.CPACKAGE_RULE_ID
join TBL_BD_CUSTOMER c on b.CCUSTOMER_ID=c.CID
WHERE c.CUSTOMER_NO='{custCode}' and a.CSTATE='A' order by cid desc";
                rule = await _db.SqlQueryable<TBL_SFC_PACKAGE_RULE>(sql).FirstAsync();
            }

            if (rule == null)
            {
                throw new Exception($"该产品及所属的客户（编号：{custCode}）未设置包装规则");
            }

            return rule;

        }



        public List<string> BuildCode(string ruleCode, int qty)
        {
            List<string> codeList = new List<string>();

            DataTable dt = new DataTable();
            if (!ruleCode.Equals("Default"))
            {
                dt = _db.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{ruleCode}'");
            }

            if (dt.Rows.Count == 0)
            {
                for (int i = 0; i < qty; i++)
                {
                    codeList.Add(ruleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                }
                return codeList;
            }

            var Id = dt.Rows[0]["CID"].ToString();

            Auto_Rule_Model model = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty };

            string data = JSONHelper.SerializeJSON<Auto_Rule_Model>(model);

            string apiUrl = $"{APIHOST}/api/bd/RuleGenerator/GetCodeByRuleID";

            string code = "";
            FunctionResult rst1 = HttpWebRequestHelper.Post<FunctionResult>(apiUrl, data);

            if (rst1 != null && rst1.Data.Datas != null)
            {
                for (int i = 0; i < qty; i++)
                {
                    var test2 = rst1.Data.Datas[i];
                    if (test2 != null)
                    {
                        code = test2.ToString();							
                        if (ruleCode.Equals("XIAOMI_OUT_SEQ") || ruleCode.Equals("XIAOMI_INNER_SEQ"))
                        { 
                            code = FormateXiaomiSeq(code);
                        }
						

						codeList.Add(code);
                    }
                    else
                    {
                        codeList.Add(ruleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                    }
                }
            }
            else
            {
                for (int i = 0; i < qty; i++)
                {
                    codeList.Add(ruleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                }
            }

            // return result.data.Datas;

            return codeList;
        }

        /// <summary>
        /// 格式化小米的序列号
        /// </summary>
        /// <param name="seqCode"></param>
        /// <returns></returns>
        private string FormateXiaomiSeq(string seqCode)
        {
            int seq = int.Parse(seqCode.Substring(seqCode.Length - 6));
            string letters = "ABCDEFGHJKLMNPQRSTUVWX";

            int tmp = seq / 100000;

            if (tmp < 1)
            {
                return $"{seqCode.Substring(0, seqCode.Length - 6)}{seq.ToString().PadLeft(5,'0')}";
            }

            string letter = letters[tmp-1].ToString();
            int remainder = seq % 100000;

            return $"{seqCode.Substring(0, seqCode.Length - 6)}{letter}{remainder.ToString().PadLeft(4, '0')}";

		}


        /// <summary>
        /// 获取打印标签模板
        /// </summary>
        /// <param name="labelTemplateType"></param>
        /// <param name="itemId"></param>
        /// <param name="customerCode"></param>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public string GetLabelTemplate(string labelTemplateType, long itemId, string customerCode, out long templateId)
        {
            templateId = 0;
            string labelTemplateCode = "";
            TBL_BD_TEMPLATE model = new TBL_BD_TEMPLATE();
            //1.0 根据产品获取打印标签模板
            model = _db.Queryable<TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b, c) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Inner, b.CTEMPLATE_GROUP_ID==c.CID})
                .Where((a, b, c) => a.CITEM_ID == itemId && c.CTEMPLATE_GROUP_NO == labelTemplateType)
                .Select((a, b, c) => new TBL_BD_TEMPLATE
                {
                    CTEMPLATE_NO = b.CTEMPLATE_NO,
                    CID = b.CID
                }).First();
            if (model == null)
            {
                //2.0 根据客户获取打印标签模板
                TBL_BD_CUSTOMER customer = _db.Queryable<TBL_BD_CUSTOMER>().Where(a => a.CUSTOMER_NO == customerCode).First();
                if (customer != null)
                {
                    model = _db.Queryable<TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b, c) => new object[] {
                    JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Inner, b.CTEMPLATE_GROUP_ID==c.CID})
                    .Where((a, b, c) => a.CCUSTOMER_ID == customer.CID && c.CTEMPLATE_GROUP_NO == labelTemplateType)
                    .Select((a, b, c) => new TBL_BD_TEMPLATE
                    {
                        CTEMPLATE_NO = b.CTEMPLATE_NO,
                        CID = b.CID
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
                templateId = model.CID;
            }
            return labelTemplateCode;
        }

        /// <summary>
        /// 获取打印标签模板
        /// </summary>
        /// <param name="labelTemplateType"></param>
        /// <param name="itemNo"></param>
        /// <param name="customerCode"></param>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public string GetLabelTemplate(string labelTemplateType, string itemNo, string customerCode, out long templateId)
        {
            templateId = 0;
            string labelTemplateCode = "";
            TBL_BD_TEMPLATE model = new TBL_BD_TEMPLATE();
            //1.0 根据产品获取打印标签模板
            model = _db.Queryable<TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP, TBL_BD_ITEM>((a, b, c, d) => new object[] {
                JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Inner, b.CTEMPLATE_GROUP_ID==c.CID
                ,JoinType.Inner,a.CITEM_ID==d.CID
            }
            )
                .Where((a, b, c, d) => d.CITEM_NO == itemNo && c.CTEMPLATE_GROUP_NO == labelTemplateType)
                .Select((a, b, c, d) => new TBL_BD_TEMPLATE
                {
                    CTEMPLATE_NO = b.CTEMPLATE_NO,
                    CID = b.CID
                }).First();
            if (model == null)
            {
                //2.0 根据客户获取打印标签模板
                TBL_BD_CUSTOMER customer = _db.Queryable<TBL_BD_CUSTOMER>().Where(a => a.CUSTOMER_NO == customerCode).First();
                if (customer != null)
                {
                    model = _db.Queryable<TBL_SFC_PACKAGE_LABEL_LINK, TBL_BD_TEMPLATE, TBL_BD_TEMPLATE_GROUP>((a, b, c) => new object[] {
                    JoinType.Inner, a.CTEMPLATE_ID==b.CID,JoinType.Inner, b.CTEMPLATE_GROUP_ID==c.CID})
                    .Where((a, b, c) => a.CCUSTOMER_ID == customer.CID && c.CTEMPLATE_GROUP_NO == labelTemplateType)
                    .Select((a, b, c) => new TBL_BD_TEMPLATE
                    {
                        CTEMPLATE_NO = b.CTEMPLATE_NO,
                        CID = b.CID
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
                templateId = model.CID;
            }
            return labelTemplateCode;
        }

        public async Task<List<TBL_BD_FUNCTION>> GetTagsByTemplateId(long templateId)
        {
            List<TBL_BD_FUNCTION> list = await _db.Queryable<TBL_BD_FUNCTION, TBL_BD_TEMPLATE_FUNCTION>((a, b) => a.CID == b.CFUNCTION_ID).Where((a, b) => b.CTEMPLATE_ID == templateId).Select((a, b) => a)
                .ToListAsync();

            return list;
        }

        public async Task<List<TemplateTagDto>> GetPrinterTags(string printPkgType, List<TBL_SFC_PACKAGE> pkgList, List<TBL_SFC_PACKAGE_EXTEND> modelList, int Rohs)
        {
            if (pkgList.Count == 0)
            {
                throw new Exception("参数错误");
            }

            List<VM_PACKAGE> fPkgList = UnionPackage(pkgList, modelList);

            // 内包
            var fPkgListIn = fPkgList.Where(p => p.CLEVEL == 1).ToList();

            // 外包
            var fPkgListOut = fPkgList.Where(p => p.CLEVEL == 2).ToList();

            //List<TemplateTagDto> List = new List<TemplateTagDto>();

            List<TemplateTagDto> list1 = new List<TemplateTagDto>();

            if (printPkgType == "OnlyInner")
            {
                // 只打印内包标签
                if (fPkgListIn.Count > 0)
                {
                    list1 = await GetTemplateTags(fPkgListIn, Rohs);
                }

                return list1;
            }

            // 同时打印内外包标签
            
            List<TemplateTagDto> list2 = new List<TemplateTagDto>();
            foreach (var pkgOuter in fPkgListOut)
            {
                // 打印外箱
				list2 = await GetTemplateTags(pkgOuter, Rohs);
				list1.AddRange(list2);

                // 加载该外箱的内包
                if (!printPkgType.Equals("OnlyOutter"))
                {
                    list2 = await GetTemplateTags(fPkgListIn.Where(p => p.CPARENT_ID == pkgOuter.CID).ToList(), Rohs);
                    list1.AddRange(list2);
                }
			}

            return list1;
        }

        public async Task<List<TemplateTagDto>> GetTemplateTags(VM_PACKAGE pkgInfo, int Rohs)
        {
            return await GetTemplateTags(new List<VM_PACKAGE> { pkgInfo }, Rohs);
        }

        /// <summary>
        /// 合并内、外箱相同的输入标签
        /// </summary>
        /// <param name="inTagList"></param>
        /// <param name="outTagList"></param>
        /// <returns></returns>
        public List<KeyValueDto> UnionInputTag(List<KeyValueDto> inTagList, List<KeyValueDto> outTagList)
        {
            // 1.取内包、外箱相同的标签(不是自动生成的变量，valueType！=3)
            var query = from a in inTagList
                        join b in outTagList on a.Id equals b.Id
                        where a.ValueType != 3
                        select a;

            List<KeyValueDto> tagList = query.ToList();

            // 2.取内包有、外箱无的标签

            List<KeyValueDto> list1 = inTagList.Where(p1 => !outTagList.Exists(p2 => p1.Id == p2.Id) && p1.ValueType != 3).ToList(); //

			// 3.取外箱有、内包无的标签
			List<KeyValueDto> list2 = outTagList.Where(p1 => !inTagList.Exists(p2 => p1.Id == p2.Id) && p1.ValueType != 3 ).ToList();//

			if (list1 != null && list1.Count > 0)
            {
                tagList.AddRange(list1);
            }

            if (list2 != null && list2.Count > 0)
            {
                tagList.AddRange(list2);
            }

            return tagList.OrderBy(p => p.Value).ToList() ;





        }

        public async Task<List<TemplateTagDto>> GetTemplateTags(List<VM_PACKAGE> fPkgList, int Rohs)
        {
            List<TBL_BD_FUNCTION> funcList = await GetTagsByTemplateId(fPkgList[0].CTEMP_ID);

            if (funcList.Count == 0)
            {
                throw new Exception("要打印的标签内容为空，请配置标签");
            }

            Type type;

            List<TemplateTagDto> tagList = new List<TemplateTagDto>();
            List<KeyValueDto> tags;

            List<long> tempIdList = new List<long>();

            string tagValue = "";
            TemplateTagDto tagDto = null;

            string tagName = "";

            foreach (var pkg in fPkgList)
            {
                type = pkg.GetType();
                tags = new List<KeyValueDto>();
                tagDto = new TemplateTagDto
                {
                    TempatePath = "",
                    TemplateNo = pkg.CTEMP_NO,
                    TemplateId = pkg.CTEMP_ID,
                };

                if (!tempIdList.Contains(pkg.CTEMP_ID))
                {
                    tempIdList.Add(pkg.CTEMP_ID);
                }

                foreach (var item in funcList)
                {
                    tagValue = "";
                    tagName = item.CFUNCTION_PARAMETER;
                    if (!string.IsNullOrEmpty(tagName))
                    {
                        if (item.CFUNCTION_TYPE == 0) // 内置变量
                        {
                            tagName = item.CFUNCTION_DEFINITION.Replace("%", "").Replace("GET_", "");
                        }
                        else
                        {
                            tagName = item.CFUNCTION_PARAMETER;
                        }
                        try
                        {
                            if (tagName.StartsWith("CUST_FUNC"))
                            {
                                tagValue = GetCustFuncValue(tagName, pkg);
                            }
                            else
                            {
                                tagValue = GetPropertyValue(type, pkg, tagName);
                            }
                            if (tagValue.Contains("异常"))
                            {
                                continue;
                            }
                        }
                        catch (Exception)
                        {

                            continue;
                        }


                        if (item.CFUNCTION_PARAMETER.Equals("CIS_END_BOX_Y"))
                        {
                            tagValue = tagValue == "1" ? "√" : "";
                        }
                        else if (item.CFUNCTION_PARAMETER.Equals("CIS_END_BOX_N"))
                        {
                            tagValue = tagValue == "0" ? "√" : "";
                        }
                        if (item.CFUNCTION_PARAMETER.Equals("CROHS_Y"))
                        {
                            if (Rohs != -1)
                            {
                                tagValue = Rohs.ToString() == "1" ? "√" : "";
                            }
                            else
                            {
                                tagValue = tagValue == "1" ? "√" : "";
                            }
                        }
                        else if (item.CFUNCTION_PARAMETER.Equals("CROHS_N"))
                        {
                            if (Rohs != -1)
                            {
                                tagValue = Rohs.ToString() == "0" ? "√" : "";
                            }
                            else
                            {
                                tagValue = tagValue == "0" ? "√" : "";
                            }
                        }
                        else if (item.CFUNCTION_PARAMETER.Equals("CROHS"))
                        {
                            if (Rohs != -1)
                            {
                                tagValue = Rohs.ToString() == "0" ? "HF" : "ROHS";
                            }
                            else
                            {
                                tagValue = tagValue == "0" ? "ROHS" : "HF";
                            }
                        }
                    }

                    tags.Add(new KeyValueDto { Key = item.CFUNCTION_PARAMETER, Value = tagValue, FunctionType = item.CFUNCTION_TYPE, FunctionDef = item.CFUNCTION_DEFINITION, Name = item.CFUNCTION_NAME, Id = item.CID, ValueType = item.CVALUE_TYPE });
                }
                tagDto.TagList = tags;
                tagList.Add(tagDto);
            }

            // 获取模板地址
            List<TBL_BD_TEMPLATE> tempList = await _db.Queryable<TBL_BD_TEMPLATE>()
                .Where(p => tempIdList.Contains(p.CID)).ToListAsync();

            // 设置模板文件地址
            foreach (var tag in tagList)
            {
                var tmp = tempList.Find(p => p.CID.Equals(tag.TemplateId));
                if (tmp != null)
                {
                    tag.TempatePath = tmp.CTEMPLATE_PATH;
                }
            }

            return tagList;
        }

        private string GetPropertyValue(Type type, VM_PACKAGE pkgInfo, string pName)
        {
            string tagValue = "";
            object obj = null;

            try
            {
                obj = type.GetProperty(pName).GetValue(pkgInfo, null);
            }
            catch (Exception ex)
            {
                return "异常:字段:" + pName + ":未配置规则函数字段,请配置";
            }
            if (obj != null)
            {
                tagValue = obj.ToString();
            }
            return tagValue;
        }

        public VM_PACKAGE TransferPackage(DataTable orderTable)
        {

            if (orderTable == null || orderTable.Rows.Count == 0)
                return null;
            VM_PACKAGE pkg = new VM_PACKAGE();

            DataRow dr = orderTable.Rows[0];
            pkg.CORDER_NO = dr["WORK_ORDER_NUMBER"].ToString();
            pkg.CCUSTOMER_CODE = dr["CUST_CODE"].ToString();
            pkg.CITEM_NO = dr["ITEM_NO"].ToString();
            pkg.CITEM_VERSION = dr["ITEM_VERSION"].ToString();
            pkg.CPO_NUMBER = dr["PO_NUMBER"].ToString();
            pkg.CSALES_ORDER = dr["SALES_ORDER"].ToString();
            pkg.CCUSTOMER_MODEL = dr["CUSTOMER_PART_DESC"].ToString();
            // 客户料号
            pkg.CCUSTOMER_ITEM_NO = dr["CUSTOMER_MATL_DESC"].ToString();
            pkg.REFERENCE_NUMBER = dr["REFERENCE_NUMBER"].ToString();
            pkg.CFULL_ITEM = $"{pkg.CITEM_NO}{pkg.CITEM_VERSION}";
            pkg.CORDER_MEMO = "";
            pkg.CPN = "";
		    if (dr["ORDER_MEMO"] != DBNull.Value && dr["ORDER_MEMO"].ToString() != "")
            {
                // 先检查是否包含"机型"二字
                if (dr["ORDER_MEMO"].ToString().Contains("机型"))
                {
                    // 使用正则表达式精确匹配模式
                    string pattern = @"机型：([^\s]+)";
                    System.Text.RegularExpressions.Match match = Regex.Match(dr["ORDER_MEMO"].ToString(), pattern);

                    if (match.Success)
                    {
                        string model = match.Groups[1].Value;
                        pkg.CJIXING = model;
                    }
                }
                pkg.CORDER_MEMO = dr["ORDER_MEMO"].ToString().ToString();
                pkg.CPN = GetPN(pkg.CORDER_MEMO);
			}

            dr["PN"] = pkg.CPN;
            return pkg;
        }
        public VM_PACKAGE TransferPackage(VM_PACKAGE FirstPkgInfo)
        {

            if (FirstPkgInfo == null)
                return null;
            VM_PACKAGE pkg = new VM_PACKAGE();

            pkg.CORDER_NO = FirstPkgInfo.CORDER_NO;
            pkg.CCUSTOMER_CODE = FirstPkgInfo.CCUSTOMER_CODE;
            pkg.CITEM_NO = FirstPkgInfo.CITEM_NO;
            pkg.CITEM_VERSION = FirstPkgInfo.CITEM_VERSION;
            pkg.CPO_NUMBER = FirstPkgInfo.CPO_NUMBER;
            pkg.CSALES_ORDER = FirstPkgInfo.CSALES_ORDER;
            pkg.CCUSTOMER_MODEL = FirstPkgInfo.CCUSTOMER_MODEL;
            // 客户料号
            pkg.CCUSTOMER_ITEM_NO = FirstPkgInfo.CCUSTOMER_ITEM_NO;
            pkg.REFERENCE_NUMBER = FirstPkgInfo.REFERENCE_NUMBER;
            pkg.CFULL_ITEM = FirstPkgInfo.CFULL_ITEM;
            pkg.CORDER_MEMO = FirstPkgInfo.CORDER_MEMO;
            pkg.CPN = FirstPkgInfo.CPN;
            pkg.CJIXING = FirstPkgInfo.CJIXING;
           
            return pkg;
        }
        private string GetPN(string orderMemo)
        {
            orderMemo = orderMemo.ToUpper().Replace("：", ":");

            int pot = orderMemo.IndexOf("PN:");
            if (pot < 0)
                return "";

			orderMemo = orderMemo.Substring(orderMemo.IndexOf("PN:"));

			string[] tmpArr = orderMemo.Split(':');
            if (tmpArr.Length >= 2)
            { 
                return tmpArr[1];
            }

            return "";

		}

        private List<VM_PACKAGE> UnionPackage(List<TBL_SFC_PACKAGE> pkgList, List<TBL_SFC_PACKAGE_EXTEND> pkgExList)
        {
            List<VM_PACKAGE> fpkgList = new List<VM_PACKAGE>();
            VM_PACKAGE info = null;
            TBL_SFC_PACKAGE_EXTEND pkgEx = null;
            foreach (var model in pkgList)
            {
				pkgEx = pkgExList.Find(p => p.CPKG_ID.Equals(model.CID));

				info = UnionPackage(model, pkgEx);
                fpkgList.Add(info);
            }
            return fpkgList;
        }


        private VM_PACKAGE UnionPackage(TBL_SFC_PACKAGE model, TBL_SFC_PACKAGE_EXTEND pkgEx)
        {
			var info = new VM_PACKAGE
			{
                CID = model.CID,               
				CORDER_ID = model.CORDER_ID,
				CORDER_NO = model.CORDER_NO,
				CMO_LOT = model.CMO_LOT,
				CBARCODE = model.CBARCODE,
                CSEQ_NUMBER= model.CSEQ_NUMBER,
				CITEM_ID = model.CITEM_ID,
				CLEVEL = model.CLEVEL,
				CQTY = model.CQTY,
				CWEIGHT = model.CWEIGHT,
				CNET_WEIGHT = model.CWEIGHT,
				CCYCLE = model.CCYCLE,
				CBATCH_NUMBER = model.CBATCH_NUMBER,
				CPARENT_ID = model.CPARENT_ID,
				CPACKING_TIME = model.CPACKING_TIME,
				CSTATUS = model.CSTATUS,
				CSALES_ORDER = model.CSALES_ORDER,
				CCUSTOMER_CODE = model.CCUSTOMER_CODE,
				CCUSTOMER_ITEM_NO = model.CCUSTOMER_ITEM_NO,
				CCUSTOMER_ITEM_NAME = model.CCUSTOMER_ITEM_NAME,
				CREMARK = model.CREMARK,
				XOUT = model.XOUT,
				CLOCATION_ID = model.CLOCATION_ID,
				CSPLIT_DATETIME = model.CSPLIT_DATETIME,
				CMO_ID = model.CMO_ID,
				ScrapDateTime = model.ScrapDateTime,
				ScrapUser = model.ScrapUser,
				CSPLIT_ID = model.CSPLIT_ID,
				CTEMP_NO = model.CTEMP_NO,
				CTEMP_ID = model.CTEMP_ID,
                DAY_TIME = DateTime.Now.ToString("yyyyMMdd"),
                CFULL_ITEM=model.CFULL_ITEM
            };

			
			if (pkgEx != null)
			{
				info.CLOT_NO = pkgEx.CLOT_NO;
				info.CBOX_COUNT = pkgEx.CBOX_COUNT;
				info.CRID = pkgEx.CRID;
				info.CRJN30 = pkgEx.CRJN30;
				info.CIS_END_BOX = pkgEx.CIS_END_BOX;
				info.CDELIVERY_BILL_NO = pkgEx.CDELIVERY_BILL_NO;
				info.CCUSTOMER_MODEL = pkgEx.CCUSTOMER_MODEL;
				info.CCHANEL_NO = pkgEx.CCHANEL_NO;
				info.CITEM_NO = pkgEx.CITEM_NO;
				info.CITEM_VERSION = pkgEx.CITEM_VERSION;
				info.CFULL_ITEM = $"{pkgEx.CITEM_NO}{pkgEx.CITEM_VERSION}";
				info.CROHS = pkgEx.CROHS;
				info.CPO_NUMBER = pkgEx.CPO_NUMBER;
				//info.CSALES_ORDER = pkgEx.SALES_ORDER;
				info.REFERENCE_NUMBER = pkgEx.REFERENCE_NUMBER;
				info.XIAOMI_SEQ = pkgEx.XIAOMI_SEQ;
				info.CCYCLE_DATE = pkgEx.CCYCLE_DATE;
				info.CPN = pkgEx.CPN;
				info.CBAOZHIQI = pkgEx.CBAOZHIQI;
                info.CFULL_ITEM = pkgEx.CFULL_ITEM;
                info.CJIXING = pkgEx.CJIXING;
                info.HFJ_LOT = pkgEx.HFJ_LOT;
                info.CORDER_MEMO=pkgEx.CORDER_MEMO;
                info.UL = pkgEx.UL;

            }

            return info;
		}

		/// <summary>
		/// 分包
		/// </summary>
		/// <param name="pkgInfo"></param>
		/// <returns></returns>
		public List<FullPkgDto> SubPackage(CommonPkgInitDto pkgInfo)
        {
            TBL_SFC_PACKAGE_RULE pkgRuleInfo = pkgInfo.PkgRuleInfo;
            // 内包数量
            int inPkgQty = (pkgInfo.PkgQty - 1) / pkgRuleInfo.CQTY_IN + 1;


            // 内包分包
            List<FullPkgDto> pkgList = new List<FullPkgDto>();
            pkgList.AddRange(SubInPackage(pkgInfo, inPkgQty, pkgRuleInfo.CQTY_IN));

            // 内包装箱
            if (pkgInfo.PrintPkgType == "All")
            {
                pkgList.AddRange(SubOutPackage(pkgInfo, pkgList, pkgRuleInfo.CQTY_OUT, pkgInfo.OutPkgTagList[0].TemplateNo, pkgInfo.OutPkgTagList[0].TemplateId));
            }

            return pkgList;
        }

        /// <summary>
        /// 分内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <param name="inPkgQty">内包数量</param>
        /// <param name="pcsPerInPkg">包装规则指定的每包set数</param>
        /// <returns></returns>
        private List<FullPkgDto> SubInPackage(CommonPkgInitDto pkgInfo, int inPkgQty, int pcsPerInPkg)
        {

            List<FullPkgDto> inPkgList = new List<FullPkgDto>();
            FullPkgDto pkgModel = null;

            string barcode = "";
            string templateNo = "";
            long templateId = 0;

            string rjn = "";

            int qty = 0;
            int isEndBox = 0;
            string seqNumber = "";

            List<string> barcodeList = new List<string>();
			List<string> seqNumberList = new List<string>();
			List<string> rjnCodeList = new List<string>();// 396专用
            List<string> hfjLotList=new List<string>();//鸿富锦专用
            //List<string> xiaomibarcodeList = new List<string>();//小米流水号

            // 取barocde 编码规则
            string barcodeRuleName = GetBarCodeRule(pkgInfo.InPkgTagList[0].TagList);
            //根据规则编码生成的流水号
			seqNumberList = BuildCode(barcodeRuleName, inPkgQty);
            // xiaomibarcodeList = BuildCode("XIAOMI_SEQ", inPkgQty);             

            templateNo = pkgInfo.InPkgTagList[0].TemplateNo;
            templateId = pkgInfo.InPkgTagList[0].TemplateId;

            for (int i = 0; i < inPkgQty; i++)
            {
                qty = pkgInfo.PkgQty - i * pcsPerInPkg;

               
                seqNumber = seqNumberList[i];

                if (qty < pcsPerInPkg && inPkgQty < 1)//只打一个内箱并且单包数小于包装的情况
                {
                    qty = pcsPerInPkg;
                }
                else
                {
                    qty = qty >= pcsPerInPkg ? pcsPerInPkg : qty;
                }

                isEndBox = qty >= pcsPerInPkg ? 0 : 1;
                pkgModel = new FullPkgDto();
                pkgModel.PkgMain = CreateNewPackageModel(pkgInfo.InPkgTagList[0].TagList, templateId, templateNo, pkgInfo.OrderInfo, pkgInfo.OpUser, pkgInfo.PrintTime, pkgInfo.ItemId, qty);
                pkgModel.PkgExtend = CreateNewPackageExtendModel(pkgInfo.InPkgTagList[0].TagList, pkgInfo.OrderInfo, pkgInfo.OpUser, pkgInfo.PrintTime, qty);

                //海康的包装尾箱内包要求重量为输入的尾箱重(TODO：后期改成从接口获取编号)
                if ((pkgInfo.OrderInfo.CUST_CODE == "392" || pkgInfo.OrderInfo.CUST_CODE == "103" || pkgInfo.OrderInfo.CUST_CODE == "326" || pkgInfo.OrderInfo.CUST_CODE == "501" || pkgInfo.OrderInfo.CUST_CODE == "502" || pkgInfo.OrderInfo.CUST_CODE == "433" || pkgInfo.OrderInfo.CUST_CODE == "425") && isEndBox == 1)
                {
                    pkgModel.PkgMain.CWEIGHT = (decimal?)pkgInfo.CEND_BOX_WEIGHT;
                }

                pkgModel.PkgMain.CLEVEL = 1;
                pkgModel.PkgMain.CEND_BOX_WEIGHT = pkgInfo.CEND_BOX_WEIGHT;

                //富创通的流水号中需要LOT/DC的值来组合
                if (barcodeRuleName.Equals("FUCHUANGTONG_SEQ"))
                {
                    seqNumber = seqNumber.Insert(6, pkgModel.PkgExtend.CCYCLE_DATE);
                    //查询数据库是否存在该流水号，存在则重新请求流水码
                    bool isEnd = true;
                    while (isEnd)
                    {
                        var seqData = _db.Queryable<TBL_SFC_PACKAGE>().Where(n => n.CSEQ_NUMBER == seqNumber).First();
                        if (seqData != null)
                        {
                            var seqBumber = BuildCode(barcodeRuleName, 1);
                            //重新组合
                            seqNumber = seqBumber[0].Insert(5, pkgModel.PkgExtend.CCYCLE_DATE);

                        }
                        else
                        {
                            isEnd = false;
                        }
                    }
                }

                //正文标签流水号需要LOT/DC的值来组合
                if (barcodeRuleName.Equals("ZHENGWEN_SEQ"))
                {
                    seqNumber = pkgModel.PkgExtend.CCYCLE_DATE + seqNumber;
                }

                //感甄标签流水号需要客户订单号的后六位加上流水号来组合
                if (barcodeRuleName.Equals("GANZHEN_SEQ"))
                {
                    int length = pkgModel.PkgExtend.CPO_NUMBER.Length;
                    int startIndex = Math.Max(0, length - 6);
                    string lastSix = pkgModel.PkgExtend.CPO_NUMBER.Substring(startIndex);
                    seqNumber = seqNumber[0..2] + lastSix + seqNumber[2..11];
                }

                pkgModel.PkgMain.CSEQ_NUMBER = seqNumber;//流水号
                pkgModel.PkgMain.CPACKING_TIME = DateTime.Now;
                pkgModel.PkgExtend.CPKG_ID = pkgModel.PkgMain.CID;
                pkgModel.PkgExtend.CIS_END_BOX = isEndBox;
                pkgModel.PkgExtend.CBOX_COUNT = 1;
                pkgModel.PkgExtend.CROHS = pkgInfo.Rohs;
                pkgModel.PkgExtend.XIAOMI_SEQ = "";
                

                //鸿富锦内包二维码                
                if (pkgInfo.OrderInfo.CUST_CODE == "262")
                {
                    //鸿富锦Lot号
                    hfjLotList = BuildCode("HFJ_LOT",1);
                    pkgModel.PkgExtend.HFJ_LOT = hfjLotList[0];
                    //鸿富锦订单号(特别处理)
                    string pattern = @"客户订单号[：:]?\s*(.+)";
                    System.Text.RegularExpressions.Match match = Regex.Match(pkgModel.PkgExtend.CORDER_MEMO, pattern);
                    if (match.Success && match.Groups.Count > 1)
                    {
                        pkgModel.PkgExtend.CORDER_MEMO = match.Groups[1].Value.Trim();
                    }
                    //二维码的值
                    barcode = $@"P{pkgModel.PkgExtend.CCUSTOMER_MODEL},Q{pkgModel.PkgMain.CQTY},M{pkgModel.PkgExtend.CFULL_ITEM},D{pkgModel.PkgMain.CCYCLE},L{pkgModel.PkgExtend.HFJ_LOT},S{pkgModel.PkgMain.CSEQ_NUMBER}";
                }
                else
                {
                    barcode = MakeBarcode(barcodeRuleName, pkgModel.PkgMain, pkgModel.PkgExtend);
                }
                //正文UL
                if (pkgInfo.OrderInfo.CUST_CODE == "233")
                {
                    //多层板打:F-M
                    //双面板打:F-D
                    if (!string.IsNullOrEmpty(pkgModel.PkgExtend.CFULL_ITEM) && pkgModel.PkgExtend.CFULL_ITEM.Length >= 3)
                    {
                        if (pkgModel.PkgExtend.CFULL_ITEM.Substring(2, 1) == "2")
                        {
                            pkgModel.PkgExtend.UL = "F-D";
                        }
                        else
                        {
                            pkgModel.PkgExtend.UL = "F-M";
                        }
                    }
                }
                pkgModel.PkgMain.CBARCODE = barcode;

				inPkgList.Add(pkgModel);
            }

            return inPkgList;
        }

        /// <summary>
        /// 二维码
        /// </summary>
        /// <param name="seqCodeRuleName"></param>
        /// <param name="model"></param>
        /// <param name="pkgEx"></param>
        /// <returns></returns>
        public string MakeBarcode(string seqCodeRuleName, TBL_SFC_PACKAGE model,TBL_SFC_PACKAGE_EXTEND pkgEx)
        {
            VM_PACKAGE info = UnionPackage(model, pkgEx);
            Type type = typeof(BarcodeHelper);
            string name = seqCodeRuleName.Replace("_SEQ", "_BARCODE");
            if (name == null)
            {
                name = "Default";
            }
            MethodInfo method = type.GetMethod(name);

           string barcode = (string)method.Invoke(null, new object[] { info });

            return barcode;
        }

		private string GetCustFuncValue(string funcName, VM_PACKAGE info)
		{
			
			Type type = typeof(CustomFunction);
			MethodInfo method = type.GetMethod(funcName);

			string barcode = (string)method.Invoke(null, new object[] { info });

			return barcode;
		}

		public string GetBarCodeRule(List<KeyValueDto> tagList)
        {
            string codeId = "Default";
            tagList.ForEach(kv =>
            {
                if ( kv.FunctionDef.StartsWith("%SP_") && kv.FunctionDef.EndsWith("_SEQ%"))
                {
                    codeId = kv.FunctionDef.Replace("SP_", "").Replace("%","");
                    return ;
                }
            });
            return codeId;
        }

		/// <summary>
		/// 组外箱
		/// </summary>
		/// <param name="pkgInfo"></param>
		/// <param name="inPkgList">内包记录</param>
		/// <param name="qtyPerOutPkg">每个外箱装包数量</param>
		/// <param name="templateNo">模板编号</param>
		/// <param name="templateId">模板id</param>
		/// <returns></returns>
		private List<FullPkgDto> SubOutPackage(CommonPkgInitDto pkgInfo,List<FullPkgDto> inPkgList, int qtyPerOutPkg, string templateNo, long templateId)
        {

            List<FullPkgDto> outPkgList = new List<FullPkgDto>();
            FullPkgDto pkgModel = null;

            string barcode = "";

            string rjn = "";

            // 外箱数量
            int outPkgQty = (inPkgList.Count - 1) / qtyPerOutPkg + 1;

            int qty = 0;
            int isEndBox = 0;
            string seqNumber = "";
            //List<string> barcodeList = new List<string>();
			List<string> seqNumberList = new List<string>();
			List<string> rjnCodeList = new List<string>();// 396专用
            List<string> hfjLotList = new List<string>();//鸿富锦专用
            //List<string> xiaomibarcodeList = new List<string>();//小米流水号

            //内包数量
            int inpkgQty = inPkgList.Count;

			// 取barocde 编码规则
			string barcodeRuleName = GetBarCodeRule(pkgInfo.OutPkgTagList[0].TagList);
            //通过规则生成序号
			seqNumberList = BuildCode(barcodeRuleName, outPkgQty);

			for (int i = 0; i < outPkgQty; i++)
            {
                // 待装箱的数量
                qty = inpkgQty - i * qtyPerOutPkg;
              
                seqNumber = seqNumberList[i];

                qty = qty >= qtyPerOutPkg ? qtyPerOutPkg : qty;

                isEndBox = qty >= qtyPerOutPkg ? 0 : 1;
                pkgModel = new FullPkgDto();

				//pkgModel.PkgMain = CopyPackage(inPkgList[i].PkgMain);
				// pkgModel.PkgExtend = CopyPackageExtend(inPkgList[i].PkgExtend);

				pkgModel.PkgMain = CreateNewPackageModel(pkgInfo.OutPkgTagList[0].TagList, templateId, templateNo, pkgInfo.OrderInfo, pkgInfo.OpUser, pkgInfo.PrintTime, pkgInfo.ItemId, qty);
				pkgModel.PkgExtend = CreateNewPackageExtendModel(pkgInfo.OutPkgTagList[0].TagList, pkgInfo.OrderInfo, pkgInfo.OpUser, pkgInfo.PrintTime, qty);

                //富创通的流水号中需要S0001+LOT/DC+生成的流水号的值来组合
                if (barcodeRuleName.Equals("FUCHUANGTONG_SEQ"))
                {
                    seqNumber = seqNumber.Insert(6, pkgModel.PkgExtend.CCYCLE_DATE);

                    //查询数据库是否存在该流水号，存在则重新请求流水码
                    bool isEnd = true;
                    while (isEnd)
                    {                        
                        var seqData = _db.Queryable<TBL_SFC_PACKAGE>().Where(n => n.CSEQ_NUMBER == seqNumber).First();
                        if (seqData != null)
                        {
                           var seqBumber= BuildCode(barcodeRuleName, 1);
                            //重新组合
                           seqNumber = seqBumber[0].Insert(5, pkgModel.PkgExtend.CCYCLE_DATE);

                        }
                        else
                        {
                            isEnd = false;
                        }
                    }
                    
                }

                //正文标签流水号需要LOT/DC的值来组合
                if (barcodeRuleName.Equals("ZHENGWEN_SEQ"))
                {
                    seqNumber = pkgModel.PkgExtend.CCYCLE_DATE + seqNumber;
                }
                //感甄标签流水号需要客户订单号的后六位加上流水号来组合
                if (barcodeRuleName.Equals("GANZHEN_SEQ"))
                {
                    int length = pkgModel.PkgExtend.CPO_NUMBER.Length;
                    int startIndex = Math.Max(0, length - 6);
                    string lastSix = pkgModel.PkgExtend.CPO_NUMBER.Substring(startIndex);
                    seqNumber = seqNumber[0..2] + lastSix + seqNumber[2..11];
                }

                pkgModel.PkgMain.CSEQ_NUMBER = seqNumber;
                pkgModel.PkgMain.CEND_BOX_WEIGHT = pkgInfo.CEND_BOX_WEIGHT;

                pkgModel.PkgMain.CLEVEL = 2;
                pkgModel.PkgMain.CTEMP_NO = templateNo;
                pkgModel.PkgMain.CTEMP_ID = templateId;
                pkgModel.PkgMain.CQTY = GetInpkgQty(i, inPkgList, qtyPerOutPkg);
                pkgModel.PkgExtend.CPKG_ID = pkgModel.PkgMain.CID;
                pkgModel.PkgExtend.CIS_END_BOX = isEndBox;
                pkgModel.PkgExtend.CBOX_COUNT = qty;
                pkgModel.PkgExtend.XIAOMI_SEQ = "";


                SetInPkgParentId(i, pkgModel.PkgMain.CID, inPkgList, qtyPerOutPkg);
                //SetInPkgParentId(i, pkgModel.PkgMain.CID, inPkgList, inpkgQty);

                //鸿富锦外箱包二维码(TODO：后期改成从接口获取编号)
                if (pkgInfo.OrderInfo.CUST_CODE == "262")
                {
                    //鸿富锦Lot号
                    hfjLotList = BuildCode("HFJ_LOT", 1);
                    pkgModel.PkgExtend.HFJ_LOT = hfjLotList[0];
                    //鸿富锦订单号(特别处理)
                    string pattern = @"客户订单号[：:]?\s*(.+)";
                    System.Text.RegularExpressions.Match match = Regex.Match(pkgModel.PkgExtend.CORDER_MEMO, pattern);
                    if (match.Success && match.Groups.Count > 1)
                    {
                        pkgModel.PkgExtend.CORDER_MEMO = match.Groups[1].Value.Trim();
                    }
                    //鸿富锦二维码的值
                    barcode = $@"P{pkgModel.PkgExtend.CCUSTOMER_MODEL},Q{pkgModel.PkgMain.CQTY},M{pkgModel.PkgExtend.CFULL_ITEM},D{pkgModel.PkgMain.CCYCLE},L{pkgModel.PkgExtend.HFJ_LOT},S{pkgModel.PkgMain.CSEQ_NUMBER}";
                }
                else if (pkgInfo.OrderInfo.CUST_CODE == "233")
                {
                    barcode = $@"R{pkgModel.PkgExtend.CCYCLE_DATE}{pkgModel.PkgMain.CSEQ_NUMBER}||P{pkgModel.PkgMain.CCUSTOMER_ITEM_NO}||L{pkgModel.PkgExtend.CFULL_ITEM}||D{pkgModel.PkgExtend.CCYCLE_DATE}||Q{pkgModel.PkgMain.CQTY}";
                }
                else
                {
                    barcode = MakeBarcode(barcodeRuleName, pkgModel.PkgMain, pkgModel.PkgExtend).Replace(" ", "");
                }
                //正文UL
                if (pkgInfo.OrderInfo.CUST_CODE == "233")
                {
                    //多层板打:F-M
                    //双面板打:F-D
                    if (!string.IsNullOrEmpty(pkgModel.PkgExtend.CFULL_ITEM) && pkgModel.PkgExtend.CFULL_ITEM.Length >= 3)
                    {
                        if (pkgModel.PkgExtend.CFULL_ITEM.Substring(2, 1) == "2")
                        {
                            pkgModel.PkgExtend.UL = "F-D";
                        }
                        else
                        {
                            pkgModel.PkgExtend.UL = "F-M";
                        }
                    }
                }
                pkgModel.PkgMain.CBARCODE = barcode;

				outPkgList.Add(pkgModel);
            }

            return outPkgList;
        }

        private TBL_SFC_PACKAGE CreateNewPackageModel(List<KeyValueDto> tagList, long templateId, string templateNo, OrderBaseInfo orderInfo, string opUser, DateTime printTime, long itemId, int CQTY)
        {
            Type type = typeof(TBL_SFC_PACKAGE);
            TBL_SFC_PACKAGE model = new TBL_SFC_PACKAGE();

            //model.CID = YitIdHelper.NextId();
            model.CUSER_CREATED = opUser;
            model.CUSER_MODIFIED = opUser;

            model.CDATETIME_CREATED = printTime;
            model.CDATETIME_MODIFIED = printTime;

            model.CORDER_ID = 0;
            model.CORDER_NO = orderInfo.WORK_ORDER_NUMBER;



            model.CITEM_ID = itemId;
            model.CSTATUS = "PACKAGE_BARCODE_STATUS_1";

            //model.CREMARK = model.CREMARK;
            model.CCUSTOMER_CODE = orderInfo.CUST_CODE;//客户代码

            model.CCUSTOMER_ITEM_NO = orderInfo.CUSTOMER_MATL_DESC;//客户料号
            model.CCUSTOMER_ITEM_NAME = orderInfo.CUSTOMER_MATL_DESC;

            model.CMO_ID = "";
            model.CPARAM_VALUE = "";
            model.XOUT = "";
            model.CSALES_ORDER = orderInfo.SALES_ORDER;
            model.CTEMP_NO = templateNo;
            model.CTEMP_ID = templateId;
            model.CPACKING_TIME=DateTime.Now;

            PropertyInfo pInfo = null;
            foreach (var item in tagList)
            {
                if (item.Key == "CQTY")
                {
                    item.Value = CQTY.ToString();
                    pInfo = type.GetProperty(item.Key);
                    if (pInfo != null)
                    {
                        pInfo.SetValue(model, Convert.ToDecimal(item.Value), null);
                    }
                }
                else if (item.Key == "CWEIGHT")
                {
                    pInfo = type.GetProperty(item.Key);
                    if (pInfo != null)
                    {
                        pInfo.SetValue(model, Convert.ToDecimal(item.Value), null);
                    }
                }
                else
                {
                    pInfo = type.GetProperty(item.Key);
                    if (pInfo != null)
                    {
                        pInfo.SetValue(model, item.Value, null);
                    }
                }

            }

            return model;
        }

        private TBL_SFC_PACKAGE_EXTEND CreateNewPackageExtendModel(List<KeyValueDto> tagList, OrderBaseInfo orderInfo, string opUser, DateTime printTime, int CQTY)
        {
            Type type = typeof(TBL_SFC_PACKAGE_EXTEND);
            TBL_SFC_PACKAGE_EXTEND model = new TBL_SFC_PACKAGE_EXTEND();

            //model.CID = YitIdHelper.NextId();
            model.CUSER_CREATED = opUser;
            model.CUSER_MODIFIED = opUser;

            model.CDATETIME_CREATED = printTime;
            model.CDATETIME_MODIFIED = printTime;
            model.CCHANEL_NO = "0";

            model.CDELIVERY_BILL_NO = "";


            model.CCUSTOMER_MODEL = orderInfo.CUSTOMER_PART_DESC;
            model.CRID = "";
            model.CRJN30 = "";

            model.CITEM_NO = orderInfo.ITEM_NO;
            model.CITEM_VERSION = orderInfo.ITEM_VERSION;
            model.CPO_NUMBER = orderInfo.PO_NUMBER;
            model.REFERENCE_NUMBER = orderInfo.REFERENCE_NUMBER;
            model.CPN = orderInfo.PN;
            model.CORDER_MEMO = orderInfo.ORDER_MEMO;
            //model.CFULL_ITEM=
            //model.CCYCLE_DATE = orderInfo.CCYCLE_DATE;

            //手输标签赋值
            PropertyInfo pInfo = null;
            foreach (var item in tagList)
            {
                if (item.Key == "CQTY")
                {
                    pInfo = type.GetProperty(item.Key);
                    if (pInfo != null)
                    {
                        pInfo.SetValue(model, Convert.ToDecimal(item.Value), null);
                    }
                }
                else if (item.Key == "CWEIGHT")
                {
                    pInfo = type.GetProperty(item.Key);
                    if (pInfo != null)
                    {
                        pInfo.SetValue(model, Convert.ToDecimal(item.Value), null);
                    }
                }
                if ( item.Key == "CROHS")
                {
                    
                }
                else
                {
                    pInfo = type.GetProperty(item.Key);
                    if (pInfo != null)
                    {
                        pInfo.SetValue(model, item.Value, null);
                    }
                }
            }

            return model;
        }

        private TBL_SFC_PACKAGE CopyPackage(TBL_SFC_PACKAGE pkgInfo)
        {
            TBL_SFC_PACKAGE entityN = new TBL_SFC_PACKAGE();

            entityN.CUSER_CREATED = pkgInfo.CUSER_CREATED;
            entityN.CUSER_MODIFIED = pkgInfo.CUSER_MODIFIED;

            entityN.CORDER_ID = pkgInfo.CORDER_ID;
            entityN.CORDER_NO = pkgInfo.CORDER_NO;

            entityN.CBARCODE = pkgInfo.CBARCODE;
            entityN.CITEM_ID = pkgInfo.CITEM_ID;

            entityN.CCYCLE = pkgInfo.CCYCLE;//周期
            entityN.CREMARK = pkgInfo.CCYCLE;
            entityN.CBATCH_NUMBER = pkgInfo.CBATCH_NUMBER;//批次
            entityN.CPACKING_TIME = pkgInfo.CPACKING_TIME;
            entityN.CSTATUS = "PACKAGE_BARCODE_STATUS_1";

            entityN.CDATETIME_CREATED = pkgInfo.CDATETIME_CREATED;
            entityN.CDATETIME_MODIFIED = pkgInfo.CDATETIME_MODIFIED;
            //entityN.CREMARK = model.CREMARK;
            entityN.CCUSTOMER_CODE = pkgInfo.CCUSTOMER_CODE;//客户代码

            entityN.CCUSTOMER_ITEM_NO = pkgInfo.CCUSTOMER_ITEM_NO;//客户料号
            entityN.CCUSTOMER_ITEM_NAME = pkgInfo.CCUSTOMER_ITEM_NAME;
            entityN.CMO_ID = "";
            entityN.CPARAM_VALUE = "";
            entityN.XOUT = "";
            entityN.CSALES_ORDER = pkgInfo.CSALES_ORDER;


            return entityN;
        }

        private TBL_SFC_PACKAGE_EXTEND CopyPackageExtend(TBL_SFC_PACKAGE_EXTEND pkgInfo)
        {
            TBL_SFC_PACKAGE_EXTEND pkgEx = new TBL_SFC_PACKAGE_EXTEND();

            pkgEx.CUSER_CREATED = pkgInfo.CUSER_CREATED;
            pkgEx.CUSER_MODIFIED = pkgInfo.CUSER_MODIFIED;


            pkgEx.CLOT_NO = pkgInfo.CLOT_NO;

            pkgEx.CDELIVERY_BILL_NO = pkgInfo.CDELIVERY_BILL_NO;


            pkgEx.CCUSTOMER_MODEL = pkgInfo.CCUSTOMER_MODEL;
            pkgEx.CRID = pkgInfo.CRID;
            pkgEx.CRJN30 = pkgInfo.CRJN30;

            pkgEx.CITEM_NO = pkgInfo.CITEM_NO;
            pkgEx.CITEM_VERSION = pkgInfo.CITEM_VERSION;
            pkgEx.CPO_NUMBER = pkgInfo.CPO_NUMBER;
            pkgEx.CORDER_MEMO = pkgInfo.CORDER_MEMO;
            pkgEx.CCYCLE_DATE = pkgInfo.CCYCLE_DATE;
            pkgEx.CPN= pkgInfo.CPN;
            pkgEx.CBAOZHIQI = pkgInfo.CBAOZHIQI;

			pkgEx.REFERENCE_NUMBER = pkgInfo.REFERENCE_NUMBER;

            pkgEx.CCHANEL_NO = pkgInfo.CCHANEL_NO;

            return pkgEx;
        }

        private int GetInpkgQty(int outPkgIndex, List<FullPkgDto> inPkgList, int inPkgQty)
        {
            int startIdx = outPkgIndex * inPkgQty;
            int qty = 0;
			int i = 0;
			while ( i < inPkgQty)
            {
                if (startIdx < inPkgList.Count)
                {
                    qty += (int)inPkgList[startIdx].PkgMain.CQTY;
                }

                startIdx++;
                i++;

			}

            return qty;
        }
        private void SetInPkgParentId(int outPkgIndex, long outPkgId, List<FullPkgDto> inPkgList, int inPkgQty)
        {
            int startIdx = outPkgIndex * inPkgQty;
            int endIdx = startIdx + inPkgQty;
            for (int i = startIdx; i < endIdx; i++)
            {
                if (i < inPkgList.Count)
                {
                    inPkgList[i].PkgMain.CPARENT_ID = outPkgId;
                }

            }
        }
    }
}
