using CI.Client.Common.Model;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    public class TBL_BD_TAG : ModelBase
    {
        string _CTAG_NO = "";
        public string CTAG_NO
        {
            get
            {
                return _CTAG_NO;
            }
            set
            {
                _CTAG_NO = value;
                OnPropertyChanged("CTAG_NO");
            }
        }

        string _CTAG_NAME = "";
        public string CTAG_NAME
        {
            get
            {
                return _CTAG_NAME;
            }
            set
            {
                _CTAG_NAME = value;
                OnPropertyChanged("CTAG_NAME");
            }
        }

        string _CTAG_DESC = "";
        public string CTAG_DESC
        {
            get
            {
                return _CTAG_DESC;
            }
            set
            {
                _CTAG_DESC = value;
                OnPropertyChanged("CTAG_DESC");
            }
        }

        string _CTAG_VALUE = "";
        public string CTAG_VALUE
        {
            get
            {
                return _CTAG_VALUE;
            }
            set
            {
                _CTAG_VALUE = value;
                OnPropertyChanged("CTAG_VALUE");
            }
        }

        string _CTAG_GROUP_ID = "";
        public string CTAG_GROUP_ID
        {
            get
            {
                return _CTAG_GROUP_ID;
            }
            set
            {
                _CTAG_GROUP_ID = value;
                OnPropertyChanged("CTAG_GROUP_ID");
            }
        }

        string _CTAG_TYPE = "";
        public string CTAG_TYPE
        {
            get
            {
                return _CTAG_TYPE;
            }
            set
            {
                _CTAG_TYPE = value;
                OnPropertyChanged("CTAG_TYPE");
            }
        }

        string _CREMARK = "";
        public string CREMARK
        {
            get
            {
                return _CREMARK;
            }
            set
            {
                _CREMARK = value;
                OnPropertyChanged("CREMARK");
            }
        }
        string _CDIC_NAME = "";
        public string CDIC_NAME
        {
            get
            {
                return _CDIC_NAME;
            }
            set
            {
                _CDIC_NAME = value;
                OnPropertyChanged("CDIC_NAME");
            }
        }
        string _CTAG_GROUP_NAME = "";
        public string CTAG_GROUP_NAME
        {
            get
            {
                return _CTAG_GROUP_NAME;
            }
            set
            {
                _CTAG_GROUP_NAME = value;
                OnPropertyChanged("CTAG_GROUP_NAME");
            }
        }
        string _CTEMPLATE_PATH = "";
        public string CTEMPLATE_PATH
        {
            get
            {
                return _CTEMPLATE_PATH;
            }
            set
            {
                _CTEMPLATE_PATH = value;
                OnPropertyChanged("CTEMPLATE_PATH");
            }
        }
        string _CTAG_DATA = "";
        public string CTAG_DATA
        {
            get
            {
                return _CTAG_DATA;
            }
            set
            {
                _CTAG_DATA = value;
                OnPropertyChanged("CTAG_DATA");
            }
        }
    }
}
