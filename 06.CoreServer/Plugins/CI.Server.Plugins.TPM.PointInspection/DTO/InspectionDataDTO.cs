namespace CI.Server.Plugins.TPM.PointInspection.DTO
{
    public class InspectionDataDTO
    {
        /// <summary>
        /// 车间
        /// </summary>
        public string wcNo { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime time { get; set; }
        /// <summary>
        /// 0：白班，1：晚班
        /// </summary>
        public int classes { get; set; }
        ///// <summary>
        ///// 0：9点或21点前，1：10:30或22:30前生产确认情况，2：12点或24点前品质确认情况
        ///// </summary>
        //public int timeType { get; set; }
        /// <summary>
        /// 0：全部，1：生产确认，:2：品质确认
        /// </summary>
        public int[] types { get; set; }
        /// <summary>
        /// 点检情况，0：全部，1：已点检，2：未点检
        /// </summary>
        public int inspectionType { get; set; }
        /// <summary>
        /// 0：全部，1：已确认，2：未确认
        /// </summary>
        public int productionType { get; set; }
        /// <summary>
        /// 0：全部，1：需要确认，2：已确认，3：未确认
        /// </summary>
        public int pzType { get; set; }

    }
}
