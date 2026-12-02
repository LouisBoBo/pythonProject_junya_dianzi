using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 电镀FA记录主表。固定格子平铺在一行上，客户直接存名称。
    /// </summary>
    [SugarTable("TBL_FA_PLATE")]
    public class TBL_FA_PLATE : ModelBase
    {
        /// <summary>单号，格式 FAyyyyMMdd加4位流水，例如 FA202611180001</summary>
        public string CBILL_NO { get; set; }
        /// <summary>未提交、流转中、已退回、已完成</summary>
        public string CSTATUS { get; set; }
        /// <summary>0未完成，1已完成</summary>
        public int CIS_FINISH { get; set; }
        /// <summary>当前节点</summary>
        public string CCURR_NODE { get; set; }
        /// <summary>申请人账号</summary>
        public string CAPPLICANT_ACCOUNT { get; set; }
        /// <summary>申请人姓名</summary>
        public string CAPPLICANT_NAME { get; set; }
        /// <summary>申请单位</summary>
        public string CAPPLICANT_DEPT { get; set; }
        /// <summary>申请时间</summary>
        public DateTime? CAPPLY_TIME { get; set; }
        /// <summary>完成时间</summary>
        public DateTime? CFINISH_TIME { get; set; }

        /// <summary>线别 A/B/C</summary>
        public string CLINE { get; set; }
        /// <summary>表头日期</summary>
        public DateTime? CFA_DATE { get; set; }
        /// <summary>产品型号，对应 TBL_BD_ITEM.CITEM_NO</summary>
        public string CITEM_NO { get; set; }
        /// <summary>产品版本</summary>
        public string CITEM_VERSION { get; set; }
        /// <summary>客户名称，按表单内容原样保存</summary>
        public string CCUSTOMER_NAME { get; set; }
        /// <summary>表面处理</summary>
        public string CSURFACE { get; set; }
        /// <summary>A/B料</summary>
        public string CAB_TYPE { get; set; }
        public string CBOARD_LEN { get; set; }
        public string CBOARD_WID { get; set; }
        public string CMIN_LINE_W { get; set; }
        public string CMIN_LINE_S { get; set; }
        public string CBOARD_THICK { get; set; }
        public string CMIN_HOLE { get; set; }
        public string CASPECT_L { get; set; }
        public string CASPECT_R { get; set; }
        public string CBASE_CU1 { get; set; }
        public string CBASE_CU2 { get; set; }

        public string CTL_PCT { get; set; }
        public string CBL_PCT { get; set; }
        public string CTL_FT { get; set; }
        public string CBL_FT { get; set; }

        public string CTHICK_BOARD_HOLE { get; set; }
        public string CTHICK_BOARD_SURF { get; set; }
        public string CTHICK_CU_HOLE { get; set; }
        public string CTHICK_CU_SURF { get; set; }
        public string CTHICK_SN_HOLE { get; set; }
        public string CTHICK_SN_SURF { get; set; }
        public string CASF_BOARD { get; set; }
        public string CASF_CU_HOLE { get; set; }
        public string CASF_CU_SURF { get; set; }
        public string CASF_SN_HOLE { get; set; }
        public string CASF_SN_SURF { get; set; }
        public string CMIN_BOARD { get; set; }
        public string CMIN_CU_HOLE { get; set; }
        public string CMIN_CU_SURF { get; set; }
        public string CMIN_SN_HOLE { get; set; }
        public string CMIN_SN_SURF { get; set; }
        public string CCLAMP { get; set; }
        public string CQTY { get; set; }
        public string CEDGE_BAR { get; set; }
        public string CTANK_NO { get; set; }

        public string CCU_P1_01 { get; set; }
        public string CCU_P1_02 { get; set; }
        public string CCU_P1_03 { get; set; }
        public string CCU_P1_04 { get; set; }
        public string CCU_P1_05 { get; set; }
        public string CCU_P1_06 { get; set; }
        public string CCU_P1_07 { get; set; }
        public string CCU_P1_08 { get; set; }
        public string CCU_P1_09 { get; set; }
        public string CCU_P2_01 { get; set; }
        public string CCU_P2_02 { get; set; }
        public string CCU_P2_03 { get; set; }
        public string CCU_P2_04 { get; set; }
        public string CCU_P2_05 { get; set; }
        public string CCU_P2_06 { get; set; }
        public string CCU_P2_07 { get; set; }
        public string CCU_P2_08 { get; set; }
        public string CCU_P2_09 { get; set; }
        public string CCU_P3_01 { get; set; }
        public string CCU_P3_02 { get; set; }
        public string CCU_P3_03 { get; set; }
        public string CCU_P3_04 { get; set; }
        public string CCU_P3_05 { get; set; }
        public string CCU_P3_06 { get; set; }
        public string CCU_P3_07 { get; set; }
        public string CCU_P3_08 { get; set; }
        public string CCU_P3_09 { get; set; }
        public string CCU_P4_01 { get; set; }
        public string CCU_P4_02 { get; set; }
        public string CCU_P4_03 { get; set; }
        public string CCU_P4_04 { get; set; }
        public string CCU_P4_05 { get; set; }
        public string CCU_P4_06 { get; set; }
        public string CCU_P4_07 { get; set; }
        public string CCU_P4_08 { get; set; }
        public string CCU_P4_09 { get; set; }
        public string CSLICE1_WALL_CU { get; set; }
        public string CSLICE1_SURF_CU { get; set; }
        public string CSLICE1_WALL_SN { get; set; }
        public string CSLICE1_SURF_SN { get; set; }
        public string CSLICE2_WALL_CU { get; set; }
        public string CSLICE2_SURF_CU { get; set; }
        public string CSLICE2_WALL_SN { get; set; }
        public string CSLICE2_SURF_SN { get; set; }
        public string CSLICE3_WALL_CU { get; set; }
        public string CSLICE3_SURF_CU { get; set; }
        public string CSLICE3_WALL_SN { get; set; }
        public string CSLICE3_SURF_SN { get; set; }
        public string CSLICE4_WALL_CU { get; set; }
        public string CSLICE4_SURF_CU { get; set; }
        public string CSLICE4_WALL_SN { get; set; }
        public string CSLICE4_SURF_SN { get; set; }
        public string CCU_JUDGE { get; set; }
        public string CCU_USER { get; set; }
        public string CCU_JUDGE_DIMM { get; set; }
        public string CCU_USER_DIMM { get; set; }

        public string CHOLE1_REQUIRE { get; set; }
        public string CHOLE1_ACTUAL { get; set; }
        public string CHOLE1_RESULT { get; set; }
        public string CHOLE2_REQUIRE { get; set; }
        public string CHOLE2_ACTUAL { get; set; }
        public string CHOLE2_RESULT { get; set; }
        public string CHOLE3_REQUIRE { get; set; }
        public string CHOLE3_ACTUAL { get; set; }
        public string CHOLE3_RESULT { get; set; }
        public string CHOLE4_REQUIRE { get; set; }
        public string CHOLE4_ACTUAL { get; set; }
        public string CHOLE4_RESULT { get; set; }
        public string CHOLE5_REQUIRE { get; set; }
        public string CHOLE5_ACTUAL { get; set; }
        public string CHOLE5_RESULT { get; set; }
        public string CHOLE6_REQUIRE { get; set; }
        public string CHOLE6_ACTUAL { get; set; }
        public string CHOLE6_RESULT { get; set; }
        public string CAPPEAR_ACTUAL { get; set; }
        public string CREQ_LINE { get; set; }
        public string CACT_LINE { get; set; }
        public string CETCH_RESULT { get; set; }
        public string CETCH_USER_LEFT { get; set; }
        public string CETCH_USER_RIGHT { get; set; }

        /// <summary>第六节备注</summary>
        public string CREMARK { get; set; }
        public string CMAKER { get; set; }
        public string CAUDITOR { get; set; }
        public string CQA { get; set; }
    }
}
