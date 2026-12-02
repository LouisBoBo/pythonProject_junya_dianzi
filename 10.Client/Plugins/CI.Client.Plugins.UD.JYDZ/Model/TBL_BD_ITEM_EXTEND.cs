using CI.Client.Common.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package.Package
{
    public class TBL_BD_ITEM_EXTEND : ModelBase
    {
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

        string _CUSTOMER_CODE = "";
        public string CUSTOMER_CODE
        {
            get
            {
                return _CUSTOMER_CODE;
            }
            set
            {
                _CUSTOMER_CODE = value;
                OnPropertyChanged("CUSTOMER_CODE");
            }
        }

        string _CUSTOMER_ABBR = "";
        public string CUSTOMER_ABBR
        {
            get
            {
                return _CUSTOMER_ABBR;
            }
            set
            {
                _CUSTOMER_ABBR = value;
                OnPropertyChanged("CUSTOMER_ABBR");
            }
        }

    }
}
