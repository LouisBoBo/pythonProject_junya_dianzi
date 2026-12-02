using CI.Client.Common.Model;
using System;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    
    public class TBL_SFC_PACKAGE_SET : ModelBase
    {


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

        private string _CLOT_ID;

        public string CLOT_ID
        {
            get { return _CLOT_ID; }
            set { _CLOT_ID = value; OnPropertyChanged("CLOT_ID"); }
        }


        private string _ITEM_VERSION;

        public string CITEM_VERSION
        {
            get { return _ITEM_VERSION; }
            set { _ITEM_VERSION = value; OnPropertyChanged("CITEM_VERSION"); }
        }
        public string CFULL_ITEM
        {
            get { return $"{CITEM_NO}{CITEM_VERSION}"; }
           
        }

        private string _CCYCLE_CODE;

        public string CCYCLE_CODE
        {
            get { return _CCYCLE_CODE; }
            set { _CCYCLE_CODE = value; OnPropertyChanged("CCYCLE_CODE"); }
        }

        private string _CCLEAR_CODE;

        public string CCLEAR_CODE
        {
            get { return _CCLEAR_CODE; }
            set { _CCLEAR_CODE = value; OnPropertyChanged("CCLEAR_CODE"); }
        }


        private string _CTYPE;

        public string CTYPE
        {
            get { return _CTYPE; }
            set { _CTYPE= value; OnPropertyChanged("CTYPE"); }
        }

        private string _CBARCODE;

        public string CBARCODE
        {
            get { return _CBARCODE; }
            set { _CBARCODE = value; OnPropertyChanged("CBARCODE"); }
        }

        private long _CPKG_ID;

        public long CPKG_ID
        {
            get { return _CPKG_ID; }
            set { _CPKG_ID = value; OnPropertyChanged("CPKG_ID"); }
        }


        private string _CCUST_CODE;

        public string CCUST_CODE
        {
            get { return _CCUST_CODE; }
            set { _CCUST_CODE = value; OnPropertyChanged("CCUST_CODE"); }
        }
    }
}