using System;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
	internal static class Services
	{
        public const string GetAll = "/api/SFC/DataCollection/getall?condition={0}&start={1}&length={2}";
        public const string Add = "/api/SFC/DataCollection/Add";
        public const string Update = "/api/SFC/DataCollection/Update";
        public const string Delete = "/api/SFC/DataCollection/Delete";
	    public const string GetNewModelSimple = "/api/SFC/DataCollection/GetNewModel";
        public const string CheckBarCode = "/api/UD/FP/Package/CheckBarCode?oldBarcode={0}&newBarcode={1}";
        public const string SavePackage = "/api/UD/FP/Package/SavePackage";
        public const string RemoveBarCode = "/api/UD/FP/Package/RemoveBarCode?barcode={0}";
        public const string Devanning = "/api/UD/FP/Package/Devanning?barcode={0}";
        public const string GetAllTagData = "/api/BD/Template/GetAllTagData?templateId={0}&barcode={1}&cset_weight={2}&cbox_qty={3}&cset_y_qty={4}&customerbatch={5}&minboxqty={6}";
        public const string GetSeqNo = "/api/BD/Template/GetSeqNo?week={0}&type={1}";
        public const string SaveBox = "/api/UD/FP/Package/SaveBox";
        public const string StorageCheckBarCode = "/api/UD/FP/Package/StorageCheckBarCode?oldBarcode={0}&newBarcode={1}";
        public const string StorageSavePackage = "/api/UD/FP/Package/StorageSavePackage";
        public const string CheckLotNo = "/api/UD/FP/Package/CheckLotNo?lotNo={0}";
        public const string PrintBox = "/api/UD/FP/Package/PrintBox";
        public const string OuterBoxCheckBarCode = "/api/UD/FP/Package/OuterBoxCheckBarCode?oldBarcode={0}&newBarcode={1}";
        public const string PrintOuterBox = "/api/UD/FP/Package/PrintOuterBox";
        public const string InventoryPackByItem = "/api/UD/FP/Package/InventoryPackByItem?itemId={0}";
        public const string InventoryPackSave = "/api/UD/FP/Package/InventoryPackSave";
        public const string ShipmentPackSave = "/api/UD/FP/Package/ShipmentPackSave";
        public const string GetTempBoxByLotNo = "/api/UD/FP/Package/GetTempBoxByLotNo?lotNo={0}";
        public const string SaveTempBox = "/api/UD/FP/Package/SaveTempBox";
        public const string SaveTempBoxSet = "/api/UD/FP/Package/SaveTempBoxSet";
        public const string CheckSet = "/api/UD/FP/Package/CheckSet?lotNo={0}&setNo={1}";
        public const string OfflinePackByItem = "/api/UD/FP/Package/OfflinePackByItem?itemId={0}";
        public const string OfflinePackByItemCust = "/api/UD/FP/Package/OfflinePackByItemCust?itemId={0}&customerCode={1}";
        public const string OfflinePackSave = "/api/UD/FP/Package/OfflinePackSave";
        public const string ScanInPkgBarcode = "/api/Package/Package/ScanInPkgBarcode";
        public const string ScanSetBarcode = "/api/Package/Package/ScanSetBarcode";
        public const string SaveScanInPkgBarcode = "/api/Package/Package/Save396OutPackage";//内包合箱打印
        public const string GetOuterOrInnerPacketList_WPF = "/api/Package/Report/GetOuterOrInnerPacketList_WPF";//根据条码获取内包或外箱打印数据

        public const string PrintOuterBoxFP = "/api/UD/FP/Package/PrintOuterBoxFP";
        public const string GetCustomerByItem = "/api/UD/FP/Package/GetCustomerByItem?itemId={0}";
        public const string SaveBoxPackBarcode = "/api/UD/FP/Package/SaveBoxPackBarcode?barcode={0}";
        public const string FailTagPackSave = "/api/UD/FP/Package/FailTagPackSave";
        public const string OfflinePackOtherSave = "/api/UD/FP/Package/OfflinePackOtherSave";
        public const string OuterBoxCodeSave = "/api/UD/FP/Package/OuterBoxCodeSave";
        public const string GetCustomerAll = "/api/UD/FP/Package/GetCustomerAll?citem_no={0}";
        public const string GetCustomerPo = "/api/UD/FP/Package/GetCustomerPo";
        //public const string GetCustomerPo = "/api/UD/FP/Package/GetCustomerPo?customid={0}&customPart={1}&custompo={2}&type={3}";

        public const string CheckIn = "/api/SYS/User/uservalidate";
    }
}
