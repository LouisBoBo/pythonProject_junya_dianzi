namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 检测项目
    /// </summary>
    [SugarTable("TBL_SPC_ITEM")]
    public class TBL_SPC_ITEM : ModelBase
    {
        /// <summary>
        /// 编码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string CNAME { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public long? CTYPE { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
        /// <summary>
        /// 数据源类型
        /// </summary>
        public string CSOURCE_TYPE { get; set; }
        /// <summary>
        /// 来源
        /// </summary>
        public long? CSOURCE_ID { get; set; }
        /// <summary>
        /// 模板
        /// </summary>
        public string CTEMPLATE { get; set; }
        /// <summary>
        /// 所属产品类型
        /// </summary>
        public string CPARENT_TYPE { get; set; }
        /// <summary>
        /// 所属产品名称
        /// </summary>
        public string CPARENT_NAME { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        public long? CDEVICE_ID { get; set; }
    }
}
