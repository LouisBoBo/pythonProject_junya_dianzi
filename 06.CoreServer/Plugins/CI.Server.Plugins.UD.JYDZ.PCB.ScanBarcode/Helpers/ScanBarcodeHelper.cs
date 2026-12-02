using CI.Base.Core;
using SqlSugar;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Helpers
{
    public class ScanBarcodeHelper
    {
        ISqlSugarClient _db;

        public void InitSqlSugarClient(ISqlSugarClient db)
        {
            _db = db;
        }

        public string GetPara(string lotNo, string type)
        {
            string para = "";
            string hex = "0123456789ABCDEFGHJKLMNRSTUVWXYZ";

            string[] lotStr = lotNo.Split('-');
            if (lotStr.Length != 4) return "";
            if (lotStr[0].Length < 3)
            {
                return "";
            }
            else
            {
                int tmpLotSequence = 0;
                if (int.TryParse(lotStr[0].Substring(lotStr[0].Length - 3, 3), out tmpLotSequence))
                {
                    if (tmpLotSequence < hex.Length)
                    {
                        para += CommonConstants.SEPARATOR[0] + "%FP_LOT%" + "|" + hex[tmpLotSequence - 0].ToString();
                    }
                }
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_02%" + "|" + lotStr[0].Substring(lotStr[0].Length - 2, 2);
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_2%" + "|" + lotStr[0].Substring(lotStr[0].Length - 2, 2);
            }

            int tmpLotQty = 0;
            if (int.TryParse(lotStr[2], out tmpLotQty))
            {
                string tmpStr = "000" + tmpLotQty.ToString();
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_QTY%" + "|" + tmpStr.Substring(tmpStr.Length - 2, 2);
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_QTY_3%" + "|" + tmpStr.Substring(tmpStr.Length - 3, 3);
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_QTY_1%" + "|" + tmpStr.Substring(tmpStr.Length - 1, 1);
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_QTY_4%" + "|" + tmpStr.Substring(tmpStr.Length - 4, 4);
            }

            int tmpLotIndex = 0;
            if (int.TryParse(lotStr[3].Replace('A', ' ').Replace('B', ' ').Replace('C', ' ').Trim(), out tmpLotIndex))
            {
                string tmpStr = "000" + tmpLotIndex.ToString();

                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_INDEX%" + "|" + tmpStr.Substring(tmpStr.Length - 2, 2);
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_INDEX_3%" + "|" + tmpStr.Substring(tmpStr.Length - 3, 3);
                para += CommonConstants.SEPARATOR[0] + "%FP_LOT_INDEX_4%" + "|" + tmpStr.Substring(tmpStr.Length - 4, 4);
            }

            lotNo = GetLotNo(lotNo);

            // 统计以lotNo开头的所有pnl数量（考虑拆单 2023-11-18 jgl ）
            DataTable dt = _db.Ado.GetDataTable(string.Format(@"SELECT COUNT('X')+1 CNT  FROM ( SELECT 'x' CNT  FROM TBL_BD_LOT_BARCODE WHERE CLOT_ID like '{0}%'  AND CTYPE='{1}' GROUP BY CBARCODE_LOT ) T ", lotNo, type));
            if (dt.Rows.Count > 0)
            {
                string tmpStr = $"000{dt.Rows[0]["CNT"]}";
                string tmpStr1 = tmpStr;

                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_COUNT%" + "|" + tmpStr;
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX%" + "|" + tmpStr.Substring(tmpStr.Length - 2, 2);
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX_3%" + "|" + tmpStr.Substring(tmpStr.Length - 3, 3);
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX_3_10%" + "|" + tmpStr1.Substring(tmpStr1.Length - 3, 3);
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX_4%" + "|" + tmpStr.Substring(tmpStr.Length - 4, 4);
            }
            else
            {
                string tmpStr = "0001";

                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_COUNT%" + "|" + tmpStr;
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX%" + "|" + tmpStr.Substring(tmpStr.Length - 2, 2);
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX_3%" + "|" + tmpStr.Substring(tmpStr.Length - 3, 3);
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX_3_10%" + "|" + tmpStr.Substring(tmpStr.Length - 3, 3);
                para += CommonConstants.SEPARATOR[0] + "%FP_PNL_INDEX_4%" + "|" + tmpStr.Substring(tmpStr.Length - 4, 4);
            }

            return para;
        }

        public string GetLotNo(string lotNo)
        {
            string lastLetter = lotNo[lotNo.Length - 1].ToString();

            if (("ABCDEFGHIJKLMNOPQRSTUVWXYZ").IndexOf(lastLetter) >= 0)
            {
                lotNo = lotNo.Substring(0, lotNo.Length - 1);
            }
            return lotNo;
        }

        public string GetPNL(string lot, int qty)
        {
            string qtyString = "";
            try
            {
                if (lot == "220508014-00-2-2") qty = qty + 100;
                if (lot == "220508014-00-2-1") qty = qty + 100;
                if (lot == "220508007-00-2-1") qty = qty + 100;
                if (lot == "220607029-0-1-1") qty = 0;
                string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

                if (qty < 100)
                {
                    qtyString = qty.ToString();
                }
                else
                {
                    int dif = qty - 100;
                    int mod = dif % 10;
                    int div = qty / 10;
                    qtyString = chars[div - 10].ToString() + mod.ToString();
                }
            }
            catch
            {
                qtyString = "1";
            }

            return qtyString;
        }

        public int GetBarcodeLen(long itemID, long ruleType)
        {
            int len = 0;
            DataTable dt = _db.Ado.GetDataTable(string.Format(@"SELECT T1.CLEN FROM TBL_BD_RULE T1
                                                        LEFT JOIN TBL_BD_ITEM_RULE T2 ON T1.CID = T2.CRULE_ID
                                                        WHERE T2.CITEM_ID = '{0}' AND T2.CITEM_RULE_TYPE = '{1}'", itemID, ruleType));
            if (dt.Rows.Count > 0)
            {
                len = Convert.ToInt32(dt.Rows[0]["CLEN"].ToString());
            }

            if (len < 1)
            {
                throw new Exception("未配置打码数量");
            }
            return len;
        }

        public string ChangeCode(string code, int index)
        {
            code = FPSETU4(code, index);
            return FPYEAR(code);
        }

        public string FPYEAR(string str)
        {
            string tmpStr = "ABCDEFGHJKLMNPQRSTUVWXY";
            return str.Replace(CommonConstants.SEPARATOR + "{FPYEAR}" + CommonConstants.SEPARATOR, tmpStr[DateTime.Now.Year - 2010].ToString());
        }

        public string FPSETU4(string str, int index)
        {
            string rst = str;
            if (str.Contains("{SET_U4}"))
            {
                string tmpStr = "0123456789ABCDEFGHJKLMNPRSTVWXYZ";
                rst = str.Replace(CommonConstants.SEPARATOR + "{SET_U4}" + CommonConstants.SEPARATOR, tmpStr[index].ToString().PadLeft(4, '0'));
            }
            return rst;
        }

        public string RLot(string str, string lotNo)
        {
            string hex = "0123456789ABCDEFGHJKLMNRSTUVWXYZ";
            string[] lotStr = lotNo.Split('-');
            if (lotStr.Length != 4) return str;
            if (lotStr[0].Length < 3)
            {
                return str;
            }
            else
            {
                int tmpLotSequence = 0;
                if (int.TryParse(lotStr[0].Substring(lotStr[0].Length - 3, 3), out tmpLotSequence))
                {
                    if (str.Contains(CommonConstants.SEPARATOR + "{FP_LOT_36}" + CommonConstants.SEPARATOR))
                    {
                        hex = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                        str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_36}" + CommonConstants.SEPARATOR, hex[tmpLotSequence - 0].ToString());
                    }
                    else if (str.Contains(CommonConstants.SEPARATOR + "{FP_LOT}" + CommonConstants.SEPARATOR))
                    {
                        str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT}" + CommonConstants.SEPARATOR, hex[tmpLotSequence - 0].ToString());
                    }
                }
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_02}" + CommonConstants.SEPARATOR, lotStr[0].Substring(lotStr[0].Length - 2, 2));
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_2}" + CommonConstants.SEPARATOR, lotStr[0].Substring(lotStr[0].Length - 2, 2));

            }
            int tmpLotQty = 0;

            int codeCount = 0;
            if (int.TryParse(lotStr[2], out tmpLotQty))
            {
                string tmpStr = "000" + tmpLotQty.ToString();
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_QTY}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 2, 2));
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_QTY_3}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 3, 3));
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_QTY_1}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 1, 1));
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_QTY_4}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 4, 4));
            }
            int tmpLotIndex = 0;
            if (int.TryParse(lotStr[3].Replace('A', ' ').Replace('B', ' ').Replace('C', ' ').Trim(), out tmpLotIndex))
            {
                string tmpStr = "000" + tmpLotIndex.ToString();
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_INDEX}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 2, 2));
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_INDEX_3}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 3, 3));
                str = str.Replace(CommonConstants.SEPARATOR + "{FP_LOT_INDEX_4}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 4, 4));
            }
            if (str.Contains("FP_PNL_INDEX"))
            {
                lotNo = GetLotNo(lotNo);
                // 统计以lotNo开头的所有pnl数量（考虑拆单 2023-11-18 jgl ）
                DataTable dt = _db.Ado.GetDataTable(string.Format(@"SELECT COUNT('X')+1 CNT  FROM ( SELECT 'x' CNT  FROM TBL_BD_LOT_BARCODE WHERE CLOT_ID like '{0}%'   AND CTYPE='SET' GROUP BY CBARCODE_LOT ) T ", lotNo));
                if (dt.Rows.Count > 0)
                {
                    // 重码特殊处理
                    //230307016-00-3-1，230310010-00-3-1 
                    codeCount = Convert.ToInt32(dt.Rows[0]["CNT"].ToString());

                    if (lotNo == "230310010-00-3-1" && codeCount <= 1)
                    {
                        // 该工单编码规则与其他的产品的编码规则一样，需特殊处理
                        codeCount = 30;
                    }

                    string tmpStr = "";
                    if (str.Contains("FP_PNL_INDEX_3_10"))
                    {
                        tmpStr = "000" + GetPNL10(codeCount);
                    }
                    else
                    {
                        tmpStr = "000" + GetPNL(lotNo, codeCount);
                    }
                    str = str.Replace(CommonConstants.SEPARATOR + "{FP_PNL_INDEX}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 2, 2));
                    str = str.Replace(CommonConstants.SEPARATOR + "{FP_PNL_INDEX_3}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 3, 3));
                    str = str.Replace(CommonConstants.SEPARATOR + "{FP_PNL_INDEX_3_10}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 3, 3));
                    str = str.Replace(CommonConstants.SEPARATOR + "{FP_PNL_INDEX_4}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 4, 4));
                }
            }

            if (str.Contains("FP_ITEM_PNL_INDEX"))
            {
                string tmpSql = string.Format(@"
           	                SELECT COUNT('X')+1 CNT   FROM (
                            SELECT 'x' CNT FROM TBL_BD_LOT_BARCODE  
			                WHERE CDATETIME_CREATED BETWEEN '{0}' AND '{1}' AND CLOT_ID IN (
			                SELECT T1.CORDER_NO FROM TBL_MO T1
			                LEFT JOIN TBL_MO T2 ON T1.CITEM_ID =T2.CITEM_ID 
			                WHERE T2.CORDER_NO='{2}'
			                ) AND CTYPE='SET' GROUP BY CBARCODE_LOT ) T ", DateTime.Now.ToShortDateString(), DateTime.Now.AddDays(1).ToShortDateString(), lotNo);
                DataTable dt1 = _db.Ado.GetDataTable(tmpSql);
                if (dt1.Rows.Count > 0)
                {
                    string tmpStr = "000" + dt1.Rows[0]["CNT"].ToString();
                    str = str.Replace(CommonConstants.SEPARATOR + "{FP_ITEM_PNL_INDEX}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 2, 2));
                    str = str.Replace(CommonConstants.SEPARATOR + "{FP_ITEM_PNL_INDEX_3}" + CommonConstants.SEPARATOR, tmpStr.Substring(tmpStr.Length - 3, 3));
                }
            }
            if (str.Contains("HW_LOT"))
            {
                DataTable dt = _db.Ado.GetDataTable(string.Format(@"
         	                SELECT WORK_ORDER_NUMBER 流程卡号,customer_part_desc 客户型号,CUSTOMER_PART_NUMBER 本厂型号,CP_REV 版本号,CUST_CODE 客户代码,ABBR_NAME 客户简称,
                            RELEASE_DATE 作业单发放日期,QTY_BACKLOG 现有数量,PANELS pnl数,SO_NO 订单号,DEPT_CODE 工序代码,DEPT_NAME 工序名称,PROD_STATUS 作业单状态,
                            MANU_PART_NUMBER 子部件,pnl_size pnl尺寸,customer_matl_desc 客户物料号,cust_inv_name 客户物料名称,fin_customer_name 终端客户名称,
                            fin_customer_part_desc 终端客户型号,fin_customer_matl_desc 终端客户物料号,lot_ID LOTID FROM [192.168.7.240].ESL.dbo.V_KMERP_WIPINFO WHERE CUST_CODE = '395'
                            AND WORK_ORDER_NUMBER ='{0}' ", lotNo));
                if (dt.Rows.Count > 0)
                {
                    str = str.Replace(CommonConstants.SEPARATOR + "{HW_LOT}" + CommonConstants.SEPARATOR, dt.Rows[0]["LOTID"].ToString());
                }
            }

            return str;
        }

        /// <summary>
        /// 10进制pnl序号
        /// </summary>
        /// <param name="qty"></param>
        /// <returns></returns>
        public string GetPNL10(int qty)
        {
            if (qty > 999)
            {
                throw new Exception("条码生成错误：pnl数已超过999");
            }
            return qty.ToString();
        }

        public string RPNL(string str, string newStr)
        {
            if (newStr.Contains("PNL"))
            {
                return str.Replace(CommonConstants.SEPARATOR + "{PNL}" + CommonConstants.SEPARATOR, newStr.Replace("PNL", "").Trim());
            }
            return str;
        }

        public string RSetTotal(string str, int len)
        {
            if (str.Contains("FP_SET_TOTAL"))
            {
                string tmpStr = str;
                tmpStr = tmpStr.Replace("¤{FP_SET_TOTAL}¤", "").Trim();

                string tmpPnlCount = tmpStr.Substring(tmpStr.Length - 5, 3);
                int pnlCount = Convert.ToInt32(tmpPnlCount);

                string code = "0000" + GetCode((pnlCount * len));
                code = code.Substring(code.Length - 3, 3);

                return str.Replace(CommonConstants.SEPARATOR + "{FP_SET_TOTAL}" + CommonConstants.SEPARATOR, code);
            }
            return str;
        }

        public string GetCode(int Start)
        {
            string _chars = "0123456789ABCDEFGHJKLMNPQRSTUVWXYZ";
            string value = "";
            int decvalue = Start;
            int n = 0;
            if (decvalue == 0) return new string(new char[] { _chars[0] });
            int tmpDecvalue = decvalue;
            while (decvalue > 0)
            {
                tmpDecvalue = decvalue;
                n = decvalue % _chars.Length;
                value = _chars[n] + value;
                decvalue = decvalue / _chars.Length;
                if (tmpDecvalue == decvalue) return "SNERROR";
            }
            return value;
        }

        public string ChangeTimeStamp19700101(string str)
        {
            if (str.Contains("TIME_STAMP_1970101"))
            {
                // 取1970-1-1起始时间戳
                string timeStamp = GetTimeStampFrom1970(DateTime.Today);
                str = str.Replace(CommonConstants.SEPARATOR + "{TIME_STAMP_1970101}" + CommonConstants.SEPARATOR, timeStamp);

                str = str.PadLeft(3, '3');
            }
            return FPYEAR(str);
        }

        string GetTimeStampFrom1970(DateTime produceDate)
        {
            DateTime startDate = DateTime.Parse("1970-01-01");
            int days = (produceDate - startDate).Days;
            // 转化为34进制
            string timeStr = GetCode(days);
            return timeStr;
        }

        public string RSet(string str, string newStr)
        {
            str = str.Replace(CommonConstants.SEPARATOR + "{SET_GN4J}" + CommonConstants.SEPARATOR, newStr);
            return str.Replace(CommonConstants.SEPARATOR + "{SET}" + CommonConstants.SEPARATOR, newStr);
        }

        public string RSetL(string str, string newStr)
        {
            return str.Replace(CommonConstants.SEPARATOR + "{SETL}" + CommonConstants.SEPARATOR, newStr.Substring(0, newStr.Length - 1));
        }

        public string RSetGN4J(string str)
        {
            string tmpStr = "";
            if (str.Length != 14) return str;
            if (str.Substring(0, 4) != "GN4J")
            {
                return str;
            }
            tmpStr = "N4" + str.Substring(4);
            return tmpStr;
        }

        public bool CheckHasChinseLetter(string barcode)
        {
            bool hasFlag = System.Text.RegularExpressions.Regex.IsMatch(barcode, "[^\x00-\xff]");
            return hasFlag;
        }

        public static DateTime GetWorkDate(DateTime date)
        {
            DateTime workDate = date;
            if (date.Hour < 8)
            {
                workDate = date.AddDays(-1);
            }
            return new DateTime(workDate.Year, workDate.Month, workDate.Day);
        }

        public static string GetShiftNo(DateTime date)
        {
            string shiftNo = "A";
            if (date.Hour < 8 || date.Hour >= 20)
            {
                shiftNo = "B";
            }
            return shiftNo;
        }

        /// <summary>
        /// 获取当前周期
        /// </summary>
        /// <param name="date">日期时间(为空时取当前时间)</param>
        /// <param name="format">周期格式(默认:YYWW)</param>
        public static string GetCurrentCycle(DateTime? date = null, string format = "YYWW")
        {
            if (date == null)
            {
                date = DateTime.Now;
            }

            GregorianCalendar calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);

            int week;
            if (format?.ToUpper() == "WWYY")
            {
                week = calendar.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                return $"{week:D2}{DateTime.Now:yy}";
            }

            week = calendar.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            return $"{DateTime.Now:yy}{week:D2}";
        }

        public static void IsValidPeriodFormat(string input)
        {
            // 正则表达式: ^\d{2}\d{2}$
            // 解释:
            // ^ 开始
            // \d{2} 两位数字
            // \d{2} 再两位数字
            // $ 结束
            var regex = new Regex(@"^\d{2}\d{2}$");

            if (!regex.IsMatch(input))
            {
                throw new PcbException($"输入 '{input}' 不符合格式要求（YYWW），应为四位数字。");
            }

            // 提取年份和周数部分
            int yearPart = int.Parse(input.Substring(0, 2));
            int weekPart = int.Parse(input.Substring(2, 2));

            // 年份检查（假设年份范围是 00 到 99）
            // 这里可以根据实际需求调整范围
            if (yearPart < 0 || yearPart > 99)
            {
                throw new PcbException($"输入 '{input}' 的年份部分 '{yearPart}' 不在有效范围 00-99");
            }

            // 检查周数是否在有效范围内
            if (weekPart < 1 || weekPart > 53)
            {
                throw new PcbException($"输入 '{input}' 的周数部分 '{weekPart}' 不在有效范围 1-53");
            }
        }
    }
}
