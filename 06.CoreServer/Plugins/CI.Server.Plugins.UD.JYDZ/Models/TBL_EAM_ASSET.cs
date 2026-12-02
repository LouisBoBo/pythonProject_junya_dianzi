using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_EAM_ASSET
    /// </summary>
    [SugarTable("TBL_EAM_ASSET")]
    public class TBL_EAM_ASSET : ModelBase
    {
	
        /// <summary>
        /// 资产编号
        /// </summary>
        public string? CASSET_NO { get; set; }
    	
        /// <summary>
        /// 资产名称
        /// </summary>
        public string? CASSET_NAME { get; set; }
    	
        /// <summary>
        /// 上级资产编号ID
        /// </summary>
        public long? CPARENT_ID { get; set; }
    	
        /// <summary>
        /// 类别路径
        /// </summary>
        public string? CPATH { get; set; }
    	
        /// <summary>
        /// 制造商
        /// </summary>
        public string? CMANUFACTURER { get; set; }
    	
        /// <summary>
        /// 供应商ID
        /// </summary>
        public long? CSUPPLIER_ID { get; set; }
    	
        /// <summary>
        /// 供应商条码
        /// </summary>
        public string? CSUPPLIER_BARCODE { get; set; }
    	
        /// <summary>
        /// 进厂日期
        /// </summary>
        public DateTime? CENTER_DATE { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }

        /// <summary>
        /// 状态 0 启用 1 禁用
        /// </summary>
        public int CSTATUS { get; set; }


    } 
}
