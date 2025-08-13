using System.ComponentModel.DataAnnotations;

namespace Identity.API.Controllers.Models;

/// <summary>
/// Request model for updating teacher specialization
/// </summary>
public class UpdateTeacherSpecializationRequest
{
    /// <summary>
    /// The new specialization for the teacher
    /// </summary>
    [MaxLength(200, ErrorMessage = "Specialization must not exceed 200 characters")]
    public string? Specialization { get; init; }
}
