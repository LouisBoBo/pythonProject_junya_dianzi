
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_SFC_WIP_LOG")]
    public class TBL_SFC_WIP_LOG 
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "CID")]
        public long CID
        {
            get;
            set;
        }

        public string CUSER_CREATED
        {
            get;
            set;
        }

        public DateTime CDATETIME_CREATED
        {
            get;
            set;
        }

        public string CUSER_MODIFIED
        {
            get;
            set;
        }

        public DateTime CDATETIME_MODIFIED
        {
            get;
            set;
        }

        public string CSTATE
        {
            get;
            set;
        }

        public string CINSTANCE_ID
        {
            get;
            set;
        }

        public string CROWREMARK
        {
            get;
            set;
        }

        public string CENTERPRISE_CODE
        {
            get;
            set;
        }

        public string CORG_CODE
        {
            get;
            set;
        }
        public long CWIP_ID { get; set; }
        public string CWIP_NO { get; set; }
        public string CBARCODE_CATEGORY { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public long CORDER_ID { get; set; }
        public string CSCHEDULE_ID { get; set; }
        public long CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_SPEC { get; set; }
        public string CWC_ID { get; set; }
        public DateTime? CPRE_SCAN_DATETIME { get; set; }
        public int CPRE_PROCESS_SEQ { get; set; }
        public string CPRE_WORKSTATION_ID { get; set; }
        public string CPRE_PROCESS_ID { get; set; }
        public string CPRE_PROCESS_STATUS_ID { get; set; }
        public string CPRE_PROCESS_ACTION_ID { get; set; }
        public int CPROCESS_SEQ { get; set; }
        public long CWORKSTATION_ID { get; set; }
        public string CPROCESS_ID { get; set; }
        public string CPROCESS_STATUS_ID { get; set; }
        public string CPROCESS_ACTION_ID { get; set; }
        public string CNEXT_PROCESS_ID { get; set; }
        public DateTime? CDATETIME_END { get; set; }
        public double CQTY { get; set; }
        public double CSPARE_QTY { get; set; }
        public double CPART_NG_QTY
        {
            get;set;
        }
        public double CPRODUCT_NG_QTY
        {
            get;set;
        }
        public double CNG_QTY { get; set; }
        public string CSCAN_DATE { get; set; }
        public string CSCAN_TYPE { get; set; }
        public string CIS_COMPLETED { get; set; }
        public string CIS_SCRAP { get; set; }
        public string CIS_NG { get; set; }
        public string CHOST_NAME { get; set; }
        public string CREMARK { get; set; }

        public long CFROM_CID { set; get; }
    }
}
