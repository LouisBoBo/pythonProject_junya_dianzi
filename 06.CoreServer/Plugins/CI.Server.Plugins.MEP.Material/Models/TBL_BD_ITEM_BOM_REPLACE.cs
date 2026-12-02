using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 产品替代料
    /// </summary>
    [SugarTable("TBL_BD_ITEM_BOM_REPLACE")]
    public class TBL_BD_ITEM_BOM_REPLACE : ModelBase
    {

        public long CITEM_BOM_ID { get; set; }

        public long CREPLACE_ITEM_ID { get; set; }

        public decimal? CUNIT_QTY { get; set; }

        public string CUNIT { get; set; }
    }
}