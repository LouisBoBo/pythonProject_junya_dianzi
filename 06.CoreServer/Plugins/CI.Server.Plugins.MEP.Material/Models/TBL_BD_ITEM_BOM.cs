using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 产品BOM
    /// </summary>
    [SugarTable("TBL_BD_ITEM_BOM")]
    public class TBL_BD_ITEM_BOM : ModelBase
    {

        public long CITEM_ID { get; set; }

        public long CPORCESS_ID { get; set; }

        public string CBOM_NAME { get; set; }

        public string CBOM_VERSION { get; set; }

        public long CCHILD_ID { get; set; }

        public decimal? CUNIT_QTY { get; set; }

        public string CUNIT { get; set; }

        public string CPOSITION { get; set; }
    }
    public class TBL_BD_ITEM_BOM_IMPORT
    {

        public string CITEM_NO { get; set; }

        public string CPORCESS_NO { get; set; }

        public string CCHILD_NO { get; set; }

        public string CPOSITION { get; set; }

        public string CREPLACE_ITEM_1 { get; set; }

        public string CREPLACE_ITEM_2 { get; set; }

        public string CREPLACE_ITEM_3 { get; set; }

        public string CREPLACE_ITEM_4 { get; set; }

        public string CREPLACE_ITEM_5 { get; set; }
    }
}