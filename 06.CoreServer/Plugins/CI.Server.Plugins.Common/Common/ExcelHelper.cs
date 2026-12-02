using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Spire.Xls;
using System.Reflection;

namespace CI.Server.Plugins.Common
{
    /// <summary>
    /// Excel辅助类
    /// </summary>
    public class ExcelHelper
    {
        /// <summary>
        /// 模板导出
        /// </summary>
        /// <param name="model">导出配置</param>
        public static Stream TemplateToExcel(ExportModel model)
        {
            IWorkbook workbook;

            if (model.FileType == ".xlsx")
            {
                workbook = new XSSFWorkbook(model.TemplateFile);
            }
            else
            {
                workbook = new HSSFWorkbook(model.TemplateFile);
            }

            if (model.Sheets != null && model.Sheets.Any())
            {
                foreach (var item in model.Sheets)
                {
                    ISheet sheet = workbook.GetSheet(item.SheetName);

                    //删除空行
                    if (item.ListModel == 1)
                    {
                        int maxRows = item.ColumnValues.Max(t => t.RowIndex);
                        if (maxRows > item.StartRow)
                        {
                            var deleteRows = item.EndRow - maxRows - 1;
                            for (int i = 0; i < deleteRows; i++)
                            {
                                try
                                {
                                    sheet.ShiftRows(maxRows + 1, sheet.LastRowNum, 1);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"删除模板行失败: {ex.Message}");
                                }
                            }
                        }
                    }
                    //逐行递增
                    if (item.ListModel == 2)
                    {
                        int startRows = item.EndRow - item.NewRow;
                        IRow sourceRow = sheet.GetRow(startRows);
                        for (int i = startRows + 1; i <= item.EndRow; i++)
                        {
                            sourceRow.CopyRowTo(i);
                        }
                    }

                    foreach (var binding in item.ColumnValues)
                    {
                        if (binding.IsImage)
                        {
                            CreatePicture(workbook, sheet, binding.Value as byte[], binding.ImageCell);
                        }
                        else
                        {
                            SetCellValue(sheet, binding.RowIndex, binding.ColIndex, binding.Value ?? "");
                        }
                    }
                }
            }

            MemoryStream ms = new MemoryStream();

            workbook.Write(ms, true);
            workbook.Close();

            ms.Seek(0, SeekOrigin.Begin);

            return ms;
        }

        /// <summary>
        /// 导出PDF
        /// </summary>
        /// <param name="fileStream">文件流</param>
        public static Stream ExportToPDF(Stream fileStream)
        {
            var ms = new MemoryStream();
            Workbook workbook = new Workbook();
            workbook.LoadFromStream(fileStream);
            workbook.SaveToStream(ms, FileFormat.PDF);
            return ms;
        }

        /// <summary>
        /// 导出文件
        /// </summary>
        /// <param name="list">导出数据</param>
        /// <param name="columnWidth">列宽</param>
        public static byte[] ExportToFile<T>(List<T> list, Dictionary<int, int> columnWidth = null)
        {
            try
            {
                T header = list[0];

                if (header == null)
                {
                    throw new Exception("导出数据不能空");
                }

                IWorkbook workbook = new XSSFWorkbook();
                ISheet sheet = workbook.CreateSheet("数据");

                if (columnWidth != null)
                {
                    foreach (var item in columnWidth)
                    {
                        sheet.SetColumnWidth(item.Key, item.Value);
                    }
                }

                int index = 0;

                var type = typeof(T);
                var fileds = type.GetProperties(BindingFlags.Public | BindingFlags.Instance).ToList();

                for (int col = 0; col < fileds.Count; col++)
                {
                    SetCellValue(sheet, index, col, fileds[col].Name);
                }

                for (int row = 0; row < list.Count; row++)
                {
                    index++;
                    var item = list[row];
                    for (int col = 0; col < fileds.Count; col++)
                    {
                        var value = fileds[col].GetValue(item);
                        SetCellValue(sheet, index, col, value ?? "");
                    }
                }

                // 写 WorkBook信息到 内存流中
                byte[] buffer;
                using (MemoryStream ms = new MemoryStream())
                {
                    workbook.Write(ms, true);
                    buffer = ms.ToArray();
                    workbook.Close();
                }

                return buffer;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// XLS文件转XLSX文件
        /// </summary>
        /// <param name="fileStream">XLS文件流</param>
        public static Stream XlsToXlsx(Stream fileStream)
        {
            var ms = new MemoryStream();
            Workbook workbook = new Workbook();
            workbook.LoadFromStream(fileStream);
            workbook.SaveToStream(ms, FileFormat.Version2007);
            return ms;
        }

        /// <summary>
        /// XLSX文件转XLS文件
        /// </summary>
        /// <param name="fileStream">XLS文件流</param>
        public static Stream XlsxToXls(Stream fileStream)
        {
            var ms = new MemoryStream();
            Workbook workbook = new Workbook();
            workbook.LoadFromStream(fileStream);
            workbook.SaveToStream(ms, FileFormat.Version97to2003);
            return ms;
        }

        /// <summary>
        /// 设置单元格值
        /// </summary>
        /// <param name="sheet">Sheet实例</param>
        /// <param name="rowNum">行号</param>
        /// <param name="cellNum">列号</param>
        /// <param name="value">值</param>
        public static void SetCellValue(ISheet sheet, int rowNum, int cellNum, object value)
        {
            IRow row = sheet.GetRow(rowNum) ?? sheet.CreateRow(rowNum);
            var cell = row.GetCell(cellNum) ?? row.CreateCell(cellNum);

            if (value.GetType() == typeof(int))
            {
                cell.SetCellValue(Convert.ToInt32(value));
            }
            else if (value.GetType() == typeof(double))
            {
                cell.SetCellValue(Convert.ToDouble(value));
            }
            else if (value.GetType() == typeof(DateTime))
            {
                cell.SetCellValue(Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm:ss"));
            }
            else if (value.GetType() == typeof(bool))
            {
                cell.SetCellValue(Convert.ToBoolean(value));
            }
            else
            {
                cell.SetCellValue(Convert.ToString(value ?? ""));
            }
        }

        /// <summary>
        /// 插入图片
        /// </summary>
        /// <param name="workbook">工作簿</param>
        /// <param name="sheet">工作表</param>
        /// <param name="pictureData">图片流</param>
        /// <param name="cell">指定插入的单元格</param>
        static void CreatePicture(IWorkbook workbook, ISheet sheet, byte[] pictureData, ImageCellModel cell)
        {
            IDrawing cdp = sheet.CreateDrawingPatriarch();

            int pictureIndex = workbook.AddPicture(pictureData, PictureType.PNG);

            IClientAnchor anchor = cdp.CreateAnchor(0, 0, 0, 0, cell.StartCol, cell.StartRow, cell.EndCol, cell.EndRow);

            cdp.CreatePicture(anchor, pictureIndex);
        }

        /// <summary>
        /// 字符转数字
        /// </summary>
        /// <param name="cell">单元格字符串</param>
        /// <param name="rowIndex">行</param>
        /// <param name="colIndex">列</param>
        public static void CharToInt(string cell, out int rowIndex, out int colIndex)
        {
            rowIndex = 0;
            colIndex = 0;
            var row = "";
            var index = 0;
            foreach (var item in cell.ToUpper())
            {
                if (char.IsNumber(item))
                {
                    row += item;
                    continue;
                }
                colIndex += (item - 65 + index * 26);
                index++;
            }
            if (int.TryParse(row, out rowIndex))
            {
                rowIndex--;
            }
        }
    }
}
