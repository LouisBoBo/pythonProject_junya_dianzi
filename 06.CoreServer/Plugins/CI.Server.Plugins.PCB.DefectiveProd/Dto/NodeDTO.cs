namespace CI.Server.Plugins.PCB.DefectiveProd.Dto
{
    public class NodeDTO
    {
        public long CID { get; set; }
        /// <summary>
        /// 节点名称
        /// </summary>
        public string NODE_NAME { get; set; }
        /// <summary>
        /// 节点值
        /// </summary>
        public string NODE_VALUE { get; set; }
    }
}
