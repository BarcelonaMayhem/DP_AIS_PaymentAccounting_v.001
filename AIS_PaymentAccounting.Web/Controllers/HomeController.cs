using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Статистика для дашборда
            ViewBag.TotalStudents = await _context.Students.CountAsync();
            ViewBag.ActiveContracts = await _context.Contracts.CountAsync(c => c.Status == ContractStatus.Active);
            ViewBag.PendingPayments = await _context.Payments.CountAsync(p => p.Status == PaymentStatus.Pending);

            // Количество должников (студенты с долгом > 0)
            var allStudents = await _context.Students
                .Include(s => s.Contracts)
                .ThenInclude(c => c.Payments)
                .Include(s => s.Contracts)
                .ThenInclude(c => c.Tariff)
                .ToListAsync();

            int debtorsCount = 0;
            foreach (var student in allStudents)
            {
                foreach (var contract in student.Contracts ?? new List<Contract>())
                {
                    var paid = contract.Payments?.Where(p => p.Status == PaymentStatus.Confirmed).Sum(p => p.Amount) ?? 0;
                    var debt = contract.Tariff.SemesterPrice - paid;
                    if (debt > 0)
                    {
                        debtorsCount++;
                        break;
                    }
                }
            }
            ViewBag.DebtorsCount = debtorsCount;

            return View();
        }
    }
}