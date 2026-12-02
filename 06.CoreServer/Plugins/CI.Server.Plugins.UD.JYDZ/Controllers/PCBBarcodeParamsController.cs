using CI.Base.StringUtils;
using CI.Server.Api.Plugins;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Dto;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json;
using SqlSugar;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 打码服务
    /// </summary>
    [Route("api/BD/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class PCBBarcodeParamsController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public PCBBarcodeParamsController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        [HttpPost]
        //雪龙上传报警上传
        public async Task<dynamic> GetAllalert(CWXXINFO model)
        {
            FunctionResult rst = new FunctionResult();
            XL_Result res = new XL_Result
            {
                ErrCode = "1",
                ErrMsg = "NO"
            };
            try
            {

                string sql = string.Format(@"
            INSERT INTO [192.168.64.82].[CIMOM_EAP].[dbo].[TBL_EAP_TEMP_XLALERT]
            (
            [CORDER_ID],
            [CDEVICE_ID],
            [CUSER],
            [CMACHINE_TIME],
            [CCWDM],
            [CCWLX],
            [CCWNR]
            )
            VALUES
            (
            '{0}','{1}','{2}','{3}','{4}','{5}','{6}'
            )", model.GDH, model.SBBH, model.CZYH, model.SJC, model.CWDM, model.CWLX, model.CWNR);

                int datas = await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
                //测试数据，不保存数据库
                if (datas > 0)
                {
                    rst.Content = "报警数据上传成功!";
                    rst.Success = true;
                    res.ErrCode = "0";
                    res.ErrMsg = "OK";
                    res.Result = "报警数据上传成功!";
                    return res;
                }
                else
                {
                    rst.Content = "报警数据上传失败!";
                    rst.Success = false;
                    res.ErrCode = "1";
                    res.ErrMsg = "NO";
                    res.Result = "报警数据上传失败";
                    return res;

                }


            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
                res.ErrCode = "1";
                res.ErrMsg = "NO";
                res.Result = ex.Message.ToString();
            }
            return res;
        }


        /// <summary>
        /// 测试操作数据库(查询条件表达式)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetMachineData()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                int totalCount = 0;
                var datas = DBProvider.MainDB.Ado.GetDataTable(@"SELECT a.CID,b.CWAREHOUSE_NAME,a.CLOCATION_SN,a.CTYPE,a.CLOCATION_CODE FROM dbo.TBL_WMS_LOCATION a LEFT JOIN dbo.TBL_WMS_WAREHOUSE b ON 
                                                                            a.CWAREHOUSE_ID=b.CID
																			WHERE a.CWAREHOUSE_ID=146544585097285");
                rst.TotalRows = datas.Rows.Count;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
                Log.LogError(ex.Message.ToString());
                // Context.Log.WriteError(ex.Message.ToString());
            }
            return rst;
        }

        public class CWXXINFO
        {
            public string GDH { get; set; } //工单号
            public string SBBH { get; set; } //设备编号.
            public string CZYH { get; set; } //当前操作的用户名
            public string SJC { get; set; } //时间戳
            public string CWDM { get; set; } //错误代码
            public int CWLX { get; set; } //错误类型
            public string CWNR { get; set; } //错误内容
        }


        async Task<string> GetCodeByRule(string RuleCode)
        {
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = 1 };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                //var rst1 = await PostApiDataAsync<FunctionResult>($@"http://8.135.117.94:6682/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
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

        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }

       

    }
}
