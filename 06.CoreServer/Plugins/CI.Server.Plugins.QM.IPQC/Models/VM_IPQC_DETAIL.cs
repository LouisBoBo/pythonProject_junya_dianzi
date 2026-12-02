using CI.Server.Infrastructure;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [SugarTable("VM_IPQC_DETAIL")]
    public class VM_IPQC_DETAIL : ModelBase
    {
        /// <summary>
        /// 检验ID
        /// </summary>
        public long CINSPECTION_RECORD_ID { get; set; }
        /// <summary>
        /// 检验日期
        /// </summary>
        public string CINSPECT_DATE { get; set; }
        /// <summary>
        /// 检验时间
        /// </summary>
        public string CINSPECT_TIME { get; set; }
        /// <summary>
        /// 检验数量
        /// </summary>
        public int CINSPECT_QTY { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUST_CODE { get; set; }
        /// <summary>
        /// 产品型号（含版本号）
        /// </summary>
        public string CFULL_ITEM_NO { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string CITEM_VERSION { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>

        public string CTEMPLATE_ITEM_CODE { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string CTEMPLATE_ITEM_NAME { get; set; }
        /// <summary>
        /// 项目值
        /// </summary>
        public string CINPUT_VALUE { get; set; }

        /// <summary>
        /// 项目判定结果
        /// </summary>
        public  string CITEM_RESULT { get; set; }

        /// <summary>
        /// 检验判定结果
        /// </summary>
        public  string CRESULT { get; set; }

        /// <summary>
        /// 检验员
        /// </summary>
        public string CDISPLAY_NAME { get; set; }

        /// <summary>
        /// 审核员
        /// </summary>
        public  string CCHECK_USER_NAME { get; set; }

        /// <summary>
        /// 班次
        /// </summary>
        public string CSHIFT { get; set; }

        public string 主表备注 { get; set; }
    }
}