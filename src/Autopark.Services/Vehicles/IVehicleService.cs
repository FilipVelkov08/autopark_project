using Autopark.Data.Enums;
using Autopark.Services.Common;

namespace Autopark.Services.Vehicles;

/// <summary>Операциите с автомобили, които интерфейсът може да извика.</summary>
public interface IVehicleService
{
    Task<PagedResult<VehicleListItem>> GetPagedAsync(string? search, VehicleStatus? status, int page, int pageSize);

    Task<VehicleDetailsModel?> GetDetailsAsync(int id);

    Task<VehicleInputModel?> GetForEditAsync(int id);

    Task<ServiceResult> CreateAsync(VehicleInputModel input);

    Task<ServiceResult> UpdateAsync(int id, VehicleInputModel input);

    Task<ServiceResult> DeleteAsync(int id);

    Task<IReadOnlyList<LookupItem>> GetCategoriesAsync();

    Task<IReadOnlyList<LookupItem>> GetDepartmentsAsync();
}
