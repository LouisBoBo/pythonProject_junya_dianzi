using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace CI.Server.Plugins.UD.JYDZ
{
    public class StringHelper
    {
        public static string ReplaceSpaceLetter(string content,string replaceStr)
        {
            return new Regex("[\\s]+").Replace(content, replaceStr);            
        }

        public static string ReplaceHTControlLetter(string content, string replaceStr)
        {
            return new Regex("[\\u0009]").Replace(content, replaceStr);
        }

        /// <summary>
        /// 判断一个字符串是否是整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsInt(string s)
        {
            string pattern = @"^([+-])?[1-9]\d*$";
            return System.Text.RegularExpressions.Regex.IsMatch(s, pattern);
        }

        /// <summary>
        /// 判断一个字符串是否是正整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsPositiveInt(string s)
        {
            string pattern = @"^[1-9]\d*$";
            return System.Text.RegularExpressions.Regex.IsMatch(s, pattern);
        }

        /// <summary>
        /// 判断一个字符串是否是负整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsNegativeInt(string s)
        {
            string pattern = @"^-[1-9]\d*$";
            return System.Text.RegularExpressions.Regex.IsMatch(s, pattern);
        }

        /// <summary>
        /// 验证正负浮点数
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static bool IsDouble(string val)
        {
            string regexText = @"^([+-])?[1-9]\d*\.\d*|-0\.\d*[1-9]\d*$";
            Regex reg = new Regex(regexText, RegexOptions.None);
            bool isFloat = reg.IsMatch(val);
            return isFloat;
        }

        /// <summary>
        /// 验证正浮点数
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static bool IsPositiveDouble(string val)
        {
            string regexText = @"^[1-9]\d*\.\d*|0\.\d*[1-9]\d*$";
            Regex reg = new Regex(regexText, RegexOptions.None);
            bool isFloat = reg.IsMatch(val);
            return isFloat;
        }

        /// <summary>
        /// 验证负浮点数
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static bool IsNegativeDouble(string val)
        {
            string regexText = @"^-[1-9]\d*\.\d*|-0\.\d*[1-9]\d*$";
            Regex reg = new Regex(regexText, RegexOptions.None);
            bool isFloat = reg.IsMatch(val);
            return isFloat;
        }

        /// <summary>
        /// 判断一个字符串是否为合法数值，包括正整数、浮点数
        /// </summary>
        /// <param name="val">字符串</param>
        /// <returns></returns>
        public static bool IsPositiveNumber(string val)
        {
            string regexText = @"^(\+)?\d+(\.\d+)?$";
            Regex reg = new Regex(regexText, RegexOptions.None);
            bool isFloat = reg.IsMatch(val);
            return isFloat;
        }

        /// <summary>
        /// 判断一个字符串是否为合法数值，包括正负整数、浮点数
        /// </summary>
        /// <param name="val">字符串</param>
        /// <returns></returns>
        public static bool IsNumber(string val)
        {
            string regexText = @"^(\-|\+)?\d+(\.\d+)?$";
            Regex reg = new Regex(regexText, RegexOptions.None);
            bool isFloat = reg.IsMatch(val);
            return isFloat;
        }

        public static string RemoveCtrl(string val)
        {
            string newStr = Regex.Replace(val, @"[\r\n]", "");
            return newStr;
        }
        /// <summary>
        /// 判断一个字符串是否为合法数字(指定整数位数和小数位数)
        /// </summary>
        /// <param name="s">字符串</param>
        /// <param name="precision">整数位数</param>
        /// <param name="scale">小数位数</param>
        /// <returns></returns>
        public static bool IsNumber(string s, int precision, int scale)
        {
            if ((precision == 0) && (scale == 0))
            {
                return false;
            }
            string pattern = @"(^\d{1," + precision + "}";
            if (scale > 0)
            {
                pattern += @"\.\d{0," + scale + "}$)|" + pattern;
            }
            pattern += "$)";
            return System.Text.RegularExpressions.Regex.IsMatch(s, pattern);
        }

        /// <summary>
        /// 是否为日期型字符串
        /// </summary>
        /// <param name="StrSource">日期字符串(2008-05-08)</param>
        /// <returns></returns>
        public static bool IsDate(string StrSource)
        {
            return Regex.IsMatch(StrSource, @"^((((1[6-9]|[2-9]\d)\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\d|3[01]))|(((1[6-9]|[2-9]\d)\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\d|30))|(((1[6-9]|[2-9]\d)\d{2})-0?2-(0?[1-9]|1\d|2[0-9]))|(((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");
        }

        /// <summary>
        /// 是否为时间型字符串
        /// </summary>
        /// <param name="source">时间字符串(15:00:00)</param>
        /// <returns></returns>
        public static bool IsTime(string StrSource)
        {
            if(StrSource.Length <=5)
            {
                StrSource = $"{StrSource}:00";
            }
            return Regex.IsMatch(StrSource, @"^(20|21|22|23|[0-1]?\d):[0-5]?\d:[0-5]\d$");
        }

        public static string GetNumericFromString(string strVal)
        {
            string tmp = System.Text.RegularExpressions.Regex.Match(strVal, @"\d+\.?\d*").Value;
            return tmp;
        }

        public static string[] GetNumericArrFromString(string strVal)
        {
            Regex reg = new Regex(@"\d+\.?\d*");
            var matches = reg.Matches(strVal);
            List<string> list = new List<string>();
            foreach (var item in matches)
            {
                list.Add(item.ToString());
            }

            return list.ToArray();
        }

        /// <summary>
        /// 是否为日期+时间型字符串
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsDateTime(string StrSource)
        {
            bool flag = Regex.IsMatch(StrSource, @"^(((((1[6-9]|[2-9]\d)\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\d|3[01]))|(((1[6-9]|[2-9]\d)\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\d|30))|(((1[6-9]|[2-9]\d)\d{2})-0?2-(0?[1-9]|1\d|2[0-8]))|(((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-)) (20|21|22|23|[0-1]?\d):[0-5]?\d:[0-5]?\d)$");
            return flag;
        }

    }
}
