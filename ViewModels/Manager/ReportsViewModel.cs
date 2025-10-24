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

namespace PhoneShop.ViewModels.Manager
{
    public class ReportsViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;

        public ObservableCollection<OrdersModel> Orders { get; }
        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                RaisePropertyChanged();
            }
        }
        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                RaisePropertyChanged();
            }
        }

        public ICommand ApplyFiltersCommand { get; }
        public ICommand ExportToExcelCommand { get; }
        public ICommand ExportToPdfCommand { get; }

        public ReportsViewModel()
        {
            _client = new SupabaseClient();
            Orders = new ObservableCollection<OrdersModel>();
            LoadOrdersAsync();

            ApplyFiltersCommand = new RelayCommand(ApplyFilters);
            ExportToExcelCommand = new RelayCommand(ExportToExcel);
            ExportToPdfCommand = new RelayCommand(ExportToPdf);

        }

        private void ApplyFilters(object? param)
        {
            if (StartDate > EndDate)
            {
                MessageBox.Show("Начальная дата не может быть позже конечной.");
                return;
            }

            var filteredOrders = Orders.ToList();

            if (StartDate.HasValue && EndDate.HasValue)
            {
                filteredOrders = filteredOrders
                    .Where(o => o.order_date >= StartDate.Value && o.order_date <= EndDate.Value)
                    .ToList();
            }

            Orders.Clear();
            foreach (var order in filteredOrders)
            {
                Orders.Add(order);
            }
        }

        private async void LoadOrdersAsync()
        {
            try
            {
                Orders.Clear();
                var result = await _client.GetAllOrders();
                foreach (var order in result)
                {
                    Orders.Add(order);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void ExportToExcel(object? param)
        {
            var filteredOrders = FilterOrdersByDate(Orders.ToList());

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Отчет");
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Дата";
            worksheet.Cell(1, 3).Value = "Сумма";
            worksheet.Cell(1, 4).Value = "Статус";

            int row = 2;
            foreach (var order in filteredOrders)
            {
                worksheet.Cell(row, 1).Value = order.order_id;
                worksheet.Cell(row, 2).Value = order.order_date.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 3).Value = order.total_amount;
                worksheet.Cell(row, 4).Value = order.status;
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
            var filteredOrders = FilterOrdersByDate(Orders.ToList());

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf"
            };
            if (saveFileDialog.ShowDialog() != true) return;

            try
            {
                // Создаем документ
                var document = CreateDocument(filteredOrders);
                DefineStyles(document);
                // Рендерим в PDF
                var renderer = new PdfDocumentRenderer(unicode: true)
                {
                    Document = document
                };
                renderer.RenderDocument();
                renderer.PdfDocument.Save(saveFileDialog.FileName);

                MessageBox.Show("Отчет успешно экспортирован в PDF.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта в PDF: {ex.Message}");
            }
        }

        private void DefineStyles(Document document)
        {
            MigraDoc.DocumentObjectModel.Style style = document.Styles["Normal"];
            style.Font.Name = "Arial";
            style.Font.Size = 10;
        }

        private List<OrdersModel> FilterOrdersByDate(List<OrdersModel> orders)
        {
            if (StartDate.HasValue && EndDate.HasValue)
            {
                return orders
                    .Where(o => o.order_date >= StartDate.Value && o.order_date <= EndDate.Value)
                    .ToList();
            }
            return orders;
        }

        private Document CreateDocument(List<OrdersModel> orders)
        {
            var document = new Document();
            Section section = document.AddSection();

            // Заголовок
            Paragraph title = section.Headers.Primary.AddParagraph("Отчет по заказам");
            title.Format.Alignment = ParagraphAlignment.Center;
            title.Format.Font.Size = 16;
            title.Format.Font.Bold = true;

            // Таблица
            var table = section.AddTable();
            table.Borders.Visible = true;
            table.Format.Font.Size = 12;
            table.Columns.Add(new Column() { Width = "2cm" });
            table.Columns.Add(new Column() { Width = "3cm" });
            table.Columns.Add(new Column() { Width = "3cm" });
            table.Columns.Add(new Column() { Width = "4cm" });

            // Заголовки
            AddRow(table, new[] { "ID", "Дата", "Сумма", "Статус" }, bold: true);

            // Данные
            foreach (var order in orders)
            {
                AddRow(table, new[]
                {
            order.order_id.ToString(),
            order.order_date.ToString("yyyy-MM-dd"),
            order.total_amount.ToString("C"),
            order.status
        }, bold: false);
            }

            return document;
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
}
