using CI.Server.Infrastructure;
using SqlSugar;
using System.ComponentModel.DataAnnotations;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 设备维修主表  //备注：迁移过来发现命名已被占用，故重新建类  时间：2024-8-9
    /// </summary>
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC_D : ModelBase
    {
        public String CWC_NO { get; set; }
        public String CWC_NAME { get; set; }
        public String CWC_DESC { get; set; }
        public long? CPROCESS_ID { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        public long? CPARENT_WC_ID { get; set; }
        public long? CWC_TYPE { get; set; }
        public string CSOURCE_ID { get; set; }
        public long? CMAP_ID { get; set; }
        public int CSEQ { get; set; }
        public string CWC_PATH { get; set; }
        public string CIS_SCHEDULE { get; set; }
        public long? CPARENT { get; set; }
        public string CPATH { get; set; }
    }


}
