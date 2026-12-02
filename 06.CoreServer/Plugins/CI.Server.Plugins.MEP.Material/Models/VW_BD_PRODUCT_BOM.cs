using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 产品BOM视图
    /// </summary>
    [SugarTable("VW_BD_PRODUCT_BOM")]
    public class VW_BD_PRODUCT_BOM
    {

        public long CID { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public long CPRODUCT_ID { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public string CPRODUCT_NO { get; set; }
        /// <summary>
        /// 产品版本
        /// </summary>
        public string CPRODUCT_VERSION { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        public long? CCHILD_ID { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        public string CITEM_NAME { get; set; }
        /// <summary>
        /// 物料规格
        /// </summary>
        public string CITEM_SPEC { get; set; }
        /// <summary>
        /// 工序ID
        /// </summary>
        public long? CPORCESS_ID { get; set; }
        /// <summary>
        /// 工序编码
        /// </summary>
        public string CPROCESS_NO { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string CPROCESS_NAME { get; set; }
    }
}