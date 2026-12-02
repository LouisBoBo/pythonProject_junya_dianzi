using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_BD_PERSON
    /// </summary>
    [SugarTable("TBL_BD_PERSON")]
    public class TBL_BD_PERSON : ModelBase
    {
	
        /// <summary>
        /// 人员编号
        /// </summary>
        public string? CPERSON_NO { get; set; }
    	
        /// <summary>
        /// 人员名称
        /// </summary>
        public string? CPERSON_NAME { get; set; }
    	
        /// <summary>
        /// 性别
        /// </summary>
        public string? CSEX { get; set; }
    	
        /// <summary>
        /// 籍贯
        /// </summary>
        public string? CBIRTHPLACE { get; set; }
    	
        /// <summary>
        /// 出生日期
        /// </summary>
        public DateTime? CBIRTHDAY { get; set; }
    	
        /// <summary>
        /// 学历
        /// </summary>
        public string? CEDUCATION { get; set; }
    	
        /// <summary>
        /// 入职日期
        /// </summary>
        public DateTime? CENTRY_DATE { get; set; }
    	
        /// <summary>
        /// 所属部门ID
        /// </summary>
        public long? CDEPT_ID { get; set; }
    	
        /// <summary>
        /// 上级主管ID
        /// </summary>
        public long? CSUPERVISOR_ID { get; set; }
    	
        /// <summary>
        /// 是否已离职
        /// </summary>
        public string? CIS_LEAVE { get; set; }
    	
        /// <summary>
        /// 手机
        /// </summary>
        public string? CMOBILE { get; set; }
    	
        /// <summary>
        /// 邮箱
        /// </summary>
        public string? CMAIL { get; set; }
    	
        /// <summary>
        /// 紧急联系人
        /// </summary>
        public string? CEMERGENCY_CONTACT { get; set; }
    	
        /// <summary>
        /// 紧急联系人电话
        /// </summary>
        public string? CEMERGENCY_CONTACT_TEL { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public DateTime? CLEAVE_DATE { get; set; }

        [SugarColumn(IsIgnore = true)]
        public long CSHIFT_GROUP_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDEPT_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSUPERVISOR_NAME { get; set; }

    } 
}
