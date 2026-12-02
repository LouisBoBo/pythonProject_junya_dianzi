using CI.Server.Infrastructure;
using CI.Server.Plugins.QM.Assay.Enums;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_QM_ASSAY_LOG_ITEM")]
    public class TBL_QM_ASSAY_LOG_ITEM : ModelBase
    {
        /// <summary>
        /// 化验主表ID
        /// </summary>
        public long CASSAY_LOG_ID { get; set; }
        /// <summary>
        /// 项目编码
        /// </summary>
        public string CTEMPLATE_ITEM_CODE { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string CTEMPLATE_ITEM_NAME { get; set; }
        /// <summary>
        /// 项目描述
        /// </summary>
        public string CTEMPLATE_ITEM_DESC { get; set; }
        /// <summary>
        /// 顺序号
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 项目标签
        /// </summary>
        public string CTEMPLATE_ITEM_TAG { get; set; }
        /// <summary>
        /// 标准值类型
        /// </summary>
        public int? CSTANDARD_VALUE_TYPE { get; set; }
        /// <summary>
        /// 标准值
        /// </summary>
        public string CSTANDARD_VALUE { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT { get; set; }
        /// <summary>
        /// 标准值上限
        /// </summary>
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        /// <summary>
        /// 是否允许等于上限
        /// </summary>
        public string CSTANDARD_MAX_ALLOW { get; set; }
        /// <summary>
        /// 标准值下限
        /// </summary>
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        /// <summary>
        /// 是否允许等于下限
        /// </summary>
        public string CSTANDARD_MIN_ALLOW { get; set; }
        /// <summary>
        /// 预警值上限
        /// </summary>
        public decimal? CALARM_MAX_VALUE { get; set; }
        /// <summary>
        /// 预警值下限
        /// </summary>
        public decimal? CALARM_MIN_VALUE { get; set; }
        /// <summary>
        /// 任务频率ID
        /// </summary>
        public long? CITEM_FREQ_ID { get; set; }
        /// <summary>
        /// 是否必填
        /// </summary>
        public string CIS_MUST { get; set; }
        /// <summary>
        /// 是否校验
        /// </summary>
        public string CIS_CHECK_RESULT { get; set; }
        /// <summary>
        /// 录入框类型
        /// </summary>
        public int? CINPUT_TYPE { get; set; }
        /// <summary>
        /// 下拉框数据源类型
        /// </summary>
        public int? CLIST_SOURCE_TYPE { get; set; }
        /// <summary>
        /// 下拉框数据源
        /// </summary>
        public string CLIST_SOURCE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? CCHECK_WAY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? CCHECK_CONTENT { get; set; }
        /// <summary>
        /// 录入值
        /// </summary>
        public string CINPUT_VALUE { get; set; }
        /// <summary>
        /// 结果：0不合格、1合格
        /// </summary>
        public int? CRESULT { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 补加量公司
        /// </summary>
        public string CFORMULA { get; set; }
        /// <summary>
        /// 补加量
        /// </summary>
        public string CREPLENISHMENT { get; set; }//补加量
        /// <summary>
        /// 结果值计算公式
        /// </summary>
        public string CINPUT_FORMULA { get; set; }//结果值计算公式
        /// <summary>
        /// 始值
        /// </summary>
        public string CSTART_VALUE { get; set; }//始值
        /// <summary>
        /// 终值
        /// </summary>
        public string CEND_VALUE { get; set; }//终值
        /// <summary>
        /// 滴定值
        /// </summary>
        public string CTITRATION_VALUE { get; set; }//滴定值
        /// <summary>
        /// 原因分析
        /// </summary>
        public string CPROCESS_INFO { get; set; }//原因分析
        /// <summary>
        /// 纠正措施
        /// </summary>
        public string CCORRECTIVE_ACTION { get; set; }//纠正措施
        /// <summary>
        /// 复测值
        /// </summary>
        public string CRETEST_VALUE { get; set; }//复测值
        /// <summary>
        /// 复测人
        /// </summary>
        public string CRETEST_USER { get; set; }//复测人
        /// <summary>
        /// 复测时间
        /// </summary>
        public DateTime? CRETEST_TIME { get; set; }//复测时间

        /// <summary>
        /// 复测结果
        /// </summary>
        public int? CRETEST_RESULT { get; set; }


        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CITEM_FREQ_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CREGEX_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTIME { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public ResultStatus CRESULTSTATUS { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public decimal? CALARM_MAX_VALUE_NOW { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public decimal? CALARM_MIN_VALUE_NOW { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public decimal? CSTANDARD_MAX_VALUE_NOW { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public decimal? CSTANDARD_MIN_VALUE_NOW { get; set; }
         

    }
}
