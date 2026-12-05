namespace Autopark.Services.Dashboard;

/// <summary>
/// Договорът (интерфейсът) на услугата за таблото.
/// Контролерът знае само за интерфейса, а не за конкретния клас –
/// така при тестване можем да подадем фалшива реализация (Moq).
/// </summary>
public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(string userId);
}
