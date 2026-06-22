using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;
using AIS_PaymentAccounting.Web.Models.ViewModels;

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
            var userRolesViewModel = new List<UserRolesViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRolesViewModel.Add(new UserRolesViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    Roles = roles.ToList()
                });
            }

            return View(userRolesViewModel);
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

            Directory.CreateDirectory(Path.GetDirectoryName(backupPath) ?? string.Empty);
            System.IO.File.Copy(dbPath, backupPath, true);

            TempData["Success"] = "Резервная копия создана";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = _roleManager.Roles.Select(r => r.Name).Where(n => n != null).ToList();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                CurrentRoles = userRoles.ToList(),
                AllRoles = allRoles
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(string id, List<string> selectedRoles)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (selectedRoles != null && selectedRoles.Any())
            {
                await _userManager.AddToRolesAsync(user, selectedRoles);
            }

            return RedirectToAction(nameof(ManageUsers));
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