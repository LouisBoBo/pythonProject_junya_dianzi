using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 保养表文件映射表
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_INSPECTION_FILE_MAP")]
    public class TBL_EAM_EM_BY_INSPECTION_FILE_MAP : ModelBase
    {

        /// <summary>
        /// 设备点检记录主表的ID
        /// </summary>
        public long CHID { get; set; }

        /// <summary>
        /// 设备点检记录子表的ID
        /// </summary>
        public long CDID { get; set; }

        /// <summary>
        /// 文件ID
        /// </summary>
        public long CFILE_ID { get; set; }

        /// <summary>
        /// 文件MD5
        /// </summary>
        public string CMD5 { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string CFILE_NAME { get; set; }

        /// <summary>
        /// 文件后缀
        /// </summary>
        public string CFILE_SUFF { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string CFILE_URL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public byte[] CFILE_BODY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CFILE_BASE64 { get; set; }


    }
}
