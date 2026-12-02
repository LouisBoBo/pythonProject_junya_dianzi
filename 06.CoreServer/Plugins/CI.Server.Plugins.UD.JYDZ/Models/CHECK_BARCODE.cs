using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.UD.JYDZ
{
    public class CHECK_BARCODE
    {
        public string LotNo { get; set; }
        public string IsCross { get; set; }
        public string IsComplement { get; set; }
        public string Barcode { get; set; }
        public string MachineCode { get; set; }
    }


    public class CHECK_KL_BARCODE
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string GDH { get; set; }
        /// <summary>
        /// 设备号（打码机编号）
        /// </summary>
        public string SBBH { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string CZYH { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string SJC { get; set; }

        /// <summary>
        /// 内码
        /// </summary>
        public string NM { get; set; }
    }
}
