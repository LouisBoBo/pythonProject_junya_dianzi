using System;
using System.Collections.Generic;
using System.Data;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
    /// <summary>
    /// 通用包装初始化对象
    /// </summary>
    public class CommonPkgInitDto
    {
        /// <summary>
        /// 当前结存
        /// </summary>
        public int BalanceQty { get; set; } = 0;

        /// <summary>
        /// 包装数量
        /// </summary>
        public int PkgQty { get; set; } = 0;
        /// <summary>
        /// 内包标签列表
        /// </summary>
        public List<TemplateTagDto> InPkgTagList { get; set; }

        /// <summary>
        /// 外包标签列表
        /// </summary>
        public List<TemplateTagDto> OutPkgTagList { get; set; }

        /// <summary>
        /// 要手工输入内容的标签
        /// </summary>
        public List<KeyValueDto> InputTagList { get; set; }

        /// <summary>
        /// 包装规则
        /// </summary>

        public TBL_SFC_PACKAGE_RULE PkgRuleInfo { get; set; }

        /// <summary>
        /// 基本信息（下发个客户端）
        /// </summary>
        public List<SALES_ORDER_INFO> BaseInfoList { get; set; }

        /// <summary>
        /// 销售单，调用接口用
        /// </summary>
        public SALES_ORDER_INFO OrderInfo { get; set; }

        public  string OrderNo { get; set; }

        public string  ItemNo { get; set; }
        public string ItemVersion { get; set; }


        public long ItemId { get; set; }


        public DateTime PrintTime { get; set; } = DateTime.Now;
        public string OpUser { get; set; } = "";

        public int Rohs { get; set; } = 1;

        /// <summary>
        /// 尾数箱重量
        /// </summary>
        public double CEND_BOX_WEIGHT { get; set; }

        /// <summary>
        /// 要打印的标签类型
        /// </summary>
        public string PrintPkgType { get; set; } = "";

        //public string CustomerCode { get; set; }//客户代码
        //public string PO_NUMBER { get; set; }
        //public string CUSTOMER_MATL_DESC { get; set; }
    }
}
