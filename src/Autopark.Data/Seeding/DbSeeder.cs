using Autopark.Data.Constants;
using Autopark.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Autopark.Data.Seeding;

/// <summary>
/// Подготвя базата при стартиране на приложението:
/// 1) прилага миграциите, които още не са приложени;
/// 2) създава трите роли, ако ги няма;
/// 3) създава по един демо акаунт за всяка роля, ако го няма.
/// Може да се пуска многократно – създава само липсващото.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(
        AutoparkDbContext db,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        string demoPassword)
    {
        await db.Database.MigrateAsync();

        foreach (var role in RoleNames.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Отделите (Id 1, 2, 3) вече са създадени от миграцията чрез HasData.
        await CreateUserAsync(userManager, "employee@autopark.bg", "Иван", "Петров", "Търговски представител", 1, RoleNames.Employee, demoPassword);
        await CreateUserAsync(userManager, "manager@autopark.bg", "Мария", "Георгиева", "Мениджър автопарк", 2, RoleNames.FleetManager, demoPassword);
        await CreateUserAsync(userManager, "admin@autopark.bg", "Николай", "Димитров", "Системен администратор", 3, RoleNames.Administrator, demoPassword);

        // Демонстрационни служители, книжки, автомобили и документи (само при първо стартиране).
        await DemoDataSeeder.SeedAsync(db, userManager, demoPassword);
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email, string firstName, string lastName, string position,
        int departmentId, string role, string password)
    {
        if (await userManager.FindByEmailAsync(email) != null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            Position = position,
            DepartmentId = departmentId
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Неуспешно създаване на демо акаунт {email}: {errors}");
        }

        await userManager.AddToRoleAsync(user, role);
    }
}
