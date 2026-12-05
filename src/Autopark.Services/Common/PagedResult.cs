namespace Autopark.Services.Common;

/// <summary>
/// Една страница от списък (странициране). Пазим и общия брой записи,
/// за да може изгледът да покаже „страница 2 от 5“ и бутоните за страниците.
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
