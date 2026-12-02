namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    public class CutGrindDto
    {
    }

    public  class CutGrind_HSDto
    {
        /// <summary>
        /// lot卡号
        /// </summary>
        public string lotId { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string prNo { get; set; }
        /// <summary>
        /// 板长
        /// </summary>
        public string sizeLength { get; set; }
        /// <summary>
        /// 板宽
        /// </summary>
        public string sizeWidth { get; set; }
        /// <summary>
        /// 靶孔到边
        /// </summary>
        public string sizeDistance { get; set; }
        /// <summary>
        /// 防呆孔距
        /// </summary>
        public string positioningToFool { get; set; }
        /// <summary>
        /// 板厚
        /// </summary>
        public string thickness { get; set; }
        /// <summary>
        /// 板厚上限
        /// </summary>
        public string upperLimit { get; set; }
        /// <summary>
        /// 板厚下限
        /// </summary>
        public string lowerLimit { get; set; }
        /// <summary>
        /// 主靶长
        /// </summary>
        public string pitchRow { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string Count { get; set; }

        /// <summary>
        /// 翻转标记："1"-翻转，"0"-不翻转
        /// </summary>
        public string MackFlag { get; set; }
    }
}
