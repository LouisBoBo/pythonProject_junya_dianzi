using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_BD_AOIReport")]
    public class TBL_BD_AOIReport:ModelBase
    {


        /// <summary>
        /// 面积
        /// </summary>
        public long? COTHER_CAREA { get; set; }

        /// <summary>
        /// 样品
        /// </summary>
        public string? CSAMPLE { get; set; }

        /// <summary>
        /// 编号(用户提交编号)
        /// </summary>
        public int? CUSER_NO { get; set; }

        /// <summary>
        /// 捡板日期
        /// </summary>
        public DateTime AOI_TIME { get; set; }

        /// <summary>
        /// 班别
        /// </summary>
        public string? CCLASS { get; set; }

        /// <summary>
        /// 工序
        /// </summary>
        public string? CPROCESS { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string? CDEVICE_NAME { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string? CDEVICE_NO { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        public string? CPRODUCT_MODEL { get; set; }

        /// <summary>
        /// 产品lot号
        /// </summary>
        public string? CMO_LOT { get; set; }

        /// <summary>
        /// 拼板数量
        /// </summary>
        public int? CCPANEL_QUANTITY { get; set; }

        /// <summary>
        /// 检修数
        /// </summary>
        public int? CREPAIR_QTY { get; set; }

        /// <summary>
        /// 合格数量
        /// </summary>
        public int? CQUALIFIED_QTY { get; set; }

        /// <summary>
        /// 开路数量
        /// </summary>
        public int? COPEN_CIRCUIT_QTY { get; set; }

        /// <summary>
        /// 短路数量
        /// </summary>
        public int? CSHORT_CIRCUIT_QTY { get; set; }

        /// <summary>
        /// 缺口数量
        /// </summary>
        public int? CNOTCH_QTY { get; set; }

        /// <summary>
        /// 凸起数量
        /// </summary>
        public int? CBUMP_QTY { get; set; }

        /// <summary>
        /// 残铜数量
        /// </summary>
        public int? CRESIDUAL_COPPER_QTY { get; set; }

        /// <summary>
        /// 曝光不良数量
        /// </summary>
        public int? CEXPOSURE_DEFECT_QTY { get; set; }

        /// <summary>
        /// 线路缺失数量
        /// </summary>
        public int? CLINE_MISSING_QTY { get; set; }

        /// <summary>
        /// 板折损数量
        /// </summary>
        public int? CBAORD_DAMAGE_QTY { get; set; }

        /// <summary>
        /// 蚀刻不净数量
        /// </summary>
        public int? CETCH_INCOMPLETE_QTY { get; set; }

        /// <summary>
        /// 退膜不净数量
        /// </summary>
        public int? CSTRIP_INCOMPLETE_QTY { get; set; }

        /// <summary>
        /// 过蚀数量
        /// </summary>
        public int? COVER_ETCH_QTY { get; set; }

        /// <summary>
        /// 累计不良总数
        /// </summary>
        public int? CTOTAL_DEFECT_QTY { get; set; }

        /// <summary>
        /// 修理合格数量
        /// </summary>
        public int? CREPAIR_QUALIFIED_QTY { get; set; }

        /// <summary>
        /// 补线数量
        /// </summary>
        public int? CPATCH_QTY { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }
    }
}
