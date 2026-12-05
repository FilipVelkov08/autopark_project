using Autopark.Data.Constants;
using Autopark.Data.Entities;
using Autopark.Data.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Autopark.Data.Seeding;

/// <summary>
/// Демонстрационни данни: още 12 служители (общо 15 с демо акаунтите), шофьорски книжки,
/// 10 автомобила и техните документи. Създават се само ако в базата още няма автомобили,
/// т.е. само при първото стартиране – после не пипат данните, които сте въвели.
/// Датите са спрямо днешния ден, за да има винаги документи с наближаващ срок.
/// </summary>
public static class DemoDataSeeder
{
    private record EmployeeSeed(string Email, string FirstName, string LastName, string Position, int DepartmentId, string LicenseCategories);

    private record VehicleSeed(string Plate, string Wmi, string Make, string Model, int Year, FuelType Fuel,
        decimal Norm, int Mileage, int CategoryId, int? DepartmentId, VehicleStatus Status, int ServiceKm);

    // Отдели (от миграцията): 1 = Продажби, 2 = Логистика, 3 = Администрация.
    private static readonly EmployeeSeed[] Employees =
    {
        new("georgi.ivanov@autopark.bg", "Георги", "Иванов", "Търговски представител", 1, "B"),
        new("elena.stoyanova@autopark.bg", "Елена", "Стоянова", "Търговски представител", 1, "B"),
        new("petar.kolev@autopark.bg", "Петър", "Колев", "Ръководител продажби", 1, "B"),
        new("desislava.nikolova@autopark.bg", "Десислава", "Николова", "Търговски представител", 1, "B"),
        new("stoyan.marinov@autopark.bg", "Стоян", "Маринов", "Шофьор", 2, "B, C"),
        new("dimitar.todorov@autopark.bg", "Димитър", "Тодоров", "Шофьор", 2, "B, C"),
        new("hristo.angelov@autopark.bg", "Христо", "Ангелов", "Склададжия", 2, "B"),
        new("viktor.popov@autopark.bg", "Виктор", "Попов", "Логистик", 2, "B"),
        new("kalina.yordanova@autopark.bg", "Калина", "Йорданова", "Счетоводител", 3, "B"),
        new("todor.vasilev@autopark.bg", "Тодор", "Василев", "ИТ специалист", 3, "B"),
        new("radostina.petkova@autopark.bg", "Радостина", "Петкова", "Офис мениджър", 3, "B"),
        new("boris.genchev@autopark.bg", "Борис", "Генчев", "Юрисконсулт", 3, "B")
    };

    private static readonly VehicleSeed[] Vehicles =
    {
        new("CA1234AB", "TMB", "Škoda", "Octavia", 2021, FuelType.Diesel, 5.2m, 84500, 1, 1, VehicleStatus.Available, 15000),
        new("CA5678BK", "TMB", "Škoda", "Octavia", 2022, FuelType.Diesel, 5.0m, 61200, 1, 1, VehicleStatus.Available, 15000),
        new("CB2345PH", "SB1", "Toyota", "Corolla", 2023, FuelType.Hybrid, 4.6m, 32800, 1, 1, VehicleStatus.Available, 15000),
        new("CB7788TT", "WVW", "Volkswagen", "Golf", 2020, FuelType.Petrol, 6.5m, 98400, 1, 3, VehicleStatus.Available, 15000),
        new("CA9012MP", "UU1", "Dacia", "Duster", 2021, FuelType.Diesel, 5.8m, 77100, 1, 3, VehicleStatus.Available, 15000),
        new("CB3344XA", "WF0", "Ford", "Transit Custom", 2019, FuelType.Diesel, 8.4m, 156300, 2, 2, VehicleStatus.Available, 20000),
        new("CA4455HB", "VF1", "Renault", "Master", 2020, FuelType.Diesel, 9.6m, 134900, 2, 2, VehicleStatus.Available, 20000),
        new("CB6677KM", "WDB", "Mercedes-Benz", "Sprinter", 2022, FuelType.Diesel, 10.2m, 88000, 2, 2, VehicleStatus.InService, 20000),
        new("CA8899EP", "ZCF", "Iveco", "Daily 70C", 2018, FuelType.Diesel, 11.5m, 201450, 3, 2, VehicleStatus.Available, 25000),
        new("CB1122CT", "W0L", "Opel", "Astra", 2017, FuelType.Petrol, 6.8m, 245000, 1, null, VehicleStatus.Decommissioned, 15000)
    };

