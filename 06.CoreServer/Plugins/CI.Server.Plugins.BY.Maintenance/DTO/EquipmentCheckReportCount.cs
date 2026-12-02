using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.DTO
{
    /// <summary>
    /// 设备维护统计数量
    /// </summary>
    public class EquipmentCheckReportCount
    {
        /// <summary>
        /// 待执行数量
        /// </summary>
        public int ToBeExecutedCount { get; set; }

        /// <summary>
        /// 已执行数量
        /// </summary>
        public int ExecutedCount { get; set; }

        /// <summary>
        /// 未执行数量
        /// </summary>
        public int NoneExecutedCount { get; set; }

        // <summary>
        /// 不执行中数量
        /// </summary>
        public int InecutedCount { get; set; }

        // <summary>
        /// ok数量
        /// </summary>
        public int OkCount { get; set; }


        public int OK { get { return OkCount; } }

        public int NG { get { return (ExecutedCount- OkCount)>0?(ExecutedCount - OkCount):0; } }

        public int 待检 { get { return ToBeExecutedCount; } }
    }
}
