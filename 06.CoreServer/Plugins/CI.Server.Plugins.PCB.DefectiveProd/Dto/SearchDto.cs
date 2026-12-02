

using System.DirectoryServices.Protocols;
using System.Security.Principal;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    public class SearchDto
    {
        public DateTime? SDate { set; get; }
        public DateTime? EDate { get; set; }
        public string SearchKey { get; set; }

        public string BillNo { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int TotalRowCount { get; set; }
    }

    public class DefectiveBillSearchDto : SearchDto
    {
        public bool IsShowcase { get; set; } = false;

        public string LoginUserName { get; set; }

        /// <summary>
        /// 1:已完成 0：未完成 2：全部
        /// </summary>
        public int FinishStatus { get; set; } = 2;

        /// <summary>
        /// 发起工序
        /// </summary>
        public string ProcessName { get; set; } = "";
        /// <summary>
        /// 产品
        /// </summary>
        public string ItemNo { get; set; }
        /// <summary>
        /// 工单
        /// </summary>
        public string LotNo { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }
        /// <summary>
        /// 缺陷类型
        /// </summary>
        public string DefectType { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        public string ApplyName { get; set; }
        /// <summary>
        /// 质量判定
        /// </summary>
        public string QaulityJudge { get; set; }
        /// <summary>
        /// 验证等级
        /// </summary>
        public string SeverityLevel { get; set; }

        /// <summary>
        /// 责任归属
        /// </summary>
        public string ResBelong { get; set; }

        /// <summary>
        /// 处理意见
        /// </summary>

        public string HandSuggest { get; set; }

        /// <summary>
        /// 当前环节
        /// </summary>
        public string CurrNodeName { get; set; }

        /// <summary>
        /// 1:处理中 2：已结案 3：审批中 4：审批完成
        /// </summary>
        public int CurrStatus { get; set; } = -1;
    }


	public class ReworkBillSearchDto : SearchDto
	{
        public bool IsShowcase { get; set; } = false;

        public string Customer { get; set; }

        public string LoginUserName { get; set; }

		/// <summary>
		/// 1:已完成 0：未完成 2：全部
		/// </summary>
		public int FinishStatus { get; set; } = 2;

		/// <summary>
		/// 责任工序
		/// </summary>
		public string ProcessName { get; set; } = "";
		/// <summary>
		/// 产品
		/// </summary>
		public string ItemNo { get; set; }
		/// <summary>
		/// 工单
		/// </summary>
		public string LotNo { get; set; }

		/// <summary>
		/// 当前环节
		/// </summary>
		public string CurrNodeName { get; set; }

		/// <summary>
		/// 1:处理中 2：已结案 3：审批中 4：审批完成
		/// </summary>
		public int CurrStatus { get; set; } = -1;
	}

    public class SpecialFormSearchDto : ReworkBillSearchDto
    {
        /// <summary>
        /// 申请工序
        /// </summary>
        public string ApplyProcessName { get; set; }
        /// <summary>
        /// 缺陷名称
        /// </summary>
        public string NgName { get; set; }
        /// <summary>
        /// 周期
        /// </summary>
        public string Cycle { get; set; }
    }

	public class StopProdNoticeSearchDto : ReworkBillSearchDto
	{
		/// <summary>
		/// 发生工序
		/// </summary>
		public string OccurProcessName { get; set; }
		/// <summary>
		/// 停机种类
		/// </summary>
		public string Category { get; set; }
		/// <summary>
		/// 停机说明
		/// </summary>
		public string StopDesc { get; set; }
	}

	public class EffectPreventiveSearchDto : ReworkBillSearchDto
	{
		/// <summary>
		/// 发布部门
		/// </summary>
		public string InitDeptNo { get; set; }
		/// <summary>
		/// 接受部门
		/// </summary>
		public string ReceDeptNo { get; set; }

		/// <summary>
		/// 发送地点
		/// </summary>
		public string OccurredPlace { get; set; }
        /// <summary>
        /// 缺陷级别
        /// </summary>
        public string DefectiveClass { get; set; }
    }

	
}
