using SqlSugar;
using CI.Server.Infrastructure;
using System;
namespace CI.Server.Plugins.PnlCodeStatReport
{
    [SugarTable("TBL_BD_PCB_BARCODE_PARAMS")]
    public class TBL_BD_PCB_BARCODE_PARAMS : ModelBase
    {
        //惠州骏亚新加字段,用来区分是外层打码还是转码
        public long? CWORK_STATION_ID { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public long? CITEM_ID { get; set; }

        /// <summary>
        /// RKEY
        /// </summary>
        public int? CJOB_RKEY { get; set; }

        /// <summary>
        /// 层次
        /// </summary>
        public string CLAYER { get; set; }

        /// <summary>
        /// 板长
        /// </summary>
        public decimal? CPANELA_LENGTH { get; set; }

        /// <summary>
        /// 板宽
        /// </summary>
        public decimal? CPANELA_WIDTH { get; set; }

        /// <summary>
        /// 板厚
        /// </summary>
        public decimal? CTHICK { get; set; }

        /// <summary>
        /// 铜厚
        /// </summary>
        public decimal? CCOPPER_THICK { get; set; }

        /// <summary>
        /// 二维码类型
        /// </summary>
        public string CBARCODE_TYPE { get; set; }

        /// <summary>
        /// 二维码长
        /// </summary>
        public decimal? CBARCODE_LENGTH { get; set; }

        /// <summary>
        /// 二维码宽
        /// </summary>
        public decimal? CBARCODE_WIDTH { get; set; }

        /// <summary>
        /// 二维码X坐标
        /// </summary>
        public decimal? CBARCODE_X { get; set; }

        /// <summary>
        /// 二维码Y坐标
        /// </summary>
        public decimal? CBARCODE_Y { get; set; }

        /// <summary>
        /// 是否打印明码
        /// </summary>
        public string CTEXT_FLAG { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }

        /// <summary>
        /// CTYPE
        /// </summary>
        public string CTYPE { get; set; }

        public string CORDER_NO { get; set; }

        /// <summary>
        /// CWORK_STATION_ID
        /// </summary>
        //public long? CWORK_STATION_ID { get; set; }
        //新加一个版本字段
        //[SugarColumn(IsIgnore = true)]
        //public string CITEM_VERSION { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public double CQTY { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public string CSERVER_IP { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public double CLOT_QTY { get; set; }
        //[SugarColumn(IsIgnore = true)]
        //public string CORDER_NO { get; set; }
    }
}
