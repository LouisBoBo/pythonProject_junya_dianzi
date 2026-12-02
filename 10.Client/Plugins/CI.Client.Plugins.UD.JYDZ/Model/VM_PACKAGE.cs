using CI.Client.Common.Model;
using System;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    
    public class VM_PACKAGE : ModelBase
    {
        public long? CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CMO_LOT { get; set; }
       
        public long? CITEM_ID { get; set; }
        
        public string CITEM_CODE { get; set; }
      
        public string CITEM_NAME { get; set; }
        public int? CLEVEL { get; set; }

     
       
        public decimal? SetQTY { get; set; }
        

        public decimal? SUM_QTY { get; set; } = 0;//本次打印总数
        
        public int? CIS_BILAYER { get; set; }//是否套打
        
        public decimal? CBOX_QTY { get; set; }//整箱单包数
        public decimal? CWEIGHT { get; set; }
      
        
        public long? CPARENT_ID { get; set; } = 0;
        public DateTime? CPACKING_TIME { get; set; }
        /// <summary>
        /// 状态，来源数据字典
        /// </summary>
        public string CSTATUS { get; set; }
        public string CSALES_ORDER { get; set; }
       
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
     
        public string CLABEL_TEMPLATE_NO { get; set; }
        
        public string CCUSTOMER_MATER_NO { get; set; }
       
        public string CCUSTOMER_MATER_NAME { get; set; }

        public string CMO_ID { get; set; }

        public string PrintUser { get; set; }



        public string CCUSTOMER_MATERIAL { get; set; }


        public string CPARAM_VALUE { get; set; }//板厚

        public string ScrapUser { get; set; }//报废人
        public string ScrapDateTime { get; set; }//报废时间

        public string XOUT { get; set; }

        public int? SPLIT_QTY { get; set; }//拆分数量

        public string EXPAND1 { get; set; }//拓展字段1 内箱3045流水号


        public string EXPAND1_W { get; set; }//外箱流水号

        public long CTEMP_ID { get; set; }
        public string CTEMP_NO { get; set; }

        public string CLOT_NO { get; set; } = "";
        public int CBOX_COUNT { set; get; }

        public string CRID { get; set; } = "";
        public string CRJN30 { get; set; } = "";

        public int CIS_END_BOX { get; set; } = 0;
        public string CDELIVERY_BILL_NO { get; set; } = "";
        public string CCUSTOMER_MODEL { get; set; } = "";
        public string CCHANEL_NO { get; set; } = "";

        public int CROHS { get; set; }

        public string CPO_NUMBER { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public string CSEQ_NUMBER { get; set; } = "";
        /// <summary>
        /// 周期时间
        /// </summary>
        public string CCYCLE_DATE { get; set; }
        /// <summary>
        /// PN号
        /// </summary>
        public string CPN { get; set; }
        /// <summary>
        /// 订单描述
        /// </summary>
        public string CORDER_MEMO { get; set; }
        /// <summary>
        /// 订单备注
        /// </summary>
        public string REFERENCE_NUMBER { get; set; }
        /// <summary>
        /// 机型
        /// </summary>
        public string CJIXING { get; set; }
        int _CSEQ = 0;
        public int CSEQ
        {
            get
            {
                return _CSEQ;
            }
            set
            {
                _CSEQ = value;
            }
        }

        private string _CITEM_NO;

        public string CITEM_NO
        {
            get { return _CITEM_NO; }
            set { _CITEM_NO = value; OnPropertyChanged("CITEM_NO"); }
        }


        private string _ITEM_VERSION;

        public string CITEM_VERSION
        {
            get { return _ITEM_VERSION; }
            set { _ITEM_VERSION = value; OnPropertyChanged("CITEM_VERSION"); }
        }

        private string _CFULL_ITEM;

        public string CFULL_ITEM
        {
            get { return _CFULL_ITEM; }
            set { _CFULL_ITEM = value; OnPropertyChanged("CFULL_ITEM"); }
        }

        private string _CCYCLE;

        public string CCYCLE    
        {
            get { return _CCYCLE; }
            set { _CCYCLE = value; OnPropertyChanged("CCYCLE"); }
        }

        private string _CBATCH_NUMBER;

        public string CBATCH_NUMBER
        {
            get { return _CBATCH_NUMBER; }
            set { _CBATCH_NUMBER = value; OnPropertyChanged("CBATCH_NUMBER"); }
        }
        private string _CBARCODE;

        public string CBARCODE
        {
            get { return _CBARCODE; }
            set { _CBARCODE = value; OnPropertyChanged("CBARCODE"); }
        }

        private decimal _CQTY;

        public decimal CQTY
        {
            get { return _CQTY; }
            set { _CQTY = value; OnPropertyChanged("CQTY"); }
        }

        private decimal? _CNET_WEIGHT;

        public decimal? CNET_WEIGHT
        {
            get { return _CNET_WEIGHT; }
            set { _CNET_WEIGHT = value; OnPropertyChanged("CNET_WEIGHT"); }
        }


        private string _CCUSTOMER_CODE;

        public string CCUSTOMER_CODE
        {
            get { return _CCUSTOMER_CODE; }
            set { _CCUSTOMER_CODE = value; OnPropertyChanged("CCUSTOMER_CODE"); }
        }


        private string _CIS_STANDARD;

        public string CIS_STANDARD
        {
            get { return _CIS_STANDARD; }
            set { _CIS_STANDARD = value; OnPropertyChanged("CIS_STANDARD"); }
        }

        public string StandardColor
        {
            get
            {
                if (CIS_STANDARD == "0") { return "#FF0000"; }
                else return "#000000";
            }
        }

        public string CIS_STANDARD_STR
        {
            get
            {
                if (CIS_STANDARD == "0") { return "否"; }
                else if (CIS_STANDARD == "1") return "是";
                else
                    return "不验证";
            }
        }

    }
}