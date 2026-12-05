using Autopark.Data.Enums;

namespace Autopark.Services.Vehicles;

/// <summary>Ред в списъка с автомобили – само нужните полета, не целият запис.</summary>
public class VehicleListItem
{
    public int Id { get; init; }
    public string RegistrationNumber { get; init; } = string.Empty;
    public string Make { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public int Year { get; init; }
    public VehicleStatus Status { get; init; }
    public int CurrentMileage { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string? DepartmentName { get; init; }

    /// <summary>Най-близката дата на изтичане на документ (застраховка, ГТП, винетка).</summary>
    public DateTime? NearestDocumentExpiry { get; init; }
}

/// <summary>Пълната информация за един автомобил – за страницата „Преглед“.</summary>
public class VehicleDetailsModel
{
    public int Id { get; init; }
    public string RegistrationNumber { get; init; } = string.Empty;
    public string Vin { get; init; } = string.Empty;
    public string Make { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public int Year { get; init; }
    public FuelType FuelType { get; init; }
    public decimal FuelNormPer100Km { get; init; }
    public int CurrentMileage { get; init; }
    public VehicleStatus Status { get; init; }
    public int ServiceIntervalKm { get; init; }
    public int ServiceIntervalMonths { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string? DepartmentName { get; init; }
    public DateTime CreatedOn { get; init; }
    public IReadOnlyList<VehicleDocumentItem> Documents { get; init; } = Array.Empty<VehicleDocumentItem>();

    /// <summary>Дали има свързани записи – тогава не може да бъде изтрит.</summary>
    public bool HasHistory { get; set; }
}

public class VehicleDocumentItem
{
    public DocumentType Type { get; init; }
    public string? DocumentNumber { get; init; }
    public DateTime ExpiryDate { get; init; }
}
