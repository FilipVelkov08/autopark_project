using Autopark.Data.Constants;
using Autopark.Data.Enums;
using Autopark.Services.Common;
using Autopark.Services.Vehicles;
using Autopark.Web.Models.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Autopark.Web.Controllers;

/// <summary>
/// Регистър на автомобилите – само за мениджъра на автопарка и администратора.
/// Контролерът е „тънък“: приема заявката, вика IVehicleService и избира изглед.
/// Правилата (уникален номер, ненамаляващ километраж, забрана за изтриване с история) са в услугата.
/// </summary>
[Authorize(Roles = RoleNames.FleetManager + "," + RoleNames.Administrator)]
public class VehiclesController : Controller
{
    private const int PageSize = 10;

    private readonly IVehicleService vehicleService;

    public VehiclesController(IVehicleService vehicleService)
    {
        this.vehicleService = vehicleService;
    }

    // GET /Vehicles?search=octavia&status=Available&page=2
    public async Task<IActionResult> Index(string? search, VehicleStatus? status, int page = 1)
    {
        var model = new VehicleIndexViewModel
        {
            Result = await vehicleService.GetPagedAsync(search, status, page, PageSize),
            Search = search,
            Status = status
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await vehicleService.GetDetailsAsync(id);
        return vehicle == null ? NotFound() : View(vehicle);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new VehicleFormViewModel();
        await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(VehicleFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await vehicleService.CreateAsync(model.Input);
            if (result.Succeeded)
            {
                TempData["Success"] = $"Автомобилът {model.Input.RegistrationNumber} е добавен.";
                return RedirectToAction(nameof(Details), new { id = result.Id });
            }

            AddError(result);
        }

        await FillListsAsync(model);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var input = await vehicleService.GetForEditAsync(id);
        if (input == null)
        {
            return NotFound();
        }

        var model = new VehicleFormViewModel { Id = id, Input = input };
        await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, VehicleFormViewModel model)
    {
        model.Id = id;

        if (ModelState.IsValid)
        {
            var result = await vehicleService.UpdateAsync(id, model.Input);
            if (result.Succeeded)
            {
                TempData["Success"] = "Промените са записани.";
                return RedirectToAction(nameof(Details), new { id });
            }

            AddError(result);
        }

        await FillListsAsync(model);
        return View(model);
    }

    // GET – страница за потвърждение; самото изтриване е само с POST (защита от случайно изтриване по линк).
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await vehicleService.GetDetailsAsync(id);
        return vehicle == null ? NotFound() : View(vehicle);
    }

    [HttpPost]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await vehicleService.DeleteAsync(id);
        if (result.Succeeded)
        {
            TempData["Success"] = "Автомобилът е изтрит.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = result.ErrorMessage;
        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>Показва грешката от услугата до съответното поле (Input.XXX) или над формата.</summary>
    private void AddError(ServiceResult result)
    {
        var key = result.FieldName != null ? $"{nameof(VehicleFormViewModel.Input)}.{result.FieldName}" : string.Empty;
        ModelState.AddModelError(key, result.ErrorMessage ?? "Възникна грешка.");
    }

    private async Task FillListsAsync(VehicleFormViewModel model)
    {
        model.Categories = (await vehicleService.GetCategoriesAsync())
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()));
        model.Departments = (await vehicleService.GetDepartmentsAsync())
            .Select(d => new SelectListItem(d.Name, d.Id.ToString()));
    }
}
