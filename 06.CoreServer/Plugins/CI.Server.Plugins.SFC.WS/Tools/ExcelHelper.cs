using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;

namespace CI.Server.Plugins.SFC.WS.Tools
{
    public class ExcelHelper
    {
        /// <summary>
        /// Excel导入成DataTble
        /// </summary>
        /// <param name="file">导入路径(包含文件名与扩展名)</param>
        /// <param name="sheetName">sheet名称</param>
        /// <param name="isFirstRowColumn">第一行是否为标题</param>
        /// <returns></returns>
        public static DataTable ExcelToTable(string file, string sheetName)
        {
            if (!File.Exists(file))
            {
                return null;
            }
            DataTable data = new DataTable();
            ISheet sheet = null;
            IWorkbook workbook;
            //数据开始行(排除标题行)
            int startRow = 3;
            string fileExt = Path.GetExtension(file).ToLower();
            try
            {
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook(fs);
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook(fs);
                    }
                    else
                    {
                        return null;
                    }
                    if (!string.IsNullOrEmpty(sheetName)) //读取指定sheet
                    {
                        sheet = workbook.GetSheet(sheetName);
                        if (sheet == null)
                        {
                            return null;
                        }
                    }
                    else
                    {
                        //sheet = workbook.GetSheetAt(0);获取第一个sheet
                        return null;
                    }
                    if (sheet != null)
                    {
                        int theRowNum = 0;
                        IRow firstRow = sheet.GetRow(theRowNum);
                        if (firstRow == null)
                        {
                            return null;
                        }

                        DataColumn column1 = new DataColumn("C1");
                        data.Columns.Add(column1);
                        DataColumn column2 = new DataColumn("C2");
                        data.Columns.Add(column2);
                        DataColumn column3 = new DataColumn("C3");
                        data.Columns.Add(column3);
                        DataColumn column4 = new DataColumn("C4");
                        data.Columns.Add(column4);
                        DataColumn column5 = new DataColumn("C5");
                        data.Columns.Add(column5);

                        //一行最后一个cell的编号 即总的列数
                        int cellCount = firstRow.LastCellNum;
                        // 最后一列的标号
                        int rowCount = sheet.LastRowNum;

                        for (int i = startRow; i <= rowCount; ++i)
                        {
                            IRow row = sheet.GetRow(i);
                            if (row == null || row.GetCell(2) == null) continue; //没有数据的行默认是null　

                            if (string.IsNullOrEmpty(row.GetCell(2).ToString()) && string.IsNullOrEmpty(row.GetCell(3).ToString())) continue;

                            DataRow dataRow = data.NewRow();
                            if (string.IsNullOrEmpty(row.GetCell(2).ToString()))
                            {
                                dataRow[0] = data.Rows[data.Rows.Count-1][0].ToString();
                            }
                            else
                            {
                                dataRow[0] = row.GetCell(2).ToString();
                            }
                            if (row.GetCell(3) != null)
                                dataRow[1] = row.GetCell(3).ToString();
                            if (row.GetCell(8) != null)
                                dataRow[2] = row.GetCell(8).ToString();
                            if (row.GetCell(9) != null)
                                dataRow[3] = row.GetCell(9).ToString();
                            if (row.GetCell(18) != null)
                                dataRow[4] = row.GetCell(18).ToString();

                            data.Rows.Add(dataRow);
                        }
                    }
                }
                return data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
