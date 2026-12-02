using SqlSugar;
using CI.Server.Infrastructure;
using System;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.EAP.CodeReader.Models;

namespace CI.Server.Plugins.EAP.CodeReader
{
    /// <summary>
    /// set、pcs回传记录表
    /// </summary>
    [SugarTable("TBL_UD_ZHCY_SET_PCS_CONTENT_LOG")]
    public class TBL_UD_ZHCY_SET_PCS_CONTENT_LOG : ModelBase 
    {
        /// <summary>
        /// 回传内容
        /// </summary>
        public string CCONTENT { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
    /// <summary>
    /// set、pcs绑定信息
    /// </summary>
    [SugarTable("TBL_UD_ZHCY_SET_PCS_BINDING")]
    public class TBL_UD_ZHCY_SET_PCS_BINDING : ModelBase
    {
        /// <summary>
        /// pnl条码
        /// </summary>
        public string CPNL_CODE { get; set; }
        /// <summary>
        /// pnl面别
        /// </summary>
        public Enum_pnlFace CPNL_FACE { get; set; }
        /// <summary>
        /// set/pcs条码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 位置x
        /// </summary>
        public double CPOSITION_X { get; set; }
        /// <summary>
        /// 位置y
        /// </summary>
        public double CPOSITION_Y { get; set; }
        /// <summary>
        /// 打印类型
        /// </summary>
        public Enum_type CTYPE { get; set; }
        /// <summary>
        /// 码顺序
        /// </summary>
        public int CSEQ { get; set; }
        /// <summary>
        /// 条码类型
        /// </summary>
        public Enum_codeType CCODE_TYPE { get; set; }
        /// <summary>
        /// 打码等级ABCDEF
        /// </summary>
        public string CGRADE { get; set; }
        /// <summary>
        /// 打码结果true、false
        /// </summary>
        public string CRESULT { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }


    }
     
}
