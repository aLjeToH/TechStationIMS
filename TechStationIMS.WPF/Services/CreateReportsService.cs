using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using TechStationIMS.WPF.MVVM.Model.Report_models;

namespace TechStationIMS.WPF.Services
{
    public interface ICreateReportsService
    {
        Task CreateAvailablePartsReport(string filePath);
        Task CreateAvailablePartsByCategoriesReport(string filePath, string categoryName);
        Task CreateOutOfStockPartsReport(string filePath);
        Task CreateOutOfStockPartsByCategoriesReport(string filePath, string categoryName);
        Task CreatePurchaseExpensesReport(string filePath, DateTime startDate, DateTime endDate);
        Task CreatePurchaseExpensesByCategoriesReport(string filePath, DateTime startDate, DateTime endDate, string categoryName);
        Task CreateSupplierDeliveryReport(string filePath, DateTime startDate, DateTime endDate);
        Task CreateSupplierDeliveryByCategoriesReport(string filePath, DateTime startDate, DateTime endDate, string categoryName);
    }

    public class CreateReportsService : ICreateReportsService
    {
        private readonly ILoadDataService _loadDataService;

        public CreateReportsService(ILoadDataService loadDataService)
        {
            _loadDataService = loadDataService;
        }

        public async Task CreateAvailablePartsReport(string filePath)
        {
            List<AvailablePartsReport> availableParts = await _loadDataService.GetAvailablePartsAsync();

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                document.Add(new Paragraph("Список наявних запчастин на складі")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(3)).UseAllAvailableWidth();
                string[] headers = { "Артикул", "Запчастина", "Кількість" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var part in availableParts)
                {
                    table.AddCell(new Cell().Add(new Paragraph(part.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(part.PartName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(part.Quantity.ToString()).SetFont(fontRegular)));
                }

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreateAvailablePartsByCategoriesReport(string filePath, string categoryName)
        {
            List<AvailablePartsReport> availableParts = await _loadDataService.GetAvailablePartsByCategoriesAsync(categoryName);

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                document.Add(new Paragraph($"Список наявних запчастин на складі\nкатегорії '{categoryName}'")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(3)).UseAllAvailableWidth();
                string[] headers = { "Артикул", "Запчастина", "Кількість" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var part in availableParts)
                {
                    table.AddCell(new Cell().Add(new Paragraph(part.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(part.PartName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(part.Quantity.ToString()).SetFont(fontRegular)));
                }

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreateOutOfStockPartsReport(string filePath)
        {
            List<OutOfStockPartsReport> outOfStockParts = await _loadDataService.GetOutOfStockPartsAsync();

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                document.Add(new Paragraph("Список відсутніх запчастин на складі")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
                string[] headers = { "Артикул", "Запчастина" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var part in outOfStockParts)
                {
                    table.AddCell(new Cell().Add(new Paragraph(part.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(part.PartName).SetFont(fontRegular)));
                }

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreateOutOfStockPartsByCategoriesReport(string filePath, string categoryName)
        {
            List<OutOfStockPartsReport> outOfStockParts = await _loadDataService.GetOutOfStockPartsByCategoriesAsync(categoryName);

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                document.Add(new Paragraph($"Список відсутніх запчастин на складі\nкатегорії '{categoryName}'")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
                string[] headers = { "Артикул", "Запчастина" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var part in outOfStockParts)
                {
                    table.AddCell(new Cell().Add(new Paragraph(part.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(part.PartName).SetFont(fontRegular)));
                }

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreatePurchaseExpensesReport(string filePath, DateTime startDate, DateTime endDate)
        {
            List<PurchaseExpensesReport> purchaseExpenses = await _loadDataService.GetPurchaseExpensesAsync(startDate, endDate);

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                string formattedStartDate = startDate.ToString("yyyy.MM.dd");
                string formattedEndDate = endDate.ToString("yyyy.MM.dd");
                document.Add(new Paragraph($"Витрати на закупівлі запчастин\nз {formattedStartDate} по {formattedEndDate}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(4)).UseAllAvailableWidth();
                string[] headers = { "Артикул", "Запчастина", "Кількість", "Загальна ціна (грн)" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var expense in purchaseExpenses)
                {
                    table.AddCell(new Cell().Add(new Paragraph(expense.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(expense.PartName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(expense.TotalQuantity.ToString()).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(expense.TotalCost.ToString("F2")).SetFont(fontRegular)));
                }

                // Calculate total expenses
                double totalExpenses = (double)purchaseExpenses.Sum(e => e.TotalCost);

                table.AddFooterCell(new Cell(1, 3).Add(new Paragraph("Загальні витрати:").SetFont(fontBold)));
                table.AddFooterCell(new Cell().Add(new Paragraph(totalExpenses.ToString("F2")).SetFont(fontBold)));

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreatePurchaseExpensesByCategoriesReport(string filePath, DateTime startDate, DateTime endDate, string categoryName)
        {
            List<PurchaseExpensesReport> purchaseExpenses = await _loadDataService.GetPurchaseExpensesByCategoriesAsync(startDate, endDate, categoryName);

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                string formattedStartDate = startDate.ToString("yyyy.MM.dd");
                string formattedEndDate = endDate.ToString("yyyy.MM.dd");
                document.Add(new Paragraph($"Витрати на закупівлі запчастин\nз {formattedStartDate} по {formattedEndDate}\nкатегорії '{categoryName}'")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(4)).UseAllAvailableWidth();
                string[] headers = { "Артикул", "Запчастина", "Кількість", "Загальна ціна (грн)" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var expense in purchaseExpenses)
                {
                    table.AddCell(new Cell().Add(new Paragraph(expense.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(expense.PartName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(expense.TotalQuantity.ToString()).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(expense.TotalCost.ToString("F2")).SetFont(fontRegular)));
                }

                // Calculate total expenses
                double totalExpenses = (double)purchaseExpenses.Sum(e => e.TotalCost);

                table.AddFooterCell(new Cell(1, 3).Add(new Paragraph("Загальні витрати:").SetFont(fontBold)));
                table.AddFooterCell(new Cell().Add(new Paragraph(totalExpenses.ToString("F2")).SetFont(fontBold)));

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreateSupplierDeliveryReport(string filePath, DateTime startDate, DateTime endDate)
        {
            List<SupplierDeliveryReport> supplierDeliveries = await _loadDataService.GetSupplierDeliveriesAsync(startDate, endDate);

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                string formattedStartDate = startDate.ToString("yyyy.MM.dd");
                string formattedEndDate = endDate.ToString("yyyy.MM.dd");
                document.Add(new Paragraph($"Поставки запчастин\nз {formattedStartDate} по {formattedEndDate}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(5)).UseAllAvailableWidth();
                string[] headers = { "Постачальник", "Дата", "Артикул", "Запчастина", "Кількість" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var delivery in supplierDeliveries)
                {
                    table.AddCell(new Cell().Add(new Paragraph(delivery.SupplierName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.DeliveryDate.ToString("yyyy.MM.dd")).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.PartName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.Quantity.ToString()).SetFont(fontRegular)));
                }

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        public async Task CreateSupplierDeliveryByCategoriesReport(string filePath, DateTime startDate, DateTime endDate, string categoryName)
        {
            List<SupplierDeliveryReport> supplierDeliveries = await _loadDataService.GetSupplierDeliveriesByCategoriesAsync(startDate, endDate, categoryName);

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                PdfFont fontRegular = PdfFontFactory.CreateFont("C:/Windows/Fonts/arial.ttf", PdfEncodings.IDENTITY_H);
                PdfFont fontBold = PdfFontFactory.CreateFont("C:/Windows/Fonts/arialbd.ttf", PdfEncodings.IDENTITY_H);

                string formattedStartDate = startDate.ToString("yyyy.MM.dd");
                string formattedEndDate = endDate.ToString("yyyy.MM.dd");
                document.Add(new Paragraph($"Поставки запчастин\nз {formattedStartDate} по {formattedEndDate}\nкатегорії '{categoryName}'")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(fontBold)
                    .SetFontSize(20));

                document.Add(new Paragraph().SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(5)).UseAllAvailableWidth();
                string[] headers = { "Постачальник", "Дата", "Артикул", "Запчастина", "Кількість" };

                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fontBold)));
                }

                foreach (var delivery in supplierDeliveries)
                {
                    table.AddCell(new Cell().Add(new Paragraph(delivery.SupplierName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.DeliveryDate.ToString("yyyy.MM.dd")).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.SKU).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.PartName).SetFont(fontRegular)));
                    table.AddCell(new Cell().Add(new Paragraph(delivery.Quantity.ToString()).SetFont(fontRegular)));
                }

                document.Add(table);

                DateTime dateTime = DateTime.Now;
                string formattedDate = dateTime.ToString("yyyy.MM.dd");

                Table footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginTop(50);

                footerTable.AddCell(new Cell().Add(new Paragraph($"Дата: {formattedDate}").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT));

                footerTable.AddCell(new Cell().Add(new Paragraph("Підпис ____________").SetFont(fontRegular))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Add(footerTable);

                AddPageNumbers(pdf, fontRegular);
            }
        }

        private void AddPageNumbers(PdfDocument pdf, PdfFont font)
        {
            int totalPages = pdf.GetNumberOfPages();

            if (totalPages == 1) return;

            for (int i = 1; i <= totalPages; i++)
            {
                PdfPage page = pdf.GetPage(i);
                PdfCanvas canvas = new PdfCanvas(page);
                Rectangle pageSize = page.GetPageSize();
                float x = pageSize.GetRight() - 50;
                float y = pageSize.GetBottom() + 20;

                canvas.BeginText()
                      .SetFontAndSize(font, 14)
                      .MoveText(x, y)
                      .ShowText($"{i}")
                      .EndText();
            }
        }
    }
}
