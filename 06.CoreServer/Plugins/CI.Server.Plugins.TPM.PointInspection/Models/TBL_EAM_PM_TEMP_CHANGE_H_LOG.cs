using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_EAM_PM_TEMP_CHANGE_H_LOG")]
    public class TBL_EAM_PM_TEMP_CHANGE_H_LOG : ModelBase
    {
        public Int64 CAPPROVAL_ID
        {
            get; set;
        }
        public Int32 CAPPROVAL_STATUS
        {
            get; set;
        }
        public Int64 CTEMP_ID
        {
            get; set;
        }
        public String CTEMP_NO
        {
            get; set;
        }
        public String CTEMP_NAME
        {
            get; set;
        }
        public String CTEMP_DESC
        {
            get; set;
        }
        public DateTime CCHANGE_TIME
        {
            get; set;
        }
        public String CCHANGE_USER_NO
        {
            get; set;
        }
        public String CCHANGE_REMARK
        {
            get; set;
        }
        public DateTime CAUDIT_TIME
        {
            get; set;
        }
        public String CAUDIT_USER_NO
        {
            get; set;
        }
        public String CAUDIT_REMARK
        {
            get; set;
        }
        public Int32 CAUDIT_STATUS
        {
            get; set;
        }
        public string CTEMP_VERSION
        {
            get; set;
        }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCHANGE_USER_NAME
        {
            get; set;
        }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CAUDIT_USER_NAME
        {
            get; set;
        }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CAUDIT_STATUS_ZH
        {
            get; set;
        }
    }
}
