using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_SFC_PACKAGE")]
    public class TBL_SFC_PACKAGE : ModelBase
    {
        [SugarColumn(IsIgnore = true)]
        public string CFULL_ITEM { get; set; }  

        [SugarColumn(IsIgnore = true)]
        public string CEND_TIME { get; set; }
        public long? CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CMO_LOT { get; set; }
        public string CBARCODE { get; set; }

        public string CSEQ_NUMBER { get; set; }
        public long? CITEM_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        /// <summary>
        /// 1：内包 2：外箱
        /// </summary>
        public int? CLEVEL { get; set; }
        public decimal CQTY { get; set; }

        [SugarColumn(IsIgnore = true)]
        public decimal? SetQTY { get; set; }
        

        [SugarColumn(IsIgnore = true)]
        public decimal? SUM_QTY { get; set; } = 0;//本次打印总数
        [SugarColumn(IsIgnore = true)]
        public int? CIS_BILAYER { get; set; }//是否套打
        [SugarColumn(IsIgnore = true)]
        public decimal? CBOX_QTY { get; set; }//整箱单包数
        public decimal? CWEIGHT { get; set; }
        public decimal? CNET_WEIGHT { get; set; }

        /// <summary>
        /// 尾数箱重量
        /// </summary>
        public double CEND_BOX_WEIGHT { get; set; } = 0;
		public string CCYCLE { get; set; }
        public string CBATCH_NUMBER { get; set; }
        public long CPARENT_ID { get; set; } = 0;
        public DateTime? CPACKING_TIME { get; set; }
        /// <summary>
        /// 状态，来源数据字典
        /// </summary>
        public string CSTATUS { get; set; }
        public string CSALES_ORDER { get; set; }
        public string CCUSTOMER_CODE { get; set; }
        public string CCUSTOMER_ITEM_NO { get; set; }
        public string CCUSTOMER_ITEM_NAME { get; set; }
        public string CREMARK { get; set; }
        /// <summary>
        /// 货位ID
        /// </summary>
        public long? CLOCATION_ID { get; set; } = 0;
        //上级条码ID
        public long? CSPLIT_ID { get; set; } = 0;
        /// <summary>
        /// 拆分时间
        /// </summary>
        public DateTime? CSPLIT_DATETIME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CLABEL_TEMPLATE_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCUSTOMER_MATER_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCUSTOMER_MATER_NAME { get; set; }

        public string CMO_ID { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string PrintUser { get; set; }


        [SugarColumn(IsIgnore = true)]

        public string CCUSTOMER_MATERIAL { get; set; }


        public string CPARAM_VALUE { get; set; }//板厚

        public string ScrapUser { get; set; }//报废人
        public string ScrapDateTime { get; set; }//报废时间

        public string XOUT { get; set; }

        [SugarColumn(IsIgnore = true)]
        public int? SPLIT_QTY { get; set; }//拆分数量

        public string EXPAND1 { get; set; }//拓展字段1 内箱3045流水号


        [SugarColumn(IsIgnore = true)]
        public string EXPAND1_W { get; set; }//外箱流水号


        public long CTEMP_ID { get; set; }
        public string  CTEMP_NO { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CROHS { get; set; }
    }
}