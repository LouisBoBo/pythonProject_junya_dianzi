using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_FJZ")]
    public class TBL_BD_FJZ : ModelBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string CORDER_NUMBER { get; set; }

        /// <summary>
        /// 机台编码
        /// </summary>
        public string MachineCode { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        public string ItemNo { get; set; }

        /// <summary>
        /// 周期
        /// </summary>
        public string DateCode { get; set; }

        /// <summary>
        /// 分拣叉位/分拣框
        /// </summary>
        public string Fail { get; set; }

        /// <summary>
        /// 身份标签 ID
        /// </summary>
        public string SortingID { get; set; }

        /// <summary>
        /// 身份二维码内容
        /// </summary>
        public string SortingQRCode { get; set; }

        /// <summary>
        /// 分拣时间
        /// </summary>
        public DateTime? SortingTime { get; set; }

        /// <summary>
        /// 好板数
        /// </summary>
        public int? PCS_OK { get; set; }

        /// <summary>
        /// 差板数
        /// </summary>
        public int? PCS_NG { get; set; }
    }
}