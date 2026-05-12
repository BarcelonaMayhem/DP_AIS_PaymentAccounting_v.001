using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public DocumentsController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // Страница со списком приказов (PDF файлы)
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

        // Скачивание файла приказа (PDF)
        public IActionResult DownloadOrder(string fileName)
        {
            var filePath = Path.Combine(_environment.WebRootPath, "documents", "orders", fileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes, "application/pdf", fileName);
        }

        // Квитанция об оплате (DOCX)
        public IActionResult Receipt()
        {
            var receiptPath = Path.Combine(_environment.WebRootPath, "documents", "receipts", "receipt_template.docx");

            // Если файла нет, создаём заглушку
            if (!System.IO.File.Exists(receiptPath))
            {
                var tempDir = Path.Combine(_environment.WebRootPath, "documents", "receipts");
                if (!Directory.Exists(tempDir))
                    Directory.CreateDirectory(tempDir);

                // Создаём простой текст вместо файла
                System.IO.File.WriteAllText(receiptPath, "Квитанция об оплате обучения");
            }

            var bytes = System.IO.File.ReadAllBytes(receiptPath);
            return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Квитанция_{DateTime.Now:yyyyMMdd}.docx");
        }

        // Универсальный метод для скачивания любых файлов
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