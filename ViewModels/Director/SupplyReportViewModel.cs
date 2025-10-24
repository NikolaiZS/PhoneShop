using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Microsoft.Win32;
using System.IO;
using System.Reflection.Metadata;
using System.Windows.Documents;
using ClosedXML.Excel;
using iTextSharp.text.pdf;
using iTextSharp.text;
using PdfSharp.Pdf;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.DocumentObjectModel.IO;
using Table = MigraDoc.DocumentObjectModel.Tables.Table;
using VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment;
using Section = MigraDoc.DocumentObjectModel.Section;
using Document = MigraDoc.DocumentObjectModel.Document;
using Paragraph = MigraDoc.DocumentObjectModel.Paragraph;

namespace PhoneShop.ViewModels.Director
{
    public class SupplyReportViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;

        public ObservableCollection<SupplyItemsModel> SupplyItems { get; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ICommand ExportToExcelCommand { get; }
        public ICommand ExportToPdfCommand { get; }

        public SupplyReportViewModel()
        {
            _client = new SupabaseClient();
            SupplyItems = new ObservableCollection<SupplyItemsModel>();
            LoadSupplyItemsAsync();

            ExportToExcelCommand = new RelayCommand(ExportToExcel);
            ExportToPdfCommand = new RelayCommand(ExportToPdf);
        }

        private ObservableCollection<SupplyItemWithDate> _supplyItemsWithDate;
        public ObservableCollection<SupplyItemWithDate> SupplyItemsWithDate
        {
            get => _supplyItemsWithDate;
            set
            {
                _supplyItemsWithDate = value;
                RaisePropertyChanged();
            }
        }

        private async void LoadSupplyItemsAsync()
        {
            try
            {
                // Загрузите все поставки с датами
                var suppliesResult = await _client.GetAllSupplies();
                var supplyDateMap = suppliesResult.ToDictionary(s => s.supply_id, s => s.supply_date);

                // Загрузите все позиции поставок
                var supplyItemsResult = await _client.GetAllSupplyItems();

                // Объедините данные
                var combinedList = new List<SupplyItemWithDate>();
                foreach (var item in supplyItemsResult)
                {
                    if (supplyDateMap.TryGetValue(item.supply_id, out var date))
                    {
                        combinedList.Add(new SupplyItemWithDate
                        {
                            supply_id = item.supply_id,
                            phone_id = item.phone_id,
                            quantity = item.quantity,
                            total_cost = item.total_cost,
                            supply_date = date
                        });
                    }
                }

                SupplyItemsWithDate = new ObservableCollection<SupplyItemWithDate>(combinedList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставок: {ex.Message}");
            }
        }

        private void ExportToExcel(object? param)
        {
            var filteredItems = FilterByDate(SupplyItemsWithDate.ToList());

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Поставки");

            worksheet.Cell(1, 1).Value = "Поставка ID";
            worksheet.Cell(1, 2).Value = "Модель";
            worksheet.Cell(1, 3).Value = "Количество";
            worksheet.Cell(1, 4).Value = "Сумма";

            int row = 2;
            foreach (var item in filteredItems)
            {
                worksheet.Cell(row, 1).Value = item.supply_id;
                worksheet.Cell(row, 2).Value = item.phone_id;
                worksheet.Cell(row, 3).Value = item.quantity;
                worksheet.Cell(row, 4).Value = item.total_cost;
                row++;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                workbook.SaveAs(saveFileDialog.FileName);
                MessageBox.Show("Отчет успешно экспортирован в Excel.");
            }
        }

        private void ExportToPdf(object? param)
        {
            var filteredItems = FilterByDate(SupplyItemsWithDate.ToList());

            var document = new Document();
            var section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;

            var title = section.Headers.Primary.AddParagraph("Отчет по поставкам");
            title.Format.Alignment = ParagraphAlignment.Center;
            title.Format.Font.Size = 16;
            title.Format.Font.Bold = true;

            var table = section.AddTable();
            table.Borders.Visible = true;
            table.Columns.Add(new Column() { Width = "2cm" });
            table.Columns.Add(new Column() { Width = "3cm" });
            table.Columns.Add(new Column() { Width = "2cm" });
            table.Columns.Add(new Column() { Width = "3cm" });
            table.Columns.Add(new Column() { Width = "3cm" });

            AddRow(table, new[] { "Поставка ID", "Модель", "Количество", "Сумма", "Статус" }, bold: true);

            foreach (var item in filteredItems)
            {
                AddRow(table, new[]
                {
                item.supply_id.ToString(),
                item.phone_id.ToString(),
                item.quantity.ToString(),
                item.total_cost.ToString(),
            }, bold: false);
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                var renderer = new PdfDocumentRenderer(unicode: true)
                {
                    Document = document
                };
                renderer.RenderDocument();
                renderer.PdfDocument.Save(saveFileDialog.FileName);
                MessageBox.Show("Отчет успешно экспортирован в PDF.");
            }
        }

        private List<SupplyItemWithDate> FilterByDate(List<SupplyItemWithDate> items)
        {
            if (StartDate.HasValue && EndDate.HasValue)
            {
                return items
                    .Where(i => i.supply_date >= StartDate.Value && i.supply_date <= EndDate.Value)
                    .ToList();
            }
            return items;
        }

        private void AddRow(Table table, string[] cells, bool bold = false)
        {
            var row = table.AddRow();
            for (int i = 0; i < cells.Length; i++)
            {
                var cell = row.Cells[i];
                cell.AddParagraph(cells[i]);
                cell.VerticalAlignment = VerticalAlignment.Center;
                cell.Format.Font.Bold = bold;
            }
        }
    }

    public class SupplyItemWithDate : BaseViewModel
    {
        public int supply_id { get; set; }
        public int phone_id { get; set; }
        public int quantity { get; set; }
        public decimal? total_cost { get; set; }
        public DateTime supply_date { get; set; } // Поле из таблицы supplies
    }
}
