namespace TaskTracker.Application.Pagination;

/// <summary>Bounded paging request; defaults are sane for a list endpoint.</summary>
public readonly record struct PageRequest(int Page = 1, int PageSize = 20)
{
    public const int MaxPageSize = 100;

    public int SafePage => Page < 1 ? 1 : Page;
    public int SafePageSize => PageSize switch
    {
        < 1 => 20,
        > MaxPageSize => MaxPageSize,
        _ => PageSize
    };

    public int Skip => (SafePage - 1) * SafePageSize;
}
