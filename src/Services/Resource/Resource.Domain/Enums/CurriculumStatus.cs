namespace Resource.Domain.Enums
{
    public enum CurriculumStatus
    {
        Draft = 1, // Curriculum is being developed, not visible to learners.
        Pending = 2, // Submitted for admin/moderator review.
        Approved = 3, // Approved by admin/moderator, ready for publication.
        Published = 4, // Live and available for learners.
        Archived = 5, // Archived, no longer actively maintained but still accessible.
        Rejected = 6, // Rejected during review process.
        Deleted = 7, // Curriculum is deleted, no longer available.
    }
}
