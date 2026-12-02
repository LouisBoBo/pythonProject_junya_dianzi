using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.Formula.Eval;
using System.Data;
using NPOI.SS.Util;
using NPOI.Util;

using Spire.Xls;
using Nest;




namespace CI.Server.Plugins.TPM.PointInspection
{
    public class ExcelHelper
    {
        /// <summary>
        /// 根据模板生成Excel文件
        /// </summary>
        /// <returns></returns>
        public static bool ExportDataToExcel(ReportBaseInfo model,DataTable dt, string templateFilePath, string savePath,string shiftNo)
        {
            
            IWorkbook workbook = null;
            
            
            try
            {
                workbook = ExportDataToWorkbook(model, dt, templateFilePath, savePath, shiftNo);

                // 保存模板数据文件
                SaveTemplateFile(workbook, savePath);

               

                return true;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
               
                if (workbook != null)
                {
                    workbook = null;
                }
            }
        }

        public static Stream ExportDataToStream(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath,string shiftNo)
        {

            IWorkbook workbook = null;


            try
            {
                workbook = ExportDataToWorkbook(model, dt, templateFilePath, savePath, shiftNo);

                // 保存模板数据文件到stream

                MemoryStream ms = new MemoryStream();

                workbook.Write(ms, true);
                workbook.Close();

              ms.Seek(0, SeekOrigin.Begin);


                return ms;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

                if (workbook != null)
                {
                    workbook = null;
                }
            }
        }

