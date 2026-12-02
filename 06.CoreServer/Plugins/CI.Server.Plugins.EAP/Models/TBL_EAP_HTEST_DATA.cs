using SqlSugar;
namespace CI.Server.Plugins.EAP
{
    /// <summary>
    /// 电测试机详细数据
    /// </summary>
    [SugarTable("TBL_EAP_HTEST_DATA")]
    public class TBL_EAP_HTEST_DATA
    {
        /// <summary>
        /// 唯一ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long CID { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        public string CMACHINE_CODE { get; set; }
        /// <summary>
        /// 与主表关联的ID
        /// </summary>
        public long CHID { get; set; }
        /// <summary>
        /// 坐标
        /// </summary>
        public string CCOORDINATE { get; set; }
        /// <summary>
        /// 设定值(目标值)
        /// </summary>
        public string CTARGET { get; set; }
        /// <summary>
        /// 实测值(测试值)
        /// </summary>
        public string CVALUE { get; set; }
        /// <summary>
        /// 结果
        /// </summary>
        public string CRESULT { get; set; }
        /// <summary>
        /// 单元号
        /// </summary>
        public string CUNIT { get; set; }
    }
}