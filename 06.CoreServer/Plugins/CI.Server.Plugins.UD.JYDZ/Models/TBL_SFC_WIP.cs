
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CI.Server.Infrastructure;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_SFC_WIP")]
    public class TBL_SFC_WIP : ModelBase
    {
        
        public string CIS_COMPLETED { get; set; }
        public string CIS_HOLD { get; set; }
        public string CQC_RESULT { get; set; }
        public int CQC_NUM { get; set; }
        public int CNG_NUM { get; set; }
        public string CEND_TIME { get; set; }
        public string CSTART_TIME { get; set; }
        public double CNG_QTY { get; set; }
        public double CSPARE_QTY { get; set; }
        public double CQTY { get; set; }
        public string CNEXT_PROCESS_ID { get; set; }
        public string CTYPE { get; set; }
        public long CPROCESS_ACTION_ID { get; set; }
        public string CPROCESS_STATUS_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public string CIS_SCRAP { get; set; }
        public long CWORKSTATION_ID { get; set; }
        public string CPRE_PROCESS_ACTION_ID { get; set; }
        public string CPRE_PROCESS_STATUS_ID { get; set; }
        public string CPRE_PROCESS_ID { get; set; }
        public int CPRE_PROCESS_SEQ { get; set; }
        public string CPRE_WORKSTATION_ID { get; set; }
        public string CWC_ID { get; set; }
        public long? CITEM_ID { get; set; }
        public string CSCHEDULE_ID { get; set; }
        public long? CORDER_ID { get; set; }
        public int CSTATUS { get; set; }
        public string CWIP_PATH { get; set; }
        public string CPARENT_ID { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public string CWIP_NO { get; set; }
        public int CPROCESS_SEQ { get; set; }
        public string CREMARK { get; set; }
        public string CIS_PRINT { get; set; } = "N";

        public string CGRADE { get; set; }
    }
}
