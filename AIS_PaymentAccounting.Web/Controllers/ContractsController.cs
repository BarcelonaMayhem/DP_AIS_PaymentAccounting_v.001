using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize(Roles = "Admin,Accountant")]
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContractsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список всех договоров
        public async Task<IActionResult> Index()
        {
            var contracts = await _context.Contracts
                .Include(c => c.Student)
                .Include(c => c.Tariff)
                .ToListAsync();
            return View(contracts);
        }

        // Форма создания договора
        [HttpGet]
        public async Task<IActionResult> Create(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
                return NotFound();

            ViewBag.Student = student;
            ViewBag.Tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();

            return View(new Contract
            {
                StudentId = studentId,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1),
                Status = ContractStatus.Active
            });
        }

        // Сохранение договора
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract)
        {
            Console.WriteLine($"=== ПОЛУЧЕН ЗАПРОС НА СОЗДАНИЕ ДОГОВОРА ===");
            Console.WriteLine($"StudentId: {contract.StudentId}");
            Console.WriteLine($"TariffId: {contract.TariffId}");
            Console.WriteLine($"StartDate: {contract.StartDate}");
            Console.WriteLine($"EndDate: {contract.EndDate}");
            Console.WriteLine($"Status: {contract.Status}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Ошибка ModelState: {error.ErrorMessage}");
                }
                ViewBag.Student = await _context.Students.FindAsync(contract.StudentId);
                ViewBag.Tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();
                return View(contract);
            }

            try
            {
                // Генерация номера договора, если он пустой
                if (string.IsNullOrEmpty(contract.ContractNumber))
                {
                    contract.ContractNumber = $"Д-{DateTime.Now:yyyy}/{contract.StudentId}/{DateTime.Now.Ticks % 10000}";
                    Console.WriteLine($"Сгенерирован номер договора: {contract.ContractNumber}");
                }

                _context.Contracts.Add(contract);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Договор успешно сохранен! Id: {contract.Id}");

                return RedirectToAction("Details", "Students", new { id = contract.StudentId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        // Редактирование договора
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.Student)
                .Include(c => c.Tariff)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null)
                return NotFound();

            ViewBag.Tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract)
        {
            if (id != contract.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(contract);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Students", new { id = contract.StudentId });
            }

            ViewBag.Tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();
            return View(contract);
        }

        // Удаление договора
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract != null)
            {
                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}