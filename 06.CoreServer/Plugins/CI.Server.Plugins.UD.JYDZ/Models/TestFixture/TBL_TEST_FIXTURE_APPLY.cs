using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架申请流程业务主表
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_APPLY")]
    public class TBL_TEST_FIXTURE_APPLY : ModelBase
    {
        /// <summary>
        /// 流程ID，关联TBL_TEST_FIXTURE_FLOW_INFO.CID
        /// </summary>
        public long CFLOW_ID { get; set; }

        /// <summary>
        /// 测试架申请工单编号
        /// </summary>
        public string CAPPLY_NO { get; set; } = string.Empty;

        /// <summary>
        /// 申请人工号
        /// </summary>
        public string CAPPLICANT_ACCOUNT { get; set; } = string.Empty;

        /// <summary>
        /// 申请人姓名快照
        /// </summary>
        public string? CAPPLICANT_NAME { get; set; }

        /// <summary>
        /// 申请流程状态
        /// </summary>
        public string CAPPLY_STATUS { get; set; } = string.Empty;

        /// <summary>
        /// 当前审批节点ID，关联TBL_TEST_FIXTURE_FLOW_NODE.CID
        /// </summary>
        public long? CCURRENT_NODE_ID { get; set; }

        /// <summary>
        /// 当前审批节点顺序
        /// </summary>
        public int? CCURRENT_NODE_SEQ { get; set; }

        /// <summary>
        /// 当前审核人工号，多个值以英文逗号分隔
        /// </summary>
        public string? CCURRENT_APPROVER_ACCOUNTS { get; set; }

        /// <summary>
        /// 当前审核人姓名，多个值以英文逗号分隔
        /// </summary>
        public string? CCURRENT_APPROVER_NAMES { get; set; }

        /// <summary>
        /// 生产型号
        /// </summary>
        public string? CPRODUCTION_MODEL { get; set; }

        /// <summary>
        /// 客户代码
        /// </summary>
        public string? CCUSTOMER_CODE { get; set; }

        /// <summary>
        /// 成品板厚，单位毫米
        /// </summary>
        public decimal? CBOARD_THICKNESS { get; set; }

        /// <summary>
        /// 测试点数
        /// </summary>
        public int? CTEST_POINTS { get; set; }

        /// <summary>
        /// 一次测试单元数，单位套
        /// </summary>
        public int? CUNIT_COUNT { get; set; }

        /// <summary>
        /// 申请类型，来自数据字典父编码TestFixtureApplyType，保存CDIC_CODE
        /// </summary>
        public string? CAPPLICATION_TYPE { get; set; }

        /// <summary>
        /// 现有测试架套数，申请类型为加开时填写
        /// </summary>
        public int? CEXISTING_FIXTURE_COUNT { get; set; }

        /// <summary>
        /// 测试架类型，来自数据字典父编码TestFixtureType，保存CDIC_CODE
        /// </summary>
        public string? CFIXTURE_TYPE { get; set; }

        /// <summary>
        /// 骏亚电子提供，单选，来自数据字典父编码JYDZProvide，保存CDIC_CODE
        /// </summary>
        public string? CJYDZ_PROVIDE { get; set; }

        /// <summary>
        /// 订单面积，单位平方米
        /// </summary>
        public decimal? CORDER_AREA { get; set; }

        /// <summary>
        /// 治具费用支付方，来自数据字典父编码FixtureCostPayer，保存CDIC_CODE
        /// </summary>
        public string? CFIXTURE_COST_PAYER { get; set; }

        /// <summary>
        /// 交期
        /// </summary>
        public DateTime? CDELIVERY_DATE { get; set; }

        /// <summary>
        /// 流程结束时间
        /// </summary>
        public DateTime? CFINISH_DATE { get; set; }

        /// <summary>
        /// 入库数量
        /// </summary>
        public int? CSTOCK_IN_QTY { get; set; }
    }
}
