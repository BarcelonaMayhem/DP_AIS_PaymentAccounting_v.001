using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;
using AIS_PaymentAccounting.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AIS_PaymentAccounting.Web.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
            // ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Удалить эту строку
        }

        public async Task<byte[]> GeneratePaymentReportExcelAsync(int? groupId, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Payments
                .Include(p => p.Contract)
                .ThenInclude(c => c.Student)
                .AsQueryable();

            if (groupId.HasValue)
                query = query.Where(p => p.Contract.Student.GroupName == groupId.Value.ToString());
            if (startDate.HasValue)
                query = query.Where(p => p.PaymentDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(p => p.PaymentDate <= endDate.Value);

            var payments = await query.OrderByDescending(p => p.PaymentDate).ToListAsync();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Платежи");
                worksheet.Cells[1, 1].Value = "Дата";
                worksheet.Cells[1, 2].Value = "Студент";
                worksheet.Cells[1, 3].Value = "Договор";
                worksheet.Cells[1, 4].Value = "Сумма";
                worksheet.Cells[1, 5].Value = "Статус";
                worksheet.Cells[1, 6].Value = "Способ";
                worksheet.Cells[1, 7].Value = "Подтвердил";

                int row = 2;
                foreach (var p in payments)
                {
                    worksheet.Cells[row, 1].Value = p.PaymentDate.ToShortDateString();
                    worksheet.Cells[row, 2].Value = p.Contract?.Student?.FullName;
                    worksheet.Cells[row, 3].Value = p.Contract?.ContractNumber;
                    worksheet.Cells[row, 4].Value = p.Amount;
                    worksheet.Cells[row, 5].Value = p.Status.ToString();
                    worksheet.Cells[row, 6].Value = p.Method.ToString();
                    worksheet.Cells[row, 7].Value = p.ConfirmedBy;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
        }

        public async Task<byte[]> GenerateStudentDebtReportPdfAsync(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            var contracts = await _context.Contracts
                .Include(c => c.Tariff)
                .Include(c => c.Payments)
                .Where(c => c.StudentId == studentId)
                .ToListAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Header().Text($"Отчет по задолженности студента {student?.FullName ?? "Неизвестно"}").Bold().FontSize(20);
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(100);
                            columns.RelativeColumn();
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Договор");
                            header.Cell().Text("Сумма по тарифу");
                            header.Cell().Text("Оплачено");
                            header.Cell().Text("Долг");
                            header.Cell().Text("Пеня");
                        });
                        foreach (var c in contracts)
                        {
                            var paid = c.Payments.Where(p => p.Status == PaymentStatus.Confirmed).Sum(p => p.Amount);
                            var debt = c.Tariff.SemesterPrice - paid;
                            table.Cell().Text(c.ContractNumber);
                            table.Cell().Text(c.Tariff.SemesterPrice.ToString("C"));
                            table.Cell().Text(paid.ToString("C"));
                            table.Cell().Text(debt.ToString("C"));
                            table.Cell().Text("0");
                        }
                    });
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public async Task<byte[]> GenerateSummaryReportExcelAsync(string reportType)
        {
            // Упрощённая реализация
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Сводка");
                worksheet.Cells[1, 1].Value = "Тип отчета";
                worksheet.Cells[1, 2].Value = reportType;
                worksheet.Cells[2, 1].Value = "Дата создания";
                worksheet.Cells[2, 2].Value = DateTime.Now.ToShortDateString();
                worksheet.Cells.AutoFitColumns();
                return await Task.FromResult(package.GetAsByteArray());
            }
        }
    }
}