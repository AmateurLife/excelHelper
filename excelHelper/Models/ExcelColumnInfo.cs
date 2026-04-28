using System.Collections.Generic;

namespace excelHelper.Models
{
    public class ExcelColumnInfo
    {
        public string ColumnName { get; set; } = string.Empty;
        public int ColumnIndex { get; set; }
    }

    public class ExcelData
    {
        public List<string> ColumnNames { get; set; } = new();
        public List<Dictionary<string, string>> Rows { get; set; } = new();
    }
}
