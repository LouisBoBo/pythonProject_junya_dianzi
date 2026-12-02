using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 物料防错记录表（绑定表）
    /// </summary>
    [SugarTable("TBL_MEP_PROOF_RECORD")]
    public class TBL_MEP_PROOF_RECORD : ModelBase
    {
        //工单号
        public string CWO { get; set; }
        //物料条码
        public string CBARCODE { get; set; }
        //物料编码
        public string CACTUAL_CODE { get; set; }
        //采购单号
        public string CPO_NO { get; set; }
        //批次号
        public string CSERIAL_NO { get; set; }
        /// <summary>
        /// 物料类型：BC板材、PP、YM油墨、GM干膜
        /// </summary>
        public string CPROOF_TYPE { get; set; }
        //结果
        public string CRESULT { get; set; }
        //工序ID
        public long? CPROCESS_ID { get; set; }
        //设备ID
        public long? CWC_ID { get; set; }
        //产品ID
        public long? CITEM_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        //产品型号
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        public string CVENDOR_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPRODUCT_DATE { get; set; }
        [SugarColumn(IsIgnore = true)]
        //设备编码
        public string CWC_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        //设备名称
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        //工序编码
        public string CPROCESS_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        //工序名称
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        //操作人
        public string CDISPLAY_NAME { get; set; }
        //供应商名称
        public string CSUPPLIER_NAME { get; set; }
        /// <summary>
        /// 设备号
        /// </summary>
        public string CEQUIPMENT_NUMBER { get; set; }
    }
}