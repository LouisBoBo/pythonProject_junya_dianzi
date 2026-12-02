using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula.Functions;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Bll
{
    /// <summary>
    /// 二维码生成类
    /// </summary>
    public class BarcodeHelper
    {
        /// <summary>
        /// 小米内包
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string XIAOMI_INNER_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"MI;{pkgInfo.CSEQ_NUMBER};{pkgInfo.CPN};{pkgInfo.CFULL_ITEM};{pkgInfo.CCUSTOMER_ITEM_NO};{pkgInfo.CCYCLE_DATE};{pkgInfo.CCYCLE};{pkgInfo.CQTY};";
        }
        /// <summary>
        /// 小米外箱
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string XIAOMI_OUT_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"{pkgInfo.CSEQ_NUMBER}|{pkgInfo.CPN}|{pkgInfo.CCYCLE}|{pkgInfo.CFULL_ITEM}|{pkgInfo.CCUSTOMER_ITEM_NO}|{pkgInfo.CQTY}|{pkgInfo.CCYCLE_DATE}|N/A|JUNYA|103091|COMMON|N/A|CN|5|N/WNU|PCB{pkgInfo.CCUSTOMER_MODEL}";
        }
        /// <summary>
        /// 富创通内外箱
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string FUCHUANGTONG_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"{pkgInfo.CCUSTOMER_ITEM_NO}#{pkgInfo.CCUSTOMER_MODEL}#{pkgInfo.CCYCLE_DATE}#{pkgInfo.CQTY}#{pkgInfo.CFULL_ITEM}#{pkgInfo.CBAOZHIQI}#M0001#{pkgInfo.CPO_NUMBER}#{pkgInfo.CSEQ_NUMBER}";
        }
        /// <summary>
		/// 海康
		/// </summary>
		/// <param name="pkgInfo"></param>
		/// <returns></returns>
        public static string HAIKANG_PKG_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"{pkgInfo.CSEQ_NUMBER}{pkgInfo.CCUSTOMER_ITEM_NO}{pkgInfo.CCUSTOMER_ITEM_NO}0000109808000000{pkgInfo.CFMT_TEN_QTY}";
        }

        /// <summary>
        /// 拓竹内外箱
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string TUOZHU_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"1891221;{pkgInfo.CCUSTOMER_ITEM_NO};{pkgInfo.CQTY};{pkgInfo.CCYCLE};{pkgInfo.DAY_TIME};{pkgInfo.CSEQ_NUMBER}";
            //return $@"1891221{pkgInfo.CCUSTOMER_MODEL};{pkgInfo.CQTY};{pkgInfo.CCYCLE};20251224;{pkgInfo.CSEQ_NUMBER}";
        }
        /// <summary>
        /// 通用条码
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string Default(VM_PACKAGE pkgInfo)
        {
            return $@"{pkgInfo.CCUSTOMER_MODEL};{pkgInfo.CCUSTOMER_ITEM_NO};{pkgInfo.CFULL_ITEM};{pkgInfo.CCYCLE};{pkgInfo.CQTY};{pkgInfo.CCYCLE_DATE};{pkgInfo.CSEQ_NUMBER}";
        }
        /// <summary>
        /// 正文条码
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string ZHENGWEN_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"R{pkgInfo.CSEQ_NUMBER}||P{pkgInfo.CCUSTOMER_ITEM_NO}||L{pkgInfo.CFULL_ITEM}||D{pkgInfo.CCYCLE_DATE}||Q{pkgInfo.CQTY}";
        }

        /// <summary>
        /// 佳世达内外包标签
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string JIASHIDA_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"L0000{pkgInfo.CCYCLE}{pkgInfo.CFULL_ITEM};E{pkgInfo.DAY_TIME} 0180;B{pkgInfo.CCUSTOMER_ITEM_NO}51952{pkgInfo.DAY_TIME}{pkgInfo.CQTY};{pkgInfo.CSEQ_NUMBER}";
        }
        /// <summary>
        /// 感臻客户标签
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>
        public static string GANZHEN_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"{pkgInfo.CCUSTOMER_ITEM_NO};{pkgInfo.CSEQ_NUMBER};{pkgInfo.CCUSTOMER_MODEL};{pkgInfo.CQTY};;Junya;{pkgInfo.CFULL_ITEM}
;{pkgInfo.CCYCLE};{pkgInfo.CSALES_ORDER};CHINA";
        }

        /// <summary>
        /// 万集内箱标签
        /// </summary>
        /// <param name="pkgInfo"></param>
        /// <returns></returns>WANJI_SEQ
        public static string WANJI_BARCODE(VM_PACKAGE pkgInfo)
        {
            return $@"{pkgInfo.CSEQ_NUMBER}&130711&{pkgInfo.CCUSTOMER_ITEM_NO}&{pkgInfo.CQTY}&&{DateTime.Now.ToString("yyyy-MM-dd")}&{pkgInfo.CCYCLE}&&&";
        }
    }
}
