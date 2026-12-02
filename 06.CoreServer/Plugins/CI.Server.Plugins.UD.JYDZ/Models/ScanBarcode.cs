
using SqlSugar;
using System.Collections.Generic;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 内层回传类
    /// </summary>
        public class PrintResult 
        {
            public string BarCode { get; set; }
            public string ClearCode { get; set; }
        public string Result { get; set; }

        public string Grade { get; set; }
    }



    /// <summary>
    /// 内层条码下发
    /// </summary>
    public class PNLBarCode
    {
        public string BarCode { get; set; }
        public string ClearCode { get; set; }
        //public double PanelWidth { get; set; }
        //public double PanelThickness { get; set; }
        //public double PanelThicknessCopper { get; set; }
        //public string CodeSize { get; set; }
        //public double QRCodeAxisX { get; set; }
        //public double QRCodeAxisY { get; set; }
    }
    /// <summary>
    /// 内层打码参数获取
    /// </summary>
    public class PNLProduct
    {
        public string LotNO { get; set; }
        public double ItemNO { get; set; }
        public double BatchPanelCount { get; set; }
        public double PanelWidth { get; set; }
        public double PanelThickness { get; set; }
        public double PanelThicknessCopper { get; set; }
        public string CodeSize { get; set; }
        public double QRCodeAxisX { get; set; }
        public double QRCodeAxisY { get; set; }
    }


    /// <summary>
    /// 内外层转码回传类
    /// </summary>
    public class SBJGMINFO
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string GDH { get; set; }  
        /// <summary>
        /// 设备编号
        /// </summary>
        public string SBBH { get; set; } 
        /// <summary>
        /// 当前操作的用户名
        /// </summary>
        public string CZYH { get; set; } //
        /// <summary>
        /// 时间戳
        /// </summary>
        public string SJC { get; set; }  //
        /// <summary>
        /// 内码或对应码
        /// </summary>
        public string NM { get; set; }   //
        /// <summary>
        /// 外码或加工码
        /// </summary>
        public string WM { get; set; }   //
        /// <summary>
        /// 上报类型:0-完成，1-跳过，2-报废
        /// </summary>
        public int SBBZ { get; set; } //

    }

    public class QQJMINFO
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string GDH { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string SBBH { get; set; }
        /// <summary>
        /// 当前操作的用户名
        /// </summary>
        public string CZYH { get; set; } //
        /// <summary>
        /// 时间戳
        /// </summary>
        public string SJC { get; set; }  //
        /// <summary>
        /// 内码或对应码
        /// </summary>
        public string NM { get; set; }   //
        /// <summary>
        /// 外码或加工码
        /// </summary>


    }
}
