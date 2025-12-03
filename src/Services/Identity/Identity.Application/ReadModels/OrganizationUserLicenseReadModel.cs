namespace Identity.Application.ReadModels;


public class OrganizationUserLicenseReadModel
{
    public Guid Id { get; set; }          

    public int OrganizationId { get; set; }

    public Guid UserId { get; set; }

    public bool HasActiveStudentLicense { get; set; }

    public bool HasActiveTeacherLicense { get; set; }

    public bool HasActiveAdminLicense { get; set; }

   public int? ActiveStudentSubscriptionOrderId { get; set; }

    public int? ActiveTeacherSubscriptionOrderId { get; set; }

    public int? ActiveAdminSubscriptionOrderId { get; set; }

    public DateTime LastUpdatedAt { get; set; }
}


