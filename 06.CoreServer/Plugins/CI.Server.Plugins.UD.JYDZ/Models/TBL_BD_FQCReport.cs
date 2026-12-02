using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// FQC检板生产日报表
    /// </summary>
    [SugarTable("TBL_BD_FQCReport")]
    public class TBL_BD_FQCReport : ModelBase
    {

        /// <summary>
        /// Lot号
        /// </summary>
        public string? CMO_LOT { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string? CEQUIPMENT_MODEL_NAME { get; set; }

        /// <summary>
        /// 检版总数
        /// </summary>
        public int? CTEMP_SUM { get; set; }

        /// <summary>
        /// OK板数
        /// </summary>
        public int? CKANBAN_OK { get; set; }

        /// <summary>
        /// 不良数
        /// </summary>
        public int? CNG_QTY { get; set; }

        /// <summary>
        /// 板材分层
        /// </summary>
        public int? CPANELA_CLAYER { get; set; }

        /// <summary>
        /// 板材白点
        /// </summary>
        public int? CPANELA_WHITE { get; set; }

        /// <summary>
        /// 无铜孔有铜
        /// </summary>
        public int? DRILL_NOCOPPERHOLE_HAVECOPPER { get; set; }

        /// <summary>
        /// 铜渣/塞孔
        /// </summary>
        public int? DRILL_COPPERSLAG { get; set; }

        /// <summary>
        /// 漏钻孔
        /// </summary>
        public int? DRILL_LEAK { get; set; }

        /// <summary>
        /// 线路缺口
        /// </summary>
        public int? LINE_GAP { get; set; }

        /// <summary>
        /// 残铜
        /// </summary>
        public int? LINE_CCOPPER_SQ { get; set; }

        /// <summary>
        /// 线幼
        /// </summary>
        public int? LINE_YOUNG { get; set; }

        /// <summary>
        /// 偏孔
        /// </summary>
        public int? LINE_DRILL_DEV { get; set; }

        /// <summary>
        /// 金面露铜
        /// </summary>
        public int? GOLD_SHOWCOPPER { get; set; }

        /// <summary>
        /// 金面氧化
        /// </summary>
        public int? GOLD_OXIDIZE { get; set; }

        /// <summary>
        /// 金面发白
        /// </summary>
        public int? GOLD_BLANCH { get; set; }

        /// <summary>
        /// 金面粗糙
        /// </summary>
        public int? GOLD_ROUGH { get; set; }

        /// <summary>
        /// 油墨起泡
        /// </summary>
        public int? PI_BUBBLE { get; set; }

        /// <summary>
        /// 油墨底氧化
        /// </summary>
        public int? PI_BOTTOMOXIDIZE { get; set; }

        /// <summary>
        /// 油墨掉桥
        /// </summary>
        public int? PI_FALLINGBRIDGE { get; set; }

        /// <summary>
        /// 印板擦花露铜
        /// </summary>
        public int? PI_PB_EXPOSEDCOPPER { get; set; }

        /// <summary>
        /// 油墨偏位
        /// </summary>
        public int? PI_DEV { get; set; }

        /// <summary>
        /// 过孔冒油
        /// </summary>
        public int? PI_DRILL_BLEEDING { get; set; }

        /// <summary>
        /// 油墨入孔
        /// </summary>
        public int? PI_ENTERDRILL { get; set; }

        /// <summary>
        /// 菲林擦花
        /// </summary>
        public int? PI_FL_WIPEFLOWER { get; set; }

        /// <summary>
        /// 油墨杂物
        /// </summary>
        public int? PI_SUNDRIES { get; set; }

        /// <summary>
        /// 阻焊:下油不良
        /// </summary>
        public int? PI_QTY { get; set; }

        /// <summary>
        /// 显影不净
        /// </summary>
        public int? PI_DEVELOP_NOTCLEAN { get; set; }

        /// <summary>
        /// BGA不良
        /// </summary>
        public int? PI_BGA_QTY { get; set; }

        /// <summary>
        /// 爆光不良
        /// </summary>
        public int? PI_EXPOSURE_QTY { get; set; }

        /// <summary>
        /// 字符擦花
        /// </summary>
        public int? CHAR_WIPEFLOWER { get; set; }

        /// <summary>
        /// 字符偏位
        /// </summary>
        public int? CHAR_DEV { get; set; }

        /// <summary>
        /// 字符不清
        /// </summary>
        public int? CHAR_BLURRING { get; set; }

        /// <summary>
        /// 漏印字符
        /// </summary>
        public int? CHAR_OVERPRINT { get; set; }

        /// <summary>
        /// 字符:下油不良
        /// </summary>
        public int? CHAR_PI_QTY { get; set; }

        /// <summary>
        /// 字符:漏油上焊盘
        /// </summary>
        public int? CHAR_OIL_UP_PAD { get; set; }

        /// <summary>
        /// 擦花上锡
        /// </summary>
        public int? CSOLDER_WIPEFLOWER { get; set; }

        /// <summary>
        /// 锡面:上锡不良
        /// </summary>
        public int? CSOLDER_UP_QTY { get; set; }

        /// <summary>
        /// 锡面发白
        /// </summary>
        public int? CSOLDER_BLANCH { get; set; }

        /// <summary>
        /// 锡塞孔
        /// </summary>
        public int? CSOLDER_CONSENT { get; set; }

        /// <summary>
        /// 锡高
        /// </summary>
        public int? CSOLDER_HIGH { get; set; }

        /// <summary>
        /// 板面压伤
        /// </summary>
        public int? CNC_FACE_CRUCH { get; set; }

        /// <summary>
        /// 漏V刻
        /// </summary>
        public int? CNC_LEAK_V_CUT { get; set; }

        /// <summary>
        /// 漏啤漏锣
        /// </summary>
        public int? CNC_LEAK_BEER { get; set; }

        /// <summary>
        /// V偏/露铜
        /// </summary>
        public int? CNC_V_DEV { get; set; }

        /// <summary>
        /// 啤板毛刺
        /// </summary>
        public int? CNC_BEER_BURR { get; set; }

        /// <summary>
        /// 啤孔偏差
        /// </summary>
        public int? CNC_BEERDRILL_DEV { get; set; }

        /// <summary>
        /// V刻不过刀
        /// </summary>
        public int? CNC_VCUT_NOTSWORD { get; set; }

        /// <summary>
        /// 爆孔
        /// </summary>
        public int? CNC_POPPING { get; set; }

        /// <summary>
        /// 其他:擦花油墨
        /// </summary>
        public int? OTHER_WIPEFLOWER { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public decimal? OTHER_CAREA { get; set; }

        /// <summary>
        /// 检板日期
        /// </summary>
        public DateTime FQC_TIME { get; set; }

        /// <summary>
        /// 板检名称
        /// </summary>
        public string? FQC_NAME { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? CREVIEW_DATETIME { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string? CREVIEW_NAME { get; set; }

        /// <summary>
        /// 班次编号
        /// </summary>
        public string? CSHIFT_NO { get; set; }

        /// <summary>
        /// 审核状态    待提交、待审核、已审核
        /// </summary>
        public string? CCHEK_STATUS { get; set; }

        /// <summary>
        /// 统计人
        /// </summary>
        public string? TOTAL_NAME { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string? CDEVICE_NO { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string? CDEVICE_NAME { get; set; }

        /// <summary>
        /// 单PCS面积
        /// </summary>
        public decimal? PCS_EXTENT_ONE { get; set; }

        /// <summary>
        /// 样品
        /// </summary>
        public int? CSAMPLE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string? CEQUIPMENT_MODEL { get; set; }

        /// <summary>
        /// 净面积
        /// </summary>
        public decimal? NET_AREA { get; set; }

        /// <summary>
        /// set/pcs
        /// </summary>
        public int? SET_PCS { get; set; }

        /// <summary>
        /// pcs面积
        /// </summary>
        public decimal? PCS_AREA { get; set; }

        /// <summary>
        /// set面积
        /// </summary>
        public decimal? SET_AREA { get; set; }

        /// <summary>
        /// 编号(用户提交编号)
        /// </summary>
        public int? USER_NO { get; set; }


        /// <summary>
        /// 卷铜
        /// </summary>
        public int? ROLL_COPPER { get; set; }
    } 
}
