using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_TEMPLATE_CONFIG")]
    public class TBL_SFC_WS_TEMPLATE_CONFIG : ModelBase
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 是否一次报工
        /// </summary>
        public string CIS_FIRST_COMMIT { get; set; }
        /// <summary>
        /// 一次报工自动补全时间差（min）
        /// </summary>
        public int? CFIRST_COMMIT_TIMESPAN { get; set; }
        /// <summary>
        /// 是否过数模板
        /// </summary>
        public string CIS_WIP_TEMPLATE { get; set; }
        /// <summary>
        /// 是否关键物料管控
        /// </summary>
        public string CIS_KEYPART_MANAGE { get; set; }
        /// <summary>
        /// 开工完工最小时间间隔（min）
        /// </summary>
        public int? CSE_TIMESPAN { get; set; }
        /// <summary>
        /// 相同lot卡下一次开工最小时间间隔（min）
        /// </summary>
        public int? CNEXT_TIMESPAN { get; set; }
        /// <summary>
        /// 赋值上次记录时是否忽略产品
        /// </summary>
        public string CIS_IGNORE_ITEM { get; set; }
        /// <summary>
        /// 是否赋值上次记录
        /// </summary>
        public string CIS_GET_LAST_DATA { get; set; }
        /// <summary>
        /// 是否管控数量
        /// </summary>
        public string CIS_CONTROL_NUMBER { get; set; }
        /// <summary>
        /// 是否自动获取数量
        /// </summary>
        public string CIS_AUTO_GET_NUMBER { get; set; }
        /// <summary>
        /// 是否锁定数量
        /// </summary>
        public string CIS_LOCK_NUMBER { get; set; }
        /// <summary>
        /// 是否校验设备点检
        /// </summary>
        public string CIS_PM { get; set; }
        /// <summary>
        /// 是否需要IPQC首件管控
        /// </summary>
        public string CIS_IPQC_FIRST { get; set; }
        /// <summary>
        /// 是否允许无工单生产记录
        /// </summary>
        public string CIS_NO_ORDER { get; set; }
        public string CREMARK { get; set; }
        public string CUNIT { get; set; }
        /// <summary>
        /// 预警时间
        /// </summary>
        public int? CWARNING_TIME { get; set; }
        /// <summary>
        /// 超期时间
        /// </summary>
        public int? COVERDUE_TIME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_NAME { get; set; }
    }
}