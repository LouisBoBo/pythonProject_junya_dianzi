using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.IO;
using System.Data;

namespace CI.Server.Plugins.TPM.PointInspection
{
    public class NPOIExcelHelper
    {

        /// <summary>
        /// 判断是否为兼容模式
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool GetIsCompatible(string filePath)
        {
            return filePath.EndsWith(".xls", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 创建工作薄
        /// </summary>
        /// <param name="isCompatible"></param>
        /// <returns></returns>
        public static IWorkbook CreateWorkbook(bool isCompatible)
        {
            if (isCompatible)
            {
                return new HSSFWorkbook();
            }
            else
            {
                return new XSSFWorkbook();
            }
        }

        public static IWorkbook CreateWorkbook(string filePath)
        {
            IWorkbook workbook = null;

            if (!File.Exists(filePath))
            {
                throw new Exception($"{filePath}不存在");
            }

            if (Path.GetExtension(filePath) == "xls")
            {
                workbook = new HSSFWorkbook();
            }
            else if (Path.GetExtension(filePath) == "xlsx")
            {
                workbook = new XSSFWorkbook();
            }
            else
            {
                throw new Exception("文件类型错误");
            }
            return workbook;
        }

        /// <summary>
        /// 创建工作薄(依据文件流)
        /// </summary>
        /// <param name="isCompatible"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static IWorkbook CreateWorkbook(bool isCompatible, Stream stream)
        {
            //return WorkbookFactory.Create(stream);
            
            if (isCompatible)
            {
                return new HSSFWorkbook(stream);
            }
            else
            {
                return new XSSFWorkbook(stream);
            }
        }

        /// <summary>
        /// 创建表格头单元格
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        public static ICellStyle GetCellStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            style.FillPattern = FillPattern.SolidForeground;
            style.FillForegroundColor = NPOI.HSSF.Util.HSSFColor.Grey25Percent.Index;

            return style;
        }


        /// <summary>
        /// 从工作表中生成DataTable
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="headerRowIndex">表头行索引</param>
        /// <param name="startRowIndex">开始行索引</param>
        /// <param name="notNullColumnIndex">不为空列索引</param>
        /// <returns></returns>
        private static DataTable GetDataTableFromSheet(ISheet sheet, int headerRowIndex, int startRowIndex, int notNullColumnIndex, ref int lastRowIndex)
        {
            bool hasHeader = headerRowIndex < 0;
            DataTable table = new DataTable(sheet.SheetName);
            headerRowIndex = headerRowIndex < 0 ? 0 : headerRowIndex;

            IRow headerRow = sheet.GetRow(headerRowIndex);
            int cellCount = headerRow.LastCellNum;
           
            DataColumn column;

            for (int i = headerRow.FirstCellNum; i < cellCount; i++)
            {
                if (headerRow.GetCell(i) == null || headerRow.GetCell(i).StringCellValue.Trim() == "")
                {
                    // 如果遇到第一个空列，则不再继续向后读取
                    cellCount = i + 1;
                    break;
                }
                
                column = new DataColumn(headerRow.GetCell(i).StringCellValue);
                table.Columns.Add(column);
            }

            // 新增一列行号
            column = new DataColumn("rowIndex");
            table.Columns.Add(column);


            if (startRowIndex <= headerRowIndex)
            {
                if (hasHeader)
                {
                    startRowIndex = headerRowIndex + 1;
                }
                else
                {
                    startRowIndex = 0;
                }
            }

            for (int i = startRowIndex; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);

                if (row != null && !string.IsNullOrEmpty(row.Cells[notNullColumnIndex].StringCellValue))
                {
                    DataRow dataRow = table.NewRow();

                    for (int j = row.FirstCellNum; j < cellCount-1; j++)
                    {
                        if (row.GetCell(j) != null)
                        {
                            if (row.GetCell(j).CellType == CellType.Formula)
                            {
                                dataRow[j] = row.GetCell(j).CellFormula;
                            }
                            else
                            {
                                dataRow[j] = row.GetCell(j).StringCellValue;
                            }
                        }
                    }
                    // 保存行号
                    dataRow[cellCount - 1] = row.RowNum;
                    table.Rows.Add(dataRow);
                    lastRowIndex = i;
                }
                else
                {
                    break;
                }
            }

            return table;
        }

        #region 公共导出方法