        private  static IWorkbook ExportDataToWorkbook(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath,string shiftNo)
        {

            IWorkbook workbook = null;
            ISheet sheet = null;
            FileStream fs = null;

            int rowIndex = 4;

            IRow setThisRow;

            //string shiftNo = "";

            string freq = "";

            string shiftName = shiftNo == "A" ? "白班" : "晚班";

            //判断是否存在品质部签名，存在的话需要的表格备注信息不一样
            bool exists = dt.AsEnumerable()
                          .Any(row => row.Field<string>("ItemName") == "品质部签名");
            try
            {
                bool isCompatible = NPOIExcelHelper.GetIsCompatible(templateFilePath);

                fs = new FileStream(templateFilePath, FileMode.Open, FileAccess.Read);
                workbook = NPOIExcelHelper.CreateWorkbook(isCompatible, fs);
                sheet = workbook.GetSheetAt(0);//获取第一个工作表
                sheet.ForceFormulaRecalculation = true;
                if (sheet == null)
                {
                    throw new Exception("错误的模板文件");
                }

                // 设置标题
                IRow header = sheet.GetRow(1);
                header.Cells[0].SetCellValue(model.TemplateName);
                // 工序
                header = sheet.GetRow(2);
                header.Cells[2].SetCellValue(model.ProcessName);
                // 设备名称
                header.Cells[7].SetCellValue(model.DeviceName);

				// 线别
				header.Cells[20].SetCellValue(model.DeviceNo);

				// 班别
				header.Cells[27].SetCellValue(shiftName);

				// 年
				header.Cells[31].SetCellValue(model.YYYYMM?.Substring(0, 4));
                // 月
                header.Cells[34].SetCellValue(GetMonthFromYYYYMM(model.YYYYMM));
               
                int rowSpanCount = 1;
                int startRowIndex = 0;

                bool isFirstRow = true;

                CellRangeAddress cellRangeAddress;

                bool needShowShiftNo = string.IsNullOrEmpty(shiftNo) ? true : false;
                int dataStartColIndex = 5;

                string itemName = "";

                bool isSplitByHour = false;
                // 输出内容
                foreach (DataRow dr in dt.Rows)
                {
                    setThisRow = sheet.GetRow(rowIndex);

                    rowSpanCount = int.Parse(dr["RowCount"].ToString());
                    itemName = dr["ItemName"].ToString();

                    freq= dr["Freq"].ToString();

                    if (isFirstRow)
                    {
                        if (itemName.EndsWith("签名") || itemName.EndsWith("备注"))
                        {
                            // 项目
                            setThisRow.Cells[0].SetCellValue(dr["ItemName"].ToString());
                        }
                        else
                        {
                            // 序号
                            setThisRow.Cells[0].SetCellValue(dr["Seq"].ToString());

                            // 项目
                            setThisRow.Cells[1].SetCellValue(dr["ItemName"].ToString());
                            // 要求
                            setThisRow.Cells[2].SetCellValue(dr["StandValue"].ToString());
                            // 频率
                            setThisRow.Cells[3].SetCellValue(freq);

							if (!freq.ToUpper().EndsWith("H"))
							{								
								// 频率不是每几个小时一次,跨2列
								cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 3, 4);
								sheet.AddMergedRegion(cellRangeAddress);
							}							
						}

                        

                        // 设置合并区域
                        if (rowSpanCount > 1)
                        {
                            if (itemName.EndsWith("签名") || itemName.EndsWith("备注"))
                            {
                                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 0, 4);
                                sheet.AddMergedRegion(cellRangeAddress);
                            }
                            else
                            {
                                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 0, 0);
                                sheet.AddMergedRegion(cellRangeAddress);
                                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 1, 1);
                                sheet.AddMergedRegion(cellRangeAddress);
                                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 2, 2);
                                sheet.AddMergedRegion(cellRangeAddress);
                                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 3, 3);
                                sheet.AddMergedRegion(cellRangeAddress);
                                if (!freq.ToUpper().EndsWith("H"))
                                {
                                    cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 4, 4);
                                    sheet.AddMergedRegion(cellRangeAddress);
                                }
							}
                        }
                        else
                        {
							// 如果白晚班分开导出，操作员、签名、备注只合并
							if (itemName.EndsWith("签名") || itemName.EndsWith("备注"))
							{
								cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 0, 4);
								sheet.AddMergedRegion(cellRangeAddress);
							}
						}

                        isFirstRow = false;
                    }


                    startRowIndex++;

                    if (startRowIndex >= rowSpanCount)
                    {
                        // 表示本项目已输出完成
                        startRowIndex = 0;
                        isFirstRow = true;
                    }

					// 输出班次或时间
					if (needShowShiftNo)
					{
						shiftNo = dr["ShiftNo"].ToString();
						if (shiftNo == "A")
						{
							shiftNo = "白班";
						}
						else if (shiftNo == "B")
						{
							shiftNo = "晚班";
						}
						// 班次
						setThisRow.Cells[4].SetCellValue(shiftNo);
					}
					else
					{
						if (freq.ToUpper().EndsWith("H"))
						{
							// 频率为每几个小时一次，显示时间
							setThisRow.Cells[4].SetCellValue(dr["ShiftNo"].ToString());
						}
					}

					if (freq.EndsWith("年") || freq.EndsWith("季")
                  || (freq.EndsWith("月") && freq.Substring(0, 1) == "1"))
                    {
                        // 点检频率跨月
                        // 第9列显示最近一次
                        //setThisRow.Cells[4].SetCellValue($"上次{dr["StandValue"].ToString()}时间：");

                        setThisRow.Cells[dataStartColIndex].SetCellValue($"上次点检、保养时间（人）：");
                        cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, dataStartColIndex, 8);
                        sheet.AddMergedRegion(cellRangeAddress);

                        setThisRow.Cells[dataStartColIndex+4].SetCellValue($"{dr[5].ToString()}（{dr[7].ToString()}）[{dr[8].ToString()}]");
                        cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, dataStartColIndex + 4, 18);
                        sheet.AddMergedRegion(cellRangeAddress);


                        //setThisRow.Cells[18].SetCellValue($"下次{dr["StandValue"].ToString()}时间：");
                        setThisRow.Cells[19].SetCellValue($"下次点检、保养时间：");
                        cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 19, 22);
                        sheet.AddMergedRegion(cellRangeAddress);

                        setThisRow.Cells[23].SetCellValue(dr[6].ToString());
                        cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 23, 35);
                        sheet.AddMergedRegion(cellRangeAddress);
                    }
                    else
                    {
                        // 输入每列的数据
                        for (int i = 0; i < 31; i++)
                        {
                            setThisRow.Cells[dataStartColIndex + i].SetCellValue(dr[5 + i].ToString());

                        }
                    }
                    rowIndex++;
                }


                // 输出注角
                // 如果没满一页，在第28行处新增注释
                //if (rowIndex <= 28)
                //{
                //    rowIndex = 28;
                //}



                ICellStyle notesStyle = workbook.CreateCellStyle();
                notesStyle.WrapText = true;//设置换行这个要先设置
                IFont font = workbook.CreateFont();
                font.FontHeightInPoints = 10;
                notesStyle.SetFont(font);
                notesStyle.BorderLeft = BorderStyle.Thin;


                setThisRow = sheet.GetRow(rowIndex);//，空白项以“/”表示
                setThisRow.Cells[0].SetCellValue("备注：\r\n     1、以上点检、保养责任人需如实记录并签名，组长/工程师/主管确认并签名"+ (exists ? "，品质部IPQC/PQA监督并签名" : "") + "；\r\n     2、点检及保养项目有管控数值的项目须按实际数值填写，文字描述项目已执行或合格用“√”表示，未执行或不合格用“×”表示、停线未生产用“△”表示，无需填写空格用“/”表示；\r\n     3、所有记录签名须可识别，且点检、保养操作员与确认人不可为同一人。");
                
                //setThisRow.Cells[0].SetCellValue("说明：1、有参数显示状态填写参数，多个参数填写大小值，无参数显示正常则以“√”表示，异常以“×”表示，并立即处理完成，未开线以“△”表示；\r\n      2、以上如实记录并签名确认，点检人员与复核人员不能同一人。");

                setThisRow.Cells[0].CellStyle = notesStyle;
                rowIndex++;
                //setThisRow = sheet.GetRow(rowIndex);
                //setThisRow.Cells[0].SetCellValue("      2、以上如实记录并签名确认，点检人员与复核人员不能同一人。");

                cellRangeAddress = new CellRangeAddress(rowIndex - 1, rowIndex, 0, 35);
                sheet.AddMergedRegion(cellRangeAddress);

                // 显示文控版本
                rowIndex++;
                setThisRow = sheet.GetRow(rowIndex);
                setThisRow.Cells[30].SetCellValue(model.TemplateNo);
                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 30, 35);
                sheet.AddMergedRegion(cellRangeAddress);

                notesStyle = workbook.CreateCellStyle();
                notesStyle.BorderRight = BorderStyle.None;
                for (int i = 0; i < 36; i++)
                {
                    setThisRow.Cells[i].CellStyle = notesStyle;
                }

                rowIndex++;
                int totalRow = sheet.LastRowNum;
                while (rowIndex <= totalRow)
                {
                    sheet.RemoveRow(sheet.GetRow(rowIndex));
                    rowIndex++;
                }

                // 保存模板数据文件
                //SaveTemplateFile(workbook, savePath);

                return workbook;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                    fs = null;
                }
               
                sheet = null;
            }
        }
        // 辅助方法
        private static string GetMonthFromYYYYMM(string yyyymm)
        {
            if (string.IsNullOrEmpty(yyyymm) || yyyymm.Length < 6)
            {
                return string.Empty;
            }


            return yyyymm.Substring(5, 2);  // 获取最后两位表示月份
        }
        private static void SetCellStyle(IWorkbook workbook, ICell cell)
        {
            // #008000
            ICellStyle style = workbook.CreateCellStyle();
            //style.FillPattern = FillPattern.SolidForeground;
            if (cell.StringCellValue == "acc")
            {
                style.FillForegroundColor = IndexedColors.Green.Index;
            }
            else
            {
                style.FillForegroundColor = IndexedColors.Red.Index;
            }
            //IFont Font = workbook.CreateFont();     // 创建字体
            //Font.Color = IndexedColors.Red.Index;   // 选择字体颜色
            //style.SetFont(Font);	// 把字体赋
            //style.FillForegroundColor = IndexedColors.BrightGreen.Index;   // 选择填充颜色
            style.FillPattern = FillPattern.SolidForeground;   // 填充方式
            cell.CellStyle = style;	// 把样式赋给单元格
        }

        private static void SaveTemplateFile(IWorkbook workbook, string savePath)
        {
            try
            {
                //byte[] data;
                //using (MemoryStream streamMemory = new MemoryStream())
                //{
                //    workbook.Write(streamMemory);
                //    data = streamMemory.ToArray();
                //}
                //FileHelper.ByteArrayToFile(data, savePath);

                using (FileStream fsOut = new FileStream(savePath, FileMode.Create))
                {
                    workbook.Write(fsOut,true);
                }           
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public static Stream ExportToPDF(Stream fileStream)
        //{
        //    var ms = new MemoryStream();

        //    Workbook workbook = new Workbook();
        //    workbook.LoadFromStream(fileStream);
        //    workbook.SaveToStream(ms, FileFormat.PDF);
        //    //workbook.SaveToFile("D:\\tt.pdf");

        //    //ms.Seek(0, SeekOrigin.Begin);
        //    return ms;

        //}
        public static Stream ExportToPDF(Stream fileStream)
        {
            var ms = new MemoryStream();

            Workbook workbook = new Workbook();
            workbook.LoadFromStream(fileStream);

            // 获取工作表并设置页面布局
            Worksheet sheet = workbook.Worksheets[0];
            PageSetup pageSetup = sheet.PageSetup;

            // 调整缩放比例（自动适应页面宽度：不然会出现前一页Excel数据溢出一行到下一页，导致下一页数据导出pdf时与上一页断层出现大面积白页）
            pageSetup.FitToPagesWide = 1;  // 1页宽
            pageSetup.FitToPagesTall = 0;  // 0表示不限制页数高度

            // 保存为PDF流
            workbook.SaveToStream(ms, FileFormat.PDF);

            ms.Seek(0, SeekOrigin.Begin);
            return ms;
        }


        /// <summary>
        /// 由Excel导入DataTable
        /// </summary>
        /// <param name="excelFilePath">Excel文件路径，为物理路径。</param>
        /// <returns>DataSet</returns>
        public static DataTable ImportFromExcel(string excelFilePath)
        {
            DataTable dt = new DataTable();
            using (FileStream stream = new FileStream(excelFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {
                bool isCompatible = NPOIExcelHelper.GetIsCompatible(excelFilePath);
                dt = ReadDataFromExcel(stream, isCompatible);
            }
            return dt;
        }

        /// <summary>
        /// 由Excel导入DataSet，如果有多个工作表，则导入多个DataTable
        /// </summary>       
        /// <param name="excelFileStream"></param>
        /// <param name="isCompatible"></param>
        /// <returns></returns>
        public static DataTable ReadDataFromExcel(Stream excelFileStream, bool isCompatible)
        {
           
            IWorkbook workbook = null;
            ISheet sheet = null;
            try
            {
                workbook = NPOIExcelHelper.CreateWorkbook(isCompatible, excelFileStream);               
                sheet = workbook.GetSheetAt(0);
                DataTable table = GetDataTableFromSheet(sheet);
                return table;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (workbook != null)
                {
                    workbook = null;
                }

                sheet = null;
            }
        }
        /// <summary>
        /// 从工作表中生成DataTable
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        private static DataTable GetDataTableFromSheet(ISheet sheet)
        {
           
            int cellCount = 22;
            int startRowIndex = 3;
            int notNullColumnIndex = 16;
            
            DataTable table = new DataTable();
            DataRow defaultRowData = null;
            DataColumn column;
            DataRow dataRow;

            bool isEmpty = false;
            for (int i = 0; i < cellCount; i++)
            {
                table.Columns.Add($"col_{i}");
            }

            // 新增一列行号
            column = new DataColumn("rowIndex");
            table.Columns.Add(column);


            //sheet.LastRowNum
            for (int i = startRowIndex; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                // var obj = row.GetCell(notNullColumnIndex).StringCellValue;
                if (row != null && 
                    row.GetCell(notNullColumnIndex)!=null )
                {
                    // 从第九列（层别）开始读
                    dataRow = CreateDataRow(table, row, 9, cellCount);
                    // 验证是不是空行
                    isEmpty = CheckDataRowIsEmpty(dataRow);
                    if (isEmpty)
                    {
                        // 是空行，结束读数据
                        break;
                    }


                    //if (defaultRowData != null)
                    //{
                    //    dataRow = DealNullRow(dataRow, defaultRowData);
                    //}
                    // defaultRowData = dataRow;
                    // 保存行号
                    dataRow[cellCount] = row.RowNum;
                    table.Rows.Add(dataRow);
                }
                else
                {
                    break;
                }
            }

            return table;
        }

        /// <summary>
        /// 检测是不是空行，第11列为空，表示空行
        /// </summary>
        /// <param name="dataRow"></param>
        /// <returns></returns>
        private static bool CheckDataRowIsEmpty(DataRow dataRow)
        {
            bool isEmpty = false;
            if (dataRow[11] != DBNull.Value && (!string.IsNullOrEmpty(dataRow[11].ToString())))
            {
                isEmpty = false;
            }
            else
            {
                isEmpty = true;
            }

            return isEmpty;
        }

        private static DataRow DealNullRow(DataRow dataRow, DataRow defautRowData)
        {
            if (defautRowData == null)
                return dataRow;
            // 处理第9、10为空的列
            for (int i = 9; i < 11; i++)
            {
                if (dataRow[i] == DBNull.Value || string.IsNullOrEmpty(dataRow[i].ToString()))
                {
                    dataRow[i] = defautRowData[i];
                }
            }

            return dataRow;
        }

        private static bool CheckDataIsValid(IRow row, int colIndex, DateTime sDate, DateTime eDate, ref DateTime lastDataDate)
        {
            ICell cell = row.GetCell(colIndex);
            DateTime cDate = DateTime.Now;
            if (cell == null)
                return false;
            cDate = cell.DateCellValue;

            if (cDate.Year == 1)
            {
                // 改行日期为空
                cDate = lastDataDate;
            }

            if (cDate >= sDate && cDate <= eDate)
            {
                return true;
            }

            return false;
        }

        private static DataRow CreateDataRow(DataTable table, IRow row, int startIndex, int colCount)
        {
            DataRow dataRow = table.NewRow();

            for (int j = startIndex; j < colCount; j++)//excel列遍历
            {
                try
                {
                    if (row.GetCell(j) != null)
                    {
                        switch (row.GetCell(j).CellType)
                        {
                            case CellType.String://字符串
                                string str = row.GetCell(j).StringCellValue;
                                if (str != null && str.Trim() != "")
                                {
                                    dataRow[j] = str.ToString();
                                }
                                else
                                {
                                    dataRow[j] = "";
                                }
                                break;
                            case CellType.Numeric://数字

                                if (DateUtil.IsCellDateFormatted(row.GetCell(j)))//时间戳数字
                                {
                                    dataRow[j] = DateTime.FromOADate(row.GetCell(j).NumericCellValue);
                                }
                                else
                                {
                                    if (j == 1)
                                    {
                                        dataRow[j] = DateTime.FromOADate(row.GetCell(j).NumericCellValue);
                                    }
                                    else
                                    {
                                        dataRow[j] = Convert.ToDouble(row.GetCell(j).NumericCellValue);
                                    }
                                }
                                break;
                            case CellType.Boolean:
                                dataRow[j] = Convert.ToString(row.GetCell(j).BooleanCellValue);
                                break;
                            case CellType.Error:
                                dataRow[j] = ErrorEval.GetText(row.GetCell(j).ErrorCellValue);
                                break;
                            case CellType.Formula://公式
                                switch (row.GetCell(j).CachedFormulaResultType)
                                {
                                    case CellType.String:
                                        string strFORMULA = row.GetCell(j).StringCellValue;
                                        if (strFORMULA != null && strFORMULA.Length > 0)
                                        {
                                            dataRow[j] = strFORMULA.ToString();
                                        }
                                        else
                                        {
                                            dataRow[j] = null;
                                        }
                                        break;
                                    case CellType.Numeric:
                                        dataRow[j] = Convert.ToString(row.GetCell(j).NumericCellValue);
                                        break;
                                    case CellType.Boolean:
                                        dataRow[j] = Convert.ToString(row.GetCell(j).BooleanCellValue);
                                        break;
                                    case CellType.Error:
                                        dataRow[j] = ErrorEval.GetText(row.GetCell(j).ErrorCellValue);
                                        break;
                                    default:
                                        dataRow[j] = "";
                                        break;
                                }
                                break;
                            default:
                                dataRow[j] = "";
                                break;
                        }
                    }
                }
                catch
                {
                    //loger.Error(exception.ToString());
                }
            }
            return dataRow;
        }
    }
}
