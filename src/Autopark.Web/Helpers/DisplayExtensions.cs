using Autopark.Data.Enums;

namespace Autopark.Web.Helpers;

/// <summary>
/// Текстове на български за стойностите от изброяванията (enum) и цветовете на етикетите.
/// В базата се пази числото (напр. 1), а на екрана показваме „Свободен“.
/// </summary>
public static class DisplayExtensions
{
    public static string ToBulgarian(this VehicleStatus status) => status switch
    {
        VehicleStatus.Available => "Свободен",
        VehicleStatus.InUse => "В движение",
        VehicleStatus.InService => "В сервиз",
        VehicleStatus.Decommissioned => "Изведен от употреба",
        _ => status.ToString()
    };

    /// <summary>Bootstrap клас за цвета на етикета със статуса.</summary>
    public static string BadgeClass(this VehicleStatus status) => status switch
    {
        VehicleStatus.Available => "text-bg-success",
        VehicleStatus.InUse => "text-bg-primary",
        VehicleStatus.InService => "text-bg-warning",
        VehicleStatus.Decommissioned => "text-bg-secondary",
        _ => "text-bg-light"
    };

    public static string ToBulgarian(this FuelType fuel) => fuel switch
    {
        FuelType.Petrol => "Бензин",
        FuelType.Diesel => "Дизел",
        FuelType.Lpg => "Газ (LPG)",
        FuelType.Cng => "Метан (CNG)",
        FuelType.Electric => "Електрически",
        FuelType.Hybrid => "Хибрид",
        _ => fuel.ToString()
    };

    public static string ToBulgarian(this DocumentType type) => type switch
    {
        DocumentType.CivilLiabilityInsurance => "Гражданска отговорност",
        DocumentType.CascoInsurance => "Каско",
        DocumentType.TechnicalInspection => "ГТП",
        DocumentType.Vignette => "Винетка",
        DocumentType.RegistrationCertificate => "Свидетелство за регистрация",
        _ => type.ToString()
    };

    /// <summary>Цвят според оставащите дни до изтичане: червено – изтекъл или под 7 дни, жълто – под 30.</summary>
    public static string ExpiryClass(this DateTime expiry)
    {
        var days = (expiry.Date - DateTime.Today).TotalDays;
        return days < 7 ? "text-danger fw-semibold" : days < 30 ? "text-warning-emphasis fw-semibold" : string.Empty;
    }
}
