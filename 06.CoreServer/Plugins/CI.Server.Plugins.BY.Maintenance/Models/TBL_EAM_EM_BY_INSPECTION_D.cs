using CI.Server.Infrastructure;
using CI.Server.Plugins.TPM.PointInspection;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// TBL_EAM_EM_BY_INSPECTION_D
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_INSPECTION_D")]
    public class TBL_EAM_EM_BY_INSPECTION_D : ModelBase
    {

        /// <summary>
        /// 主表ID
        /// </summary>
        public long CHID { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMP_ID { get; set; }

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
        public int CSEQ { get; set; }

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
        /// 点检录入数据
        /// </summary>
        public string? CINPUT_VALUE { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string? CUNIT { get; set; }

        /// <summary>
        /// 是否显示标准
        /// </summary>
        public bool CIS_SHOW_STANDARD { get; set; }

        /// <summary>
        /// 是否关键项目（用于锁机锁卡判定）
        /// </summary>
        public bool CIS_KEY_ITEM { get; set; }

        /// <summary>
        /// 是否必填项
        /// </summary>
        public bool CIS_MUST { get; set; }

        /// <summary>
        /// 是否校验结果
        /// </summary>
        public bool CIS_CHECK_RESULT { get; set; }

        /// <summary>
        /// 是否录入正则校验
        /// </summary>
        public bool CIS_REGULAR { get; set; }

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
        public bool CIS_SERVICE_CHECK { get; set; }

        /// <summary>
        /// 校验服务
        /// </summary>
        public string? CSERVICE { get; set; }

        /// <summary>
        /// 项目备注
        /// </summary>
        public string? CREMARK { get; set; }

        /// <summary>
        /// 项目结果（OK,NG）
        /// </summary>
        public string? CRESULT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool CIS_MUST_UPLOAD_IMG { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool CIS_INTERVAL { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAM_EM_BY_INSPECTION_FILE_MAP> FileLists { get; set; } = new List<TBL_EAM_EM_BY_INSPECTION_FILE_MAP>();
        [SugarColumn(IsIgnore = true)]
        public string CALREADY_INPUT_VALUE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWARM_MAX_REPLACE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWARM_MIN_REPLACE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MAX_REPLACE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MIN_REPLACE { get; set; }
        /// <summary>
        /// 异常
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string EXCEPTION { get; set; } = "";
        /// <summary>
        /// 更换配件
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCHANGE_PART​ { get; set; } = "";
        /// <summary>
        /// 配件型号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CACCESSORY_MODEL​ { get; set; } = "";
        /// <summary>
        /// 异常
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? CABNORMITY { get; set; }

        /// <summary>
        /// 更换配件
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? CSPARE_PART_SWAP { get; set; }

        /// <summary>
        /// 配件型号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? PART_MODEL { get; set; }
    }
}
