using System.ComponentModel.DataAnnotations;
using Autopark.Data.Enums;

namespace Autopark.Services.Vehicles;

/// <summary>
/// Данните за добавяне и редакция на автомобил. Атрибутите дават валидация
/// и в браузъра (веднага), и на сървъра (сигурно – браузърът може да бъде заобиколен).
/// </summary>
public class VehicleInputModel
{
    [Required(ErrorMessage = "Въведете регистрационен номер.")]
    [RegularExpression(@"^\s*[A-Za-z]{1,2}\s*\d{4}\s*[A-Za-z]{1,2}\s*$",
        ErrorMessage = "Номерът трябва да е във формат CA1234AB (латински букви).")]
    [Display(Name = "Регистрационен номер")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете VIN номер.")]
    [RegularExpression(@"^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$",
        ErrorMessage = "VIN номерът е точно 17 символа – латински букви (без I, O, Q) и цифри.")]
    [Display(Name = "VIN (номер на рама)")]
    public string Vin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете марка.")]
    [StringLength(50, ErrorMessage = "Марката е до 50 символа.")]
    [Display(Name = "Марка")]
    public string Make { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете модел.")]
    [StringLength(50, ErrorMessage = "Моделът е до 50 символа.")]
    [Display(Name = "Модел")]
    public string Model { get; set; } = string.Empty;

    [Range(1990, 2100, ErrorMessage = "Годината трябва да е между 1990 и следващата година.")]
    [Display(Name = "Година на производство")]
    public int Year { get; set; } = DateTime.Today.Year;

    [Display(Name = "Гориво")]
    public FuelType FuelType { get; set; } = FuelType.Diesel;

    [Range(0.1, 60.0, ErrorMessage = "Нормата трябва да е между 0,1 и 60 л/100 км.")]
    [Display(Name = "Норма на разход (л/100 км)")]
    public decimal FuelNormPer100Km { get; set; }

    [Range(0, 2_000_000, ErrorMessage = "Километражът трябва да е между 0 и 2 000 000 км.")]
    [Display(Name = "Текущ километраж (км)")]
    public int CurrentMileage { get; set; }

    [Display(Name = "Статус")]
    public VehicleStatus Status { get; set; } = VehicleStatus.Available;

    [Range(1000, 100_000, ErrorMessage = "Интервалът трябва да е между 1 000 и 100 000 км.")]
    [Display(Name = "Обслужване на всеки (км)")]
    public int ServiceIntervalKm { get; set; } = 15000;

    [Range(1, 48, ErrorMessage = "Интервалът трябва да е между 1 и 48 месеца.")]
    [Display(Name = "Обслужване на всеки (месеца)")]
    public int ServiceIntervalMonths { get; set; } = 12;

    [Range(1, int.MaxValue, ErrorMessage = "Изберете категория.")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Display(Name = "Отдел")]
    public int? DepartmentId { get; set; }
}
