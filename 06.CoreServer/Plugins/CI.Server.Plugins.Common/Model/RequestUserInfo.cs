using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Model
{
    public class RequestUserInfo
    {
        /// <summary>
        /// CID
        /// </summary>
        public long? CID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 账号|名称
        /// </summary>
        public string View { get { return $"{Code}|{Name}"; } }
        /// <summary>
        /// 企业ID
        /// </summary>
        public long EnterpriseId { get; set; }
        /// <summary>
        /// 组织ID
        /// </summary>
        public long OrgId { get; set; }
    }
}
