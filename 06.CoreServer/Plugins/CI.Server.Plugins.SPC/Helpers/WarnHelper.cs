namespace CI.Server.Plugins.SPC
{
    public class WarnHelper
    {
        /// <summary>
        /// 根据达成状态获取表达式
        /// </summary>
        /// <param name="expression">成状态获</param>
        public static List<object> GetExpressionByStatus(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return null;
            }
            var numbers = new List<object> { "", 0.0, 0.0, "" };

            if (expression.StartsWith("≥") || expression.StartsWith(">="))
            {
                numbers[0] = ">=";
                var values = expression.Split(new[] { "≥", ">=", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    numbers[1] = Convert.ToDouble(values[0]);
                }
                return numbers;
            }
            if (expression.StartsWith("≤") || expression.StartsWith("<="))
            {
                numbers[0] = "<=";
                var values = expression.Split(new[] { "≤", "<=", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    numbers[1] = Convert.ToDouble(values[0]);
                }
                return numbers;
            }
            if (expression.StartsWith("＞") || expression.StartsWith(">"))
            {
                numbers[0] = ">";
                var values = expression.Split(new[] { "＞", ">", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    numbers[1] = Convert.ToDouble(values[0]);
                }
                return numbers;
            }
            if (expression.StartsWith("＜") || expression.StartsWith("<"))
            {
                numbers[0] = "<";
                var values = expression.Split(new[] { "＜", "<", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    numbers[1] = Convert.ToDouble(values[0]);
                    if (expression.Contains("%"))
                    {
                        numbers[3] = "%";
                    }
                }
                return numbers;
            }
            if (expression.Contains("~"))
            {
                numbers[0] = "~";
                var values = expression.Split(new[] { "~", "%" }, StringSplitOptions.RemoveEmptyEntries);
                numbers[1] = Convert.ToDouble(values[0]);
                numbers[2] = Convert.ToDouble(values[1]);
                if (expression.Contains("%"))
                {
                    numbers[3] = "%";
                }
                return numbers;
            }
            if (expression.Contains("-"))
            {
                numbers[0] = "-";
                var values = expression.Split(new[] { "-", "%" }, StringSplitOptions.RemoveEmptyEntries);
                var value1 = Convert.ToDouble(values[0]);
                var value2 = Convert.ToDouble(values[1]);
                if (expression.Contains("%"))
                {
                    numbers[3] = "%";
                    value1 = Math.Round(100 - Convert.ToDouble(values[0]), 1);
                    value2 = Math.Round(100 - Convert.ToDouble(values[1]), 1);
                }
                numbers[1] = Math.Min(value1, value2);
                numbers[2] = Math.Max(value1, value2);
                return numbers;
            }
            if (expression.StartsWith("="))
            {
                numbers[0] = "=";
                var values = expression.Split(new[] { "=", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    numbers[1] = Convert.ToDouble(values[0]);
                    if (expression.Contains("%"))
                    {
                        numbers[3] = "%";
                    }
                }
                return numbers;
            }
            if (double.TryParse(expression, out double value))
            {
                numbers[0] = "=";
                numbers[1] = value;
                if (expression.Contains("%"))
                {
                    numbers[3] = "%";
                }
                return numbers;
            }

            return null;
        }

        /// <summary>
        /// 检查达成状态
        /// </summary>
        /// <param name="expression">达成状态</param>
        public static bool CheckReachedStatus(string expression)
        {
            var ok = false;

            if (expression.StartsWith("≥") || expression.StartsWith(">="))
            {
                double value = 0;
                var values = expression.Split(new[] { "≥", ">=", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    value = Convert.ToDouble(values[0]);
                }

                return ok;
            }
            if (expression.StartsWith("≤") || expression.StartsWith("<="))
            {
                double value = 0;
                var values = expression.Split(new[] { "≤", "<=", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    value = Convert.ToDouble(values[0]);
                }

                return ok;
            }
            if (expression.StartsWith("＞") || expression.StartsWith(">"))
            {
                double value = 0;
                var values = expression.Split(new[] { "＞", ">", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    value = Convert.ToDouble(values[0]);
                }
            }
            if (expression.StartsWith("＜") || expression.StartsWith("<"))
            {
                double value = 0;
                var values = expression.Split(new[] { "＜", "<", "%" }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length > 0)
                {
                    value = Convert.ToDouble(values[0]);
                }

                return ok;
            }
            if (expression.Contains("~") || expression.Contains("-"))
            {
                var values = new double[2];
                var str_array = expression.Split(new[] { "~", "-", "%" }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < str_array.Length; i++)
                {
                    values[i] = Convert.ToDouble(str_array[i]);
                }

                return ok;
            }

            return ok;
        }
    }
}
