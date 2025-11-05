namespace ThermoSense.Models;

public class PagingNavigator
{
    public int Page { get; }
    public string Display { get; }
    public bool IsClickable { get; }

    public PagingNavigator(int page, int currentPage)
    {
        Page = page;
        Display = page.ToString();
        IsClickable = page != currentPage;
    }

    private PagingNavigator(string display)
    {
        Display = display;
        IsClickable = false;
    }

    public static PagingNavigator Ellipsis() => new("...");
}
