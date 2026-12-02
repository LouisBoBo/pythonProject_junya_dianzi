using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 内层与层压FA制作记录主表。一张记录对应一份 CA-FW-ME070-01 表单。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_RECORD")]
    public class TBL_FA_PRESS_RECORD : ModelBase
    {
        /// <summary>单据编号，格式 FA+yyyyMMdd+四位流水</summary>
        public string? CBILL_NO { get; set; }

        /// <summary>料号</summary>
        public string? CITEM_NO { get; set; }

        /// <summary>料号版本</summary>
        public string? CITEM_VERSION { get; set; }

        /// <summary>FA型号</summary>
        public string? CFA_NO { get; set; }

        /// <summary>表单日期</summary>
        public DateTime? CFA_DATE { get; set; }

        /// <summary>排版块数</summary>
        public string? CPNL_QTY { get; set; }

        /// <summary>层数</summary>
        public string? CSTACK_QTY { get; set; }

        /// <summary>板料供货商及规格</summary>
        public string? CBOARD_VENDOR_SPEC { get; set; }

        /// <summary>牛皮纸张数</summary>
        public string? CKRAFT_QTY { get; set; }

        /// <summary>排版方式</summary>
        public string? CLAYERUP_TYPE { get; set; }

        /// <summary>压板结构图片在 MinIO 中的相对路径</summary>
        public string? CSTRUCTURE_PATH { get; set; }

        /// <summary>压板结构图片可访问地址</summary>
        public string? CSTRUCTURE_URL { get; set; }

        /// <summary>介质厚度 MI 要求</summary>
        public string? CMEDIUM_REQUIRE { get; set; }

        /// <summary>介质厚度序号1左侧实测</summary>
        public string? CMEDIUM_A1 { get; set; }
        /// <summary>介质厚度序号1右侧实测</summary>
        public string? CMEDIUM_B1 { get; set; }
        /// <summary>介质厚度序号2左侧实测</summary>
        public string? CMEDIUM_A2 { get; set; }
        /// <summary>介质厚度序号2右侧实测</summary>
        public string? CMEDIUM_B2 { get; set; }
        /// <summary>介质厚度序号3左侧实测</summary>
        public string? CMEDIUM_A3 { get; set; }
        /// <summary>介质厚度序号3右侧实测</summary>
        public string? CMEDIUM_B3 { get; set; }
        /// <summary>介质厚度序号4左侧实测</summary>
        public string? CMEDIUM_A4 { get; set; }
        /// <summary>介质厚度序号4右侧实测</summary>
        public string? CMEDIUM_B4 { get; set; }
        /// <summary>介质厚度序号5左侧实测</summary>
        public string? CMEDIUM_A5 { get; set; }
        /// <summary>介质厚度序号5右侧实测</summary>
        public string? CMEDIUM_B5 { get; set; }
        /// <summary>介质厚度序号6左侧实测</summary>
        public string? CMEDIUM_A6 { get; set; }
        /// <summary>介质厚度序号6右侧实测</summary>
        public string? CMEDIUM_B6 { get; set; }

        /// <summary>压板厚度 MI 要求</summary>
        public string? CPRESS_REQUIRE { get; set; }

        /// <summary>压板厚度序号1左侧实测</summary>
        public string? CPRESS_A1 { get; set; }
        /// <summary>压板厚度序号1右侧实测</summary>
        public string? CPRESS_B1 { get; set; }
        /// <summary>压板厚度序号2左侧实测</summary>
        public string? CPRESS_A2 { get; set; }
        /// <summary>压板厚度序号2右侧实测</summary>
        public string? CPRESS_B2 { get; set; }
        /// <summary>压板厚度序号3左侧实测</summary>
        public string? CPRESS_A3 { get; set; }
        /// <summary>压板厚度序号3右侧实测</summary>
        public string? CPRESS_B3 { get; set; }
        /// <summary>压板厚度序号4左侧实测</summary>
        public string? CPRESS_A4 { get; set; }
        /// <summary>压板厚度序号4右侧实测</summary>
        public string? CPRESS_B4 { get; set; }
        /// <summary>压板厚度序号5左侧实测</summary>
        public string? CPRESS_A5 { get; set; }
        /// <summary>压板厚度序号5右侧实测</summary>
        public string? CPRESS_B5 { get; set; }
        /// <summary>压板厚度序号6左侧实测</summary>
        public string? CPRESS_A6 { get; set; }
        /// <summary>压板厚度序号6右侧实测</summary>
        public string? CPRESS_B6 { get; set; }

        /// <summary>压板厚度区签名，IPQC 提交时写入</summary>
        public string? CPRESS_SIGN { get; set; }
        /// <summary>压板厚度区签名时间</summary>
        public DateTime? CPRESS_SIGN_TIME { get; set; }
        /// <summary>介质厚度实测签名，化验室提交时写入</summary>
        public string? CMEDIUM_SIGN { get; set; }
        /// <summary>介质厚度实测签名时间</summary>
        public DateTime? CMEDIUM_SIGN_TIME { get; set; }
        /// <summary>介质厚度确认签名，压合品质工程师确认时写入</summary>
        public string? CMEDIUM_CONFIRM_SIGN { get; set; }
        /// <summary>介质厚度确认时间</summary>
        public DateTime? CMEDIUM_CONFIRM_TIME { get; set; }

        /// <summary>压板程序号</summary>
        public string? CPROGRAM_NO { get; set; }
        /// <summary>压板程序、半固化片、靶位距签名，工艺工程师提交时写入</summary>
        public string? CPROCESS_SIGN { get; set; }
        /// <summary>工艺填写签名时间</summary>
        public DateTime? CPROCESS_SIGN_TIME { get; set; }

        /// <summary>可靠性及外观检查结果：无 / 有</summary>
        public string? CRELIABILITY { get; set; }
        /// <summary>可靠性及外观检查签名</summary>
        public string? CRELIABILITY_SIGN { get; set; }
        /// <summary>可靠性及外观检查签名时间</summary>
        public DateTime? CRELIABILITY_SIGN_TIME { get; set; }
        /// <summary>结论初判：ACC 合格 / REJ 不合格</summary>
        public string? CRESULT { get; set; }

        /// <summary>生产部审核人</summary>
        public string? CPD_MAN { get; set; }
        /// <summary>生产部审核时间</summary>
        public DateTime? CPD_TIME { get; set; }
        /// <summary>生产部审核结果：通过 / 驳回</summary>
        public string? CPD_RESULT { get; set; }
        /// <summary>生产部审核意见</summary>
        public string? CPD_REMARK { get; set; }

        /// <summary>工艺部审核人</summary>
        public string? CTD_MAN { get; set; }
        /// <summary>工艺部审核时间</summary>
        public DateTime? CTD_TIME { get; set; }
        /// <summary>工艺部审核结果：通过 / 驳回</summary>
        public string? CTD_RESULT { get; set; }
        /// <summary>工艺部审核意见</summary>
        public string? CTD_REMARK { get; set; }

        /// <summary>品质部审核人</summary>
        public string? CQD_MAN { get; set; }
        /// <summary>品质部审核时间</summary>
        public DateTime? CQD_TIME { get; set; }
        /// <summary>品质部审核结果：通过 / 驳回</summary>
        public string? CQD_RESULT { get; set; }
        /// <summary>品质部审核意见</summary>
        public string? CQD_REMARK { get; set; }

        /// <summary>发起人工号</summary>
        public string? CAPPLICANT_ACCOUNT { get; set; }
        /// <summary>发起人姓名</summary>
        public string? CAPPLICANT_NAME { get; set; }
        /// <summary>发起时间</summary>
        public DateTime? CAPPLICANT_TIME { get; set; }

        /// <summary>当前环节</summary>
        public string? CCURR_NODE { get; set; }

        /// <summary>是否完成：0 未完成，1 已完成</summary>
        public int CIS_FINISH { get; set; }

        /// <summary>完成时间，品质部审核通过后写入</summary>
        public DateTime? CFINISH_TIME { get; set; }
    }
}
