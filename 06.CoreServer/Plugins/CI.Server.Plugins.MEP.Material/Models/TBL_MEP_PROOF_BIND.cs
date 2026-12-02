using CI.Server.Infrastructure;
using CI.Server.Plugins.MEP.Material;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    /// <summary>
    /// 油墨添加表
    /// </summary>
    [SugarTable("TBL_MEP_PROOF_BIND")]
    public class TBL_MEP_PROOF_BIND : ModelBase
    {
        //设备ID
        public long CWC_ID { get; set; }
        //条码
        public string CBARCODE { get; set; }
        //位置
        public string CLOCATION { get; set; }
        //物料编号
        public string CACTUAL_CODE { get; set; }
        //采购单号
        public string CPO_NO { get; set; }
        //批次号
        public string CSERIAL_NO { get; set; }
        //物料类型
        public string CPROOF_TYPE { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        public string CVENDOR_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        //设备编码
        public string CWC_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        //设备名称
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        //操作人
        public string CDISPLAY_NAME { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public string CSUPPLIER_NAME { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal? CQTY { get; set; }


        /// <summary>
        /// 审核数据
        /// </summary>
        public DateTime? CDATETIME_AUDITED { get; set; }

        /// <summary>
        /// 审核用户
        /// </summary>
        public string CUSER_AUDITED { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public ProofBindStatus CSTATUS_AUDITED { get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        public string CREMARKS_AUDITED { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }

        /// <summary>
        /// 物料规格
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CITEM_SPEC { get; set; }

        /// <summary>
        /// 审核人名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUSER_AUDITED_NAME { get; set; }

        /// <summary>
        /// 工序
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string GONGXU { get; set; }

        /// <summary>
        /// 审核状态名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CSTATUS_AUDITED_NAME { get { return CSTATUS_AUDITED.ToString(); } }


        /// <summary>
        /// 创建日期
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CDATETIME_CREATED_DATE { 
            get 
            {
                return CDATETIME_CREATED.ToString("yyyy-MM-dd");
            }
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CDATETIME_CREATED_TIME
        {
            get
            {
                return CDATETIME_CREATED.ToString("HH:mm:ss");
            }
        }
    }
}