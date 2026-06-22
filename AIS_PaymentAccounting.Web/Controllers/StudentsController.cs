using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize(Roles = "Admin,Accountant")]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students
                .Include(s => s.Contracts)
                .ThenInclude(c => c.Tariff)
                .Include(s => s.Contracts)
                .ThenInclude(c => c.Payments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students
                .Include(s => s.Contracts)
                .ThenInclude(c => c.Payments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            // Удаляем все платежи по договорам студента
            foreach (var contract in student.Contracts)
            {
                if (contract.Payments != null && contract.Payments.Any())
                {
                    _context.Payments.RemoveRange(contract.Payments);
                }
            }

            // Удаляем все договоры студента
            if (student.Contracts != null && student.Contracts.Any())
            {
                _context.Contracts.RemoveRange(student.Contracts);
            }

            // Удаляем студента
            _context.Students.Remove(student);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Студент успешно удален";
            return RedirectToAction(nameof(Index));
        }
    }
}