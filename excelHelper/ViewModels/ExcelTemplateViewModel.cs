#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using ExcelDataReader;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;

namespace excelHelper.ViewModels
{
    public class ExcelTemplateViewModel : BindableBase
    {
        private string _filePath = string.Empty;
        private string _templateText = string.Empty;
        private string _previewText = string.Empty;
        private DataSet? _dataSet;

        public ExcelTemplateViewModel()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            SelectFileCommand = new DelegateCommand(SelectFile);
            InsertColumnCommand = new DelegateCommand<string>(InsertColumn);
            ExportCommand = new DelegateCommand(Export);
        }

        public string FilePath
        {
            get => _filePath;
            set => SetProperty(ref _filePath, value);
        }

        public string TemplateText
        {
            get => _templateText;
            set
            {
                SetProperty(ref _templateText, value);
                UpdatePreview();
            }
        }

        public string PreviewText
        {
            get => _previewText;
            set => SetProperty(ref _previewText, value);
        }

        public ObservableCollection<string> ColumnNames { get; } = new();

        public DelegateCommand SelectFileCommand { get; }
        public DelegateCommand<string> InsertColumnCommand { get; }
        public DelegateCommand ExportCommand { get; }

        private void SelectFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Excel文件|*.xlsx;*.xls|所有文件|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                FilePath = dialog.FileName;
                LoadExcel();
            }
        }

        private void LoadExcel()
        {
            try
            {
                using var stream = File.Open(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = ExcelReaderFactory.CreateReader(stream);
                _dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                });

                var dataTable = _dataSet.Tables.Count > 0 ? _dataSet.Tables[0] : null;
                if (dataTable == null || dataTable.Columns.Count == 0)
                {
                    MessageBox.Show("Excel文件中没有数据", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ColumnNames.Clear();
                foreach (DataColumn column in dataTable.Columns)
                {
                    ColumnNames.Add(column.ColumnName);
                }

                UpdatePreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取Excel文件失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InsertColumn(string? columnName)
        {
            if (string.IsNullOrEmpty(columnName)) return;

            var placeholder = $"[{columnName}]";
            TemplateText += placeholder;
        }

        private void UpdatePreview()
        {
            if (string.IsNullOrEmpty(TemplateText) || _dataSet == null)
            {
                PreviewText = string.Empty;
                return;
            }

            try
            {
                var results = GenerateText(maxRows: 3);
                PreviewText = string.Join(Environment.NewLine, results);

                if (results.Count >= 3)
                {
                    PreviewText += Environment.NewLine + "...";
                }
            }
            catch
            {
                PreviewText = "模板格式错误";
            }
        }

        private List<string> GenerateText(int maxRows = int.MaxValue)
        {
            var results = new List<string>();
            var dataTable = _dataSet!.Tables.Count > 0 ? _dataSet.Tables[0] : null;
            if (dataTable == null) return results;

            for (var i = 0; i < dataTable.Rows.Count && results.Count < maxRows; i++)
            {
                var line = TemplateText;
                for (var j = 0; j < ColumnNames.Count; j++)
                {
                    var colName = ColumnNames[j];
                    var cellValue = dataTable.Rows[i][j]?.ToString() ?? string.Empty;
                    line = line.Replace($"[{colName}]", cellValue);
                }
                results.Add(line);
            }

            return results;
        }

        private async void Export()
        {
            if (string.IsNullOrEmpty(TemplateText) || _dataSet == null)
            {
                MessageBox.Show("请先选择Excel文件并输入模板语句", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "文本文件|*.txt|所有文件|*.*",
                DefaultExt = ".txt"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var results = GenerateText();
                    await File.WriteAllLinesAsync(dialog.FileName, results, Encoding.UTF8);
                    MessageBox.Show($"导出成功！共生成 {results.Count} 行", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
