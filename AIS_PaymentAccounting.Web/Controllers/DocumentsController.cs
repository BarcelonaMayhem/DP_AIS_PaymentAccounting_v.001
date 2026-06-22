using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ApplicationDbContext _context;

        public DocumentsController(IWebHostEnvironment environment, ApplicationDbContext context)
        {
            _environment = environment;
            _context = context;
        }

        public IActionResult Orders()
        {
            var ordersPath = Path.Combine(_environment.WebRootPath, "documents", "orders");
            if (!Directory.Exists(ordersPath))
                Directory.CreateDirectory(ordersPath);

            var files = Directory.GetFiles(ordersPath, "*.pdf")
                .Select(f => new { Name = Path.GetFileName(f), Path = f })
                .ToList();

            ViewBag.Files = files;
            return View();
        }

        public IActionResult DownloadOrder(string fileName)
        {
            var filePath = Path.Combine(_environment.WebRootPath, "documents", "orders", fileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes, "application/pdf", fileName);
        }

        // Квитанция об оплате - скачивает готовый файл
        public IActionResult Receipt()
        {
            var filePath = Path.Combine(_environment.WebRootPath, "documents", "receipts", "Квитанция-1-3.docx");

            if (!System.IO.File.Exists(filePath))
                return NotFound("Файл квитанции не найден");

            var bytes = System.IO.File.ReadAllBytes(filePath);
            var fileName = $"Квитанция_{DateTime.Now:yyyyMMdd_HHmmss}.docx";

            return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
        }

        public IActionResult DownloadFile(string fileName, string folder)
        {
            var filePath = Path.Combine(_environment.WebRootPath, "documents", folder, fileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            string contentType = Path.GetExtension(fileName).ToLower() switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes, contentType, fileName);
        }
    }
}