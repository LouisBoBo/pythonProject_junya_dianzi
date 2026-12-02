using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 设备保养-预防措施-明细
    /// </summary>
    [SugarTable("TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL")]
    public class TBL_EAM_EM_MAINTENANCE_PRECAUTION_DTL : ModelBase
    {
        /// <summary>
        /// 设备保养-预防措施-ID
        /// </summary>
        public long CMAIN_ID { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string? CDISPLAY_NAME { get; set; }

        /// <summary>
        /// 类型名称
        /// </summary>
        public string? CTYPE_NAME { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        public int CMONTH { get; set; }

        /// <summary>
        /// 年
        /// </summary>
        public int CYEAR { get; set; }

        /// <summary>
        /// 是否上传文件
        /// </summary>
        public bool IS_UPLOAD_FILE { get; set; }


        /// <summary>
        /// 附件列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<string> CPATH_LIST { get; set; }


        /// <summary>
        /// 审批状态
        /// </summary>
        public int CAPPROVE_STATUS { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string? CAPPROVE_STATUS_NAME
        {
            get
            {
                var name = "";
                if (CAPPROVE_STATUS == 0)
                {
                    name = "未审批";
                }
                else if (CAPPROVE_STATUS == 1)
                {
                    name = "审批通过";
                }
                else if (CAPPROVE_STATUS == -1)
                {
                    name = "审批不通过";
                }
                return name;
            }
        }

        /// <summary>
        /// 审批时间
        /// </summary>
        public DateTime? CAPPROVE_TIME { get; set; }

        /// <summary>
        /// 审批备注
        /// </summary>
        public string CAPPROVE_REMARK { get; set; }

        /// <summary>
        /// 审批人用户名
        /// </summary>
        public string CAPPROVE_USER_NAME { get; set; }

        /// <summary>
        /// 审批人显示名称
        /// </summary>
        public string CAPPROVE_USER_DISPLAY_NAME { get; set; }
    }
}
