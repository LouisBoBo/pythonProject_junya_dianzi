using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SqlSugar;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 规则  时间：2024年8月3日
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class RuleController :  BaseRepository<TBL_BD_RULE>
    {

        private readonly IConfiguration _configuration;

        public RuleController(IUnitOfWork unitOfWork,
       IHttpContextAccessor httpContext,
       IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {

        }

        /// <summary>
        /// 获取产品关联编码规则
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRuleItem(long cid)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ITEM_RULE>()
                    .LeftJoin<TBL_BD_RULE_GROUP>((a, b) => a.CITEM_RULE_TYPE == SqlFunc.ToString(b.CID))
                    .LeftJoin<TBL_BD_RULE>((a, b, c) => a.CRULE_ID == c.CID)
                    .Where((a, b, c) => a.CITEM_ID == cid)
                    .Select((a, b, c) =>new {
                        a.CID,//规则和产品型号关联表标识符
                        a.CITEM_ID,//设备型号id
                        a.CITEM_RULE_TYPE,//规则类型ID
                        a.CRULE_ID,//规则编号ID
                        b.CRULE_GROUP_NAME,//规则分组名称
                        c.CRULE_NAME,//规则名称
                        a.CQTY   //数量
                    }).ToListAsync();

                functionResult.Success = true;
                functionResult.Datas = datas;
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }

        /// <summary>
        /// 新增产品关联规则
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic AddRuleItem(List<TBL_BD_ITEM_RULE> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "保存失败！未关连规则。";
                    rst.Success = false;
                    return rst;
                }

                //删除产品/客户ID原有关联规则
                var del= DBProvider.MainDB.Deleteable<TBL_BD_ITEM_RULE>().Where(a => a.CITEM_ID == list[0].CITEM_ID).ExecuteCommand();

                List<TBL_BD_ITEM_RULE> datas = new List<TBL_BD_ITEM_RULE>();
                foreach (var item in list)
                {
                    TBL_BD_ITEM_RULE model = new TBL_BD_ITEM_RULE();
                    model.CID = YitIdHelper.NextId();
                    model.CUSER_CREATED = CurrentUserName;
                    model.CDATETIME_CREATED = DateTime.Now;
                    model.CRULE_ID = item.CRULE_ID;
                    model.CITEM_ID = item.CITEM_ID;
                    model.CITEM_RULE_TYPE = item.CITEM_RULE_TYPE;
                    datas.Add(model);
                }
                int fly = DBProvider.MainDB.Insertable<TBL_BD_ITEM_RULE>(datas).ExecuteCommand();
                if (fly < 1)
                {
                    rst.Content = "保存失败！";
                    rst.Success = false;
                    return rst;
                }
                rst.Content = "保存成功！";
                rst.Success = true;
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
