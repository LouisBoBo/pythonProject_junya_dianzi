using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("TBL_EAP_AVI_DATA")] 
    public class TBL_EAP_AVI_DATA : ModelBase
    {
        public string CDEVICE_ID { get; set; }
        public string CMACHINE_CODE { get; set; }
        public string CMACHINE_CODE_VRS { get; set; }
        public string CORDER_NO { get; set; }
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string CLOT_NO { get; set; }
        /// <summary>
        /// SET条码
        /// </summary>
        public string CBARCODE { get; set; }
        /// <summary>
        /// 喷印码
        /// </summary>
        public string CPRINT_CODE { get; set; }
        public string CLAYER { get; set; }
        /// <summary>
        /// 缺陷总数
        /// </summary>
        public int? CTOTAL_QTY { get; set; }
        /// <summary>
        /// 检测时间
        /// </summary>
        public DateTime? CTEST_TIME { get; set; }
        /// <summary>
        /// AVI检测结果
        /// </summary>
        public string CRESULT { get; set; }
        /// <summary>
        /// 3种类型：AB面、A面、B面
        /// </summary>
        public string CDATA_TYPE { get; set; }
        /// <summary>
        /// 资料名称
        /// </summary>
        public string CPROFILE_NAME { get; set; }
        /// <summary>
        /// A面缺陷数
        /// </summary>
        public int? CTOTAL_QTY_A { get; set; }
        /// <summary>
        /// B面缺陷数
        /// </summary>
        public int? CTOTAL_QTY_B { get; set; }
        /// <summary>
        /// A面AVI检测解雇
        /// </summary>
        public string CRESULT_A { get; set; }
        /// <summary>
        /// B面AVI检测解雇
        /// </summary>
        public string CRESULT_B { get; set; }
        /// <summary>
        /// VRS检测开始时间
        /// </summary>
        public DateTime? CAVI_START_TIME { get; set; }
        /// <summary>
        /// VRS检测结束时间
        /// </summary>
        public DateTime? CAVI_END_TIME { get; set; }
        /// <summary>
        /// A面检测用时
        /// </summary>
        public string CAVI_TIME_A { get; set; }
        /// <summary>
        /// B面检测用时
        /// </summary>
        public string CAVI_TIME_B { get; set; }
        /// <summary>
        /// AVI检测总用时
        /// </summary>
        public string CAVI_TIME_TOTAL { get; set; }
        /// <summary>
        /// A面真点数
        /// </summary>
        public int? CQTY_A { get; set; }
        /// <summary>
        /// B面真点数
        /// </summary>
        public int? CQTY_B { get; set; }
        /// <summary>
        /// 真点数
        /// </summary>
        public int? CQTY { get; set; }
        /// <summary>
        /// 人工检修A面结果
        /// </summary>
        public string CRESULT_A_VRS { get; set; }
        /// <summary>
        /// 人工检修B面结果
        /// </summary>
        public string CRESULT_B_VRS { get; set; }
        /// <summary>
        /// VRS检测开始时间
        /// </summary>
        public DateTime? CVRS_START_TIME { get; set; }
        /// <summary>
        /// VRS检测结束时间
        /// </summary>
        public DateTime? CVRS_END_TIME { get; set; }
        /// <summary>
        /// A面检修用时
        /// </summary>
        public string CVRS_TIME_A { get; set; }
        /// <summary>
        /// B面检修用时
        /// </summary>
        public string CVRS_TIME_B { get; set; }
        /// <summary>
        /// VRS检修总用时
        /// </summary>
        public string CVRS_TIME_TOTAL { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAP_AVI_DEFECTS_DATA> Defects { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAP_AVI_DEFECTS_DATA> DefectsA { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAP_AVI_DEFECTS_DATA> DefectsB { get; set; }

        [SugarColumn(IsIgnore = true)]
        public DateTime? CTEST_END_TIME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public DateTime? CTEST_START_TIME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEST_TIME_A { get; set; }
        [SugarColumn(IsIgnore = true)]
        /// <summary>
        /// B面检修用时
        /// </summary>
        public string CTEST_TIME_B { get; set; }



        [SugarColumn(IsIgnore = true)]
        public string CMACHINE_CODE_AVI { get; set; }
    }
}