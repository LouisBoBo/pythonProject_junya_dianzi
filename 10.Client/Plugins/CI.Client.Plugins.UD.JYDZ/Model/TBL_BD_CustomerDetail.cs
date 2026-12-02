using CI.Client.Common.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    public class TBL_BD_CustomerDetail : ModelBase
    {

        //客户PO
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

        //本厂型号
        string _CUSTOMER_PARTCP = "";
        public string CUSTOMER_PARTCP
        {
            get
            {
                return _CUSTOMER_PARTCP;
            }
            set
            {
                _CUSTOMER_PARTCP = value;
                OnPropertyChanged("CUSTOMER_PARTCP");
            }
        }

        //客户型号
        string _CUSTOMER_PART = "";
        public string CUSTOMER_PART
        {
            get
            {
                return _CUSTOMER_PART;
            }
            set
            {
                _CUSTOMER_PART = value;
                OnPropertyChanged("CUSTOMER_PART");
            }
        }

        //客户物料
        string _CUSTOMER_DESC = "";
        public string CUSTOMER_DESC
        {
            get
            {
                return _CUSTOMER_DESC;
            }
            set
            {
                _CUSTOMER_DESC = value;
                OnPropertyChanged("CUSTOMER_DESC");
            }
        }




    }
}
