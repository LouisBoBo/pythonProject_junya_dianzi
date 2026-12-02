using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 雪龙工单下发类
    /// </summary>
   public  class XLGDXF
   {
        public string ZJBH { get; set; } = "";
        /// <summary>
        /// 设备编号
        /// </summary>
        public string SBBH { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string SJC { get; set; }
        /// <summary>
        /// 过板模式：1代表过板，2代表读码 判断“IsCross”:”PASS”,赋值SFGB=1　，“IsCross”:””赋值SFGB=２
        /// </summary>
        public string SFGB { get; set; }

        public string Extend1 { get; set; }
        public string Extend2 { get; set; }
        /// <summary>
        /// 工单信息
        /// </summary>
        public ORDER_INFO GDXX { get; set; }

    }

    /// <summary>
    /// 下发雪龙钻机工单信息
    /// </summary>
    public class XLGDXF_NEW
    {
        public string ZJBH { get; set; } = "";
        /// <summary>
        /// 设备编号
        /// </summary>
        public string SBBH { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string SJC { get; set; }
        /// <summary>
        /// 过板模式：1代表过板，2代表读码 判断“IsCross”:”PASS”,赋值SFGB=1　，“IsCross”:””赋值SFGB=２
        /// </summary>
        public string SFGB { get; set; }       
        /// <summary>
        /// 工单信息
        /// </summary>
        public XLORDER_INFO GDXX { get; set; }

    }

    /// <summary>
    /// 雪龙钻机工单信息
    /// </summary>
    public class XLORDER_INFO
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string GDH { get; set; }
        /// <summary>
        /// 待加工板数
        /// </summary>
        public int BSL { get; set; }
        /// <summary>
        /// 板长
        /// </summary>
        public double BC { get; set; }
        /// <summary>
        /// 板宽
        /// </summary>
        public double BK { get; set; }
        /// <summary>
        /// 板厚
        /// </summary>
        public double BH { get; set; }
        /// <summary>
        /// 铜厚
        /// </summary>
        public double TH { get; set; }
        /// <summary>
        /// 钻码位置X
        /// </summary>
        public double ZMWZX { get; set; }
        /// <summary>
        /// 钻码位置Y
        /// </summary>
        public double ZMWZY { get; set; }
        /// <summary>
        /// 物资编码
        /// </summary>
        public string WZBM { get; set; } = "";
        /// <summary>
        /// 工序码
        /// </summary>
        public string GXM { get; set; } = "";
        /// <summary>
        /// 层别
        /// </summary>
        public string CB { get; set; } = "";

      
        /// <summary>
        /// 加工码数量
        /// </summary>
        public int JGMSL { get; set; } = 0;
       
        /// <summary>
        /// 加工码列表
        /// </summary>
        public List<DRL_CODE> JGMLB { get; set; }
    }

    public class ORDER_INFO
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string GDH { get; set; }
        /// <summary>
        /// 待加工板数
        /// </summary>
        public int BSL { get; set; }
        /// <summary>
        /// 板长
        /// </summary>
        public decimal? BC { get; set; }
        /// <summary>
        /// 板宽
        /// </summary>
        public decimal? BK { get; set; }
        /// <summary>
        /// 板厚
        /// </summary>
        public decimal? BH { get; set; }
        /// <summary>
        /// 铜厚
        /// </summary>
        public decimal? TH { get; set; }
        /// <summary>
        /// 钻码位置X
        /// </summary>
        public decimal? ZMWZX { get; set; }
        /// <summary>
        /// 钻码位置Y
        /// </summary>
        public decimal? ZMWZY { get; set; }
        /// <summary>
        /// 物资编码
        /// </summary>
        public string WZBM { get; set; } = "";
        /// <summary>
        /// 工序码
        /// </summary>
        public string GXM { get; set; } = "";
        /// <summary>
        /// 层别
        /// </summary>
        public string CB { get; set; } = "";

        /// <summary>
        /// 内层工单ID
        /// </summary>
        public string InLayerGDID { get; set; } = "";
        /// <summary>
        /// 加工码数量
        /// </summary>
        public int JGMSL { get; set; } = 0;

        public string Extend1 { get; set; } = "";
        public string Extend2 { get; set; } = "";
        public string Extend3 { get; set; } = "";
        public string Extend4 { get; set; } = "";
        /// <summary>
        /// 加工码列表
        /// </summary>
        public List<DRL_CODE> JGMLB { get; set; }
    }
    /// <summary>
    /// 内外码类
    /// </summary>
    public class DRL_CODE
    {
        /// <summary>
        /// 加工外码
        /// </summary>
        public string DrlCode { get; set; }
        /// <summary>
        /// 内码
        /// </summary>
        public string InCode { get; set; }
    }

    public class XL_Result
    {
        /// <summary>
        /// 错误码
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 返回结果
        /// </summary>
        public string Result { get; set; }
    }

    public class Message
    {
        /// <summary>
        /// 
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string content { get; set; }
    }

    public class Data
    {
        /// <summary>
        /// 
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Result { get; set; }
    }

    public class Root
    {
        /// <summary>
        /// 
        /// </summary>
        public bool success { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Message message { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Data data { get; set; }
    }

    public class DRLCODE
    {
        public string ZJBH { get; set; }//主机编号
        public string SBBH { get; set; }
        public string SJC { get; set; }
        public DRL_CODE JGM { get; set; }
    }

}
