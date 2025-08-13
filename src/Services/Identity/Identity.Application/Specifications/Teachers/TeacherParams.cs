using Shared.SeedWork;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// Parameters for Teacher specifications with filtering and paging support
/// </summary>
public class TeacherParams : PagingRequestParam
{
    private string? _search;

    public string? Search
    {
        get => _search;
        set => _search = value?.ToLower().Trim();
    }

    public string? Specialization { get; set; }
    public bool? HasSpecialization { get; set; }
    public bool? IsActive { get; set; }
}
