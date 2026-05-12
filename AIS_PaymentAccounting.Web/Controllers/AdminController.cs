using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;

namespace AIS_PaymentAccounting.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> Tariffs()
        {
            var tariffs = await _context.Tariffs.ToListAsync();
            return View(tariffs);
        }

        public IActionResult BackupDatabase()
        {
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "AIS_PaymentAccounting.mdf");
            var backupPath = Path.Combine(Directory.GetCurrentDirectory(), "Backup", $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

            Directory.CreateDirectory(Path.GetDirectoryName(backupPath));
            System.IO.File.Copy(dbPath, backupPath, true);

            TempData["Success"] = "Резервная копия создана";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CreateTariff()
        {
            return View(new Tariff());
        }

        [HttpPost]
        public async Task<IActionResult> CreateTariff(Tariff tariff)
        {
            if (ModelState.IsValid)
            {
                _context.Tariffs.Add(tariff);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Tariffs));
            }
            return View(tariff);
        }

        [HttpGet]
        public async Task<IActionResult> EditTariff(int id)
        {
            var tariff = await _context.Tariffs.FindAsync(id);
            if (tariff == null)
                return NotFound();
            return View(tariff);
        }

        [HttpPost]
        public async Task<IActionResult> EditTariff(Tariff tariff)
        {
            if (ModelState.IsValid)
            {
                _context.Tariffs.Update(tariff);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Tariffs));
            }
            return View(tariff);
        }
    }
}