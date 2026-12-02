using Newtonsoft.Json;

namespace CI.Server.Plugins.Common
{
    public class ExportModel
    {
        public string FileType { get; set; } = "xlsx";
        [JsonIgnore]
        public Stream TemplateFile { get; set; }
        public List<SheetModel> Sheets { get; set; } = new List<SheetModel>();
    }

    public class SheetModel
    {
        /// <summary>
        /// 列表模式(0:保留空行,1:删除空行,2:逐行递增)
        /// </summary>
        public int ListModel { get; set; }
        /// <summary>
        /// 是否分页
        /// </summary>
        public bool IsPage { get; set; }
        public int StartRow { get; set; }
        public int EndRow { get; set; }
        public int NewRow { get; set; }
        public int TotalRows { get; set; }
        public string SheetName { get; set; } = "Sheet1";
        public List<ColumnValueModel> ColumnValues { get; set; }
    }

    public class ColumnValueModel
    {
        public int RowIndex { get; set; }
        public int ColIndex { get; set; }
        public int PageIndex { get; set; }
        public object? Value { get; set; }
        public bool IsImage { get; set; }
        public ImageCellModel? ImageCell { get; set; }
    }

    public class ImageCellModel
    {
        public int StartRow { get; set; }
        public int StartCol { get; set; }
        public int EndRow { get; set; }
        public int EndCol { get; set; }
    }
}
