namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class UploadRecordRelationship_Args
    {
        /// <summary>
        /// 内层条码
        /// </summary>
        public string firstPNLCode { get; set; }
        /// <summary>
        /// 外层条码
        /// </summary>
        public string outerCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pn { get; set; }
    }
}
