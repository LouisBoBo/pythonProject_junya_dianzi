using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_NP_TEMPLATE_CHANGE")]
    public class TBL_NP_TEMPLATE_CHANGE : ModelBase
    {
        public long CTEMPLATE_TYPE_ID { get; set; }
        public long CGROUP_ID { get; set; }
        public string CTEMPLATE_CODE { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public string CTEMPLATE_DESC { get; set; }
        public double CTEMPLATE_VERSION { get; set; }
        public string CIS_NEW { get; set; }
        public DateTime CCHANGE_TIME { get; set; }
        public string CCHANGE_USER_ID { get; set; }
        public string CCHANGE_REMARK { get; set; }
        public long? CAPPROVAL_ID { get; set; }
        public DateTime? CAUDIT_TIME { get; set; }
        public string CAUDIT_USER_ID { get; set; }
        public string CAUDIT_REMARK { get; set; }
        public int CAUDIT_STATUS { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public string CDEPARTMENT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_TYPE_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CCHANGE_USER_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CAUDIT_USER_NAME
        {
            get; set;
        }
        private string _CAUDIT_STATUS_NAME = null;
        [SugarColumn(IsIgnore = true)]
        public string CAUDIT_STATUS_NAME
        {
            get {
                switch (CAUDIT_STATUS)
                {
                    case 0:
                        _CAUDIT_STATUS_NAME = "待提交";
                        break;
                    case 1:
                        _CAUDIT_STATUS_NAME = "待审核";
                        break;
                    case 2:
                        _CAUDIT_STATUS_NAME = "已审核";
                        break;
                    case 3:
                        _CAUDIT_STATUS_NAME = "已驳回";
                        break;
                }
                return _CAUDIT_STATUS_NAME;
            }
            set
            {
                if (_CAUDIT_STATUS_NAME != value)
                {
                    _CAUDIT_STATUS_NAME = value;
                }
            }
        }
        /// <summary>
        /// 文件管控编号
        /// </summary>
        public string CTEMP_CONTROL_CODE { get; set; }
    }
}