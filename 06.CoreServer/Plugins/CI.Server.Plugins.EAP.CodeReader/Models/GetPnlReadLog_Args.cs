using System.Data;

namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetPnlReadLog_Args
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 设备名
        /// </summary>
        public string MachineNo { get; set; }
    }
    public class GetPnlReadLog_ReturnArgs
    {
        /// <summary>
        /// 统计信息
        /// </summary>
        public object CountInfo { get; set; }
        /// <summary>
        /// 详细信息
        /// </summary>
        public object DtlInfo { get; set; }
        
        public class GetPnlReadLog_ReturnArgs_CountInfo 
        {
            public string CORDER_NO { get; set; }
            public string CITEM_NO { get; set; }
            public int PNL_COUNT { get; set; }
            public int READ_COUNT { get; set; }
        }
        public class GetPnlReadLog_ReturnArgs_DtlInfo
        {
            public string CORDER_NO { get; set; }
            public string CITEM_NO { get; set; }
            public string CSCAN_BARCODE { get; set; }
            public string CCONTENT { get; set; }
            public DateTime CREAD_TIME { get; set; }
            public string CIP { get; set; }
            public string CREADER_NAME { get; set; }
        }
    }
}
