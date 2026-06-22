using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;
using AIS_PaymentAccounting.Web.Services.Interfaces;

namespace AIS_PaymentAccounting.Web.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Excel-отчёт (временно отключён)
        public async Task<byte[]> GeneratePaymentReportExcelAsync(int? groupId, DateTime? startDate, DateTime? endDate)
        {
            return await Task.FromResult(Array.Empty<byte>());
        }

        // Excel-сводка (временно отключена)
        public async Task<byte[]> GenerateSummaryReportExcelAsync(string reportType)
        {
            return await Task.FromResult(Array.Empty<byte>());
        }

        // PDF-отчёт
        public async Task<byte[]> GenerateStudentDebtReportPdfAsync(int studentId)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
                return Array.Empty<byte>();

            var contracts = await _context.Contracts
                .Include(c => c.Tariff)
                .Include(c => c.Payments)
                .Where(c => c.StudentId == studentId && c.Status == ContractStatus.Active)
                .ToListAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Header().Text("Отчет по задолженности студента").SemiBold().FontSize(20);

                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(column =>
                    {
                        column.Item().Text($"ФИО: {student.FullName}");
                        column.Item().Text($"Группа: {student.GroupName}");
                        column.Item().Text($"Email: {student.Email}");
                        column.Item().Text($"Дата: {DateTime.Now:dd.MM.yyyy}");

                        column.Item().PaddingTop(1, Unit.Centimetre).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);
                                columns.ConstantColumn(100);
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(80);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Договор");
                                header.Cell().Text("Тариф");
                                header.Cell().Text("Стоимость");
                                header.Cell().Text("Оплачено");
                                header.Cell().Text("Долг");
                            });

                            foreach (var contract in contracts)
                            {
                                var paid = contract.Payments.Where(p => p.Status == PaymentStatus.Confirmed).Sum(p => p.Amount);
                                var debt = contract.Tariff.SemesterPrice - paid;

                                table.Cell().Text(contract.ContractNumber ?? "—");
                                table.Cell().Text(contract.Tariff?.Name ?? "—");
                                table.Cell().Text(contract.Tariff.SemesterPrice.ToString("N0") + " ₽");
                                table.Cell().Text(paid.ToString("N0") + " ₽");
                                table.Cell().Text(debt.ToString("N0") + " ₽");
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            using (var ms = new MemoryStream())
            {
                document.GeneratePdf(ms);
                return ms.ToArray();
            }
        }
    }
}