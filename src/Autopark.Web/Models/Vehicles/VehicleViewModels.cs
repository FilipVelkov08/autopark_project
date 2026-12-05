using Autopark.Data.Enums;
using Autopark.Services.Common;
using Autopark.Services.Vehicles;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Autopark.Web.Models.Vehicles;

/// <summary>Списъкът с автомобили: една страница резултати + текущите филтри.</summary>
public class VehicleIndexViewModel
{
    public PagedResult<VehicleListItem> Result { get; set; } = new();
    public string? Search { get; set; }
    public VehicleStatus? Status { get; set; }
}

/// <summary>Формата за добавяне/редакция: въведените данни + списъците за падащите менюта.</summary>
public class VehicleFormViewModel
{
    /// <summary>null при добавяне, Id на автомобила при редакция.</summary>
    public int? Id { get; set; }

    public VehicleInputModel Input { get; set; } = new();

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Departments { get; set; } = Enumerable.Empty<SelectListItem>();
}
