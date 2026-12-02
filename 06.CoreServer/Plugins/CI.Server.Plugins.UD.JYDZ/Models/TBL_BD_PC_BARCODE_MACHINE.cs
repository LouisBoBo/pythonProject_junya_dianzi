using CI.Server.Infrastructure;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_BD_PC_BARCODE_MACHINE")]
    public class TBL_BD_PC_BARCODE_MACHINE : ModelBase
    {
        public string CMACHINE_CODE { get; set; }
        public string CMACHINE_NAME { get; set; }
        public string CPROCESS_ID { get; set; }
        public long CWC_ID { get; set; }
        public long CWORKSTATION_ID { get; set; }
        public string CSERVER_IP { get; set; }
        public string CREMARK { get; set; }
        //惠州骏亚开始使用字段，此机器关联设备编码
        public string CASSOCIATED_MACHINE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWORKSTATION_NAME { get; set; }
    }
}