    public static async Task SeedAsync(AutoparkDbContext db, UserManager<ApplicationUser> userManager, string password)
    {
        if (await db.Vehicles.AnyAsync())
        {
            return; // данните вече са създадени
        }

        var today = DateTime.Today;

        // 1. Служители
        foreach (var e in Employees)
        {
            if (await userManager.FindByEmailAsync(e.Email) != null)
            {
                continue;
            }

            var user = new ApplicationUser
            {
                UserName = e.Email,
                Email = e.Email,
                EmailConfirmed = true,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Position = e.Position,
                DepartmentId = e.DepartmentId
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Неуспешно създаване на {e.Email}: {string.Join("; ", result.Errors.Select(x => x.Description))}");
            }

            await userManager.AddToRoleAsync(user, RoleNames.Employee);
        }

        // 2. Шофьорски книжки за всички служители (включително демо акаунтите).
        //    Една книжка изтича след 20 дни – за да има какво да покажат известията по-късно.
        var users = await db.Users.OrderBy(u => u.Email).ToListAsync();
        var licenseNumber = 280100100;
        for (var i = 0; i < users.Count; i++)
        {
            var categories = Employees.FirstOrDefault(x => x.Email == users[i].Email)?.LicenseCategories ?? "B";
            var expiry = i == 0 ? today.AddDays(20) : today.AddYears(1 + i % 8).AddMonths(i);

            db.DriverLicenses.Add(new DriverLicense
            {
                UserId = users[i].Id,
                LicenseNumber = (licenseNumber + i * 37).ToString(),
                Categories = categories,
                IssueDate = expiry.AddYears(-10),
                ExpiryDate = expiry
            });
        }

        // 3. Автомобили и документи (гражданска отговорност, ГТП, винетка).
        for (var i = 0; i < Vehicles.Length; i++)
        {
            var v = Vehicles[i];
            var vehicle = new Vehicle
            {
                RegistrationNumber = v.Plate,
                Vin = $"{v.Wmi}ZZZZZ{v.Year % 100:00}{i + 1:0000000}", // 3 + 5 + 2 + 7 = 17 символа
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                FuelType = v.Fuel,
                FuelNormPer100Km = v.Norm,
                CurrentMileage = v.Mileage,
                CategoryId = v.CategoryId,
                DepartmentId = v.DepartmentId,
                Status = v.Status,
                ServiceIntervalKm = v.ServiceKm,
                ServiceIntervalMonths = 12
            };

            // Първият автомобил – застраховката изтича след 25 дни; шестият – ГТП след 6 дни.
            var insuranceExpiry = i == 0 ? today.AddDays(25) : today.AddDays(40 + i * 29);
            var inspectionExpiry = i == 5 ? today.AddDays(6) : today.AddDays(60 + i * 23);

            vehicle.Documents.Add(new VehicleDocument
            {
                Type = DocumentType.CivilLiabilityInsurance,
                DocumentNumber = $"BG/GO/{2026}{i + 1:000}",
                IssueDate = insuranceExpiry.AddYears(-1),
                ExpiryDate = insuranceExpiry,
                Cost = 320m + i * 45m
            });
            vehicle.Documents.Add(new VehicleDocument
            {
                Type = DocumentType.TechnicalInspection,
                DocumentNumber = $"GTP-{i + 1:0000}",
                IssueDate = inspectionExpiry.AddYears(-1),
                ExpiryDate = inspectionExpiry,
                Cost = 85m
            });
            vehicle.Documents.Add(new VehicleDocument
            {
                Type = DocumentType.Vignette,
                IssueDate = new DateTime(today.Year, 1, 1),
                ExpiryDate = new DateTime(today.Year, 12, 31),
                Cost = v.CategoryId == 3 ? 0m : 97m
            });

            db.Vehicles.Add(vehicle);
        }

        await db.SaveChangesAsync();
    }
}
