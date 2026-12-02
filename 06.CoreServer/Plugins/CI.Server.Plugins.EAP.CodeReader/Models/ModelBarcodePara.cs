using SqlSugar;
using CI.Server.Infrastructure;
using System;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.EAP.CodeReader.Models;

namespace CI.Server.Plugins.EAP.CodeReader
{

    public class ModelScanWip
    {
        public string CWC_NO { get; set; }
        public string CSCAN_BARCODE { get; set; }
    }
    public class ModelInnserCodes
    {
        public List<string> innerCodes = new List<string>();
        public string groupNo { get; set; }
        public string outterProject { get; set; }
        public string equipmentNo { get; set; }
        public string user { get; set; }
        public string materialcode { get; set; }
        public DateTime time { get; set; } = DateTime.Now;
    }

    public class ModelUserLogin
    {
        public string employeeNo { get; set; }
        public string password { get; set; }
        public string wc { get; set; }
        public string equipmentNo { get; set; }
    }
    public class ModelBarcodeInfo
    {
        public string Barcode { get; set; }
    }
    public class modelBarcode
    {
        public string Barcode { get; set; }
        public string ShowBarcode { get; set; }
    }
    public class TBL_SFC_PCB_XRAY_BINDING : ModelBase
    {
        public string CIN_BARCODE { get; set; }
        public string CIN_BARCODES { get; set; }
        public string COUT_BARCODE { get; set; }
    }
    public class TBL_SFC_PCB_INNER_BINDING : ModelBase
    {
        public string CIN_BARCODE { get; set; }
        public string CIN_BARCODES { get; set; }
        public string CPARENT_BARCODE { get; set; }
        public string COUT_BARCODE { get; set; }
    }

        public class ModelPrintResult
    {
        /// <summary>
        /// 码的类型：PNL码/SET码/PCS二维码/明码 ： PNL/SET/PCS/CODE
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 打印类型：二维码/明码：QRCode/PlainCode
        /// </summary>
        public string PrintType { get; set; }
        /// <summary>
        /// 面别BOT/TOP
        /// </summary>
        public string PnlFace { get; set; }
        /// <summary>
        /// PNL条码
        /// </summary>
        public string PBarcode { get; set; }
        /// <summary>
        /// 条码或者明码内容
        /// </summary>
        public string ScanBarcode { get; set; }
        /// <summary>
        /// 条码等级 A/B/C/D/E/F
        /// </summary>
        public string Grade { get; set; }
        /// <summary>
        /// 打码结果 成功：True, 失败:False
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 顺序号
        /// </summary>
        public int Seq { get; set; }
        /// <summary>
        /// 内容的Y坐标
        /// </summary>
        public double X { get; set; }
        /// <summary>
        /// 内容的X坐标
        /// </summary>
        public double Y { get; set; }
    }
    public class ModelPrintPara
    {
        /// <summary>
        /// XRAY机器使用的（是否必须读码）
        /// </summary>
        public string Mode { get; set; }
        /// <summary>
        /// 型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double CPLAN_QTY { get; set; }
        /// <summary>
        /// 板长
        /// </summary>
        public double CPNL_LEN { get; set; }
        /// <summary>
        /// 板宽
        /// </summary>
        public double CPNL_WIDTH { get; set; }
        /// <summary>
        /// 板厚
        /// </summary>
        public double? CPNL_HEIGHT { get; set; }
        /// <summary>
        /// 铜厚
        /// </summary>
        public double CCOPPER_HEIGHT { get; set; }
        /// <summary>
        /// X坐标
        /// </summary>
        public double X { get; set; }
        /// <summary>
        /// Y坐标
        /// </summary>
        public double Y { get; set; }
        /// <summary>
        /// X坐标（备用）
        /// </summary>
        public double X_B { get; set; }
        /// <summary>
        /// Y坐标（备用）
        /// </summary>
        public double Y_B { get; set; }
        /// <summary>
        /// 层别
        /// </summary>
        public double LAYER { get; set; }
        /// <summary>
        /// 码类型
        /// </summary>
        public string CCODE_TYPE { get; set; }
        /// <summary>
        /// 码尺寸
        /// </summary>
        public string CCODESIZE { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public string CCONTENT { get; set; }
        /// <summary>
        /// 明码尺寸
        /// </summary>
        public string CPLAIN_COE_SIZE { get; set; }
        /// <summary>
        /// 明码坐标X
        /// </summary>
        public double? CPLAIN_CODE_X { get; set; }
        /// <summary>
        /// 明码坐标Y
        /// </summary>
        public double? CPLAIN_CODE_Y { get; set; }
        /// <summary>
        /// 明码
        /// </summary>
        public string CPLAIN_CODE { get; set; }
        //public double CX { get; set; }
        //public double CY { get; set; }
        //public double CX_B { get; set; }
        //public double CY_B { get; set; }
        /// <summary>
        /// 是否读码失败报警(true:报警，false:不报警)
        /// </summary>
        public bool IS_NOREAD_ERROR { get; set; }
        /// <summary>
        /// ezd文件信息
        /// </summary>
        public List<SendRecipeFile_CAM_ReturnArgs>? EzdFileInfo { get; set; }
    }
     
