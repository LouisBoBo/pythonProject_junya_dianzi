using CI.Client.Common.Model;
using SqlSugar;
using System.Windows.Forms;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    public class SALES_ORDER_INFO : ModelBase
    {


        string _WORK_ORDER_NUMBER = "";
        public string WORK_ORDER_NUMBER
        {
            get
            {
                return _WORK_ORDER_NUMBER;
            }
            set
            {
                _WORK_ORDER_NUMBER = value;
                OnPropertyChanged("WORK_ORDER_NUMBER");
            }
        }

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
                OnPropertyChanged("CUST_CODE");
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
                OnPropertyChanged("ITEM_NO");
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
                OnPropertyChanged("ITEM_VERSION");
            }
        }

        public string CITEM
        {
            get
            {
                return $"{ITEM_NO}.{ITEM_VERSION}";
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
                OnPropertyChanged("PO_NUMBER");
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
                OnPropertyChanged("QTY_SURE");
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
                OnPropertyChanged("SALES_ORDER");
            }
        }

        string _CONF_DATE = "";
        public string CONF_DATE
        {
            get
            {
                return _CONF_DATE;
            }
            set
            {
                _CONF_DATE = value;
                OnPropertyChanged("CONF_DATE");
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
                OnPropertyChanged("ORIG_REQUEST_DATE");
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
                OnPropertyChanged("SCH_DATE");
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
                OnPropertyChanged("PARTS_ORDERED");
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
                OnPropertyChanged("SET_ORDERED");
            }
        }

        int _PCS_PER_SET = 0;
        public int PCS_PER_SET
        {
            get
            {
                return _PCS_PER_SET;
            }
            set
            {
                _PCS_PER_SET = value;
                OnPropertyChanged("PCS_PER_SET");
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
                OnPropertyChanged("DELIVERY");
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
                OnPropertyChanged("UN_DELIVERY");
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
                OnPropertyChanged("CUSTOMER_PART_DESC");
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
                OnPropertyChanged("CUSTOMER_MATL_DESC");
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
                OnPropertyChanged("REFERENCE_NUMBER");
            }
        }

        string _CCYCLE_DATE = "";
        public string CCYCLE_DATE
        {
            get
            {
                return _CCYCLE_DATE;
            }
            set
            {
                _CCYCLE_DATE = value;
                OnPropertyChanged("CCYCLE_DATE");
            }
        }

        private string _ORDER_MEMO;

        public string ORDER_MEMO
        {
            get { return _ORDER_MEMO; }
            set { _ORDER_MEMO = value; }
        }

        private string _PN;

        public string DAY_TIME { get;set; }
        
        public string PN
        {
            get { return _PN; }
            set { _PN = value; }
        }



    }
}
