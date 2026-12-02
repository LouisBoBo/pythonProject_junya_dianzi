using System;
using System.Collections.Generic;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    public class PkgBaseInfo
    {

        public string OpUser { get; set; }

        /// <summary>
        /// 包装结存
        /// </summary>
        public int BalanceInPkg { get; set; }
        /// <summary>
        /// 流程卡号
        /// </summary>
        public long WorkFlowId { get; set; } = 0;

        public string WorkFlowNo { get; set; } = "";

        public string ItemNo { get; set; } = "";
        public string  ItemVersion { get; set; }
        public long ItemId { get; set; }= 0;
        public string  CustCode { get; set; }

        /// <summary>
        /// 客户料号
        /// </summary>
        public string CustomerMatlNo { get; set;}
        /// <summary>
        /// 客户型号
        /// </summary>

        public string CustomerModel { get; set; }
        /// <summary>
        /// 客户订单号
        /// </summary>
        public string PONumber { get; set; }

        /// <summary>
        /// 销售单号
        /// </summary>

        public string SaleOrderNo { get;set; }

        public string  Cycle { get; set; }

        public int Qty { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string LotNo  { get; set; }
        public DateTime PrintTime { get; set;}

        /// <summary>
        /// 1:内箱 2：外箱
        /// </summary>
        public int PkgType { get; set; } = 1;
        public int PcsPerSet { get; set; } = 0;

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }

        /// <summary>
        /// 内包列表，只有PkgType=2时，该字段不为为空
        /// </summary>
        public List<VM_PACKAGE> InPkgList { get; set; }

        public List<TBL_SFC_PACKAGE_SET> SetList { get; set; }
        ///// <summary>
        ///// 首包工单号
        ///// </summary>
        //public string CORDER_NO { get; set; }
        ///// <summary>
        ///// 首包周期
        ///// </summary>
        //public string CCYCLE { get; set; }
        /// <summary>
        /// 首包数据
        /// </summary>
        public VM_PACKAGE FirstPkgInfo { get; set; }
    }
}
