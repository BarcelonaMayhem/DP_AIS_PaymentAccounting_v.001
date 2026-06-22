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

        [HttpGet]
        public async Task<IActionResult> ExportExcel(string reportType, string groupId, DateTime? startDate, DateTime? endDate)
        {
            // Excel временно отключен
            TempData["Error"] = "Excel отчет временно недоступен";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ExportPdf(int studentId)
        {
            var fileBytes = await _reportService.GenerateStudentDebtReportPdfAsync(studentId);
            if (fileBytes.Length == 0)
            {
                TempData["Error"] = "Студент не найден";
                return RedirectToAction(nameof(Index));
            }
            return File(fileBytes, "application/pdf", $"Задолженность_студента_{studentId}_{DateTime.Now:yyyyMMdd}.pdf");
        }

        [HttpPost]
        public async Task<IActionResult> ImportCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Файл не выбран";
                return RedirectToAction(nameof(Index));
            }

            if (!file.FileName.EndsWith(".csv"))
            {
                TempData["Error"] = "Пожалуйста, выберите файл в формате CSV";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var result = await _importService.ImportPaymentsFromCsvAsync(stream);
                    TempData["Success"] = $"Импортировано {result.successCount} платежей";
                    if (result.errors.Any())
                    {
                        TempData["Errors"] = string.Join("; ", result.errors.Take(5));
                        if (result.errors.Count > 5)
                            TempData["Errors"] += $"... и еще {result.errors.Count - 5} ошибок";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ошибка импорта: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}