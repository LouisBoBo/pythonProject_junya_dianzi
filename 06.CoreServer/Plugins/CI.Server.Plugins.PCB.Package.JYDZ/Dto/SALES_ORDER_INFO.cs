using Org.BouncyCastle.Bcpg.OpenPgp;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
{
    /// <summary>
    /// 工单基本信息
    /// </summary>
    public class OrderBaseInfo 
    {
        public string WORK_ORDER_NUMBER { get; set; }
        string _CUST_CODE = "";
        public string CUST_CODE
        {
            get
            {
                return _CUST_CODE;
            }
            set
            {
                _CUST_CODE = value;
            }
        }

        string _ITEM_NO = "";
        public string ITEM_NO
        {
            get
            {
                return _ITEM_NO;
            }
            set
            {
                _ITEM_NO = value;
            }
        }

        string _ITEM_VERSION = "";
        public string ITEM_VERSION
        {
            get
            {
                return _ITEM_VERSION;
            }
            set
            {
                _ITEM_VERSION = value;
            }
        }

        string _PO_NUMBER = "";
        public string PO_NUMBER
        {
            get
            {
                return _PO_NUMBER;
            }
            set
            {
                _PO_NUMBER = value;
            }
        }

        string _QTY_SURE = "";
        public string QTY_SURE
        {
            get
            {
                return _QTY_SURE;
            }
            set
            {
                _QTY_SURE = value;
            }
        }

        string _SALES_ORDER = "";
        public string SALES_ORDER
        {
            get
            {
                return _SALES_ORDER;
            }
            set
            {
                _SALES_ORDER = value;
            }
        }

        string _CONF_DATE= "";
        public string CONF_DATE
        {
            get
            {
                return _CONF_DATE;
            }
            set
            {
                _CONF_DATE = value;
            }
        }
        string _ORIG_REQUEST_DATE = "";
        public string ORIG_REQUEST_DATE
        {
            get
            {
                return _ORIG_REQUEST_DATE;
            }
            set
            {
                _ORIG_REQUEST_DATE = value;
            }
        }
        string _SCH_DATE = "";
        public string SCH_DATE
        {
            get
            {
                return _SCH_DATE;
            }
            set
            {
                _SCH_DATE = value;
            }
        }
        string _PARTS_ORDERED = "";
        public string PARTS_ORDERED
        {
            get
            {
                return _PARTS_ORDERED;
            }
            set
            {
                _PARTS_ORDERED = value;
            }
        }
        string _SET_ORDERED = "";
        public string SET_ORDERED
        {
            get
            {
                return _SET_ORDERED;
            }
            set
            {
                _SET_ORDERED = value;
            }
        }

        string _PCS_PER_SET = "";
        public string PCS_PER_SET
        {
            get
            {
                return _PCS_PER_SET;
            }
            set
            {
                _PCS_PER_SET = value;
            }
        }

        string _DELIVERY = "";
        public string DELIVERY
        {
            get
            {
                return _DELIVERY;
            }
            set
            {
                _DELIVERY = value;
            }
        }

        string _UN_DELIVERY = "";
        public string UN_DELIVERY
        {
            get
            {
                return _UN_DELIVERY;
            }
            set
            {
                _UN_DELIVERY = value;
            }
        }
        string _CUSTOMER_PART_DESC = "";
        public string CUSTOMER_PART_DESC
        {
            get
            {
                return _CUSTOMER_PART_DESC;
            }
            set
            {
                _CUSTOMER_PART_DESC = value;
            }
        }

        string _CUSTOMER_MATL_DESC = "";
        public string CUSTOMER_MATL_DESC
        {
            get
            {
                return _CUSTOMER_MATL_DESC;
            }
            set
            {
                _CUSTOMER_MATL_DESC = value;
            }
        }

        string _REFERENCE_NUMBER = "";
        public string REFERENCE_NUMBER
        {
            get
            {
                return _REFERENCE_NUMBER;
            }
            set
            {
                _REFERENCE_NUMBER = value;
            }
        }

        public string PN { get; set; } = "";
        public string ORDER_MEMO { get; set; } = "";

    }
}
