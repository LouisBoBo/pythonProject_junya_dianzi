using CI.Client.Common.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    public class TBL_BD_ITEM_EXTEND_All : ModelBase
    {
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
