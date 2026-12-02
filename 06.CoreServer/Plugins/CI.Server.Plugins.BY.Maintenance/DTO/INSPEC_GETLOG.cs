using CI.Server.Plugins.BY.Maintenance.Models;

namespace CI.Server.Plugins.BY.Maintenance.DTO
{
    public class INSPEC_GETLOG : TimeSpanBaseObj
    {
        public long? CAREA_CID { get; set; }

        private string _ProcessName = "";
        public string ProcessName
        {
            get
            {
                return _ProcessName;
            }
            set
            {
                if (_ProcessName != value)
                {
                    _ProcessName = value;
                }
            }
        }
        private string _WCName = "";
        public string WCName
        {
            get
            {
                return _WCName;
            }
            set
            {
                if (_WCName != value)
                {
                    _WCName = value;
                }
            }
        }
        private string _templateType = "";
        public string templateType
        {
            get
            {
                return _templateType;
            }
            set
            {
                if (_templateType != value)
                {
                    _templateType = value;
                }
            }
        }


        private string _CEMPOLYEE_NAME = "";
        public string CEMPOLYEE_NAME
        {
            get
            {
                return _CEMPOLYEE_NAME;
            }
            set
            {
                if (_CEMPOLYEE_NAME != value)
                {
                    _CEMPOLYEE_NAME = value;
                }
            }
        }

        //设备的父级，在现实中就是设备所在的车间
        private string _Parent_Wc_No = "";
        public string Parent_Wc_No
        {
            get
            {
                return _Parent_Wc_No;
            }
            set
            {
                if (_Parent_Wc_No != value)
                {
                    _Parent_Wc_No = value;
                }
            }
        }

        private Int32 _taskStatus = 0;
        public Int32 taskStatus
        {
            get
            {
                return _taskStatus;
            }
            set
            {
                if (_taskStatus != value)
                {
                    _taskStatus = value;
                }
            }
        }

        private string _result = "";
        public string result
        {
            get
            {
                return _result;
            }
            set
            {
                if (_result != value)
                {
                    _result = value;
                }
            }
        }
    }
}
