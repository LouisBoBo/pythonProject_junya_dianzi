using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System.DirectoryServices.Protocols;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    public class ExportTaskDto
    {
        /// <summary>
        /// 车间编号
        /// </summary>
        public string CWORKSHOP_NO { get; set; }
        /// <summary>
        /// 车间名称
        /// </summary>
        public string CWORKSHOP_NAME { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string CWC_NO { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string CWC_NAME { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public long CWC_ID { get; set; }
        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMP_ID { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string CTEMP_NO { get; set; }
        /// <summary>
        /// 模板名称
        /// </summary>
        public string CTEMP_NAME { get; set; }

        /// <summary>
        /// 报表输出方式，1：通用报表 2：自定义报表
        /// </summary>
        public string CREPORT_SHOW_KIND { get; set; }

        /// <summary>
        /// pdf导出模板名称
        /// </summary>
        public string CNAME { get; set; } = "";



    }

    public class ExportDataRequstDto
    {
        /// <summary>
        ///  导出日期
        /// </summary>
        public DateTime ExportDate { get; set; }
        /// <summary>
        /// 文件保存路径
        /// </summary>
        public string SaveBasePath { get; set; }
        /// <summary>
        /// 通知消息接收人
        /// </summary>
        public string NoticeUserName { get; set; }

        public string SavePath { get; set; } = "";

        /// <summary>
        /// 要导出的任务。单个任务导出，该字段不能为空
        /// </summary>
        public ExportTaskDto ExportTask { get; set; }
    }

    public class ExportFinishedDto
    {
        /// <summary>
        ///  导出日期
        /// </summary>
        public DateTime ExportDate { get; set; }

        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime EndTime { get; set; } = DateTime.Now;

        public int TaskCount { get; set; }
        public int FinishedCount { get; set; }
        /// <summary>
		/// 发送标题
		/// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 通知消息接收人
        /// </summary>
        public string NoticeUserName { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Msg { get; set; }
    }
}
