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

        // Сохранение договора (без автоматического создания платежа)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Student = await _context.Students.FindAsync(contract.StudentId);
                ViewBag.Tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();
                return View(contract);
            }

            try
            {
                // Генерация номера договора
                if (string.IsNullOrEmpty(contract.ContractNumber))
                {
                    contract.ContractNumber = $"Д-{DateTime.Now:yyyy}/{contract.StudentId}/{DateTime.Now.Ticks % 10000}";
                }

                _context.Contracts.Add(contract);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Договор успешно создан";
                return RedirectToAction("Details", "Students", new { id = contract.StudentId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ошибка при создании договора: {ex.Message}";
                ViewBag.Student = await _context.Students.FindAsync(contract.StudentId);
                ViewBag.Tariffs = await _context.Tariffs.Where(t => t.IsActive).ToListAsync();
                return View(contract);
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
            var contract = await _context.Contracts
                .Include(c => c.Payments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract != null)
            {
                if (contract.Payments != null && contract.Payments.Any())
                {
                    _context.Payments.RemoveRange(contract.Payments);
                }
                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Договор удален";
            }
            return RedirectToAction("Index");
        }
    }
}