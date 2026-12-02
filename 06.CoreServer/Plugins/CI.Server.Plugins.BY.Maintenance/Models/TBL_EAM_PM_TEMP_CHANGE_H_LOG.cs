using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_TEMP_CHANGE_H_LOG")]
    public class TBL_EAM_PM_TEMP_CHANGE_H_LOG : ModelBase
    {
        public long CAPPROVAL_ID
        {
            get; set;
        }
        public int CAPPROVAL_STATUS
        {
            get; set;
        }
        public long CTEMP_ID
        {
            get; set;
        }
        public string CTEMP_NO
        {
            get; set;
        }
        public string CTEMP_NAME
        {
            get; set;
        }
        public string CTEMP_DESC
        {
            get; set;
        }
        public DateTime CCHANGE_TIME
        {
            get; set;
        }
        public string CCHANGE_USER_NO
        {
            get; set;
        }
        public string CCHANGE_REMARK
        {
            get; set;
        }
        public DateTime CAUDIT_TIME
        {
            get; set;
        }
        public string CAUDIT_USER_NO
        {
            get; set;
        }
        public string CAUDIT_REMARK
        {
            get; set;
        }
        public int CAUDIT_STATUS
        {
            get; set;
        }
        public string CTEMP_VERSION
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
        [SugarColumn(IsIgnore = true)]
        public string CAUDIT_STATUS_ZH
        {
            get; set;
        }
    }
}
