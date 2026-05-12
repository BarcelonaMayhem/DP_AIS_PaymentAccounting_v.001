using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AIS_PaymentAccounting.Web.Services;
using AIS_PaymentAccounting.Web.Services.Interfaces;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize(Roles = "Admin,Accountant")]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;
        private readonly ImportService _importService;

        public ReportsController(IReportService reportService, ImportService importService)
        {
            _reportService = reportService;
            _importService = importService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ExportExcel(string reportType, int? groupId, DateTime? startDate, DateTime? endDate)
        {
            byte[] fileBytes;
            if (reportType == "payments")
                fileBytes = await _reportService.GeneratePaymentReportExcelAsync(groupId, startDate, endDate);
            else
                fileBytes = await _reportService.GenerateSummaryReportExcelAsync(reportType);

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Report_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        public async Task<IActionResult> ExportPdf(int studentId)
        {
            var fileBytes = await _reportService.GenerateStudentDebtReportPdfAsync(studentId);
            return File(fileBytes, "application/pdf", $"StudentDebt_{studentId}.pdf");
        }
        

        [HttpPost]
        public async Task<IActionResult> ImportCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Файл не выбран";
                return RedirectToAction(nameof(Index));
            }

            using (var stream = file.OpenReadStream())
            {
                var (success, errors) = await _importService.ImportPaymentsFromCsvAsync(stream);
                TempData["Success"] = $"Импортировано {success} записей";
                if (errors.Any())
                    TempData["Errors"] = string.Join("; ", errors.Take(5));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}