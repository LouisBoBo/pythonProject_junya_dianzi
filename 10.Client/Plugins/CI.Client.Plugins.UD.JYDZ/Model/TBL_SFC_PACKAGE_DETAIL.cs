using CI.Client.Common.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{

    public class TBL_SFC_PACKAGE_DETAIL : ModelBase
    {

        string _CPKG_ID = "";
        public string CPKG_ID
        {
            get
            {
                return _CPKG_ID;
            }
            set
            {
                _CPKG_ID = value;
                OnPropertyChanged("CPKG_ID");
            }
        }

        string _CWIP_ID = "";
        public string CWIP_ID
        {
            get
            {
                return _CWIP_ID;
            }
            set
            {
                _CWIP_ID = value;
                OnPropertyChanged("CWIP_ID");
            }
        }

        int _CFAIL_QTY = 0;
        public int CFAIL_QTY
        {
            get
            {
                return _CFAIL_QTY;
            }
            set
            {
                _CFAIL_QTY = value;
                OnPropertyChanged("CFAIL_QTY");
            }
        }

        string _CCYCLE = "";
        public string CCYCLE
        {
            get
            {
                return _CCYCLE;
            }
            set
            {
                _CCYCLE = value;
                OnPropertyChanged("CCYCLE");
            }
        }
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
                OnPropertyChanged("CSEQ");
            }
        }
        double _CQTY = 0;
        public double CQTY
        {
            get
            {
                return _CQTY;
            }
            set
            {
                _CQTY = value;
                OnPropertyChanged("CQTY");
            }
        }
        string _CITEM_NAME_VERSION = "";
        public string CITEM_NAME_VERSION
        {
            get
            {
                return _CITEM_NAME_VERSION;
            }
            set
            {
                _CITEM_NAME_VERSION = value;
                OnPropertyChanged("CITEM_NAME_VERSION");
            }
        }
    }
}