using CI.Server.Infrastructure;
using CI.Server.Plugins.PCB.Package.JYDZ.Bll;
using NPOI.POIFS.Storage;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Crypto;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("VM_PACKAGE")]
    public class VM_PACKAGE : ModelBase
    {
        //public string CEND_TIME { get; set; }
        public long? CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CMO_LOT { get; set; }
        public string CBARCODE { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        //[SugarColumn(IsIgnore = true)]
        public string CSEQ_NUMBER { get; set; }
        public long? CITEM_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        /// <summary>
        /// 1内包，2外箱
        /// </summary>
        public int? CLEVEL { get; set; }
        public decimal? CQTY { get; set; }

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

        /// <summary>
        /// 客户型号
        /// </summary>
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
        public string CTEMP_NO { get; set; }

        public string CLOT_NO { get; set; } = "";
        public int CBOX_COUNT { set; get; }

        public string CRID { get; set; } = "";
        public string CRJN30 { get; set; } = "";

        public int CIS_END_BOX { get; set; } = 0;
        public string CDELIVERY_BILL_NO { get; set; } = "";
        /// <summary>
        /// 客户型号
        /// </summary>
        public string CCUSTOMER_MODEL { get; set; } = "";
        public string CCHANEL_NO { get; set; } = "";

        public string CITEM_NO { get; set; } = "";
        public string CITEM_VERSION { get; set; } = "";

        public string CFULL_ITEM { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string DAY_TIME { get; set; }
        public int CROHS { get; set; } = 0;

        public string CPO_NUMBER { get; set; }

        public string REFERENCE_NUMBER { get; set; }

        public string CPROD_DATE { get; set; }

        public string XIAOMI_SEQ { get; set; }
        public string CBAOZHIQI { get; set; } = "";
        //[SugarColumn(IsIgnore = true)]
        public string CCYCLE_DATE { get; set; } = "";
        //[SugarColumn(IsIgnore = true)]
        public string CORDER_MEMO { get; set; } = "";
        [SugarColumn(IsIgnore = true)]
        public  string CMPN_ID { get; set; }
        public string CPN { get; set; }

        /// <summary>
        /// 尾数箱重量
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public double CEND_BOX_WEIGHT { get; set; }


        /// <summary>
        /// 9位时分秒毫秒
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CFMT_NINE_CDATETIME
        {
            get
            {
                return CDATETIME_CREATED.ToString("HHmmssfff");
            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CFMT_TEN_QTY
		{
			get
			{
				return ((int)CQTY).ToString().PadLeft(10, '0');
			}
		}
        /// <summary>
        /// 鸿富锦序号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string HFJ_SEQ { get; set; } = "";
        /// <summary>
        /// 鸿富锦LOT
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string HFJ_LOT { get; set; } = "";
        /// <summary>
        /// 机型
        /// </summary>
        public string CJIXING { get; set; }
        /// <summary>
        /// 正文UL认证型号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string UL { get; set; } = "";
        /// <summary>
        /// 海康L/N
        /// </summary>
        //      public string CFMT_HAIKANG_LN
        //      {
        //	get
        //	{
        //              if (string.IsNullOrEmpty(CCYCLE)) return "";
        //              if (CCYCLE.Length != 4) return "";
        //              int year = int.Parse(CCYCLE.Substring(0, 4));
        //              int week = int.Parse(CCYCLE.Substring(4, 2));

        //              DateTime firstDate = JYDZ.CustomFunction.GetFirstOfWeek(year, week);


        //		return $"OZ{firstDate.AddDays(4).ToString("yyMMdd")}Y1";
        //	}
        //}

        /// <summary>
        /// 海康保质期
        /// </summary>
        //public string CFMT_HAIKING_BZQ
        //{
        //	get
        //	{
        //		if (string.IsNullOrEmpty(CCYCLE)) return "";
        //		if (CCYCLE.Length != 4) return "";

        //		int year = int.Parse(CCYCLE.Substring(0, 4));
        //		int week = int.Parse(CCYCLE.Substring(4, 2));

        //		DateTime firstDate = JYDZ.CustomFunction.GetFirstOfWeek(year, week);


        //		return $"{firstDate.AddDays(4).AddYears(1).AddDays(-1).ToString("yyyy.MM.dd")}";
        //	}
        //}
    }
}