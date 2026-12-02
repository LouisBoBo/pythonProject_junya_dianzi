namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class VerifyOperator1_Args
    {
        /// <summary>
        /// 账号
        /// </summary>
        public string EmployeeNo { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// ⼯序，各分⼚固定值，B1：PBC1,B3:PBC1
        /// </summary>
        public string WC { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EquipmentNo { get; set; }
    }
    public class VerifyOperator1_ReturnArgs
    {
        /// <summary>
        /// 权限(管理员：1，普通用户：0)
        /// </summary>
        public Enum_Certify certify { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string name { get; set; }
    }

    public enum Enum_Certify
    {
        /// <summary>
        /// 管理员
        /// </summary>
        admin=1,
        /// <summary>
        /// 普通用户
        /// </summary>
        user=0
    }
}
