using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.EAP.CodeReader
{
    [SugarTable("TBL_SFC_WIP_WC_LOG")]
    public class TBL_SFC_WIP_WC_LOG : ModelBase
    {
        public string CSCAN_BARCODE { get; set; }
        public string CWC_NO { get; set; }
    }

    [SugarTable("TBL_SFC_PCB_BARCODE_PARAM")]
    public class TBL_SFC_PCB_BARCODE_PARAM : ModelBase
    {
        public string CSCAN_BARCODE { get; set; }
        public long? CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CBARCODE_PARAM { get; set; }
        public string CITEM_NO { get; set; }
        public int CQTY { get; set; }
        public int COK_QTY { get; set; } = 0;
        public int CNG_QTY { get; set; } = 0;
    }
    [SugarTable("TBL_SFC_PCB_PNL")]
    public class TBL_SFC_PCB_PNL : ModelBase
    {
        public long? CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CITEM_NO { get; set; }
        public string CGRADE { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public int CPRINT_QTY { get; set; }
        public string CIS_USED { get; set; } = "N";

        public long CITEM_ID { get; set; }

        public string CITEM_VERSION { get; set; }

        public long? CWORK_STATION_ID { get; set; }

        public string MachineName { get; set; }

        public string MESAGE { get; set; }

        public string CCLEAR_CODE { get; set; } = "";

        public int printType { get; set; }

        public string CUST_CODE { get; set; }
    }
    [SugarTable("TBL_SFC_PCB_PNL_LOG")]
    public class TBL_SFC_PCB_PNL_LOG : ModelBase
    {
        /// <summary>
        /// 读码地址
        /// </summary>
        public string CIP { get; set; }
        /// <summary>
        /// 读码信息
        /// </summary>
        public string CCONTENT { get; set; }
    }
    [SugarTable("TBL_SFC_PCB_BARCODE_MACHINE")]
    public class TBL_SFC_PCB_BARCODE_MACHINE : ModelBase
    {
        public long CWC_ID { get; set; }
        public string CMAP_MACHINE_IP { get; set; }
    }
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC : ModelBase
    {
        public string CWC_NO   { get; set; }
        public string CWC_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CMAP_MACHINE_IP { get; set; }
    }
    [SugarTable("TBL_EAP_CODE_READER")]
    public class TBL_EAP_CODE_READER : ModelBase
    {
        public string CGROUP_ID   { get; set; }
        public string CREADER_NO { get; set; } = "";
        public string CREADER_NAME { get; set; } = "";
        public string CREADER_DESC { get; set; }
        public string CIP { get; set; }
        public string CPORT { get; set; }
        public string CSTATUS { get; set; }
        public string CWC_ID { get; set; }
        public long? CVIEWER { get; set; }
        public string CPROCESS_ID { get; set; }
        public string CLOCATION { get; set; }
        public DateTime? CLAST_READ_DATETIME { get; set; }
        public string CLAST_CONTENT { get; set; }
        public string CLAST_CONTENT_RESULT { get; set; }
        public string CIS_ONLINE { get; }


        public string CPROCESS_NAME { get; set; }
        public string WORKSHOP_NAME { get; set; }
    }
    [SugarTable("TBL_BD_PROCESS")]
    public class TBL_BD_PROCESS : ModelBase 
    {
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
    }
    [SugarTable("TBL_BD_WC_PROCESS_LINK")]
    public class TBL_BD_WC_PROCESS_LINK : ModelBase 
    {
        public long? CWC_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
    }
}