using CI.Server.Infrastructure;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.BY.Maintenance.Models;
using CI.Server.Plugins.TPM.PointInspection;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Tools
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class ToolController : BaseRepository<TBL_EAM_PM_TEMPLATE>
    {
        public ToolController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 通过编码规则获取编码，异常则返回GUID
        /// </summary>
        [HttpGet]
        public async Task<string> GetCodeByRule(string RuleCode)
        {
            try
            {
                var rst = await GetApiDataAsync<WebApiResponse<FunctionResult>>($"/api/bd/rulegenerator/BuildCode?ruleCode={RuleCode}&qty=1&parameter=");
                if (rst != null && rst.Data != null)
                {
                    var test2 = rst.Data.Datas[0];
                    if (test2 != null)
                    {
                        return test2;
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

        public class SEL_NO_NAME_DESC_MODULE
        {
            public SEL_NO_NAME_DESC_MODULE() { }
            public SEL_NO_NAME_DESC_MODULE(string no, string name, string desc)
            {
                NO = no;
                NAME = name;
                DESC = desc;
            }
            public string NO { get; set; }
            public string NAME { get; set; }
            public string DESC { get; set; }
        }

        [HttpPost]
        public FunctionResult GetUnit(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalcount = 0;
                var datas = new List<SEL_NO_NAME_DESC_MODULE>()
                {
                    new SEL_NO_NAME_DESC_MODULE("℃","摄氏度",""),
                    new SEL_NO_NAME_DESC_MODULE("℉","华氏度",""),
                    new SEL_NO_NAME_DESC_MODULE("m/s","米每秒",""),
                    new SEL_NO_NAME_DESC_MODULE("V","伏特",""),
                    new SEL_NO_NAME_DESC_MODULE("A","安培",""),
                    new SEL_NO_NAME_DESC_MODULE("s","秒",""),
                    new SEL_NO_NAME_DESC_MODULE("ms","豪秒",""),
                    new SEL_NO_NAME_DESC_MODULE("min","分钟",""),
                    new SEL_NO_NAME_DESC_MODULE("h","小时",""),
                };
                totalcount = datas.Count;
                rst.TotalRows = totalcount;
                rst.Datas = datas;
                rst.Success = true;
                rst.Content = $"查询到{totalcount}条数据！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetFreq(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var list = DBProvider.MainDB.Queryable<TBL_EAM_FREQUENCY>().Where(x => x.CFREQ_DESC.Contains(obj.Condition)).ToList();
                        //var datas = new List<SEL_NO_NAME_DESC_MODULE>()
                        //{
                        //    new SEL_NO_NAME_DESC_MODULE("1次/班","12小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("2次/班","6小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("3次/班","4小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("4次/班","3小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("6次/班","2小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("1次/天","24小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("2次/天","12小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("3次/天","8小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("4次/天","6小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("1次/周","168小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("2次/周","84小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("3次/周","56小时一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("1次/月","每月一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("3次/月","10天一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("10次/月","三天一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("2次/月","半月一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("3次/年","4个月一次",""),
                        //    new SEL_NO_NAME_DESC_MODULE("1次/季","3个月一次",""),
                        //};
                        var datas = new List<SEL_NO_NAME_DESC_MODULE>();
                        foreach (var item in list)
                        {
                            var a = new SEL_NO_NAME_DESC_MODULE();
                            a.NO = item.CCOUNT.ToString() + item.CCOUNT_UNIT + item.CFREQ_UNIT;
                            a.NAME = item.CFREQ_DESC;
                            a.DESC = "";
                            datas.Add(a);
                        }
                        totalcount = datas.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = datas;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetFreq1(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var list = DBProvider.MainDB.Queryable<TBL_EAM_FREQUENCY>().Where(x => x.CFREQ_DESC.Contains(obj.Condition)).ToList();
                        totalcount = list.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = list;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public dynamic AddFreq(TBL_EAM_FREQUENCY model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = DBProvider.MainDB.Insertable(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "添加数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "添加数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public dynamic DeleteFreq(TBL_EAM_FREQUENCY model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = DBProvider.MainDB.Deleteable(model).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "删除数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetDefaultValue(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var datas = new List<SEL_NO_NAME_DESC_MODULE>()
                        {
                            new SEL_NO_NAME_DESC_MODULE("OK","OK",""),
                            new SEL_NO_NAME_DESC_MODULE("NG","NG",""),
                            new SEL_NO_NAME_DESC_MODULE("是","是",""),
                            new SEL_NO_NAME_DESC_MODULE("否","否",""),
                            new SEL_NO_NAME_DESC_MODULE("合格","合格",""),
                            new SEL_NO_NAME_DESC_MODULE("不合格","不合格","")
                        };
                        totalcount = datas.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = datas;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetListSource(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var datas = new List<SEL_NO_NAME_DESC_MODULE>()
                        {
                            new SEL_NO_NAME_DESC_MODULE("√;×","√;×",""),
                            new SEL_NO_NAME_DESC_MODULE("OK;NG","OK;NG",""),
                            new SEL_NO_NAME_DESC_MODULE("是;否","是;否",""),
                            new SEL_NO_NAME_DESC_MODULE("已做;未做","已做;未做",""),
                        };
                        totalcount = datas.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = datas;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetReg(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var datas = new List<SEL_NO_NAME_DESC_MODULE>()
                        {
                            new SEL_NO_NAME_DESC_MODULE(@"^(\-|\+)?\d+(\.\d+)?$","正数、负数、小数","请输入正数、负数、小数"),
                            new SEL_NO_NAME_DESC_MODULE(@"^(-?\d+)(\.\d+)?$","小数","请输入小数"),
                            new SEL_NO_NAME_DESC_MODULE(@"^\d+(\.\d+)?$","非负小数","请输入非负小数"),
                            new SEL_NO_NAME_DESC_MODULE(@"^((-\d+(\.\d+)?)|(0+(\.0+)?))$","非正小数","请输入非正小数"),
                            new SEL_NO_NAME_DESC_MODULE(@"^[1-9]\d*\.\d*|0\.\d*[1-9]\d*$","正小数","请输入正小数"),
                            new SEL_NO_NAME_DESC_MODULE(@"^-([1-9]\d*\.\d*|0\.\d*[1-9]\d*)$","负小数","请输入负小数"),
                            new SEL_NO_NAME_DESC_MODULE(@"^[\u4e00-\u9fa5]{0,}$","汉字","请输入汉字"),
                            new SEL_NO_NAME_DESC_MODULE(@"^[A-Za-z0-9]+$","英文或数字","请输入英文或数字"),
                            new SEL_NO_NAME_DESC_MODULE(@"^.{3,20}$","长度为3-20的所有字符","请输入长度为3-20的所有字符"),

                        };
                        totalcount = datas.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = datas;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        [HttpPost]
        public FunctionResult GetServer(PageObj obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        int totalcount = 0;
                        var datas = new List<SEL_NO_NAME_DESC_MODULE>()
                        {

                        };
                        totalcount = datas.Count;
                        rst.TotalRows = totalcount;
                        rst.Datas = datas;
                        rst.Success = true;
                        rst.Content = $"查询到{totalcount}条数据！";
                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        string GetAuditStateZH(int Code, List<ModelKeyValue> lists = null)
        {
            if (lists == null || lists.Count < 1)
            {
                lists = GetAuditStatusList();
            }
            if (lists.Where(x => x.Key == Code.ToString()).Any())
            {
                return lists.First(x => x.Key == Code.ToString()).Value;
            }
            else
                return Code.ToString();
        }

        List<ModelKeyValue> GetAuditStatusList()
        {
            List<ModelKeyValue> returnlist = new List<ModelKeyValue>();
            returnlist.Add(new ModelKeyValue() { Key = "0", Value = "待提交" });
            returnlist.Add(new ModelKeyValue() { Key = "1", Value = "待审核" });
            returnlist.Add(new ModelKeyValue() { Key = "2", Value = "已通过" });
            returnlist.Add(new ModelKeyValue() { Key = "3", Value = "已驳回" });
            return returnlist;
        }

        internal string GetTaskStatusZH(int Code, List<ModelKeyValue> lists = null)
        {
            if (lists == null || lists.Count < 1)
            {
                lists = GetTaskStatusList();
            }
            if (lists.Where(x => x.Key == Code.ToString()).Any())
            {
                return lists.First(x => x.Key == Code.ToString()).Value;
            }
            else
                return Code.ToString();
        }

        internal List<ModelKeyValue> GetTaskStatusList()
        {
            List<ModelKeyValue> returnlist = new List<ModelKeyValue>();
            returnlist.Add(new ModelKeyValue() { Key = "0", Value = "待执行" });
            returnlist.Add(new ModelKeyValue() { Key = "1", Value = "已执行" });
            returnlist.Add(new ModelKeyValue() { Key = "2", Value = "未执行" });
            returnlist.Add(new ModelKeyValue() { Key = "3", Value = "不执行" });
            return returnlist;
        }

        internal List<ModelKeyValue> GetUnExcuteReason()
        {
            var datas = DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY, TBL_SYS_DICTIONARY>((a, b) => new object[] { JoinType.Left, a.CDIC_CODE == b.CPARENT })
                .Where((a, b) => a.CDIC_CODE == "PM_UN_EXCUTE_REASON")
                .Select((a, b) => new ModelKeyValue
                {
                    Key = b.CDIC_CODE,
                    Value = b.CDIC_NAME
                }).ToList();
            return datas;
        }

        internal string GetCheckStatusZH(int Code, List<ModelKeyValue> lists = null)
        {
            if (lists == null || lists.Count < 1)
            {
                lists = GetCheckStatusList();
            }
            if (lists.Where(x => x.Key == Code.ToString()).Any())
            {
                return lists.First(x => x.Key == Code.ToString()).Value;
            }
            else
                return Code.ToString();
        }

        [HttpGet]
        public List<ModelKeyValue> GetCheckStatusList()
        {   //0待确认，1通过，2需复检
            List<ModelKeyValue> returnlist = new List<ModelKeyValue>();
            returnlist.Add(new ModelKeyValue() { Key = "0", Value = "待确认" });
            returnlist.Add(new ModelKeyValue() { Key = "1", Value = "已通过" });
            returnlist.Add(new ModelKeyValue() { Key = "2", Value = "需复检" });
            return returnlist;
        }

        public class EMPOLYEEINFO
        {
            public string Code { get; set; }
            public string Name { get; set; }
        }

        [HttpPost]
        public dynamic GetEmpolyInfo(EMPOLYEEINFO obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    var wipitem = NDB.Queryable<view_UserInfo>().Where(x => x.UserID == obj.Code)
                        .Select(x => new EMPOLYEEINFO
                        {
                            Code = x.UserID,
                            Name = x.UserName
                        })
                        .ToList();
                    if (wipitem.Any())
                    {
                        rst.Success = true;
                        rst.Datas = wipitem;
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = $"工号【{obj.Code}】不存在！";
                    }


                }
                return rst;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                return rst;
            }
        }

        [HttpGet]
        public dynamic GetEmpolyInfo1(string code)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    var wipitem = NDB.Queryable<view_UserInfo>().Where(x => x.UserID == code)
                        .Select(x => new EMPOLYEEINFO
                        {
                            Code = x.UserID,
                            Name = x.UserName
                        })
                        .ToList();
                    if (wipitem.Any())
                    {
                        rst.Success = true;
                        rst.Datas = wipitem;
                    }
                    else
                    {
                        rst.Success = false;
                        rst.Content = $"工号【{code}】不存在！";
                    }


                }
                return rst;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
                return rst;
            }
        }
    }
}
