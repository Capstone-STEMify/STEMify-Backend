using System.ComponentModel.DataAnnotations;

namespace Identity.API.Controllers.Models;

/// <summary>
/// Request model for updating teacher specialization
/// </summary>
public class UpdateTeacherSpecializationRequest
{
    [StringLength(200, ErrorMessage = "Specialization cannot be more than 200 characters")]
    public string? Specialization { get; set; }
}