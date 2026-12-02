using CI.Server.Plugins.BY.Maintenance.Models;

namespace CI.Server.Plugins.BY.Maintenance.DTO
{
    public class InspectionDatasFilter : TimeSpanBaseObj
    {
        private string _EqmNo = "";
        public string EqmNo
        {
            get { return _EqmNo; }
            set { if (_EqmNo != value) { _EqmNo = value; } }
        }
        private string _TemNo = "";
        public string TemNo
        {
            get { return _TemNo; }
            set { if (_TemNo != value) { _TemNo = value; } }
        }

        private string _CSHIFT_NO = "C";
        public string CSHIFT_NO
        {
            get { return _CSHIFT_NO; }
            set { if (_CSHIFT_NO != value) { _CSHIFT_NO = value; } }
        }
    }
}
