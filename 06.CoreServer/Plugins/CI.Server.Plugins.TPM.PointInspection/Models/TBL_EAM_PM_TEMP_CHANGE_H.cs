using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    /// <summary>
    /// 模板变更记录表
    /// </summary>
    [SugarTable("TBL_EAM_PM_TEMP_CHANGE_H")]
    public class TBL_EAM_PM_TEMP_CHANGE_H : ModelBase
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

        /// <summary>
        /// 品质确认 1：需要 0：不需要
        /// </summary>
        public int CNEED_PZ_CONFIRM { get; set; }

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


        [SqlSugar.SugarColumn(IsIgnore = true)]
        public bool CRST
        {
            get; set;
        }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CRST_ZH
        {
            get; set;
        }
        /// <summary>
        /// 0设备点检，1生产部点检，默认0
        /// </summary>
        public int CTYPE { get; set; }
        /// <summary>
        /// 模板类型
        /// </summary>
        public string CTEMPLATE_TYPE
        {
            get; set;
        }
        /// <summary>
        /// 工艺确认 0：不需要，1：需要，默认0
        /// </summary>
        public int CNEED_GY_CONFIRM { get; set; } = 0;
        /// <summary>
        /// 保养表： 0：不是，1：是，默认0
        /// </summary>
        public int CNEED_MAINTENANCE { get; set; } = 0;
    }
}
