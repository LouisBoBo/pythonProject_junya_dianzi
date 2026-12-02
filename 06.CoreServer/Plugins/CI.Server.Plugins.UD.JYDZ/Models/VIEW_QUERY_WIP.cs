using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{  
    /// <summary>
    /// VIEW_QUERY_WIP
    /// </summary>
    [SugarTable("VIEW_QUERY_WIP")]
    public class VIEW_QUERY_WIP
    {


        /// <summary>
        /// 
        /// </summary>
        public string 客户简称 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string 销售订单 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string 公司型号 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string 客户型号 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string 客户物料号 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string 下单日期 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string 交货日期 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? 订单数 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? 备品数 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? 当日出货数量 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? 累计出货数量 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public int? 出货备品数量 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 未交数 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 累计报废 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 当日入库 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 累计入库 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 成仓库存 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 投产日期 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? PNL尺寸 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 长 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 宽 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public int? PCSPNL { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 投产PNL { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 投产数量 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? 单PCS面积 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? AB { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? so_no { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 内层开料 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? AOI测试 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 压合部 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 钻孔部 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 全板电镀 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 干菲林 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 图形电镀 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 一次锣 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 蚀刻 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 中测 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 网板印刷 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 字符 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 无铅喷锡 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 成型 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 测试 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? FQC { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 包装 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 外协 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材类型 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材厚度 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材规格 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材铜厚 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材颜色 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材TG { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材卤素 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板材指定厂 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 其他要求 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 绿油油墨型号 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 字符油墨型号 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 大料PNLA拼板数 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? PNLA中的PCS数 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 大料PNLB拼板数 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? PNLB中的PCS数 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public decimal? 交货利用率 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? 开料利用率 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? PNL宽 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public float? PNL长 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public short? 单元_PNL { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 叠片TB { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 叠片PP { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 最小钻咀 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 锣程 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 金厚 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 沉金面积 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 沉镍面积 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 阻焊颜色 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 字符颜色 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? TL菲林最小线宽线距 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 板料要求 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 压合PP { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 外层铜箔_OZ { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 外层铜箔_um { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 压合厚度 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 沉铜次数 { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? 成品板厚 { get; set; }
    	
    } 
}
