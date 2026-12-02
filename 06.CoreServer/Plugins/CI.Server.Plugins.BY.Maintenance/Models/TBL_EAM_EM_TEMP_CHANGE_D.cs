using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 设备保养模板更改详情表
    /// </summary>
    [SugarTable("TBL_EAM_EM_TEMP_CHANGE_D")]
    public class TBL_EAM_EM_TEMP_CHANGE_D : ModelBase
    {

        /// <summary>
        /// 主表ID
        /// </summary>
        public long? CHID { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long? CTEMP_ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long CITEM_ID { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string CITEM_NO { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string? CITEM_NAME { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        public string? CITEM_DESC { get; set; }

        /// <summary>
        /// 项目频次（默认1班1次）
        /// </summary>
        public string? CITEM_FREQ { get; set; }

        /// <summary>
        /// 项目排序
        /// </summary>
        public int? CSEQ { get; set; }

        /// <summary>
        /// 项目分组标签
        /// </summary>
        public string? CITEM_TAG { get; set; }

        /// <summary>
        /// 默认值
        /// </summary>
        public string? CDEFAULT_VALUE { get; set; }

        /// <summary>
        /// 标准值（字符串描述）
        /// </summary>
        public string? CSTANDARD_VALUE { get; set; }

        /// <summary>
        /// 预警最小值
        /// </summary>
        public decimal? CALARM_MIN { get; set; }

        /// <summary>
        /// 预警最大值
        /// </summary>
        public decimal? CALARM_MAX { get; set; }

        /// <summary>
        /// 异常最小值
        /// </summary>
        public decimal? CWARM_MIN { get; set; }

        /// <summary>
        /// 异常最大值
        /// </summary>
        public decimal? CWARM_MAX { get; set; }

        /// <summary>
        /// 数据源集合（用于下拉框等集合项目的数据源,通过英文分号分割（A;B;C））
        /// </summary>
        public string? CLIST_SOURCE { get; set; }

        /// <summary>
        /// 录入框类型（文本、数字、复选框、下拉框、多选框）
        /// </summary>
        public string? CINPUT_TYPE { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string? CUNIT { get; set; }

        /// <summary>
        /// 是否显示标准
        /// </summary>
        public bool? CIS_SHOW_STANDARD { get; set; }

        /// <summary>
        /// 是否关键项目（用于锁机锁卡判定）
        /// </summary>
        public bool? CIS_KEY_ITEM { get; set; }

        /// <summary>
        /// 是否必填项
        /// </summary>
        public bool? CIS_MUST { get; set; }

        /// <summary>
        /// 是否校验结果
        /// </summary>
        public bool? CIS_CHECK_RESULT { get; set; }

        /// <summary>
        /// 是否录入正则校验
        /// </summary>
        public bool? CIS_REGULAR { get; set; }

        /// <summary>
        /// 正则表达式
        /// </summary>
        public string? CREGULAR { get; set; }

        /// <summary>
        /// 正则校验失败提示
        /// </summary>
        public string? CREGULAR_TIPS { get; set; }

        /// <summary>
        /// 是否录入服务校验
        /// </summary>
        public bool? CIS_SERVICE_CHECK { get; set; }

        /// <summary>
        /// 校验服务
        /// </summary>
        public string? CSERVICE { get; set; }

        /// <summary>
        /// (编辑后)项目名称
        /// </summary>
        public string? CITEM_NAME_EDIT { get; set; }

        /// <summary>
        /// (编辑后)项目描述
        /// </summary>
        public string? CITEM_DESC_EDIT { get; set; }

        /// <summary>
        /// (编辑后)项目频次（默认1班1次）
        /// </summary>
        public string? CITEM_FREQ_EDIT { get; set; }

        /// <summary>
        /// (编辑后)项目排序
        /// </summary>
        public int CSEQ_EDIT { get; set; }

        /// <summary>
        /// (编辑后)项目分组标签
        /// </summary>
        public string? CITEM_TAG_EDIT { get; set; }

        /// <summary>
        /// (编辑后)默认值
        /// </summary>
        public string? CDEFAULT_VALUE_EDIT { get; set; }

        /// <summary>
        /// (编辑后)标准值（字符串描述）
        /// </summary>
        public string? CSTANDARD_VALUE_EDIT { get; set; }

        /// <summary>
        /// (编辑后)预警最小值
        /// </summary>
        public decimal? CALARM_MIN_EDIT { get; set; }

        /// <summary>
        /// (编辑后)预警最大值
        /// </summary>
        public decimal? CALARM_MAX_EDIT { get; set; }

        /// <summary>
        /// (编辑后)异常最小值
        /// </summary>
        public decimal? CWARM_MIN_EDIT { get; set; }

        /// <summary>
        /// (编辑后)异常最大值
        /// </summary>
        public decimal? CWARM_MAX_EDIT { get; set; }

        /// <summary>
        /// (编辑后)数据源集合（用于下拉框等集合项目的数据源,通过英文分号分割（A;B;C））
        /// </summary>
        public string? CLIST_SOURCE_EDIT { get; set; }

        /// <summary>
        /// (编辑后)录入框类型（文本、数字、复选框、下拉框、多选框）
        /// </summary>
        public string? CINPUT_TYPE_EDIT { get; set; }

        /// <summary>
        /// (编辑后)单位
        /// </summary>
        public string? CUNIT_EDIT { get; set; }

        /// <summary>
        /// (编辑后)是否显示标准
        /// </summary>
        public bool CIS_SHOW_STANDARD_EDIT { get; set; }

        /// <summary>
        /// (编辑后)是否关键项目（用于锁机锁卡判定）
        /// </summary>
        public bool CIS_KEY_ITEM_EDIT { get; set; }

        /// <summary>
        /// (编辑后)是否必填项
        /// </summary>
        public bool CIS_MUST_EDIT { get; set; }

        /// <summary>
        /// (编辑后)是否校验结果
        /// </summary>
        public bool CIS_CHECK_RESULT_EDIT { get; set; }

        /// <summary>
        /// (编辑后)是否录入正则校验
        /// </summary>
        public bool CIS_REGULAR_EDIT { get; set; }

        /// <summary>
        /// (编辑后)正则表达式
        /// </summary>
        public string? CREGULAR_EDIT { get; set; }

        /// <summary>
        /// (编辑后)正则校验失败提示
        /// </summary>
        public string? CREGULAR_TIPS_EDIT { get; set; }

        /// <summary>
        /// (编辑后)是否录入服务校验
        /// </summary>
        public bool CIS_SERVICE_CHECK_EDIT { get; set; }

        /// <summary>
        /// (编辑后)校验服务
        /// </summary>
        public string? CSERVICE_EDIT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? CIS_MUST_UPLOAD_IMG { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool CIS_MUST_UPLOAD_IMG_EDIT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool CIS_SHOW_UPLOAD_IMG_EDIT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? CIS_INTERVAL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? CIS_INTERVAL_EDIT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public bool CRST { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CRST_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_EDIT_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MIN_REPLACE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MAX_REPLACE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWARM_MIN_REPLACE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWARM_MAX_REPLACE { get; set; }

    }
}
