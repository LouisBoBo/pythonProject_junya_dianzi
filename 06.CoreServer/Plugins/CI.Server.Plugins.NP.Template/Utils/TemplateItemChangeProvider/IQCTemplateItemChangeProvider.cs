using CI.Server.Plugins.NP.Template.Models;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template.Utils.TemplateItemChangeProvider
{
    /// <summary>
    /// IQC 模版变更
    /// </summary>
    public class IQCTemplateItemChangeProvider
    {
        private readonly SqlSugarClient db;

        public IQCTemplateItemChangeProvider(SqlSugarClient db)
        {
            this.db = db;
        }


        /// <summary>
        /// 模版变更
        /// </summary>
        /// <param name="templateId">模版id</param>
        /// <param name="beforeDatas">更新前的数据</param>
        /// <param name="afterDatas">更新后的数据</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> TemplateItemChangeAsync(long templateId, List<TBL_NP_TEMPLATE_ITEM> beforeDatas, List<TBL_NP_TEMPLATE_ITEM> afterDatas)
        {
            //未发生变更数据
            var unChangeInfo = await db.Queryable<TBL_QM_IQC_TEMPLATE_LINK>().Where(r => r.CIS_CHANGE == "N").ToListAsync();
            //发生变更数据
            var changeInfo = await db.Queryable<TBL_QM_IQC_TEMPLATE_LINK>().Where(r => r.CIS_CHANGE == "Y").ToListAsync();
            await db.BeginTranAsync();

            var changeRes = await ChangeAsync(templateId, changeInfo, beforeDatas, afterDatas);
            if (!changeRes.Item1)
            {
                await db.RollbackTranAsync();
                return Tuple.Create(false, changeRes.Item2);
            }

            var unChangeRes = await UnChangeAsync(templateId, unChangeInfo, afterDatas);
            if (!unChangeRes.Item1)
            {
                await db.RollbackTranAsync();
                return Tuple.Create(false, unChangeRes.Item2);
            }

            await db.CommitTranAsync();
            return Tuple.Create(true, "");
        }


        /// <summary>
        /// 数据变更操作
        /// </summary>
        /// <param name="templateId">模版id </param>
        /// <param name="templateLinkDatas">已变更数据</param>
        /// <param name="beforeDatas">更新前的数据</param>
        /// <param name="afterDatas">更新后的数据</param>
        /// <returns></returns>
        private async Task<Tuple<bool, string>> ChangeAsync(long templateId, List<TBL_QM_IQC_TEMPLATE_LINK> templateLinkDatas, List<TBL_NP_TEMPLATE_ITEM> beforeDatas, List<TBL_NP_TEMPLATE_ITEM> afterDatas)
        {
            //1.找去模版变更的数据
            List<TBL_NP_TEMPLATE_ITEM> addList = new List<TBL_NP_TEMPLATE_ITEM>();
            List<TBL_NP_TEMPLATE_ITEM> delList = new List<TBL_NP_TEMPLATE_ITEM>();

            foreach (var item in afterDatas)
            {
                var temp = beforeDatas.Where(r => r.CTEMPLATE_ITEM_CODE == item.CTEMPLATE_ITEM_CODE).FirstOrDefault();
                if (temp == null)
                {
                    addList.Add(item);
                }
            }

            foreach (var item in beforeDatas)
            {
                var temp = afterDatas.Where(r => r.CTEMPLATE_ITEM_CODE == item.CTEMPLATE_ITEM_CODE).FirstOrDefault();
                if (temp == null)
                {
                    delList.Add(item);
                }
            }

            //有发生变更的
            var templateLinkIds = templateLinkDatas.Select(r => r.CID).ToList();


            //2.1 删除已移除的
            foreach (var item in delList)
            {
                var delIsok = await db.Deleteable<TBL_QM_IQC_TEMPLATE_LINK_ITEM>()
                    .Where(r => SqlFuncExt.InArrayString(r.CTEMPLATE_LINK_ID, string.Join(',', templateLinkIds)) && r.CTEMPLATE_ITEM_CODE == item.CTEMPLATE_ITEM_CODE).ExecuteCommandAsync();
                if (delIsok < 0)
                {
                    return Tuple.Create(false, "删除IQC模版关联项目失败");
                }
            }

            //2.2 添加新增的
            foreach (var item in addList)
            {
                foreach (var item2 in templateLinkDatas)
                {
                    TBL_QM_IQC_TEMPLATE_LINK_ITEM tBL_QM_IQC_TEMPLATE_LINK_ITEM = new TBL_QM_IQC_TEMPLATE_LINK_ITEM
                    {
                        CTEMPLATE_LINK_ID = item2.CID,
                        CTEMPLATE_ID = templateId,
                        CTEMPLATE_ITEM_CODE = item.CTEMPLATE_ITEM_CODE,
                        CIS_MUST = item.CIS_MUST,
                        CIS_CHECK_RESULT = item.CIS_CHECK_RESULT,
                        CINSPECTION_TOOL_ID = item.CTOOL_ID,
                        CSAMPLING_ID = item.CSAMPLING_ID,
                        CSTANDARD_MIN_VALUE = item.CSTANDARD_MIN_VALUE,
                        CSTANDARD_MAX_VALUE = item.CSTANDARD_MAX_VALUE,
                        CSTANDARD_MIN_ALLOW = item.CSTANDARD_MIN_ALLOW,
                        CSTANDARD_MAX_ALLOW = item.CSTANDARD_MAX_ALLOW,
                        CALARM_MIN_VALUE = item.CALARM_MIN_VALUE,
                        CALARM_MAX_VALUE = item.CALARM_MAX_VALUE
                    };
                    var addIsok = await db.Insertable(tBL_QM_IQC_TEMPLATE_LINK_ITEM).ExecuteCommandAsync();
                    if (addIsok != 1)
                    {
                        return Tuple.Create(false, "新增IQC模版关联项目失败");
                    }
                }
            }
            return Tuple.Create(true, "");
        }

        /// <summary>
        /// 数据未变更操作
        /// </summary>
        /// <param name="templateId">模版id</param>
        /// <param name="templateLinkDatas">未变更数据</param>
        /// <param name="afterDatas">更新后的数据</param>
        /// <returns></returns>
        private async Task<Tuple<bool, string>> UnChangeAsync(long templateId, List<TBL_QM_IQC_TEMPLATE_LINK> templateLinkDatas, List<TBL_NP_TEMPLATE_ITEM> afterDatas)
        {
            foreach (var item in templateLinkDatas)
            {
                var delRes = await db.Deleteable<TBL_QM_IQC_TEMPLATE_LINK_ITEM>().Where(r => r.CTEMPLATE_LINK_ID == item.CID).ExecuteCommandAsync();
                if (delRes < 0)
                {
                    return Tuple.Create(false, "删除关联产品失败");
                }

                foreach (var temp in afterDatas)
                {
                    TBL_QM_IQC_TEMPLATE_LINK_ITEM tBL_QM_IQC_TEMPLATE_LINK_ITEM = new TBL_QM_IQC_TEMPLATE_LINK_ITEM
                    {
                        CTEMPLATE_LINK_ID = item.CID,
                        CTEMPLATE_ID = templateId,
                        CTEMPLATE_ITEM_CODE = temp.CTEMPLATE_ITEM_CODE,
                        CIS_MUST = temp.CIS_MUST.Trim(),
                        CIS_CHECK_RESULT = temp.CIS_CHECK_RESULT.Trim(),
                        CINSPECTION_TOOL_ID = temp.CTOOL_ID,
                        CSAMPLING_ID = temp.CSAMPLING_ID,
                        CSTANDARD_VALUE = temp.CSTANDARD_VALUE,
                        CSTANDARD_MIN_ALLOW = temp.CSTANDARD_MIN_ALLOW.Trim(),
                        CSTANDARD_MAX_ALLOW = temp.CSTANDARD_MAX_ALLOW.Trim(),
                        CSTANDARD_MIN_VALUE = temp.CSTANDARD_MIN_VALUE,
                        CSTANDARD_MAX_VALUE = temp.CSTANDARD_MAX_VALUE,
                        CALARM_MIN_VALUE = temp.CALARM_MIN_VALUE,
                        CALARM_MAX_VALUE = temp.CALARM_MAX_VALUE
                    };
                    var res = await db.Insertable(tBL_QM_IQC_TEMPLATE_LINK_ITEM).ExecuteCommandAsync();
                    if (res != 1)
                    {
                        return Tuple.Create(false, "新增关联产品失败");
                    }
                }
            }
            return Tuple.Create(true, "");
        }

    }
}