        /// <summary>
        /// 由DataSet导出Excel
        /// </summary>
        /// <param name="sourceTable">要导出数据的DataTable</param>
        /// <returns>Excel工作表</returns>
        public void ExportToExcel(DataSet sourceDs, string filePath)
        {

            if (string.IsNullOrEmpty(filePath))
            {
                throw new Exception("请指定要导出的文件");
            }

            bool isCompatible = GetIsCompatible(filePath);

            IWorkbook workbook = CreateWorkbook(isCompatible);
            ICellStyle cellStyle = GetCellStyle(workbook);

            try
            {
                for (int i = 0; i < sourceDs.Tables.Count; i++)
                {
                    DataTable table = sourceDs.Tables[i];
                    string sheetName = "result" + i.ToString();
                    ISheet sheet = workbook.CreateSheet(sheetName);
                    IRow headerRow = sheet.CreateRow(0);
                    // handling header.
                    foreach (DataColumn column in table.Columns)
                    {
                        ICell cell = headerRow.CreateCell(column.Ordinal);
                        cell.SetCellValue(column.ColumnName);
                        cell.CellStyle = cellStyle;
                    }

                    // handling value.
                    int rowIndex = 1;

                    foreach (DataRow row in table.Rows)
                    {
                        IRow dataRow = sheet.CreateRow(rowIndex);

                        foreach (DataColumn column in table.Columns)
                        {
                            dataRow.CreateCell(column.Ordinal).SetCellValue((row[column] ?? "").ToString());
                        }

                        rowIndex++;
                    }
                }

                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    workbook.Write(fs, true);
                    fs.Dispose();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                workbook.Dispose();
                workbook = null;
            }
        }


        /// <summary>
        /// 由DataTable导出Excel
        /// </summary>
        /// <param name="sourceTable">要导出数据的DataTable</param>
        /// <returns>Excel工作表</returns>
        public static void ExportToExcel(DataTable sourceTable,string filePath, string sheetName = "result")
        {
            if (sourceTable.Rows.Count == 0) return ;

            if (string.IsNullOrEmpty(filePath))
            {
                throw new Exception("请指定要导出的文件");
            }
            bool isCompatible = GetIsCompatible(filePath);

            IWorkbook workbook = CreateWorkbook(isCompatible);
            ICellStyle cellStyle = GetCellStyle(workbook);

            try
            {

                ISheet sheet = workbook.CreateSheet(sheetName);
                IRow headerRow = sheet.CreateRow(0);
                // handling header.
                foreach (DataColumn column in sourceTable.Columns)
                {
                    ICell headerCell = headerRow.CreateCell(column.Ordinal);
                    headerCell.SetCellValue(column.ColumnName);
                    headerCell.CellStyle = cellStyle;
                }

                // handling value.
                int rowIndex = 1;

                foreach (DataRow row in sourceTable.Rows)
                {
                    IRow dataRow = sheet.CreateRow(rowIndex);

                    foreach (DataColumn column in sourceTable.Columns)
                    {
                        dataRow.CreateCell(column.Ordinal).SetCellValue((row[column] ?? "").ToString());
                    }

                    rowIndex++;
                }
                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    workbook.Write(fs,true);
                    fs.Dispose();
                }

                sheet = null;
                headerRow = null;
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                workbook.Dispose();
                workbook = null;
            }

        }

