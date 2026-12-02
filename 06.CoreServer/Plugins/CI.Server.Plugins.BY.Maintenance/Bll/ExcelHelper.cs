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
using CI.Server.Plugins.BY.Maintenance.Models;
using CI.Server.Plugins.BY.Maintenance.DTO;

namespace CI.Server.Plugins.BY.Maintenance.Bll
{
    public class ExcelHelper
    {
        /// <summary>
        /// 根据模板生成Excel文件
        /// </summary>
        /// <returns></returns>
        public static bool ExportDataToExcel(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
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

        public static Stream ExportDataToStream(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
        {

            IWorkbook workbook = null;


            try
            {
                workbook = ExportDataToWorkbook(model, dt, templateFilePath, savePath, shiftNo);

                //// 保存文件
                //string filePath = $@"D:\example-{DateTime.Now.ToString("yyyy-MM-dd HHmmss")}.xlsx";
                //using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                //{
                //    workbook.Write(fileStream, true);
                //}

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

        public static Stream ExportDataToStreamForZuanji(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
        {

            IWorkbook workbook = null;
            try
            {
                workbook = ExportDataToWorkbookForZuanji(model, dt, templateFilePath, savePath, shiftNo);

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

        public static Stream ExportDataToStreamForLuoji(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
        {

            IWorkbook workbook = null;
            try
            {
                workbook = ExportDataToWorkbookForLuoji(model, dt, templateFilePath, savePath, shiftNo);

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

        public static byte[] DownloadImage(string imageUrl)
        {
            using var httpClient = new HttpClient();
            var response = httpClient.GetAsync(imageUrl).Result;
            if (response.IsSuccessStatusCode)
            {
                return response.Content.ReadAsByteArrayAsync().Result;
            }
            throw new Exception("无法下载图片");
        }

        /// <summary>
        /// 添加图片
        /// </summary>
        /// <param name="workbook"></param>
        /// <param name="sheet"></param>
        /// <param name="imageUrl"></param>
        /// <param name="dx1InPixels"></param>
        /// <param name="dy1InPixels"></param>
        /// <param name="imgWidthInPixels"></param>
        /// <param name="imgHeightInPixels"></param>
        /// <param name="col1"></param>
        /// <param name="row1"></param>
        /// <param name="col2"></param>
        /// <param name="row2"></param>
        public static void AddImage(IWorkbook workbook, ISheet sheet,string imageUrl, int dx1InPixels, int dy1InPixels, int imgWidthInPixels, int imgHeightInPixels, int col1, int row1, int col2, int row2)
        {
            //var imageUrl = "http://192.168.64.84:6682/repairimages/202509/10/37d9d8df-5cf0-4f3b-9a2d-1b78add3a655.png";
            // 1. 从网络下载图片字节
            byte[] imageBytes = DownloadImage(imageUrl);

            // 2. 将图片字节添加到工作簿并获取图片索引
            int pictureIndex = workbook.AddPicture(imageBytes, PictureType.PNG); // 根据实际图片类型调整，如PNG则为 PictureType.PNG

            //3. 设置图片位置和大小（单位为EMU）
            int emuPerPixel = 9525; // 1 pixel ≈ 9525 EMU（基于 96 DPI）
            int dx1 = dx1InPixels * emuPerPixel;
            int dy1 = dy1InPixels * emuPerPixel;
            int width = imgWidthInPixels * emuPerPixel;
            int height = imgHeightInPixels * emuPerPixel;            

            ////4 设置锚点（起始单元格为 A1，偏移量为 10 个 EMU）
            var anchor = new XSSFClientAnchor(dx1, dy1, dx1 + width, dy1 + height, col1, row1, col2, row2);

            //5 创建绘图工具创建图片
            var drawings = sheet.CreateDrawingPatriarch();
            var picture = drawings.CreatePicture(anchor, pictureIndex);
        }

        private static IWorkbook ExportDataToWorkbookForZuanji(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
        {

            IWorkbook workbook = null;
            ISheet sheet = null;
            FileStream fs = null;

            //开始渲染内容行
            int rowIndex = 5;

            IRow setThisRow;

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
                header.Cells[1].SetCellValue(model.ProcessName);
                // 设备名称
                header.Cells[4].SetCellValue(model.DeviceName);
                // 设备编号
                header.Cells[7].SetCellValue(model.DeviceNo);
                // 保养日期
                header.Cells[13].SetCellValue(model.YYYYMMDD);


                //初始化跨行数
                int rowSpanCount = 1;
                //用于判断该级别是否完成
                int startRowIndex = 0;
                //判断是否第一个级别的数据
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

                    //跨行数
                    rowSpanCount = int.Parse(dr["RowCount"].ToString());

                    if (isFirstRow)
                    {
                        //// 序号
                        //setThisRow.Cells[0].SetCellValue(dr["CSEQ"].ToString());
                        //// 保养项目
                        //setThisRow.Cells[1].SetCellValue(dr["CITEM_NAME"].ToString());
                        //// 周期(天）
                        //setThisRow.Cells[2].SetCellValue(dr["Cycle"].ToString());
                        ////保养内容
                        //setThisRow.Cells[3].SetCellValue(dr["CITEM_DESC"].ToString());
                        ////检测工具
                        //setThisRow.Cells[4].SetCellValue("");

                        ////检查标准
                        //setThisRow.Cells[5].SetCellValue(dr["CSTANDARD_VALUE"].ToString());


                        ////添加图片到单元格
                        //var imageUrl = "http://192.168.64.84:6682/repairimages/202509/10/37d9d8df-5cf0-4f3b-9a2d-1b78add3a655.png";
                        //AddImage(workbook, sheet, imageUrl, 5, 5, 60, 60, 3, rowIndex, 3, rowIndex);

                        var abnormity = dr["CABNORMITY"].ToString();
                        var spList = abnormity.Split(';').ToList();
                        var sp1 = spList.Count > 0 ? spList[0] : "";
                        var sp2 = spList.Count > 1 ? spList[1] : "";
                        var sp3 = spList.Count > 2 ? spList[2] : "";
                        var sp4 = spList.Count > 3 ? spList[3] : "";
                        var sp5 = spList.Count > 4 ? spList[4] : "";
                        var sp6 = spList.Count > 5 ? spList[5] : "";

                        //SP1
                        setThisRow.Cells[7].SetCellValue(sp1);
                        //SP2
                        setThisRow.Cells[8].SetCellValue(sp2);
                        //SP3
                        setThisRow.Cells[9].SetCellValue(sp3);
                        //SP4
                        setThisRow.Cells[10].SetCellValue(sp4);
                        //SP5
                        setThisRow.Cells[11].SetCellValue(sp5);
                        //SP6
                        setThisRow.Cells[12].SetCellValue(sp6);

                        //判定
                        setThisRow.Cells[13].SetCellValue(dr["CINPUT_VALUE"].ToString());
                        //备注
                        setThisRow.Cells[14].SetCellValue(dr["CREMARK"].ToString());

                        // 设置合并区域
                        if (rowSpanCount > 1)
                        {
                            //cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 2, 2);
                            //sheet.AddMergedRegion(cellRangeAddress);

                        }
                        isFirstRow = false;
                    }
                    else
                    {
                        //// 序号
                        //setThisRow.Cells[0].SetCellValue(dr["CSEQ"].ToString());
                        //// 保养项目
                        //setThisRow.Cells[1].SetCellValue(dr["CITEM_NAME"].ToString());
                        ////// 周期(天）
                        ////setThisRow.Cells[2].SetCellValue(dr["Cycle"].ToString());
                        ////保养内容
                        //setThisRow.Cells[3].SetCellValue(dr["CITEM_DESC"].ToString());
                        ////检测工具
                        //setThisRow.Cells[4].SetCellValue("");

                        ////检查标准
                        //setThisRow.Cells[5].SetCellValue(dr["CSTANDARD_VALUE"].ToString());


                        ////添加图片到单元格
                        //var imageUrl = "http://192.168.64.84:6682/repairimages/202509/10/37d9d8df-5cf0-4f3b-9a2d-1b78add3a655.png";
                        //AddImage(workbook, sheet, imageUrl, 5, 5, 60, 60, 3, rowIndex, 3, rowIndex);

                        var abnormity = dr["CABNORMITY"].ToString();
                        var spList = abnormity.Split(';').ToList();
                        var sp1 = spList.Count > 0 ? spList[0] : "";
                        var sp2 = spList.Count > 1 ? spList[1] : "";
                        var sp3 = spList.Count > 2 ? spList[2] : "";
                        var sp4 = spList.Count > 3 ? spList[3] : "";
                        var sp5 = spList.Count > 4 ? spList[4] : "";
                        var sp6 = spList.Count > 5 ? spList[5] : "";

                        //SP1
                        setThisRow.Cells[7].SetCellValue(sp1);
                        //SP2
                        setThisRow.Cells[8].SetCellValue(sp2);
                        //SP3
                        setThisRow.Cells[9].SetCellValue(sp3);
                        //SP4
                        setThisRow.Cells[10].SetCellValue(sp4);
                        //SP5
                        setThisRow.Cells[11].SetCellValue(sp5);
                        //SP6
                        setThisRow.Cells[12].SetCellValue(sp6);

                        //判定
                        setThisRow.Cells[13].SetCellValue(dr["CINPUT_VALUE"].ToString());
                        //备注
                        setThisRow.Cells[14].SetCellValue(dr["CREMARK"].ToString());

                    }
                    rowIndex = rowIndex + 1;
                    startRowIndex++;

                    if (startRowIndex >= rowSpanCount)
                    {
                        // 表示本项目已输出完成
                        startRowIndex = 0;
                        isFirstRow = true;
                    }
                }


                //开始底部页面的内容渲染
                ICellStyle notesStyle = workbook.CreateCellStyle();
                notesStyle.WrapText = true;//设置换行这个要先设置
                IFont font = workbook.CreateFont();
                font.FontHeightInPoints = 10;
                notesStyle.SetFont(font);
                notesStyle.BorderLeft = BorderStyle.Thin;

                //notesStyle = workbook.CreateCellStyle();
                notesStyle.BorderRight = BorderStyle.None;  // 移除右边框
                notesStyle.BorderLeft = BorderStyle.None;
                notesStyle.BorderBottom = BorderStyle.None;
                notesStyle.BorderBottom = BorderStyle.None;


                //备注
                //rowIndex = rowIndex + 1;
                //setThisRow = sheet.GetRow(19);//，空白项以“/”表示

                //for (int i = setThisRow.Cells.Count; i < 15; i++)
                //{
                //    ICell cell = setThisRow.CreateCell(i);
                //}

                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                //for (int i = 0; i < 15; i++)
                //{
                //    setThisRow.Cells[i].CellStyle = notesStyle;
                //}
                //setThisRow.Cells[0].SetCellValue("*需填写数值 范围内请打○ 超出范围调整后△ 异常╳(需备注原因)  备注：测RUN-OUT前，需清洗夹头");
                //setThisRow.Cells[0].CellStyle = notesStyle;// 应用样式
                //cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 0, 14);//合并0-2列
                //sheet.AddMergedRegion(cellRangeAddress);

                //保养人、生产部确认、工艺部确认、品质部确认
                rowIndex++;
                setThisRow = sheet.GetRow(22);
                //if (setThisRow == null)
                //{
                //    setThisRow = sheet.CreateRow(rowIndex);
                //}

                //for (int i = setThisRow.Cells.Count; i < 14; i++)
                //{
                //    ICell cell = setThisRow.CreateCell(i);
                //}

                ////// 遍历前9列（索引0-8），清除所有单元格的右边框
                //for (int i = 0; i < 15; i++)
                //{
                //    setThisRow.Cells[i].CellStyle = notesStyle;
                //}
                setThisRow.Cells[0].CellStyle = setThisRow.Cells[1].CellStyle;
                //setThisRow.Cells[0].SetCellValue("保养人：");
                setThisRow.Cells[1].SetCellValue(model.CEMPOLYEE_NAME);
                //setThisRow.Cells[3].SetCellValue("生产部确认：");
                setThisRow.Cells[4].SetCellValue(model.CCHECK_USER);
                //setThisRow.Cells[6].SetCellValue("工艺部确认：");
                setThisRow.Cells[7].SetCellValue(model.CENGINEERING_CHECK_USER);
                //setThisRow.Cells[11].SetCellValue("品质部确认：");
                setThisRow.Cells[12].SetCellValue(model.CIPQC_CHECK_USER);


                //// 显示文控版本（模板编号）
                //rowIndex++;
                //setThisRow = sheet.GetRow(rowIndex);
                //if (setThisRow == null)
                //{
                //    setThisRow = sheet.CreateRow(rowIndex);
                //}

                //for (int i = setThisRow.Cells.Count; i < 14; i++)
                //{
                //    ICell cell = setThisRow.CreateCell(i);
                //}
                //setThisRow.Cells[7].SetCellValue(model.TemplateNo);
                //cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 7, 8);//合并7-8列
                //sheet.AddMergedRegion(cellRangeAddress);

                //notesStyle = workbook.CreateCellStyle();
                //notesStyle.BorderRight = BorderStyle.None;  // 移除右边框
                //notesStyle.BorderLeft = BorderStyle.None;
                //notesStyle.BorderBottom = BorderStyle.None;
                //notesStyle.BorderBottom = BorderStyle.None;
                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                //for (int i = 0; i < 15; i++)
                //{
                //    setThisRow.Cells[i].CellStyle = notesStyle;
                //}

                rowIndex++;  // 移动到下一行
                int totalRow = sheet.LastRowNum;  // 获取工作表最后一行索引
                // 从当前行开始，逐行删除直到最后一行
                while (rowIndex <= totalRow)
                {
                    sheet.RemoveRow(sheet.GetRow(rowIndex));  // 删除行
                    rowIndex++;
                }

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

        private static IWorkbook ExportDataToWorkbookForLuoji(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
        {

            IWorkbook workbook = null;
            ISheet sheet = null;
            FileStream fs = null;

            //开始渲染内容行
            int rowIndex = 5;

            IRow setThisRow;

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
                header.Cells[1].SetCellValue(model.ProcessName);
                // 设备名称
                header.Cells[4].SetCellValue(model.DeviceName);
                // 设备编号
                header.Cells[7].SetCellValue(model.DeviceNo);
                // 保养日期
                header.Cells[13].SetCellValue(model.YYYYMMDD);


                //初始化跨行数
                int rowSpanCount = 1;
                //用于判断该级别是否完成
                int startRowIndex = 0;
                //判断是否第一个级别的数据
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

                    //跨行数
                    rowSpanCount = int.Parse(dr["RowCount"].ToString());

                    if (isFirstRow)
                    {
                        //// 序号
                        //setThisRow.Cells[0].SetCellValue(dr["CSEQ"].ToString());
                        //// 保养项目
                        //setThisRow.Cells[1].SetCellValue(dr["CITEM_NAME"].ToString());
                        //// 周期(天）
                        //setThisRow.Cells[2].SetCellValue(dr["Cycle"].ToString());
                        ////保养内容
                        //setThisRow.Cells[3].SetCellValue(dr["CITEM_DESC"].ToString());
                        ////检测工具
                        //setThisRow.Cells[4].SetCellValue("");

                        ////检查标准
                        //setThisRow.Cells[5].SetCellValue(dr["CSTANDARD_VALUE"].ToString());


                        ////添加图片到单元格
                        //var imageUrl = "http://192.168.64.84:6682/repairimages/202509/10/37d9d8df-5cf0-4f3b-9a2d-1b78add3a655.png";
                        //AddImage(workbook, sheet, imageUrl, 5, 5, 60, 60, 3, rowIndex, 3, rowIndex);

                        var abnormity = dr["CABNORMITY"].ToString();
                        var spList = abnormity.Split(';').ToList();
                        var sp1 = spList.Count > 0 ? spList[0] : "";
                        var sp2 = spList.Count > 1 ? spList[1] : "";
                        var sp3 = spList.Count > 2 ? spList[2] : "";
                        var sp4 = spList.Count > 3 ? spList[3] : "";
                        var sp5 = spList.Count > 4 ? spList[4] : "";
                        var sp6 = spList.Count > 5 ? spList[5] : "";

                        //SP1
                        setThisRow.Cells[7].SetCellValue(sp1);
                        //SP2
                        setThisRow.Cells[8].SetCellValue(sp2);
                        //SP3
                        setThisRow.Cells[9].SetCellValue(sp3);
                        //SP4
                        setThisRow.Cells[10].SetCellValue(sp4);
                        //SP5
                        setThisRow.Cells[11].SetCellValue(sp5);
                        //SP6
                        setThisRow.Cells[12].SetCellValue(sp6);

                        //判定
                        setThisRow.Cells[13].SetCellValue(dr["CINPUT_VALUE"].ToString());
                        //备注
                        setThisRow.Cells[14].SetCellValue(dr["CREMARK"].ToString());

                        // 设置合并区域
                        if (rowSpanCount > 1)
                        {
                            //cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 2, 2);
                            //sheet.AddMergedRegion(cellRangeAddress);

                        }
                        isFirstRow = false;
                    }
                    else
                    {
                        //// 序号
                        //setThisRow.Cells[0].SetCellValue(dr["CSEQ"].ToString());
                        //// 保养项目
                        //setThisRow.Cells[1].SetCellValue(dr["CITEM_NAME"].ToString());
                        ////// 周期(天）
                        ////setThisRow.Cells[2].SetCellValue(dr["Cycle"].ToString());
                        ////保养内容
                        //setThisRow.Cells[3].SetCellValue(dr["CITEM_DESC"].ToString());
                        ////检测工具
                        //setThisRow.Cells[4].SetCellValue("");

                        ////检查标准
                        //setThisRow.Cells[5].SetCellValue(dr["CSTANDARD_VALUE"].ToString());


                        ////添加图片到单元格
                        //var imageUrl = "http://192.168.64.84:6682/repairimages/202509/10/37d9d8df-5cf0-4f3b-9a2d-1b78add3a655.png";
                        //AddImage(workbook, sheet, imageUrl, 5, 5, 60, 60, 3, rowIndex, 3, rowIndex);

                        var abnormity = dr["CABNORMITY"].ToString();
                        var spList = abnormity.Split(';').ToList();
                        var sp1 = spList.Count > 0 ? spList[0] : "";
                        var sp2 = spList.Count > 1 ? spList[1] : "";
                        var sp3 = spList.Count > 2 ? spList[2] : "";
                        var sp4 = spList.Count > 3 ? spList[3] : "";
                        var sp5 = spList.Count > 4 ? spList[4] : "";
                        var sp6 = spList.Count > 5 ? spList[5] : "";

                        //SP1
                        setThisRow.Cells[7].SetCellValue(sp1);
                        //SP2
                        setThisRow.Cells[8].SetCellValue(sp2);
                        //SP3
                        setThisRow.Cells[9].SetCellValue(sp3);
                        //SP4
                        setThisRow.Cells[10].SetCellValue(sp4);
                        //SP5
                        setThisRow.Cells[11].SetCellValue(sp5);
                        //SP6
                        setThisRow.Cells[12].SetCellValue(sp6);

                        //判定
                        setThisRow.Cells[13].SetCellValue(dr["CINPUT_VALUE"].ToString());
                        //备注
                        setThisRow.Cells[14].SetCellValue(dr["CREMARK"].ToString());

                    }
                    rowIndex = rowIndex + 1;
                    startRowIndex++;

                    if (startRowIndex >= rowSpanCount)
                    {
                        // 表示本项目已输出完成
                        startRowIndex = 0;
                        isFirstRow = true;
                    }
                }


                //开始底部页面的内容渲染
                ICellStyle notesStyle = workbook.CreateCellStyle();
                notesStyle.WrapText = true;//设置换行这个要先设置
                IFont font = workbook.CreateFont();
                font.FontHeightInPoints = 10;
                notesStyle.SetFont(font);
                notesStyle.BorderLeft = BorderStyle.Thin;

                //notesStyle = workbook.CreateCellStyle();
                notesStyle.BorderRight = BorderStyle.None;  // 移除右边框
                notesStyle.BorderLeft = BorderStyle.None;
                notesStyle.BorderBottom = BorderStyle.None;
                notesStyle.BorderBottom = BorderStyle.None;


                //备注
                //rowIndex = rowIndex + 1;
                //setThisRow = sheet.GetRow(19);//，空白项以“/”表示

                //for (int i = setThisRow.Cells.Count; i < 15; i++)
                //{
                //    ICell cell = setThisRow.CreateCell(i);
                //}

                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                //for (int i = 0; i < 15; i++)
                //{
                //    setThisRow.Cells[i].CellStyle = notesStyle;
                //}
                //setThisRow.Cells[0].SetCellValue("*需填写数值 范围内请打○ 超出范围调整后△ 异常╳(需备注原因)  备注：测RUN-OUT前，需清洗夹头");
                //setThisRow.Cells[0].CellStyle = notesStyle;// 应用样式
                //cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 0, 14);//合并0-2列
                //sheet.AddMergedRegion(cellRangeAddress);

                //保养人、生产部确认、工艺部确认、品质部确认
                rowIndex++;
                setThisRow = sheet.GetRow(23);
                //if (setThisRow == null)
                //{
                //    setThisRow = sheet.CreateRow(rowIndex);
                //}

                //for (int i = setThisRow.Cells.Count; i < 14; i++)
                //{
                //    ICell cell = setThisRow.CreateCell(i);
                //}

                ////// 遍历前9列（索引0-8），清除所有单元格的右边框
                //for (int i = 0; i < 15; i++)
                //{
                //    setThisRow.Cells[i].CellStyle = notesStyle;
                //}
                setThisRow.Cells[0].CellStyle = setThisRow.Cells[1].CellStyle;
                //setThisRow.Cells[0].SetCellValue("保养人：");
                setThisRow.Cells[1].SetCellValue(model.CEMPOLYEE_NAME);
                //setThisRow.Cells[3].SetCellValue("生产部确认：");
                setThisRow.Cells[4].SetCellValue(model.CCHECK_USER);
                //setThisRow.Cells[6].SetCellValue("工艺部确认：");
                setThisRow.Cells[7].SetCellValue(model.CENGINEERING_CHECK_USER);
                //setThisRow.Cells[11].SetCellValue("品质部确认：");
                setThisRow.Cells[12].SetCellValue(model.CIPQC_CHECK_USER);


                //// 显示文控版本（模板编号）
                //rowIndex++;
                //setThisRow = sheet.GetRow(rowIndex);
                //if (setThisRow == null)
                //{
                //    setThisRow = sheet.CreateRow(rowIndex);
                //}

                //for (int i = setThisRow.Cells.Count; i < 14; i++)
                //{
                //    ICell cell = setThisRow.CreateCell(i);
                //}
                //setThisRow.Cells[7].SetCellValue(model.TemplateNo);
                //cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 7, 8);//合并7-8列
                //sheet.AddMergedRegion(cellRangeAddress);

                //notesStyle = workbook.CreateCellStyle();
                //notesStyle.BorderRight = BorderStyle.None;  // 移除右边框
                //notesStyle.BorderLeft = BorderStyle.None;
                //notesStyle.BorderBottom = BorderStyle.None;
                //notesStyle.BorderBottom = BorderStyle.None;
                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                //for (int i = 0; i < 15; i++)
                //{
                //    setThisRow.Cells[i].CellStyle = notesStyle;
                //}

                rowIndex++;  // 移动到下一行
                int totalRow = sheet.LastRowNum;  // 获取工作表最后一行索引
                // 从当前行开始，逐行删除直到最后一行
                while (rowIndex <= totalRow)
                {
                    sheet.RemoveRow(sheet.GetRow(rowIndex));  // 删除行
                    rowIndex++;
                }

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



        private static IWorkbook ExportDataToWorkbook(ReportBaseInfo model, DataTable dt, string templateFilePath, string savePath, string shiftNo)
        {

            IWorkbook workbook = null;
            ISheet sheet = null;
            FileStream fs = null;

            //开始渲染内容行
            int rowIndex = 5;

            IRow setThisRow;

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
                header.Cells[1].SetCellValue(model.ProcessName);
                // 设备名称
                header.Cells[3].SetCellValue(model.DeviceName);
                // 设备编号
                header.Cells[5].SetCellValue(model.DeviceNo);
                // 保养日期
                header.Cells[8].SetCellValue(model.YYYYMMDD);


                //初始化跨行数
                int rowSpanCount = 1;
                //用于判断该级别是否完成
                int startRowIndex = 0;
                //判断是否第一个级别的数据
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

                    //跨行数
                    rowSpanCount = int.Parse(dr["RowCount"].ToString());

                    if (isFirstRow)
                    {
                        // 级别
                        setThisRow.Cells[0].SetCellValue(dr["Level"].ToString());
                        // 周期天
                        setThisRow.Cells[1].SetCellValue(dr["Cycle"].ToString());
                        // 保养内容
                        setThisRow.Cells[2].SetCellValue(dr["MaintenanceItems"].ToString());
                        //基准
                        setThisRow.Cells[3].SetCellValue(dr["Standard"].ToString());
                        //正常
                        setThisRow.Cells[4].SetCellValue(dr["Normal"].ToString());
                        //异常
                        setThisRow.Cells[5].SetCellValue(dr["Abnormal"].ToString());
                        //更换配件
                        setThisRow.Cells[6].SetCellValue(dr["ReplacePart"].ToString());
                        //配件型号
                        setThisRow.Cells[7].SetCellValue(dr["AccessoriesModel"].ToString());
                        //保养时间
                        setThisRow.Cells[8].SetCellValue(dr["Times"].ToString());

                        // 设置合并区域
                        if (rowSpanCount > 1)
                        {
                            cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 0, 0);
                            sheet.AddMergedRegion(cellRangeAddress);
                            cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 1, 1);
                            sheet.AddMergedRegion(cellRangeAddress);
                            cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex + rowSpanCount - 1, 8, 8);
                            sheet.AddMergedRegion(cellRangeAddress);

                        }
                        isFirstRow = false;
                    }
                    else
                    {
                        //// 级别
                        //setThisRow.Cells[0].SetCellValue(dr["Level"].ToString());
                        //// 周期天
                        //setThisRow.Cells[1].SetCellValue(dr["Cycle"].ToString());
                        // 保养内容
                        setThisRow.Cells[2].SetCellValue(dr["MaintenanceItems"].ToString());
                        //基准
                        setThisRow.Cells[3].SetCellValue(dr["Standard"].ToString());
                        //正常
                        setThisRow.Cells[4].SetCellValue(dr["Normal"].ToString());
                        //异常
                        setThisRow.Cells[5].SetCellValue(dr["Abnormal"].ToString());
                        //更换配件
                        setThisRow.Cells[6].SetCellValue(dr["ReplacePart"].ToString());
                        //配件型号
                        setThisRow.Cells[7].SetCellValue(dr["AccessoriesModel"].ToString());
                        //保养时间
                        //setThisRow.Cells[8].SetCellValue(dr["Times"].ToString());
                    }
                    rowIndex = rowIndex + 1;
                    startRowIndex++;

                    if (startRowIndex >= rowSpanCount)
                    {
                        // 表示本项目已输出完成
                        startRowIndex = 0;
                        isFirstRow = true;
                    }
                                     
                    //// 输入每行的数据
                    //for (int i = 0; i < rowSpanCount; i++)
                    //{
                    //    rowIndex = rowIndex + 1;
                    //    //再另起一行
                    //    setThisRow = sheet.GetRow(rowIndex);
                    //    //// 保养内容
                    //    //setThisRow.Cells[2].SetCellValue(dr["MaintenanceItems"].ToString());
                    //    ////基准
                    //    //setThisRow.Cells[3].SetCellValue(dr["Standard"].ToString());
                    //    ////正常
                    //    //setThisRow.Cells[4].SetCellValue(dr["Normal"].ToString());
                    //    ////异常
                    //    //setThisRow.Cells[5].SetCellValue(dr["Abnormal"].ToString());
                    //    ////更换配件
                    //    //setThisRow.Cells[6].SetCellValue(dr["ReplacePart"].ToString());
                    //    ////配件型号
                    //    //setThisRow.Cells[8].SetCellValue(dr["AccessoriesModel"].ToString());


                    //    // 级别
                    //    setThisRow.Cells[0].SetCellValue(dr["Level"].ToString());
                    //    // 周期天
                    //    setThisRow.Cells[1].SetCellValue(dr["Cycle"].ToString());
                    //    // 保养内容
                    //    setThisRow.Cells[2].SetCellValue(dr["MaintenanceItems"].ToString());
                    //    //基准
                    //    setThisRow.Cells[3].SetCellValue(dr["Standard"].ToString());
                    //    //正常
                    //    setThisRow.Cells[4].SetCellValue(dr["Normal"].ToString());
                    //    //异常
                    //    setThisRow.Cells[5].SetCellValue(dr["Abnormal"].ToString());
                    //    //更换配件
                    //    setThisRow.Cells[6].SetCellValue(dr["ReplacePart"].ToString());
                    //    //配件型号
                    //    setThisRow.Cells[7].SetCellValue(dr["AccessoriesModel"].ToString());
                    //    //保养时间
                    //    setThisRow.Cells[8].SetCellValue(dr["Times"].ToString());

                    //}
                }


                //开始底部页面的内容渲染
                ICellStyle notesStyle = workbook.CreateCellStyle();
                notesStyle.WrapText = true;//设置换行这个要先设置
                IFont font = workbook.CreateFont();
                font.FontHeightInPoints = 10;
                notesStyle.SetFont(font);
                notesStyle.BorderLeft = BorderStyle.Thin;


                //notesStyle = workbook.CreateCellStyle();
                notesStyle.BorderRight = BorderStyle.None;  // 移除右边框
                notesStyle.BorderLeft = BorderStyle.None;
                notesStyle.BorderBottom = BorderStyle.None;
                notesStyle.BorderBottom = BorderStyle.None;
                

                //备注
                //rowIndex = rowIndex + 1;
                setThisRow = sheet.GetRow(rowIndex);//，空白项以“/”表示
                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                for (int i = 0; i < 9; i++)
                {
                    setThisRow.Cells[i].CellStyle = notesStyle;
                }
                setThisRow.Cells[0].SetCellValue("备注：C级保养=A+C级保养");
                //setThisRow.Cells[0].CellStyle = notesStyle;// 应用样式
                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 0, 8);//合并0-2列
                sheet.AddMergedRegion(cellRangeAddress);

                //保养人、生产部确认、工艺部确认、品质部确认
                rowIndex++;
                setThisRow = sheet.GetRow(rowIndex);
                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                for (int i = 0; i < 9; i++)
                {
                    setThisRow.Cells[i].CellStyle = notesStyle;
                }
                setThisRow.Cells[0].CellStyle = setThisRow.Cells[1].CellStyle;
                setThisRow.Cells[1].SetCellValue("保养人：");
                setThisRow.Cells[2].SetCellValue(model.CEMPOLYEE_NAME);
                setThisRow.Cells[3].SetCellValue("生产部确认：");
                setThisRow.Cells[4].SetCellValue(model.CCHECK_USER);
                setThisRow.Cells[5].SetCellValue("工艺部确认：");
                setThisRow.Cells[6].SetCellValue(model.CENGINEERING_CHECK_USER);
                setThisRow.Cells[7].SetCellValue("品质部确认：");
                setThisRow.Cells[8].SetCellValue(model.CIPQC_CHECK_USER);


                // 显示文控版本（模板编号）
                rowIndex++;
                setThisRow = sheet.GetRow(rowIndex);
                setThisRow.Cells[7].SetCellValue(model.TemplateNo);
                cellRangeAddress = new CellRangeAddress(rowIndex, rowIndex, 7, 8);//合并7-8列
                sheet.AddMergedRegion(cellRangeAddress);

                //notesStyle = workbook.CreateCellStyle();
                //notesStyle.BorderRight = BorderStyle.None;  // 移除右边框
                //notesStyle.BorderLeft = BorderStyle.None;
                //notesStyle.BorderBottom = BorderStyle.None;
                //notesStyle.BorderBottom = BorderStyle.None;
                //// 遍历前9列（索引0-8），清除所有单元格的右边框
                for (int i = 0; i < 9; i++)
                {
                    setThisRow.Cells[i].CellStyle = notesStyle;
                }

                rowIndex++;  // 移动到下一行
                int totalRow = sheet.LastRowNum;  // 获取工作表最后一行索引
                // 从当前行开始，逐行删除直到最后一行
                while (rowIndex <= totalRow)
                {
                    sheet.RemoveRow(sheet.GetRow(rowIndex));  // 删除行
                    rowIndex++;
                }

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
                    workbook.Write(fsOut, true);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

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
                    row.GetCell(notNullColumnIndex) != null)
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
            if (dataRow[11] != DBNull.Value && !string.IsNullOrEmpty(dataRow[11].ToString()))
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


        public static Stream ExportDataToStreamFByReport(List<ByReportExport> exportList)
        {

            IWorkbook workbook = null;
            try
            {
                workbook = ExportDataToWorkbookByReport(exportList);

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

        private static IWorkbook ExportDataToWorkbookByReport(List<ByReportExport> exportList)
        {

            IWorkbook workbook = null;
            ISheet sheet = null;
            FileStream fs = null;

            //开始渲染内容行
            int rowIndex = 5;

            IRow setThisRow;

            try
            {
                string templateFilePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + "Files\\Excel\\设备保养点检表.xlsx";
                
                bool isCompatible = NPOIExcelHelper.GetIsCompatible(templateFilePath);

                fs = new FileStream(templateFilePath, FileMode.Open, FileAccess.Read);
                workbook = NPOIExcelHelper.CreateWorkbook(isCompatible, fs);
                sheet = workbook.GetSheetAt(0);//获取第一个工作表
                sheet.ForceFormulaRecalculation = true;
                if (sheet == null)
                {
                    throw new Exception("错误的模板文件");
                }

                //// 设置标题
                //IRow header = sheet.GetRow(1);
                //header.Cells[0].SetCellValue(model.TemplateName);

                //// 工序
                //header = sheet.GetRow(2);
                //header.Cells[1].SetCellValue(model.ProcessName);
                //// 设备名称
                //header.Cells[4].SetCellValue(model.DeviceName);
                //// 设备编号
                //header.Cells[7].SetCellValue(model.DeviceNo);
                //// 保养日期
                //header.Cells[13].SetCellValue(model.YYYYMMDD);

                //开始内容渲染
                ICellStyle normalStyle = workbook.CreateCellStyle();
                normalStyle.WrapText = true;//设置换行这个要先设置
                normalStyle.BorderLeft = BorderStyle.Thin;
                normalStyle.BorderRight = BorderStyle.Thin;
                normalStyle.BorderLeft = BorderStyle.Thin;
                normalStyle.BorderTop = BorderStyle.Thin;
                normalStyle.BorderBottom = BorderStyle.Thin;
                IFont font = workbook.CreateFont();
                font.FontHeightInPoints = 10;
                normalStyle.SetFont(font);

                // 输出内容
                foreach (var export in exportList)
                {
                    setThisRow = sheet.GetRow(rowIndex);
                    if (setThisRow==null)
                    {
                        setThisRow = sheet.CreateRow(rowIndex);
                    }

                    if (setThisRow.Cells.Count==0)
                    {
                        setThisRow.Cells.Add(setThisRow.CreateCell(0));
                    }

                    setThisRow.Cells[0].SetCellValue(export.ReportName);
                    rowIndex = rowIndex + 1;
                }

                rowIndex++;  // 移动到下一行
                int totalRow = sheet.LastRowNum;  // 获取工作表最后一行索引
                // 从当前行开始，逐行删除直到最后一行
                while (rowIndex <= totalRow)
                {
                    sheet.RemoveRow(sheet.GetRow(rowIndex));  // 删除行
                    rowIndex++;
                }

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
    }
}
