using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DATA
    {
        [SugarColumn(ColumnName = "CID")]
        public long CID { get; set; }
        /// <summary>
        /// 服务器
        /// </summary>
        [SugarColumn(ColumnName = "CSERVER_ID")]
        public byte CSERVER_ID { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        [SugarColumn(ColumnName = "CDEVICE_ID")]
        public short CDEVICE_ID { get; set; }
        /// <summary>
        /// 测点ID
        /// </summary>
        [SugarColumn(ColumnName = "CTAG_ID")]
        public int CTAG_ID { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "CDATETIME_CREATED")]
        public DateTime CDATETIME_CREATED { get; set; }
        /// <summary>
        /// 服务器时间
        /// </summary>
        [SugarColumn(ColumnName = "CDT")]
        public DateTime CDT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [SugarColumn(ColumnName = "CVALUE_TYPE")]
        public byte CVALUE_TYPE { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        [SugarColumn(ColumnName = "CVALUE")]
        public float CVALUE { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CUNIT { get; set; }

    }
}
