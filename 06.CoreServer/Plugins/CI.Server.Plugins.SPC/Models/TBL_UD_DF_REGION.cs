namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警管理人员岗位名单-区域分类
    /// </summary>
    [SugarTable("TBL_UD_DF_REGION")]
    public class TBL_UD_DF_REGION : ModelBase
    {
        /// <summary>
        /// 区域编码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string CNAME { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CDESC { get; set; }

        /// <summary>
        /// 当前区域下的岗位列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_UD_DF_POSITION> CPOSITIONS { get; set; }
    }
}
