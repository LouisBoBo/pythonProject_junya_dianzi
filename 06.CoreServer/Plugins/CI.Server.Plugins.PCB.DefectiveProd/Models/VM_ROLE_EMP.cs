using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// 人员角色
    /// </summary>
    [SugarTable("VM_ROLE_EMP")]
    public class VM_ROLE_EMP 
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
        /// 角色名称
        /// </summary>
        public string crole_name { get; set; } = "";

        /// <summary>
        /// 角色编号
        /// </summary>
        public string crole_code { get; set; }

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
