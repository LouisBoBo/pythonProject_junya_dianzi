using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.SPC;

/// <summary>
/// 模板导入配置表
/// </summary>
[SugarTable("TBL_SYS_IMPORT_TEMPLATE")]
public class TBL_SYS_IMPORT_TEMPLATE : ModelBase
{
    /// <summary>
    /// 模板编号
    /// </summary>
    public string CNO { get; set; }
    /// <summary>
    /// 模板名称
    /// </summary>
    public string CNAME { get; set; }
    /// <summary>
    /// 导入表名
    /// </summary>
    public string CTABLE_NAME { get; set; }
    /// <summary>
    /// 模板文件名称
    /// </summary>
    public string CFILE_NAME { get; set; }
    /// <summary>
    /// 模板文件路径
    /// </summary>
    public string CFILE_PATH { get; set; }
    /// <summary>
    /// 文件主体
    /// </summary>
    public byte[] CFILE_BODY { get; set; }
    /// <summary>
    /// 文件MD5值
    /// </summary>
    public string CMD5 { get; set; }
    /// <summary>
    /// 文件创建时间
    /// </summary>
    public DateTime CFILE_CREATED { get; set; }
    /// <summary>
    /// 文件修改时间
    /// </summary>
    public DateTime CFILE_MODIFIED { get; set; }
    /// <summary>
    /// 是否预览数据
    /// Y:表示需要预览数据
    /// N:表示不需要预览数据
    /// </summary>
    public string CIS_SHOW_DATA { get; set; } = "Y";
    /// <summary>
    /// 处理数据类型
    /// COMMON:通用
    /// CUSTOM:自定义
    /// </summary>
    public string CPROCESS_DATA_TYPE { get; set; }
    /// <summary>
    /// 数据集ID
    /// </summary>
    public long? CDATASET_ID { get; set; }
    /// <summary>
    /// 错误机制
    /// SKIP:跳过
    /// STOP:终止
    /// IGNORE:忽略
    /// 数据字典MD_IMPORT_ERROR_PROCESS
    /// </summary>
    public string CERROR_PROCESS { get; set; }
    /// <summary>
    /// 文件介绍
    /// </summary>
    public string CFILE_REMARK { get; set; }
    /// <summary>
    /// 限制文件最大行数
    /// 默认:10000
    /// </summary>
    public int CFILE_MAX_ROWNUM { get; set; } = 10000;
    /// <summary>
    /// 指定单元格开始读取数据
    /// </summary>
    public string CSTART_CELL { get; set; } = "A1";

    /// <summary>
    /// 数据源ID
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public long? CDATASOURCE_ID { get; set; }
    /// <summary>
    /// 文件内容
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public object CFILE_CONTENT { get; set; }
}
