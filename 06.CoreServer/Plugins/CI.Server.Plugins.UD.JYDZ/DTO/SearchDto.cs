using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.Replication.PgOutput;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System.DirectoryServices.Protocols;

namespace CI.Server.Plugins.UD.JYDZ
{
    public class SearchDto
    {
        public DateTime? SDate { set; get; }
        public DateTime? EDate { get; set; }
        public string SearchKey { get; set; }

               
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int TotalRowCount { get; set; }
    }

    public class DeviceRepaireSearchDto : SearchDto
    {
        /// <summary>
        /// 维修类型
        /// </summary>
        public string RepairType { get; set; } = "";

        /// <summary>
        /// 设备状态 Y：停机 N：未停机
        /// </summary>
        public string DeviceStatus { get; set; } = "";

        /// <summary>
        /// 派工方式 1：接单 2：派工 0:所有
        /// </summary>
        public int AssignMode { get; set; } = 0;
        /// <summary>
        /// 车间
        /// </summary>
        public string Workshop { get; set; } = "";

        /// <summary>
        /// 维修状态
        /// </summary>
        public string RepairStatus { get; set; } = "";

        /// <summary>
        /// 接单超时状态 2：所有 1：超时 0：未超时
        /// </summary>
        public int AccpOverTimeStatus { get; set; } = 2;

        /// <summary>
        /// 确认超时状态  2：所有 1：超时 0：未超时
        /// </summary>
        public int ConfOverTimeStatus { get; set; } = 2;
        /// <summary>
        /// 停机原因：1:设备故障 2：影响品质
        /// </summary>
        public int StopReason { get; set; } = 0;

        /// <summary>
        /// 0：未确认 1：已解决 2：未解决  11:全部
        /// </summary>
        public int ConfirmResult { get; set; } = 11;
    }

}
