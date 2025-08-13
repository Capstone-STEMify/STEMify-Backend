using System.ComponentModel.DataAnnotations;

namespace Identity.API.Controllers.Models;

/// <summary>
/// Request model for updating student major
/// </summary>
public class UpdateStudentMajorRequest
{
    /// <summary>
    /// The new major for the student
    /// </summary>
    [MaxLength(200, ErrorMessage = "Major must not exceed 200 characters")]
    public string? Major { get; init; }
}
