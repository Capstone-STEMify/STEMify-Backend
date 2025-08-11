namespace Resource.Domain.Enums
{
    public enum CourseStatus
    {
        Draft = 1, // Course is being developed, not visible to learners.
        Published = 2, // Live and available for learners.
        Archived = 3, // No longer available to new learners, but record kept.
        Deleted = 4, // Permanently removed from the system, no record kept.
        InReview = 5, // Submitted for admin/moderator review.
        Rejected = 6, // Rejected during review process.
    }
}
