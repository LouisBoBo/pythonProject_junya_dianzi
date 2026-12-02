using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 人员信息
    /// </summary>
    [SugarTable("VM_USER_INFO")]
    public class VM_USER_INFO
    {
	
        /// <summary>
        /// 人员id
        /// </summary>
        public long cid { get; set; }
    	
        /// <summary>
        /// 账号
        /// </summary>
        public string cuser_name { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string cdisplay_name { get; set; }

        

        /// <summary>
        /// 部门id
        /// </summary>
        public long corg_id { get; set; }
    	
        /// <summary>
        /// 部门编号
        /// </summary>
        public string corg_no { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string corg_name { get; set; }

    } 
}
