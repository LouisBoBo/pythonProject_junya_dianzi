using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_EAM_REPAIR")]
    public class TBL_EAM_REPAIR : ModelBase
    {
        public string CREPAIR_CODE { get; set; }
        public Int64 CWC_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        public Int64 CERROR_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CERROR_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CERROR_NAME { get; set; }
        public string CAPPLY_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CAPPLY_MAN_NAME { get; set; }
        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime CAPPLY_DATE { get; set; }
        public DateTime? CDEMAND_DATE { get; set; }
        public int CPRIORITY { get; set; }
        public string CIS_URGENT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_URGENT_ZH
        {
            get
            {
                if (CIS_URGENT == "Y") return "是";
                else return "否";
            }
        }
        public string CIS_PRODUCT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_PRODUCT_ZH
        {
            get
            {
                if (CIS_PRODUCT == "Y") return "是";
                else return "否";
            }
        }
        public string CSTATUS { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSTATUS_NAME { get; set; }
        public string CERROR_DESC { get; set; }
        public DateTime? CASSIGNMENT_DATE { get; set; }
        public string CASSIGNMENT_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CASSIGNMENT_MAN_NAME { get; set; }
        public DateTime? CPLAN_COMPLETE_DATE { get; set; }
        public string CREPAIR_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CREPAIR_MAN_NAME { get; set; }
        /// <summary>
        /// 开始待料时间
        /// </summary>
        public DateTime? CWAIT_MATERIAL_DATE { get; set; }
        /// <summary>
        /// 备料完成时间
        /// </summary>
        public DateTime? CMATERIAL_PREP_FINI_TIME { get; set; }
        /// <summary>
        /// 维修开始时间
        /// </summary>
        public DateTime? CSTART_REPAIR_DATE { get; set; }
        public DateTime? CEND_REPAIR_DATE { get; set; }
        public string CREPAIR_DESC { get; set; }
        public string CCLOSE_MAN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCLOSE_MAN_NAME { get; set; }
        public DateTime? CCLOSE_DATE { get; set; }
        public int CSCORE { get; set; }
        public string CREMARK { get; set; }

        ///// <summary>
        ///// 解决办法
        ///// </summary>
        //public string CREPAIR_DESC { get; set; }

        /// <summary>
        /// 故障原因
        /// </summary>
        public string CCAUSE { get; set; }

        /// <summary>
        /// 审核部门
        /// </summary>
        public string CAUDIT_DEPARTMNT { get; set; }

        /// <summary>
        /// 审核/驳回人
        /// </summary>
        public string CAUDIT_USERNAME { get; set; }

        /// <summary>
        /// 1:接单 2：指派
        /// </summary>
        public int CACCEPT_MODE { get; set; } = 1;

        /// <summary>
        /// 状态
        /// </summary>

        public string CAUDIT_STATUS { get; set; }

        /// <summary>
        /// 设备故障子节点(设备ID)  [时间：2024-8-12]
        /// </summary>
        public long? CWC_CHILDREN { get; set; }

        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAM_REPAIR_IMG> ImageList { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAM_REPAIR_MATERIAL> MaterialList { get; set; }
        /// <summary>
        /// 材料耗用信息
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CREPAIR_MATERIAL
        {
            get
            {
                if (MaterialList == null || MaterialList.Count < 1)
                {
                    return "";
                }
                else
                {
                    return string.Join('、', MaterialList.Select(x => $"物料:{x.CMATERIAL_NAME};规格:{x.CMATERIAL_SPEC};数量:{x.CQTY}").ToArray());
                }
            }
        }
        /// <summary>
        /// 指派人，单个或多个
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CREPAIR_MAN_PRE_NAME
        {
            get
            {
                if (CREPAIR_MAN_PRE_LIST == null || CREPAIR_MAN_PRE_LIST.Count < 1)
                {
                    if (string.IsNullOrEmpty(CREPAIR_MAN_NAME))
                    {
                        return "";
                    }
                    else
                    {
                        return $"{CREPAIR_MAN_NAME}";
                    }
                }
                else
                {
                    return string.Join('、', CREPAIR_MAN_PRE_LIST.Select(x => x.NAME).ToArray());
                }
            }
        }
        /// <summary>
        /// 指派人集合（预指派的）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<REPAIR_USER> CREPAIR_MAN_PRE_LIST { get; set; } = new List<REPAIR_USER>();


        /// <summary>
        /// 维修人员列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAM_REPAIR_MAN> RepairManList { get; set; } = new List<TBL_EAM_REPAIR_MAN>();

        public class REPAIR_USER
        {
            public string CODE { get; set; }
            public string NAME { get; set; }
        }
        /// <summary>
        /// 设备子节点
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_BD_WC_D> WC_List { get; set; } = new List<TBL_BD_WC_D>();

        /// <summary>
        /// 选中的设备子节点 [时间：2024-8-12]
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_BD_WC_D CWC_Children { get; set; } = new TBL_BD_WC_D();

        /// <summary>
        /// 维修单据编码(拼装生成) [时间：2024-8-19]
        /// </summary>
        public string CREPAIR_CODE_JOIN { get; set; }

        /// <summary>
        /// 是否停机  [时间：2024-8-23]
        /// </summary>
        public string? CCLOSE_ISCLOSE { get; set; }

        public string CREPAIR_TYPE { get; set; }

        /// <summary>
        /// 0 车间保修 1 厂房保修
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public long CTYPE { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string REPAIR_TYPE { get; set; }

        //车间ID
        public long CSTATION_ID { get; set; }

        //车间名称
        public string CSTATION_NAME { get; set; }

        //public DateTime? CSTART_STOP_DATE { get; set; }

        //public DateTime? CEND_STOP_DATE { get; set; }

        /// <summary>
        /// 退回重派 1：是 0：否
        /// </summary>
        public int CIS_RE_ASSIGN { get; set; } = 0;
        /// <summary>
        /// 退回交接 1：是 0：否
        /// </summary>
        public int CIS_HAND_OVER { get; set; } = 0;
        
        public DateTime? CIS_HAND_TIME { get; set; }
        /// <summary>
        /// 计时开始时间
        /// </summary>
        public DateTime? CTIMING_START { get; set; }
        /// <summary>
        /// 1:开始计数 0：未计时
        /// </summary>
        public int CIS_START_TIME { get; set; } = 0;
        /// <summary>
        /// 接单是否超时 1：是 0：否
        /// </summary>
        public int CIS_OVERTIME_ACCP { get; set; } = 0;



        /// <summary>
        /// 1:需要物料 0：不需要
        /// </summary>
        public int CIS_WAIT_MATERIAL { get; set; } = 0;

        /// <summary>
        /// 0：未确认 1：已解决 2：未解决
        /// </summary>
        public int CCONFIRM_RESULT { get; set; } = 0;

        /// <summary>
        /// 停机原因：1:设备故障 2：影响品质
        /// </summary>
        public int CSTOP_REASON { get; set; } = 0;

        /// <summary>
        /// 确认故障未解决备注
        /// </summary>
        public string CREMARK_CLOSE { get; set; } = "";

        /// <summary>
        /// 1:已完成 0：为完成
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int FinishStatus { get; set; } = 1;
        /// <summary>
        /// 备料审核时间
        /// </summary>
        public DateTime? CMATERIAL_AUDIT_TIME { get; set; }
        /// <summary>
        /// 备料审核状态：1：通过，0：未通过，null：未审核
        /// </summary>
        public string CMATERIAL_PREPARATION_AUDIT { get; set; }
        /// <summary>
        /// 审核人账号
        /// </summary>
        public string CMATERIAL_AUDIT_MAN { get; set; }
    }
}
