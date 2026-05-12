using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Services;
using AIS_PaymentAccounting.Web.Services.Interfaces;
using AIS_PaymentAccounting.Web.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ImportService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Инициализация базы данных
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    context.Database.EnsureCreated();

    // Создание ролей
    string[] roles = { "Admin", "Accountant", "Student" };
    foreach (var role in roles)
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

    // Создание администратора
    var adminEmail = "admin@university.com";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(admin, "Admin123!");
        await userManager.AddToRoleAsync(admin, "Admin");
    }
    // Создание бухгалтера
    var accountantEmail = "accountant@university.com";
    if (await userManager.FindByEmailAsync(accountantEmail) == null)
    {
        var accountant = new IdentityUser { UserName = accountantEmail, Email = accountantEmail, EmailConfirmed = true };
        await userManager.CreateAsync(accountant, "Accountant123!");
        await userManager.AddToRoleAsync(accountant, "Accountant");
    }

    // Создание студента (пример)
    var studentEmail = "student@university.com";
    if (await userManager.FindByEmailAsync(studentEmail) == null)
    {
        var student = new IdentityUser { UserName = studentEmail, Email = studentEmail, EmailConfirmed = true };
        await userManager.CreateAsync(student, "Student123!");
        await userManager.AddToRoleAsync(student, "Student");
    }

//    // Добавление тарифов
//    if (!context.Tariffs.Any())
//    {
//        context.Tariffs.AddRange(
//            new Tariff { Name = "Информационные системы (9 класс)", SpecializationCode = "09.02.07", EducationForm = "очная", EducationLevel = "9 класс", SemesterPrice = 92000, TotalPrice = 92000, PaymentPeriod1 = 23000, PaymentPeriod2 = 23000, PaymentPeriod3 = 23000, PaymentPeriod4 = 23000, PenaltyPercent = 0.1m, NumberOfPayments = 4, IsActive = true },
//            new Tariff { Name = "Информационные системы (11 класс)", SpecializationCode = "09.02.07", EducationForm = "очная", EducationLevel = "11 класс", SemesterPrice = 98440, TotalPrice = 98440, PaymentPeriod1 = 24610, PaymentPeriod2 = 24610, PaymentPeriod3 = 24610, PaymentPeriod4 = 24610, PenaltyPercent = 0.1m, NumberOfPayments = 4, IsActive = true },
//            new Tariff { Name = "Строительство (9 класс)", SpecializationCode = "08.02.01", EducationForm = "очная", EducationLevel = "9 класс", SemesterPrice = 92000, TotalPrice = 92000, PaymentPeriod1 = 23000, PaymentPeriod2 = 23000, PaymentPeriod3 = 23000, PaymentPeriod4 = 23000, PenaltyPercent = 0.1m, NumberOfPayments = 4, IsActive = true },
//            new Tariff { Name = "Строительство (11 класс)", SpecializationCode = "08.02.01", EducationForm = "очная", EducationLevel = "11 класс", SemesterPrice = 98440, TotalPrice = 98440, PaymentPeriod1 = 24610, PaymentPeriod2 = 24610, PaymentPeriod3 = 24610, PaymentPeriod4 = 24610, PenaltyPercent = 0.1m, NumberOfPayments = 4, IsActive = true },
//            new Tariff { Name = "Экономика (11 класс)", SpecializationCode = "38.02.01", EducationForm = "очная", EducationLevel = "11 класс", SemesterPrice = 87740, TotalPrice = 87740, PaymentPeriod1 = 21935, PaymentPeriod2 = 21935, PaymentPeriod3 = 21935, PaymentPeriod4 = 21935, PenaltyPercent = 0.1m, NumberOfPayments = 4, IsActive = true }
//        );
//        await context.SaveChangesAsync();
//    }
}

app.Run();