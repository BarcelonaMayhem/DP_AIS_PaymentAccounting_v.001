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
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, int? status, string groupName)
        {
            var query = _context.Payments
                .Include(p => p.Contract)
                .ThenInclude(c => c.Student)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(p => p.PaymentDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(p => p.PaymentDate <= endDate.Value);
            if (status.HasValue)
                query = query.Where(p => (int)p.Status == status.Value);
            if (!string.IsNullOrEmpty(groupName))
                query = query.Where(p => p.Contract.Student.GroupName == groupName);

            var payments = await query
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            var groups = await _context.Students
                .Select(s => s.GroupName)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            ViewBag.Groups = groups;
            ViewBag.SelectedGroup = groupName;
            ViewBag.SelectedStatus = status;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(payments);
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyPayments()
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == User.Identity.Name);

            if (student == null)
            {
                return NotFound("Студент не найден. Обратитесь к администратору.");
            }

            var studentContracts = await _context.Contracts
                .Include(c => c.Tariff)
                .Include(c => c.Payments)
                .Where(c => c.StudentId == student.Id)
                .ToListAsync();

            decimal totalDebt = 0;
            decimal totalPenalty = 0;

            foreach (var contract in studentContracts)
            {
                var paid = contract.Payments
                    .Where(p => p.Status == PaymentStatus.Confirmed)
                    .Sum(p => p.Amount);

                var debt = contract.Tariff.SemesterPrice - paid;

                // Долг не может быть отрицательным
                if (debt < 0) debt = 0;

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

            var contractIds = studentContracts.Select(c => c.Id).ToList();
            var payments = await _context.Payments
                .Include(p => p.Contract)
                .Where(p => contractIds.Contains(p.ContractId))
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            ViewBag.Debt = totalDebt;
            ViewBag.Penalty = totalPenalty;
            ViewBag.StudentId = student.Id;
            ViewBag.StudentName = student.FullName;

            return View(payments);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> Confirm(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Contract)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null || payment.Status != PaymentStatus.Pending)
            {
                TempData["Error"] = "Платеж не найден или уже подтвержден";
                return RedirectToAction(nameof(Index));
            }

            payment.Status = PaymentStatus.Confirmed;
            payment.ConfirmationDate = DateTime.Today;
            payment.ConfirmedBy = User.Identity.Name;

            if (payment.Contract != null)
            {
                payment.Contract.LastPaymentDate = payment.PaymentDate;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Платеж подтвержден";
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
            return View(new Payment
            {
                ContractId = contractId,
                PaymentDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> Create(Payment payment)
        {
            // Убираем обязательность Comment
            if (string.IsNullOrEmpty(payment.Comment))
                payment.Comment = "";

            // Проверяем ContractId
            if (payment.ContractId <= 0)
            {
                TempData["Error"] = "Не указан договор";
                return View(payment);
            }

            try
            {
                // Автогенерация номера квитанции
                payment.ReceiptNumber = $"КВ-{DateTime.Now:yyyyMMdd-HHmmss}-{new Random().Next(1000, 9999)}";
                payment.Status = PaymentStatus.Pending;

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Платеж добавлен и ожидает подтверждения";

                var contract = await _context.Contracts
                    .Include(c => c.Student)
                    .FirstOrDefaultAsync(c => c.Id == payment.ContractId);

                return RedirectToAction("Details", "Students", new { id = contract?.StudentId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ошибка: {ex.Message}";
                var contract = await _context.Contracts
                    .Include(c => c.Student)
                    .FirstOrDefaultAsync(c => c.Id == payment.ContractId);
                ViewBag.Contract = contract;
                return View(payment);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Pay([FromBody] PayRequest request)
        {
            try
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == User.Identity.Name);

                if (student == null)
                    return Json(new { success = false, message = "Студент не найден" });

                var contract = await _context.Contracts
                    .Include(c => c.Tariff)
                    .FirstOrDefaultAsync(c => c.StudentId == student.Id && c.Status == ContractStatus.Active);

                if (contract == null)
                    return Json(new { success = false, message = "Активный договор не найден" });

                var payment = new Payment
                {
                    ContractId = contract.Id,
                    Amount = request.Amount,
                    PaymentDate = DateTime.Today,
                    Status = PaymentStatus.Pending,
                    Method = (PaymentMethod)request.Method,
                    Comment = "Оплата через личный кабинет",
                    ReceiptNumber = $"Онлайн_{DateTime.Now:yyyyMMddHHmmss}"
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Платеж зарегистрирован и ожидает подтверждения" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class PayRequest
        {
            public decimal Amount { get; set; }
            public int Method { get; set; }
        }
    }
}