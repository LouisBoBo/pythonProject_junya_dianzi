using CI.Server.Infrastructure;
using SqlSugar;
using System.Reflection.Metadata.Ecma335;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_BD_AOIRepair")]
    public class TBL_BD_AOIRepair: ModelBase
    {

        /// <summary>
        /// 用户提交编号
        /// </summary>
        public int? CUSER_NO { get; set; }

        /// <summary>
        /// 捡板日期
        /// </summary>
        public DateTime AOI_TIME { get; set; }

        /// <summary>
        /// 样品
        /// </summary>
        public string? CSAMPLE { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public decimal? COTHER_CAREA { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string? CDEVICE_NAME { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string? CDEVICE_NO { get; set; }

        /// <summary>
        ///班别
        /// </summary>
        public string? CCLASS { get; set; }

        /// <summary>
        /// 工序
        /// </summary>
        public string? CPROCESS { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        public string? CPRODUCT_MODEL { get; set; }

        /// <summary>
        /// LOT号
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
        /// 开路
        /// </summary>
        public int? COPEN_CIRCUIT_QTY { get; set; }

        /// <summary>
        /// 短路
        /// </summary>
        public int? CSHORT_CIRCUIT_QTY { get; set; }

        /// <summary>
        /// 定位短路
        /// </summary>
        public int? CAOI_SHORT_QTY { get; set; }

        /// <summary>
        /// 定位开路
        /// </summary>
        public int? CAOI_OPEN_QTY { get; set; }

        /// <summary>
        /// 线路缺口
        /// </summary>
        public int? CLINE_NOTCH_QTY { get; set; }

        /// <summary>
        /// 擦花干膜
        /// </summary>
        public int? CDMF_SCRATCH_QTY { get; set; }

        /// <summary>
        /// 夹膜
        /// </summary>
        public int? CDF_TRAPPING_QTY { get; set; }

        /// <summary>
        /// 三角擦花
        /// </summary>
        public int? CTRI_SCRATCH_QTY { get; set; }

        /// <summary>
        /// 渗锡
        /// </summary>
        public int? CSOLDER_SEEP_QTY { get; set; }

        /// <summary>
        /// 蚀刻不净
        /// </summary>
        public int? CETCH_UNDER_QTY { get; set; }

        /// <summary>
        /// 退锡不净
        /// </summary>
        public int? CSTRIP_TIN_QTY { get; set; }

        /// <summary>
        /// 铜渣铜丝
        /// </summary>
        public int? CCU_SLAG_QTY { get; set; }

        /// <summary>
        /// NPTH孔有铜
        /// </summary>
        public int? CNPTH_CU_QTY { get; set; }

        /// <summary>
        /// 夹板短路
        /// </summary>
        public int? CLAMINATE_SHORT_QTY { get; set; }

        /// <summary>
        /// 曝光不良
        /// </summary>
        public int? CEXPOSURE_NG_QTY { get; set; }

        /// <summary>
        /// 撕膜不净
        /// </summary>
        public int? CPEEL_RESIDUE_QTY { get; set; }

        /// <summary>
        /// 擦花撞断线
        /// </summary>
        public int? CSTRIP_RESIDUE_QTY { get; set; }

        /// <summary>
        /// 擦花撞断线
        /// </summary>
        public int? CSCRATCH_BROKEN_QTY { get; set; }

        /// <summary>
        /// 钻偏孔
        /// </summary>
        public int? CDRILL_MISALIGN_QTY { get; set; }

        /// <summary>
        /// 渗镀
        /// </summary>
        public int? CPLATING_SEEP_QTY { get; set; }

        /// <summary>
        /// 板面残铜
        /// </summary>
        public int? CSURFACE_CU_QTY { get; set; }

        /// <summary>
        /// 铜渣堵孔
        /// </summary>
        public int? CCU_BLOCK_HOLE_QTY { get; set; }

        /// <summary>
        /// 干膜漂移
        /// </summary>
        public int? CDF_DRIFT_QTY { get; set; }

        /// <summary>
        /// 显影不净
        /// </summary>
        public int? CDEVELOP_RESIDUE_QTY { get; set; }

        /// <summary>
        /// 叠板
        /// </summary>
        public int? CSTACKED_QTY { get; set; }

        /// <summary>
        /// 板损
        /// </summary>
        public int? CBOARD_DAMAGE_QTY { get; set; }

        /// <summary>
        /// 线幼
        /// </summary>
        public int? CTHIN_LINE_QTY { get; set; }

        /// <summary>
        /// 累计不良总数
        /// </summary>
        public int? CTOTAL_NG_QTY { get; set; }

        /// <summary>
        /// 修理合格数量
        /// </summary>
        public int? CREPAIR_OK_QTY { get; set; }

        /// <summary>
        /// 报废数量
        /// </summary>
        public int? CSCARP_QTY { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }

        /// <summary>
        /// 铜渣
        /// </summary>
        public int? CCOPPER_SLAG_QTY { get; set; }

    }
}
