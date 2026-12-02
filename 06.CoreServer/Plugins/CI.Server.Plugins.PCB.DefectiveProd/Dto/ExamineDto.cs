namespace CI.Server.Plugins.PCB.DefectiveProd
{
    public class ExamineDto
    {
        /// <summary>
        /// 业务表单id
        /// </summary>
        public long  Id { get; set; }

        /// <summary>
        /// 节点ID
        /// </summary>
        public long NodeId { get; set; }
        /// <summary>
        /// 节点名称
        /// </summary>
        public string NodeName { get; set; }

        /// <summary>
        /// 1:同意 2：退回
        /// </summary>
        public int DealResult { get; set; } = 1;

        /// <summary>
        /// 处理意见
        /// </summary>
        public string DealContent { get; set; } = "";

        /// <summary>
        /// 处理人ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 处理人姓名
        /// </summary>

        public string  RealName { get; set; }

        /// <summary>
        /// 是否是退回节点
        /// </summary>
        public bool IsReturnNode { get; set; }=false;

        /// <summary>
        /// 退回节点ID
        /// </summary>
        public long  ReturnNodeId { get; set; }

        /// <summary>
        /// 指派人
        /// </summary>
        public VM_ROLE_EMP NextDealEmp { get; set; }


    }

    public class ExamineBillDto:ExamineDto
    {
        /// <summary>
        /// 退回到指定的节点
        /// </summary>
        public string ToNodeName { get; set; }

        /// <summary>
        /// 计划完成时间(目前只用于计划经理会签流程节点)
        /// </summary>
        public DateTime dateTime { get; set; }

        /// <summary>
        /// 01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
        /// </summary>
        public string Kind  { get; set; }

        /// <summary>
        /// 是否总经理审批
        /// </summary>
        public bool IsNeedManagerAudit { get; set; }
    }

    public class DefectiveExamineDto
    {
       public  List<TBL_QC_DEFECTIVE_EXAMINE> ExamineList { get; set; }
        public List<TBL_QC_DEAL_NODE> NodeList { set; get; }
    }


    

}
