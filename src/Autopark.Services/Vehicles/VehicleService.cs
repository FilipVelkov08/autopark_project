using Autopark.Data;
using Autopark.Data.Entities;
using Autopark.Data.Enums;
using Autopark.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace Autopark.Services.Vehicles;

/// <summary>
/// Бизнес логиката за автомобилите. Тук са правилата, а не в контролера:
/// - регистрационният номер и VIN са уникални;
/// - километражът не може да намалява;
/// - годината не може да е в бъдещето (освен следващата – нови модели);
/// - автомобил с история (документи, резервации, пътни листове...) не се изтрива,
///   а се извежда от употреба чрез статус.
/// </summary>
public class VehicleService : IVehicleService
{
    private readonly AutoparkDbContext db;

    public VehicleService(AutoparkDbContext db)
    {
        this.db = db;
    }

    public async Task<PagedResult<VehicleListItem>> GetPagedAsync(string? search, VehicleStatus? status, int page, int pageSize)
    {
        page = Math.Max(page, 1);

        var query = db.Vehicles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(v =>
                v.RegistrationNumber.Contains(term) ||
                v.Make.Contains(term) ||
                v.Model.Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(v => v.Status == status.Value);
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(v => v.RegistrationNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VehicleListItem
            {
                Id = v.Id,
                RegistrationNumber = v.RegistrationNumber,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                Status = v.Status,
                CurrentMileage = v.CurrentMileage,
                CategoryName = v.Category.Name,
                DepartmentName = v.Department != null ? v.Department.Name : null,
                NearestDocumentExpiry = v.Documents.Min(d => (DateTime?)d.ExpiryDate)
            })
            .ToListAsync();

        return new PagedResult<VehicleListItem> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<VehicleDetailsModel?> GetDetailsAsync(int id)
    {
        var details = await db.Vehicles
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new VehicleDetailsModel
            {
                Id = v.Id,
                RegistrationNumber = v.RegistrationNumber,
                Vin = v.Vin,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                FuelType = v.FuelType,
                FuelNormPer100Km = v.FuelNormPer100Km,
                CurrentMileage = v.CurrentMileage,
                Status = v.Status,
                ServiceIntervalKm = v.ServiceIntervalKm,
                ServiceIntervalMonths = v.ServiceIntervalMonths,
                CategoryName = v.Category.Name,
                DepartmentName = v.Department != null ? v.Department.Name : null,
                CreatedOn = v.CreatedOn,
                Documents = v.Documents
                    .OrderBy(d => d.ExpiryDate)
                    .Select(d => new VehicleDocumentItem { Type = d.Type, DocumentNumber = d.DocumentNumber, ExpiryDate = d.ExpiryDate })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (details != null)
        {
            details.HasHistory = await HasHistoryAsync(id);
        }

        return details;
    }

    public async Task<VehicleInputModel?> GetForEditAsync(int id)
    {
        return await db.Vehicles
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new VehicleInputModel
            {
                RegistrationNumber = v.RegistrationNumber,
                Vin = v.Vin,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                FuelType = v.FuelType,
                FuelNormPer100Km = v.FuelNormPer100Km,
                CurrentMileage = v.CurrentMileage,
                Status = v.Status,
                ServiceIntervalKm = v.ServiceIntervalKm,
                ServiceIntervalMonths = v.ServiceIntervalMonths,
                CategoryId = v.CategoryId,
                DepartmentId = v.DepartmentId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult> CreateAsync(VehicleInputModel input)
    {
        Normalize(input);

        var error = await ValidateAsync(input, existingId: null);
        if (error != null)
        {
            return error;
        }

        var vehicle = new Vehicle();
        Apply(input, vehicle);

        db.Vehicles.Add(vehicle);
        await db.SaveChangesAsync();

        return ServiceResult.Success(vehicle.Id);
    }

    public async Task<ServiceResult> UpdateAsync(int id, VehicleInputModel input)
    {
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null)
        {
            return ServiceResult.Failure("Автомобилът не е намерен.");
        }

        Normalize(input);

        var error = await ValidateAsync(input, existingId: id);
        if (error != null)
        {
            return error;
        }

        // Правило: километражът може само да се увеличава.
        if (input.CurrentMileage < vehicle.CurrentMileage)
        {
            return ServiceResult.Failure(
                $"Километражът не може да намалява. Текущият е {vehicle.CurrentMileage:N0} км.",
                nameof(VehicleInputModel.CurrentMileage));
        }

        Apply(input, vehicle);
        await db.SaveChangesAsync();

        return ServiceResult.Success(vehicle.Id);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null)
        {
            return ServiceResult.Failure("Автомобилът не е намерен.");
        }

        if (await HasHistoryAsync(id))
        {
            return ServiceResult.Failure(
                "Автомобилът има история (документи, резервации, пътни листове, зареждания, ремонти или щети) и не може да бъде изтрит. " +
                "Сменете статуса му на „Изведен от употреба“.");
        }

        db.Vehicles.Remove(vehicle);
        await db.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<IReadOnlyList<LookupItem>> GetCategoriesAsync()
    {
        return await db.VehicleCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new LookupItem(c.Id, c.Name))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<LookupItem>> GetDepartmentsAsync()
    {
        return await db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new LookupItem(d.Id, d.Name))
            .ToListAsync();
    }

    private async Task<bool> HasHistoryAsync(int vehicleId)
    {
        return await db.VehicleDocuments.AnyAsync(x => x.VehicleId == vehicleId)
            || await db.Reservations.AnyAsync(x => x.VehicleId == vehicleId)
            || await db.TripLogs.AnyAsync(x => x.VehicleId == vehicleId)
            || await db.FuelRecords.AnyAsync(x => x.VehicleId == vehicleId)
            || await db.MaintenanceRecords.AnyAsync(x => x.VehicleId == vehicleId)
            || await db.Damages.AnyAsync(x => x.VehicleId == vehicleId);
    }

    /// <summary>Уеднаквява въведеното: главни букви, без интервали („ca 1234 ab“ → „CA1234AB“).</summary>
    private static void Normalize(VehicleInputModel input)
    {
        input.RegistrationNumber = new string(input.RegistrationNumber.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
        input.Vin = input.Vin.Trim().ToUpperInvariant();
        input.Make = input.Make.Trim();
        input.Model = input.Model.Trim();
    }

    /// <summary>Правилата, които зависят от базата или от днешната дата.</summary>
    private async Task<ServiceResult?> ValidateAsync(VehicleInputModel input, int? existingId)
    {
        if (input.Year > DateTime.Today.Year + 1)
        {
            return ServiceResult.Failure("Годината не може да е в бъдещето.", nameof(VehicleInputModel.Year));
        }

        if (await db.Vehicles.AnyAsync(v => v.RegistrationNumber == input.RegistrationNumber && v.Id != existingId))
        {
            return ServiceResult.Failure("Вече има автомобил с този регистрационен номер.", nameof(VehicleInputModel.RegistrationNumber));
        }

        if (await db.Vehicles.AnyAsync(v => v.Vin == input.Vin && v.Id != existingId))
        {
            return ServiceResult.Failure("Вече има автомобил с този VIN номер.", nameof(VehicleInputModel.Vin));
        }

        if (!await db.VehicleCategories.AnyAsync(c => c.Id == input.CategoryId))
        {
            return ServiceResult.Failure("Изберете съществуваща категория.", nameof(VehicleInputModel.CategoryId));
        }

        if (input.DepartmentId.HasValue && !await db.Departments.AnyAsync(d => d.Id == input.DepartmentId.Value))
        {
            return ServiceResult.Failure("Изберете съществуващ отдел.", nameof(VehicleInputModel.DepartmentId));
        }

        return null;
    }

    private static void Apply(VehicleInputModel input, Vehicle vehicle)
    {
        vehicle.RegistrationNumber = input.RegistrationNumber;
        vehicle.Vin = input.Vin;
        vehicle.Make = input.Make;
        vehicle.Model = input.Model;
        vehicle.Year = input.Year;
        vehicle.FuelType = input.FuelType;
        vehicle.FuelNormPer100Km = input.FuelNormPer100Km;
        vehicle.CurrentMileage = input.CurrentMileage;
        vehicle.Status = input.Status;
        vehicle.ServiceIntervalKm = input.ServiceIntervalKm;
        vehicle.ServiceIntervalMonths = input.ServiceIntervalMonths;
        vehicle.CategoryId = input.CategoryId;
        vehicle.DepartmentId = input.DepartmentId;
    }
}
