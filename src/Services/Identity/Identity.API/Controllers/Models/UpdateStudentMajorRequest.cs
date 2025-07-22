using System.ComponentModel.DataAnnotations;

namespace Identity.API.Controllers.Models;

/// <summary>
/// Request model for updating student major
/// </summary>
public class UpdateStudentMajorRequest
{
    [StringLength(100, ErrorMessage = "Major cannot be more than 100 characters")]
    public string? Major { get; set; }
}