    public class ModelBarcodePara
    {

        public string plant { get; set; }
        public string wc { get; set; }
        public string equipmentNo { get; set; }
        public string lotNo { get; set; }
    }


    public class ModelPnlBarcode
    {

        public string plant { get; set; }
        public string wc { get; set; }
        public string equipmentNo { get; set; }
        public string pnlNo { get; set; }
        /// <summary>
        /// 周期码
        /// </summary>
        public string dc { get; set; }
    }



    public class ModelSetPcsInfo
    {
        /// <summary>
        /// EZD文件名称
        /// </summary>
        public string EZDName { get; set; }
        /// <summary>
        ///EZD路径
        /// </summary>
        public string EZDPath { get; set; }
        /// <summary>
        /// CAM资料文件名称
        /// </summary>
        public string CAM { get; set; }
        /// <summary>
        /// CAM资料路径
        /// </summary>
        public string CAMPath { get; set; }
        /// <summary>
        /// 打码参数
        /// </summary>
        public string PARAMS { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string ItemName { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }
    }

    [Serializable]
    public class MultekSetPcsResult
    {
        public bool success { get; set; } = true;
        public int code { get; set; }
        public string msg { get; set; } = "";
        public ModelLaser data { get; set; }

    }
    public class ModelLaser
    {
        public string project { get; set; }
        public string lotNo { get; set; }
        public List<ModelSetPcsBarcode> codeList { get; set; } = new List<ModelSetPcsBarcode>();
    }

    public class ModelSetPcsBarcode
    {
        public string code { get; set; }
        public string plainCode { get; set; }
        public int codeType { get; set; }
    }



    public class MultekPnlBarcode
    {
        public string lotNo { get; set; }
        public List<string> pnlCodes { get; set; } = new List<string>();
        public double pnlQty { get; set; }
        public string startPNL { get; set; } = "";
        public string project { get; set; } = "";
        public string plant { get; set; }
        public string codeType { get; set; }
        public string codeSize { get; set; }
        public double position1X { get; set; }
        public double position1Y { get; set; }
        public double? position2X { get; set; }
        public double? position2Y { get; set; }
        public double pnlWidth { get; set; }
        public double pnlLength { get; set; }
        public double? thickness { get; set; }
        public double? l1 { get; set; }
        public double? w1 { get; set; }
        public double? l2 { get; set; }
        public double? w2 { get; set; }
        public DateTime? updateDate { get; set; }
        public double? cuPlainCodeX { get; set; }
        public double? cuPlainCodeY { get; set; }
        public string? cuPlainCodeSize { get; set; }
        public string? cuPnlSize { get; set; }
        /// <summary>
        /// 明码
        /// </summary>
        public string? plainCode { get; set; }

    }

    [Serializable]
    public class MultekAPIResult
    {
        public bool success { get; set; } = true;
        public int code { get; set; }
        public string msg { get; set; } = "";
        public MultekPnlBarcode data { get; set; }

    }


    public class ModeeXrayBarcode
    {
        public string LotNo { get; set; }
        public string IsCross { get; set; }
        public string IsComplement { get; set; }
        public string Barcode { get; set; }
        public string Barcodes { get; set; }
        public string MachineCode { get; set; }
    }
}
