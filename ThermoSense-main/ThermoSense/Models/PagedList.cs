namespace ThermoSense.Models;

public class PagedList<T>
{
    public IEnumerable<T> Items { get; set; } = Array.Empty<T>();

    public int TotalItemCount { get; set; }

    public int PageSize { get; set; }

    public int PageNumber { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalItemCount / (double)PageSize);

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;

    public PagedList()
    {
    }

    public PagedList(IEnumerable<T> items, int totalItemCount, int pageSize, int pageNumber)
    {
        Items = items;
        TotalItemCount = totalItemCount;
        PageSize = pageSize;
        PageNumber = pageNumber;
    }
}