        /// <summary>
        /// 由List导出Excel
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="data">在导出的List</param>
        /// <param name="sheetName">sheet名称</param>
        /// <returns></returns>
        public static void ExportToExcel<T>(List<T> data, IList<KeyValuePair<string, string>> headerNameList, string filePath , string sheetName = "result") where T : class
        {
            if (data.Count <= 0) return ;

            if (string.IsNullOrEmpty(filePath))
            {
                throw new Exception("请指定要导出的文件");
            }

            bool isCompatible = GetIsCompatible(filePath);

            IWorkbook workbook = CreateWorkbook(isCompatible);
            ICellStyle cellStyle = GetCellStyle(workbook);
            try
            {
                ISheet sheet = workbook.CreateSheet(sheetName);
                IRow headerRow = sheet.CreateRow(0);

                for (int i = 0; i < headerNameList.Count; i++)
                {
                    ICell cell = headerRow.CreateCell(i);
                    cell.SetCellValue(headerNameList[i].Value);
                    cell.CellStyle = cellStyle;
                }

                Type t = typeof(T);
                int rowIndex = 1;
                foreach (T item in data)
                {
                    IRow dataRow = sheet.CreateRow(rowIndex);
                    for (int n = 0; n < headerNameList.Count; n++)
                    {
                        object pValue = t.GetProperty(headerNameList[n].Key).GetValue(item, null);
                        dataRow.CreateCell(n).SetCellValue((pValue ?? "").ToString());
                    }
                    rowIndex++;
                }
                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    workbook.Write(fs, true);
                    fs.Dispose();
                }
                sheet = null;
                headerRow = null;
                workbook = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                workbook.Dispose();
                workbook = null;
            }
        }

        #endregion

        #region 公共导入方法

        /// <summary>
        /// 由Excel导入DataTable
        /// </summary>
        /// <param name="excelFileStream">Excel文件流</param>
        /// <param name="sheetName">Excel工作表名称</param>       
        /// <param name="isCompatible">是否为兼容模式</param>
        /// <param name="headerRowIndex">表头行索引</param>
        /// <param name="startDataRowIndex">开始行索引</param>
        /// <param name="notNullColumnIndex">不为空列索引</param>
        /// <returns>DataTable</returns>
        public static DataTable ImportFromExcel(Stream excelFileStream, string sheetName, bool isCompatible, int headerRowIndex,int startDataRowIndex,int notNullColumnIndex, ref int lastRowIndex)
        {
            IWorkbook workbook = CreateWorkbook(isCompatible, excelFileStream);
            ISheet sheet = null;
            int sheetIndex = -1;
            try
            {
                if (int.TryParse(sheetName, out sheetIndex))
                {
                    sheet = workbook.GetSheetAt(sheetIndex);
                }
                else
                {
                    sheet = workbook.GetSheet(sheetName);
                }
                DataTable table = GetDataTableFromSheet(sheet, headerRowIndex, startDataRowIndex, notNullColumnIndex,ref lastRowIndex);
                return table;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                workbook.Dispose();
                workbook = null;
                sheet = null;
            }
           
        }

        /// <summary>
        /// 由Excel导入DataTable
        /// </summary>
        /// <param name="excelFilePath">Excel文件路径，为物理路径。</param>
        /// <param name="sheetName">Excel工作表名称</param>
        /// <param name="headerRowIndex">表头行索引</param>
        /// <param name="startDataRowIndex">开始行索引</param>
        /// <param name="notNullColumnIndex">不为空列索引</param>
        /// <returns>DataTable</returns>
        public static DataTable ImportFromExcel(string excelFilePath, string sheetName, int headerRowIndex, int startDataRowIndex, int notNullColumnIndex,ref int lastRowIndex)
        {
            using (FileStream stream = File.OpenRead(excelFilePath))
            {
                bool isCompatible = GetIsCompatible(excelFilePath);
                
                return ImportFromExcel(stream, sheetName, isCompatible, headerRowIndex, startDataRowIndex, notNullColumnIndex,ref lastRowIndex);
            }
        }

        /// <summary>
        /// 由Excel导入DataSet，如果有多个工作表，则导入多个DataTable
        /// </summary>       
        /// <param name="excelFileStream"></param>
        /// <param name="isCompatible"></param>
        /// <param name="sheetCount"></param>
        /// <param name="headerRowIndexList">每个sheet表头行索引</param>
        /// <param name="startRowIndexList">每个sheet开始行索引</param>
        /// <param name="notNullColumnIndexList">判定每个sheet不为空行的列索引</param>
        /// <returns></returns>
        public static DataSet ImportFromExcel(Stream excelFileStream, bool isCompatible, int sheetCount, List<int> headerRowIndexList, List<int> startRowIndexList, List<int> notNullColumnIndexList, out List<int> lastRowIndexList)
        {
            DataSet ds = new DataSet();
            IWorkbook workbook = null;
            ISheet sheet = null;
            try
            {
                workbook = CreateWorkbook(isCompatible, excelFileStream);
                int totalSheetCount = workbook.NumberOfSheets;
                if (sheetCount == -1)
                {
                    // 读所有的sheet
                    sheetCount = totalSheetCount;
                }
                else
                {
                    sheetCount = sheetCount > totalSheetCount ? totalSheetCount : sheetCount;
                }

                lastRowIndexList = new List<int>();
                int lastRowIndex = 0;
                for (int i = 0; i < sheetCount; i++)
                {
                    sheet = workbook.GetSheetAt(i);
                    
                    DataTable table = GetDataTableFromSheet(sheet, headerRowIndexList[i],startRowIndexList[i],notNullColumnIndexList[i],ref lastRowIndex);
                    ds.Tables.Add(table);
                    lastRowIndexList.Add(lastRowIndex);
                }

                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (workbook != null)
                {
                    workbook.Dispose();
                    workbook = null;
                }

                sheet = null;
            }
        }

        /// <summary>
        /// 由Excel导入DataSet，如果有多个工作表，则导入多个DataTable
        /// </summary>
        /// <param name="excelFilePath">Excel文件路径，为物理路径。</param>
        /// <param name="headerRowIndexList">每个sheet表头行索引</param>
        /// <param name="startRowIndexList">每个sheet开始行索引</param>
        /// <param name="notNullColumnIndexList">判定每个sheet不为空行的列索引</param>
        /// <returns>DataSet</returns>
        public static DataSet ImportFromExcel(string excelFilePath, int sheetCount, List<int> headerRowIndexList,List<int> startRowIndexList,List<int> notNullColumnIndexList,out List<int> lastRowIndexList)
        {
            using (FileStream stream = File.OpenRead(excelFilePath))
            {
                bool isCompatible = GetIsCompatible(excelFilePath);
                return ImportFromExcel(stream, isCompatible, sheetCount, headerRowIndexList, startRowIndexList, notNullColumnIndexList, out lastRowIndexList);
            }
        }

        #endregion

        #region 公共转换方法

        /// <summary>
        /// 将Excel的列索引转换为列名，列索引从0开始，列名从A开始。如第0列为A，第1列为B...
        /// </summary>
        /// <param name="index">列索引</param>
        /// <returns>列名，如第0列为A，第1列为B...</returns>
        public static string ConvertColumnIndexToColumnName(int index)
        {
            index = index + 1;
            int system = 26;
            char[] digArray = new char[100];
            int i = 0;
            while (index > 0)
            {
                int mod = index % system;
                if (mod == 0) mod = system;
                digArray[i++] = (char)(mod - 1 + 'A');
                index = (index - 1) / 26;
            }
            StringBuilder sb = new StringBuilder(i);
            for (int j = i - 1; j >= 0; j--)
            {
                sb.Append(digArray[j]);
            }
            return sb.ToString();
        }


        /// <summary>
        /// 转化日期
        /// </summary>
        /// <param name="date">日期</param>
        /// <returns></returns>
        public static DateTime ConvertDate(object date)
        {
            string dtStr = (date ?? "").ToString();

            DateTime dt = new DateTime();

            if (DateTime.TryParse(dtStr, out dt))
            {
                return dt;
            }

            try
            {
                string spStr = "";
                if (dtStr.Contains("-"))
                {
                    spStr = "-";
                }
                else if (dtStr.Contains("/"))
                {
                    spStr = "/";
                }
                string[] time = dtStr.Split(spStr.ToCharArray());
                int year = Convert.ToInt32(time[2]);
                int month = Convert.ToInt32(time[0]);
                int day = Convert.ToInt32(time[1]);
                string years = Convert.ToString(year);
                string months = Convert.ToString(month);
                string days = Convert.ToString(day);
                if (months.Length == 4)
                {
                    dt = Convert.ToDateTime(date);
                }
                else
                {
                    string rq = "";
                    if (years.Length == 1)
                    {
                        years = "0" + years;
                    }
                    if (months.Length == 1)
                    {
                        months = "0" + months;
                    }
                    if (days.Length == 1)
                    {
                        days = "0" + days;
                    }
                    rq = "20" + years + "-" + months + "-" + days;
                    dt = Convert.ToDateTime(rq);
                }
            }
            catch
            {
                throw new Exception("日期格式不正确，转换日期失败！");
            }
            return dt;
        }

        /// <summary>
        /// 转化数字
        /// </summary>
        /// <param name="d">数字字符串</param>
        /// <returns></returns>
        public static decimal ConvertDecimal(object d)
        {
            string dStr = (d ?? "").ToString();
            decimal result = 0;
            if (decimal.TryParse(dStr, out result))
            {
                return result;
            }
            else
            {
                throw new Exception("数字格式不正确，转换数字失败！");
            }

        }
    }
    #endregion

}
