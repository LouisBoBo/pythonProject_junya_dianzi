using CI.Server.Infrastructure;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_SFC_PACKAGE_EXTEND")]
    public class TBL_SFC_PACKAGE_EXTEND : ModelBase
    {
        public long CPKG_ID { get; set; }
        public string CLOT_NO { get; set; } = "";    
        /// <summary>
        /// 数量
        /// </summary>FF
        public int CBOX_COUNT { set; get; }
        
        public string CRID { get; set; } = "";
        public string CRJN30 { get; set; } = "";
        
        public int CIS_END_BOX { get; set; } = 0;
        public string CDELIVERY_BILL_NO { get; set; } = "";
        public string CCUSTOMER_MODEL { get; set; } = "";
        public string CCHANEL_NO { get; set; } = "";

        public string CITEM_NO { get; set; } = "";
        public string CITEM_VERSION { get; set; } = "";

        public string CFULL_ITEM { get; set; }

        public string CPROD_DATE { get; set; }

        public string CBAOZHIQI { get; set; } = "";
        /// <summary>
        /// 环保标志
        /// </summary>
        public int CROHS { get; set; }

        public string CPO_NUMBER { get; set; }

        public string REFERENCE_NUMBER { get; set; }

        public string XIAOMI_SEQ { get; set; }
        public string CCYCLE_DATE { get; set; }

        public string  CPN { get; set; }
        public string CORDER_MEMO { get; set; }
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 机型
        /// </summary>
        public string CJIXING { get; set; }
        /// <summary>
        /// 鸿富锦Lot号
        /// </summary>
        public string HFJ_LOT { get; set; }
        /// <summary>
        /// 正文UL认证型号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string UL { get; set; } = "";
    }
}