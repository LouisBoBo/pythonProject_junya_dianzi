namespace CI.Server.Plugins.BY.Maintenance.DTO
{
    public class InspectionDetailDatasFilter
    {
        private int _statementType = 0;
        public int statementType
        {
            get { return _statementType; }
            set { if (_statementType != value) { _statementType = value; } }
        }

        private string _wcNo = "";
        public string wcNo
        {
            get { return _wcNo; }
            set { if (_wcNo != value) { _wcNo = value; } }
        }

        //private DateTime? _time = null;
        //public DateTime? time
        //{
        //    get { return _time; }
        //    set { if (_time != value) { _time = value; } }
        //}

        private DateTime? __startTime = null;
        public DateTime? startTime
        {
            get { return __startTime; }
            set { if (__startTime != value) { __startTime = value; } }
        }
        private DateTime? __endTime = null;
        public DateTime? endTime
        {
            get { return __endTime; }
            set { if (__endTime != value) { __endTime = value; } }
        }

        private int _classes = 1;
        public int classes
        {
            get { return _classes; }
            set { if (_classes != value) { _classes = value; } }
        }

        private int[] _state = new int[] { };
        public int[] state
        {
            get { return _state; }
            set { if (_state != value) { _state = value; } }
        }

        private int _isProduceConfirm = 1;
        public int isProduceConfirm
        {
            get { return _isProduceConfirm; }
            set { if (_isProduceConfirm != value) { _isProduceConfirm = value; } }
        }

        private int _isQualityConfirm = 1;
        public int isQualityConfirm
        {
            get { return _isQualityConfirm; }
            set { if (_isQualityConfirm != value) { _isQualityConfirm = value; } }
        }

        public int? IsGyConfirm { get; set; }
    }
}
