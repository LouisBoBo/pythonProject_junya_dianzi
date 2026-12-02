using CI.Server.Plugins.NP.Template.Enums;
using CI.Server.Plugins.NP.Template.Utils.TemplateItemChangeProvider;
using SqlSugar;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace CI.Server.Plugins.NP.Template.Utils
{

    /// <summary>
    /// 模版业务类
    /// </summary>
    public class TemplateFacade
    {
        private readonly SqlSugarClient db;
        public TemplateFacade(SqlSugarClient db)
        {
            this.db = db;
            db.CurrentConnectionConfig.ConfigureExternalServices = new ConfigureExternalServices
            {
                SqlFuncServices = CISqlFuncExternal.GetCustomSqlFunc()
            };
        }

        /// <summary>
        /// 模版项目变更 
        /// </summary>
        /// <param name="templateTypeId">模版类型</param> 
        /// <param name="templateId">模版id</param>
        /// <param name="beforeDatas">更新前的数据</param>
        /// <param name="afterDatas">更新后的数据</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> TemplateItemChangeAsync(long templateTypeId, long templateId, List<TBL_NP_TEMPLATE_ITEM> beforeDatas, List<TBL_NP_TEMPLATE_ITEM> afterDatas)
        {
            //TODO :待优化
            //7:IPQA模版类型 暂时写死,只针对IPQA；
            // 后续 其他模版有需要订阅模版项目变更 ，可替换成领域事件方式 【解耦】


            var tag = (TemplateType)templateTypeId;
            switch (tag)
            {
                case TemplateType.IQC:
                    IQCTemplateItemChangeProvider iQCTemplateItemChangeProvider = new IQCTemplateItemChangeProvider(db);
                    return await iQCTemplateItemChangeProvider.TemplateItemChangeAsync(templateId, beforeDatas, afterDatas);
                case TemplateType.IPQA:
                    IPQATemplateItemChangeProvider iPQATemplateItemChangeProvider = new IPQATemplateItemChangeProvider(db);
                    return await iPQATemplateItemChangeProvider.TemplateItemChangeAsync(templateId, beforeDatas, afterDatas);
                default:
                    return Tuple.Create(true, "");
            }
        }
    }
}
