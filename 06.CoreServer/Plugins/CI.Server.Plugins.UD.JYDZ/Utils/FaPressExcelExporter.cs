using CI.Server.Plugins.UD.JYDZ.DTO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace CI.Server.Plugins.UD.JYDZ.Utils
{
    /// <summary>
    /// 按 CA-FW-ME070-01 原表把一条制作记录写入 Excel。只改数据格，表头和合并格式保持模板原样。
    /// </summary>
    public static class FaPressExcelExporter
    {
        /// <summary>
        /// 生成 xls 字节。找不到模板时抛出明确路径，避免导出成另一套空表。
        /// </summary>
        /// <param name="detail">制作记录明细</param>
        /// <returns>xls 文件内容</returns>
        public static async Task<byte[]> ExportAsync(FaPressDetailDto detail)
        {
            HSSFWorkbook workbook;
            await using (var file = OpenTemplate())
            {
                workbook = new HSSFWorkbook(file);
            }

            var sheet = workbook.GetSheetAt(0);
            Set(sheet, 0, 0, string.IsNullOrWhiteSpace(detail.CBILL_NO) ? "" : "单号：" + detail.CBILL_NO);
            Set(sheet, 2, 1, detail.CFA_NO);
            Set(sheet, 2, 14, detail.CFA_DATE?.ToString("yyyy-MM-dd"));
            Set(sheet, 3, 6, Join(detail.CPNL_QTY, detail.CSTACK_QTY));
            Set(sheet, 4, 8, detail.CBOARD_VENDOR_SPEC);
            Set(sheet, 5, 3, detail.CKRAFT_QTY);
            Set(sheet, 5, 11, detail.CLAYERUP_TYPE);
            Set(sheet, 8, 5, detail.CMEDIUM_REQUIRE);
            Set(sheet, 8, 10, detail.CPRESS_REQUIRE);

            var mediumLeft = new[] { detail.CMEDIUM_A1, detail.CMEDIUM_A2, detail.CMEDIUM_A3, detail.CMEDIUM_A4, detail.CMEDIUM_A5, detail.CMEDIUM_A6 };
            var mediumRight = new[] { detail.CMEDIUM_B1, detail.CMEDIUM_B2, detail.CMEDIUM_B3, detail.CMEDIUM_B4, detail.CMEDIUM_B5, detail.CMEDIUM_B6 };
            var pressLeft = new[] { detail.CPRESS_A1, detail.CPRESS_A2, detail.CPRESS_A3, detail.CPRESS_A4, detail.CPRESS_A5, detail.CPRESS_A6 };
            var pressRight = new[] { detail.CPRESS_B1, detail.CPRESS_B2, detail.CPRESS_B3, detail.CPRESS_B4, detail.CPRESS_B5, detail.CPRESS_B6 };
            for (var i = 0; i < 6; i++)
            {
                Set(sheet, 10 + i, 6, mediumLeft[i]);
                Set(sheet, 10 + i, 8, mediumRight[i]);
                Set(sheet, 10 + i, 10, pressLeft[i]);
                Set(sheet, 10 + i, 14, pressRight[i]);
            }

            Set(sheet, 16, 13, "签名（signing）：" + JoinSign(detail.CPRESS_SIGN, detail.CMEDIUM_SIGN, detail.CMEDIUM_CONFIRM_SIGN));
            Set(sheet, 17, 8, detail.CPROGRAM_NO);

            var steps = detail.Params.Where(x => x.CPARAM_TYPE == "压板").OrderBy(x => x.CSTEP_NO).Take(15).ToList();
            var cool = detail.Params.FirstOrDefault(x => x.CPARAM_TYPE == "冷压");
            for (var i = 0; i < 15; i++)
            {
                var step = i < steps.Count ? steps[i] : null;
                Set(sheet, 19, 2 + i, step?.CTEMP);
                Set(sheet, 20, 2 + i, step?.CPRESSURE);
                Set(sheet, 21, 2 + i, step?.CTIME);
            }
            Set(sheet, 19, 17, cool?.CTEMP);
            Set(sheet, 20, 17, cool?.CPRESSURE);
            Set(sheet, 21, 17, cool?.CTIME);
            Set(sheet, 22, 13, "签名（signing）：" + (detail.CPROCESS_SIGN ?? ""));

            var ppRows = detail.PpList.OrderBy(x => x.CSEQ).Take(3).ToList();
            for (var i = 0; i < ppRows.Count; i++)
            {
                var row = 25 + i;
                Set(sheet, row, 0, ppRows[i].CTYPE);
                Set(sheet, row, 1, ppRows[i].CVENDOR);
                Set(sheet, row, 6, ppRows[i].CRC);
                Set(sheet, row, 10, ppRows[i].CRF);
                Set(sheet, row, 14, ppRows[i].CGT);
            }
            Set(sheet, 28, 13, "签名（signing）：" + (detail.CPROCESS_SIGN ?? ""));

            WriteTarget(sheet, detail.Targets.FirstOrDefault(x => x.CITEM_NAME == "长边"), 31);
            WriteTarget(sheet, detail.Targets.FirstOrDefault(x => x.CITEM_NAME == "短边"), 33);
            Set(sheet, 35, 13, "签名（signing）：" + (detail.CPROCESS_SIGN ?? ""));

            var noMark = detail.CRELIABILITY == "无" ? "☑" : "□";
            var yesMark = detail.CRELIABILITY == "有" ? "☑" : "□";
            Set(sheet, 37, 0, $"可靠性实验引起白点织纹、气泡折痕等：                   无(No) {noMark}                有(Yes) {yesMark}");
            Set(sheet, 38, 13, "签名（signing）：" + (detail.CRELIABILITY_SIGN ?? ""));
            Set(sheet, 39, 2, detail.CRESULT == "ACC" ? "合格(ACC)  ☑" : "合格(ACC)  □");
            Set(sheet, 39, 6, detail.CRESULT == "REJ" ? "不合格(REJ) ☑" : "不合格(REJ) □");
            Set(sheet, 40, 2, "生产部（PD）：" + Review(detail.CPD_MAN, detail.CPD_TIME, detail.CPD_RESULT));
            Set(sheet, 40, 8, "工艺部（TD）：" + Review(detail.CTD_MAN, detail.CTD_TIME, detail.CTD_RESULT));
            Set(sheet, 40, 14, "品质部（QD）：" + Review(detail.CQD_MAN, detail.CQD_TIME, detail.CQD_RESULT));

            await WriteStructureImageAsync(workbook, sheet, detail.CSTRUCTURE_URL);

            using var stream = new MemoryStream();
            workbook.Write(stream, true);
            workbook.Close();
            return stream.ToArray();
        }

        /// <summary>
        /// 把一个边的理论值、公差、两行实测和平均值写到模板对应合并格的左上角。
        /// </summary>
        private static void WriteTarget(ISheet sheet, FaPressTargetDto? target, int startRow)
        {
            if (target == null) return;
            Set(sheet, startRow, 1, target.CTHEORY);
            Set(sheet, startRow, 3, target.CTOLERANCE);
            Set(sheet, startRow, 17, target.CAVERAGE);
            for (var row = 1; row <= 2; row++)
            {
                for (var col = 1; col <= 6; col++)
                {
                    var value = target.Values.FirstOrDefault(x => x.CROW == row && x.CCOL == col)?.CVALUE;
                    Set(sheet, startRow + row - 1, 5 + (col - 1) * 2, value);
                }
            }
        }

        /// <summary>
        /// 下载压板结构图片并贴到模板左下的压板结构区域。下载失败时保留空白，不中断导出。
        /// </summary>
        private static async Task WriteStructureImageAsync(HSSFWorkbook workbook, ISheet sheet, string? url)
        {
            if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
                var bytes = await http.GetByteArrayAsync(url);
                if (bytes.Length == 0) return;
                var type = bytes.Length > 2 && bytes[0] == 0x89 && bytes[1] == 0x50 ? PictureType.PNG : PictureType.JPEG;
                var index = workbook.AddPicture(bytes, type);
                var drawing = sheet.CreateDrawingPatriarch();
                var anchor = drawing.CreateAnchor(20, 20, 0, 0, 0, 7, 5, 16);
                drawing.CreatePicture(anchor, index);
            }
            catch
            {
                Set(sheet, 7, 0, "压板结构图片请在系统中查看");
            }
        }

        /// <summary>
        /// 优先读嵌在插件 DLL 里的模板。旁边如果还放着同名 xls，也可以用。
        /// </summary>
        private static Stream OpenTemplate()
        {
            var assembly = typeof(FaPressExcelExporter).Assembly;
            var embedded = assembly.GetManifestResourceStream("CA-FW-ME070-01.xls");
            if (embedded != null) return embedded;

            var assemblyDir = Path.GetDirectoryName(assembly.Location) ?? "";
            var candidates = new[]
            {
                Path.Combine(assemblyDir, "Templates", "CA-FW-ME070-01.xls"),
                Path.Combine(AppContext.BaseDirectory, "Templates", "CA-FW-ME070-01.xls"),
                Path.Combine(AppContext.BaseDirectory, "Plugins", "Templates", "CA-FW-ME070-01.xls")
            };
            var templatePath = candidates.FirstOrDefault(File.Exists);
            if (templatePath == null) throw new Exception("插件中未包含导出模板 CA-FW-ME070-01.xls。");
            return File.OpenRead(templatePath);
        }

        /// <summary>写入单元格文字，保留模板原有样式。</summary>
        private static void Set(ISheet sheet, int rowIndex, int colIndex, string? value)
        {
            var row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            var cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
            cell.SetCellValue(value ?? "");
        }

        private static string Join(string? left, string? right)
        {
            if (string.IsNullOrWhiteSpace(left) && string.IsNullOrWhiteSpace(right)) return "";
            return $"{left}/{right}";
        }

        private static string JoinSign(params string?[] names)
        {
            var text = names.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
            return text.Length == 0 ? "" : string.Join(" / ", text);
        }

        private static string Review(string? name, DateTime? time, string? result)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            var timeText = time.HasValue ? time.Value.ToString("yyyy-MM-dd HH:mm") : "";
            return $"{name} {timeText} {result}".Trim();
        }
    }
}
