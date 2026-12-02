using SqlSugar;
using CI.Server.Infrastructure;
using System;
using CI.Server.Infrastructure.DB;

namespace CI.Server.Plugins.EAP.CodeReader
{
    [SugarTable("TBL_UD_ZHCY_INNER_STARK_INFO")]
    public class TBL_UD_ZHCY_INNER_STARK_INFO : ModelBase
    {
        /// <summary>
        /// 工单编号
        /// </summary>
        public string CORDER_NO { get; set; } 

        /// <summary>
        /// 扫描条码
        /// </summary>
        public string CBARCODE { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string CITEM_NO { get; set; }

        /// <summary>
        /// 扫描分组
        /// </summary>
        public string CGROUP { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string CMATERIAL_NAME { get; set; }

        /// <summary>
        /// 物料类型
        /// </summary>
        public string CMATERIAL_TYPE { get; set; }

        /// <summary>
        /// 机器时间
        /// </summary>
        public DateTime CMATHINE_TIME { get; set; }

        /// <summary>
        /// 叠板序号
        /// </summary>
        public int CSEQ { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string CMACHINE_CODE { get; set; }

    }

    /// <summary>
    /// 扫码信息
    /// </summary>
    public class ScamCodeModel  
    {
        
        /// <summary>
        /// 标题
        /// </summary>
        public string CTITLE { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string CSUB_TITLE { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string CSTATUS { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string CMESSAGE { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int CNUM { get; set; }

        /// <summary>
        /// 是否清除
        /// </summary>
        public int CIS_CLEAR { get; set; }

        /// <summary>
        /// 条码
        /// </summary>
        public string CBAR_CODE { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public int CSEQ { get; set; }

        /// <summary>
        /// 读码时间
        /// </summary>
        public DateTime CDATE { get; set; }
 
    }

}
