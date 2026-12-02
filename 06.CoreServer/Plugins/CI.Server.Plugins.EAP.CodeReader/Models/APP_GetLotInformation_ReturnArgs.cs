namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class APP_GetLotInformation_Args 
    {
        public string LotName { get; set; }
        public bool IsAutoPick { get; set; } = false;
    }
    public class APP_GetLotInformation_ReturnArgs
    {
        /// <summary>
        /// 0成功，1失败
        /// </summary>
        public string ReturnCode { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        public string ReturnMsg { get; set; }
        public string LotName { get; set; }
        //public int Qty { get; set; }
        //public int Qty2 { get; set; }
        //public string Product { get; set; }
        //public object ptMarking_Code { get; set; }
        //public string Workflow { get; set; }
        /// <summary>
        /// 当前工序
        /// </summary>
        public string Spec { get; set; }
        /// <summary>
        /// 下一工序
        /// </summary>
        public string NextSpec { get; set; }
        //public string WorkCenter { get; set; }
        //public int TrackStatus { get; set; }
        //public string HoldStatus { get; set; }
        //public bool IsSplitBin { get; set; }
        //public bool IsChangeQty { get; set; }
        //public bool IsNeedLocation { get; set; }
        //public string Location { get; set; }
        //public string Position { get; set; }
        //public bool IsNeedWIPData { get; set; }
        //public object ptPackageTypeName { get; set; }
        //public object ptLevel { get; set; }
        //public object[] CarrierList { get; set; }
        //public bool IsNeedCarrierValidate { get; set; }
        //public string CuDateCodeSpec { get; set; }
        //public string CuDateCodeFormat { get; set; }
        //public string CuDateCode { get; set; }
        //public string ProductType { get; set; }
        //public string ProductTypeDesc { get; set; }
    }
}
 
