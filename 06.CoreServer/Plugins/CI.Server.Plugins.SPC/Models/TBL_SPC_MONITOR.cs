namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;
    using System;

    /// <summary>
    /// 控制型控制图
    /// </summary>
    [SugarTable("TBL_SPC_MONITOR")]
    public class TBL_SPC_MONITOR : ModelBase
    {
        /// <summary>
        /// 分析控制图ID
        /// </summary>
        public long? CCHART_ID { get; set; }
        /// <summary>
        /// 控制图编码
        /// </summary>
        public string CCHART_CODE { get; set; }
        /// <summary>
        /// 工厂ID
        /// </summary>
        public long? CFACTORY_ID { get; set; }
        /// <summary>
        /// 车间ID
        /// </summary>
        public long? CWORKSHOP_ID { get; set; }
        /// <summary>
        /// 产线ID
        /// </summary>
        public long? CLINE_ID { get; set; }
        /// <summary>
        /// 工序ID
        /// </summary>
        public long? CPROCESS_ID { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public long? CDEVICE_ID { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 物料类型
        /// </summary>
        public string CITEM_TYPE { get; set; }
        /// <summary>
        /// 特性类型
        /// </summary>
        public string CCHARACTER_TYPE { get; set; }
        /// <summary>
        /// 检测项目ID
        /// </summary>
        public long? CCHECK_ITEM_ID { get; set; }
        /// <summary>
        /// 控制图类型ID
        /// </summary>
        public long? CCHART_TYPE_ID { get; set; }
        /// <summary>
        /// 负责人ID
        /// </summary>
        public long? CMANAGER_USER_ID { get; set; }
        /// <summary>
        /// 监控参数
        /// </summary>
        public string CMONITOR_PARAM { get; set; }
        /// <summary>
        /// 监控状态
        /// 0:未开启
        /// 10:检测中
        /// 20:已关闭
        /// </summary>
        public int? CMONITOR_STATUS { get; set; }
        /// <summary>
        /// 监控状态
        /// 0:未开启
        /// 10:检测中
        /// 20:已关闭
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMONITOR_STATUS_TEXT
        {
            get
            {
                var txt = "未运行";
                switch (CMONITOR_STATUS)
                {
                    case 10: txt = "正常运行"; break;
                    case 20: txt = "停止运行"; break;
                }
                return txt;
            }
        }
        /// <summary>
        /// 最后监控时间
        /// </summary>
        public DateTime? CLAST_MONITOR_TIME { get; set; }
        /// <summary>
        /// 有效开始时间
        /// </summary>
        public DateTime? CVALID_START_TIME { get; set; }
        /// <summary>
        /// 有效结束时间
        /// </summary>
        public DateTime? CVALID_END_TIME { get; set; }
        /// <summary>
        /// 控制图分类
        /// 1：产品特性
        /// 2：过程特性
        /// </summary>
        public int CSPC_CLASSIFY { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CDESC { get; set; }

        /// <summary>
        /// 工厂编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CFACTORY_CODE { get; set; }
        /// <summary>
        /// 工厂名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CFACTORY_NAME { get; set; }
        /// <summary>
        /// 车间编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CWORKSHOP_CODE { get; set; }
        /// <summary>
        /// 车间名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CWORKSHOP_NAME { get; set; }
        /// <summary>
        /// 产线编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CLINE_CODE { get; set; }
        /// <summary>
        /// 产线名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CLINE_NAME { get; set; }
        /// <summary>
        /// 工序编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_CODE { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CDEVICE_CODE { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CDEVICE_NAME { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CITEM_CODE { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        /// <summary>
        /// 检测项目编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_ITEM_CODE { get; set; }
        /// <summary>
        /// 检测项目名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_ITEM_NAME { get; set; }
        /// <summary>
        /// 控制图类型名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCHART_TYPE_NAME { get; set; }
        /// <summary>
        /// 负责人名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMANAGER_USER_NAME { get; set; }
        /// <summary>
        /// 子组大小
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int? CGROUP_SIZE { get; set; }
        /// <summary>
        /// 规格上线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CSPEC_UP_LIMIT { get; set; }
        /// <summary>
        /// 规格下线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CSPEC_LOW_LIMIT { get; set; }
        /// <summary>
        /// 内控线上限
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CINNER_UP_LIMIT { get; set; }
        /// <summary>
        /// 内控线下限
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CINNER_LOW_LIMIT { get; set; }
        /// <summary>
        /// 规格标准
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CSPEC_STANDARD { get; set; }
        /// <summary>
        /// 上控制图控制上线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CUCL_UP_LIMIT { get; set; }
        /// <summary>
        /// 上控制图控制中线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CUCL_MIDDLE { get; set; }
        /// <summary>
        /// 上控制图控制下线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CUCL_LOW_LIMIT { get; set; }
        /// <summary>
        /// 下控制图控制上线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CLCL_UP_LIMIT { get; set; }
        /// <summary>
        /// 下控制图控制中线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CLCL_MIDDLE { get; set; }
        /// <summary>
        /// 下控制图控制下线
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CLCL_LOW_LIMIT { get; set; }
        /// <summary>
        /// CPK目标
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CCPK { get; set; }
        /// <summary>
        /// Mean目标
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CMEAN { get; set; }
        /// <summary>
        /// Cov目标
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CCOV { get; set; }

        /// <summary>
        /// 判异规则列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_SPC_RULE> CRULES { get; set; }
        /// <summary>
        /// 控制图数据
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public object CCHART_DATA { get; set; }
        /// <summary>
        /// 样本数据
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_SPC_DATA> CSAMPLE_DATA { get; set; }
        /// <summary>
        /// 异常点处置措施
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_SPC_EXCEPTION_ACTION> CEXCEPTION_ACTION { get; set; }
        /// <summary>
        /// 变更次数列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<int?> CCHANGE_NUM_LIST { get; set; }
    }
}
