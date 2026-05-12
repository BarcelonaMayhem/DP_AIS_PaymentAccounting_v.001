using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;
using AIS_PaymentAccounting.Web.Services.Interfaces;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaymentService _paymentService;

        public PaymentsController(ApplicationDbContext context, IPaymentService paymentService)
        {
            _context = context;
            _paymentService = paymentService;
        }

        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                .Include(p => p.Contract)
                .ThenInclude(c => c.Student)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
            return View(payments);
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyPayments()
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == User.Identity.Name);
            if (student == null)
            {
                return NotFound("Студент не найден. Обратитесь к администратору.");
            }

            var contracts = await _context.Contracts
                .Where(c => c.StudentId == student.Id)
                .Select(c => c.Id)
                .ToListAsync();

            var payments = await _context.Payments
                .Include(p => p.Contract)
                .Where(p => contracts.Contains(p.ContractId))
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            decimal totalDebt = 0;
            decimal totalPenalty = 0;

            var studentContracts = await _context.Contracts
                .Include(c => c.Tariff)
                .Include(c => c.Payments)
                .Where(c => c.StudentId == student.Id)
                .ToListAsync();

            foreach (var contract in studentContracts)
            {
                var paid = contract.Payments.Where(p => p.Status == PaymentStatus.Confirmed).Sum(p => p.Amount);
                var debt = contract.Tariff.SemesterPrice - paid;
                if (debt > 0)
                {
                    totalDebt += debt;
                    var dueDate = contract.StartDate.AddMonths(3);
                    if (DateTime.Today > dueDate)
                    {
                        var daysOverdue = (DateTime.Today - dueDate).Days;
                        totalPenalty += debt * (contract.Tariff.PenaltyPercent / 100) * daysOverdue;
                    }
                }
            }

            ViewBag.Debt = totalDebt;
            ViewBag.Penalty = totalPenalty;
            ViewBag.StudentId = student.Id;
            ViewBag.StudentName = student.FullName;

            return View(payments);
        }

        [HttpPost]
        [Authorize(Roles = "Accountant")]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await _paymentService.ConfirmPaymentAsync(id, User.Identity.Name);
            if (result)
                TempData["Success"] = "Платеж подтвержден";
            else
                TempData["Error"] = "Ошибка подтверждения";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<JsonResult> CalculateDebt(int contractId)
        {
            var debt = await _paymentService.CalculateCurrentDebtAsync(contractId);
            var penalty = await _paymentService.CalculatePenaltyAsync(contractId);
            return Json(new { debt, penalty, total = debt + penalty });
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> Create(int contractId)
        {
            var contract = await _context.Contracts
                .Include(c => c.Student)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null)
                return NotFound();

            ViewBag.Contract = contract;
            return View(new Payment { ContractId = contractId, PaymentDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> Create(Payment payment)
        {
            if (ModelState.IsValid)
            {
                payment.Status = PaymentStatus.Pending;
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Платеж добавлен и ожидает подтверждения";
                return RedirectToAction("Details", "Students", new { id = payment.Contract?.StudentId });
            }

            var contract = await _context.Contracts.FindAsync(payment.ContractId);
            ViewBag.Contract = contract;
            return View(payment);
        }
    }
}