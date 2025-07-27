using Shared.SeedWork;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Parameters for Student specifications with filtering and paging support
/// </summary>
public class StudentParams : PagingRequestParam
{
    private string? _search;

    public string? Search
    {
        get => _search;
        set => _search = value?.ToLower().Trim();
    }

    public string? Major { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    public bool? HasMajor { get; set; }
    public bool? IsAdult { get; set; }
    public bool? IsActive { get; set; }
}
