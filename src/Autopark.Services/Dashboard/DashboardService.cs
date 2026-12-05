using Autopark.Data;
using Autopark.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Autopark.Services.Dashboard;

/// <summary>
/// Реализация на IDashboardService. Чете данните от базата през AutoparkDbContext
/// и връща готови числа. Контролерът не пише заявки към базата – това е работа на този слой.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly AutoparkDbContext db;

    public DashboardService(AutoparkDbContext db)
    {
        this.db = db;
    }

    public async Task<DashboardSummary> GetSummaryAsync(string userId)
    {
        return new DashboardSummary
        {
            TotalVehicles = await db.Vehicles.CountAsync(),
            AvailableVehicles = await db.Vehicles.CountAsync(v => v.Status == VehicleStatus.Available),
            VehiclesInService = await db.Vehicles.CountAsync(v => v.Status == VehicleStatus.InService),
            Departments = await db.Departments.CountAsync(),
            ActiveEmployees = await db.Users.CountAsync(u => u.IsActive),
            PendingReservations = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending),
            MyActiveReservations = await db.Reservations.CountAsync(r =>
                r.UserId == userId &&
                (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved))
        };
    }
}
