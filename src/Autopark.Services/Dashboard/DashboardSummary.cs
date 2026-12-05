namespace Autopark.Services.Dashboard;

/// <summary>Обобщените числа, които се показват на началната страница.</summary>
public class DashboardSummary
{
    public int TotalVehicles { get; init; }
    public int AvailableVehicles { get; init; }
    public int VehiclesInService { get; init; }
    public int Departments { get; init; }
    public int ActiveEmployees { get; init; }
    public int PendingReservations { get; init; }

    /// <summary>Активните резервации на текущия потребител (чакащи или одобрени).</summary>
    public int MyActiveReservations { get; init; }
}
