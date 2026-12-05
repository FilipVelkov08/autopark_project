using System.Globalization;
using Autopark.Data;
using Autopark.Data.Entities;
using Autopark.Data.Seeding;
using Autopark.Services;
using Autopark.Web.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. База данни: EF Core + SQL Server. Connection string-ът се чете от конфигурацията.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Липсва connection string 'DefaultConnection'.");

builder.Services.AddDbContext<AutoparkDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Identity: потребители и роли, пазени в нашата база.
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<AutoparkDbContext>()
    .AddDefaultTokenProviders();

// 3. Бисквитката за вход: къде е страницата за вход и как се пази бисквитката.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;                              // JavaScript не може да я прочете (защита от XSS)
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;     // изпраща се само по HTTPS
    options.Cookie.SameSite = SameSiteMode.Lax;                  // защита от CSRF от чужди сайтове
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// 4. Нашите услуги от слоя Autopark.Services.
builder.Services.AddAutoparkServices();

// Всяка POST заявка трябва да носи антифалшификационен токен (защита от CSRF),
// дори ако забравим [ValidateAntiForgeryToken] на някое действие.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Десетични числа и със запетая, и с точка (5,2 и 5.2).
    options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());

    // Съобщенията за грешно въведени стойности – на български вместо на английски.
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustBeANumberAccessor(field => $"Полето „{field}“ трябва да е число.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Стойността „{value}“ не е валидна за „{field}“.");
    messages.SetValueMustNotBeNullAccessor(field => $"Полето „{field}“ е задължително.");
    messages.SetMissingBindRequiredValueAccessor(field => $"Липсва стойност за „{field}“.");
    messages.SetValueIsInvalidAccessor(value => $"Стойността „{value}“ не е валидна.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"Стойността „{value}“ не е валидна.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "Стойността трябва да е число.");
});

var app = builder.Build();

// 5. При стартиране: миграции + роли + демо акаунти.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedAsync(
        services.GetRequiredService<AutoparkDbContext>(),
        services.GetRequiredService<UserManager<ApplicationUser>>(),
        services.GetRequiredService<RoleManager<IdentityRole>>(),
        app.Configuration["DemoAccounts:Password"] ?? throw new InvalidOperationException("Липсва DemoAccounts:Password."));
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Български формат за дати и числа (напр. 05.12.2026, 1 234,50).
var bulgarian = new CultureInfo("bg-BG");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(bulgarian),
    SupportedCultures = new[] { bulgarian },
    SupportedUICultures = new[] { bulgarian }
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // кой е потребителят
app.UseAuthorization();  // какво има право да прави

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
